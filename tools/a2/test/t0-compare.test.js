// 실제 T0 관찰 자기 비교 9 + 상태 쌍 비교 9(A1 self-check ①). 기대값은 A1 t0-validate 의 실제 상태 논리에서 정했다:
// 같은 위치의 단면 전환 쌍(B0→B1 …)은 표본 값이 같으므로 0, 위치가 다른 쌍(A→B0, B0→C0)과 세대가 다른 쌍(r1→r2)은 고정 조건 불일치로 2.
'use strict';
const test = require('node:test');
const assert = require('node:assert');
const C = require('../lib/convert.js');
const X = require('../lib/compare.js');
const T = require('./helpers/cases.js');

const files = C.t0Files(T.ROOT);
const r2 = Object.fromEntries(files.filter((f) => f.kind === 't0-r2').map((f) => [f.state, C.convertT0File(f.path)]));
const r1 = Object.fromEntries(files.filter((f) => f.kind === 't0-r1').map((f) => [f.state, C.convertT0File(f.path)]));

test('자기 비교 9: 같은 관찰끼리는 표본·청크(T0 호환) 모두 0', () => {
  const states = Object.keys(r2); assert.strictEqual(states.length, 9);
  for (const s of states) {
    assert.strictEqual(X.compareObservations(r2[s], r2[s], { spec: 'samples' }).exit, 0, `${s} samples`);
    assert.strictEqual(X.compareObservations(r2[s], r2[s], { spec: 'chunksT0' }).exit, 0, `${s} chunks`);
  }
});
const PAIRS = [
  ['B0-natural-on', 'B1-off', 0], ['B1-off', 'B2-on', 0], ['B2-on', 'B3-off', 0],
  ['C0-natural-on', 'C1-off', 0], ['C1-off', 'C2-on', 0], ['C2-on', 'C3-off', 0],
  ['A-entrance-natural', 'B0-natural-on', 2], ['B0-natural-on', 'C0-natural-on', 2],
];
for (const [a, b, want] of PAIRS) test(`쌍 비교 ${a} → ${b} = ${want}`, () => { assert.strictEqual(X.compareObservations(r2[a], r2[b], { spec: 'samples' }).exit, want); });
test('쌍 비교 r1 b-on-settled → r2 B0(교차 세대) = 2', () => { assert.strictEqual(X.compareObservations(r1['b-on-settled'], r2['B0-natural-on'], { spec: 'samples' }).exit, 2); });
