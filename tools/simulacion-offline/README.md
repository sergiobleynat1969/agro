# Ensayos offline de AGRO: GPS y estructura CAN ASCII

Estas herramientas **nuevas** solo generan archivos y analizan cadenas. **No abren puertos COM/USB/CAN, no hacen networking y no controlan maquinaria**. No portan ni reescriben los algoritmos originales.

Requieren Node.js 20 o posterior, sin dependencias externas:

~~~bash
cd tools/simulacion-offline
npm test
npm run fixtures
~~~

La ejecución local de referencia finalizó con **8 pruebas aprobadas** (GPS y CAN).

## GPS sintético

El generador crea archivos de 40 sentencias `$GPRMC` a 5 Hz, con coordenadas y fecha de **ensayo ficticias**, NMEA XOR y terminación CRLF:

- `fixtures/straight.nmea`: avance recto.
- `fixtures/curve.nmea`: cambio progresivo de rumbo.
- `fixtures/stop.nmea`: detención.

Los datos GPS emulan únicamente el **formato de entrada**, NO el modelo cinemático tractor-sembradora ni la precisión Vincenty originales.

## Inspector pasivo de CAN ASCII

`src/slcan.mjs` inspecciona líneas de texto similares a las usadas por `mensajeria/emisor can/Form1.vb`, de forma totalmente offline:

- `S5`, `O` y `C` como ejemplos de comandos de un adaptador.
- Tramas `T` extendidas: identificador hexadecimal de 8 dígitos, longitud DLC 0–8 y datos hexadecimales de tamaño coherente.

Puede decodificar la **estructura**, pero **NO** el significado de los bytes de motores/sembradora ni un protocolo completo. El archivo `fixtures/slcan_ejemplo_sintetico.txt` es exclusivamente una secuencia de prueba. Nunca enviarlo al bus CAN ni a una ECU.

## Preparación para ensayos históricos

Los proyectos VB.NET originales están inventariados en `docs/simuladores/INVENTARIO_HISTORICO.md`. Las fuentes exactas y DLL separadas se entregan al autor en ZIP **privados**, no incluidos en GitHub. La rama contiene un script para verificar e importar en forma local los 255 archivos de código originales a `simuladores/historicos/`.

**Pendiente:** compilar los originales en VM Windows, configurar COM virtuales sin interfaces físicas, y comprobar compatibilidad y telemetría. No se ha efectuado esta integración.


## Inspector de mensajes AGRO de 90 cuerpos y 8 módulos

Se recuperó estáticamente el **formato de telemetría L…Z/F** al comparar el código original del simulador con volante y el receptor reproductor. Esta sección NO habla del formato CAN ASCII SLCAN de la sección anterior: son capas distintas.

- **Versión histórica solo cuerpos:** 90 cuerpos × 14 hex = 1260, más delimitadores L y Z = 1262 caracteres.
- **Versión completa:** 90 cuerpos × 14 hex + 8 módulos × 45 hex = 1620, más L y Z = 1622; el emisor agrega CRLF.
- El receptor completo exige 1623 caracteres después de leer una línea: el CR residual explicaría la diferencia de uno. El comportamiento exacto se verificará con COM virtuales.
- Otra rutina original emite L…F sin CRLF.

### Generar trazas sintéticas (no operativas)

~~~bash
npm run fixtures:telemetry
npm run inspect:telemetry -- fixtures/marcha.txt
npm run inspect:telemetry -- fixtures/sin_modulos.txt
npm test
~~~

Genera tres archivos ficticios: marcha, parada y solo cuerpos, veinte tramas por escenario. Los valores por cuerpo/módulo se crean con constantes de prueba, **no con la dinámica real de la sembradora ni con su firmware**. El inspector valida las longitudes y separa campos sin decidir dosis, cortes ni acciones. Ante un texto corrupto informa línea y error.

**Validación local realizada el 13/11/2026:** 18 pruebas en total (8 anteriores GPS/CAN + 10 nuevas de telemetría) aprobadas con Node.js 22.16.0; 20 tramas de marcha y 20 solo-cuerpos generadas y reconocidas (sin hardware). Ver explicación y referencias exactas al código histórico en [protocolo de telemetría](../../docs/simuladores/PROTOCOLO_TELEMETRIA_AGRO.md).

**No se implementó puente COM ni conexión a la máquina.** No publicar el inspector como reemplazo o simulador certificado del protocolo de campo.


### Fragmentación de la comunicación serie

También está disponible src/telemetry-stream.mjs. La clase AgroAsciiStream reconstruye, **solo en memoria**, mensajes L…Z/F cuando se reciben como fragmentos arbitrarios de caracteres; puede combinar variantes anteriores, descartar basura y resincronizarse tras una trama corrupta. No abre un puerto serie ni es un sustituto del receptor original.

Cinco pruebas adicionales cubren fragmentación, concatenación de formatos, errores, mensajes incompletos y límite de memoria. **Suite conjunta: 23/23 pruebas aprobadas localmente el 13/11/2026** con Node.js 22.16.0.

Las funciones solo validan forma y valores crudos. Se necesitarán capturas obtenidas exclusivamente en COM virtuales para comprobar la compatibilidad con el VB.NET original.


## Versión 0.3 — escenario integrado de 40 cuerpos ficticios

El nuevo módulo **src/scenario.mjs** crea series sincronizadas (ticks a 5 Hz) de GPS GPRMC sintético y tramas L…Z ficticias. Cada mensaje conserva la estructura de 90 slots y 8 módulos observada en el archivo histórico, pero solo **40 slots artificiales** tienen contadores distintos de cero; el modelo de la sembradora real no se ejecuta.

~~~bash
npm run scenario:straight
npm run scenario:curve
npm run scenario:stop
npm run scenario:lossy
node src/run-scenario.mjs curve 60 gap
npm test
~~~

Los escenarios **lossy** inyectan pérdidas y un carácter corrupto; **gap** provoca 4 contadores ficticios en cero. Se mejoró la resincronización de tramas incompletas en telemetry-stream.mjs. El resumen se imprime como JSON, sin COM, CAN, hardware ni red.

**Validación local 18/11/2026 (Node 22): 33/33 pruebas aprobadas.** Ver docs/simuladores/ENSAYOS_OFFLINE_2026-11-18.md. No equivale a haber probado el firmware ni haber compilado los simuladores históricos en Windows.
