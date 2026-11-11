# Simuladores, herramientas y ensayos históricos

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

Los ensayos históricos se diferencian de las pruebas nuevas que se realicen en simulación.
