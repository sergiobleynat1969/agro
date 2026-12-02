# AGRO VRT III — cierre de cobertura estática del proyecto

**Auditado originalmente el 13 de noviembre de 2026 y verificada su presencia nuevamente en `main` el 2 de diciembre de 2026**, sin ejecutar programa o compilador. Método: analizar los elementos Include de computadora.vbproj y contrastarlos con los ZIP preservados de los PR #5 (fuentes) y #9 (recursos).

| Declaración en vbproj | Total | Presentes | Faltantes |
|---|---:|---:|---:|
| Compile (archivos que compila VB.NET) | 31 | 31 | 0 |
| EmbeddedResource (RESX) | 3 | 3 | 0 |
| Content (ícono y texturas) | 21 | 21 | 0 |
| None (configuración y archivos de proyecto) | 6 | 4 | 2 certificados PFX intencionalmente excluidos |

**Conclusión limitada:** en la rama `main`, tras la integración de los PR #5 y #9, **no falta ningún archivo VB.NET declarado para compilación ni ningún recurso de contenido declarado en el proyecto**. Esto es mucho mejor que el estado de los primeros RAR con módulos rellenos de ceros.

El árbol archivado contiene **32 archivos VB.NET**: 31 son elementos Compile del vbproj; la copia histórica de Puntos.vb se preserva como fuente adicional, sin añadirla artificialmente al proyecto.

**Importante:** las 12 DLL necesarias para la compilación fueron identificadas en AGRO.rar y preservadas *fuera de GitHub*; los dos PFX siguen excluidos. La cobertura de archivos no es una prueba de compilación. Véase [estado general](../ESTADO_ACTUAL.md).

## Obstáculos todavía relevantes

1. **Certificados:** los dos PFX no están en GitHub, deliberadamente. El script de laboratorio elimina sus referencias solo del vbproj temporal y desactiva firmas de publicación.
2. **DLL:** las 12 referencias externas existen íntegramente en AGRO.rar, pero se guardan en ZIP privado, no en GitHub. Se deben suministrar al laboratorio.
3. **Runtime nativo:** System.Data.SQLite.dll importa MSVCR100.dll (Visual C++ 2010); no apareció en el RAR. Comprobar runtime **x86** instalado legalmente.
4. **MSBuild y .NET Framework:** hace falta un entorno Windows con MSBuild, herramientas VB.NET y referencias de .NET Framework 4.5.1 compatibles.
5. **Licencias históricas:** dos secretos TripleDES fueron sanitizados en Principal.vb; una eventual compilación no acredita que el sistema de habilitación pueda ejecutarse.
6. **Rutas de archivos y puertos:** pueden existir rutas absolutas y puertos físicos de la época; no habilitar interfaces ni maquinaria en el primer arranque.

## Evidencias que faltan

- Preflight PowerShell ejecutado efectivamente en Windows.
- Log MSBuild con errores o build exitoso.
- Simulación aislada de navegación, dosis y comunicación CAN.
- Autorización/licencia de redistribución de firmware, planos y DLL ajenas.

Este informe **no prueba que AGRO compile o funcione**. Sí confirma la presencia y organización de los archivos requeridos por el proyecto original.
