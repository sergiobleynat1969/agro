/*
 * AGRO: CLI de auditoría de sesión en memoria. NO toca puertos ni red.
 * Ejemplos: node src/run-audit.mjs curve 60 normal
 *           node src/run-audit.mjs stop 60 idle-contradiction
 */
import {createScenario} from './scenario.mjs';
import {auditScenario} from './session-audit.mjs';
import {nmeaChecksum} from './gps.mjs';

const [mode='straight', sampleText='60', fault='normal'] = process.argv.slice(2);
const modes=new Set(['straight','curve','stop']);
const faults=new Set(['normal','lossy','gap','time-drift','gps-corrupt','speed-mismatch','idle-contradiction']);
if (!modes.has(mode) || !/^[1-9]\d{0,3}$/.test(sampleText) ||
    Number(sampleText)>5000 || !faults.has(fault) ||
    (fault==='idle-contradiction'&&mode!=='stop')) {
  console.error('Uso: node src/run-audit.mjs [straight|curve|stop] [muestras 1..5000] [normal|lossy|gap|time-drift|gps-corrupt|speed-mismatch|idle-contradiction]');
  process.exitCode=2;
} else {
  const samples=Number(sampleText);
  const selected=Math.min(12,samples-1);
  const injections=fault==='lossy'?{
    gpsDropAt:[selected],telemetryDropAt:[Math.min(13,samples-1)],
    telemetryCorruptAt:[Math.min(14,samples-1)]
  }:fault==='gap'?{gapAt:[selected]}:{};
  const scenario=createScenario({mode,samples,activeBodies:40,...injections});
  const event=scenario.events[selected];
  if (fault==='gps-corrupt') event.gps=event.gps.replace('GPRMC','GPRMX');
  if (fault==='time-drift') {
    const line=event.gps, fields=line.slice(1,line.indexOf('*')).split(',');
    const old=fields[1];
    const seconds=(Number(old.slice(0,2))*3600+Number(old.slice(2,4))*60+
      Number(old.slice(4,6))+4)%86400;
    fields[1]=String(Math.floor(seconds/3600)).padStart(2,'0')+
      String(Math.floor(seconds%3600/60)).padStart(2,'0')+
      String(seconds%60).padStart(2,'0')+old.slice(6);
    const body=fields.join(',');
    event.gps='$'+body+'*'+nmeaChecksum(body)+'\r\n';
  }
  if (fault==='speed-mismatch') {
    event.telemetry=event.telemetry.slice(0,4)+'5DC'+event.telemetry.slice(7);
  }
  if (fault==='idle-contradiction') {
    const stopped=scenario.events.findLast(x=>x.telemetry&&
      x.gps&&/,0\.00,\d+\.\d+,/.test(x.gps));
    if (stopped) stopped.telemetry=stopped.telemetry.slice(0,1)+'00C'+stopped.telemetry.slice(4);
  }
  const report=auditScenario(scenario);
  console.log(JSON.stringify({fixture:{mode,samples,fault},report},null,2));
}
