# AGRO — Computadora agrícola de precisión

**Archivo histórico de un desarrollo argentino (aprox. 2015–2018).** Esta publicación preserva código, recursos, fotografías y herramientas de ensayo. **No es una versión lista para operar maquinaria.**

![Interfaz histórica de AGRO](docs/galeria/img/agro-galeria-01.jpg)

La computadora fue desarrollada en **VB.NET / Windows Forms**, con SQLite, visualización OpenGL, navegación GNSS/NMEA, cálculo cinemático del tractor y la sembradora, dosificación variable y electrónica distribuida mediante CAN. Según sus desarrolladores, se utilizó en **cinco sembradoras de más de 40 cuerpos**, con corte por cuerpo, compensación en curvas y hasta cinco mapas de prescripción. Son antecedentes del equipo, no una certificación independiente.

Las [24 fotografías editadas de la interfaz y tres láminas](docs/galeria/README.md) fueron tomadas el **11 de noviembre de 2026** en la tablet de una máquina que continuaba funcionando según el autor. Los identificadores privados visibles fueron sustituidos por ejemplos ficticios.

**Estado verificado y alcance exacto:** [documentación actualizada al 2 de diciembre de 2026](docs/ESTADO_ACTUAL.md). Los PR #1, #5, #8, #9 y #10 están integrados en `main`. **El código de la aplicación central y sus gráficos sí están incluidos.** La compilación histórica en Windows todavía no se verificó. Al consultar GitHub el repositorio sigue **privado**, aunque su apertura pública ya fue aprobada y requiere cambiar la visibilidad desde Settings.

## Qué contiene este repositorio

| Ruta | Contenido | Estado |
|---|---|---|
| [software/computadora-vbnet/vrt-iii/](software/computadora-vbnet/vrt-iii/) | **32 archivos VB.NET**, solución/proyecto Visual Studio, formularios y recursos históricos | Recuperados; compilación moderna pendiente |
| [software/computadora-vbnet/vrt-iii/Textures/](software/computadora-vbnet/vrt-iii/Textures/) | Recursos gráficos de proyecto, preservados junto a variantes de ejecución en `assets/legacy-runtime` | Originales, con hashes y procedencia |
| [tools/simulacion-offline/](tools/simulacion-offline/) | Banco nuevo de GPS NMEA, inspección CAN ASCII, telemetría, sesiones y escenarios sintéticos (Node.js) | Pruebas offline disponibles; **no emula el firmware** |
| [docs/galeria/](docs/galeria/) | 24 fotografías editadas y tres galerías de la aplicación histórica | Testimonio visual, sin datos privados deliberadamente publicados |
| [scripts/windows/](scripts/windows/) | Herramientas manuales para preparar una compilación en VM aislada | No verificadas aún en Windows |
| [docs/](docs/) | Historia, arquitectura, protocolos, inventarios, límites y trazabilidad | Documentación evolutiva |

**Hay material histórico todavía fuera del repositorio:** se inventariaron 18 proyectos VB.NET adicionales de simulación, guardados en un paquete privado de rescate. Tampoco están incorporados el firmware y planos de las placas ni las DLL de terceros. **No se afirma que esta copia contenga todo el archivo maestro AGRO.rar.**

## Primer ensayo sin maquinaria

Para ejecutar las herramientas nuevas de simulación de **archivos ficticios**, no el ejecutable agrícola histórico:

```bash
cd tools/simulacion-offline
npm test
npm run scenario:straight
npm run scenario:curve
npm run scenario:lossy
```

Requiere Node.js 20 o posterior, sin dependencias externas. Las herramientas offline no abren puertos COM, CAN o USB ni envían comandos a dispositivos. La compilación y las pruebas de los originales VB.NET requieren **VM Windows aislada** y bibliotecas de época; ver [laboratorio Windows](scripts/windows/README.md) y [simuladores históricos](docs/simuladores/PRIMER_BUILD_WINDOWS.md).

## Límites de la preservación

- **No usar esta aplicación para dirigir sembradoras, motores, dosificadores, pilotos automáticos ni otros actuadores reales.** No existe una validación actual de seguridad funcional.
- Se conservaron los algoritmos históricos, pero **dos valores de clave/IV TripleDES fueron sustituidos** para no difundir secretos de licenciamiento. La activación original podría no funcionar.
- El hardware, firmware, configuraciones reales y variantes de campo pueden diferir de las fuentes recuperadas.
- Las DLL ajenas, instaladores antiguos, bases con trabajos reales, certificados PFX, claves y el RAR maestro están deliberadamente fuera del repositorio.
- El código y las fotografías se publican con fines de preservación técnica e histórica; se siguen revisando autorías y permisos de componentes de terceros.

## Derechos y contribuciones

**Visibilidad pública no equivale a licencia de código abierto.** Por ahora este repositorio **no tiene una licencia de reutilización/redistribución elegida**. No atribuir a colaboradores permisos que no concedieron; ver [publicación y licencias](docs/08-publicacion-licencias.md) y [créditos históricos](docs/12-historia-y-creditos.md).

Se aceptan contribuciones de documentación y análisis a través de Issues y PR, siguiendo [CONTRIBUTING.md](CONTRIBUTING.md). No subir archivos privados, firmware de terceros sin autorización o datos reales de explotaciones.

**Propósito:** preservar lo que ya construimos, sin reescribir ni embellecer artificialmente la historia.
