# Publicación, derechos y licencias de AGRO

**Referencia del estado real de la rama main:** [ESTADO_ACTUAL.md](ESTADO_ACTUAL.md). Los PR de recuperación se fusionaron, pero **GitHub todavía muestra el repositorio privado** al 02/12/2026. La decisión de abrirlo está tomada y el cambio de visibilidad requiere operación administrativa independiente.

## Decisión editorial

**Diciembre de 2026: se decidió publicar el material histórico propio ya recuperado sin esperar a que compile o esté completo.** La publicación documenta el estado real del proyecto, sus limitaciones, los algoritmos y las fuentes, sin presentarlo como producto agrícola operativo ni como sistema certificado.

La apertura del repositorio requiere una acción administrativa independiente de los commits. Este documento describe el **material listo para hacerse visible**, no certifica que la visibilidad pública ya se haya aplicado.

## Material incluido en main

- Código VB.NET VRT III recuperado: 32 archivos de fuente, solución, proyecto, formularios y configuración, con sanitización documentada de dos valores TripleDES de licenciamiento histórico.
- 104 recursos gráficos originales con procedencia y SHA-256, y 24 fotografías reales **editadas** más tres montajes.
- Banco nuevo de simulación y auditoría Node.js exclusivamente offline (GPS NMEA, CAN ASCII, telemetría y sesiones ficticias), documentos y scripts de VM Windows.
- Inventarios y análisis históricos, sin garantía de que la variante de código coincida exactamente con la tablet que aún funcionaba en noviembre de 2026.

## Fuera de la publicación por razones concretas

- **Certificados, secretos y datos reales:** PFX, contraseñas, claves, bases SQLite de lotes, registros identificables y archivos de licencias de instalación reales.
- **Dependencias binarias de terceros:** DLL/instaladores/drivers antiguos, hasta verificar permisos de redistribución. Las rutas de referencia a DLL en proyectos VB.NET son solo referencias históricas.
- **Simuladores originales archivados aún sin importar:** 18 proyectos, 255 archivos textuales conservados en ZIP privado. El banco Node.js incluido es nuevo y NO sustituye su código.
- **Firmware, esquemáticos, PCB y diseños electrónicos de colaboradores:** pendientes de recibir y/o de contar con una autorización verificable.
- **AGRO.rar completo:** contiene variantes y materiales de procedencia heterogénea, no aptos para subir en bloque sin clasificación.

## Licencia de reutilización

**No se seleccionó aún una licencia abierta.** La visibilidad pública permite estudiar el archivo, pero **no concede por sí sola permiso general para reutilizar, modificar o redistribuir** los derechos reservados. La licencia deberá acordarse con los titulares y puede ser diferente para software, documentación y hardware. No afirmar que todo es «open source» antes de registrar esos permisos.

Los colaboradores conservan los derechos que les correspondan. La declaración del desarrollador sobre su autoría gráfica no equivale a una licencia sobre bibliotecas y controladores de terceros ni sobre firmware y placas de otros autores.

## Auditoría preliminar de divulgación (02/12/2026)

1. Se revisaron los **cinco PR** del rescate y sus versiones; el PR #5 introdujo `Principal.vb` con las dos constantes TripleDES previamente anonimizadas, sin publicarlas en un commit previo del PR.
2. Se inspeccionaron los **32 archivos VB.NET** de la variante seleccionada, `app.config`, `Settings.settings`, formularios/resx y archivos de proyecto buscando patrones de claves, correos, direcciones y contraseñas. No se identificaron claves activas ni datos reales reconocibles en esos archivos. Esto es un control estático, no auditoría infalible.
3. La galería procede de versiones recortadas/sanitizadas de fotos tomadas en noviembre de 2026; los originales de las fotos no se incorporaron a GitHub.
4. El árbol de `main` no contiene archivos con extensiones habituales de certificados, bases históricas, paquetes de archivo o DLL.
5. Sigue pendiente examinar cualquier archivo nuevo que se incorpore después, incluidas nuevas variantes del RAR.

**La publicación no implica verificación absoluta de privacidad ni de licencias.** Si se detectara información sensible tras abrir el repositorio, eliminarla solo del último commit no bastaría: debe actuarse sobre el historial y cualquier copia obtenida por terceros.

## Seguridad

Nunca usar el VB.NET histórico para accionar sembradoras, motores, mecanismos de corte, fertilizantes o pilotos automáticos sin revisión independiente, seguridad funcional, simulación e instrumentación real. La compilación no convierte esta versión en software de operación.

## Próximos aportes

Se pueden incorporar errores de compilación, ensayos reproducibles, propuestas de documentación y código original adicional que haya sido revisado para datos y derechos. El objetivo es **preservar y permitir el estudio sin cambiar silenciosamente los originales**.
