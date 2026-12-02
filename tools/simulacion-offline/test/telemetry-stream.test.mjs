import test from 'node:test';
import assert from 'node:assert/strict';
import {syntheticAgroFrame} from '../src/telemetry.mjs';
import {AgroAsciiStream} from '../src/telemetry-stream.mjs';

test('reconstruye tramas completas fragmentadas arbitrariamente',()=>{
 const txt=syntheticAgroFrame().repeat(3);const reader=new AgroAsciiStream();
 const got=[];for(let i=0;i<txt.length;i+=19)got.push(...reader.feed(txt.slice(i,i+19)));
 assert.equal(got.length,3);assert.equal(reader.finish().stats.invalid,0);
 assert.equal(reader.finish().incompleteBytes,0);
});
test('reconoce mensajes viejos, completos y F concatenados',()=>{
 const reader=new AgroAsciiStream();
 const txt='\r\n'+syntheticAgroFrame({variant:'solo-cuerpos',newline:''})+
   syntheticAgroFrame({terminator:'F'})+'\r\n'+syntheticAgroFrame();
 const got=reader.feed(txt);
 assert.deepEqual(got.map(x=>x.variant),['solo-cuerpos','cuerpos+modulos','cuerpos+modulos']);
 assert.equal(reader.finish().incompleteBytes,0);
});
test('se resincroniza despues de una trama completa corrupta',()=>{
 const frame=syntheticAgroFrame();const bad=frame.slice(0,100)+'X'+frame.slice(101);
 const reader=new AgroAsciiStream();
 const got=reader.feed(bad+frame);
 assert.equal(got.length,1);assert.equal(reader.stats.invalid,1);
 assert.ok(reader.stats.discardedBytes>=1622);
});
test('identifica la ultima trama incompleta',()=>{
 const reader=new AgroAsciiStream();reader.feed(syntheticAgroFrame().slice(0,88));
 assert.equal(reader.finish().incompleteBytes,88);
});
test('limites de memoria impiden fragmentos masivos',()=>{
 const reader=new AgroAsciiStream();
 assert.throws(()=>reader.feed('X'.repeat(65537)),RangeError);
 assert.throws(()=>new AgroAsciiStream({maxBuffer:100}),RangeError);
});


test('resincroniza inmediatamente tras un mensaje truncado antes del siguiente L',()=>{
 const reader=new AgroAsciiStream();
 const valid=syntheticAgroFrame();
 const recovered=reader.feed(valid.slice(0,300)+valid);
 assert.equal(recovered.length,1);
 assert.equal(reader.stats.invalid,1);
 assert.equal(reader.stats.discardedBytes,300);
 assert.equal(reader.finish().incompleteBytes,0);
});

test('resincroniza ante fragmentos sucesivos si hay una nueva L',()=>{
 const reader=new AgroAsciiStream();const valid=syntheticAgroFrame();
 assert.equal(reader.feed(valid.slice(0,900)).length,0);
 assert.equal(reader.feed(valid.slice(0,23)).length,0);
 const got=reader.feed(valid.slice(23));
 assert.equal(got.length,1);
 assert.equal(reader.stats.invalid,1);
 assert.equal(reader.stats.discardedBytes,900);
});
