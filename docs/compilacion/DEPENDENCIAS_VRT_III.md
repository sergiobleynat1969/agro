# AGRO VRT III — dependencias históricas recuperadas

**Auditoría de las DLL: 13/11/2026. Revisión documental: 02/12/2026.** Las 12 DLL se preservan en un paquete privado, **no están en GitHub**. No se ha efectuado un build ni una prueba de carga Windows con las DLL originales; véase [estado actual](../ESTADO_ACTUAL.md).

## Recuperación comprobada

El archivo AGRO.rar contiene las doce DLL declaradas en las referencias externas del proyecto. Fueron extraídas de la misma variante:
Banderillero - VRT - III/computadora/bin/Debug/

**12 de 12 archivos completos**, con CRC original del RAR correcto y SHA-256 verificado. Se conservaron en un **ZIP privado, separado de GitHub**, hasta revisar las licencias de terceros.

| DLL | Bytes | SHA-256 |
|---|---:|---|
| DotSpatial.Data.dll | 402432 | fc34544d5751e3dce835a58bb64d3b30f8178dae950bbd8ea41c0c8d87999ad8 |
| DotSpatial.Projections.dll | 19782656 | 6db3a467ef17913e0a478f505b5d560c7ddd07c7461e990c5ccff2027b74ffd2 |
| DotSpatial.Serialization.dll | 36864 | 80f9f57a952083431fed001d4d077c2678739ef755dc1009baef38209ed91eea |
| DotSpatial.Topology.dll | 324096 | e5daa83bf6222befd25467eb0b327f0bbbc7f4d9b9521f6a4929e20fbbdc0db7 |
| JoyApi.dll | 7168 | 298570f7a3bd99657b7eb06d164a086a080e4383c0211caf4d2585875092c34d |
| OpenTK.Compatibility.dll | 3223552 | 18a6b6d260debd5e693bcc25f917eabe6441a9a266d73ea788b1738df4b810af |
| OpenTK.dll | 2719744 | 931e38b47b824c316a55b5a54d55650c978ca90dde1daea02299eddd94e719c0 |
| OpenTK.GLControl.dll | 24576 | 866b16249e2e30f414c788290ccee686df4d104c0edb1d21a345f04e7d274d9b |
| QuickFont.dll | 52224 | adbe04136cf0267fe73b2d745ab72b273bc272c73bc199cf6c312f07e5ab4593 |
| SQLiteBulkInsert.dll | 7680 | 8e4004f9e8ea3d6db7a456db8812b334699df5e26c629a541039e33a5b189896 |
| System.Data.SQLite.dll | 1016320 | 1747488a15150592b0c92b5288d1d074cba083fcda42f0aab0cdf3c01b2c233d |
| Triangle.dll | 160256 | 57a466d73fa5d075cc889b3a125cb0db6b24a2a76bee6f72bdfdaad4e280c7e0 |

## Arquitectura

Las doce DLL examinadas presentan cabecera PE **I386**, no AMD64. Las bibliotecas .NET pueden ser AnyCPU pese a mostrar I386. En particular, la cabecera CLR de **System.Data.SQLite.dll** indica ILONLY=false (código mixto); requiere verificar arquitectura y dependencias nativas en una VM x86.

La referencia del proyecto declara processorArchitecture=AMD64 para SQLite. **No coincide con la cabecera PE de la DLL histórica recuperada.** Puede ser metadato obsoleto; ni su compatibilidad ni su incompatibilidad están demostradas sin compilar y probar.

## Límites

- No se verificaron dependencias transitivas ni carga real de DLL.
- No se comprobó que .NET Framework 4.5.1 y MSBuild resuelvan correctamente todas las referencias.
- No se comprobó el dibujo OpenGL ni el acceso SQLite.
- Dos valores históricos TripleDES se anonimizaron en Principal.vb; la lógica de licenciamiento puede fallar en ejecución.
- No hay autorización para redistribuir las bibliotecas externas públicamente.

**Las DLL no se suben al repositorio ni a GitHub Releases.** El paquete es para laboratorio privado del desarrollador.


## Dependencia nativa descubierta

El análisis de la **tabla de importaciones PE** de System.Data.SQLite.dll recuperado confirmó:
- KERNEL32.dll
- ADVAPI32.dll
- **MSVCR100.dll** (runtime de Microsoft Visual C++ 2010)
- mscoree.dll

**MSVCR100.dll no estaba en el archivo maestro AGRO.rar**. En la VM Windows x86 o de 64 bits con proceso x86 se deberá instalar legalmente el redistribuible correspondiente **de 32 bits**, o verificar su presencia previa. No colocar una copia de origen desconocido dentro del repositorio. Esto puede afectar la ejecución/carga de SQLite aunque el build llegue a completarse.

Las otras once DLL, en sus tablas PE de importaciones directas, solo declaran mscoree.dll; esto no descarta dependencias dinámicas o administradas adicionales.
