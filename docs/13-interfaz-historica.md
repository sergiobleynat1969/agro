# Interfaz histórica: inventario visual y autoría

## Autoría declarada de las gráficas

**Sergio Bleynat**, autor del desarrollo original de AGRO, confirmó el 11 de noviembre de 2026 que **diseñó personalmente los gráficos de la interfaz en Corel**, los convirtió a **GIF** y posteriormente los **editó en Photoshop**. También autorizó utilizar ese material gráfico en el proceso de recuperación y publicación del proyecto AGRO.

Las gráficas originales de la aplicación incorporadas a GitHub se atribuyen a **Sergio Bleynat** y se publican bajo [Apache 2.0](../LICENSE). **No equivale a una revisión de licencias de DLL, bibliotecas, controladores, tipografías u otros materiales de terceros**, ni a autorización sobre diseños electrónicos o firmware realizados por colaboradores.

Las **24 fotografías originales fueron tomadas el 11 de noviembre de 2026** por el autor del software sobre la tablet de una de las máquinas que **todavía funciona**, según su testimonio. Documentan una interfaz del desarrollo histórico de aproximadamente 2015–2018, pero **no fueron capturadas en 2015**. Llegaron en dos lotes de 20 y 4 imágenes. La variante exacta del ejecutable aún está pendiente de identificar. Sus versiones recortadas/sanitizadas, con nombres ficticios, ya están incorporadas a [`main`](galeria/README.md) mediante el [PR #8 fusionado](https://github.com/sergiobleynat1969/agro/pull/8); los originales no se subirán sin editar.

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

## Estado de conservación de los recursos originales

**Completado:** el PR #9 integró 32 imágenes de Textures, 71 de la carpeta histórica de ejecución y un ícono; sus hashes y versiones están [documentados](../software/computadora-vbnet/vrt-iii/RECUPERACION_RECURSOS_Y_LAB.md). El PR #8 fusionó las 24 fotografías editadas y tres montajes. Estas evidencias ya se encuentran en `main`.

**Pendiente:** buscar si subsisten archivos editables Corel `.cdr` y Photoshop `.psd`, comparar otras variantes, acreditar derechos de elementos de terceros y verificar la versión exacta de la tablet. La galería no implica validación de funciones de campo.

## Procedimiento histórico de conservación (ya parcialmente cumplido)

1. Localizar los GIF/recursos referenciados por `Principal.resx`, `Principal.Designer.vb` y demás formularios.
2. Buscar los diseños fuente `.cdr` de Corel y `.psd` de Photoshop si todavía existen; no inventar ni sustituir originales.
3. Comparar hashes entre variantes; mantener la procedencia exacta de cada recurso.
4. Publicar exclusivamente recortes/ediciones con nombres de máquinas, trabajos y lotes sustituidos por ejemplos ficticios; la galería del PR #8 utiliza fotografías reales editadas, no recreaciones de IA.
5. Publicar la galería histórica con pies que indiquen versión, fecha confirmada o aproximada y explicación de los controles.
6. Conservar los GIF originales incluso si en el futuro se crea una presentación de documentación moderna.

La autoría de las gráficas originales corresponde a **Sergio Bleynat** y el contenido propio está publicado bajo [Apache License 2.0](../LICENSE). No se alteran los derechos de los componentes de terceros.
