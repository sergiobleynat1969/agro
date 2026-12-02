# Simuladores históricos y banco nuevo de ensayos AGRO

**Autor del desarrollo histórico propio: Sergio Bleynat.** El banco nuevo de Node.js incorporado a GitHub se distribuye bajo [Apache 2.0](../LICENSE). Los proyectos VB.NET originales inventariados en ZIP privado **no se publican todavía**, ni se incluyen los componentes ajenos de Lawicel/CANUSB.

**Situación real:** el archivo maestro permitió recuperar **18 proyectos VB.NET y 255 archivos textuales**, preservados en un ZIP privado **fuera de main**. En GitHub sí está el [banco NUEVO Node.js](../tools/simulacion-offline/README.md), con NMEA, telemetría L…Z/F, inspección de CAN ASCII y auditoría de escenarios sintéticos: **55/55 pruebas locales verificadas el 2/12/2026**. Las pruebas no equivalen a ejecutar los simuladores originales o el firmware.

Véase [inventario de los originales](simuladores/INVENTARIO_HISTORICO.md) y [auditoría v0.4](simuladores/AUDITORIA_Y_REPLAY_OFFLINE_2026-11-18.md).

## Familias encontradas en AGRO.rar
| Nombre de carpeta o proyecto | Interpretación inicial |
|---|---|
| `simulador con volante` | Simulación/entrada mediante volante |
| `Banco de Prueba de Sensores`, variantes MGL | Ensayo de sensores |
| `prueba de decodificacion emisor` y `receptor` | Emisión e interpretación de mensajes |
| `mensajeria`, `mensajeria - receptor` | Pruebas de comunicación |
| `emisor USB` | Envíos por interfaz USB |
| `lawicel`, `CANUSB` | Ejemplos/herramientas posiblemente de terceros; revisar autoría |
| `Numerador` | Utilidad cuya finalidad precisa debe verificarse |
| `Licenciador` | No publicar inicialmente; auditar licencias y secretos |

Los autores recuerdan simuladores de GPS, red de sensores y dinámica. **La presencia de estas familias no demuestra que cada simulador esté completo, ni que funcione en Windows actual.**

## Laboratorio recomendado
1. Elegir y congelar una variante; registrar SHA-256.
2. VM Windows aislada con .NET y puertos emulados; sin conexión a actuadores.
3. Capturar entradas sintéticas NMEA/CAN y salidas observadas.
4. Ensayar trayectorias rectas, curvas, cambio de zona de prescripción, no-work y superposición.
5. Probar mensajes corruptos, pérdida de GPS y pérdida de CAN.
6. Publicar datos ficticios reproducibles, resultados y límites de validez; nunca mapas de lotes privados sin autorización.

Los ensayos históricos se diferencian de las pruebas nuevas del banco de simulación; **los originales VB.NET no se compilaron aún en Windows**.
