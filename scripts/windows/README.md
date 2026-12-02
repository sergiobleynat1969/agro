# Laboratorio Windows de AGRO VRT III

**Fuentes originales de Sergio Bleynat, publicadas bajo [Apache 2.0](../../LICENSE).** Las DLL históricas ajenas y los certificados privados siguen fuera del repositorio. Ninguna licencia reemplaza pruebas de seguridad funcional.

Objetivo: **compilar el programa original sin reescribirlo**. Procedimiento manual, sin GitHub Actions ni automatizaciones en maquinaria.

## 1. Entorno

**Importante: usar Visual Studio 2019 o anterior, NO Visual Studio 2022/2026 para este proyecto sin migrar.** Microsoft informa que VS 2022 y posteriores no compilan directamente proyectos que apunten a .NET Framework 4.0–4.5.1. Para AGRO (TargetFrameworkVersion v4.5.1), instalar Visual Studio 2019 con la carga **Desarrollo de escritorio de .NET**, más el **.NET Framework 4.5.1 Developer Pack** y MSBuild. El Developer Pack contiene las referencias de compilación; no confundirlo con el runtime .NET 4.8 que puede tener Windows 10.

- Guía Microsoft: https://learn.microsoft.com/en-us/dotnet/framework/install/versions-and-dependencies
- Developer Pack oficial: https://dotnet.microsoft.com/en-us/download/dotnet-framework/net451
- Windows 10 terminó su soporte general el 14/10/2025; reservarlo para VM de laboratorio con red restringida.

**La VM debería tener un snapshot tras instalar herramientas antes de ejecutar scripts o abrir proyectos históricos.** Si hace falta Internet para instalar herramientas, habilitarlo temporalmente y aislar la VM antes de trabajar con binarios históricos.



Trabajar únicamente en una **VM Windows aislada**, sin equipos CAN, sensores, motores, GNSS físico o sembradoras conectadas. Preparar Visual Studio/MSBuild que soporte VB.NET y el paquete de referencia **.NET Framework 4.5.1**, plataforma **x86**.

Los fuentes de VRT III y todos sus recursos del PR #5 y #9 **ya están en `main`**. No es necesario trabajar sobre los antiguos PR:

~~~powershell
git fetch origin
git switch -c laboratorio-vrt-iii origin/main
~~~

## 2. Auditoría estática

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\windows\Test-AGRO-Project.ps1
~~~

Se genera un JSON con elementos faltantes, referencias externas y advertencias de arquitectura. No compila ni ejecuta ninguna aplicación.

## 3. Copia de laboratorio

Extraer las **12 DLL recuperadas de AGRO.rar** en una carpeta privada fuera del repositorio, por ejemplo C:\AGRO\DLL. No incorporarlas a Git ni distribuirlas con la aplicación.

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\windows\Prepare-AGRO-Lab.ps1 -LegacyDllDirectory "C:\AGRO\DLL"
~~~

El script crea una copia nueva bajo TEMP, reconstruye las texturas y dos alias de nombres de skybox, copia las DLL indicadas y solo modifica **computadora.vbproj dentro de la copia** para corregir las rutas locales a DLL disponibles y excluir certificados no recuperados. No modifica los archivos VB.NET originales.

Archivos de resultado local:
- CAMBIOS_SOLO_LAB.txt — cambios limitados a la copia temporal.
- AGRO_preflight.json — elementos de proyecto, referencias y riesgos.
- DLL_IMPORTADAS_SOLO_LAB.csv — procedencia y SHA-256, cuando haya DLL.

## 4. Primer intento de compilación manual (opcional)

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\windows\Prepare-AGRO-Lab.ps1 -LegacyDllDirectory "C:\AGRO\DLL" -Build
~~~

El script crea **otra carpeta nueva** de laboratorio, nunca sobreescribe la anterior, intenta MSBuild y guarda AGRO_build.log. **No ejecuta el programa.** Cualquier tarea de build heredada debe ejecutarse solamente dentro de la VM aislada.

## 5. Revisión de errores

Revisar AGRO_preflight.json y AGRO_build.log. Si se comparten para diagnóstico, borrar primero rutas de usuario o datos sensibles. No remitir certificados, bases SQLite reales, claves, ejecutables ni DLL.

**Estado al 02/12/2026:** los scripts están integrados en main; todavía **no se probaron en Windows**. Los 31 archivos fuente declarados para compilación, los 3 RESX y los 21 Content están incluidos en GitHub. La integridad CRC y SHA-256 de las doce DLL se verificó mediante extracción estática del RAR. Ver también [inventario de las 12 DLL privadas](../../docs/compilacion/DEPENDENCIAS_VRT_III.md) y [estado general](../../docs/ESTADO_ACTUAL.md).
