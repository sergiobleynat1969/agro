# Entorno VB.NET y reconstrucción de compilación

## Estado
Se localizaron `computadora.sln` y `computadora.vbproj` en distintas variantes. Las versiones inspeccionadas apuntan a **.NET Framework 4.5.1 / Windows x86**.

Dependencias detectadas en proyectos/fuentes: `System.Data.SQLite`, `DotSpatial`, `OpenTK`, `OpenTK.GLControl`, `QuickFont`, `TriangleNet`, `SQLiteBulkInsert`, `JoyApi`, `System.Speech`, API Win32 y componentes relacionados con CANUSB/FTDI.

Las versiones exactas y sus licencias se deben registrar **por variante**. Los controladores y paquetes externos no son automáticamente redistribuibles.

## Compilación futura, sin modificar el original
1. Determinar variante de referencia y copiarla a un laboratorio aislado.
2. Instalar toolchain Visual Studio/.NET compatible y registrar versiones.
3. Resolver `HintPath` históricos a partir de dependencias legítimas.
4. Intentar compilar y guardar log; correcciones de rutas solo en una copia documentada.
5. Probar con bases sintéticas, simuladores y puertos emulados.
6. Documentar qué no se puede ejecutar todavía.

No se ha comprobado que el software compile hoy. No se desplegarán automatizaciones de GitHub Actions.
