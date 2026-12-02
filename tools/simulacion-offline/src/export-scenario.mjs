/*
 * Exporta exclusivamente archivos ASCII de un escenario sintético.
 * Sin COM, CAN, USB, red ni ejecución de binarios históricos.
 */
import {resolve} from 'node:path';
import {createScenario} from './scenario.mjs';
import {writeReplayTape} from './replay-tape.mjs';
import {auditScenario} from './session-audit.mjs';

const [mode='straight', sampleArg='60', directory] = process.argv.slice(2);
if (!['straight','curve','stop'].includes(mode) ||
    !/^[1-9]\d{0,3}$/.test(sampleArg) || Number(sampleArg)>5000 || !directory) {
  console.error('Uso: node src/export-scenario.mjs [straight|curve|stop] [1..5000] DESTINO_NUEVO');
  process.exitCode=2;
} else {
  const scenario=createScenario({mode,samples:Number(sampleArg),activeBodies:40});
  const manifest=await writeReplayTape(scenario,resolve(directory));
  const audit=auditScenario(scenario);
  console.log(JSON.stringify({manifest,audit:{status:audit.status,totalIssues:audit.totalIssues}},null,2));
}
