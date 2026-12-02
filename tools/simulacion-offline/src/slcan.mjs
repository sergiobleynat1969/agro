/*
 * Inspector pasivo de trazas ASCII CAN estilo LAWICEL.
 * NO abre dispositivos, no interpreta comandos agronómicos y no transmite.
 * Referencia: mensajeria/emisor can/emisor can/Form1.vb.
 */
export function inspectSlcanLine(line) {
  if (typeof line !== 'string') throw new TypeError('Line must be text');
  const text = line.replace(/[\r\n]+$/g, '').trim();
  if (['S5','O','C'].includes(text)) return {kind:'adapter-command',command:text};
  const parts = /^T([\da-fA-F]{8})([0-8])([\da-fA-F]*)$/.exec(text);
  if (!parts) throw new Error('Not a supported 29-bit LAWICEL ASCII frame');
  const canId = parseInt(parts[1],16);
  const dlc = Number(parts[2]);
  const payload = parts[3];
  if (canId > 0x1fffffff) throw new RangeError('CAN identifier out of range');
  if (payload.length !== dlc * 2) throw new RangeError('DLC does not match payload');
  const bytes = [];
  for (let i=0;i<payload.length;i+=2) bytes.push(parseInt(payload.slice(i,i+2),16));
  return {kind:'extended-frame',id:canId,dlc,data:bytes};
}
