import test from 'node:test';
import assert from 'node:assert/strict';
import {createScenario} from '../src/scenario.mjs';
import {auditScenario} from '../src/session-audit.mjs';
import {nmeaChecksum} from '../src/gps.mjs';
import {syntheticAgroFrame} from '../src/telemetry.mjs';

function withRmcTime(line,time) {
  const parts=line.slice(1,line.indexOf('*')).split(',');
  parts[1]=time;
  const body=parts.join(',');
  return '$'+body+'*'+nmeaChecksum(body)+'\r\n';
}
function codes(report) {return report.issues.map(x=>x.code);}

test('sesión normal: 60 ticks, 40 posiciones ficticias, cero anomalías',()=>{
  const report=auditScenario(createScenario({mode:'straight',samples:60}));
  assert.equal(report.status,'structurally-valid');
  assert.equal(report.verifiedPairs,60);
  assert.equal(report.totalIssues,0);
  assert.equal(report.counters.telemetryValid,60);
});
test('curva: coherencia de velocidades y reloj GPS',()=>{
  const report=auditScenario(createScenario({mode:'curve',samples:80,hz:5}));
  assert.equal(report.counters.speedMismatch,0);
  assert.equal(report.counters.gpsTimeDrift,0);
  assert.equal(report.totalIssues,0);
});
test('detención: datos de movimiento terminan en cero',()=>{
  const report=auditScenario(createScenario({mode:'stop',samples:20}));
  assert.equal(report.status,'structurally-valid');
  assert.equal(report.counters.stoppedWithSeeds,0);
});
test('un problema triple identifica GPS ausente, telemetría ausente y trama corrupta',()=>{
  const s=createScenario({samples:26,gpsDropAt:[3],telemetryDropAt:[4],telemetryCorruptAt:[6]});
  const report=auditScenario(s);
  assert.equal(report.counters.gpsMissing,1);
  assert.equal(report.counters.telemetryMissing,1);
  assert.equal(report.counters.telemetryInvalid,1);
  assert.equal(report.verifiedPairs,23);
  assert.equal(report.status,'anomalies-detected');
});
test('cuatro posiciones ficticias sin semillas detectadas en movimiento',()=>{
  const report=auditScenario(createScenario({samples:18,gapAt:[12]}));
  assert.equal(report.counters.sensorGapTicks,1);
  assert.equal(report.counters.missingActiveBodyReadings,4);
  assert.ok(codes(report).includes('ACTIVE_BODY_GAP'));
});
test('checksum GPS inválido separado de telemetría válida',()=>{
  const s=createScenario({samples:10});
  s.events[4].gps=s.events[4].gps.replace('GPRMC','GPRMX');
  const report=auditScenario(s);
  assert.equal(report.counters.gpsInvalid,1);
  assert.equal(report.counters.telemetryValid,10);
  assert.ok(codes(report).includes('GPS_INVALID'));
});
test('RMC válido con 4 segundos de salto de UTC detectado',()=>{
  const s=createScenario({samples:10});
  s.events[4].gps=withRmcTime(s.events[4].gps,'120004.800');
  const report=auditScenario(s);
  assert.equal(report.counters.gpsValid,10);
  assert.equal(report.counters.gpsTimeDrift,1);
});
test('tick incoherente en secuencia de fixture genera error de timeline',()=>{
  const s=createScenario({samples:8});
  s.events[3].tMs+=250;
  const report=auditScenario(s);
  assert.equal(report.counters.timelineErrors,1);
  assert.ok(codes(report).includes('TIMELINE'));
});
test('parada con una semilla artificial detectable contradice velocidad cero',()=>{
  const s=createScenario({mode:'stop',samples:10});
  const e=s.events[9];
  e.telemetry=e.telemetry.slice(0,1)+'00C'+e.telemetry.slice(4);
  const report=auditScenario(s);
  assert.equal(report.counters.stoppedWithSeeds,1);
  assert.ok(codes(report).includes('STOP_CONTRADICTION'));
});
test('velocidad por cuerpo contraria al GPS se detecta',()=>{
  const s=createScenario({samples:8});
  const e=s.events[3];
  // Primera posición: 3 dígitos semillas, 3 dígitos speedRaw.
  e.telemetry=e.telemetry.slice(0,4)+'5DC'+e.telemetry.slice(7);
  const report=auditScenario(s);
  assert.equal(report.counters.speedMismatch,1);
});
test('datos en slot inactivo reportados, sin emitir comandos',()=>{
  const s=createScenario({samples:5});
  const e=s.events[2], offset=1+40*14;
  e.telemetry=e.telemetry.slice(0,offset)+'001'+e.telemetry.slice(offset+3);
  const report=auditScenario(s);
  assert.equal(report.counters.inactiveBodyNonzero,1);
});
test('la auditoría no cambia el escenario de entrada',()=>{
  const s=createScenario({samples:6});
  const before=structuredClone(s);
  auditScenario(s);
  assert.deepEqual(s,before);
});
test('límites de seguridad y cantidad de incidencias',()=>{
  const s=createScenario({samples:10,gpsDropAt:[0,1,2,3,4],telemetryDropAt:[0,1,2,3,4]});
  const report=auditScenario(s,{maxIssues:3});
  assert.equal(report.issues.length,3);
  assert.equal(report.totalIssues,10);
  assert.equal(report.omittedIssues,7);
  assert.throws(()=>auditScenario({hz:5,activeBodies:40,samples:0,events:[]}),TypeError);
  assert.throws(()=>auditScenario(s,{timeToleranceMs:-1}),RangeError);
  assert.throws(()=>auditScenario(s,{maxIssues:0}),RangeError);
});
test('90 posiciones o cero posiciones son configuraciones estructurales aceptables',()=>{
  for(const n of [0,90]){
    const s=createScenario({samples:2,activeBodies:n});
    const r=auditScenario(s);
    assert.equal(r.counters.inactiveBodyNonzero,0);
    assert.equal(r.status,'structurally-valid');
  }
});
test('RMC temporalmente ilegítimo con XOR válido se rechaza',()=>{
  const s=createScenario({samples:3});
  s.events[2].gps=withRmcTime(s.events[2].gps,'256060.000');
  const r=auditScenario(s);
  assert.equal(r.counters.gpsInvalid,1);
});

test('un RMC con latitud imposible y checksum correcto se rechaza',()=>{
  const s=createScenario({samples:3});
  const ev=s.events[1], fields=ev.gps.slice(1,ev.gps.indexOf('*')).split(',');
  fields[3]='9160.000000';
  const body=fields.join(',');
  ev.gps='$'+body+'*'+nmeaChecksum(body)+'\\r\\n';
  const report=auditScenario(s);
  assert.equal(report.counters.gpsInvalid,1);
});
