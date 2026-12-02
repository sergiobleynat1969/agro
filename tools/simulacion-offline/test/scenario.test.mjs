import test from 'node:test';
import assert from 'node:assert/strict';
import { createScenario, replayScenario } from '../src/scenario.mjs';
import { inspectAgroFrame } from '../src/telemetry.mjs';

test('60 ticks sincronizados de GPS y telemetria validos y deterministas', () => {
  const a=createScenario({mode:'curve',samples:60});
  const b=createScenario({mode:'curve',samples:60});
  assert.deepEqual(a,b);
  assert.equal(a.events[0].tMs,0);
  assert.equal(a.events[59].tMs,11800);
  const report=replayScenario(a);
  assert.equal(report.gps.valid,60);
  assert.equal(report.telemetry.recovered,60);
  assert.equal(report.telemetry.invalid,0);
  assert.equal(report.telemetry.minActiveSlots,40);
  assert.equal(report.telemetry.maxActiveSlots,40);
});

test('cuerpo 41..90 inactivo y modulos presentes en tramas ficticias', () => {
  const e=createScenario({samples:1,activeBodies:40}).events[0];
  const f=inspectAgroFrame(e.telemetry);
  assert.equal(f.bodies.length,90);
  assert.equal(f.modules.length,8);
  assert.equal(f.bodies[39].seeds,12);
  assert.equal(f.bodies[40].seeds,0);
  assert.equal(f.bodies[89].seeds,0);
});

test('stop: los cuerpos activos pasan de conteo sintetico a cero', () => {
  const a=createScenario({mode:'stop',samples:10});
  assert.equal(inspectAgroFrame(a.events[0].telemetry).bodies[0].seeds,12);
  assert.equal(inspectAgroFrame(a.events[9].telemetry).bodies[0].seeds,0);
  const report=replayScenario(a,{chunkSize:1});
  assert.equal(report.telemetry.minActiveSlots,0);
  assert.equal(report.telemetry.maxActiveSlots,40);
});

test('pérdida de GPS, pérdida de telemetría y corrupción hex se detectan', () => {
  const a=createScenario({mode:'curve',samples:25,gpsDropAt:[3],telemetryDropAt:[5],telemetryCorruptAt:[7]});
  const report=replayScenario(a,{chunkSize:31});
  assert.equal(report.gps.missing,1);
  assert.equal(report.gps.valid,24);
  assert.equal(report.telemetry.missing,1);
  assert.equal(report.telemetry.emitted,24);
  assert.equal(report.telemetry.recovered,23);
  assert.equal(report.telemetry.invalid,1);
  assert.equal(report.status,'anomalies-detected');
});

test('la fragmentación arbitraria no cambia el resultado recuperado', () => {
  const s=createScenario({samples:35,gpsDropAt:[2],telemetryCorruptAt:[4]});
  const formats=[1,7,19,1622,65536].map(n => replayScenario(s,{chunkSize:n}));
  assert.ok(formats.every(r=>r.telemetry.recovered===34));
  assert.ok(formats.every(r=>r.telemetry.invalid===1));
  assert.ok(formats.every(r=>r.telemetry.incompleteChars===0));
});

test('un escenario de interrupción marca cuerpos ficticios sin variar las longitudes', () => {
  const s=createScenario({samples:15,gapAt:[12],activeBodies:40});
  const before=inspectAgroFrame(s.events[11].telemetry);
  const after=inspectAgroFrame(s.events[12].telemetry);
  assert.equal(before.payloadHexLength,1620);
  assert.equal(after.payloadHexLength,1620);
  assert.equal(before.bodies.filter(x=>x.seeds>0).length,40);
  assert.equal(after.bodies.filter(x=>x.seeds>0).length,36);
});

test('valida límites de escenarios y fallos', () => {
  assert.throws(()=>createScenario({mode:'plough'}),RangeError);
  assert.throws(()=>createScenario({activeBodies:91}),RangeError);
  assert.throws(()=>createScenario({samples:0}),RangeError);
  assert.throws(()=>createScenario({samples:10,telemetryDropAt:[10]}),RangeError);
  assert.throws(()=>createScenario({samples:10,gapAt:[2,2]}),RangeError);
  assert.throws(()=>replayScenario(createScenario(),{chunkSize:0}),RangeError);
});


test('la falta de una trama se informa como anomalía aunque el resto sea válido', () => {
 const s=createScenario({samples:10,gpsDropAt:[3],telemetryDropAt:[4]});
 const report=replayScenario(s);
 assert.equal(report.telemetry.recovered,9);
 assert.equal(report.telemetry.invalid,0);
 assert.equal(report.status,'anomalies-detected');
});
