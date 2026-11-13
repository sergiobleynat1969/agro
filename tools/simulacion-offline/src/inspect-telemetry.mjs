/* Solo lee archivos ASCII locales; sin serial/USB/CAN/red. */
import {readFile,stat} from 'node:fs/promises';
import {resolve} from 'node:path';
import {inspectAgroFrame} from './telemetry.mjs';
const input=process.argv[2];
if(!input){console.error('Uso: node src/inspect-telemetry.mjs ruta/al/archivo.txt');process.exitCode=2;}
else{
 const path=resolve(input);
 const info=await stat(path);
 if(info.size>10_000_000)throw new Error('Archivo supera el limite de 10 MB');
 const raw=await readFile(path,'ascii');
 const lines=raw.split('\n').filter(Boolean);
 let ok=0,bad=0,legacy=0,full=0;
 const errors=[];
 for(const [idx,line] of lines.entries()){
   try {const x=inspectAgroFrame(line);
     ok++;if(x.variant==='solo-cuerpos')legacy++;else full++;
   }catch(e){bad++;if(errors.length<10)errors.push({line:idx+1,code:e.code||'ERROR',detail:e.message});}
 }
 console.log(JSON.stringify({file:path,total:lines.length,ok,bad,
   variantCounts:{bodiesOnly:legacy,full},errors},null,2));
 if(bad)process.exitCode=1;
}
