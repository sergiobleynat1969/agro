/*
 * AGRO — cinta de reproducción sintética para futura integración por COM VIRTUAL.
 * Solamente genera bytes y cronograma de fixtures; no abre puertos, red ni hardware.
 * El cronograma es un artefacto de laboratorio, NO parte del protocolo histórico.
 */
import {createHash} from 'node:crypto';
import {mkdir,writeFile} from 'node:fs/promises';
import {join} from 'node:path';

function sha256(value) {return createHash('sha256').update(value).digest('hex');}
export function buildReplayTape(scenario) {
  if (!scenario || !Array.isArray(scenario.events) || scenario.events.length<1 ||
      scenario.events.length>5000 || scenario.samples!==scenario.events.length ||
      !Number.isInteger(scenario.hz) || scenario.hz<1 || scenario.hz>20) {
    throw new TypeError('Escenario inválido para la cinta');
  }
  const gpsParts=[],telemetryParts=[];
  let gpsOffset=0,telemetryOffset=0;
  const timeline=[];
  for (const [i,e] of scenario.events.entries()) {
    if (!e || e.tick!==i || !Number.isFinite(e.tMs) ||
        (e.gps!==null && typeof e.gps!=='string') ||
        (e.telemetry!==null && typeof e.telemetry!=='string')) {
      throw new TypeError('Evento de cinta inválido');
    }
    const gpsChunk=e.gps??'', telemetryChunk=e.telemetry??'';
    // Los mensajes del experimento son ASCII; los offsets refieren a bytes.
    if (!/^[\x00-\x7F]*$/.test(gpsChunk) || !/^[\x00-\x7F]*$/.test(telemetryChunk))
      throw new RangeError('Canal de cinta no ASCII');
    timeline.push({
      tick:i,tMs:e.tMs,
      gpsOffset,gpsBytes:Buffer.byteLength(gpsChunk,'ascii'),
      telemetryOffset,telemetryBytes:Buffer.byteLength(telemetryChunk,'ascii')
    });
    gpsOffset+=Buffer.byteLength(gpsChunk,'ascii');
    telemetryOffset+=Buffer.byteLength(telemetryChunk,'ascii');
    gpsParts.push(gpsChunk);telemetryParts.push(telemetryChunk);
  }
  const files={
    'gps.nmea':gpsParts.join(''), 'telemetry.txt':telemetryParts.join(''),
    'timeline.ndjson':timeline.map(e=>JSON.stringify(e)).join('\n')+'\n'
  };
  const manifest={
    schema:'agro.synthetic.replay-tape.v1',synthetic:true,
    mode:scenario.mode,samples:scenario.samples,hz:scenario.hz,
    activeBodies:scenario.activeBodies,
    files:Object.fromEntries(Object.entries(files).map(([name,content])=>
      [name,{bytes:Buffer.byteLength(content,'ascii'),sha256:sha256(content)}])),
    warning:'Solo datos ficticios: no transmitir a CAN, firmware, motores ni maquinas. Offsets/ticks NO pertenecen a trama historica.'
  };
  files['manifest.json']=JSON.stringify(manifest,null,2)+'\n';
  return {files,manifest,timeline};
}
export async function writeReplayTape(scenario,directory) {
  if (typeof directory!=='string'||!directory.trim()) throw new TypeError('Destino obligatorio');
  const tape=buildReplayTape(scenario);
  // Evita sobrescritura accidental: falla cuando el directorio ya existe.
  await mkdir(directory,{recursive:false});
  for (const [name,data] of Object.entries(tape.files)) {
    await writeFile(join(directory,name),data,{encoding:'ascii',flag:'wx'});
  }
  return tape.manifest;
}
