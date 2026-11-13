# Laboratorio Windows de AGRO VRT III

Objetivo: **compilar el programa original sin reescribirlo**. Procedimiento manual, sin GitHub Actions ni automatizaciones en maquinaria.

## 1. Entorno

Trabajar únicamente en una **VM Windows aislada**, sin equipos CAN, sensores, motores, GNSS físico o sembradoras conectadas. Preparar Visual Studio/MSBuild que soporte VB.NET y el paquete de referencia **.NET Framework 4.5.1**, plataforma **x86**.

La rama que contiene los fuentes del PR #5 más recursos del PR #9 es:
**feat/recursos-vrt-iii-y-entorno-lab**.

~~~powershell
git fetch origin
git switch -c laboratorio-vrt-iii origin/feat/recursos-vrt-iii-y-entorno-lab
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

**Estado:** scripts entregados, todavía **no probados en Windows**. La integridad CRC y SHA-256 de las doce DLL se verificó mediante extracción estática del RAR. Ver también docs/compilacion/DEPENDENCIAS_VRT_III.md.
