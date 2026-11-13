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
