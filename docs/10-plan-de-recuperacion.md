# Hoja de ruta de AGRO — preservación sin reescritura

**Actualizada a diciembre de 2026.** Consultar siempre el [estado real de `main`](ESTADO_ACTUAL.md) antes de interpretar una casilla pendiente. Esta hoja muestra el estado de `main` tras integrar los PR #1, #5, #8, #9 y #10. Un paso pendiente de **compilación/ensayo** no significa que falte el **código fuente**.

## M0. Custodia e identificación

- [x] Inventario inicial de `AGRO.rar` y diez variantes principales.
- [x] Localización de fuentes legibles de GPS, cinemática, mapas, sembradora, motores y gráficos.
- [x] Manifiestos de hashes y procedencia para el árbol VRT III recuperado.
- [ ] Garantizar una copia redundante adicional del archivo original bajo custodia de los titulares.
- [ ] Recibir y documentar esquemáticos, PCB y firmware cuando sus autores lo permitan.

## M1. Recuperación del código principal VRT III — **COMPLETADA COMO PRESERVACIÓN**

- [x] Incorporados `Principal.vb`, `Principal.Designer.vb`, `Principal.resx`.
- [x] Incorporados `computadora.sln`, `computadora.vbproj`, `My Project`, configuración y formularios.
- [x] Recuperados **32 archivos VB.NET**; el proyecto incluye 31 como `Compile`.
- [x] Incorporados **104 recursos gráficos originales** con manifiesto SHA-256.
- [x] Sanitizados dos valores de clave/IV TripleDES que se encontraban en `Principal.vb`.
- [x] Mantener fuera del repositorio bases de trabajo reales, certificados PFX y DLL de terceros.

Esta recuperación **no acredita que compile**, que el mecanismo de licencia funcione ni que la variante sea la utilizada efectivamente en campo. Véase [README de VRT III](../software/computadora-vbnet/vrt-iii/README.md).

## M2. Simuladores y protocolos

- [x] Inventariados **18 proyectos VB.NET de simuladores** en el archivo maestro y preservados en paquete privado.
- [x] Incorporado el banco **nuevo** Node.js de pruebas offline sintéticas GPS/NMEA, telemetría y CAN ASCII.
- [x] Documentadas estructuras históricas de telemetría de 90 cuerpos y 8 módulos; requieren contraste operativo.
- [ ] Incorporar los fuentes originales de los simuladores VB.NET después de revisión de datos y titularidad.
- [ ] Comparar las variantes de protocolo con los ejecutables históricos en VM y COM virtuales.
- [ ] Comparar diez variantes de la aplicación por algoritmos y documentar la usada en campo.
- [ ] Contrastar firmware, CAN y controles cuando exista material autorizado; sin conexión a maquinaria durante rescate.

## M3. Compilación reproducible

- [x] Recuperadas doce DLL históricas del proyecto principal, conservadas en paquete **privado separado**.
- [x] Documentadas referencias, arquitectura y pasos de compilación para VM Windows.
- [x] Preparados scripts PowerShell manuales, aún no probados en Windows.
- [ ] Preparar VM Windows con Visual Studio compatible y herramientas .NET Framework 4.5.1.
- [ ] Ejecutar preflight, MSBuild y registrar errores reales.
- [ ] Ensayar simuladores y datos ficticios sin actuadores.
- [ ] Documentar la reproducibilidad y los límites de precisión/seguridad.

## M4. Publicación y créditos

- [x] Consolidar los cinco PR históricos en `main`, sin perder fuentes ni recursos originales.
- [x] Publicar una descripción clara del contenido realmente recuperado y las limitaciones de uso.
- [x] Revisar preliminarmente secretos, recursos y materiales sensibles en el material incorporado.
- [x] **Repositorio público** desde diciembre de 2026 (visibilidad verificada).
- [x] **Software, gráficos y documentación de autoría propia: Sergio Bleynat, Apache License 2.0.**
- [ ] Identificar permisos de los materiales de terceros no incluidos, y completar atribución de hardware/firmware ajenos si se recuperan.
- [ ] Incorporar firmware, esquemáticos y otras variantes cuando estén disponibles y se verifique su procedencia y derechos.

**No son requisitos para la visibilidad pública**: conseguir que compile en un entorno moderno, reescribir los algoritmos, crear una UI nueva, instalar GitHub Actions ni recuperar todo el firmware. La falta de pruebas impide **operar maquinaria**, no documentar públicamente el proyecto histórico.
