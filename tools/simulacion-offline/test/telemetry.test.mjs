import test from 'node:test';
import assert from 'node:assert/strict';
import {AGRO_TELEMETRY_LAYOUT as L,inspectAgroFrame,syntheticAgroFrame} from '../src/telemetry.mjs';

test('layout histórico: 90 x 14 y 8 x 45',()=>{
 assert.equal(L.bodyWidth,14);assert.equal(L.moduleWidth,45);
 assert.equal(L.bodiesOnlyHexLength,1260);assert.equal(L.completeHexLength,1620);
});
test('trama sintética completa corresponde a los 90 cuerpos y 8 módulos',()=>{
 const s=syntheticAgroFrame();assert.equal(s.length,1624); // L+1620+Z+CRLF
 const frame=inspectAgroFrame(s);
 assert.equal(frame.variant,'cuerpos+modulos');assert.equal(frame.bodies.length,90);
 assert.equal(frame.modules.length,8);assert.equal(frame.blockCount,18);
 assert.equal(frame.bodies[0].number,1);
 assert.equal(frame.bodies[89].block,18);
 assert.equal(frame.bodies[0].seeds,12);
 assert.equal(frame.bodies[0].speedMetersPerSecond,2.5);
 assert.equal(frame.modules[0].loadPin1,400);
 assert.equal(frame.modules[7].accelerometerZAvg,50);
});
test('lector histórico ReadLine elimina LF pero conserva CR',()=>{
 const s=syntheticAgroFrame().slice(0,-1);
 assert.equal(s.length,1623); // chequeo exacto observado en receptor.vb
 assert.equal(s.charAt(1621),'Z');
 assert.equal(s.charAt(1622),'\r');
 assert.equal(inspectAgroFrame(s).variant,'cuerpos+modulos');
});
test('variante anterior de solo cuerpos 1262 caracteres',()=>{
 const s=syntheticAgroFrame({variant:'solo-cuerpos',newline:''});
 assert.equal(s.length,1262);assert.equal(s.charAt(1261),'Z');
 const x=inspectAgroFrame(s);assert.equal(x.modules.length,0);
});
test('el simulador incluye otra variante terminada en F sin CRLF',()=>{
 const s=syntheticAgroFrame({terminator:'F'});
 assert.equal(s.length,1622);assert.equal(inspectAgroFrame(s).terminator,'F');
});
test('rechaza terminadores inválidos y trama incompleta',()=>{
 const s=syntheticAgroFrame();
 assert.throws(()=>inspectAgroFrame('A'+s.slice(1)),e=>e.code==='PREFIX');
 assert.throws(()=>inspectAgroFrame(s.replace(/Z\r\n$/,'X\r\n')),e=>e.code==='TERMINATOR');
 assert.throws(()=>inspectAgroFrame(s.slice(0,20)+'Z'),e=>e.code==='LENGTH');
});
test('rechaza un carácter no hexadecimal sin perder alineación',()=>{
 const s=syntheticAgroFrame();
 const corrupt=s.slice(0,300)+'G'+s.slice(301);
 assert.throws(()=>inspectAgroFrame(corrupt),e=>e.code==='NON_HEX');
});
test('acepta hex lowercase y respeta los límites de segmentos',()=>{
 const s=syntheticAgroFrame().replace(/[ABCDEF]/g,m=>m.toLowerCase());
 const x=inspectAgroFrame(s);
 assert.equal(x.bodies[0].raw.length,14);assert.equal(x.modules[0].raw.length,45);
});
test('datos de ensayo inválidos se rechazan',()=>{
 assert.throws(()=>syntheticAgroFrame({seedCount:-1}),RangeError);
 assert.throws(()=>syntheticAgroFrame({speedRaw:4096}),RangeError);
 assert.throws(()=>syntheticAgroFrame({variant:'desconocido'}),RangeError);
 assert.throws(()=>syntheticAgroFrame({newline:'\r\r\n'}),RangeError);
});
test('genera 90 cuerpos con valores sintéticos cero para la parada',()=>{
 const s=syntheticAgroFrame({seedCount:0,speedRaw:0});
 const f=inspectAgroFrame(s);
 assert.ok(f.bodies.every(x=>x.seeds===0&&x.speedMetersPerSecond===0));
});
