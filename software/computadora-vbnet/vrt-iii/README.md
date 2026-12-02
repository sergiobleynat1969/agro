# AGRO VRT III — fuentes históricas recuperadas

**Estado actual del árbol `main`: fuente principal, formularios, proyecto Visual Studio y recursos gráficos ya incorporados.** Este directorio **no es solamente el primer lote de ocho módulos**: la descripción original del lote 1 quedó obsoleta cuando se integraron las siguientes recuperaciones (PR #5 y #9).

## Qué está efectivamente disponible

| Componente | Ruta | Estado |
|---|---|---|
| Aplicación principal | [`Principal.vb`](Principal.vb) | **Presente** (aprox. 1,89 MB); lógica histórica, comunicación, SQLite, eventos y coordinación |
| Formulario y controles | [`Principal.Designer.vb`](Principal.Designer.vb) y [`Principal.resx`](Principal.resx) | **Presentes** |
| Solución Visual Studio | [`computadora.sln`](computadora.sln) y [`computadora.vbproj`](computadora.vbproj) | **Presentes**; proyecto VB.NET / WinForms, .NET Framework 4.5.1, x86 |
| Otros módulos VB.NET | `Posición/`, `Implemento/`, `Gráficos/`, `Utilerias/`, `My Project/` | **Presentes** |
| Ícono y texturas originales | [`Textures/`](Textures/) e [`Isologotipo-Mase.ico`](Isologotipo-Mase.ico) | **Presentes** |
| Recursos originales usados en ejecución | [`assets/legacy-runtime/Textures/`](assets/legacy-runtime/Textures/) | **Presentes, conservados por separado** |
| Manifiestos de fuentes y recursos | [`SOURCE_MANIFEST_LOTE2.json`](SOURCE_MANIFEST_LOTE2.json) y [`assets/SHA256SUMS.tsv`](assets/SHA256SUMS.tsv) | **Presentes** |

En esta variante se preservaron **32 archivos `.vb`**: **31** están incluidos por las entradas `Compile` de `computadora.vbproj`; el archivo adicional `copia de puntos/Puntos.vb` es una copia histórica conservada sin agregarla artificialmente a la compilación.

También se incorporaron **104 recursos gráficos originales** extraídos de `AGRO.rar`: **32** de `Textures/`, **71** de la carpeta de ejecución histórica y **1** ícono de aplicación. Según la auditoría estática, todos los archivos `Compile`, `EmbeddedResource` y `Content` declarados por el proyecto se encuentran en este árbol. Eso **no implica que ya compile**.

## Funciones históricas localizables en los fuentes

- [`Posición/GPS.vb`](Posición/GPS.vb): recepción y decodificación GPS/NMEA.
- [`Posición/Cinematico_simplificado.vb`](Posición/Cinematico_simplificado.vb): modelo cinemático tractor/sembradora.
- [`Posición/Banderillero.vb`](Posición/Banderillero.vb): guiado y geometría de cobertura.
- [`Implemento/VariableRate.vb`](Implemento/VariableRate.vb): mapas de prescripción y dosis.
- [`Implemento/Motores.vb`](Implemento/Motores.vb): codificación, decodificación y control histórico de motores.
- [`Implemento/Sembradora.vb`](Implemento/Sembradora.vb): sensores, estados y telemetría.
- [`Gráficos/OGLvb.vb`](Gráficos/OGLvb.vb): visualización OpenGL.
- [`Principal.vb`](Principal.vb): integración de la aplicación y eventos de interfaz.

La variante VRT III se eligió como **instantánea de preservación**, no porque esté comprobado que sea la última versión instalada en campo.

## Qué falta, de verdad

1. **Compilar y ensayar en Windows**: no existe todavía un build verificado de esta copia. Usar una VM aislada y [el procedimiento de laboratorio](../../../scripts/windows/README.md).
2. **Dependencias externas**: las doce DLL históricas se rescataron del archivo maestro, pero se guardan por separado y **no están incluidas en GitHub** por cuestiones de redistribución. Ver [inventario de DLL](../../../docs/compilacion/DEPENDENCIAS_VRT_III.md).
3. **Certificados y licencias de instalación**: el `.vbproj` sigue citando dos `.pfx` históricos que deliberadamente **no se publicaron**. El script de laboratorio elimina sus referencias solo de la copia temporal.
4. **Licenciamiento original**: dos valores de clave/IV TripleDES de `Principal.vb` fueron reemplazados por valores ficticios de la misma longitud para no divulgar secretos. **No está garantizado que funcione la activación histórica.** Ver [detalle del lote de fuentes](README_LOTE2.md).
5. **Otros originales y electrónica**: los 18 proyectos VB.NET de simulación histórica están inventariados, pero sus fuentes siguen en un paquete privado, mientras que el [banco nuevo offline](../../../tools/simulacion-offline/) está disponible en GitHub. Firmware, PCB y esquemáticos permanecen pendientes de recuperación/autorización.

## Integridad, derechos y seguridad

Los módulos históricos se conservaron sin cambiar sus algoritmos; la única alteración expresamente registrada en el fuente principal es la sanitización de las dos constantes criptográficas. Los recursos gráficos conservaron sus variantes y hashes originales. Véase [recuperación de recursos y entorno](RECUPERACION_RECURSOS_Y_LAB.md).

**Autor del desarrollo original: Sergio Bleynat. Licencia: [Apache 2.0](../../../LICENSE)** para el código y recursos originales de este árbol. No incluye derechos sobre DLL de terceros, ni sobre firmware o diseños electrónicos que no están en GitHub.

**No utilizar este software para operar sembradoras, motores, cortes, dosificadores ni equipos físicos.** La preservación no constituye certificación de seguridad funcional.

Este README describe el estado **actual del código en `main`**; los términos “lote 1” y “lote 2” que aparecen en manifiestos son hitos de recuperación, no listas vigentes de archivos faltantes.
