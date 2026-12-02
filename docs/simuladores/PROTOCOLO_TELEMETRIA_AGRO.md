# Recuperación de estructura de telemetría L…Z y L…F

**Reconstrucción estática inicial: 13/11/2026. Estado documental: 02/12/2026.** El inspector y sus pruebas ya forman parte de `main` (PR #10 fusionado). El banco nuevo alcanzó **55/55 pruebas locales**; los **10 casos** de `telemetry.test.mjs` son un subconjunto y no representan la suite completa. Basada en los VB.NET originales del ZIP privado procedente de AGRO.rar. Esta estructura **no demuestra** que la máquina operativa en 2026 emplee exactamente la misma variante.

## Fuentes contrastadas

- historicos/simulador con volante/Emisor.vb: líneas 30–65, 809–829, 1772–1783 y 3110–3119.
- historicos/prueba de decodificacion receptor - nuevo mensaje/decodificar reproductor/receptor.vb: líneas 733–785, 939–1097 y 1403–1600.
- historicos/mensajeria/emisor can/emisor can/Form1.vb: líneas 60–90 y 240–260. **Es otro formato CAN ASCII, no el mismo mensaje L…Z.**

El simulador concatena **18 bloques** valor_ecus_cuerpo y **8 bloques** valor_ecus_modulo. El receptor interpreta hasta **90 cuerpos** y 8 módulos; cada bloque de cuerpos agrupa cinco sensores.

## Dos variantes observadas

| Formato | Hex en payload | Organización | Longitud sin salto |
|---|---:|---|---:|
| Solo cuerpos | 1260 | 90 × 14 | 1262 (L + datos + Z) |
| Cuerpos y módulos | 1620 | 90 × 14 + 8 × 45 | 1622 (L + datos + Z/F) |

La versión completa del Emisor genera L…Z seguida de CRLF; otra función genera L…F sin CRLF. El receptor comprueba longitud **1623** y Z en índice **1621**, hecho consistente con SerialPort.ReadLine cuando usa LF como delimitador y conserva CR. La configuración efectiva de NewLine debe comprobarse en Windows.

Los 1620 caracteres son **hexadecimal en texto serie**, no 1620 bytes de carga CAN. El adaptador SLCAN utiliza un encapsulado distinto.

## Distribución por cuerpo: 14 dígitos hexadecimales

| Campo del receptor | Ancho | Tratamiento confirmado |
|---|---:|---|
| Semillas totales | 3 | Entero bruto |
| Velocidad del cuerpo | 3 | Entero dividido por 100 |
| Totales D y M | 2 + 2 | Valores brutos |
| Índice C | 2 | Entero bruto |
| Sensores de fertilizante | 1 | Nibble compuesto; no inferir dos flags sin validar |
| Estado sensor de siembra | 1 | Entero, con chequeo 0–5 |

**Total = 14.** El inspector offline no reproduce promedios, índices agronómicos ni las decisiones de control del VB.NET original.

## Distribución por módulo: 45 dígitos hexadecimales

| Familia | Anchos |
|---|---|
| Cuatro pines de carga | 4 + 4 + 4 + 4 |
| Giros: siembra, fertilizantes en línea/lateral, cardán | 2 + 2 + 2 + 2 |
| Alturas de tolva: semilla, fertilizante en línea/lateral | 2 + 2 + 2 |
| Acelerómetro: X max/prom, Y max/prom, Z max/prom | 3 + 2 + 3 + 2 + 3 + 2 |

**Total: 16 + 14 + 15 = 45**, repetidos en los 8 módulos.

## Herramientas nuevas y límites

La carpeta tools/simulacion-offline/src/ contiene telemetry.mjs (inspector y generador sintético), generate-telemetry.mjs (marcha, parada, variante antigua) e inspect-telemetry.mjs (resumen de un archivo ASCII local). Hay **diez pruebas específicas** en test/telemetry.test.mjs, además de pruebas de flujo, sesión, GPS y exportación. [Informe v0.4](AUDITORIA_Y_REPLAY_OFFLINE_2026-11-18.md).

**No abren COM, USB, CAN ni redes. No son el firmware ni sustituyen al modelo agronómico original.**

Antes de declarar compatibilidad: compilar los dos proyectos históricos en VM Windows; registrar longitud real de los mensajes con valores normales; comprobar SerialPort.NewLine y compararlos a través de COM virtuales aislados; identificar variantes de firmware. Nunca transmitir tramas a controladores físicos durante la recuperación.
