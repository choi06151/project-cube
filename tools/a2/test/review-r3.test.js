// A2 r2 외부 독립 검토 잔여 결함 4건의 반례 자동화(r3): P1-1 low 도달성, P1-2 반복 기록의 동일 복합 키 중복, P1-3 C7 이 G1 불일치를 가리는 문제, P2-1 P0 수집기 SHA 동일성.
// 기대값은 정본(docs/architecture-v2-a1-r2.md) §3.4.1(C7·G1·G2·G3, ⑨·⑫)·§3.4.3·§5.6 HO-14 와 실제 게임 소스(DetailWorld.Collision.cs)에서 정했고 구현 결과에 맞춰 바꾸지 않는다.
// 각 반례는 수정 전 구현에서 FAIL, 수정 뒤 PASS 여야 한다(증거: production/evidence/*A2-r3-*).
'use strict';
const test = require('node:test');
const assert = require('node:assert');
const fs = require('node:fs');
const path = require('node:path');
const V = require('../lib/verdict.js');
const Col = require('../lib/collision.js');
const T = require('./helpers/cases.js');
const P = require('./helpers/physical.js');

const ROOT = T.ROOT;
const show = (r) => r.checks.map((c) => `${c.id}:${c.status}${c.n != null ? `(${c.n})` : ''}`).join(' ');
const DEL = Symbol('delete');
const MARK = { status: 'notCollected' };
const read = (rel) => fs.readFileSync(path.join(ROOT, rel), 'utf8');
const has = (r, id, st) => V.has(r, `${id}:${st}`);
const sharp = (r, id, st) => assert.ok(has(r, id, st), `${id}:${st} 기대: ${show(r)}`);
const none = (r, id) => assert.ok(!r.checks.some((c) => c.id === id), `${id} 가 없어야 한다: ${show(r)}`);
const noInternalError = (r) => assert.ok(!r.checks.some((c) => /internalError/.test(c.id)), `내부 예외 대체 경로 금지: ${show(r)}`);
const setLow = (v, only) => (x) => { x.rows.forEach((r, i) => { if (only === undefined || only.includes(i)) { if (v === DEL) delete r.low; else r.low = v; } }); };
const chg = (mut, opts) => Col.judgeCollisionChanged(P.colRun(), P.colRun(mut), opts);
const p0 = (mut, repMut, n = 3) => Col.judgeCollisionBaseline(P.colRun(mut), P.reps(n, repMut));
const dupRows = (i) => (x) => { x.rows.push(JSON.parse(JSON.stringify(x.rows[i]))); };   // 같은 복합 키 행이 하나 더(각각 count=1)
const dupCount = (i) => (x) => { x.rows[i].count = 2; };                                  // 한 행에서 count>1

// ================= P1-1: 충돌 low 도달성 =================
test('P1-1 게임 소스 대조: low 생성식과 상수(Refine·CaveCollisionBucket)가 판정기의 도달성 규칙과 같다', () => {
  const src = read('Assets/02.Scripts/WorldSelect/DetailWorld.Collision.cs');
  const slot = read('Assets/Game/Runtime/World/SlotScale.cs');
  const refine = Number(/public const int DetailRefine = (\d+);/.exec(slot)[1]);
  const mult = Number(/private const int CaveCollisionBucket = (\d+) \* Refine;/.exec(src)[1]);
  assert.ok(src.includes('public const int Refine = SlotScale.DetailRefine;') || read('Assets/02.Scripts/WorldSelect/DetailWorld.cs').includes('public const int Refine = SlotScale.DetailRefine;'), 'Refine 의 출처');
  assert.ok(src.includes('Mathf.Max(0, ((feetBlock - CaveCollisionDepth) / CaveCollisionBucket) * CaveCollisionBucket)'), 'wantedLow 생성식: max(0, 몫*Bucket) — 도달 값은 Bucket 의 음이 아닌 배수');
  assert.ok(/\? Mathf\.Max\(0,[^;]*\)\s*:\s*-1;/.test(src.replace(/\r?\n\s*/g, ' ')), '지상은 -1');
  assert.strictEqual(refine * mult, Col.GAME.LOW_BUCKET, `게임 상수가 바뀌었다(Bucket=${refine * mult}). 판정기의 GAME.LOW_BUCKET(${Col.GAME.LOW_BUCKET}) 을 소스에서 다시 확인하라`);
  assert.strictEqual(Col.GAME.SURFACE_LOW, -1);
});
test('P1-1 외부 재현: 지하 low=0·16 은 통과, low=1(생성 불가)은 P0·P1 모두 2', () => {
  for (const low of [0, 16, 32, 160]) assert.strictEqual(p0(setLow(low), setLow(low)).exit, 0, `P0 low=${low}`);
  const a = p0(setLow(1), setLow(1)); assert.strictEqual(a.exit, 2, show(a)); sharp(a, 'B7.g7Reachable', 'unverified');
  const b = Col.judgeCollisionChanged(P.colRun(setLow(1)), P.colRun(setLow(1))); assert.strictEqual(b.exit, 2, show(b)); sharp(b, 'C8.baseEvidence', 'unverified');
});
test('P1-1 외부 재현: 같은 실행에서 일부 구획만 low=16 이고 나머지는 0 → P0 2, P1 기준선 2', () => {
  const mixed = setLow(16, [0, 3]);
  const a = p0(mixed, mixed); assert.strictEqual(a.exit, 2, show(a)); sharp(a, 'B7.g7Reachable', 'unverified');
  const b = Col.judgeCollisionChanged(P.colRun(mixed), P.colRun(mixed)); assert.strictEqual(b.exit, 2, show(b)); sharp(b, 'C8.baseEvidence', 'unverified');
  assert.ok(!b.checks.some((c) => c.id === 'G3.low' && c.status === 'fail'), '기준선 결함은 게임 회귀(1)가 아니다');
});
test('P1-1 생성 불가능한 지하 low 값: 음수·Bucket 의 배수가 아닌 값·full=true 인데 low=-1', () => {
  for (const low of [-1, -16, 1, 8, 15, 17, 24, 2147483647]) {
    const a = p0(setLow(low), setLow(low)); assert.strictEqual(a.exit, 2, `P0 low=${low}: ${show(a)}`);
    const b = Col.judgeCollisionChanged(P.colRun(setLow(low)), P.colRun(setLow(low))); assert.strictEqual(b.exit, 2, `P1 base low=${low}: ${show(b)}`);
  }
  assert.strictEqual(p0(setLow(2147483632), setLow(2147483632)).exit, 0, 'int32 최대 범위의 16 의 배수는 도달 가능');
});
test('P1-1 지상 경로: full=false·undergroundArg=false·low=-1 만 통과, low 가 -1 이 아니면 2', () => {
  assert.strictEqual(Col.judgeCollisionBaseline(P.surfRun(), P.reps(3).map(() => P.surfRun())).exit, 0);
  for (const low of [0, 16, -16, -2, 1]) {
    const m = (x) => { x.rows.forEach((r) => { r.low = low; }); };
    const a = Col.judgeCollisionBaseline(P.surfRun(m), [P.surfRun(m), P.surfRun(m), P.surfRun(m)]); assert.strictEqual(a.exit, 2, `지상 P0 low=${low}: ${show(a)}`);
    const b = Col.judgeCollisionChanged(P.surfRun(m), P.surfRun(m)); assert.strictEqual(b.exit, 2, `지상 P1 base low=${low}: ${show(b)}`);
  }
  const arg = Col.judgeCollisionBaseline(P.surfRun((x) => { x.rows[0].undergroundArg = true; }), [P.surfRun(), P.surfRun(), P.surfRun()]); assert.strictEqual(arg.exit, 2, show(arg));
});
test('P1-1 low 자료형: 문자열·boolean·소수·NaN·Infinity·int32 범위 밖·null 은 2(type), 마커는 필드 한정 2, 누락은 2(missing)', () => {
  const bad = ['16', true, false, 16.5, NaN, Infinity, 2147483648, -2147483649, null, [], {}];
  for (const v of bad) {
    const a = p0(setLow(v, [2]), null); assert.strictEqual(a.exit, 2, `P0 low=${JSON.stringify(v)}: ${show(a)}`); sharp(a, 'B7.evidence', 'unverified');
    const b = Col.judgeCollisionChanged(P.colRun(setLow(v, [2])), P.colRun()); assert.strictEqual(b.exit, 2, `P1 base low=${JSON.stringify(v)}: ${show(b)}`); sharp(b, 'C8.baseEvidence', 'unverified');
  }
  const d = p0(setLow(DEL, [2]), null); assert.strictEqual(d.exit, 2, show(d)); sharp(d, 'B7.evidence', 'unverified');
  const m = p0(setLow(MARK, [2]), null); assert.strictEqual(m.exit, 2, show(m)); sharp(m, 'B7.evidence', 'unverified');
  const mc = Col.judgeCollisionChanged(P.colRun(), P.colRun(setLow(MARK, [2]))); assert.strictEqual(mc.exit, 2, show(mc)); sharp(mc, 'G3.g7Incomparable', 'incomparable');
});
test('P1-1 P0 의 각 반복 수집 기록에도 같은 도달성 검증을 한다(첫 기록·반복 0~2 중 어느 하나라도)', () => {
  for (const bad of [setLow(1), setLow(16, [0, 3]), setLow('16', [1])]) {
    const reps = (i) => Array.from({ length: 3 }, (_, k) => P.colRun(k === i ? bad : null));
    for (let i = 0; i < 3; i++) { const r = Col.judgeCollisionBaseline(P.colRun(), reps(i)); assert.strictEqual(r.exit, 2, `반복 ${i}: ${show(r)}`); sharp(r, `B8.repeat[${i}]`, 'unverified'); }
    const f = Col.judgeCollisionBaseline(P.colRun(bad), P.reps(3)); assert.strictEqual(f.exit, 2, show(f));
  }
});
test('P1-1 P1 회귀 비교는 별개: 변경 후 도달 가능한 low 가 기준선과 다르면 G3.low 1, 변경 후 값이 도달 불가여도 형만 맞으면 1', () => {
  const a = Col.judgeCollisionChanged(P.colRun(), P.colRun(setLow(16, [2]))); assert.strictEqual(a.exit, 1, show(a)); sharp(a, 'G3.low', 'fail');
  const b = Col.judgeCollisionChanged(P.colRun(setLow(16)), P.colRun(setLow(0))); assert.strictEqual(b.exit, 1, show(b)); sharp(b, 'G3.low', 'fail');
  const c = Col.judgeCollisionChanged(P.colRun(), P.colRun(setLow(1, [2]))); assert.strictEqual(c.exit, 1, show(c)); sharp(c, 'G3.low', 'fail');
  const d = Col.judgeCollisionChanged(P.colRun(), P.colRun(setLow(16))); assert.strictEqual(d.exit, 1, show(d)); sharp(d, 'G3.low', 'fail');
  assert.strictEqual(Col.judgeCollisionChanged(P.colRun(setLow(16)), P.colRun(setLow(16))).exit, 0);
});
test('P1-1 독립성: 한 기준선 구획의 low 결함이 다른 구획의 독립 G3 회귀(1)를 가리지 않는다', () => {
  const r = Col.judgeCollisionChanged(P.colRun(setLow(1, [0])), P.colRun((x) => { x.rows[5].meshLocalHash = '00000000000000AB'; }));
  assert.strictEqual(r.exit, 1, show(r)); sharp(r, 'C8.baseEvidence', 'unverified'); sharp(r, 'G3.meshLocalHash', 'fail');
});

// ================= P1-2: 반복 기록의 동일 복합 키 중복 =================
test('P1-2 외부 재현: 반복 기록에서 동일 키 행 2개(각각 count=1) → 2', () => {
  const r = Col.judgeCollisionChanged(P.colRun(), P.colRun(), { repeats: [P.colRun(), P.colRun(dupRows(4))] });
  assert.strictEqual(r.exit, 2, show(r)); sharp(r, 'C7.duplicateAfterFilter', 'unattributed');
  assert.ok(r.checks.find((c) => c.id === 'C7.duplicateAfterFilter').reason.includes(P.colRun().rows[4].key), '중복 키가 보고된다');
});
test('P1-2 최초 기록·반복 기록 모두에서 같은 표현(행 중복·count>1) 검사: 최초 행/최초 count/반복 행/반복 count', () => {
  const modes = { '최초 행 중복': () => [P.colRun(dupRows(4)), []], '최초 count': () => [P.colRun(dupCount(4)), []], '반복 행 중복': () => [P.colRun(), [P.colRun(), P.colRun(dupRows(4))]], '반복 count': () => [P.colRun(), [P.colRun(dupCount(4))]] };
  for (const [name, mk] of Object.entries(modes)) {
    const [c, repeats] = mk(); const r = Col.judgeCollisionChanged(P.colRun(), c, { repeats });
    assert.strictEqual(r.exit, 2, `${name}: ${show(r)}`); sharp(r, 'C7.duplicateAfterFilter', 'unattributed');
  }
  for (let i = 0; i < 4; i++) { const reps = Array.from({ length: 4 }, (_, k) => P.colRun(k === i ? dupRows(2) : null)); const r = Col.judgeCollisionChanged(P.colRun(), P.colRun(), { repeats: reps }); assert.strictEqual(r.exit, 2, `반복 ${i}: ${show(r)}`); }
});
test('P1-2 서로 다른 실행 사이에 같은 키가 정상 반복되는 것·서로 다른 faceId 의 같은 key 는 중복이 아니다', () => {
  const same = Col.judgeCollisionChanged(P.colRun(), P.colRun(), { repeats: [P.colRun(), P.colRun(), P.colRun()] });
  assert.strictEqual(same.exit, 0, show(same)); none(same, 'C7.duplicateAfterFilter');
  const otherFace = P.colRun((x) => { const c = JSON.parse(JSON.stringify(x.rows[4])); c.faceId = '1,0,0'; x.rows.push(c); });
  const r = Col.judgeCollisionChanged(P.colRun(), P.colRun(), { repeats: [otherFace] });
  assert.strictEqual(r.exit, 0, show(r)); none(r, 'C7.duplicateAfterFilter');
});
test('P1-2 중복된 키만 2, 다른 정상 키의 독립 G3 회귀는 1 보존(반복 기록 중복 포함)', () => {
  const r = Col.judgeCollisionChanged(P.colRun(), P.colRun((x) => { x.rows[2].meshLocalHash = '0000000000000009'; }), { repeats: [P.colRun(dupRows(4))] });
  assert.strictEqual(r.exit, 1, show(r)); sharp(r, 'C7.duplicateAfterFilter', 'unattributed'); sharp(r, 'G3.meshLocalHash', 'fail');
  const c7 = r.checks.find((c) => c.id === 'C7.duplicateAfterFilter'); assert.strictEqual(c7.n, 1);
  // 중복 키 자체의 불일치는 원인 미확정이므로 1 로 올리지 않는다
  const same = Col.judgeCollisionChanged(P.colRun(), P.colRun(), { repeats: [P.colRun(dupRows(4))] }); assert.strictEqual(same.exit, 2);
  const onlyDupKeyDiff = Col.judgeCollisionChanged(P.colRun(), P.colRun((x) => { x.rows[4].meshLocalHash = '0000000000000009'; }), { repeats: [P.colRun(dupRows(4))] });
  assert.strictEqual(onlyDupKeyDiff.exit, 2, show(onlyDupKeyDiff));
});
test('P1-2 반복 기록의 키 없는 행·빈 반복·형식 오류 반복에서도 예외 없이 2 이하로 처리', () => {
  for (const rep of [{}, { rows: 'x' }, null, [], { rows: [null, 3, {}] }]) {
    const r = Col.judgeCollisionChanged(P.colRun(), P.colRun(), { repeats: [rep] }); noInternalError(r); assert.ok(r.exit === 0 || r.exit === 2, show(r));
  }
});

// ================= P1-3: C7 중복이 G1 개수 불일치를 가리지 않는다 =================
// 기준선 9구획. 변경 후는 case 별로 만든다. 중복은 별도 반복 수집(반복에서만) 또는 최초 기록에서.
const C7_REP = () => ({ repeats: [P.colRun(), P.colRun(dupRows(4))] });
const rowsDropLast = (x) => { x.rows.pop(); };
const counts = (a, b, c) => (x) => { x.counts = { chunkCount: a, buildsDelta: b, registryCount: c }; };
test('P1-3 외부 재현: 기준선 9·관찰 8·공개 8·사전 8·빌드 9 + 반복에서 다른 키 중복 → C7 2·G1 2·G2 2·최종 2', () => {
  const r = Col.judgeCollisionChanged(P.colRun(), P.colRun((x) => { rowsDropLast(x); counts(8, 9, 8)(x); }), C7_REP());
  assert.strictEqual(r.exit, 2, show(r));
  sharp(r, 'C7.duplicateAfterFilter', 'unattributed'); sharp(r, 'G1.countConsistency', 'unattributed'); sharp(r, 'G2.missingKeys', 'unattributed');
  assert.ok(!r.checks.some((c) => c.status === 'fail'), `근거 없는 1 금지: ${show(r)}`);
  // 외부 반례 그대로: 반복 기록의 중복을 한 행 count=2 로 표현
  const rc = Col.judgeCollisionChanged(P.colRun(), P.colRun((x) => { rowsDropLast(x); counts(8, 9, 8)(x); }), { repeats: [P.colRun(), P.colRun(dupCount(4))] });
  assert.strictEqual(rc.exit, 2, show(rc)); sharp(rc, 'G1.countConsistency', 'unattributed'); sharp(rc, 'G2.missingKeys', 'unattributed'); assert.ok(!rc.checks.some((c) => c.status === 'fail'));
});
test('P1-3 (1) C7 만 발생: G1 pass·G2 pass·최종 2', () => {
  const r = Col.judgeCollisionChanged(P.colRun(), P.colRun(), C7_REP());
  assert.strictEqual(r.exit, 2, show(r)); sharp(r, 'C7.duplicateAfterFilter', 'unattributed'); sharp(r, 'G1.countConsistency', 'pass'); sharp(r, 'G2.missingKeys', 'pass'); sharp(r, 'G2.extraKeys', 'pass');
  assert.ok(!r.checks.some((c) => c.status === 'fail'));
});
test('P1-3 (2) C7 + 독립 G1 불일치: G1 원인 미확정(C7 로 설명되지 않음), 최종 2', () => {
  for (const mut of [counts(8, 9, 9), counts(9, 8, 9), counts(9, 9, 8), counts(9, 9, 10)]) {
    const r = Col.judgeCollisionChanged(P.colRun(), P.colRun(mut), C7_REP());
    assert.strictEqual(r.exit, 2, show(r)); sharp(r, 'C7.duplicateAfterFilter', 'unattributed'); sharp(r, 'G1.countConsistency', 'unattributed');
  }
});
test('P1-3 (3) C7 + counts 누락·무효: G1 확인 불가(unverified), 최종 2', () => {
  for (const mut of [(x) => { delete x.counts; }, (x) => { x.counts = { chunkCount: 9, buildsDelta: 9 }; }, (x) => { x.counts.registryCount = '9'; }]) {
    const r = Col.judgeCollisionChanged(P.colRun(), P.colRun(mut), C7_REP());
    assert.strictEqual(r.exit, 2, show(r)); sharp(r, 'C7.duplicateAfterFilter', 'unattributed'); sharp(r, 'G1.countConsistency', 'unverified');
  }
});
test('P1-3 (4) C7 + 개수는 일관된 다른 구획 소실: G1 pass, G2 소실 1 유지, 최종 1', () => {
  const r = Col.judgeCollisionChanged(P.colRun(), P.colRun((x) => { rowsDropLast(x); counts(8, 8, 8)(x); }), C7_REP());
  assert.strictEqual(r.exit, 1, show(r)); sharp(r, 'C7.duplicateAfterFilter', 'unattributed'); sharp(r, 'G1.countConsistency', 'pass'); sharp(r, 'G2.missingKeys', 'fail');
  const f = Col.judgeCollisionChanged(P.colRun(), P.colRun((x) => { rowsDropLast(x); counts(8, 8, 8)(x); dupRows(4)(x); }));
  assert.strictEqual(f.exit, 1, `최초 기록 중복도 같다: ${show(f)}`); sharp(f, 'G1.countConsistency', 'pass'); sharp(f, 'G2.missingKeys', 'fail');
});
test('P1-3 (5) C7 + 다른 정상 구획의 G3 불일치: 1 보존, G1 pass', () => {
  const r = Col.judgeCollisionChanged(P.colRun(), P.colRun((x) => { x.rows[1].meshLocalHash = '0000000000000005'; }), C7_REP());
  assert.strictEqual(r.exit, 1, show(r)); sharp(r, 'C7.duplicateAfterFilter', 'unattributed'); sharp(r, 'G1.countConsistency', 'pass'); sharp(r, 'G3.meshLocalHash', 'fail');
});
test('P1-3 (6) C7 + G1 불일치 + 독립 G3 불일치: G3 1 보존, G1·G2 는 2', () => {
  const r = Col.judgeCollisionChanged(P.colRun(), P.colRun((x) => { rowsDropLast(x); counts(8, 9, 8)(x); x.rows[1].meshLocalHash = '0000000000000005'; }), C7_REP());
  assert.strictEqual(r.exit, 1, show(r));
  sharp(r, 'C7.duplicateAfterFilter', 'unattributed'); sharp(r, 'G1.countConsistency', 'unattributed'); sharp(r, 'G2.missingKeys', 'unattributed'); sharp(r, 'G3.meshLocalHash', 'fail');
  assert.ok(!has(r, 'G2.missingKeys', 'fail'));
});
test('P1-3 (7) 반복 기록에서만 중복 + 최초 기록의 개수 불일치를 서로 혼동하지 않는다(최초 기록의 중복 + 반복 기록의 불일치도 대칭)', () => {
  const a = Col.judgeCollisionChanged(P.colRun(), P.colRun((x) => { x.counts.chunkCount = 8; }), C7_REP());
  assert.strictEqual(a.exit, 2, show(a)); sharp(a, 'G1.countConsistency', 'unattributed');
  // 반복 기록의 개수 불일치는 최초 기록의 G1 에 영향이 없다(반복 기록은 중복 수집용)
  const b = Col.judgeCollisionChanged(P.colRun(), P.colRun(), { repeats: [P.colRun((x) => { x.counts.chunkCount = 8; })] });
  assert.strictEqual(b.exit, 0, show(b)); sharp(b, 'G1.countConsistency', 'pass');
  // 최초 기록의 중복 행과 일관된 개수(유일 키 수 기준)
  const c = Col.judgeCollisionChanged(P.colRun(), P.colRun(dupRows(4)));
  assert.strictEqual(c.exit, 2, show(c)); sharp(c, 'G1.countConsistency', 'pass'); sharp(c, 'C7.duplicateAfterFilter', 'unattributed');
  const d = Col.judgeCollisionChanged(P.colRun(), P.colRun((x) => { dupRows(4)(x); x.counts.chunkCount = 10; }));
  assert.strictEqual(d.exit, 2, show(d)); sharp(d, 'G1.countConsistency', 'unattributed');
});
test('P1-3 기존 계약 유지: CC7·CC7b·CC8·CC9·CC10·F2-9a', () => {
  // CC8: 기대 9·유효 8·빌드 8·공개 8·사전 8 → 1
  const cc8 = Col.judgeCollisionChanged(P.colRun(), P.colRun((x) => { rowsDropLast(x); counts(8, 8, 8)(x); })); assert.strictEqual(cc8.exit, 1, show(cc8));
  // CC9: 빌드 9·공개 8·키 8 → 2
  const cc9 = Col.judgeCollisionChanged(P.colRun(), P.colRun((x) => { rowsDropLast(x); counts(8, 9, 8)(x); })); assert.strictEqual(cc9.exit, 2, show(cc9));
  // CC10: 정상 반환·빌드 0·구획 0 → 1
  const cc10 = Col.judgeCollisionChanged(P.colRun(), P.colRun((x) => { x.rows = []; counts(0, 0, 0)(x); })); assert.strictEqual(cc10.exit, 1, show(cc10));
  // F2-9a: 빌드 0 이나 공개 9·관찰 9 → 2
  const f29 = Col.judgeCollisionChanged(P.colRun(), P.colRun(counts(9, 0, 9))); assert.strictEqual(f29.exit, 2, show(f29));
  // CC7/CC7b
  const cc7 = Col.judgeCollisionChanged(P.colRun(), P.colRun(dupCount(4))); assert.strictEqual(cc7.exit, 2, show(cc7));
  const cc7b = Col.judgeCollisionChanged(P.colRun(), P.colRun((x) => { dupCount(4)(x); x.rows[2].meshLocalHash = '0000000000000009'; })); assert.strictEqual(cc7b.exit, 1, show(cc7b));
});

// ================= P2-1: P0 반복 수집기 SHA 동일성 =================
const withSha = (v) => (x) => { if (v === DEL) delete x.collector; else x.collector = { sha: v }; };
test('P2-1 외부 재현: SHA A/A/A → 0, A/B/A(기준 실행 포함 어느 위치든 다른 수집기) → 2', () => {
  assert.strictEqual(Col.judgeCollisionBaseline(P.colRun(), P.reps(3)).exit, 0);
  const mid = Col.judgeCollisionBaseline(P.colRun(), [P.colRun(), P.colRun(withSha(P.SHA_B)), P.colRun()]);
  assert.strictEqual(mid.exit, 2, show(mid)); sharp(mid, 'B8.collectorSha', 'unverified');
  for (let i = 0; i < 3; i++) { const r = Col.judgeCollisionBaseline(P.colRun(), Array.from({ length: 3 }, (_, k) => P.colRun(k === i ? withSha(P.SHA_B) : null))); assert.strictEqual(r.exit, 2, `반복 ${i}: ${show(r)}`); }
  const first = Col.judgeCollisionBaseline(P.colRun(withSha(P.SHA_B)), P.reps(3)); assert.strictEqual(first.exit, 2, show(first));
  const all = Col.judgeCollisionBaseline(P.colRun(withSha(P.SHA_B)), Array.from({ length: 3 }, () => P.colRun(withSha(P.SHA_B)))); assert.strictEqual(all.exit, 0, show(all));
});
test('P2-1 SHA-256 형식: 누락·빈 문자열·63/65자리·16진수 아님·숫자·null·객체 → 2 (기준 실행·반복 모두)', () => {
  const ok = P.SHA_A;
  const bad = [DEL, '', ok.slice(1), `${ok}0`, `${ok.slice(1)}g`, 'sha-A', 12345, null, {}, [ok], true, ` ${ok.slice(1)}`];
  for (const v of bad) {
    const a = Col.judgeCollisionBaseline(P.colRun(withSha(v)), P.reps(3)); assert.strictEqual(a.exit, 2, `기준 ${JSON.stringify(v)}: ${show(a)}`); sharp(a, 'B0.collector', 'unverified');
    const b = Col.judgeCollisionBaseline(P.colRun(), [P.colRun(), P.colRun(withSha(v)), P.colRun()]); assert.strictEqual(b.exit, 2, `반복 ${JSON.stringify(v)}: ${show(b)}`);
    noInternalError(a); noInternalError(b);
  }
});
test('P2-1 모든 기록의 SHA 가 같은 잘못된 값이어도 통과가 아니다(같음 ≠ 유효)', () => {
  const r = Col.judgeCollisionBaseline(P.colRun(withSha('sha-A')), Array.from({ length: 3 }, () => P.colRun(withSha('sha-A')))); assert.strictEqual(r.exit, 2, show(r)); sharp(r, 'B0.collector', 'unverified');
});
test('P2-1 대소문자 표기만 다른 같은 SHA-256 은 같은 수집기다', () => {
  const r = Col.judgeCollisionBaseline(P.colRun(), [P.colRun(), P.colRun(withSha(P.SHA_A.toUpperCase())), P.colRun()]); assert.strictEqual(r.exit, 0, show(r));
});
test('P2-1 P1 수집기 동일성 유지: 변경 후 SHA 가 기준선과 다르거나 형식이 틀리면 C 단계 2 + G 미실행', () => {
  for (const v of [P.SHA_B, 'sha-A', '', DEL]) { const r = chg(withSha(v)); assert.strictEqual(r.exit, 2, show(r)); sharp(r, 'G.*', 'notrun'); }
  const r = Col.judgeCollisionChanged(P.colRun(withSha('sha-A')), P.colRun(withSha('sha-A'))); assert.strictEqual(r.exit, 2, show(r)); sharp(r, 'C0.baseCollector', 'unverified');
});
test('P2-1 P0 독립성: SHA 변경은 수집기 무효(2)이며 게임 회귀 판정(1)을 만들지 않는다', () => {
  const r = Col.judgeCollisionBaseline(P.colRun(), [P.colRun(), P.colRun((x) => { x.collector = { sha: P.SHA_B }; x.rows[1].meshLocalHash = '00000000000000FF'; }), P.colRun()]);
  assert.strictEqual(r.exit, 2, show(r)); assert.ok(!r.checks.some((c) => c.status === 'fail'));
});

// ================= 직접 관련 교차 조합 =================
test('교차: low 값 × 위치(P0 기준 실행/반복 0~2, P1 기준선) — 도달 가능 0, 그 외 2', () => {
  const vals = [[16, true], [0, true], [1, false], [8, false], [-16, false], ['16', false], [MARK, false], [DEL, false], [16.5, false]];
  const where = ['p0-first', 'p0-rep0', 'p0-rep1', 'p0-rep2', 'p1-base'];
  let n = 0;
  for (const [v, ok] of vals) for (const w of where) {
    const mut = setLow(v); let r;
    if (w === 'p1-base') r = Col.judgeCollisionChanged(P.colRun(mut), P.colRun(mut));
    else { const i = w === 'p0-first' ? -1 : Number(w.slice(-1)); r = Col.judgeCollisionBaseline(P.colRun(i === -1 ? mut : null), Array.from({ length: 3 }, (_, k) => P.colRun(k === i ? mut : null))); }
    if (w === 'p1-base' && ok && v !== 0) assert.strictEqual(r.exit, 0, `${w} ${JSON.stringify(v)}: ${show(r)}`);
    else assert.strictEqual(r.exit, ok ? 0 : 2, `${w} ${String(v?.status ?? v)}: ${show(r)}`);
    noInternalError(r); n++;
  }
  assert.strictEqual(n, vals.length * where.length);
});
test('교차: 중복 표현 {행, count} × 위치 {최초, 반복 0~2} × 독립 G3 {없음, 있음} — 2 또는 1', () => {
  for (const kind of [dupRows, dupCount]) for (const w of ['first', 0, 1, 2]) for (const g3 of [false, true]) {
    const base = (k) => (w === 'first' && k === 'first' ? kind(4) : null);
    const g3m = (x) => { if (g3) x.rows[1].meshLocalHash = '0000000000000005'; };
    const c = P.colRun((x) => { if (w === 'first') kind(4)(x); g3m(x); });
    const reps = [0, 1, 2].map((i) => P.colRun(i === w ? kind(4) : null));
    const r = Col.judgeCollisionChanged(P.colRun(), c, { repeats: reps });
    assert.strictEqual(r.exit, g3 ? 1 : 2, `${kind === dupRows ? '행' : 'count'}/${w}/g3=${g3}: ${show(r)}`); sharp(r, 'C7.duplicateAfterFilter', 'unattributed'); void base;
  }
});
test('교차: C7(없음/최초 행/최초 count/반복 행/반복 count) × 개수(일관/공개/빌드/사전 불일치/누락) × 소실(없음/있음) × G3(없음/있음)을 판정표 오라클로 대조', () => {
  const DUP = { none: [null, null], firstRows: [dupRows(4), null], firstCount: [dupCount(4), null], repRows: [null, dupRows(4)], repCount: [null, dupCount(4)] };
  const CNT = ['ok', 'public', 'builds', 'registry', 'missing'];
  let n = 0;
  for (const [dn, [cm, rm]] of Object.entries(DUP)) for (const cn of CNT) for (const miss of [false, true]) for (const g3 of [false, true]) {
    const size = miss ? 8 : 9;
    const mut = (x) => {
      if (miss) rowsDropLast(x);
      const v = { ok: [size, size, size], public: [size - 1, size, size], builds: [size, size + 1, size], registry: [size, size, size + 2] }[cn];
      if (cn === 'missing') delete x.counts; else counts(...v)(x);
      if (cm) cm(x);
      if (g3) x.rows[1].meshLocalHash = '0000000000000005';
    };
    const r = Col.judgeCollisionChanged(P.colRun(), P.colRun(mut), { repeats: [P.colRun(rm)] });
    const g1 = cn === 'ok' ? 'pass' : cn === 'missing' ? 'unverified' : 'unattributed';
    const g2 = !miss ? 'pass' : cn === 'ok' ? 'fail' : 'unattributed';
    const exp = g3 || g2 === 'fail' ? 1 : (dn !== 'none' || g1 !== 'pass' || g2 !== 'pass') ? 2 : 0;
    const tag = `${dn}/${cn}/miss=${miss}/g3=${g3}`;
    assert.strictEqual(r.exit, exp, `${tag}: ${show(r)}`);
    sharp(r, 'G1.countConsistency', g1); sharp(r, 'G2.missingKeys', g2);
    if (dn === 'none') none(r, 'C7.duplicateAfterFilter'); else sharp(r, 'C7.duplicateAfterFilter', 'unattributed');
    if (g3) sharp(r, 'G3.meshLocalHash', 'fail'); else assert.ok(!has(r, 'G3.meshLocalHash', 'fail'), tag);
    noInternalError(r); n++;
  }
  assert.strictEqual(n, 5 * 5 * 2 * 2);
});
test('교차: P0 SHA(동일/변경/무효) × 위치 × low 결함 유무 — 하나라도 어긋나면 2, 모두 정상이면 0', () => {
  for (const sha of ['same', 'other', 'invalid']) for (const w of [-1, 0, 1, 2]) for (const lowBad of [false, true]) {
    const mk = (k) => P.colRun((x) => { if (k === w) { if (sha === 'other') x.collector = { sha: P.SHA_B }; if (sha === 'invalid') x.collector = { sha: 'sha-A' }; if (lowBad) setLow(1)(x); } });
    const r = Col.judgeCollisionBaseline(mk(-1), [0, 1, 2].map(mk));
    const exp = sha === 'same' && !lowBad ? 0 : 2;
    assert.strictEqual(r.exit, exp, `${sha}/${w}/low=${lowBad}: ${show(r)}`); noInternalError(r);
  }
});
test('교차: 형식 오류 입력(변경 후 low·sha·counts·반복 기록)에서도 예외 대체 경로를 쓰지 않는다', () => {
  const junk = [undefined, null, 0, 'x', [], {}, { rows: [{ low: {} }] }];
  for (const j of junk) for (const k of junk) {
    noInternalError(Col.judgeCollisionChanged(j, k, { repeats: [j, k] }));
    noInternalError(Col.judgeCollisionBaseline(j, [k, j, k]));
  }
});
