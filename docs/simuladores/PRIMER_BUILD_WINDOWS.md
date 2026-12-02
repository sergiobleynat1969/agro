# Primer build manual de los simuladores VB.NET históricos AGRO

**Estado al 02/12/2026:** los 18 proyectos originales siguen en ZIP privado; el banco Node.js NUEVO sí está en main con 55/55 pruebas locales verificadas. **Este script y estos proyectos no fueron compilados ni probados en Windows**. [Estado actual del repositorio](../ESTADO_ACTUAL.md).

**No ejecutar en maquinaria ni en una notebook que esté conectada a adaptadores CAN, GPS o controladores.** Usar VM Windows aislada y snapshot.

## Hallazgo de versiones

Las soluciones históricas de los tres proyectos prioritarios declaran **Visual Studio 2010 (Solution Format 11.00)**, **.NET Framework 4.0** y **plataforma x86**. Esto es diferente del proyecto de la computadora principal VRT III (.NET Framework 4.5.1, ToolsVersion 12.0). El instalador original de VB.NET/Visual Studio que conserve el autor puede ser muy útil para uno o ambos entornos.

### Primera secuencia, sin ejecutar los programas

1. Obtener los tres ZIP privados del archivo de rescate: **fuentes**, **DLL de simuladores** e **ícono MGL**, más el repositorio AGRO (`main`, con PR #10 ya fusionado).
2. Hacer snapshot de la VM con Visual Studio/.NET 4.0 y targeting pack compatibles.
3. Expandir los ZIP en C:\AGRO\originales y copiar los proyectos que se van a compilar a C:\AGRO\laboratorio. **No editar directamente los archivos originales ni el RAR**.
4. Copiar las DLL **de cada versión**, no reemplazarlas con las de otros proyectos.
5. En los archivos vbproj **solo de laboratorio**, corregir HintPath a las DLL copiadas y **deshabilitar la firma ClickOnce** que referencia PFX ausentes.
6. Abrir y compilar, preferentemente por separado y sin iniciar depuración, cada vbproj en este orden:

| Orden | Archivo VB.NET del ZIP | DLL privadas | Recurso adicional |
|---|---|---|---|
| 1 | simulador con volante/Codificar.vbproj | JoyApi.dll | ninguno |
| 2 | prueba de decodificacion receptor - nuevo mensaje/decodificar reproductor/decodificar.vbproj | GPSToolKit.NET.dll, SQLite.Designer.dll, System.Data.SQLite.dll | ninguno |
| 3 | Banco de Prueba de Sensores/MGL - nuevo/MGL.vbproj | Winsock Orcas.dll, System.Data.SQLite.dll (**versión MGL**) | chipicon.ico del ZIP privado separado |

**MGL - nuevo/MGL.sln** contiene una referencia histórica adicional al proyecto de instalación **Setup3.vdproj**, que no se recuperó en el lote textual. Para la compilación funcional inicial, abrir **MGL.vbproj** directamente. La recuperación de Setup3 será una etapa separada. Los archivos de instalador Setup3.exe/MSI no deben ejecutarse en esta fase.

### Qué registrar

- Edición y versión exacta de Visual Studio/MSBuild y .NET Framework targeting pack.
- Configuración **Debug|x86**, mensajes de error/advertencia con archivo y línea.
- Hash de las DLL efectivamente copiadas (ver documento DEPENDENCIAS_HISTORICAS.md).
- Resultado por proyecto: apertura en IDE, compilación, carga de dependencias y arranque de UI **son cuatro validaciones distintas**.
- Registros de compilación, tras borrar rutas personales del sistema operativo.

### Lo que aún NO debe hacerse

- No utilizar puertos COM reales ni CANUSB, ni abrir el autopiloto.
- No enviar tramas SLCAN a hardware; la herramienta nueva de pruebas incorporada a main solo **analiza texto**, no transmite.
- No ejecutar EXE antiguos descargados ni instaladores MSI/setup.
- No publicar las DLL de terceros o firmware sin revisar licencias.
- No confundir las trayectorias ficticias del generador Node.js con validaciones de la precisión de AGRO.

Los primeros ensayos funcionales serán **por COM virtuales dentro de la VM**, con datos falsos y sin dispositivos externos; su integración todavía no se ha ejecutado.


## Preparación automatizada pero local (sin ejecutar los simuladores)

Se agregó **scripts/windows/Prepare-AGRO-Simulator-Lab.ps1** en `main` (incorporado por PR #10). Evita copiar a mano las bibliotecas equivocadas (hay distintas versiones de SQLite). Se ejecuta exclusivamente dentro de **VM Windows aislada**.

Ejemplo en PowerShell desde la raíz del repositorio:

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\windows\Prepare-AGRO-Simulator-Lab.ps1 -SourcesZip "C:\AGRO\AGRO_simuladores_historicos_fuentes_privados.zip" -DllZip "C:\AGRO\AGRO_simuladores_DLL_privadas.zip" -IconZip "C:\AGRO\AGRO_icono_original_MGL_privado.zip"
~~~

- Verifica SHA-256 de **255 archivos de código** y **7 DLL**.
- Construye tres carpetas independientes: SimuladorVolante, ReceptorReproductor y BancoMGL.
- Incluye chipicon.ico solo si se proporciona el ZIP privado y valida su hash.
- Cambia rutas de HintPath y quita certificados de firma **solo en los proyectos copiados**, sin alterar VB.NET.
- Registra PREPARACION.json y LEER_PRIMERO.txt.
- **No compila por defecto**. Con el parámetro -Build intenta MSBuild para los tres proyectos, generando un AGRO_build.log por proyecto. No ejecuta EXE.

**Estado:** script escrito y revisado estáticamente, **no probado en una VM Windows real**. Hacer snapshot antes de ejecutarlo y no instalar dependencias desde fuentes desconocidas. No redistribuir las DLL de los ZIP privados.

## Banco offline de protocolo para preparar la integración

Mientras se reconstruye Visual Studio, tools/simulacion-offline incorpora:
- NMEA sintético de recta, curva y parada.
- Inspector pasivo CAN ASCII (LAWICEL).
- Inspector de telemetría L…Z/F de **90 cuerpos y 8 módulos**.
- Reconstrucción de mensajes fragmentados en memoria (sin puertos).
- **55 pruebas Node.js aprobadas nuevamente el 02/12/2026**, que comprueban sintaxis y manejo de errores, no algoritmos agronómicos ni firmware.

Leer docs/simuladores/PROTOCOLO_TELEMETRIA_AGRO.md antes de comparar mensajes reales. Ningún puente COM, hardware, motor ni piloto se ha utilizado.
