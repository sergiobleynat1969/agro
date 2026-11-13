/*
 * AGRO: datos NMEA sintéticos SIN acceso a COM, CAN, USB ni hardware.
 * NUEVA herramienta de ensayo; no reemplaza ni porta algoritmos históricos.
 * Referencia: AGRO.rar / simulador con volante / Emisor.vb.
 */
const RADIUS_METERS = 6371000;

export function nmeaChecksum(body) {
  if (typeof body !== 'string' || !body || /[$*\r\n]/.test(body)) throw new TypeError('Invalid NMEA body');
  let n = 0;
  for (const ch of body) n ^= ch.charCodeAt(0);
  return n.toString(16).toUpperCase().padStart(2, '0');
}

function coord(value, degWidth, max) {
  if (!Number.isFinite(value) || Math.abs(value) > max) throw new RangeError('Invalid coordinate');
  const abs = Math.abs(value);
  const deg = Math.floor(abs);
  const min = (abs - deg) * 60;
  return String(deg).padStart(degWidth, '0') + min.toFixed(6).padStart(9, '0');
}

function pad(n, width) { return String(n).padStart(width, '0'); }

export function makeRmc({ utc, latitude, longitude, speedKmh, courseDegrees }) {
  if (!(utc instanceof Date) || !Number.isFinite(utc.getTime())) throw new TypeError('Invalid UTC date');
  if (!Number.isFinite(speedKmh) || speedKmh < 0) throw new RangeError('Invalid speed');
  if (!Number.isFinite(courseDegrees)) throw new RangeError('Invalid heading');
  const time = pad(utc.getUTCHours(),2)+pad(utc.getUTCMinutes(),2)+pad(utc.getUTCSeconds(),2)+'.'+pad(utc.getUTCMilliseconds(),3);
  const date = pad(utc.getUTCDate(),2)+pad(utc.getUTCMonth()+1,2)+pad(utc.getUTCFullYear()%100,2);
  const heading = ((courseDegrees % 360) + 360) % 360;
  // Espacio en el campo de variacion magnetica, como en el simulador historico.
  const body = ['GPRMC',time,'A',coord(latitude,2,90),latitude<0?'S':'N',
    coord(longitude,3,180),longitude<0?'W':'E',
    (speedKmh/1.852).toFixed(2),heading.toFixed(2),date,' ',''].join(',');
  return '$'+body+'*'+nmeaChecksum(body)+'\r\n';
}

export function validateRmc(line) {
  if (typeof line !== 'string' || !/^\$GPRMC,[^*]*\*[0-9A-F]{2}\r\n$/.test(line)) return false;
  const star = line.indexOf('*');
  const body = line.slice(1,star);
  return body.split(',').length >= 12 && body.split(',')[2] === 'A' && nmeaChecksum(body) === line.slice(star+1,star+3);
}

// Geometria APROXIMADA solo para fabricar entradas ficticias;
// NO es el modelo Vincenty ni el modelo tractor-sembradora de AGRO.
export function syntheticPath({ samples=40, hz=5, mode='straight' } = {}) {
  if (!Number.isInteger(samples) || samples < 1 || samples > 100000) throw new RangeError('Invalid samples');
  if (!Number.isInteger(hz) || hz < 1 || hz > 20) throw new RangeError('Invalid Hz');
  if (!['straight','curve','stop'].includes(mode)) throw new RangeError('Unknown mode');
  const base=Date.UTC(2015,6,15,12,0,0);
  let lat=-33, lon=-61;
  const result=[];
  for(let i=0;i<samples;i++){
    const fraction=samples===1?0:i/(samples-1);
    const heading=mode==='curve'?25+fraction*95:90;
    const speed=mode==='stop' && fraction>=0.5?0:9;
    result.push(makeRmc({utc:new Date(base+Math.round(i*1000/hz)),
      latitude:lat,longitude:lon,speedKmh:speed,courseDegrees:heading}));
    const meters=(speed/3.6)/hz, angle=heading*Math.PI/180;
    lat+=(meters*Math.cos(angle)/RADIUS_METERS)*180/Math.PI;
    lon+=(meters*Math.sin(angle)/(RADIUS_METERS*Math.cos(lat*Math.PI/180)))*180/Math.PI;
  }
  return result;
}
