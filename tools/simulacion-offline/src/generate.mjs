import { mkdir, writeFile } from 'node:fs/promises';
import { resolve, dirname } from 'node:path';
import { fileURLToPath } from 'node:url';
import { syntheticPath } from './gps.mjs';

const out = process.argv[2] ? resolve(process.argv[2]) : resolve(dirname(fileURLToPath(import.meta.url)), '../fixtures');
await mkdir(out,{recursive:true});
for (const mode of ['straight','curve','stop']) {
  const trace = syntheticPath({ mode, samples:40, hz:5 });
  await writeFile(resolve(out,mode+'.nmea'),trace.join(''),'ascii');
  console.log(mode+': '+trace.length+' sentencias NMEA escritas en archivo');
}
