// A2-F 충돌(A2-20·27) P0/P1 판정과 단면 3조건(A2-14·26). 기대값: 정본 §3.4.1·§3.3.1(손으로 도출). 합성 입력이며 실제 Unity 수집이 아니다.
'use strict';
const test = require('node:test');
const assert = require('node:assert');
const V = require('../lib/verdict.js');
const Col = require('../lib/collision.js');
const Cut = require('../lib/cutaway.js');
const P = require('./helpers/physical.js');

const show = (r) => r.checks.map((c) => `${c.id}:${c.status}${c.n != null ? `(${c.n})` : ''}`).join(' ');
const expectCase = (r, c) => {
  assert.strictEqual(r.exit, c.expectExit, `${c.id}: ${show(r)}`);
  for (const h of c.mustHave) assert.ok(V.has(r, h), `${c.id} 필수 검사 누락 ${h}: ${show(r)}`);
};

// ---- P0 기준선 수집기 자체 검증 ----
for (const c of P.FX.collisionCases.filter((x) => x.kind === 'baseline')) {
  test(`P0 ${c.id} ${c.desc} → ${c.expectExit}`, () => {
    const [mutRun, mutLast, n] = P.CB_MUT[c.id];
    const run = P.colRun(mutRun);
    const r = Col.judgeCollisionBaseline(run, P.reps(n || 3, mutLast));
    expectCase(r, c);
  });
}
// ---- P1 변경 후 회귀 ----
for (const c of P.FX.collisionCases.filter((x) => x.kind !== 'baseline')) {
  test(`P1 ${c.id} ${c.desc} → ${c.expectExit}`, () => {
    const base = P.colRun();
    const r = c.kind === 'changedEmptyBase'
      ? Col.judgeCollisionChanged({ ...base, rows: [] }, P.colRun())
      : Col.judgeCollisionChanged(base, P.colRun(P.fromSrc(c.mutation)), c.opts || {});
    expectCase(r, c);
  });
}
test('충돌 최종 판정표 F2 20행(P0·P1 분리)', () => {
  assert.strictEqual(P.FINAL.rows.length, 20);
  const none = { chunkCount: 0, buildsDelta: 0, registryCount: 0 };
  const row = (id) => P.FINAL.rows.find((x) => x.id === id);
  // 20행의 기대 종료 코드·핵심 검사 ID 는 픽스처 파일(손으로 도출한 §3.4.1 최종 판정표)에서 가져오고, 입력은 정본 서술에서 다시 만든다.
  const p1 = (mut, base) => Col.judgeCollisionChanged(base || P.colRun(), P.colRun(mut));
  const p0 = (mut) => Col.judgeCollisionBaseline(P.colRun(mut), P.reps(3));
  const cases = {
    'F2-1a': () => p1((r) => { r.access = { ok: false, errors: ['x'] }; }),
    'F2-1b': () => p1((r) => { r.args.budget = 8; }),
    'F2-1c': () => p1((r) => { r.world.matchesExpected = false; }),
    'F2-2a': () => p1((r) => { r.updateReturned = false; r.counts = { ...none }; r.rows = []; }),
    'F2-2b': () => p1((r) => { r.updateReturned = false; }),
    'F2-3': () => p1((r) => { r.rows = []; r.counts = { ...none }; }),
    'F2-4': () => p1((r) => { r.rows.splice(5, 1); r.counts = { chunkCount: 8, buildsDelta: 8, registryCount: 8 }; }),
    'F2-5': () => p1((r) => { r.rows.splice(5, 1); r.counts = { chunkCount: 8, buildsDelta: 9, registryCount: 8 }; }),
    'F2-6a': () => p1((r) => { r.rows[1].hasCollider = false; }),
    'F2-6b': () => p1((r) => { r.rows[1].sharedMesh = 'null'; }),
  };
  for (const [id, fn] of Object.entries(cases)) assert.strictEqual(fn().exit, row(id).expect, `${id}: ${show(fn())}`);
  // 빌드 증가 0 단독으로는 어떤 판정도 내리지 않는다: C5 미확인=2 미발동, C 정상+구획 0=1, 카운터와 관찰 모순=2 원인 미확정(미발동 아님)
  assert.ok(V.has(cases['F2-2a'](), 'C5.updateReturned:untriggered'));
  assert.ok(!V.has(cases['F2-3'](), 'C5.updateReturned:untriggered'));
  const contra = p1((r) => { r.counts = { chunkCount: 9, buildsDelta: 0, registryCount: 9 }; });
  assert.strictEqual(contra.exit, 2, show(contra)); assert.ok(V.has(contra, 'G1.countConsistency:unattributed')); assert.ok(!V.has(contra, 'C5.updateReturned:untriggered'));
  // P0 변형: 빌드 0·구획 0, 반환 미확인, 개수 불일치는 모두 수집기 무효 2(게임 회귀 판정 없음)
  assert.strictEqual(p0((r) => { r.rows = []; r.counts = { ...none }; }).exit, 2);
  assert.strictEqual(p0((r) => { r.updateReturned = false; }).exit, 2);
  assert.strictEqual(p0((r) => { r.counts.buildsDelta = 8; }).exit, 2);
  assert.ok(P.FINAL.rows.every((x) => x.expect === 0 || x.expect === 1 || x.expect === 2 || x.expect === 3));
});

// ---- HO-07~15 ----
test('HO-07 기준선 반복 수집 기록 없음 → 2', () => {
  for (const rep of [undefined, [], null]) { const r = Col.judgeCollisionBaseline(P.colRun(), rep); assert.strictEqual(r.exit, 2, show(r)); assert.ok(V.has(r, 'B8.determinism:unverified')); }
});
test('HO-08 반복 2회(3회 미만) → 2', () => assert.strictEqual(Col.judgeCollisionBaseline(P.colRun(), P.reps(2)).exit, 2));
test('HO-09 반복 중 한 회만 접근 경로 실패·메시 읽기 불가·필수 메시 무효(키·해시는 동일) → 2', () => {
  for (const mut of [(r) => { r.access = { ok: false, errors: ['x'] }; }, (r) => { r.rows[3].readable = false; }, (r) => { r.rows[3].sharedMesh = 'null'; }, (r) => { r.rows[3].hasCollider = false; }]) {
    const r = Col.judgeCollisionBaseline(P.colRun(), P.reps(3, mut));
    assert.strictEqual(r.exit, 2, show(r));
    assert.ok(r.checks.some((c) => /^B8\.repeat\[2\]\./.test(c.id) && c.status === 'unverified'), `반복 3회차 결함 보고: ${show(r)}`);
  }
});
test('HO-10 반복 3회 각각 B1~B7: 한 회의 공개 개수≠빌드 증가, 한 회의 수집 인자 다름 → 2, 보고서에 회차별 결과', () => {
  for (const mut of [(r) => { r.counts.buildsDelta = 8; }, (r) => { r.args.budget = 8; }, (r) => { r.args.underground = false; }, (r) => { r.clearPost.countAfterClear = 2; }, (r) => { r.updateReturned = false; }]) {
    const r = Col.judgeCollisionBaseline(P.colRun(), P.reps(3, mut)); assert.strictEqual(r.exit, 2, show(r));
  }
  const ok = Col.judgeCollisionBaseline(P.colRun(), P.reps(3));
  assert.strictEqual(ok.exit, 0);
  for (let i = 0; i < 3; i++) assert.ok(V.has(ok, `B8.repeat[${i}]:pass`), `회차 ${i} 결과 기록: ${show(ok)}`);
});
test('HO-11·12·13 full·low·undergroundArg 변경: 구획 행 값 변경=1(G7 정확 일치), 수집기 호출 인자 변경=2(C3, 게임 판정 미실행)', () => {
  const withG7 = (r) => { r.rows.forEach((x) => { x.full = true; x.low = P.CAVE_LOW; x.undergroundArg = true; }); };
  const base = P.colRun(withG7);
  for (const [field, val] of [['full', false], ['low', P.CAVE_LOW_OTHER], ['undergroundArg', false]]) {
    const r = Col.judgeCollisionChanged(base, P.colRun((x) => { withG7(x); x.rows[4][field] = val; }));
    assert.strictEqual(r.exit, 1, `${field}: ${show(r)}`); assert.ok(V.has(r, `G3.${field}:fail`));
  }
  const arg = Col.judgeCollisionChanged(base, P.colRun((x) => { withG7(x); x.args.underground = false; }));
  assert.strictEqual(arg.exit, 2, show(arg)); assert.ok(V.has(arg, 'C3.args:unverified') && V.has(arg, 'G.*:notrun'));
  assert.strictEqual(Col.judgeCollisionChanged(base, P.colRun(withG7)).exit, 0);
});
test('HO-14 지연 파괴 필터 뒤에도 같은 키 중복(반복 수집 중 한 회 포함): 그 키만 2, 다른 키의 G3 불일치는 1 보존', () => {
  const dupRep = P.colRun((r) => { r.rows[4].count = 2; });
  const r = Col.judgeCollisionChanged(P.colRun(), P.colRun((x) => { x.rows[2].meshLocalHash = '0000000000000009'; }), { repeats: [P.colRun(), dupRep] });
  assert.strictEqual(r.exit, 1, show(r));
  assert.ok(V.has(r, 'C7.duplicateAfterFilter:unattributed') && V.has(r, 'G3.meshLocalHash:fail'));
  assert.strictEqual(Col.judgeCollisionChanged(P.colRun(), P.colRun(), { repeats: [P.colRun(), dupRep] }).exit, 2);
});
test('HO-15 한 구획 회귀(해시 변경) + 다른 독립 구획의 중복·메시 소실 동시 → 1, 구획별 각각 보고', () => {
  const r = Col.judgeCollisionChanged(P.colRun(), P.colRun((x) => { x.rows[1].meshLocalHash = '000000000000000A'; x.rows[3].count = 2; x.rows[5].hasCollider = false; }));
  assert.strictEqual(r.exit, 1, show(r));
  for (const id of ['G3.meshLocalHash:fail', 'G3.meshCollider:fail', 'C7.duplicateAfterFilter:unattributed']) assert.ok(V.has(r, id), `${id}: ${show(r)}`);
  const keys = r.checks.filter((c) => c.id.startsWith('G3.') && c.status === 'fail').map((c) => c.reason).join(' ');
  assert.ok(keys.includes('45,109') || keys.includes('44,110'), '구획 키가 보고서에 있다');
});
test('필수 반례: 충돌 빌드 0 — C5 미확인(미발동 2)과 정상 반환(1)을 구분한다', () => {
  const none = { chunkCount: 0, buildsDelta: 0, registryCount: 0 };
  const a = Col.judgeCollisionChanged(P.colRun(), P.colRun((r) => { r.updateReturned = false; r.counts = { ...none }; r.rows = []; }));
  const b = Col.judgeCollisionChanged(P.colRun(), P.colRun((r) => { r.counts = { ...none }; r.rows = []; }));
  assert.deepStrictEqual([a.exit, b.exit], [2, 1]);
});

// ---- 단면 K0~K16 ----
for (const c of P.FX.cutawayCases) {
  test(`단면 ${c.id} ${c.desc} → ${c.expectExit}`, () => expectCase(Cut.judgeCutaway(P.cutRun(P.fromSrc(c.mutation))), c));
}
test('단면 픽스처 20행(K0~K16 + 4b·6b·7b)', () => assert.strictEqual(P.FX.cutawayCases.length, 20));

// ---- HO-16~21 ----
const unsettled = (r) => { r.settledFrame = null; };
test('HO-16 tickLiveness=proven 인데 trace=[] → 2(관찰 기록 없음은 정체 1 로 단정하지 않음)', () => {
  const r = Cut.judgeCutaway(P.cutRun((x) => { unsettled(x); x.trace = []; })); assert.strictEqual(r.exit, 2, show(r)); assert.ok(V.has(r, 'C2b.consume:incomparable'));
});
test('HO-17 마지막 30프레임 기록이 부족 → 2', () => {
  const r = Cut.judgeCutaway(P.cutRun((x) => { unsettled(x); x.trace = P.trace(10, P.stuck); })); assert.strictEqual(r.exit, 2, show(r));
});
test('HO-18 추적 필수 필드(pending 등) 누락 → 2(관찰 실패, 소비 누락 1 로 단정하지 않음)', () => {
  const r = Cut.judgeCutaway(P.cutRun((x) => { unsettled(x); x.trace = P.trace(600, (i) => { const t = P.stuck(i); delete t.pending; return t; }); }));
  assert.strictEqual(r.exit, 2, show(r)); assert.ok(V.has(r, 'C2b.consume:unverified'));
});
test('HO-20 필드 누락(관찰 실패)=2 와 필드 완전·정체·proven=1 의 구분', () => {
  assert.strictEqual(Cut.judgeCutaway(P.cutRun((x) => { unsettled(x); x.trace = P.trace(600, (i) => { const t = P.stuck(i); delete t.jobActive; return t; }); })).exit, 2);
  assert.strictEqual(Cut.judgeCutaway(P.cutRun((x) => { unsettled(x); x.trace = P.trace(600, P.stuck); })).exit, 1);
});
test('HO-19 환경 오류(timeScale≤0) + 복원 실패 → 종료 코드 2 이고 복원 검사(R)도 실행·보고된다', () => {
  const r = Cut.judgeCutaway(P.cutRun((x) => { x.env.timeScale = 0; x.restore.ok = false; }));
  assert.strictEqual(r.exit, 2, show(r));
  assert.ok(V.has(r, 'O2.environment:incomparable'));
  assert.ok(V.has(r, 'R.restore:incomparable'), `환경 오류여도 복원 검사 실행·보고: ${show(r)}`);
  assert.ok(V.has(r, 'C1~C3:notrun'));
  // 복원 성공이면 R 은 통과로 보고된다
  assert.ok(V.has(Cut.judgeCutaway(P.cutRun((x) => { x.env.timeScale = 0; })), 'R.restore:pass'));
});
test('HO-21 선행 실패 1(조건 3 불일치) 뒤 복원 실패 → 1(복원 실패 2 가 덮지 않음)', () => {
  const r = Cut.judgeCutaway(P.cutRun((x) => { x.preserved.maxDiff = 0.5; x.restore.ok = false; }));
  assert.strictEqual(r.exit, 1, show(r)); assert.ok(V.has(r, 'C3.preserve:fail') && V.has(r, 'R.restore:incomparable'));
});
test('조건 1 실패 시 2·3 은 미실행, 복원은 항상 실행(미실행은 코드 없음)', () => {
  const r = Cut.judgeCutaway(P.cutRun((x) => { x.hold.reverted = true; }));
  assert.ok(V.has(r, 'C2~C3:notrun') && V.has(r, 'R.restore:pass'));
});

// ---- A2-22 검사 A/B 분리 보고 ----
test('A2-22 검사 A·B 를 별도 판정으로 내고, B 미확보인데 A 만으로 통과·자동 승인하지 않는다', () => {
  const ok = Cut.reportAB({ a: { status: 'pass' }, b: { status: 'pass' } });
  assert.deepStrictEqual([ok.a.exit, ok.b.exit, ok.exit, ok.autoApprove], [0, 0, 0, true]);
  const bMissing = Cut.reportAB({ a: { status: 'pass' }, b: { status: 'unverified', reason: '강제 전환 미확보' } });
  assert.deepStrictEqual([bMissing.a.exit, bMissing.b.exit, bMissing.exit, bMissing.autoApprove], [0, 2, 2, false]);
  const noB = Cut.reportAB({ a: { status: 'pass' } });
  assert.deepStrictEqual([noB.b.status, noB.exit, noB.autoApprove], ['unverified', 2, false]);
  assert.strictEqual(Cut.reportAB({ a: { status: 'fail' }, b: { status: 'pass' } }).exit, 1);
});
// ---- A2-15 소유 면 결과 적용(순수 부분) ----
test('A2-15 동굴 빌드 소유 면과 적용 대상 월드의 면이 같을 때만 통과(실제 적용 실증은 T3)', () => {
  assert.strictEqual(Col.checkOwnership({ ownerFace: '0,0,-1', appliedToFace: '0,0,-1' }).exit, 0);
  assert.strictEqual(Col.checkOwnership({ ownerFace: '0,0,-1', appliedToFace: '0,0,1' }).exit, 1);
  assert.strictEqual(Col.checkOwnership({ ownerFace: '0,0,-1', appliedToFace: { status: 'notCollected' } }).exit, 2);
  assert.strictEqual(Col.checkOwnership({ ownerFace: undefined, appliedToFace: '0,0,1' }).exit, 2);
});
