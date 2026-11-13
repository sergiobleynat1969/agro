# Generador GPS sintético, completamente offline

Herramienta **nueva** para producir archivos de ensayo NMEA RMC; no es una migración del software AGRO ni un emulador completo de tractor, motores o CAN.

Requisitos: **Node.js 20+**, sin npm install ni dependencias. Ejecutar:

~~~bash
cd tools/simulacion-offline
npm test
npm run fixtures
~~~

Los tres archivos resultantes, en fixtures/, contienen 40 sentencias cada uno, 5 Hz, con latitud/longitud ficticia, fecha fija y checksum XOR NMEA. Escenarios: **straight** (recta), **curve** (cambio progresivo de rumbo) y **stop** (detención).

**Seguridad:** solo lee y escribe archivos. No abre puertos, sockets, USB, CAN ni interfaces de control. La geometría simple que genera puntos de prueba NO sustituye el modelo Vincenty ni los modelos tractor/sembradora del código VB.NET histórico.

El objetivo posterior es alimentar la entrada de un programa original restaurado a través de un par de COM virtuales dentro de una **VM sin maquinaria conectada** y comparar los estados visuales/diagnósticos.

El código fue contrastado con la estructura de mensajes de `simulador con volante/Emisor.vb`: $GPRMC, latitud/longitud, velocidad en nudos, curso, fecha, XOR y CRLF. No se infiere compatibilidad real hasta ejecutar el sistema.
