# Protocolos NMEA, USB–CAN y comunicación de actuadores

## Evidencia de código por documentar
- `GPS.vb`: `decodificar()` y `GetChecksum()` y reconocimiento de sentencias como RMC y GSA.
- `Principal.vb`: uso de `SerialPort1` y `SerialPort2`. Correlacionar roles por variante.
- `Motores.vb` y `Sembradora.vb`: `codificar()` y `decodificar()`, coeficientes, estados y telemetría.
- Bancos de emisor/receptor, `lawicel` y `CANUSB` para contrastar tramas.

## Avance real: encapsulado serie del simulador histórico

El contraste estático del simulador con volante y del receptor VB.NET reveló mensajes **ASCII `L…Z` y `L…F`**, con **90 cuerpos × 14 caracteres hexadecimales** (1260 hex) y, en la variante completa, **8 módulos × 45 caracteres hexadecimales** (otros 360 hex). Eso explica formatos de **1262 y 1622 caracteres** sin salto de línea. El dato es **telemetría serie**, no un identificador ni carga de CAN. Los detalles y limitaciones están en [PROTOCOLO_TELEMETRIA_AGRO.md](simuladores/PROTOCOLO_TELEMETRIA_AGRO.md).

El banco nuevo inspecciona además tramas ASCII estilo LAWICEL/SLCAN de manera **pasiva**, sin controlar buses reales. No inferir que ese encapsulado describe el firmware de las placas. Véase [interfaces históricas](simuladores/INTERFACES_HISTORICAS.md) y [estado actual](ESTADO_ACTUAL.md).

## Especificación pendiente
Por **cada trama** determinar, con referencias al fuente o a ensayos: ID, longitud, emisor, receptor, bytes, endianidad, signo, factor de escala, unidades, periodicidad, checksum si lo hay, manejo de errores, timeout y estado seguro.

Por cada sentencia **NMEA**: tipo, validación, campos, conversión de coordenadas, unidades, actualización de estado y tratamiento de mediciones inválidas.

| Identificador | Emisor/receptor | Formato | Unidades | Fuente y prueba |
|---|---|---|---|---|
| Por investigar | Por investigar | Por investigar | Por investigar | Por investigar |

**No inventar identificadores CAN, tasas de bus, cifras de latencia ni precisión.** Tampoco inferir que todas las placas usaban una misma versión del protocolo.
