# Interfaces históricas de simulación: observaciones estáticas

**Fuentes de los simuladores VB.NET originales:** conservadas en paquete privado externo al repositorio; este documento relata lo observado en ellas. **Banco nuevo de comprobación offline:** [tools/simulacion-offline](../../tools/simulacion-offline/README.md), integrado en main con 55/55 pruebas locales. [Estado actual](../ESTADO_ACTUAL.md).

La finalidad de este documento es diferenciar formatos observados del protocolo completo, que todavía requiere lectura exhaustiva y pruebas.

## Canal GPS (simulador con volante/Emisor.vb)

- Construcción de sentencia **$GPRMC**, por Concatenación.
- Latitud: grados + minutos decimales, hemisferio **S** en el simulador conservado.
- Longitud: grados + minutos decimales, hemisferio **W** en el simulador conservado.
- Velocidad: kilómetros/hora convertidos a **nudos** (factor histórico 1.9438444924573983).
- Curso: grados y fecha UTC; suma XOR GetChecksum entre el prefijo $ y el delimitador *.
- Final de línea **CRLF** y salida por **SerialPort2**.
- Los cálculos de trayectoria referencian los métodos directVincenty/inverseVincenty; no modificar esos métodos.

La nueva herramienta de entrada de pruebas crea NMEA válidos con fecha fija ficticia. **No reproduce el error numérico, filtrado ni detalles del modelo dinámico original.** Sirve únicamente para ensayar la lectura de datos.

## Canal de mensajes (histórico)

- En simulador con volante, SerialPort1 participa en la recepción y emisión de mensajes.
- En el ensamblado de mensajes aparecen los delimitadores **L ... Z** seguido de CRLF en una función y **L ... F** en otra. Los payloads hexadecimales tienen estructura compleja por cuerpo y módulo.
- Es prematuro afirmar un único protocolo de cable. No publicar un emulador CAN que envíe órdenes reales sin contrastar todos los casos.

## Canal autopiloto

- Simulador con volante usa SerialPort3 para interfaz de autopiloto. El manejador DataReceived lee líneas.
- La presencia de interfaz no prueba que el piloto funcione con la versión de AGRO que sigue instalada.

## Pruebas CAN / LAWICEL

- En mensajeria/emisor can/Form1.vb se ven secuencias S5, O, C y tramas ASCII que empiezan por T.
- En emisor USB algunos comandos equivalentes aparecen comentados y utiliza otro formato de escritura. **No unir esas variantes sin verificar**.
- Evitar conectar estos generadores a un CANUSB o una ECU. Primero producir y analizar solo archivos de texto sintéticos.

**Resultado de esta fuente histórica:** observaciones estáticas, no especificación estable del firmware. No hay pruebas por COM virtuales ni hardware real.
