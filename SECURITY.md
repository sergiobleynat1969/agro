# Seguridad — archivo histórico AGRO

El repositorio conserva código de investigación y operación agrícola de 2015–2018. **No está validado para actuar sobre máquinas, motores, GPS conectado, CAN real, dosificación ni pilotos automáticos.** Una compilación satisfactoria no implica seguridad funcional.

## Informar vulnerabilidades o datos sensibles

Si encontrás contraseñas, claves, datos privados de productores, información identificable, controles remotos no intencionados o un fallo de seguridad, **no publiques el secreto en un Issue ni abras un PR que lo reproduzca**.

Usá la opción **Report a vulnerability** de la pestaña *Security* del repositorio cuando esté disponible, o contactá al responsable por un canal privado antes de divulgarlo. Si el canal no está habilitado, no adjuntes el secreto a una discusión pública.

Para errores ordinarios de documentación, formatos NMEA o simuladores sintéticos sin información sensible, sí pueden utilizarse Issues públicos.

## Regla de ejecución

- Los generadores nuevos de `tools/simulacion-offline` solo trabajan en memoria y archivos ficticios; no conectan dispositivos.
- Toda compilación de proyectos históricos debe realizarse en VM Windows aislada y con snapshot.
- No conectar hardware agrícola, adaptadores CANUSB/LAWICEL, motores ni puertos de dispositivos reales durante el rescate.
- El material se publica como **archivo histórico, sin soporte operativo ni certificación**.
