<#
Importar FUENTES TEXTUALES originales de simuladores AGRO desde el ZIP privado
generado a partir de AGRO.rar. No compilar, ejecutar ni conectar hardware.
No usar GitHub Actions.
Uso:
  powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\windows\Import-AGRO-Simuladores.ps1 -ZipPath C:\AGRO\AGRO_simuladores_historicos_fuentes_privados.zip
#>
[CmdletBinding()]
param(
  [Parameter(Mandatory=$true)][string]$ZipPath,
  [string]$DestinationRoot = ""
)
$ErrorActionPreference = "Stop"
Set-StrictMode -Version Latest
$zip = (Resolve-Path -LiteralPath $ZipPath).Path
if ([string]::IsNullOrWhiteSpace($DestinationRoot)) {
  $repo = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot "..\..")).Path
  $DestinationRoot = Join-Path $repo "simuladores\historicos"
}
if (Test-Path -LiteralPath $DestinationRoot) {
  throw "Destino existente; no se sobrescribe ni mezcla con otros lotes: $DestinationRoot"
}
$staging = Join-Path $env:TEMP ("AGRO_SIM_IMPORT_" + [guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $staging -Force | Out-Null
try {
  Expand-Archive -LiteralPath $zip -DestinationPath $staging -Force
  $manifestPath = Join-Path $staging "INVENTARIO_SHA256.json"
  if (-not (Test-Path -LiteralPath $manifestPath -PathType Leaf)) { throw "Falta manifiesto SHA-256" }
  $manifest = @(Get-Content -LiteralPath $manifestPath -Raw -Encoding UTF8 | ConvertFrom-Json)
  if ($manifest.Count -ne 255) { throw "Se esperaban 255 fuentes; manifiesto: $($manifest.Count)" }
  $sourceRoot = [IO.Path]::GetFullPath((Join-Path $staging "historicos"))
  $prechecked = @()
  foreach ($entry in $manifest) {
    $rel = [string]$entry.path
    if ([string]::IsNullOrWhiteSpace($rel) -or $rel -match '(^/|^\\|^[a-zA-Z]:|(^|/)\.\.(/|$))') {
      throw "Ruta sospechosa en manifiesto: $rel"
    }
    $candidate = [IO.Path]::GetFullPath((Join-Path $sourceRoot $rel.Replace('/','\')))
    if (-not $candidate.StartsWith(($sourceRoot.TrimEnd('\') + '\'), [StringComparison]::OrdinalIgnoreCase)) {
      throw "Ruta fuera de historicos: $rel"
    }
    if (-not (Test-Path -LiteralPath $candidate -PathType Leaf)) { throw "Falta archivo: $rel" }
    $sha = (Get-FileHash -LiteralPath $candidate -Algorithm SHA256).Hash.ToLowerInvariant()
    if ($sha -ne ([string]$entry.sha256).ToLowerInvariant()) { throw "SHA256 no coincide: $rel" }
    $prechecked += [pscustomobject]@{ relative=$rel; source=$candidate; sha256=$sha }
  }

  # Todos los hashes se validan ANTES de copiar al repositorio local.
  New-Item -ItemType Directory -Path $DestinationRoot -Force | Out-Null
  foreach ($record in $prechecked) {
    $dest = Join-Path $DestinationRoot $record.relative.Replace('/','\')
    New-Item -ItemType Directory -Path (Split-Path -Parent $dest) -Force | Out-Null
    Copy-Item -LiteralPath $record.source -Destination $dest
  }
  @(
    "FUENTES HISTORICAS AGRO IMPORTADAS SIN MODIFICAR",
    "Origen: ZIP privado extraido de AGRO.rar",
    ("Archivos: " + $prechecked.Count),
    "SHA256 individual verificado al importar.",
    "No se importaron DLL, EXE, PFX, drivers, bases ni codigo FTDI/CANUSB/LAWICEL.",
    "NO SE EJECUTO NI COMPILO NINGUN PROYECTO.",
    "Revisar derechos, rutas locales y secretos antes de publicar.",
    "No conectar motores, CANUSB ni maquinaria durante las pruebas."
  ) | Set-Content -LiteralPath (Join-Path $DestinationRoot "README_IMPORTACION_LOCAL.txt") -Encoding UTF8
  Write-Host ("AGRO: "+$prechecked.Count+" fuentes verificadas e importadas en "+$DestinationRoot)
  Write-Host "Los archivos originales no fueron alterados; no se hizo git add ni commit."
}
finally {
  if (Test-Path -LiteralPath $staging) {
    Remove-Item -LiteralPath $staging -Recurse -Force -ErrorAction SilentlyContinue
  }
}
