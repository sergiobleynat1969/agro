# Protocolos NMEA, USB–CAN y comunicación de actuadores

## Evidencia de código por documentar
- `GPS.vb`: `decodificar()` y `GetChecksum()` y reconocimiento de sentencias como RMC y GSA.
- `Principal.vb`: uso de `SerialPort1` y `SerialPort2`. Correlacionar roles por variante.
- `Motores.vb` y `Sembradora.vb`: `codificar()` y `decodificar()`, coeficientes, estados y telemetría.
- Bancos de emisor/receptor, `lawicel` y `CANUSB` para contrastar tramas.

## Especificación pendiente
Por **cada trama** determinar, con referencias al fuente o a ensayos: ID, longitud, emisor, receptor, bytes, endianidad, signo, factor de escala, unidades, periodicidad, checksum si lo hay, manejo de errores, timeout y estado seguro.

Por cada sentencia **NMEA**: tipo, validación, campos, conversión de coordenadas, unidades, actualización de estado y tratamiento de mediciones inválidas.

| Identificador | Emisor/receptor | Formato | Unidades | Fuente y prueba |
|---|---|---|---|---|
| Por investigar | Por investigar | Por investigar | Por investigar | Por investigar |

**No inventar identificadores CAN, tasas de bus, cifras de latencia ni precisión.** Tampoco inferir que todas las placas usaban una misma versión del protocolo.
