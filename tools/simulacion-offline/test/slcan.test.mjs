import test from 'node:test';
import assert from 'node:assert/strict';
import { inspectSlcanLine } from '../src/slcan.mjs';

test('clasifica comandos del adaptador sin escribir puertos',()=>{
  assert.deepEqual(inspectSlcanLine('S5\r'),{kind:'adapter-command',command:'S5'});
  assert.deepEqual(inspectSlcanLine('O\r'),{kind:'adapter-command',command:'O'});
  assert.deepEqual(inspectSlcanLine('C\r'),{kind:'adapter-command',command:'C'});
});
test('decodifica estructura del ejemplo histórico sintético',()=>{
  assert.deepEqual(inspectSlcanLine('T0000000180102030405060708\r'),{
    kind:'extended-frame',id:1,dlc:8,data:[1,2,3,4,5,6,7,8]
  });
});
test('detecta longitud y cabecera incorrecta',()=>{
  assert.throws(()=>inspectSlcanLine('T0000000180102'),RangeError);
  assert.throws(()=>inspectSlcanLine('TFFFFFFFF80102030405060708'),RangeError);
  assert.throws(()=>inspectSlcanLine('T0000000190102030405060708'));
  assert.throws(()=>inspectSlcanLine('garbage'));
});
