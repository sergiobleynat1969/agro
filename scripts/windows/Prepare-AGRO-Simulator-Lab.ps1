<#
AGRO - 3 proyectos historicos en copia aislada de laboratorio.
Valida 255 archivos de fuente y 7 DLL del ZIP privado con SHA-256.
Nunca ejecuta programas ni dispositivos. -Build solo invoca MSBuild.
No GitHub Actions.
#>
[CmdletBinding()]
param(
 [Parameter(Mandatory=$true)][string]$SourcesZip,
 [Parameter(Mandatory=$true)][string]$DllZip,
 [string]$IconZip="",
 [string]$LabPath="",
 [switch]$Build
)
$ErrorActionPreference="Stop"
Set-StrictMode -Version Latest
if($env:OS -ne "Windows_NT"){throw "Ejecutar exclusivamente en VM Windows aislada."}
$SourcesZip=(Resolve-Path -LiteralPath $SourcesZip).Path
$DllZip=(Resolve-Path -LiteralPath $DllZip).Path
if($IconZip){$IconZip=(Resolve-Path -LiteralPath $IconZip).Path}
if(-not $LabPath){$LabPath=Join-Path $env:TEMP ("AGRO_SIM_LAB_"+(Get-Date -Format "yyyyMMdd_HHmmss"))}
if(Test-Path -LiteralPath $LabPath){throw "No sobrescribir laboratorio existente."}
New-Item -ItemType Directory -Path $LabPath -Force | Out-Null
$import=Join-Path $LabPath "_import_staging"
$sourceRoot=Join-Path $import "sources\historicos"
$dllRoot=Join-Path $import "dlls\binarios"
New-Item -ItemType Directory -Path $import -Force | Out-Null
Expand-Archive -LiteralPath $SourcesZip -DestinationPath (Join-Path $import "sources")
Expand-Archive -LiteralPath $DllZip -DestinationPath (Join-Path $import "dlls")
if($IconZip){Expand-Archive -LiteralPath $IconZip -DestinationPath (Join-Path $import "icon")}
function Assert-Hash([string]$p,[string]$sha,[string]$label){
 if(-not(Test-Path -LiteralPath $p -PathType Leaf)){throw "Falta $label"}
 if((Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash.ToLowerInvariant() -ne $sha.ToLowerInvariant()){
   throw "SHA256 incorrecto: $label"
 }
}
function Resolve-Safe([string]$root,[string]$relative){
 if([string]::IsNullOrWhiteSpace($relative) -or $relative -match '(^/|^\\|^[A-Za-z]:|(^|/)\.\.(/|$))'){
   throw "Ruta sospechosa: $relative"
 }
 $path=[IO.Path]::GetFullPath((Join-Path $root $relative.Replace('/','\')))
 $prefix=[IO.Path]::GetFullPath($root).TrimEnd('\')+'\'
 if(-not $path.StartsWith($prefix,[StringComparison]::OrdinalIgnoreCase)){throw "Ruta fuera de lote"}
 return $path
}
$sources=@(Get-Content -LiteralPath (Join-Path $import "sources\INVENTARIO_SHA256.json") -Encoding UTF8 -Raw | ConvertFrom-Json)
$dlls=@(Get-Content -LiteralPath (Join-Path $import "dlls\MANIFEST_SHA256.json") -Encoding UTF8 -Raw | ConvertFrom-Json)
if($sources.Count -ne 255 -or $dlls.Count -ne 7){throw "Se esperaban 255 fuentes y 7 DLL."}
foreach($f in $sources){
 $p=Resolve-Safe $sourceRoot ([string]$f.path)
 Assert-Hash $p ([string]$f.sha256) ([string]$f.path)
}
foreach($f in $dlls){
 $p=Resolve-Safe $dllRoot ([string]$f.original_path)
 Assert-Hash $p ([string]$f.sha256) ([string]$f.original_path)
}
$projects=@(
 @{Name="SimuladorVolante";Source="simulador con volante";Proj="Codificar.vbproj";DllBase="simulador con volante";DLL=@("JoyApi.dll")},
 @{Name="ReceptorReproductor";Source="prueba de decodificacion receptor - nuevo mensaje/decodificar reproductor";Proj="decodificar.vbproj";DllBase="prueba de decodificacion receptor - nuevo mensaje/decodificar reproductor";DLL=@("GPSToolKit.NET.dll","SQLite.Designer.dll","System.Data.SQLite.dll")},
 @{Name="BancoMGL";Source="Banco de Prueba de Sensores/MGL - nuevo";Proj="MGL.vbproj";DllBase="Banco de Prueba de Sensores/MGL";DLL=@("Winsock Orcas.dll","System.Data.SQLite.dll")}
)
$results=@()
foreach($p in $projects){
 $from=Resolve-Safe $sourceRoot ($p.Source+"/a")
 $from=Split-Path -Parent $from
 $work=Join-Path $LabPath $p.Name
 Copy-Item -LiteralPath $from -Destination $work -Recurse -Force
 $bin=Join-Path $work "bin\Debug"
 New-Item -ItemType Directory -Path $bin -Force | Out-Null
 foreach($name in $p.DLL){
   $src=Join-Path $dllRoot ($p.DllBase.Replace('/','\')+"\bin\Debug\"+$name)
   if(-not(Test-Path -LiteralPath $src -PathType Leaf)){throw "DLL faltante: $src"}
   Copy-Item -LiteralPath $src -Destination (Join-Path $bin $name) -Force
 }
 if($p.Name -eq "BancoMGL"){
   if($IconZip){
     $srcIcon=Join-Path $import "icon\binarios\Banco de Prueba de Sensores\MGL - nuevo\chipicon.ico"
     Assert-Hash $srcIcon "1a5e5ecb0fc2f632d46399de281768cd69e16de2527598132bb10a1436128345" "icono MGL"
     Copy-Item -LiteralPath $srcIcon -Destination (Join-Path $work "chipicon.ico")
   }else{Write-Warning "MGL requiere IconZip para compilar."}
 }
 $projectFile=Join-Path $work $p.Proj
 [xml]$xml=Get-Content -LiteralPath $projectFile -Encoding UTF8 -Raw
 foreach($ref in @($xml.SelectNodes("//*[local-name()='Reference']"))){
   $hint=$ref.SelectSingleNode("./*[local-name()='HintPath']")
   if($null -eq $hint){continue}
   $name=(($ref.GetAttribute("Include") -split ",")[0].Trim())
   if(Test-Path -LiteralPath (Join-Path $bin ($name+".dll")) -PathType Leaf){
     $hint.InnerText="bin\Debug\"+$name+".dll"
   }
 }
 foreach($name in @("ManifestKeyFile","ManifestCertificateThumbprint","AssemblyOriginatorKeyFile")){
   foreach($n in @($xml.SelectNodes("//*[local-name()='$name']"))){
     [void]$n.ParentNode.RemoveChild($n)
   }
 }
 foreach($n in @($xml.SelectNodes("//*[local-name()='None']"))){
   if($n.GetAttribute("Include") -match '\.(pfx|snk|p12)$'){[void]$n.ParentNode.RemoveChild($n)}
 }
 foreach($name in @("GenerateManifests","SignManifests","SignAssembly")){
   foreach($n in @($xml.SelectNodes("//*[local-name()='$name']"))){$n.InnerText="false"}
 }
 $xml.Save($projectFile)
 $results += [pscustomobject]@{project=$p.Name;path=$projectFile;dlls=$p.DLL;status="prepared"}
}
$results | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $LabPath "PREPARACION.json") -Encoding UTF8
@("AGRO: laboratorio privado","255/255 fuentes validas SHA256","7/7 DLL validas SHA256",
  "Solo el vbproj de laboratorio fue modificado","VB.NET historico sin modificar",
  "No conectar GPS, CAN, motores, ni maquinaria") |
  Set-Content -LiteralPath (Join-Path $LabPath "LEER_PRIMERO.txt") -Encoding UTF8
Write-Host "Preparado: $LabPath (sin ejecucion de binarios)"
if(-not $Build){return}
$cmd=Get-Command MSBuild.exe -ErrorAction SilentlyContinue | Select-Object -First 1
$msbuildPath=$null
if($null -ne $cmd){$msbuildPath=$cmd.Source}
if(-not $msbuildPath){
 $legacy=Join-Path $env:WINDIR "Microsoft.NET\Framework\v4.0.30319\MSBuild.exe"
 if(Test-Path -LiteralPath $legacy -PathType Leaf){$msbuildPath=$legacy}
}
if(-not $msbuildPath){throw "No se encontro MSBuild.exe; instalar herramientas historicas."}
foreach($p in $projects){
 $work=Join-Path $LabPath $p.Name
 $proj=Join-Path $work $p.Proj
 $log=Join-Path $work "AGRO_build.log"
 & $msbuildPath $proj "/t:Build" "/p:Configuration=Debug" "/p:Platform=x86" "/p:GenerateManifests=false" "/p:SignManifests=false" "/v:normal" "/fl" ("/flp:logfile="+$log+";verbosity=diagnostic")
 Write-Host ($p.Name+": exit "+$LASTEXITCODE+"; log "+$log)
}
Write-Warning "Solo se intento compilar. No se ejecuto ningun EXE."
