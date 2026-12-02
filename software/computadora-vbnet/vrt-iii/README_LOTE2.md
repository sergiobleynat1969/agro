# Lote 2: formularios, proyecto y módulos complementarios (VRT III)

Este lote extiende el lote 1 (PR #5) de la variante histórica `Banderillero - VRT - III/computadora/` de `AGRO.rar`. **No ha sido compilado ni probado**.

## Integridad

Consultar `SOURCE_MANIFEST_LOTE2.json`: para cada archivo hay SHA-256 del archivo en RAR y del archivo incorporado, SHA de blob Git, tamaño y notas. Todos los archivos salvo `Principal.vb` se preservan byte a byte.

## Una única excepción de seguridad: Principal.vb

El archivo original incluye constantes de clave y vector de inicialización TripleDES. Por seguridad, **se sustituyeron exactamente esas dos cadenas** por caracteres `X` de longitud compatible, sin cambiar el resto del código. En el RAR original permanecen los valores históricos. La clave omitida es parte del mecanismo de licencias; esta copia **no puede utilizarse para validar licencias anteriores**. No intentar su puesta en servicio.

## Material externo no incluido

- Archivos `.pfx` y otros certificados de firma. El `.vbproj` histórico sigue mencionándolos, pero **no están presentes**.
- DLL y drivers (OpenTK, DotSpatial, SQLite y otros) y ejecutables, cuyo origen/licencias deben revisarse.
- Archivos de imagen, iconos y texturas referenciados por `.vbproj`, aún sin revisión de titularidad.
- Bases SQLite de producción, trabajos agrícolas y datos reales.
- Firmwares, esquemáticos y PCB no recuperados/autorizados todavía.

## Próximos pasos

Auditar la procedencia de los módulos auxiliares, recuperar dependencias legítimas y recursos originales propios, documentar la variante usada efectivamente en campo y probar una compilación en VM aislada. No fusionar variantes arbitrariamente.
