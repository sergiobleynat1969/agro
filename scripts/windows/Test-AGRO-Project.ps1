<#
Auditoría estática de la variante AGRO VRT III (VB.NET / .NET Framework).
No ejecuta binarios, no descarga DLL y no requiere GitHub Actions.
Ejemplo:
  powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\windows\Test-AGRO-Project.ps1
  powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\windows\Test-AGRO-Project.ps1 -ProjectPath C:\AGRO\Lab -ReportPath C:\AGRO\Lab\preflight.json
#>
[CmdletBinding()]
param(
    [string]$ProjectPath = "",
    [string]$ReportPath = ""
)
$ErrorActionPreference = "Stop"
Set-StrictMode -Version Latest

if ([string]::IsNullOrWhiteSpace($ProjectPath)) {
    $repo = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot "..\..")).Path
    $ProjectPath = Join-Path $repo "software\computadora-vbnet\vrt-iii"
}
$projectRoot = (Resolve-Path -LiteralPath $ProjectPath).Path
$projectFile = Join-Path $projectRoot "computadora.vbproj"
if (-not (Test-Path -LiteralPath $projectFile -PathType Leaf)) {
    throw "No se encontro computadora.vbproj: $projectFile"
}
[xml]$projectXml = Get-Content -LiteralPath $projectFile -Encoding UTF8 -Raw

function Get-ProjectValue([string]$name) {
    $node = $projectXml.SelectSingleNode("//*[local-name()='$name']")
    if ($null -eq $node) { return "" }
    return $node.InnerText.Trim()
}
function Get-PeMachine([string]$path) {
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { return "missing" }
    $stream = $null
    $reader = $null
    try {
        $stream = [System.IO.File]::OpenRead($path)
        $reader = New-Object System.IO.BinaryReader($stream)
        if ($stream.Length -lt 64) { return "unknown" }
        $stream.Position = 0x3C
        $peOffset = $reader.ReadInt32()
        if ($peOffset -lt 64 -or $peOffset -gt ($stream.Length - 6)) { return "unknown" }
        $stream.Position = $peOffset
        if ($reader.ReadUInt32() -ne 0x00004550) { return "not_PE" }
        switch ($reader.ReadUInt16()) {
            332 { return "I386_or_AnyCPU" }
            34404 { return "AMD64" }
            43620 { return "ARM64" }
            default { return "other" }
        }
    }
    catch { return "unknown" }
    finally {
        if ($null -ne $reader) { $reader.Dispose() }
        elseif ($null -ne $stream) { $stream.Dispose() }
    }
}

$projectItems = @()
$missingItems = @()
$certificates = @()
$rules = @("Compile","EmbeddedResource","Content","None")
foreach ($itemType in $rules) {
    foreach ($node in @($projectXml.SelectNodes("//*[local-name()='$itemType']"))) {
        $include = $node.GetAttribute("Include")
        if ([string]::IsNullOrWhiteSpace($include)) { continue }
        if ($include.Contains('$(')) { continue }
        $path = Join-Path $projectRoot $include
        $present = Test-Path -LiteralPath $path -PathType Leaf
        $entry = [pscustomobject]@{ kind=$itemType; path=$include; exists=[bool]$present }
        $projectItems += $entry
        if (-not $present) {
            if ($include -match '\.(pfx|p12|snk)$') { $certificates += $include }
            else { $missingItems += $entry }
        }
    }
}
$references = @()
$missingDlls = @()
$warnings = @()
$platform = Get-ProjectValue "PlatformTarget"
foreach ($node in @($projectXml.SelectNodes("//*[local-name()='Reference']"))) {
    $include = $node.GetAttribute("Include")
    $name = ($include -split ",")[0].Trim()
    $hintNode = $node.SelectSingleNode("./*[local-name()='HintPath']")
    if ($null -eq $hintNode) { continue } # assemblies del framework
    $hint = $hintNode.InnerText.Trim()
    $hintPath = Join-Path $projectRoot $hint
    $localPath = Join-Path $projectRoot ("bin\Debug\" + $name + ".dll")
    $candidate = $null
    if (Test-Path -LiteralPath $hintPath -PathType Leaf) { $candidate = $hintPath }
    elseif (Test-Path -LiteralPath $localPath -PathType Leaf) { $candidate = $localPath }
    $arch = "missing"
    $sha = ""
    if ($null -ne $candidate) {
        $arch = Get-PeMachine $candidate
        $sha = (Get-FileHash -LiteralPath $candidate -Algorithm SHA256).Hash.ToLowerInvariant()
    }
    $entry = [pscustomobject]@{
        assembly=$name
        reference=$include
        hint=$hint
        resolved_path=$candidate
        pe_machine=$arch
        sha256=$sha
        exists=($null -ne $candidate)
    }
    $references += $entry
    if ($null -eq $candidate) { $missingDlls += $name }
    if ($platform -eq "x86" -and $arch -eq "AMD64") {
        $warnings += "DLL AMD64 en un proyecto x86: $name"
    }
    if ($platform -eq "x86" -and $include -match "processorArchitecture=AMD64") {
        $warnings += "Referencia declarada AMD64 en proyecto x86: $name (verificar binario real)"
    }
}

# El SQLite historico importa MSVCR100.dll (VC++ 2010), que no esta en AGRO.rar.
# Para un proceso x86 en Windows 64-bit debe estar en SysWOW64, no basta System32.
$windowsDir=[Environment]::GetFolderPath("Windows")
$nativeFolder=if ([Environment]::Is64BitOperatingSystem) { "SysWOW64" } else { "System32" }
$nativePath=Join-Path $windowsDir ($nativeFolder+"\MSVCR100.dll")
$nativePresent=Test-Path -LiteralPath $nativePath -PathType Leaf
$nativeArch=if ($nativePresent) { Get-PeMachine $nativePath } else { "missing" }
$nativeRuntime=[pscustomobject]@{
    required_by="System.Data.SQLite.dll"
    file="MSVCR100.dll"
    expected_location=$nativePath
    exists=[bool]$nativePresent
    pe_machine=$nativeArch
}
if (-not $nativePresent) {
    $warnings += "Falta runtime nativo x86 MSVCR100.dll para la DLL historica System.Data.SQLite"
} elseif ($nativeArch -eq "AMD64") {
    $warnings += "MSVCR100.dll en ruta de runtime x86 tiene cabecera AMD64; revisar instalacion"
}

$report = [ordered]@{
    generated_at = (Get-Date).ToString("o")
    project_path = $projectRoot
    project_file = "computadora.vbproj"
    target_framework = Get-ProjectValue "TargetFrameworkVersion"
    platform = $platform
    project_items_total = $projectItems.Count
    missing_project_items = @($missingItems)
    intentionally_excluded_certificates = @($certificates | Sort-Object -Unique)
    references = @($references)
    missing_references = @($missingDlls | Sort-Object -Unique)
    native_runtime = $nativeRuntime
    warnings = @($warnings | Sort-Object -Unique)
    caveat = "Auditoria estatica; no demuestra compilacion ni seguridad operativa. I386 puede ser AnyCPU en bibliotecas .NET."
}
if ([string]::IsNullOrWhiteSpace($ReportPath)) {
    $ReportPath = Join-Path $env:TEMP ("AGRO_preflight_" + (Get-Date -Format "yyyyMMdd_HHmmss") + ".json")
}
$parent = Split-Path -Parent $ReportPath
if ($parent -and -not (Test-Path -LiteralPath $parent)) {
    New-Item -ItemType Directory -Path $parent -Force | Out-Null
}
$report | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $ReportPath -Encoding UTF8
Write-Host "AGRO: auditoria estatica guardada en $ReportPath"
Write-Host ("Elementos de proyecto: {0}; ausentes (no certificados): {1}" -f $projectItems.Count,$missingItems.Count)
Write-Host ("DLL externas declaradas: {0}; ausentes: {1}" -f $references.Count,$missingDlls.Count)
if ($certificates.Count -gt 0) { Write-Warning "Certificados antiguos intencionalmente no incluidos: revisar copia de laboratorio sin firmas." }
foreach ($w in $report.warnings) { Write-Warning $w }
Write-Host "No se ejecuto ni compilo la aplicacion."
