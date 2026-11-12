# AGRO — Lote 1 de código histórico VB.NET

**Estado: propuesta privada de preservación, no distribución pública.**

Este directorio contiene **ocho módulos originales, byte por byte**, extraídos de `AGRO.rar` desde la variante `Banderillero - VRT - III/computadora/`.

No se alteró ningún algoritmo; se conservaron UTF-8 con BOM, finales de línea y nombres originales de los módulos. Los identificadores SHA-256 y Git de cada archivo figuran en `SOURCE_MANIFEST.tsv`.

## Subsistemas rescatados

- `Posición/GPS.vb`: decodificación NMEA.
- `Posición/Cinematico_simplificado.vb`: modelo cinemático.
- `Posición/Banderillero.vb`: guiado y cobertura.
- `Posición/Dimensiones.vb`: dimensiones y puntos de referencia.
- `Implemento/VariableRate.vb`: mapas de prescripción y dosis.
- `Implemento/Motores.vb`: control y mensajes de motores.
- `Implemento/Sembradora.vb`: lógica de sembradora y sensores.
- `Implemento/Habilitaciones.vb`: estados de habilitación.

## Límites

**Esta selección no compila por sí sola.** No incluye `Principal.vb`, proyecto, recursos, DLL, bases SQLite, simuladores, ejecutables ni firmware. Es una primera importación acotada del código histórico; la elección de VRT III como *variante de extracción* no demuestra que sea la última versión operativa en campo.

No se han realizado ensayos ni certificación de seguridad. Está prohibido asumir que estas rutinas pueden gobernar maquinaria real sin validación independiente.

**Derechos:** repositorio privado; no se ha concedido una licencia libre ni se ha terminado de comprobar la titularidad de todos los componentes. No convertir este contenido en público ni redistribuir hasta completar la revisión de los autores, terceros y eventuales datos o secretos.

## Siguientes lotes

Revisar y agregar `Principal.vb`, `Principal.Designer.vb`, archivos del proyecto y gráficos originales, con especial atención a licenciamiento/criptografía, datos históricos, recursos de terceros y certificados. Los simuladores, variantes y firmware tendrán PR independientes.
