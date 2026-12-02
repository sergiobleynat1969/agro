# Recuperación de simuladores y emuladores históricos AGRO

**Auditoría estática del 13/11/2026; estado de GitHub actualizado el 02/12/2026.** Origen exclusivo: AGRO.rar aportado por el autor. **No se han ejecutado los proyectos históricos ni sus EXE.**

## Hallazgo documentado

Se extrajeron **255 archivos textuales originales** (3.515.816 bytes), con **18 proyectos VB.NET**: ninguno presenta referencias Compile ausentes dentro de su respectivo árbol restaurado. El ZIP privado conserva rutas originales y el inventario SHA-256 de cada archivo. **Esos 255 archivos de los simuladores históricos todavía no están en main:** los archivos fuente se ofrecen al autor en ZIP privado hasta revisar rutas antiguas, secretos y derechos de terceros.

| Familia en AGRO.rar | Proyectos | Evidencia funcional del código |
|---|---:|---|
| simulador con volante | 1 | Emisor.vb (145.213 B): genera NMEA **$GPRMC**, checksum XOR, cinemática de trayectorias, lectura de volante/acelerador mediante JoyApi, puertos COM separados para GPS, mensajería y autopiloto. Incluye modo de teclado. |
| Banco de Prueba de Sensores | 5 | MGL, MGL - nuevo, MGL2, MGL3, MGL4: interfaz de medición, series temporales, SerialPort, gráficas de conteo de semillas. MGL2/3/4 tienen Form1.vb con SHA-256 idéntico. |
| prueba de decodificacion receptor - nuevo mensaje | 3 | receptor, receptor lector y receptor reproductor; recepción y análisis de mensajes, registros SQLite, múltiples métricas de surcos/módulos. |
| prueba de decodificacion emisor - motores | 1 | Emisor de mensajes y pruebas de decodificación con SerialPort. |
| prueba de decodificacion receptor - MOTORES prueba nuevo - CAN | 1 | Variante específica para analizar mensajes de motores. |
| prueba de decodificacion receptor - SEMBRADORA prueba nuevo - CAN | 1 | Variante específica para ensayos de sembradora. |
| prueba de decodificacion EMISOR - motores prueba nuevo - CAN | 1 | Envío y construcción de mensajes, interfaz serie. |
| emisor USB | 1 | Form1.vb con rutinas de envío serie; algunos comandos históricos CAN aparecen comentados. |
| mensajeria | 3 | Emisor serie, Numerador y otro proyecto auxiliar; en emisor CAN aparecen comandos ASCII S5/O/C y tramas T. |
| mensajeria - receptor | 1 | Receptor serie mínimo para visualización y pruebas. |

**18 proyectos en total.** Los 255 archivos son **fuentes, formularios, RESX, configuraciones, soluciones y metadatos de texto**; no son ejecutables.

Fuera de este lote quedaron **CANUSB** (ejemplo y bibliotecas FTDI) y **lawicel** por ser material potencialmente de terceros, además de controladores, EXE, DLL, bases SQLite reales, certificados PFX, artefactos bin/obj y archivos de licencia.

## Diferencias y precauciones

- **JoyApi** es dependencia explícita de simulador con volante. Su archivo vbproj contiene una ruta antigua fuera del proyecto.
- El banco MGL referencia **Winsock Orcas** mediante ruta absoluta antigua y System.Data.SQLite. El DLL no forma parte del ZIP.
- Receptor/lector/reproductor usan **SciCom.GPSToolKit**, SQLite.Designer y System.Data.SQLite; versiones históricas requieren auditoría de licencia y compilación real.
- Algunas utilidades tienen marcadores antiguos vacíos (por ejemplo ApplicationEvents.vb de 3 bytes); conservar tal cual y no interpretarlos como algoritmos completos.
- No confundir **mensajes serie del simulador** con comandos compatibles con un controlador CAN real. Son varias capas/protocolos diferentes que deben documentarse antes de emularse.
- El código histórico puede contener puertos, rutas personales y parámetros de épocas distintas. Mantener **esos proyectos históricos adicionales** en custodia privada hasta inspección y saneamiento de configuración; preservar por separado el original con hash.
- No se comprobó que estas versiones coincidan exactamente con la tablet operativa de 2026.

## GPS histórico: evidencia de fuente

En simulador con volante/Emisor.vb, el método codificar_GPS ensambla **$GPRMC** con latitud/longitud, velocidad en nudos, curso, fecha UTC y un checksum GetChecksum de XOR, y lo envía por **SerialPort2** con CRLF. El mismo Emisor.vb utiliza **SerialPort1** para mensajes del implemento y **SerialPort3** para autopiloto. El control del volante se obtiene por JoyApi y existe un modo con las flechas del teclado.

Las rutinas emplean Vincenty en su simulación histórica. **Ese algoritmo original no se toca ni se reemplaza.**

## Siguiente secuencia de recuperación

1. **Entorno original:** compilar el proyecto simulador con volante con VS y sus DLL de época; usar VM aislada sin puertos COM conectados.
2. **GPS sin hardware:** usar la herramienta autónoma tools/simulacion-offline para generar ficheros NMEA reproducibles de recta, curva y detención; validar checksum y timing. **No se transmite a puertos seriales.**
3. **Receptor:** compilar la variante receptor reproductor, resolver SciCom.GPSToolKit y SQLite en carpeta de laboratorio; comparar con la versión lector.
4. **Sensores:** compilar MGL - nuevo y comparar contra MGL clásico y MGL2; reproducir un tren sintético de eventos solo después de verificar el formato real.
5. **CAN:** documentar gramática exacta, framing y posibles cambios entre emisor/receptor. Crear un analizador offline de capturas **antes** de cualquier adaptador virtual.
6. **Integración:** conectar procesos únicamente por pares de COM virtuales aislados y validar con escenarios sintéticos: recta, curva, parada, pérdida GPS, mensajes incompletos, 40 cuerpos y dosis variables. **No conectar actuadores.**

## Estado y limitaciones

**No confundir:** el programa principal VRT III **sí tiene sus 32 archivos VB.NET en GitHub**, mientras que este documento describe los **18 proyectos de simuladores históricos** preservados en ZIP privado. El [banco NUEVO de simulación](../../tools/simulacion-offline/README.md) es código separado e incorporado a main. Véase [estado actual](../ESTADO_ACTUAL.md).

**Comprobado:** lectura íntegra de 255 fuentes, existencia de 18 vbproj con sus Compile, comparación de 5 bancos MGL y preparación de los primeros fixtures NMEA. **La suite nueva completa de Node.js, integrada a main en el PR #10, tiene 55/55 pruebas verificadas de nuevo el 02/12/2026**.

**No comprobado:** compilación histórica, funcionamiento GUI/joystick, compatibilidad de DLL, simulador CAN operativo ni conexión entre procesos.

El ZIP de recuperación es un artefacto privado, no un release público ni una licencia de redistribución.
