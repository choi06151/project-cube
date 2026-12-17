// A2-23·31 noFloor·지도 상태 최종 판정표(정본 §5.3.2.2): 종료 코드 126행 + 외부 반례 X 4 + 허용 목록 AL 6 = 136행, 지도·ID·좌표 축 42행.
// 기대값: fixtures/a1/nofloor-final-expected.json(정본 표에서 손으로 도출, 엔진 출력 복사 아님).
'use strict';
const test = require('node:test');
const assert = require('node:assert');
const fs = require('node:fs');
const path = require('node:path');
const X = require('../lib/compare.js');
const T = require('./helpers/cases.js');

const EXP = JSON.parse(fs.readFileSync(path.join(__dirname, '../fixtures/a1/nofloor-final-expected.json'), 'utf8'));
const ID = 'c0_0';
const REASON = { col: 'column', abs: 'mapAbsent', inc: 'mapIncomplete', unk: 'unknown' };
function setState(o, st) {
  const r = o.samples.find((x) => x.id === ID);
  if (st === 'P') return;
  if (st === 'L') { o.samples = o.samples.filter((x) => x.id !== ID); return; }
  if (st === 'NC') { r.presence = 'notCollected'; r.f = {}; delete r.vis; return; }
  r.presence = 'noFloor'; r.noFloorReason = REASON[st]; r.f = { 'logic.u': r.f['logic.u'], 'logic.v': r.f['logic.v'] }; delete r.vis;
}
function build(bs, cs, mode) {
  const b = T.clone(T.REFS.B0), c = T.clone(T.REFS.B0);
  if (mode === 'iso') { b.samples = b.samples.filter((x) => x.id === ID); c.samples = c.samples.filter((x) => x.id === ID); }
  if (mode === 'mis') c.fixed.seed = 2;
  setState(b, bs); setState(c, cs);
  return { b, c };
}
const run = (bs, cs, mode, opts) => { const { b, c } = build(bs, cs, mode); return X.compareObservations(b, c, { spec: 'samples', ...opts }); };

test('판정표 6×7×3 = 126행 종료 코드', () => {
  let n = 0;
  EXP.baseStates.forEach((bs, i) => EXP.chgStates.forEach((cs, j) => {
    for (const [mode, table] of [['ctx', EXP.exitContextEqual], ['mis', EXP.exitContextMismatch], ['iso', EXP.exitIsolatedEqual]]) {
      n++;
      assert.strictEqual(run(bs, cs, mode).exit, table[i][j], `${bs}→${cs} (${mode})`);
    }
  }));
  assert.strictEqual(n, 126);
});

test('외부 반례 X 4행', () => {
  assert.strictEqual(EXP.externalCounterexamples.length, 4);
  for (const x of EXP.externalCounterexamples) assert.strictEqual(run(x.base, x.chg, 'ctx').exit, x.expectExit, x.id);
});

test('허용 목록 AL 6행: 허용 목록은 지도·바닥 변화에만 적용되고 미확정 사유는 허용돼도 2', () => {
  assert.strictEqual(EXP.allowList.length, 6);
  for (const x of EXP.allowList) assert.strictEqual(run(x.base, x.chg, 'ctx', { allowMap: x.allowed ? () => true : null }).exit, x.expectExit, x.id);
});

test('축 42행: 지도·ID·좌표 판정을 분리해 보고한다', () => {
  const MAPC = EXP.map, COORD = EXP.coord; let n = 0;
  EXP.baseStates.forEach((bs, i) => EXP.chgStates.forEach((cs, j) => {
    const r = run(bs, cs, 'ctx');
    const ax = r.axes.get(`0,0,-1|${ID}`);
    assert.ok(ax, `${bs}→${cs} 축 없음`);
    n++;
    assert.strictEqual(ax.map, MAPC[i][j], `${bs}→${cs} 지도`);
    assert.strictEqual(ax.coord, COORD[i][j], `${bs}→${cs} 좌표`);
    assert.strictEqual(ax.id, cs === 'L' ? 'lost' : 'ok', `${bs}→${cs} ID`);
  }));
  assert.strictEqual(n, 42);
});

test('정본 예: present→mapIncomplete = 지도 미확정·ID 행 있음·좌표 비교 불가·최종 2, mapAbsent→mapAbsent = 지도 통과(유지)·좌표 비교 불가·최종 2', () => {
  const a = run('P', 'inc', 'ctx').axes.get(`0,0,-1|${ID}`);
  assert.deepStrictEqual([a.map, a.id, a.coord], ['UC', 'ok', 'unv']);
  const b = run('abs', 'abs', 'ctx'); const ab = b.axes.get(`0,0,-1|${ID}`);
  assert.deepStrictEqual([ab.map, ab.coord, b.exit], ['SA', 'unv', 2]);
});
