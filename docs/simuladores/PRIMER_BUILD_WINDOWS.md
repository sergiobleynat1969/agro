# Primer build manual de los simuladores AGRO

**No ejecutar en maquinaria ni en una notebook que esté conectada a adaptadores CAN, GPS o controladores.** Usar VM Windows aislada y snapshot.

## Hallazgo de versiones

Las soluciones históricas de los tres proyectos prioritarios declaran **Visual Studio 2010 (Solution Format 11.00)**, **.NET Framework 4.0** y **plataforma x86**. Esto es diferente del proyecto de la computadora principal VRT III (.NET Framework 4.5.1, ToolsVersion 12.0). El instalador original de VB.NET/Visual Studio que conserve el autor puede ser muy útil para uno o ambos entornos.

### Primera secuencia, sin ejecutar los programas

1. Obtener los tres ZIP privados del archivo de rescate: **fuentes**, **DLL de simuladores** e **ícono MGL**, más el repositorio AGRO (este PR).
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
- No enviar tramas SLCAN a hardware; la herramienta de pruebas de este PR solo **analiza texto**, no transmite.
- No ejecutar EXE antiguos descargados ni instaladores MSI/setup.
- No publicar las DLL de terceros o firmware sin revisar licencias.
- No confundir las trayectorias ficticias del generador Node.js con validaciones de la precisión de AGRO.

Los primeros ensayos funcionales serán **por COM virtuales dentro de la VM**, con datos falsos y sin dispositivos externos; su integración todavía no se ha ejecutado.
