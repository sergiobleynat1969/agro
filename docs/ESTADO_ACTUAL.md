# AGRO — estado verificado al 2 de diciembre de 2026

Este documento es la **referencia del estado actual de main**, no de una etapa intermedia del rescate.

| Elemento | Estado |
|---|---|
| GitHub | sergiobleynat1969/agro, **privado** al verificarlo; decisión de apertura pública ya tomada |
| Pull requests #1, #5, #8, #9 y #10 | **Fusionados y cerrados** |
| Aplicación principal | Principal.vb, Principal.Designer.vb y Principal.resx **presentes** |
| VRT III | 32 fuentes .vb, solución computadora.sln y proyecto computadora.vbproj **presentes** |
| Archivos declarados por el proyecto | 31 Compile, 3 EmbeddedResource y 21 Content, todos presentes |
| Recursos gráficos | 104 originales: 32 Textures, 71 texturas históricas de ejecución y 1 ícono |
| Galería | 24 fotografías editadas y 3 montajes |
| Simulador NUEVO offline | tools/simulacion-offline, Node.js, sin dispositivos |
| Pruebas simulador nuevo | **55/55 aprobadas nuevamente el 2/12/2026 con Node.js 22**, sobre archivos ficticios |
| Dependencias VRT III | 12 DLL recuperadas **en paquete privado**; no redistribuidas |
| Simuladores VB.NET originales | 18 proyectos y 255 archivos textuales recuperados **fuera de GitHub** |
| Compilación histórica en Windows | **Pendiente, no verificada** |
| Comparación con la tablet de campo | **Pendiente, variante exacta no identificada** |
| Firmware, PCB y esquemáticos | **No incorporados** |
| Licencia general de reutilización | **No elegida**; visibilidad pública no equivale a licencia libre |

## Qué es AGRO hoy

- [Fuentes originales de la aplicación principal VRT III](../software/computadora-vbnet/vrt-iii/README.md), con proyectos Visual Studio y recursos gráficos.
- [Cobertura de archivos de compilación](compilacion/COBERTURA_ARCHIVOS_VRT_III.md) y [dependencias preservadas fuera de GitHub](compilacion/DEPENDENCIAS_VRT_III.md).
- [Banco nuevo de simulación y pruebas](../tools/simulacion-offline/README.md); [auditoría de sesiones v0.4](simuladores/AUDITORIA_Y_REPLAY_OFFLINE_2026-11-18.md).
- [Inventario de simuladores VB.NET originales](simuladores/INVENTARIO_HISTORICO.md), aún no incluidos en main.
- [Fotografías editadas de la interfaz real](galeria/README.md).
- [Laboratorio Windows pendiente de ejecución](../scripts/windows/README.md).
- [Derechos y publicación](08-publicacion-licencias.md) y [créditos](12-historia-y-creditos.md).

## Qué NO se ha demostrado

Presencia del archivo **no significa compilación**. Pruebas offline del banco Node.js **no demuestran** que la aplicación o el firmware históricos ejecuten o controlen correctamente una sembradora. Una DLL preservada no implica derecho a redistribuirla. La versión VRT III recuperada no está identificada como la última versión instalada en campo.

En Principal.vb, dos valores de la clave y el IV TripleDES originales fueron sustituidos por marcadores ficticios para evitar divulgar secretos; el mecanismo antiguo de licencia puede fallar. Los dos certificados PFX y bases con datos reales tampoco están incluidos.

**Prohibido utilizar este archivo histórico para operar maquinaria real sin validación y medidas de seguridad funcional independientes.**

## Publicación y mantenimiento

La decisión del responsable de abrir el repositorio es expresa; la última consulta administrativa indica que GitHub **todavía lo muestra privado**. No se dispone en esta conexión de la acción administrativa para cambiar la visibilidad. El repositorio tampoco tiene todavía una licencia abierta general.

Los informes fechados se conservan como evidencia de la etapa correspondiente. Si cambia un dato, actualizar este archivo y los README, sin transformar pruebas antiguas en validaciones actuales.
