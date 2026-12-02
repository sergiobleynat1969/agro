import test from 'node:test';
import assert from 'node:assert/strict';
import {mkdtemp,mkdir,readFile,readdir,rm} from 'node:fs/promises';
import {tmpdir} from 'node:os';
import {join} from 'node:path';
import {createHash} from 'node:crypto';
import {createScenario} from '../src/scenario.mjs';
import {buildReplayTape,writeReplayTape} from '../src/replay-tape.mjs';
import {validateRmc} from '../src/gps.mjs';
import {inspectAgroFrame} from '../src/telemetry.mjs';

test('cinta reproducible: mismos contenidos y hashes en corridas idénticas',()=>{
  const a=buildReplayTape(createScenario({mode:'curve',samples:60}));
  const b=buildReplayTape(createScenario({mode:'curve',samples:60}));
  assert.deepEqual(a,b);
  assert.equal(a.manifest.schema,'agro.synthetic.replay-tape.v1');
  assert.equal(a.timeline.length,60);
});
test('cronograma de offsets permite recomponer cada mensaje original',()=>{
  const scenario=createScenario({samples:35,mode:'stop'});
  const tape=buildReplayTape(scenario);
  const gps=tape.files['gps.nmea'],tel=tape.files['telemetry.txt'];
  for(const [i,e] of tape.timeline.entries()){
    assert.equal(gps.slice(e.gpsOffset,e.gpsOffset+e.gpsBytes),scenario.events[i].gps);
    assert.equal(tel.slice(e.telemetryOffset,e.telemetryOffset+e.telemetryBytes),scenario.events[i].telemetry);
    assert.ok(validateRmc(scenario.events[i].gps));
    assert.equal(inspectAgroFrame(scenario.events[i].telemetry).bodies.length,90);
  }
});
test('los offsets distinguen ausencias y conservan fallos de trama',()=>{
  const scenario=createScenario({samples:20,gpsDropAt:[3],telemetryDropAt:[4],telemetryCorruptAt:[5]});
  const tape=buildReplayTape(scenario);
  assert.equal(tape.timeline[3].gpsBytes,0);
  assert.equal(tape.timeline[4].telemetryBytes,0);
  assert.ok(tape.files['telemetry.txt'].includes('Q'));
  assert.equal(tape.timeline.at(-1).tick,19);
});
test('sha256 y tamaño de archivos correctos y reproducibles',()=>{
  const tape=buildReplayTape(createScenario({samples:4}));
  for (const [name,meta] of Object.entries(tape.manifest.files)){
    const content=tape.files[name];
    assert.equal(meta.bytes,Buffer.byteLength(content,'ascii'));
    assert.equal(meta.sha256,createHash('sha256').update(content).digest('hex'));
  }
});
test('genera cuatro archivos locales y jamás sobrescribe carpeta previa',async()=>{
  const parent=await mkdtemp(join(tmpdir(),'agro-synthetic-'));
  try{
    const target=join(parent,'new-tape');
    const scenario=createScenario({samples:5});
    const manifest=await writeReplayTape(scenario,target);
    assert.deepEqual((await readdir(target)).sort(),
      ['gps.nmea','manifest.json','telemetry.txt','timeline.ndjson'].sort());
    assert.equal(JSON.parse(await readFile(join(target,'manifest.json'),'ascii')).samples,5);
    assert.equal(manifest.samples,5);
    await assert.rejects(()=>writeReplayTape(scenario,target));
  }finally{await rm(parent,{recursive:true,force:true});}
});
test('valida estructura y evita nombres implícitos',()=>{
  assert.throws(()=>buildReplayTape({events:[],samples:0,hz:5}),TypeError);
  const s=createScenario({samples:3});
  s.events[0].gps='á';
  assert.throws(()=>buildReplayTape(s),RangeError);
});
