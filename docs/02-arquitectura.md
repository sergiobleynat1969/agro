# Arquitectura funcional original (reconstrucción preliminar)

**Desarrollo original de Sergio Bleynat, publicado bajo Apache 2.0.** Este es un diagrama documental, no un esquema de seguridad validado para maquinaria. [Estado y derechos](08-publicacion-licencias.md).

```mermaid
flowchart TD
  NMEA[GNSS/NMEA] --> DEC[Decodificador y validación]
  DEC --> EST[Estimación cinemática tractor y sembradora]
  GEO[Antena GPS / tractor / lanza / articulación / cuerpos] --> EST
  EST --> POS[Posición y velocidad por cuerpo]
  MAP[Hasta 5 mapas de prescripción] --> DOS[Decisión agronómica]
  COB[Áreas trabajadas y zonas excluidas] --> DOS
  POS --> DOS
  DOS --> COEF[Coeficientes y órdenes de habilitación]
  COEF --> CAN[Puerto serie / interfaz USB-CAN]
  CAN --> ACT[Controladores y sensores]
  ACT --> CAN
  POS --> GRAF[Visualización OpenGL]
  DOS --> GRAF
  DB[SQLite] <--> GRAF
```

**Fuentes disponibles:** [VRT III con `Principal.vb`, solución y gráficos](../software/computadora-vbnet/vrt-iii/README.md); [mapa de código real](03-mapa-codigo.md). El diagrama **no muestra un sistema reconstruido o probado**: representa la arquitectura histórica inferida.

**Advertencia:** es una vista conceptual. El límite exacto entre los cálculos de PC y firmware, el ciclo temporal, los reintentos y los estados seguros solo pueden afirmarse tras analizar código y trazas.

## Evidencia de módulos
| Dominio | Archivos a analizar |
|---|---|
| NMEA | `GPS.vb` |
| Cinemática | `Cinematico_simplificado.vb`, otros modelos históricos |
| Banderillero/cobertura | `Banderillero.vb` |
| Mapas y dosis | `VariableRate.vb` |
| Sembradora | `Sembradora.vb` |
| Motores | `Motores.vb` |
| Dibujo | `OGLvb.vb`, `Principal.vb` |
| Persistencia | `Principal.vb`, SQLite |

## Separación de responsabilidades a verificar
- Posicionamiento y modelado de cada cuerpo en PC.
- Selección de zona, prescripción y coeficientes de aplicación.
- Codificación de mensajes y actuación distribuida.
- Adquisición de telemetría, alarmas y controles de seguridad.
