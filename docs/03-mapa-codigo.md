# Mapa del código VB.NET disponible en GitHub

**Estado a 2/12/2026:** los 32 archivos `.vb` de VRT III, incluidos `Principal.vb` y `Principal.Designer.vb`, están en [`software/computadora-vbnet/vrt-iii/`](../software/computadora-vbnet/vrt-iii/README.md). La solución y el proyecto también están allí; no son pendientes de recuperación. **31** de estos archivos están incluidos por `Compile` en el `.vbproj`, y el restante es una copia histórica fuera de compilación.

La carpeta `Banderillero - VRT - III/computadora/` de `AGRO.rar` sirve como **referencia de lectura**, no como versión final elegida.

| Subsistema | Ruta relativa orientativa | Símbolos observados |
|---|---|---|
| GPS/NMEA | `Posición/GPS.vb` | `decodificar`, `GetChecksum` |
| Cinemática | `Posición/Cinematico_simplificado.vb` | `modelar`, `EncontrarPosicion`, `EncontrarPosicion_sembradora` |
| Guiado | `Posición/Banderillero.vb` | Rutinas geométricas pendientes de catalogar |
| Prescripción | `Implemento/VariableRate.vb` | `VR`, `carga_mapa`, `mapa1..mapa5`, pruebas de punto en polígono |
| Siembra y sensores | `Implemento/Sembradora.vb` | `codificar`, `decodificar`, telemetría |
| Motores y ejes | `Implemento/Motores.vb` | `codificar`, `decodificar`, coeficientes |
| Gráficos | `Gráficos/OGLvb.vb` | OpenGL |
| Programa principal | `Principal.vb`, `Principal.Designer.vb` | Eventos, comunicación, SQLite |

**Rutas de la tabla:** relativas a `software/computadora-vbnet/vrt-iii/`. También están [la solución `.sln`](../software/computadora-vbnet/vrt-iii/computadora.sln), [el proyecto `.vbproj`](../software/computadora-vbnet/vrt-iii/computadora.vbproj) y [las texturas originales](../software/computadora-vbnet/vrt-iii/Textures/).

## Metodología
Para cada algoritmo registrar **variante exacta, ruta, SHA-256, clase/método, llamadas, entradas/salidas, unidades, condiciones límite y prueba asociada**. No fusionar dos variantes solo porque sus archivos tengan el mismo nombre.

Algunas copias anteriores de `.vb` estaban rellenas de ceros; `AGRO.rar` contiene versiones legibles de los módulos principales.
