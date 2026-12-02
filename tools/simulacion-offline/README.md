# AGRO: banco de simulación offline — versión 0.4

**Código nuevo incluido en el repositorio público [AGRO](https://github.com/sergiobleynat1969/agro), bajo [Apache License 2.0](../../LICENSE), con copyright del proyecto en [NOTICE](../../NOTICE).** No controla dispositivos.

**Integrado en main (PR #10 fusionado).** A fecha 02/12/2026, el paquete v0.4 pasó **55 de 55 pruebas** ejecutadas nuevamente con Node.js 22. Las herramientas nuevas solo procesan datos ficticios y archivos; **no** reproducen el firmware histórico, el modelo de control ni la cinemática exacta. Véase [estado del proyecto](../../docs/ESTADO_ACTUAL.md).

Este generador NO reemplaza el simulador VB.NET ni sus algoritmos. Produce exclusivamente entradas ficticias repetibles. No abre puertos ni sockets.

```
npm test
npm run fixtures
```

Escenarios: recta, curva y detención. 40 sentencias de tipo `$GPRMC` en cada archivo, a 5Hz (estilo del emisor original). Fecha UTC fija de prueba, coordenadas ficticias, checksum NMEA XOR y cierre CRLF.

**La geometría de este generador no pretende reproducir la dinámica tractor/implemento de AGRO ni demostrar precisión agronómica.**

## Telemetría L...Z/F (reconstrucción de estructura)

Basado en el simulador con volante y receptor históricos, sin transmitir a dispositivos: 90 cuerpos (14 hex c/u), 8 módulos (45 hex c/u), variantes solo cuerpos y completas.

  npm run fixtures:telemetry
  npm run inspect:telemetry -- fixtures/marcha.txt
  npm test

Contiene además src/telemetry-stream.mjs para reconstruir mensajes fragmentados de capturas ASCII offline. NO emula el firmware y NO ejecuta la computadora agrícola. **En la etapa inicial** se habían aprobado 23 pruebas; la suite actual de la versión 0.4 contiene **55/55 aprobadas**.

El script scripts/windows/Prepare-AGRO-Simulator-Lab.ps1 prepara en VM Windows tres proyectos históricos desde los tres ZIP privados, verifica hashes y no los ejecuta. Este script NO fue probado todavía en Windows.


## Versión 0.3 — escenarios offline integrados (18/11/2026)

Genera GPS GPRMC y tramas L...Z ficticias con 40 posiciones activas
dentro de 90 slots del formato histórico. No abre COM, USB, CAN ni red.

    npm test
    npm run scenario:straight
    npm run scenario:curve
    npm run scenario:stop
    npm run scenario:lossy
    node src/run-scenario.mjs curve 60 gap

Validación local Node.js 22: 33/33 pruebas aprobadas. Son ensayos de formato
y pérdidas/corrupción, NO de cinemática, firmware o precisión en campo.


## Versión 0.4 — auditoría de sesión y cintas de reproducción offline (18/11/2026)

`src/session-audit.mjs` audita, por **tick ficticio**, continuidad temporal, integridad
de NMEA GPRMC, GPS ausente o inválido, tramas de telemetría ausentes o corruptas,
lecturas en cuerpos inactivos, interrupciones de lectura en movimiento, semillas
registradas al detenerse y diferencias entre velocidades. Los identificadores
de tick y marcas `tMs` **existen únicamente en el fixture**, no en el formato
histórico `L...Z`; por eso la auditoría NO certifica sincronismo de un registro
real ni comportamiento de firmware.

~~~bash
npm test
npm run audit:straight
npm run audit:curve
npm run audit:stop
npm run audit:lossy
npm run audit:gap
node src/run-audit.mjs curve 60 time-drift
node src/run-audit.mjs curve 60 speed-mismatch
node src/run-audit.mjs stop 60 idle-contradiction
~~~

`src/replay-tape.mjs` y `src/export-scenario.mjs` exportan una **cinta de ensayo**
para futura reproducción solo por COM virtuales, **sin transmitir nada**:
`gps.nmea`, `telemetry.txt`, `timeline.ndjson` (offsets/longitudes/ticks ficticios)
y `manifest.json` con SHA-256 de cada canal.

~~~bash
node src/export-scenario.mjs curve 60 fixtures/cinta-curva-nueva
~~~

**El directorio de salida debe ser nuevo:** la herramienta no sobrescribe
escenarios existentes. No alimentar controladores CAN, actuadores ni maquinaria
con los archivos generados. Una futura herramienta COM necesitará autorización,
aislamiento y validación adicional.

**Validación local:** 55/55 pruebas con Node.js v22.16.0 en Linux, sin
GitHub Actions. No se ha probado compilación de proyectos VB.NET en Windows.
Consultar el informe real [AUDITORIA_Y_REPLAY_OFFLINE_2026-11-18.md](../../docs/simuladores/AUDITORIA_Y_REPLAY_OFFLINE_2026-11-18.md).
