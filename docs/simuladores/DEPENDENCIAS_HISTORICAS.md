# Dependencias originales para simular AGRO

**Verificación estática original: 13/11/2026. Actualización editorial: 02/12/2026.** Este documento trata las DLL de los **simuladores VB.NET originales**, no las 12 DLL de la aplicación principal VRT III. **Los 18 proyectos originales y sus siete DLL aquí inventariadas siguen fuera de GitHub.** Véase [estado actual](../ESTADO_ACTUAL.md). Extraje desde `AGRO.rar` siete archivos DLL específicos del ecosistema de simulación, conservando cada procedencia en **paquete privado** fuera de GitHub.

| Familia | DLL del archivo histórico | SHA-256 (prefijo) |
|---|---|---|
| simulador con volante | `JoyApi.dll` | `298570f7a3bd9965` |
| Banco de Prueba de Sensores/MGL | `Winsock Orcas.dll` | `77549a61db26f7a1` |
| Banco de Prueba de Sensores/MGL | `System.Data.SQLite.dll` | `b0a476279c712392` |
| receptor reproductor | `GPSToolKit.NET.dll` | `60fe7b21aabfeb65` |
| receptor reproductor | `SQLite.Designer.dll` | `7cd162129acbbe9c` |
| receptor reproductor | `System.Data.SQLite.dll` | `a1bea04def81135d` |
| emisor USB | `System.Data.SQLite.dll` | `1747488a15150592` |

**Atención:** encontramos **tres versiones binarias diferentes** de `System.Data.SQLite.dll`, según el subsistema. No reemplazar automáticamente la de un proyecto por la de otro. Los archivos completos y SHA-256 están en el manifiesto privado adjunto al ZIP.

Los tres receptores (lector, reproductor y decodificador) incluyen copias de `GPSToolKit.NET.dll` y `SQLite.Designer.dll`. Las cinco variantes MGL incluyen Winsock Orcas y SQLite. `JoyApi.dll` aparece también en varias variantes de la computadora central.

La extracción de bytes y el tamaño se verificaron desde el RAR y los siete archivos se incluyeron en un ZIP con comprobación de CRC. **No se ejecutaron, cargaron en .NET ni redistribuyeron públicamente**. Auditar sus licencias y dependencias nativas antes de cualquier distribución.

## Uso solo en laboratorio

1. Instalar una **VM Windows aislada** con el Visual Studio histórico compatible.
2. Importar los proyectos originales mediante [`scripts/windows/Import-AGRO-Simuladores.ps1`](../../scripts/windows/Import-AGRO-Simuladores.ps1) desde el ZIP privado de fuentes.
3. Colocar cada DLL **solo en la copia del proyecto correspondiente**, nunca en GitHub ni en la carpeta de la aplicación de campo.
4. Intentar compilar primero `simulador con volante`, después `decodificar reproductor` y finalmente `MGL - nuevo`.
5. Registrar versiones, arquitectura, archivos ausentes y errores de compilación sin acceder a GPS/volantes/puertos físicos.

## Límites

No se incluyen drivers FTDI, firmware, CANUSB de terceros, PFX, datos reales de clientes, EXE ni bases SQLite del historial. Ninguna comprobación actual garantiza compatibilidad binaria o funcional.


## Descubrimiento del proyecto MGL (icono y framework)

Los tres proyectos prioritarios para la primera etapa son **VB.NET para .NET Framework 4.0 y plataforma x86** (independientemente del ejecutable principal VRT III, que apunta a .NET 4.5.1):

| Proyecto | Framework | Plataforma | Firma histórica |
|---|---|---|---|
| simulador con volante / Codificar.vbproj | v4.0 | x86 | decodificar_TemporaryKey.pfx |
| decodificar reproductor / decodificar.vbproj | v4.0 | x86 | decodificar_TemporaryKey.pfx |
| MGL - nuevo / MGL.vbproj | v4.0 | x86 | MGL_TemporaryKey.pfx |

**Los PFX están excluidos intencionalmente**; al compilar una copia de laboratorio hay que desactivar firma de manifiestos y eliminar las referencias a esos certificados únicamente en la copia, sin alterar el proyecto histórico.

Además, **MGL - nuevo** referencia el recurso chipicon.ico, hallado completo en su directorio original de AGRO.rar (5.430 bytes; SHA-256 1a5e5ecb0fc2f632d46399de281768cd69e16de2527598132bb10a1436128345). Está conservado en un ZIP privado independiente, no en el lote de 255 archivos textuales. Debe copiarse a la raíz del proyecto MGL antes de compilarlo.

Todos los ensamblados aquí nombrados aparecieron en carpetas de ejecución históricas, y se extrajeron sin ejecutarlos. Ninguna DLL se incorporó a GitHub.
