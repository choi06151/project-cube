// r2(raw before.json)와 r1(sample-*.json) 양쪽에서 (열 → surfaceH, sunk) 점을 독립적으로 모은다. 읽기 전용.
const fs = require('fs'), path = require('path'); const [ev, outR2, outR1] = process.argv.slice(2);
const rd = f => JSON.parse(fs.readFileSync(f, 'utf8').replace(/^﻿/, ''));
const R2 = path.join(ev, '20261217-094105-T0-r2', 'raw'), R1 = path.join(ev, '20261216-200454-T0-r1');
const p2 = new Map(), p1 = new Map();
for (const f of fs.readdirSync(R2).filter(n => /^r2b-.*-before\.json$/.test(n))) for (const s of rd(path.join(R2, f)).samples) { if (s.noFloor || !s.logic) continue; p2.set(s.logic.column.join(','), { u: s.logic.column[0], v: s.logic.column[1], surfaceH: s.logic.surfaceH, sunk: s.logic.sunk }); }
for (const f of fs.readdirSync(R1).filter(n => /^sample-.*\.json$/.test(n))) for (const s of rd(path.join(R1, f)).samples) { if (!/^c-?\d+_-?\d+$/.test(s.id)) continue; const u = Math.floor(s.u), v = Math.floor(s.v); p1.set(`${u},${v}`, { u, v, surfaceH: s.h, sunk: s.sunk }); }
fs.writeFileSync(outR2, JSON.stringify([...p2.values()])); fs.writeFileSync(outR1, JSON.stringify([...p1.values()]));
console.log(`r2 열 ${p2.size}, r1 열 ${p1.size}(surface-grid 표본만: h=HeightAt)`);
