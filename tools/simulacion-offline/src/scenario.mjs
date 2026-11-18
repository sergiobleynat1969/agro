/*
 * AGRO: banco de escenarios sintéticos de extremo a extremo, sin hardware.
 * Genera texto NMEA y texto L...Z para probar parsers; no representa firmware,
 * semilla real, órdenes CAN ni una dinámica validada de tractor/implemento.
 */
import { syntheticPath, validateRmc } from './gps.mjs';
import { syntheticAgroFrame, inspectAgroFrame, AGRO_TELEMETRY_LAYOUT as L } from './telemetry.mjs';
import { AgroAsciiStream } from './telemetry-stream.mjs';

const MODES = Object.freeze(['straight', 'curve', 'stop']);
const BODY_OFFSET = 1;
function ensureIndices(indices, samples, label) {
  if (!Array.isArray(indices) || indices.some(i => !Number.isInteger(i) || i < 0 || i >= samples)) {
    throw new RangeError('Invalid indices for '+label);
  }
  if (new Set(indices).size !== indices.length) throw new RangeError('Duplicate indices for '+label);
  return new Set(indices);
}

function withActiveBodies(frame, activeBodies, { gap = false } = {}) {
  const inactive = '0'.repeat(L.bodyWidth);
  const items = [];
  for (let index = 0; index < L.bodies; index++) {
    const first = BODY_OFFSET + index * L.bodyWidth;
    const zero = index >= activeBodies || (gap && index % 10 === 0);
    items.push(zero ? inactive : frame.slice(first, first + L.bodyWidth));
  }
  return 'L' + items.join('') + frame.slice(1 + L.bodiesOnlyHexLength);
}

/** Produce una secuencia determinista de GPS y telemetría para una máquina ficticia. */
export function createScenario({
  mode = 'straight', samples = 60, hz = 5, activeBodies = 40,
  gpsDropAt = [], telemetryDropAt = [], telemetryCorruptAt = [], gapAt = []
} = {}) {
  if (!MODES.includes(mode)) throw new RangeError('Unknown scenario mode');
  if (!Number.isInteger(samples) || samples < 1 || samples > 5000) throw new RangeError('Invalid samples');
  if (!Number.isInteger(hz) || hz < 1 || hz > 20) throw new RangeError('Invalid Hz');
  if (!Number.isInteger(activeBodies) || activeBodies < 0 || activeBodies > 90) throw new RangeError('Invalid body count');
  const missingGps = ensureIndices(gpsDropAt, samples, 'gpsDropAt');
  const missingTelemetry = ensureIndices(telemetryDropAt, samples, 'telemetryDropAt');
  const badTelemetry = ensureIndices(telemetryCorruptAt, samples, 'telemetryCorruptAt');
  const gap = ensureIndices(gapAt, samples, 'gapAt');
  const gps = syntheticPath({ mode, samples, hz });
  const events = [];
  for (let i = 0; i < samples; i++) {
    const stopped = mode === 'stop' && i / Math.max(samples - 1, 1) >= 0.5;
    let frame = syntheticAgroFrame({ seedCount: stopped ? 0 : 12, speedRaw: stopped ? 0 : 250 });
    frame = withActiveBodies(frame, activeBodies, {gap: gap.has(i)});
    if (badTelemetry.has(i)) {
      // Hex invalido SIN cambiar la longitud; se debe rechazar la trama.
      frame = frame.slice(0, 100) + 'Q' + frame.slice(101);
    }
    events.push({ tick: i, tMs: Math.round(i * 1000 / hz),
      gps: missingGps.has(i) ? null : gps[i],
      telemetry: missingTelemetry.has(i) ? null : frame });
  }
  return { mode, samples, hz, activeBodies, events,
    injections: { gpsDropAt:[...missingGps], telemetryDropAt:[...missingTelemetry],
      telemetryCorruptAt:[...badTelemetry], gapAt:[...gap] } };
}

/**
 * Inspección pasiva. Fragmenta el texto de telemetría para ejercitar el parser.
 * No hay relojes, sockets ni IO en esta función.
 */
export function replayScenario(scenario, { chunkSize = 17 } = {}) {
  if (!scenario || !Array.isArray(scenario.events)) throw new TypeError('Invalid scenario');
  if (!Number.isInteger(chunkSize) || chunkSize < 1 || chunkSize > 65536) throw new RangeError('Invalid chunk size');
  let gpsValid = 0, gpsInvalid = 0, gpsMissing = 0, telemetryMissing = 0;
  for (const ev of scenario.events) {
    if (ev.gps === null) gpsMissing++;
    else if (validateRmc(ev.gps)) gpsValid++;
    else gpsInvalid++;
    if (ev.telemetry === null) telemetryMissing++;
  }
  const raw = scenario.events.filter(ev => ev.telemetry !== null).map(ev => ev.telemetry).join('');
  const stream = new AgroAsciiStream();
  const recovered = [];
  for (let i = 0; i < raw.length; i += chunkSize) recovered.push(...stream.feed(raw.slice(i, i + chunkSize)));
  const terminal = stream.finish();
  const rows = recovered.map(f => ({ variant:f.variant, bodies:f.bodies.length, modules:f.modules.length,
    activeSlots:f.bodies.filter(body => body.seeds > 0).length,
    firstBodySeeds:f.bodies[0]?.seeds ?? null }));
  const variantCounts = { complete:recovered.filter(f => f.variant === 'cuerpos+modulos').length,
    bodiesOnly:recovered.filter(f => f.variant === 'solo-cuerpos').length };
  return { mode:scenario.mode, samples:scenario.samples, hz:scenario.hz,
    configuredActiveBodies:scenario.activeBodies,
    gps:{ valid:gpsValid, invalid:gpsInvalid, missing:gpsMissing },
    telemetry:{ emitted:scenario.events.length - telemetryMissing, missing:telemetryMissing,
      recovered:recovered.length, invalid:terminal.stats.invalid,
      discardedChars:terminal.stats.discardedBytes,
      incompleteChars:terminal.incompleteBytes, variants:variantCounts,
      minActiveSlots:rows.length ? Math.min(...rows.map(r => r.activeSlots)) : null,
      maxActiveSlots:rows.length ? Math.max(...rows.map(r => r.activeSlots)) : null },
    status: gpsInvalid || gpsMissing || telemetryMissing || terminal.stats.invalid || terminal.incompleteBytes ? 'anomalies-detected' : 'structurally-valid',
    caveat: 'Fictional lab data, protocol framing only; not a model of motor control, field accuracy or actual firmware.'
  };
}

export const supportedScenarioModes = MODES;
