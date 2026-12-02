# Mapa inicial del código fuente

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

## Metodología
Para cada algoritmo registrar **variante exacta, ruta, SHA-256, clase/método, llamadas, entradas/salidas, unidades, condiciones límite y prueba asociada**. No fusionar dos variantes solo porque sus archivos tengan el mismo nombre.

Algunas copias anteriores de `.vb` estaban rellenas de ceros; `AGRO.rar` contiene versiones legibles de los módulos principales.
