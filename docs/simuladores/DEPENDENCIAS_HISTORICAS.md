# Dependencias originales para simular AGRO

**Verificación estática del 13/11/2026.** Extraje desde `AGRO.rar` siete archivos DLL específicos del ecosistema de simulación, conservando cada procedencia en **paquete privado** fuera de GitHub.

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
2. Importar los proyectos originales mediante `scripts/windows/Import-AGRO-Simuladores.ps1` desde el ZIP privado de fuentes.
3. Colocar cada DLL **solo en la copia del proyecto correspondiente**, nunca en GitHub ni en la carpeta de la aplicación de campo.
4. Intentar compilar primero `simulador con volante`, después `decodificar reproductor` y finalmente `MGL - nuevo`.
5. Registrar versiones, arquitectura, archivos ausentes y errores de compilación sin acceder a GPS/volantes/puertos físicos.

## Límites

No se incluyen drivers FTDI, firmware, CANUSB de terceros, PFX, datos reales de clientes, EXE ni bases SQLite del historial. Ninguna comprobación actual garantiza compatibilidad binaria o funcional.
