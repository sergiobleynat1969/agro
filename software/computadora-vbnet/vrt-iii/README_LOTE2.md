# Recuperación histórica del lote 2 — formularios y proyecto AGRO VRT III

> **Nota de actualización (diciembre de 2026):** este documento registra la segunda etapa de recuperación. **Ya no describe los archivos pendientes en `main`**. Consultar el [README actual de VRT III](README.md) para verificar qué está incorporado.

## Qué recuperó el lote 2

El lote 2 completó en el PR #5 la variante `Banderillero - VRT - III/computadora/` de `AGRO.rar`, que inicialmente contenía solo ocho módulos importados. **Se integraron**:

- `Principal.vb`, `Principal.Designer.vb`, `Principal.resx` y recursos de formulario.
- `computadora.sln`, `computadora.vbproj`, `app.config`, `My Project/`, manifiestos y configuración de compilación.
- Otros módulos de GPS, cinemática, prescripción, sembradora, motores, gráficos y utilidades.

El estado actual incorpora **32 archivos VB.NET** (31 declarados `Compile` en el proyecto; uno conservado como copia histórica).

## Integridad de los fuentes

Consultar [`SOURCE_MANIFEST_LOTE2.json`](SOURCE_MANIFEST_LOTE2.json): incluye SHA-256 del archivo histórico y del importado, SHA del blob Git, tamaños y modificaciones.

**Única modificación de código documentada:** en `Principal.vb`, los valores históricos de clave y vector de inicialización TripleDES fueron reemplazados por cadenas de `X` de longitud correspondiente para evitar publicar secretos de licenciamiento. El programa podría no validar licencias anteriores. El archivo maestro `AGRO.rar` queda fuera del repositorio.

## Recursos incorporados en una etapa posterior

El PR #9 agregó **104 recursos gráficos**: 32 texturas del proyecto, 71 archivos del directorio histórico de ejecución y el ícono de la aplicación. Ya están en `main`, con hashes y procedencia documentados en [`assets/SHA256SUMS.tsv`](assets/SHA256SUMS.tsv).

Por eso **ya no es correcto** afirmar que faltan `Principal.vb`, el archivo de proyecto o las imágenes. La ausencia de las DLL externas no significa que falten los códigos fuente.

## Qué continúa pendiente

- **Compilación y funcionamiento:** no se ejecutó un build completo validado en Windows. La carpeta [`scripts/windows/`](../../../scripts/windows/) contiene un procedimiento manual de copia de laboratorio.
- **Bibliotecas externas:** doce DLL históricas recuperadas del RAR, custodiadas en un paquete privado y **no distribuidas por GitHub** hasta verificar derechos.
- **Certificados:** dos `.pfx` referenciados por el proyecto se excluyeron deliberadamente; los scripts de laboratorio evitan depender de ellos en una copia temporal.
- **Otros componentes del archivo maestro:** los 18 proyectos de simuladores VB.NET históricos no fueron importados al árbol público; sí está integrado el [banco de simulación Node.js offline](../../../tools/simulacion-offline/). Firmware, esquemáticos y PCB aún requieren recuperación y/o autorización.
- **Compatibilidad en campo:** no se demostró que esta variante VRT III sea idéntica a la instalación funcional observada en noviembre de 2026.

## Límites

Se trata de **preservación histórica**, no una aplicación certificada. No conectar la copia a maquinaria, CAN, actuadores ni pilotos automáticos. El código original de Sergio Bleynat incluido en GitHub está bajo [Apache License 2.0](../../../LICENSE); las DLL externas y componentes no incluidos conservan sus propios derechos.
