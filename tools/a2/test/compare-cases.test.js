// A2-D 표본·청크 비교 엔진: A1 판정 행렬 102행(R·N·P·F·I·FA·V·M) 회귀. 기대 종료 코드·mustHave 는 픽스처(정본 §5.3.3에서 손으로 도출)에서 온다.
'use strict';
const test = require('node:test');
const assert = require('node:assert');
const fs = require('node:fs');
const path = require('node:path');
const V = require('../lib/verdict.js');
const X = require('../lib/compare.js');
const T = require('./helpers/cases.js');

const CASES = JSON.parse(fs.readFileSync(path.join(__dirname, '../fixtures/a1/cases-samples-chunks.json'), 'utf8'));
const SPECNAME = { samples: 'samples', chunksNew: 'chunksNew', chunksT0: 'chunksT0' };
const allowFor = (id) => (id === 'R9a' ? { allow: (k, f) => k.endsWith('|c0_0') && f === 'coords.display' } : {});
// M9 는 T0 호환 필드 집합으로 비교한다(픽스처의 spec 이 chunksT0)

test('픽스처 102행(R18 N16 P19 F10 I9 FA11 V7 M12)이 모두 로드된다', () => {
  assert.strictEqual(CASES.length, 102);
  const g = {}; for (const c of CASES) g[c.group] = (g[c.group] || 0) + 1;
  assert.deepStrictEqual(g, { R: 18, N: 16, P: 19, F: 10, I: 9, FA: 11, V: 7, M: 12 });
});

for (const c of CASES) {
  test(`${c.id} [${c.group}] ${c.desc} → ${c.expectExit}`, () => {
    let base, chg;
    if (typeof c.chg === 'string') ({ base, chg } = T.SYNTHETIC[c.id]()); // 합성 케이스(본문은 테스트 보조 코드, 기대값은 픽스처)
    else { base = T.build(c.base); chg = T.build(c.chg); }
    const r = X.compareObservations(base, chg, { spec: SPECNAME[c.spec], ...allowFor(c.id) });
    assert.strictEqual(r.exit, c.expectExit, `exit ${r.exit}: ${r.checks.filter((x) => x.status !== 'pass').map((x) => `${x.id}:${x.status}`).join(' ')}`);
    for (const h of c.mustHave) assert.ok(V.has(r, h), `필수 검사 누락: ${h} (실제: ${r.checks.map((x) => `${x.id}:${x.status}`).join(' ')})`);
    for (const h of c.mustNotHave) assert.ok(!V.has(r, h), `있으면 안 되는 검사: ${h}`);
  });
}
