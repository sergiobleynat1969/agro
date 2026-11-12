# AGRO — Computadora agrícola de precisión (archivo histórico)

> **Estado: recuperación y documentación privada.** Este repositorio aún no publica el código fuente histórico, el firmware ni los diseños electrónicos. El proyecto no está compilado, auditado ni validado para operar maquinaria actual.

## Qué fue

Desarrollo argentino de una computadora agrícola en **VB.NET / Windows Forms**, con SQLite, visualización OpenGL, recepción GNSS/NMEA, modelos cinemáticos del tractor y la sembradora, dosificación variable y comunicación con electrónica distribuida a través de CAN.

Según sus desarrolladores, el sistema se utilizó satisfactoriamente en **cinco sembradoras de más de 40 cuerpos** antes de discontinuarse comercialmente hacia 2018. Esta es una referencia histórica aportada por el equipo; las actas y pruebas documentales se incorporarán cuando se recuperen y autorice su difusión.

### Funciones relatadas y fuentes a verificar

- Dosificación individual de semillas por cuerpo y accionamiento de ejes compartidos para otros insumos.
- Hasta cinco mapas de prescripción y aplicación variable en función de la posición de cada cuerpo.
- Corte por cuerpo o por sección/eje, en áreas excluidas o previamente trabajadas.
- Modelo geométrico y cinemático del conjunto tractor–lanza–sembradora: considera el montaje del GPS, la articulación y velocidades distintas durante los giros.
- Sensores infrarrojos de paso de semillas, sensores de rotación, interfaz USB–CAN y controladores de motores paso a paso propios.
- Simuladores de navegación, sensores y bancos de ensayo.

## Archivo visual de AGRO

Las [24 fotografías editadas de la tablet y sus tres láminas](docs/galeria/README.md) fueron capturadas el **11 de noviembre de 2026** sobre una de las máquinas del proyecto que todavía funciona, según su autor. Documentan la interfaz histórica de aproximadamente 2015–2018; los nombres de trabajos y máquinas fueron reemplazados por datos ficticios en las imágenes que los contenían.

![AGRO — Interfaz histórica](docs/galeria/img/agro-galeria-01.jpg)

## Propósito del repositorio

**Preservar lo que ya construimos, no reescribirlo.** Ordenar y documentar las fuentes originales, versiones, simuladores y protocolos, con trazabilidad y reconocimiento a quienes participaron. Las versiones históricas no se mezclarán ni modificarán silenciosamente.

## Estado del material

Existe un archivo maestro histórico denominado `AGRO.rar` con diversas versiones de la aplicación y herramientas. Se identificaron copias legibles de módulos de GPS, cinemática, sembradora, motores, mapas de prescripción y visualización. Aún no se eligió una versión de referencia, ni se verificó su compilación.

**Pendiente de obtener y autorizar:** esquemáticos, PCB y código fuente del firmware de las placas de motores y sensores, y documentación técnica de fabricación. El acuerdo de publicación de los controladores de motores está avanzado pero no debe considerarse cerrado.

## Seguridad y derechos

- No usar el software histórico para controlar maquinaria o dosificar productos sin validación independiente, medidas de seguridad y ensayos físicos.
- No subir bases SQLite originales, certificados de firma, credenciales, datos de clientes/lotes, ejecutables o dependencias de terceros sin revisión.
- Los derechos sobre fuentes, firmware, hardware y documentación se están verificando con sus autores. **Todavía no se concedió una licencia abierta.**
- Este archivo de documentación no equivale a una versión funcional ni a una certificación de precisión.

## Próximos pasos

1. Inventariar las variantes con hashes y elegir la compilación usada en campo.
2. Completar la documentación de componentes y protocolos sin inventar especificaciones.
3. Recibir y revisar las autorizaciones y los materiales electrónicos faltantes.
4. Preparar una selección de fuentes publicables, conservando sus rutas y procedencia originales.
5. Reproducir ensayos con simuladores en entornos aislados antes de plantear pruebas físicas.
6. Seleccionar las licencias y, solo entonces, decidir la apertura pública.

Consultar los documentos de `docs/` y las plantillas de Issues a medida que se incorporen.

**Nombre definitivo, autores y créditos: pendientes de ratificación.**