/*
 * Reconstruccion offline de tramas AGRO a partir de fragmentos arbitrarios.
 * NO abre puertos, NO manda comandos y NO es el firmware original.
 */
import {inspectAgroFrame, AGRO_TELEMETRY_LAYOUT as L} from './telemetry.mjs';
const OLD=L.bodiesOnlyHexLength+2;
const FULL=L.completeHexLength+2;
export class AgroAsciiStream {
  constructor({maxBuffer=65536}={}) {
    if(!Number.isInteger(maxBuffer)||maxBuffer<FULL||maxBuffer>1000000)
      throw new RangeError('maxBuffer fuera de rango');
    this.maxBuffer=maxBuffer;
    this.buffer='';
    this.stats={frames:0,full:0,bodiesOnly:0,invalid:0,discardedBytes:0};
  }
  feed(chunk) {
    if(typeof chunk!=='string')throw new TypeError('El fragmento debe ser texto');
    if(chunk.length>this.maxBuffer)throw new RangeError('Fragmento demasiado grande');
    this.buffer+=chunk;
    const result=[];
    while(this.buffer.length){
      const skipped=/^[\r\n\t ]+/.exec(this.buffer);
      if(skipped){this.buffer=this.buffer.slice(skipped[0].length);continue;}
      if(this.buffer[0]!=='L'){
        let n=this.buffer.indexOf('L');if(n<0)n=this.buffer.length;
        this.stats.discardedBytes+=n;
        this.buffer=this.buffer.slice(n);
        continue;
      }
      if(this.buffer.length<OLD)break;
      const endsOld=['Z','F'].includes(this.buffer[OLD-1]);
      const endsFull=this.buffer.length>=FULL&&['Z','F'].includes(this.buffer[FULL-1]);
      let parsed=null; let size=0;
      if(endsOld){
        try { parsed=inspectAgroFrame(this.buffer.slice(0,OLD));size=OLD; }
        catch { /* Tal vez corresponda al formato completo. */ }
      }
      if(!parsed&&endsFull){
        try { parsed=inspectAgroFrame(this.buffer.slice(0,FULL));size=FULL; }
        catch { /* Trama corrupta; resincronizar. */ }
      }
      // El payload hex no admite la letra L. Una segunda L significa que
      // el mensaje anterior fue truncado/corrupto y debe resincronizarse
      // sin esperar hasta completar la longitud máxima.
      if(!parsed){
        const nextStart=this.buffer.indexOf('L',1);
        if(nextStart>0){
          this.stats.invalid++;
          this.stats.discardedBytes+=nextStart;
          this.buffer=this.buffer.slice(nextStart);
          continue;
        }
      }
      if(parsed){
        result.push(parsed);
        this.stats.frames++;
        if(parsed.variant==='solo-cuerpos')this.stats.bodiesOnly++;
        else this.stats.full++;
        this.buffer=this.buffer.slice(size);
        continue;
      }
      if(this.buffer.length<FULL)break;
      this.stats.invalid++;
      const next=this.buffer.indexOf('L',1);
      const lost=next<0?this.buffer.length:next;
      this.stats.discardedBytes+=lost;
      this.buffer=this.buffer.slice(lost);
    }
    if(this.buffer.length>this.maxBuffer)throw new RangeError('Buffer de lectura agotado');
    return result;
  }
  finish(){
    const rest=this.buffer.replace(/^[\s]+|[\s]+$/g,'');
    return {stats:{...this.stats},incompleteBytes:rest.length};
  }
}
