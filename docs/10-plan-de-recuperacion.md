# Hoja de ruta: rescate sin reescritura

## M0: custodia y trazabilidad
- [x] Identificar archivo maestro y variantes.
- [x] Localizar fuentes legibles de módulos esenciales.
- [ ] Respaldar originales con hashes y redundancia bajo custodia de sus autores.
- [ ] Incorporar esquemáticos, PCB y firmware solo cuando los aporten sus titulares.

## M1: documentación técnica
- [ ] Comparar diez variantes por módulo y método.
- [ ] Identificar versión utilizada en campo.
- [ ] Reconstruir desde los fuentes los algoritmos NMEA, cinemática, mapas, motores y sensores.
- [ ] Especificar protocolo CAN a partir de codificador, decodificador, firmware y trazas.

## M2: entorno reproducible
- [ ] Recuperar herramientas .NET y dependencias legítimas.
- [ ] Intentar compilación sin alterar originales.
- [ ] Ejecutar simuladores en VM aislada con datos ficticios.
- [ ] Documentar casos de curva, dosificación, zonas excluidas y fallas de comunicación.

## M3: preparación de la liberación
- [ ] Autoría, titularidad, autorizaciones y licencias.
- [ ] Revisión de secretos, datos de lotes y componentes externos.
- [ ] Selección de un árbol de fuentes coherente, más variantes documentadas.
- [ ] Créditos y documentos históricos autorizados.

## M4: GitHub
- [x] Repositorio privado creado.
- [x] README inicial incorporado.
- [ ] Revisar y aprobar documentación técnica.
- [ ] Importar fuentes seguros en un PR independiente.
- [ ] Publicar firmware/planos autorizados cuando aparezcan.
- [ ] Decidir **expresamente** cuándo pasar a público.

No son requisitos: reprogramar el sistema, modernizarlo, montar CI/CD ni utilizar GitHub Actions.
