// A1-F1: noFloorReason 최종 판정표 검증. 사용: node nofloor-final.js <evidence 루트> <새 증거 폴더> [엔진 경로] [라벨]
// 기대값은 fixtures/nofloor-final-expected.json(손으로 도출). 같은 입력을 지정한 엔진에 넣어 대조한다.
'use strict';
const fs = require('fs'), path = require('path');
const [ev, outRoot, enginePath, label] = process.argv.slice(2);
const E = require(path.resolve(enginePath || path.join(__dirname, 'lib', 'engine.js')));
const { convertR2, rd } = require('./lib/convert-t0.js');
const EXP = JSON.parse(fs.readFileSync(path.join(outRoot, 'fixtures', 'nofloor-final-expected.json'), 'utf8'));
const R2 = path.join(ev, '20261217-094105-T0-r2');
const clone = o => JSON.parse(JSON.stringify(o));
const B0 = convertR2(rd(path.join(R2, 'raw', 'r2b-B0-natural-on-before.json')), null, 'B0-natural-on');
const ID = 'c0_0';
const REASON = { col: 'column', abs: 'mapAbsent', inc: 'mapIncomplete', unk: 'unknown' };
function setState(o, id, st) {
  const r = o.samples.find(x => x.id === id);
  if (st === 'P') return;
  if (st === 'L') { o.samples = o.samples.filter(x => x.id !== id); return; }
  if (st === 'NC') { r.presence = 'notCollected'; r.f = {}; delete r.vis; return; }
  r.presence = 'noFloor'; r.noFloorReason = REASON[st]; r.f = { 'logic.u': r.f['logic.u'], 'logic.v': r.f['logic.v'] }; delete r.vis;
}
function build(bs, cs, mode) {
  const b = clone(B0), c = clone(B0);
  if (mode === 'iso') { b.samples = b.samples.filter(x => x.id === ID); c.samples = c.samples.filter(x => x.id === ID); }
  if (mode === 'mis') c.fixed.seed = 2;
  setState(b, ID, bs); setState(c, ID, cs);
  return { b, c };
}
const rows = [];
const run = (id, group, bs, cs, mode, exp, allowed) => {
  const { b, c } = build(bs, cs, mode);
  const r = E.compareTable(E.SPEC.samples, b, c, { allowMap: allowed ? () => true : null });
  rows.push({ id, group, base: bs, chg: cs, mode, expect: exp, got: r.exit, ok: r.exit === exp, checks: r.checks.filter(x => x.status !== 'pass').map(x => `${x.id}:${x.status}${x.n != null ? '(' + x.n + ')' : ''}`) });
};
const BS = EXP.baseStates, CS = EXP.chgStates;
BS.forEach((bs, i) => CS.forEach((cs, j) => {
  run(`NF_${bs}_${cs}_eq`, 'NF', bs, cs, 'ctx', EXP.exitContextEqual[i][j]);
  run(`NF_${bs}_${cs}_mis`, 'NF', bs, cs, 'mis', EXP.exitContextMismatch[i][j]);
  run(`NF_${bs}_${cs}_iso`, 'NF', bs, cs, 'iso', EXP.exitIsolatedEqual[i][j]);
}));
for (const x of EXP.externalCounterexamples) run(x.id, 'X', x.base, x.chg, 'ctx', x.expectExit);
for (const x of EXP.allowList) run(x.id, 'AL', x.base, x.chg, 'ctx', x.expectExit, x.allowed);
// 축 판정(classifyPair, 엔진에 있을 때만)
const axes = [];
if (E.classifyPair) {
  const MAPC = { 'same-present': 'SP', 'same-absent': 'SA', lost: 'LO', created: 'CR', unconfirmed: 'UC', 'n/a': 'NA' };
  BS.forEach((bs, i) => CS.forEach((cs, j) => {
    const { b, c } = build(bs, cs, 'ctx'); const rb = b.samples.find(x => x.id === ID), rc = c.samples.find(x => x.id === ID) || null;
    const v = E.classifyPair(rb, rc, true, false);
    const mapOk = MAPC[v.map] === EXP.map[i][j]; const cd = v.coord === 'unverifiable' ? 'unv' : v.coord; const coordOk = cd === EXP.coord[i][j];
    const idOk = v.id === (cs === 'L' ? 'lost' : 'ok');
    axes.push({ base: bs, chg: cs, id: v.id, map: v.map, presence: v.presence, coord: v.coord, check: v.check, status: v.status, ok: mapOk && coordOk && idOk });
  }));
}
const bad = rows.filter(r => !r.ok), badAx = axes.filter(a => !a.ok);
fs.mkdirSync(path.join(outRoot, 'out'), { recursive: true });
fs.writeFileSync(path.join(outRoot, 'out', `nofloor-final-${label || 'after'}.json`), JSON.stringify({ engine: enginePath || 'lib/engine.js', total: rows.length, bad: bad.length, rows, axes }, null, 1));
console.log(`[${label || 'after'}] 종료 코드 행 ${rows.length}, 기대 불일치 ${bad.length}; 축 판정 ${axes.length}, 불일치 ${badAx.length}`);
for (const r of bad) console.log(`  ❌ ${r.id} 기대 ${r.expect} 실제 ${r.got} [${r.checks.join(' ')}]`);
for (const a of badAx) console.log(`  ❌ 축 ${a.base}→${a.chg} map=${a.map} coord=${a.coord} id=${a.id}`);
process.exit(0);
