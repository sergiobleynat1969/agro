# Visión y alcance

**Autor: Sergio Bleynat. Estado documental:** fuente principal VRT III, formularios y recursos en `main`; repositorio **público bajo Apache License 2.0**, con las exclusiones de terceros que se detallan en [publicación y licencias](08-publicacion-licencias.md). No hay pruebas funcionales de Windows. Véase [estado actual](ESTADO_ACTUAL.md).

**Propósito:** preservar y documentar una computadora agrícola de precisión desarrollada en Argentina. El material histórico está en VB.NET/Windows Forms y comprende algoritmos, simuladores, pruebas y comunicaciones con hardware propio. No se propone reescribirlo.

## Capacidades declaradas por sus desarrolladores (a contrastar con fuentes y ensayos)
- Dosificación individual de semillas por cuerpo de siembra mediante motores paso a paso.
- Dosificación por ejes de grupos de ocho cuerpos y cuatro circuitos/ejes para distintos insumos.
- Cinco mapas de prescripción simultáneos; dosis por zona de cada cuerpo transmitida como coeficiente.
- Corte automático cuerpo a cuerpo o por eje, con referencias al centro o límite del eje, sobre zonas de no trabajo o previamente trabajadas.
- Modelo cinemático tractor–antena GNSS–lanza–sembradora y corrección de velocidades distintas por cuerpo durante giros.
- Algoritmos predictivos/de filtrado del posicionamiento, descritos por sus autores como semejantes a Kalman dinámico.
- Sensores IR de semilla (error de conteo reportado de ~2 %), sensores de eje (~32 pulsos/vuelta) y ruedas; interfaz USB–CAN propia.
- Uso reportado exitoso en cinco sembradoras de más de cuarenta cuerpos, hasta la discontinuación comercial cercana a 2018.

Las cifras son históricas y **no acreditan precisión metrológica actual** sin reproducir las condiciones de ensayo.

## Criterio editorial
Distinguir siempre testimonio, código verificado, documentación técnica y medición. Preservar atribución a autores sin divulgar información personal sin su autorización.
