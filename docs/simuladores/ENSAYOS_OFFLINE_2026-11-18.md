# Banco de escenarios integrado AGRO — GPS y telemetría, versión 0.3

**Informe histórico de versión 0.3:** ensayos offline realizados el 18/11/2026. **Estado actual:** el trabajo se integró en main y evolucionó a versión 0.4 con auditoría de sesiones y **55/55 pruebas verificadas nuevamente el 02/12/2026**. Este informe conserva los resultados propios de la versión 0.3 (33 pruebas). No hay integración con VB.NET o dispositivos. [Estado actual](../ESTADO_ACTUAL.md).

## Objetivo

Ejercitar conjuntamente el formato NMEA GPS y el encapsulado histórico de telemetría de sembradora L…Z a partir de datos ficticios reproducibles. Detectar fallos de framing, pérdida de mensajes y errores de resincronización antes de probar el software original en Windows.

No reimplementa la cinemática original, dosificación, lógica individual de cortes ni protocolo de órdenes a motores. **Todo el contenido agronómico es sintético**.

## Escenario base

- 60 muestras a 5 Hz (**11,8 s entre la primera y última muestra**).
- Un registro GPRMC con checksum XOR NMEA por tick.
- Una trama ASCII de telemetría por tick, con **90 slots** (14 caracteres hex cada uno) y **8 módulos** (45 hex por módulo), según el formato del simulador histórico analizado.
- **40 slots activos ficticios**, 50 en cero; no se afirma que el hardware real configure exactamente así los 40 cuerpos.
- En parada los contadores sintéticos pasan a cero; en curva la trayectoria GPS varía progresivamente el curso.
- Sin puertos COM, USB, CAN o red: procesamiento en memoria y JSON por stdout.

## Ejecución manual, sin GitHub Actions

Desde la rama `main` del repositorio:

~~~bash
cd tools/simulacion-offline
npm test
npm run scenario:straight
npm run scenario:curve
npm run scenario:stop
npm run scenario:lossy
~~~

Uso directo:

~~~bash
node src/run-scenario.mjs curve 60 normal
node src/run-scenario.mjs curve 60 lossy
node src/run-scenario.mjs curve 60 gap
~~~

- **normal**: sin anomalías inyectadas.
- **lossy**: pierde GPS en tick 13, pierde una telemetría en tick 20 y corrompe un carácter hexadecimal en tick 7.
- **gap**: en un tick, cuatro de los 40 slots dejan de presentar recuento, como ejemplo puramente ficticio y sin comando físico.

La API pura createScenario admite configurar ticks de pérdida, corrupción y anomalías ficticias. replayScenario fragmenta la cadena en cualquier tamaño y la entrega a AgroAsciiStream.

## Resultados locales del 18/11/2026

**Node.js v22.16.0 en Linux: 33/33 tests aprobados**, incluidos siete del escenario y dos regresiones de resincronización. No se ejecutó VB.NET histórico.

| Escenario | GPS válido | Telemetría recuperada | Observación |
|---|---:|---:|---|
| straight, 60 ticks | 60 | 60 | Sin anomalías |
| stop, 60 ticks | 60 | 60 | Contadores sintéticos pasan a cero |
| curve + lossy, 60 ticks | 59 | 58 | 1 GPS perdido, 1 telemetría ausente y 1 telemetría corrupta |
| gap, 60 ticks | 60 | 60 | 4 slots ficticios en cero durante un tick; sin errores de framing |

**Corrección del parser:** si una trama truncada es seguida por una nueva L, descarta el prefijo incompleto de inmediato. El payload analizado contiene solamente dígitos hexadecimales: una segunda L no es dato válido dentro de la trama.

## Limitaciones

1. No hay pruebas con datos reales, precisión agronómica ni física de máquina.
2. No está verificado que la tablet funcional en 2026 emplee exactamente la variante del formato estudiada.
3. No se valida semántica de alarmas, fertilizantes, acelerómetros, tiempos de reacción ni habilitaciones.
4. No se abrió un puerto COM ni hubo comunicación entre procesos históricos.
5. Próximo hito: compilar en VM Windows el simulador con volante y receptor históricos, inspeccionar la configuración real de NewLine/puertos y comparar sus salidas contra estas pruebas, siempre sin hardware.

Referencias: [protocolo de telemetría](PROTOCOLO_TELEMETRIA_AGRO.md), [banco offline](../../tools/simulacion-offline/README.md) y [auditoría v0.4](AUDITORIA_Y_REPLAY_OFFLINE_2026-11-18.md).
