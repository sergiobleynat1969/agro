/* Genera SOLO archivos de datos ficticios (sin puertos serie). */
import {mkdir,writeFile} from 'node:fs/promises';
import {resolve,dirname} from 'node:path';
import {fileURLToPath} from 'node:url';
import {syntheticAgroFrame} from './telemetry.mjs';
const target=process.argv[2]?resolve(process.argv[2]):
  resolve(dirname(fileURLToPath(import.meta.url)),'../fixtures');
await mkdir(target,{recursive:true});
for (const scenario of ['marcha','parada','sin_modulos']){
  const frames=Array.from({length:20},(_,i)=>syntheticAgroFrame({
    variant:scenario==='sin_modulos'?'solo-cuerpos':'cuerpos+modulos',
    seedCount:scenario==='parada'&&i>=10?0:12,
    speedRaw:scenario==='parada'&&i>=10?0:250
  }));
  await writeFile(resolve(target,scenario+'.txt'),frames.join(''),'ascii');
  console.log(scenario+': '+frames.length+' tramas ficticias, sin transmision');
}
