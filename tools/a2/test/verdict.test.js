// A2-A 판정 공통부 테스트. 기대값은 정본 §5.3(판정 어휘·종료 코드), §5.3.1 S8(1>3>2>0)에서 손으로 정했다.
'use strict';
const test = require('node:test');
const assert = require('node:assert');
const V = require('../lib/verdict.js');

test('판정 어휘 → 종료 코드(정본 §5.3 표)', () => {
  const expected = { pass: 0, fail: 1, nosample: 3, incomparable: 2, unverified: 2, untriggered: 2, unattributed: 2 };
  for (const [status, code] of Object.entries(expected)) assert.strictEqual(V.codeOf(status), code, status);
  assert.strictEqual(V.codeOf('notrun'), null, '미실행은 코드가 없다(집계 제외)');
  assert.throws(() => V.codeOf('bogus'), /알 수 없는 판정/);
});

// 우선순위 1 > 3 > 2 > 0 — 32건, 손으로 도출(입력 순서 무관을 보이려고 역순·반복 포함)
const PRIORITY = [
  '0:0', '1:1', '2:2', '3:3',
  '01:1', '02:2', '03:3', '12:1', '13:1', '23:3',
  '10:1', '20:2', '30:3', '21:1', '31:1', '32:3',
  '012:1', '023:3', '013:1', '123:1', '230:3', '320:3', '202:2', '000:0',
  '0123:1', '3210:1', '0220:2', '3322:3', '2221:1', '0303:3', '2323:3', '0002:2',
];
test('종료 코드 우선순위 32건', () => {
  assert.strictEqual(PRIORITY.length, 32);
  for (const row of PRIORITY) {
    const [codes, want] = row.split(':');
    assert.strictEqual(V.aggregate([...codes].map(Number)), Number(want), row);
  }
});

test('미실행(null)은 집계에서 제외된다', () => {
  assert.strictEqual(V.aggregate([null, 0]), 0);
  assert.strictEqual(V.aggregate([null, 2, null]), 2);
  assert.strictEqual(V.aggregate([null, 3, 2]), 3);
});

test('finish: 실행된 검사가 하나도 없으면 통과(0)로 보고하지 않는다', () => {
  assert.strictEqual(V.finish([]).exit, 2, '검사 0건');
  const onlyNotRun = V.finish([V.check('X', 'notrun', '선행 실패')]);
  assert.strictEqual(onlyNotRun.exit, 2, '미실행만 있음');
  assert.strictEqual(onlyNotRun.executed, 0);
});

test('finish: 미실행 검사는 코드를 내지 않고 사유가 보존된다', () => {
  const r = V.finish([V.check('A', 'pass'), V.check('B', 'notrun', '선행 조건 실패: A'), V.check('C', 'fail', '이유', 3)]);
  assert.strictEqual(r.exit, 1);
  assert.strictEqual(r.executed, 2);
  assert.strictEqual(r.notRun.length, 1);
  assert.strictEqual(r.notRun[0].reason, '선행 조건 실패: A');
  assert.deepStrictEqual(r.failedIds, ['C']);
});

test('has: "ID:status" 문자열로 개별 판정을 조회한다', () => {
  const r = V.finish([V.check('S5.lost', 'fail', '', 1), V.check('S6.target', 'notrun', 'x')]);
  assert.ok(V.has(r, 'S5.lost:fail'));
  assert.ok(V.has(r, 'S6.target:notrun'));
  assert.ok(!V.has(r, 'S5.lost:pass'));
});

test('combineTools: 신규 검사기의 2 는 기존 verify 의 1 을 약화하지 않고 서로 가리지 않는다(§5.4)', () => {
  assert.deepStrictEqual(V.combineTools({ a2: 2, verify: 1 }), { a2: 2, verify: 1, combined: 1 });
  assert.deepStrictEqual(V.combineTools({ a2: 1, verify: 0 }), { a2: 1, verify: 0, combined: 1 });
  assert.deepStrictEqual(V.combineTools({ a2: 0, verify: 3 }), { a2: 0, verify: 3, combined: 3 });
  assert.deepStrictEqual(V.combineTools({ a2: 2, verify: 0 }), { a2: 2, verify: 0, combined: 2 });
});

test('summarize: 검사 수·통과·실패·미검증·미실행 집계', () => {
  const s = V.summarize([V.check('a', 'pass'), V.check('b', 'fail'), V.check('c', 'incomparable'), V.check('d', 'notrun'), V.check('e', 'nosample')]);
  assert.deepStrictEqual(s, { total: 5, pass: 1, fail: 1, nosample: 1, other2: 1, notrun: 1 });
});
