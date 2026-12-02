# Recuperación de recursos VRT III (auditoría estática)

**Autor de los recursos gráficos originales: Sergio Bleynat.** Los 104 recursos propios incorporados a GitHub se distribuyen bajo [Apache 2.0](../../../LICENSE), preservando las versiones y hashes originales. Los derechos de materiales de terceros no están incluidos.

**Estado a 02/12/2026:** los **104 recursos originales están efectivamente en main** (PR #9 fusionado), igual que `Principal.vb`, `Principal.Designer.vb` y el proyecto Visual Studio. Se restauraron recursos de AGRO.rar sin retocarlos. Este documento no certifica que el ejecutable sea seguro ni que compile actualmente.

## Procedencia verificada

- 32 imágenes de `Banderillero - VRT - III/computadora/Textures/`, conservadas con su ruta relativa bajo `Textures/`.
- 71 imágenes adicionales de `Banderillero - VRT - III/computadora/bin/Debug/Textures/`, conservadas separadamente bajo `assets/legacy-runtime/Textures/`.
- 1 archivo `Isologotipo-Mase.ico` del proyecto.
- Total: **104 archivos (4.332.610 bytes)**. Todos tienen formato de imagen válido y checksum SHA-256 registrado en `assets/SHA256SUMS.tsv`.
- No se importaron certificados, ejecutables, bases SQLite, DLL de terceros ni datos de lotes.

Se conservaron separadas las carpetas de origen para evitar una mezcla silenciosa de versiones. En particular, `grass.jpg` difiere entre la carpeta fuente y la carpeta de ejecución: son ambas originales, con distinto hash y tamaño.

## Hallazgos en el proyecto

- `computadora.vbproj` declara **21 elementos Content**, incluidos el ícono y las texturas principales. Antes de esta recuperación faltaban todos del PR de fuentes; ahora sus archivos están presentes.
- `Principal.vb` contiene **68 referencias nominales** a archivos dentro de `Textures`. **66 aparecen** en los 71 recursos de ejecución.
- Dos nombres referenciados no existen literalmente en el RAR: `skybox_botton.jpg` y `skybox_botton_noche.jpg`. En el directorio real existen `skybox_bottom.jpg` y `skybox_bottom_noche.jpg`. Podrían ser errores de ortografía históricos; no se modificó VB.NET para corregirlos.
- La carpeta del proyecto contiene texturas repetidas en un subdirectorio `iconos GPS`; se preservan sin fusionarlas.

## Preparación de laboratorio

Ejecutar únicamente en una **VM Windows aislada**, sin maquinaria ni interfaces de control conectadas. El script `scripts/windows/Prepare-AGRO-Lab.ps1` crea una **copia fuera del repositorio** y:

1. Copia la variante VRT III a una carpeta temporal.
2. Coloca sus texturas de proyecto dentro de la carpeta de recursos del ejecutable Debug.
3. Copia encima las texturas históricas de ejecución, manteniendo la versión de ejecución cuando hay diferencias (por ejemplo `grass.jpg`).
4. Crea **dos alias solo en la copia de laboratorio** (`botton` a partir de `bottom`) para satisfacer las rutas que aparecen en `Principal.vb`.
5. Admite opcionalmente importar a **la copia privada** del laboratorio las 12 DLL recuperadas por el propietario y registra sus SHA-256; no las instala ni descarga desde Internet.
6. **No ejecuta** la computadora agrícola. La compilación con MSBuild es optativa y requiere `-Build`.

## Obstáculos de compilación por comprobar

- Proyecto VB.NET WinForms para **.NET Framework 4.5.1, plataforma x86**, MSBuild de época.
- Referencias locales a DotSpatial 1.7, OpenTK 1.x, OpenTK.GLControl, QuickFont, SQLiteBulkInsert, Triangle, JoyApi y SQLite.
- `System.Data.SQLite` aparece etiquetada `processorArchitecture=AMD64` en el proyecto x86: **riesgo** de incompatibilidad que debe verificarse mediante un build real y la arquitectura de las DLL.
- Existen referencias a certificados `.pfx` históricos no redistribuidos. No debe recrearse ni subirse material sensible de firma; el script de build propone desactivar la generación de manifiestos.
- Algunas bibliotecas usan rutas locales fuera del árbol del proyecto. Deben restaurarse legítimamente, sin subir DLL con licencias desconocidas.

**No se realizó una compilación de Windows ni se ejecutaron los simuladores VB.NET históricos o dispositivos** en esta recuperación. El banco nuevo Node.js tuvo [55/55 pruebas offline](../../../docs/ESTADO_ACTUAL.md) al 02/12/2026, sin hardware.

## Validación del material

El manifiesto conserva por recurso: procedencia, ruta en GitHub, tamaño, SHA-256 y hash Git del blob. Las transferencias a GitHub fueron verificadas mediante lectura de muestras de archivos remotos.

## Pendientes

- Verificar el comportamiento del ejecutable de la tablet que todavía funciona y qué versión/carpeta utiliza.
- Recuperar dependencias legalmente redistribuibles o documentar cómo obtenerlas.
- Ejecutar build manual en VM Windows y guardar log de errores.
- Reproducir interacción con simuladores y datos sintéticos; no con maquinaria real.
