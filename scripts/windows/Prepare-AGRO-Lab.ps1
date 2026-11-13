<#
Crea una copia de laboratorio de AGRO VRT III. No ejecuta el software.
No requiere GitHub Actions ni descarga dependencias.
Ejemplo:
  powershell -ExecutionPolicy Bypass -File .\scripts\windows\Prepare-AGRO-Lab.ps1
  powershell -ExecutionPolicy Bypass -File .\scripts\windows\Prepare-AGRO-Lab.ps1 -Build
#>
param(
    [string]$ProjectPath = "",
    [string]$LabPath = "",
    [switch]$Build
)
$ErrorActionPreference = "Stop"
Set-StrictMode -Version Latest
if ($env:OS -ne "Windows_NT") {
    throw "Este procedimiento requiere Windows y una VM aislada."
}
if ([string]::IsNullOrWhiteSpace($ProjectPath)) {
    $repo = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
    $ProjectPath = Join-Path $repo "software\computadora-vbnet\vrt-iii"
}
$project = (Resolve-Path -LiteralPath $ProjectPath).Path
if (-not (Test-Path -LiteralPath (Join-Path $project "computadora.sln"))) {
    throw "No se encontro computadora.sln en $project"
}
if ([string]::IsNullOrWhiteSpace($LabPath)) {
    $LabPath = Join-Path $env:TEMP ("AGRO_VRT_III_LAB_" + (Get-Date -Format "yyyyMMdd_HHmmss"))
}
if (Test-Path -LiteralPath $LabPath) {
    throw "La carpeta de destino ya existe: $LabPath. Escoja otra para evitar sobrescrituras."
}
New-Item -ItemType Directory -Path $LabPath -Force | Out-Null
Get-ChildItem -LiteralPath $project -Force | ForEach-Object {
    Copy-Item -LiteralPath $_.FullName -Destination $LabPath -Recurse -Force
}
$target = Join-Path $LabPath "bin\Debug\Textures"
New-Item -ItemType Directory -Path $target -Force | Out-Null
$roots = @(
    (Join-Path $LabPath "Textures"),
    (Join-Path $LabPath "assets\legacy-runtime\Textures")
)
foreach ($root in $roots) {
    if (-not (Test-Path -LiteralPath $root)) { throw "No se encontro la carpeta: $root" }
    Get-ChildItem -LiteralPath $root -Recurse -File | ForEach-Object {
        $relative = $_.FullName.Substring($root.Length).TrimStart('\','/')
        $destination = Join-Path $target $relative
        $folder = Split-Path -Parent $destination
        New-Item -ItemType Directory -Path $folder -Force | Out-Null
        Copy-Item -LiteralPath $_.FullName -Destination $destination -Force
    }
}
# Alias de compatibilidad solo en la copia del laboratorio.
$aliases = @{
    "skybox_botton.jpg" = "skybox_bottom.jpg"
    "skybox_botton_noche.jpg" = "skybox_bottom_noche.jpg"
}
foreach ($alias in $aliases.Keys) {
    $original = Join-Path $target $aliases[$alias]
    $aliasPath = Join-Path $target $alias
    if (Test-Path -LiteralPath $original) {
        Copy-Item -LiteralPath $original -Destination $aliasPath -Force
    } else {
        Write-Warning "No se encontro el original para $alias"
    }
}
$required = @(
    "DotSpatial.Data.dll", "DotSpatial.Projections.dll",
    "DotSpatial.Serialization.dll", "DotSpatial.Topology.dll",
    "OpenTK.dll", "OpenTK.Compatibility.dll", "OpenTK.GLControl.dll",
    "System.Data.SQLite.dll", "QuickFont.dll", "SQLiteBulkInsert.dll",
    "Triangle.dll", "JoyApi.dll"
)
$missing = @($required | Where-Object {
    -not (Test-Path -LiteralPath (Join-Path $LabPath ("bin\Debug\" + $_)))
})
Write-Host "Laboratorio creado en: $LabPath"
Write-Host ("Dependencias DLL ausentes en bin\Debug: " + $missing.Count)
foreach ($item in $missing) { Write-Warning ("Pendiente: " + $item) }
Write-Warning "No conectar GPS, CAN, motores ni maquinaria durante la recuperacion inicial."
if (-not $Build) {
    Write-Host "No se ejecuto el programa ni se intento compilar."
    exit 0
}
$msbuild = Get-Command "MSBuild.exe" -ErrorAction SilentlyContinue
if (-not $msbuild) {
    throw "MSBuild.exe no esta disponible en PATH. Instalar herramientas de compilacion Visual Studio compatibles."
}
$solution = Join-Path $LabPath "computadora.sln"
$log = Join-Path $LabPath "build.log"
& $msbuild.Source $solution /t:Build /p:Configuration=Debug /p:Platform=x86 /p:GenerateManifests=false /p:SignManifests=false /v:normal /fl /flp:logfile=$log
$exitCode = $LASTEXITCODE
Write-Host "Resultado de MSBuild: $exitCode. Registro: $log"
exit $exitCode
