/** CLI local, sin conexiones ni acceso a puertos; informa JSON en stdout. */
import { createScenario, replayScenario, supportedScenarioModes } from './scenario.mjs';

const [mode='straight', samplesArg='60', variant='normal'] = process.argv.slice(2);
if (!supportedScenarioModes.includes(mode) || !/^\d{1,4}$/.test(samplesArg) || !['normal','lossy','gap'].includes(variant)) {
  console.error('Uso: node src/run-scenario.mjs [straight|curve|stop] [muestras 1..5000] [normal|lossy|gap]');
  process.exitCode = 2;
} else {
  const samples = Number(samplesArg);
  const injections = variant === 'lossy' ? {
    gpsDropAt:samples > 13 ? [13]:[],
    telemetryDropAt:samples > 20 ? [20]:[],
    telemetryCorruptAt:samples > 7 ? [7]:[]
  } : variant === 'gap' ? {gapAt: samples > 12 ? [12]:[]} : {};
  const s = createScenario({ mode, samples, activeBodies:40, ...injections });
  console.log(JSON.stringify({scenario: {mode,samples,activeBodies:40,variant,injections:s.injections},
    report:replayScenario(s,{chunkSize:19})},null,2));
}
