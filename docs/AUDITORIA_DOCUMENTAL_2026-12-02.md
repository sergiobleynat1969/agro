# AGRO — Auditoría documental del 2 de diciembre de 2026

> **Actualización posterior, 02/12/2026:** luego de redactar este informe, el responsable hizo **público** el repositorio y confirmó la autoría original a nombre de **Sergio Bleynat**. Se agregó **Apache License 2.0**, un archivo NOTICE y se corrigieron las referencias de licencia y titularidad en la documentación. Las menciones al estado privado o a la ausencia de licencia más abajo describen el momento inicial de esta auditoría y **ya no son el estado vigente**. Véase [ESTADO_ACTUAL.md](ESTADO_ACTUAL.md).

**Alcance:** lectura directa de main y de los PR #1, #5, #8, #9 y #10 ya fusionados. Se revisaron 34 archivos Markdown de historia, arquitectura, fuentes, compilación, simuladores, fotografías y seguridad, además de tres plantillas de Issues. Se inspeccionaron 154 referencias Markdown en esos 34 documentos: **cero enlaces internos/relativos sin destino en el árbol GitHub**. Las URL externas no se validaron.

**Prueba repetida:** el banco de simulación offline v0.4 del ZIP conservado ejecutó 55 pruebas con Node.js 22 el 02/12/2026: **55 aprobadas, 0 fallidas**. Esto no implica compilación VB.NET ni ejecución del firmware.

## Contradicciones corregidas

- README de VRT III: decía que faltaban Principal.vb, Principal.Designer.vb, el proyecto y los gráficos, aunque ya existen en main. Ahora describe **32 fuentes VB.NET, 31 Compile, proyecto y 104 recursos gráficos originales**.
- README del lote 2: trataba los gráficos como pendientes; se actualizó conforme al PR #9 fusionado.
- Índice, hoja de ruta y decisiones: se corrigieron los estados de los cinco PR y la decisión de abrir el repositorio.
- Laboratorio Windows: dejó de recomendar la antigua rama del PR #9 y utiliza main.
- Simuladores: los antiguos informes de 8/23/33 tests quedaron identificados como hitos anteriores; **55/55** corresponde a la suite v0.4 verificada. Se reparó una referencia a un informe inexistente.
- Se separaron los **18 proyectos históricos de simuladores VB.NET en ZIP privado** del **banco de simulación Node.js nuevo, incluido en main**.

## Inventario verificado

- VRT III: 32 fuentes VB.NET, incluido el formulario principal, archivos .sln/.vbproj, RESX y 104 recursos.
- Galería: 24 fotografías históricas editadas y 3 montajes, sin sus originales privados.
- Node.js: herramientas offline sintéticas, con pruebas verificadas.
- Fuera de GitHub: las 12 DLL históricas del programa, DLL de los simuladores, el RAR maestro, PFX, bases de campo, firmware, PCB y esquemáticos no autorizados o no recuperados.

## Límites reales

El repositorio GitHub **seguía privado** en esta verificación, aunque su responsable decidió abrirlo. No hay en la conexión actual una acción administrativa para cambiar visibilidad. **No se ha elegido una licencia abierta general**.

La revisión documental no equivale a una auditoría forense completa de secretos, una resolución de derechos de todos los colaboradores, ni una validación en Windows o maquinaria. No se ejecutó el software VB.NET histórico ni se comprobó la transmisión por COM virtual.

**Referencia de estado vigente:** [ESTADO_ACTUAL.md](ESTADO_ACTUAL.md). Los informes fechados anteriores se conservan como evidencia de su momento.
