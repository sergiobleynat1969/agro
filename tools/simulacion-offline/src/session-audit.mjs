/*
 * AGRO — auditoría de una sesión sintética alineada por ticks.
 * NO interpreta una captura real, firmware o decisiones agronómicas.
 * El índice de tick es metadato de los escenarios, NO viaja en L...Z.
 * Sin acceso a COM/CAN, red, dispositivos ni procesos.
 */
import { validateRmc } from './gps.mjs';
import { inspectAgroFrame } from './telemetry.mjs';

const MAX_EVENTS = 5000;
function coordinate(raw, hemi, degDigits, maxDeg) {
  const pattern = new RegExp('^\\d{' + degDigits + '}\\d{2}\\.\\d{1,8}$');
  if (!pattern.test(raw)) return null;
  if (!(hemi === 'N' || hemi === 'S' || hemi === 'E' || hemi === 'W')) return null;
  const degrees = Number(raw.slice(0,degDigits));
  const minutes = Number(raw.slice(degDigits));
  if (degrees > maxDeg || minutes >= 60 || (degrees === maxDeg && minutes > 0)) return null;
  return (degrees + minutes / 60) * (hemi === 'S' || hemi === 'W' ? -1 : 1);
}
function gpsRecord(line) {
  if (!validateRmc(line)) return null;
  const fields = line.slice(1, line.indexOf('*')).split(',');
  const time = fields[1], date = fields[9];
  if (!/^\d{6}\.\d{3}$/.test(time) || !/^\d{6}$/.test(date)) return null;
  const hh = Number(time.slice(0,2)), mm = Number(time.slice(2,4));
  const ss = Number(time.slice(4,6)), ms = Number(time.slice(7,10));
  const dd = Number(date.slice(0,2)), mo = Number(date.slice(2,4));
  const yy = Number(date.slice(4,6)), year = yy >= 80 ? 1900+yy : 2000+yy;
  if (hh > 23 || mm > 59 || ss > 59 || mo < 1 || mo > 12 || dd < 1 || dd > 31) return null;
  const utcMs = Date.UTC(year, mo-1, dd, hh, mm, ss, ms);
  const d = new Date(utcMs);
  if (d.getUTCFullYear()!==year || d.getUTCMonth()+1!==mo ||
      d.getUTCDate()!==dd) return null;
  const latitude=coordinate(fields[3],fields[4],2,90);
  const longitude=coordinate(fields[5],fields[6],3,180);
  if (latitude===null || longitude===null) return null;
  const knots = Number(fields[7]), heading = Number(fields[8]);
  if (!fields[7] || !fields[8] || !Number.isFinite(knots) || knots < 0 ||
      !Number.isFinite(heading) || heading < 0 || heading > 360) return null;
  return {utcMs, latitude, longitude, speedMps:knots*1.852/3.6, heading};
}

export function auditScenario(scenario,{
  timeToleranceMs=1, speedToleranceMps=0.08, maxIssues=100
}={}) {
  if (!scenario || typeof scenario !== 'object' || !Array.isArray(scenario.events) ||
      !Number.isInteger(scenario.hz) || scenario.hz < 1 || scenario.hz > 20 ||
      !Number.isInteger(scenario.activeBodies) || scenario.activeBodies < 0 ||
      scenario.activeBodies > 90 ||
      scenario.events.length < 1 || scenario.events.length > MAX_EVENTS ||
      scenario.samples !== scenario.events.length) {
    throw new TypeError('Escenario inválido, no soportado o demasiado grande');
  }
  if (!Number.isFinite(timeToleranceMs) || timeToleranceMs < 0 ||
      !Number.isFinite(speedToleranceMps) || speedToleranceMps < 0 ||
      !Number.isInteger(maxIssues) || maxIssues < 1 || maxIssues > 10000) {
    throw new RangeError('Límites de auditoría inválidos');
  }
  const counters = {
    gpsValid:0, gpsMissing:0, gpsInvalid:0,
    telemetryValid:0, telemetryMissing:0, telemetryInvalid:0,
    bodiesOnly:0, complete:0, timelineErrors:0,
    gpsTimeDrift:0, speedMismatch:0, stoppedWithSeeds:0,
    inactiveBodyNonzero:0, sensorGapTicks:0, missingActiveBodyReadings:0
  };
  const issues=[];
  let omittedIssues=0, referenceUtc=null, verifiedPairs=0;
  function issue(tick, code, detail) {
    if (issues.length < maxIssues) issues.push({tick, code, detail});
    else omittedIssues++;
  }
  for (const [index, ev] of scenario.events.entries()) {
    if (!ev || typeof ev !== 'object') {
      counters.timelineErrors++; issue(index,'BAD_TICK','Evento ausente'); continue;
    }
    const expectedTMs = Math.round(index*1000/scenario.hz);
    if (ev.tick !== index || !Number.isFinite(ev.tMs) ||
        Math.abs(ev.tMs-expectedTMs)>timeToleranceMs) {
      counters.timelineErrors++;
      issue(index,'TIMELINE','Tick o marca relativa fuera de secuencia');
    }
    let gps=null;
    if (ev.gps === null) { counters.gpsMissing++; issue(index,'GPS_MISSING','Sin RMC'); }
    else {
      gps = typeof ev.gps === 'string' ? gpsRecord(ev.gps) : null;
      if (!gps) { counters.gpsInvalid++; issue(index,'GPS_INVALID','RMC o checksum inválido'); }
      else {
        counters.gpsValid++;
        if (referenceUtc===null) referenceUtc=gps.utcMs-expectedTMs;
        if (Math.abs(gps.utcMs-referenceUtc-expectedTMs)>timeToleranceMs) {
          counters.gpsTimeDrift++;
          issue(index,'GPS_TIME_DRIFT','Fecha/hora UTC no coincide con los ticks');
        }
      }
    }
    let frame=null;
    if (ev.telemetry===null) {
      counters.telemetryMissing++; issue(index,'TELEMETRY_MISSING','Sin trama L…Z/F');
    } else {
      try { frame=inspectAgroFrame(ev.telemetry); counters.telemetryValid++; }
      catch(e) { counters.telemetryInvalid++; issue(index,'TELEMETRY_INVALID',e.code||'Formato inválido'); }
      if (frame) {
        if (frame.variant==='solo-cuerpos') counters.bodiesOnly++;
        else counters.complete++;
        const inactive = frame.bodies.slice(scenario.activeBodies);
        if (inactive.some(b=>b.raw!=='0'.repeat(14))) {
          counters.inactiveBodyNonzero++;
          issue(index,'INACTIVE_BODY_DATA','Posiciones ficticias inactivas con datos');
        }
        const active=frame.bodies.slice(0,scenario.activeBodies);
        const gap=active.filter(b=>b.seeds===0).length;
        if (gps && gps.speedMps > speedToleranceMps && gap>0) {
          counters.sensorGapTicks++;
          counters.missingActiveBodyReadings += gap;
          issue(index,'ACTIVE_BODY_GAP',String(gap)+' lecturas ficticias a cero en movimiento');
        }
        if (gps && gps.speedMps <= speedToleranceMps &&
            active.some(b=>b.seeds>0 || b.speedRaw>0)) {
          counters.stoppedWithSeeds++;
          issue(index,'STOP_CONTRADICTION','GPS parado y telemetría con actividad');
        }
        // Solo se compara velocidad cuando existe una lectura activa en movimiento.
        const moving=active.find(b=>b.speedRaw>0 && b.seeds>0);
        if (gps && moving && Math.abs(moving.speedMetersPerSecond-gps.speedMps)>speedToleranceMps) {
          counters.speedMismatch++;
          issue(index,'SPEED_MISMATCH','Velocidad GPS distinta del contador ficticio');
        }
      }
    }
    if (gps && frame) verifiedPairs++;
  }
  const totalIssues=issues.length+omittedIssues;
  return {
    mode:scenario.mode, ticks:scenario.events.length, hz:scenario.hz,
    verifiedPairs, counters,
    status:totalIssues===0?'structurally-valid':'anomalies-detected',
    totalIssues, issues, omittedIssues,
    caveat:'Auditoría de metadatos de fixtures. L…Z no incluye tick, timestamp ni secuencia verificable; no acredita sincronización en capturas reales, dosificación ni seguridad.'
  };
}
