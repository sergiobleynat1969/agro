import test from 'node:test';
import assert from 'node:assert/strict';
import { makeRmc, nmeaChecksum, syntheticPath, validateRmc } from '../src/gps.mjs';

test('checksum NMEA de referencia',()=>{
  assert.equal(nmeaChecksum('GPRMC,123519,A,4807.038,N,01131.000,E,022.4,084.4,230394,003.1,W'),'6A');
});
test('RMC sintético hemisferio sur/oeste con nudos y CRLF',()=>{
  const s=makeRmc({utc:new Date('2015-07-15T12:00:00.000Z'),latitude:-33,longitude:-61,speedKmh:18.52,courseDegrees:90});
  assert.match(s,/^\$GPRMC,120000\.000,A,3300\.000000,S,06100\.000000,W,10\.00,90\.00,150715, ,\*[0-9A-F]{2}\r\n$/);
  assert.equal(validateRmc(s),true);
});
test('rechaza checksum alterado',()=>{
  const s=makeRmc({utc:new Date('2015-07-15T12:00:00Z'),latitude:-33,longitude:-61,speedKmh:10,courseDegrees:0});
  assert.equal(validateRmc(s.replace('GPRMC','GPRMD')),false);
});
test('escenarios de recta, curva y detención son reproducibles',()=>{
  for(const mode of ['straight','curve','stop']){
    const trace=syntheticPath({mode,samples:40,hz:5});
    assert.equal(trace.length,40);
    assert.deepEqual(trace,syntheticPath({mode,samples:40,hz:5}));
    assert.ok(trace.every(validateRmc));
    if(mode==='stop')assert.match(trace.at(-1),/,0\.00,90\.00,/);
  }
});
test('rechaza parámetros inválidos',()=>{
  const utc=new Date('2015-07-15T12:00:00Z');
  assert.throws(()=>makeRmc({utc,latitude:-91,longitude:0,speedKmh:10,courseDegrees:90}),RangeError);
  assert.throws(()=>makeRmc({utc,latitude:0,longitude:0,speedKmh:-1,courseDegrees:90}),RangeError);
});
