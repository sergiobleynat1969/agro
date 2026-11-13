/*
 * AGRO - inspector estructural y generador de TELEMETRIA SINTETICA (offline).
 * Nuevo instrumento de laboratorio, NO emulacion del firmware real.
 * Formato derivado del código VB.NET histórico del paquete de simuladores.
 * Sin acceso a puertos, redes, maquinas o dispositivos.
 */
const BODY_FIELDS = [
  ['seeds',3], ['speedRaw',3], ['totalD',2], ['totalM',2],
  ['indexC',2], ['fertilizerNibble',1], ['seedSensorStatus',1]
];
const MODULE_FIELDS = [
  ['loadPin1',4],['loadPin2',4],['loadPin3',4],['loadPin4',4],
  ['seedingAxle',2],['fertilizerInlineAxle',2],['fertilizerLateralAxle',2],
  ['cardan',2],['seedsHopper',2],['fertilizerInlineHopper',2],
  ['fertilizerLateralHopper',2],['accelerometerXMax',3],
  ['accelerometerXAvg',2],['accelerometerYMax',3],
  ['accelerometerYAvg',2],['accelerometerZMax',3],['accelerometerZAvg',2]
];
const BODY_WIDTH = BODY_FIELDS.reduce((n,[,w])=>n+w,0);
const MODULE_WIDTH = MODULE_FIELDS.reduce((n,[,w])=>n+w,0);
export const AGRO_TELEMETRY_LAYOUT = Object.freeze({
  bodies:90, bodyWidth:BODY_WIDTH, bodyBlocks:18, bodiesPerBlock:5,
  modules:8, moduleWidth:MODULE_WIDTH,
  bodiesOnlyHexLength:90*BODY_WIDTH,
  completeHexLength:90*BODY_WIDTH+8*MODULE_WIDTH
});
export class AgroFrameError extends Error {
  constructor(code,message){ super(message);this.name='AgroFrameError';this.code=code; }
}
function parseSegment(hex,fields){
  const item={};let at=0;
  for(const [name,width] of fields){item[name]=parseInt(hex.slice(at,at+width),16);at+=width;}
  return item;
}
function assertHex(hex){
  if(!/^[0-9a-fA-F]+$/.test(hex))throw new AgroFrameError('NON_HEX','La carga debe ser hexadecimal');
}
/**
 * Inspecciona el cuerpo en bruto, sin convertir los valores a dosis ni acciones.
 * Terminaciones conocidas: L...Z\r\n (Emisor/codificar), L...F (variante antigua).
 * El ReadLine clásico retira \n pero puede conservar \r, que explicaría 1623 chars.
 */
export function inspectAgroFrame(line){
  if(typeof line!=='string')throw new TypeError('Se requiere texto');
  if(line.length>1700)throw new AgroFrameError('TOO_LONG','Trama demasiado larga');
  let stripped=line;
  if(stripped.endsWith('\r\n'))stripped=stripped.slice(0,-2);
  else if(stripped.endsWith('\r')||stripped.endsWith('\n'))stripped=stripped.slice(0,-1);
  if(stripped.length<2||stripped[0]!=='L')throw new AgroFrameError('PREFIX','Falta delimitador L');
  const terminator=stripped.at(-1);
  if(terminator!=='Z'&&terminator!=='F')throw new AgroFrameError('TERMINATOR','Falta delimitador Z o F');
  const payload=stripped.slice(1,-1);
  const version=payload.length===AGRO_TELEMETRY_LAYOUT.completeHexLength?'cuerpos+modulos':
    payload.length===AGRO_TELEMETRY_LAYOUT.bodiesOnlyHexLength?'solo-cuerpos':null;
  if(!version)throw new AgroFrameError('LENGTH','Longitud inesperada '+payload.length+'; esperada 1260 o 1620');
  assertHex(payload);
  const bodies=[];
  for(let i=0;i<AGRO_TELEMETRY_LAYOUT.bodies;i++){
    const raw=payload.slice(i*BODY_WIDTH,(i+1)*BODY_WIDTH);
    const values=parseSegment(raw,BODY_FIELDS);
    bodies.push({number:i+1,block:Math.floor(i/5)+1,positionInBlock:i%5+1,
      ...values,speedMetersPerSecond:values.speedRaw/100,raw});
  }
  const modules=[];
  if(version==='cuerpos+modulos'){
    const base=AGRO_TELEMETRY_LAYOUT.bodiesOnlyHexLength;
    for(let i=0;i<AGRO_TELEMETRY_LAYOUT.modules;i++){
      const raw=payload.slice(base+i*MODULE_WIDTH,base+(i+1)*MODULE_WIDTH);
      modules.push({number:i+1,...parseSegment(raw,MODULE_FIELDS),raw});
    }
  }
  return {variant:version,terminator,payloadHexLength:payload.length,
    bodies,modules,blockCount:18};
}
function toHex(value,width,label){
  if(!Number.isInteger(value)||value<0||value>=16**width)
    throw new RangeError('Fuera de rango: '+label+'='+value+' (ancho '+width+')');
  return value.toString(16).toUpperCase().padStart(width,'0');
}
function encodeFields(fields,values){
  return fields.map(([name,width])=>toHex(values[name]??0,width,name)).join('');
}
/** Tramas ficticias para pruebas de parser; NO reflejan telemetría medida. */
export function syntheticAgroFrame({variant='cuerpos+modulos',terminator='Z',
  newline=undefined,seedCount=12,speedRaw=250}={}){
  if(!['cuerpos+modulos','solo-cuerpos'].includes(variant))throw new RangeError('Variante desconocida');
  if(!['Z','F'].includes(terminator))throw new RangeError('Terminador desconocido');
  if(newline===undefined)newline=terminator==='Z'?'\r\n':'';
  if(!['','\n','\r','\r\n'].includes(newline))throw new RangeError('Fin de línea incorrecto');
  const body=encodeFields(BODY_FIELDS,{
    seeds:seedCount,speedRaw,totalD:2,totalM:1,indexC:0,
    fertilizerNibble:0,seedSensorStatus:1
  });
  let payload=body.repeat(90);
  if(variant==='cuerpos+modulos'){
    const mod=encodeFields(MODULE_FIELDS,{
      loadPin1:400,loadPin2:400,loadPin3:400,loadPin4:400,
      seedingAxle:10,fertilizerInlineAxle:6,fertilizerLateralAxle:6,
      cardan:8,seedsHopper:60,fertilizerInlineHopper:40,
      fertilizerLateralHopper:40,accelerometerXMax:100,
      accelerometerXAvg:50,accelerometerYMax:100,
      accelerometerYAvg:50,accelerometerZMax:100,accelerometerZAvg:50
    });
    payload+=mod.repeat(8);
  }
  return 'L'+payload+terminator+newline;
}
