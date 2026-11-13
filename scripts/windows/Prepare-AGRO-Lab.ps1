<#
Preparacion MANUAL de AGRO en VM Windows aislada.
Sin ejecucion de la computadora, descargas ni GitHub Actions.
Uso:
  powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\windows\Prepare-AGRO-Lab.ps1
  powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\windows\Prepare-AGRO-Lab.ps1 -LegacyDllDirectory C:\AGRO\DLL -Build
#>
[CmdletBinding()]
param(
 [string]$ProjectPath = "",
 [string]$LabPath = "",
 [string]$LegacyDllDirectory = "",
 [switch]$Build
)
$ErrorActionPreference="Stop"
Set-StrictMode -Version Latest
if ($env:OS -ne "Windows_NT") { throw "Usar solo VM Windows aislada." }
$repo=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot "..\..")).Path
if ([string]::IsNullOrWhiteSpace($ProjectPath)) {
    $ProjectPath=Join-Path $repo "software\computadora-vbnet\vrt-iii"
}
$project=(Resolve-Path -LiteralPath $ProjectPath).Path
if (-not (Test-Path -LiteralPath (Join-Path $project "computadora.sln") -PathType Leaf)) {
    throw "No existe computadora.sln: $project"
}
if ([string]::IsNullOrWhiteSpace($LabPath)) {
    $LabPath=Join-Path $env:TEMP ("AGRO_VRT_III_LAB_"+(Get-Date -Format "yyyyMMdd_HHmmss"))
}
if (Test-Path -LiteralPath $LabPath) { throw "El destino ya existe: $LabPath" }
if (-not [string]::IsNullOrWhiteSpace($LegacyDllDirectory)) {
    $LegacyDllDirectory=(Resolve-Path -LiteralPath $LegacyDllDirectory).Path
    if (-not (Test-Path -LiteralPath $LegacyDllDirectory -PathType Container)) { throw "No existe $LegacyDllDirectory" }
}
New-Item -ItemType Directory -Path $LabPath -Force | Out-Null
Get-ChildItem -LiteralPath $project -Force | ForEach-Object {
    Copy-Item -LiteralPath $_.FullName -Destination $LabPath -Recurse -Force
}

# Texturas: se prefiere la copia original de runtime al superponerla al final.
$runtime=Join-Path $LabPath "bin\Debug\Textures"
New-Item -ItemType Directory -Path $runtime -Force | Out-Null
foreach ($root in @((Join-Path $LabPath "Textures"),(Join-Path $LabPath "assets\legacy-runtime\Textures"))) {
    if (-not (Test-Path -LiteralPath $root -PathType Container)) { throw "Faltan texturas: $root" }
    Get-ChildItem -LiteralPath $root -Recurse -File | ForEach-Object {
        $relative=$_.FullName.Substring($root.Length).TrimStart('\','/')
        $dest=Join-Path $runtime $relative
        New-Item -ItemType Directory -Path (Split-Path -Parent $dest) -Force | Out-Null
        Copy-Item -LiteralPath $_.FullName -Destination $dest -Force
    }
}
$aliasMap=@{ "skybox_botton.jpg"="skybox_bottom.jpg"; "skybox_botton_noche.jpg"="skybox_bottom_noche.jpg" }
foreach ($alias in $aliasMap.Keys) {
    $source=Join-Path $runtime $aliasMap[$alias]
    if (Test-Path -LiteralPath $source -PathType Leaf) {
        Copy-Item -LiteralPath $source -Destination (Join-Path $runtime $alias) -Force
    } else { Write-Warning "No se pudo crear alias $alias" }
}

# DLL historicas proporcionadas por el propietario; nunca se descargan o publican.
[xml]$xml=Get-Content -LiteralPath (Join-Path $LabPath "computadora.vbproj") -Encoding UTF8 -Raw
$refs=@($xml.SelectNodes("//*[local-name()='Reference']"))
$names=@()
foreach ($node in $refs) {
    $hint=$node.SelectSingleNode("./*[local-name()='HintPath']")
    if ($null -ne $hint) { $names+=(($node.GetAttribute("Include") -split ",")[0].Trim()) }
}
$names=@($names | Sort-Object -Unique)
$bin=Join-Path $LabPath "bin\Debug"
New-Item -ItemType Directory -Path $bin -Force | Out-Null
$imports=@()
if (-not [string]::IsNullOrWhiteSpace($LegacyDllDirectory)) {
    foreach ($name in $names) {
        $src=Join-Path $LegacyDllDirectory ($name+".dll")
        if (-not (Test-Path -LiteralPath $src -PathType Leaf)) { continue }
        $dest=Join-Path $bin ($name+".dll")
        Copy-Item -LiteralPath $src -Destination $dest -Force
        $imports += [pscustomobject]@{ assembly=$name; sha256=(Get-FileHash -LiteralPath $dest -Algorithm SHA256).Hash.ToLowerInvariant(); source=$src }
    }
}
if ($imports.Count -gt 0) {
    $imports | Export-Csv -LiteralPath (Join-Path $LabPath "DLL_IMPORTADAS_SOLO_LAB.csv") -NoTypeInformation -Encoding UTF8
}
$redirected=@()
foreach ($node in $refs) {
    $hint=$node.SelectSingleNode("./*[local-name()='HintPath']")
    if ($null -eq $hint) { continue }
    $name=(($node.GetAttribute("Include") -split ",")[0].Trim())
    if (Test-Path -LiteralPath (Join-Path $bin ($name+".dll")) -PathType Leaf) {
        $hint.InnerText="bin\Debug\"+$name+".dll"
        $redirected+=$name
    }
}
# Exclusivamente en el .vbproj de la COPIA: retirar certificados no redistribuidos.
foreach ($name in @("ManifestKeyFile","ManifestCertificateThumbprint","AssemblyOriginatorKeyFile")) {
    foreach ($n in @($xml.SelectNodes("//*[local-name()='$name']"))) {
        [void]$n.ParentNode.RemoveChild($n)
    }
}
foreach ($n in @($xml.SelectNodes("//*[local-name()='None']"))) {
    if ($n.GetAttribute("Include") -match '\.(pfx|p12|snk)$') { [void]$n.ParentNode.RemoveChild($n) }
}
foreach ($name in @("GenerateManifests","SignManifests","SignAssembly")) {
    foreach ($n in @($xml.SelectNodes("//*[local-name()='$name']"))) { $n.InnerText="false" }
}
$xml.Save((Join-Path $LabPath "computadora.vbproj"))

@(
    "AGRO VRT III - CAMBIOS SOLO DE LABORATORIO",
    "Fuente: $project",
    "Destino: $LabPath",
    "VB.NET original no modificado.",
    "Texturas y alias agregados unicamente a bin\Debug\Textures.",
    "Certificados PFX/SNK y firmas de manifiestos omitidos en .vbproj local.",
    ("DLL importadas desde una carpeta del usuario: "+$imports.Count),
    ("HintPath redirigidos: "+($redirected -join ", ")),
    "La licencia historica puede no funcionar: se anonimizaron dos valores TripleDES del fuente.",
    "PROHIBIDO CONECTAR GPS, CAN, MOTORES O MAQUINARIA EN ESTA FASE."
) | Set-Content -LiteralPath (Join-Path $LabPath "CAMBIOS_SOLO_LAB.txt") -Encoding UTF8

$audit=Join-Path $repo "scripts\windows\Test-AGRO-Project.ps1"
if (Test-Path -LiteralPath $audit -PathType Leaf) {
    & $audit -ProjectPath $LabPath -ReportPath (Join-Path $LabPath "AGRO_preflight.json")
} else { Write-Warning "Falta auditor: $audit" }
Write-Host "Copia de laboratorio preparada: $LabPath"
if (-not $Build) { Write-Host "NO se compilo ni ejecuto la aplicacion."; return }

# Construir puede ejecutar tareas MSBuild antiguas: EXCLUSIVAMENTE en VM aislada.
$cmd=Get-Command "MSBuild.exe" -ErrorAction SilentlyContinue | Select-Object -First 1
$msbuild=$null
if ($null -ne $cmd) { $msbuild=$cmd.Source }
if ([string]::IsNullOrWhiteSpace($msbuild)) {
    $programX86=[Environment]::GetFolderPath("ProgramFilesX86")
    $vswhere=Join-Path $programX86 "Microsoft Visual Studio\Installer\vswhere.exe"
    if (Test-Path -LiteralPath $vswhere -PathType Leaf) {
        $msbuild=& $vswhere -latest -requires Microsoft.Component.MSBuild -find "MSBuild\**\Bin\MSBuild.exe" | Select-Object -First 1
    }
}
if ([string]::IsNullOrWhiteSpace($msbuild) -or -not (Test-Path -LiteralPath $msbuild -PathType Leaf)) {
    throw "MSBuild no disponible. Instalar Build Tools y targeting pack .NET Framework 4.5.1 en la VM."
}
$log=Join-Path $LabPath "AGRO_build.log"
& $msbuild (Join-Path $LabPath "computadora.sln") "/t:Build" "/p:Configuration=Debug" "/p:Platform=x86" "/p:GenerateManifests=false" "/p:SignManifests=false" "/p:SignAssembly=false" "/v:normal" "/fl" ("/flp:logfile="+$log+";verbosity=diagnostic")
$exitCode=$LASTEXITCODE
Write-Host "MSBuild devolvio $exitCode; log: $log"
if ($exitCode -ne 0) { throw "Compilacion incompleta; revisar $log y AGRO_preflight.json" }
Write-Host "Compilacion finalizada. NO se ejecuto el programa."
