# Interfaz histórica: inventario visual y autoría

## Autoría declarada de las gráficas

El autor del software original confirmó el 11 de noviembre de 2026 que **diseñó personalmente los gráficos de la interfaz en Corel**, los convirtió a **GIF** y posteriormente los **editó en Photoshop**. También autorizó utilizar ese material gráfico en el proceso de recuperación y publicación del proyecto AGRO.

Este testimonio permite atribuir las gráficas originales de la aplicación a su creador. **No equivale a una revisión de licencias de DLL, bibliotecas, controladores, tipografías u otros materiales de terceros**, ni a autorización sobre diseños electrónicos o firmware realizados por colaboradores.

Las fotografías remitidas al proyecto son documentación de una instalación histórica en una computadora con pantalla táctil. Su fecha exacta, equipo, versión del ejecutable y autoría de cada fotografía todavía deben etiquetarse. Las primeras imágenes fueron compartidas en dos lotes de 20 y 4 fotos. Las imágenes aún no se han incorporado como archivos al repositorio.

## Elementos y pantallas identificados visualmente

| Área | Controles o datos observables | Utilidad documental |
|---|---|---|
| Pantalla operativa | Velocidad km/h, área trabajada ha, modelo de implemento, sky/field 2D/3D | Diseño HMI para cabina y vista de operación |
| Menú general | Pausa/continuar, grabar/nuevo/cargar, configuración, mapeo/guía, vista/zoom, salir | Mapa de navegación de la interfaz |
| Trabajos | Crear, cargar, guardar y exportar trabajo | Gestión de campañas/recorridos y persistencia |
| Vista | Alternancia 2D/3D, zoom y ángulo/inclinación | Rendering OpenGL y configuración visual |
| Mapeo y guía | Puntos A/B, trazado, ocultar, autopiloto | Guiado, líneas y seguimiento |
| Autopiloto | Puerto COM, 115200 baudios, conexión automática, parámetros | Integración serie; parámetros observados, no requisitos universales |
| Motores: conexión | Puerto COM, velocidad, conectar y consultar estado | Diagnóstico de red/controladores |
| Motores: posición | Coordenadas X/Y, hileras y cuatro ejes; anchos y límites | Geometría distribuida de cuerpos y ejes |
| Motores: pruebas | Simular clavado/encoder, velocidad manual/automática, enviar coeficiente | Validación de transmisión y actuación |
| Motores: tareas | Pulsos/vuelta, semillas y fertilizantes, kg/ha, gramos/vuelta | Calibración por implemento y producto |
| Motores: máquina | Número de motores, distancias, corrección de curvas, encoders | Configuración cinemática e individual |
| Mapeador | Ancho, offset GPS, distancia de enganche, implemento de arrastre, cinemática, áreas | Parámetros geométricos y de trabajo |
| GPS | Puertos COM para GPS e implemento, velocidades, conexiones | Configuración de adquisición |
| VRT | Cinco mapas de prescripción y cortes automáticos; referencia por centro | Dosificación variable y habilitaciones |
| VRT: carga | Importar mapas 1–5 y tiempo de reacción | Gestión espacial y temporización |

**Importante:** la presencia de botones en capturas demuestra que existían en la interfaz, **no por sí sola que cada función se probó en campo o con qué precisión**. Los parámetros visibles son ejemplos de configuración, no características certificadas.

## Plan de conservación de los recursos originales

1. Localizar los GIF/recursos referenciados por `Principal.resx`, `Principal.Designer.vb` y demás formularios.
2. Buscar los diseños fuente `.cdr` de Corel y `.psd` de Photoshop si todavía existen; no inventar ni sustituir originales.
3. Comparar hashes entre variantes; mantener la procedencia exacta de cada recurso.
4. Incorporar fotografías solo tras revisar que no expongan datos de lotes, clientes, matrículas o terceros.
5. Publicar la galería histórica con pies que indiquen versión, fecha confirmada o aproximada y explicación de los controles.
6. Conservar los GIF originales incluso si en el futuro se crea una presentación de documentación moderna.

La autoría de las gráficas fue afirmada expresamente por el desarrollador. La decisión sobre la licencia libre definitiva sigue pendiente.
