# Inventario inicial de AGRO.rar

**Autor del software original recuperado: Sergio Bleynat.** El código propio ya incorporado a GitHub está bajo [Apache 2.0](../LICENSE). Esta licencia no implica que todo el contenido del RAR maestro (no publicado) quede automáticamente cubierto, ni concede derechos sobre DLL externas. (archivo maestro)

**Estos conteos corresponden al RAR completo, no al repositorio GitHub.** En la rama `main` se recuperó la variante VRT III con 32 archivos VB.NET, proyecto/solución, formulario principal y 104 recursos gráficos. También se incorporó un banco Node.js NUEVO; las 18 aplicaciones VB.NET históricas de simulación siguen en copia privada. Véase [estado verificado](ESTADO_ACTUAL.md).

| Hallazgo | Conteo inicial |
|---|---:|
| Entradas de archivos | 3.930 |
| Archivos `.vb` | 497 |
| Proyectos `.vbproj` | 37 |
| Ejecutables `.exe` | 215 |
| Variantes principales de computadora | 10 |

Una clasificación heurística de los archivos VB.NET distinguió **400** fuentes con texto sustantivo, **31** rellenos de cero y **66** archivos muy breves/stubs. Los recuentos son de inventario, no resultados de compilación o validación.

Se detectaron **35 archivos `.pfx`** y **101 bases `.s3db`**; requieren custodia separada y no se incluyen en GitHub. También hay DLL, drivers y otros materiales potencialmente ajenos.

## Trazabilidad
- Preservar `AGRO.rar` original y una copia redundante, fuera del repositorio.
- Registrar hash SHA-256 del contenedor y de cada fuente seleccionado.
- Mantener inventarios forenses detallados en almacenamiento **privado fuera de GitHub**.
- Documentar de qué copia proviene cada archivo, su estado de lectura y las diferencias respecto a otras versiones.
- Nunca tratar tamaños de archivo o nombres de carpeta como evidencia suficiente de funcionalidad.
