# AGRO — auditoría de sesión y cintas de reproducción (v0.4)

**Fecha del informe:** 18/11/2026. **Estado de integración a 02/12/2026:** este trabajo forma parte de `main` (PR #10 fusionado). Se ejecutó nuevamente `npm test` desde el paquete de v0.4 con Node.js 22: **55/55 pruebas aprobadas**. **Tipo de evidencia:** ejecución local de herramientas nuevas Node.js y lectura estática de fuentes históricos de AGRO.rar. No es una prueba con máquina, firmware, puerto COM real ni un build de VB.NET.

## Qué avanzó

Se incorporaron a tools/simulacion-offline/ los archivos:

- src/session-audit.mjs — controla la coherencia de una serie de eventos de laboratorio, tick a tick.
- src/run-audit.mjs — ejemplos de funcionamiento normal y fallas sintéticas.
- src/replay-tape.mjs — exporta canales ASCII y cronograma verificable con SHA-256.
- src/export-scenario.mjs — CLI que escribe cuatro archivos en un **directorio nuevo**, nunca reemplaza uno existente.
- test/session-audit.test.mjs y test/replay-tape.test.mjs — pruebas unitarias y de integración del laboratorio.

### Verificaciones implementadas

| Dominio | Comprobación | Alcance real |
|---|---|---|
| GPS | Estructura GPRMC, checksum XOR, UTC y límites de latitud/longitud | RMC sintético; no posición de campo |
| Continuidad | Ticks y marcas relativas a 5 Hz; desvíos de UTC | Solo metadatos del fixture |
| Mensajes del implemento | Longitud 1260/1620 hex, delimitadores, campos por cuerpo/módulo | Interpretación estructural, no firmware |
| Sensores | Cuerpo supuestamente inactivo con datos, caída de lecturas durante avance | Alertas ficticias, no diagnósticos de sensor real |
| Consistencia | GPS detenido con siembra ficticia, velocidad GPS vs. velocidad bruta por cuerpo | Comparación de ensayo, no cálculo de dosis |
| Manejo de fallos | Ausencia/corrupción de mensajes y máximo de errores reportados | Sin retransmisión, sin puerto serie |

**La telemetría L…Z/F no contiene por sí misma el tick ni la marca tMs de este laboratorio.** El apareamiento GPS/telemetría se realiza exclusivamente porque el *generador sintético* conoce la secuencia de eventos. No aplicar esta correlación a trazas reales sin una estrategia independiente de captura temporal.

## Cintas de reproducción

Un escenario exportado crea:

1. gps.nmea — GPRMC ASCII con CRLF.
2. telemetry.txt — mensajes L…Z ASCII con CRLF.
3. timeline.ndjson — un registro ficticio por tick: tMs, offsets y bytes de cada canal.
4. manifest.json — hashes SHA-256 y tamaños exactos de los tres archivos anteriores.

La cinta **no ejecuta** un COM virtual, ni transmite órdenes, ni simula controlador CAN.

~~~bash
cd tools/simulacion-offline
npm test
npm run audit:curve
npm run audit:lossy
node src/run-audit.mjs curve 60 time-drift
node src/run-audit.mjs stop 60 idle-contradiction
node src/export-scenario.mjs curve 60 fixtures/cinta-curva-nueva
~~~

El directorio de salida debe **no existir**. Las funciones están disponibles también como importaciones JavaScript, sin servicio web.

## Validación local

**Node.js v22.16.0; 55/55 pruebas pasaron.** Los escenarios de ejemplo de 60 ticks se ejecutaron offline:

- Normal (curva): 60 RMC y 60 tramas válidas; cero incidencias.
- Pérdida combinada: 1 GPS ausente, 1 trama ausente, 1 trama corrupta; 3 incidencias.
- Interrupción ficticia: 4 lecturas de cuerpo ausentes durante un tick de avance.
- Salto de UTC con XOR correcto: detectado.
- Checksum GPRMC inválido: detectado.
- Diferencia de velocidades: detectada.
- Siembra ficticia estando detenido: detectada.
- Cinta de curva de 10 ticks: cuatro archivos generados; manifest y hashes calculados.

**Estos datos son fixtures creados por el simulador nuevo. No constituyen un replay de una máquina real.**

## Evidencia de interoperabilidad en VB.NET original (solo análisis estático)

- simulador con volante/Emisor.vb, **líneas 822–829**: SerialPort1 lee mediante ReadExisting y escribe el canal de mensajes.
- Emisor.vb, **líneas 1079–1083**: agrega CRLF y transmite GPRMC por SerialPort2.
- Emisor.vb, **líneas 3438–3439**: SerialPort3 recibe una línea del canal autopiloto.
- prueba de decodificacion receptor - nuevo mensaje/decodificar reproductor/receptor.vb, **líneas 733–748**: SerialPort1 recibe con ReadLine, llama a decodificar y descarta el buffer de entrada.
- receptor.vb, **líneas 771–775**: comprueba longitud 1623 y delimitadores L/Z.
- receptor.vb, **línea 652**: ReceivedBytesThreshold = 1262 en Form1_Load.

**Riesgo de compatibilidad para los ensayos:** dado que el receptor usa ReadLine y después DiscardInBuffer, un envío en ráfaga podría ocasionar pérdida de mensajes adicionales que ya estén en el buffer. Es una **hipótesis a contrastar en Windows**, no un error demostrado de la máquina operativa. La diferencia de longitud 1262/1623 indica convivencia de variantes de formato; no mezclar ni alterar código histórico para «corregir» estas divergencias antes de medirlas.

## Próxima prueba en VM Windows

1. Importar los fuentes privados verificados con Import-AGRO-Simuladores.ps1; preparar copia de laboratorio con Prepare-AGRO-Simulator-Lab.ps1.
2. Compilar **simulador con volante** y **receptor reproductor**, ambos con el framework histórico requerido y sus DLL originales privadas.
3. Crear dos pares COM virtuales **exclusivamente dentro de la VM**, sin dispositivos físicos ni pasarela CAN. Reservar uno para GPS y otro para el canal de mensajes; dejar autopiloto desconectado.
4. Configurar manualmente los mismos baudrate, paridad y bits en extremos de cada par. No asumir que los índices SerialPort1/2 corresponden a COM1/COM2.
5. Empezar con **1 mensaje por vez**, esperando confirmación de recepción en los formularios; solo después probar 5 Hz y fragmentación. No enviar un archivo entero como una ráfaga al receptor histórico.
6. Registrar resultados separados: apertura de UI, envío GPS, recepción de mensaje, checksum, conteo y pérdidas, con muestras sintéticas exclusivamente.
7. Mantener snapshot, sin puertos USB/serie físicos, GPS real ni control de sembradora.

**Estado de publicación:** el PR #10 fue **fusionado en main y cerrado**. El repositorio es **público** (visibilidad confirmada el 02/12/2026) y las herramientas propias están bajo **Apache License 2.0**, con autoría original del proyecto atribuida a **Sergio Bleynat**. Continúa prohibido publicar DLL/firmware ajenos sin autorización o ejecutar el sistema en maquinaria. No se utiliza GitHub Actions.
