# Contribuir al archivo histórico AGRO

**Antes de intervenir, leer [el estado actual](docs/ESTADO_ACTUAL.md).** El código VRT III, su formulario principal, las imágenes y el banco nuevo de simulación ya están en `main`. No abrir issues que los describan como faltantes. Los 18 proyectos VB.NET originales de simulación y los firmware siguen fuera del repositorio.

Para propuestas de colaboración y consultas, escribí a **[sergiobleynat@microsyst.com.ar](mailto:sergiobleynat@microsyst.com.ar)**; para cambios de código o documentación, preferimos Issues y PR públicos sin datos privados.

El objetivo inicial es preservar **el software VB.NET original**, no reescribirlo.

- Documentar siempre variante, ruta original, SHA-256, clase y método.
- Separar hechos verificables de recuerdos, hipótesis o explicaciones posteriores.
- No mezclar archivos de versiones históricas sin registro.
- No subir bases con datos reales, certificados, secretos, planos o firmware sin autorización expresa, drivers o librerías de terceros sin permiso.
- Proponer cambios mediante Issues y PR. No alterar silenciosamente algoritmos originales.
- Usar simuladores y laboratorio aislado antes de cualquier prueba física.

**Autor del software original: Sergio Bleynat.** El repositorio es público y el contenido propio se distribuye bajo [Apache 2.0](LICENSE). Las contribuciones nuevas deben respetar esa licencia y declarar derechos/atribución de terceros; ninguna biblioteca o firmware externo queda relicenciado por aparecer aquí. **No se necesitan GitHub Actions** para contribuir; para pruebas locales del banco Node.js usar `cd tools/simulacion-offline && npm test` (55/55 en el ensayo verificado del 02/12/2026).
