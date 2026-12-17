// A2 r2 외부 독립 재검토(P1-A·P1-B·P1-C·P2-A)와 r1 에서 잘려 미처리였던 6건(P1-5·P1-6·P2-1·P2-2·P2-3·P3-1)의 반례 자동화.
// 기대값은 정본(docs/architecture-v2-a1-r2.md) §3.3.1·§3.4.1·§5.1.1·§5.3·§5.7.1 과 실제 게임 소스(DetailWorld.Collision.cs·FaceSlots.cs)에서 정했고
// 구현 결과에 맞춰 바꾸지 않는다. 각 반례는 수정 전 구현에서 FAIL, 수정 뒤 PASS 여야 한다(증거: production/evidence/*A2-r2-*).
'use strict';
const test = require('node:test');
const assert = require('node:assert');
const fs = require('node:fs');
const os = require('node:os');
const path = require('node:path');
const cp = require('node:child_process');
const V = require('../lib/verdict.js');
const S = require('../lib/schema.js');
const Col = require('../lib/collision.js');
const Cut = require('../lib/cutaway.js');
const O = require('../lib/overlay.js');
const VIS = require('../lib/visibility.js');
const CALL = require('../lib/callobs.js');
const T = require('./helpers/cases.js');
const P = require('./helpers/physical.js');

const lazy = (p) => { try { return require(p); } catch (e) { return null; } };
const Sel = lazy('../lib/selftest.js');

const ROOT = T.ROOT;
const show = (r) => r.checks.map((c) => `${c.id}:${c.status}${c.n != null ? `(${c.n})` : ''}`).join(' ');
const DEL = Symbol('delete');
const setRow = (i, f, v) => (x) => { if (v === DEL) delete x.rows[i][f]; else x.rows[i][f] = v; };
const KEYS = P.colRun().rows.map((r) => r.key);
const chg = (mut, opts) => Col.judgeCollisionChanged(P.colRun(), P.colRun(mut), opts);
const chgBase = (mut) => Col.judgeCollisionChanged(P.colRun(mut), P.colRun());
const p0 = (mut, repMut) => Col.judgeCollisionBaseline(P.colRun(mut), P.reps(3, repMut));
const noInternalError = (r) => assert.ok(!r.checks.some((c) => /internalError/.test(c.id)), `내부 예외 대체 경로가 쓰이면 안 된다: ${show(r)}`);
const read = (rel) => fs.readFileSync(path.join(ROOT, rel), 'utf8');

// ================= P1-A: 충돌 low 자료형 =================
test('P1-A 실제 게임 소스 대조: CollisionChunk.Full=bool, Low=int, BuildCollisionChunk(key, bool full, int low), 지상 low=-1·지하 low=max(0,...)', () => {
  const src = read('Assets/02.Scripts/WorldSelect/DetailWorld.Collision.cs');
  assert.ok(src.includes('public bool Full;'), 'Full 은 bool');
  assert.ok(src.includes('public int Low;'), 'Low 는 int');
  assert.ok(src.includes('private void BuildCollisionChunk(Vector2Int key, bool full, int low)'), '빌드 인자 형');
  assert.ok(src.includes('BuildCollisionChunk(key, underground, wantedLow);'), '빌드 인자 = (underground, wantedLow)');
  const i = src.indexOf('int wantedLow = underground');
  assert.ok(i > 0, 'wantedLow 산식');
  const expr = src.slice(i, src.indexOf(';', src.indexOf(': -1', i)) + 1);
  assert.ok(expr.includes('Mathf.Max(0,') && expr.includes(': -1;'), `지하=max(0,..)(≥0), 지상=-1: ${expr}`);
  assert.ok(src.includes('chunk.Full = full;') && src.includes('chunk.Low = low;'), '청크가 빌드 인자를 그대로 저장');
});
test('P1-A 합성 기본 기록은 게임에서 생성 가능한 값(지하: full=true·low≥0 정수·undergroundArg=true)', () => {
  for (const r of P.colRun().rows) { assert.strictEqual(r.full, true); assert.ok(Number.isInteger(r.low) && r.low >= 0); assert.strictEqual(r.undergroundArg, true); }
  for (const r of P.surfRun().rows) { assert.strictEqual(r.full, false); assert.strictEqual(r.low, -1); assert.strictEqual(r.undergroundArg, false); }
});
test('P1-A 정상 정수 low 는 기준선(P0)과 변경 후(P1)에서 통과: 지하 0·16·32, 지상 -1', () => {
  for (const low of [0, 16, 32, 48]) {
    const m = (x) => { x.rows.forEach((r) => { r.low = low; }); };
    assert.strictEqual(p0(m, m).exit, 0, `P0 low=${low}`);
    assert.strictEqual(Col.judgeCollisionChanged(P.colRun(m), P.colRun(m)).exit, 0, `P1 low=${low}`);
  }
  assert.strictEqual(Col.judgeCollisionBaseline(P.surfRun(), [P.surfRun(), P.surfRun(), P.surfRun()]).exit, 0, '지상 경로 P0');
  assert.strictEqual(Col.judgeCollisionChanged(P.surfRun(), P.surfRun()).exit, 0, '지상 경로 P1');
});
test('P1-A boolean low 는 거부 → 2(P0·P1 변경 후·P1 기준선), 0 이나 1 이 아니다', () => {
  for (const b of [true, false]) {
    const m = (x) => { x.rows[3].low = b; };
    const a = p0(m, m); assert.strictEqual(a.exit, 2, `P0 ${b}: ${show(a)}`);
    const c = chg(m); assert.strictEqual(c.exit, 2, `P1 변경 후 ${b}: ${show(c)}`);
    const d = chgBase(m); assert.strictEqual(d.exit, 2, `P1 기준선 ${b}: ${show(d)}`);
  }
  const allBool = (x) => { x.rows.forEach((r) => { r.low = false; }); };
  assert.strictEqual(Col.judgeCollisionChanged(P.colRun(allBool), P.colRun(allBool)).exit, 2, '양쪽이 같은 boolean 이어도 통과가 아니다');
  assert.strictEqual(p0(allBool, allBool).exit, 2);
});
test('P1-A 유효한 두 정수 low 의 변경(지하 0→16, 16→0, 지하→지상 -1)은 G7 불일치 1', () => {
  for (const [from, to] of [[0, 16], [16, 0], [0, -1], [48, 32]]) {
    const b = (x) => { x.rows.forEach((r) => { r.low = from; }); };
    const r = Col.judgeCollisionChanged(P.colRun(b), P.colRun((x) => { b(x); x.rows[4].low = to; }));
    assert.strictEqual(r.exit, 1, `${from}→${to}: ${show(r)}`); assert.ok(V.has(r, 'G3.low:fail'));
  }
});
test('P1-A 누락·잘못된 타입(2, 행 증거 결함)과 명시적 미수집 마커(2, 비교 불가)는 다른 검사로 구분된다', () => {
  for (const bad of [DEL, null, '0', 1.5, NaN, Infinity, 2 ** 31, true, {}, []]) {
    const r = chg(setRow(4, 'low', bad)); assert.strictEqual(r.exit, 2, `${String(bad)}: ${show(r)}`);
    assert.ok(V.has(r, 'C8.rowEvidence:unverified'), `필드 결함 보고 ${String(bad)}: ${show(r)}`);
    assert.ok(!V.has(r, 'G3.g7Incomparable:incomparable'), '결함은 마커가 아니다');
  }
  const m = chg(setRow(4, 'low', { status: 'notCollected' })); assert.strictEqual(m.exit, 2, show(m));
  assert.ok(V.has(m, 'G3.g7Incomparable:incomparable') && !V.has(m, 'C8.rowEvidence:unverified'), `마커: ${show(m)}`);
  assert.ok(!V.has(m, 'G.*:notrun'), '필드 한정: 게임 측 검사는 계속 실행');
});
test('P1-A 기준선 도달 가능성: 게임에서 만들 수 없는 full·low·undergroundArg 조합은 기준선 무효 2', () => {
  const cases = [
    ['지하인데 low=-1', (x) => { x.rows[2].low = -1; }],
    ['지상(full=false)인데 low≥0', (x) => { x.rows[2].full = false; }],
    ['full 과 undergroundArg 불일치', (x) => { x.rows[2].undergroundArg = false; }],
    ['undergroundArg 가 수집 인자(args.underground)와 다름', (x) => { x.rows.forEach((r) => { r.undergroundArg = false; r.full = false; r.low = -1; }); }],
  ];
  for (const [name, m] of cases) {
    assert.strictEqual(p0(m, m).exit, 2, `P0 ${name}`);
    const r = chgBase(m); assert.strictEqual(r.exit, 2, `P1 기준선 ${name}: ${show(r)}`);
  }
  const surfBad = (x) => { x.rows[1].low = 0; };
  assert.strictEqual(Col.judgeCollisionBaseline(P.surfRun(surfBad), [P.surfRun(), P.surfRun(), P.surfRun()]).exit, 2, '지상 기록의 low=0');
});
test('P1-A 변경 후 쪽은 값 도달 가능성으로 걸러내지 않는다(게임 회귀로 만들어진 값은 정확 일치로 1)', () => {
  const r = chg((x) => { x.rows[4].low = -1; }); assert.strictEqual(r.exit, 1, show(r)); // full=true 인데 low=-1: 회귀가 만든 값은 수집기 결함이 아니다
  assert.ok(V.has(r, 'G3.low:fail'));
});

// ================= P1-B: 증거 누락이 독립 회귀를 가리지 않는다 =================
test('P1-B 메시 해시만 한 구획에서 누락 → 2(회귀 증거 없음), 게임 측 검사는 미실행이 아니다', () => {
  const r = chg(setRow(2, 'meshLocalHash', DEL)); assert.strictEqual(r.exit, 2, show(r));
  assert.ok(!V.has(r, 'G.*:notrun') && V.has(r, 'C8.rowEvidence:unverified'), show(r));
});
test('P1-B sharedMesh=null 이 확인되면 1(G3), 파생 증거(해시)가 없어도 2 로 내려가지 않는다', () => {
  const a = chg((x) => { x.rows[1].sharedMesh = 'null'; }); assert.strictEqual(a.exit, 1, show(a));
  const b = chg((x) => { x.rows[1].sharedMesh = 'null'; delete x.rows[1].meshLocalHash; delete x.rows[1].vertexCount; delete x.rows[1].indexCount; delete x.rows[1].readable; });
  assert.strictEqual(b.exit, 1, show(b)); assert.ok(V.has(b, 'G3.sharedMesh:fail'));
  const c = chg((x) => { x.rows[1].hasCollider = false; ['meshLocalHash', 'vertexCount', 'indexCount', 'readable', 'sharedMesh'].forEach((f) => delete x.rows[1][f]); });
  assert.strictEqual(c.exit, 1, show(c)); assert.ok(V.has(c, 'G3.meshCollider:fail'));
});
test('P1-B 한 구획 해시 누락 + 다른 구획 해시 변경 → 1(독립 회귀 보존)', () => {
  const r = chg((x) => { delete x.rows[0].meshLocalHash; x.rows[5].meshLocalHash = '000000000000000B'; });
  assert.strictEqual(r.exit, 1, show(r)); assert.ok(V.has(r, 'G3.meshLocalHash:fail') && V.has(r, 'C8.rowEvidence:unverified'));
});
test('P1-B 한 구획 필드 누락 + 다른 구획의 MeshCollider 소실·키 소실 → 1', () => {
  const a = chg((x) => { delete x.rows[0].readable; x.rows[6].hasCollider = false; }); assert.strictEqual(a.exit, 1, show(a));
  const b = chg((x) => { delete x.rows[0].localToWorld; x.rows[3].localToWorld = [2, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1]; }); assert.strictEqual(b.exit, 1, show(b));
});
test('P1-B 키가 없는 행(faceId 누락)이 있어도 다른 구획의 회귀 1 은 보존, 그 행은 2', () => {
  const only = chg((x) => { delete x.rows[0].faceId; }); assert.strictEqual(only.exit, 2, show(only)); assert.ok(!V.has(only, 'G.*:notrun'), show(only));
  const both = chg((x) => { delete x.rows[0].faceId; x.rows[5].meshLocalHash = '000000000000000C'; }); assert.strictEqual(both.exit, 1, show(both));
});
test('P1-B 기준선 한 구획의 증거 결함은 그 키만 비교 불가(2), 다른 구획의 회귀는 1 로 보존', () => {
  const b = (x) => { delete x.rows[0].meshLocalHash; };
  const only = Col.judgeCollisionChanged(P.colRun(b), P.colRun()); assert.strictEqual(only.exit, 2, show(only)); assert.ok(!V.has(only, 'G.*:notrun'), show(only));
  const both = Col.judgeCollisionChanged(P.colRun(b), P.colRun((x) => { x.rows[5].meshLocalHash = '000000000000000D'; })); assert.strictEqual(both.exit, 1, show(both));
});
test('P1-B 수집기 전체 신뢰 상실(C1~C6)은 여전히 게임 판정 미실행(G.*)이며 결과 2', () => {
  const cases = [
    (x) => { x.collector.sha = 'sha-OTHER'; }, (x) => { x.access = { ok: false, errors: ['_collisionRoot null'] }; }, (x) => { x.args.budget = 8; },
    (x) => { x.world.matchesExpected = false; }, (x) => { x.updateReturned = false; }, (x) => { x.rows[0].readable = false; },
  ];
  for (const m of cases) { const r = chg((x) => { m(x); x.rows[5].meshLocalHash = '000000000000000E'; }); assert.strictEqual(r.exit, 2, show(r)); assert.ok(V.has(r, 'G.*:notrun'), show(r)); }
});
test('P1-B 관찰 자체가 없음(rows 배열 없음)은 2, 행 기반 G 는 미실행이나 ClearCollision 사후 조건(G0)은 계속 판정된다', () => {
  const none = chg((x) => { delete x.rows; }); assert.strictEqual(none.exit, 2, show(none)); assert.ok(V.has(none, 'G0.clearPost:pass'), show(none));
  const bad = chg((x) => { delete x.rows; x.clearPost.countAfterClear = 4; }); assert.strictEqual(bad.exit, 1, show(bad));
});
test('P1-B clearPost 누락·형 오류는 통과도 실패도 아니다(관찰 누락=2), 값 4 는 1', () => {
  for (const bad of [DEL, null, '0', true, NaN, -1, 1.5, {}]) {
    const r = chg((x) => { if (bad === DEL) delete x.clearPost; else x.clearPost = { countAfterClear: bad }; }); assert.strictEqual(r.exit, 2, `${String(bad)}: ${show(r)}`);
  }
  assert.strictEqual(chg((x) => { x.clearPost = 'ok'; }).exit, 2);
  assert.strictEqual(chg((x) => { x.clearPost.countAfterClear = 4; }).exit, 1);
});
test('P1-B 개수 필드가 없으면 G1 은 미확정(2)이고 구획 회귀 G3 는 독립 사실로 1', () => {
  const a = chg((x) => { delete x.counts; }); assert.strictEqual(a.exit, 2, show(a));
  const b = chg((x) => { delete x.counts; x.rows[5].meshLocalHash = '000000000000000F'; }); assert.strictEqual(b.exit, 1, show(b));
});

// ================= P1-C: 필수 증거·정확 일치 =================
const BAD_COMMON = [DEL, null, 'x', {}, [], NaN];
const FIELD_BAD = {
  count: [...BAD_COMMON, -1, 1.5, true, 0],
  hasCollider: [...BAD_COMMON, 0, 1, 'true'],
  sharedMesh: [...BAD_COMMON, 'maybe', true, 7, ''],
  readable: [...BAD_COMMON, 0, 1, 'true'],
  vertexCount: [...BAD_COMMON, -1, 4.5, true, '4', Infinity],
  indexCount: [...BAD_COMMON, -1, 6.5, true, '6', Infinity],
  meshLocalHash: [...BAD_COMMON, 7, true, 'abc', 'abcdefabcdefabcd', '107E4E6AC285A77'],
  localToWorld: [...BAD_COMMON, [1, 0, 0], 'identity', [1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, NaN]],
  full: [...BAD_COMMON, 0, 1, 'true'],
  low: [...BAD_COMMON, true, false, '0', 1.5, 2 ** 31],
  undergroundArg: [...BAD_COMMON, 0, 1, 'true'],
};
for (const [field, bads] of Object.entries(FIELD_BAD)) {
  test(`P1-C 필수 증거 ${field}: 변경 후 행의 누락·무효 값은 모두 2(0 도 1 도 아님)`, () => {
    for (const bad of bads) {
      const r = chg(setRow(4, field, bad)); assert.strictEqual(r.exit, 2, `${field}=${String(bad)}: ${show(r)}`);
    }
  });
  test(`P1-C 필수 증거 ${field}: 기준선 행의 누락·무효 값은 모두 2(0 도 1 도 아님)`, () => {
    for (const bad of bads) {
      const r = chgBase(setRow(4, field, bad)); assert.strictEqual(r.exit, 2, `기준선 ${field}=${String(bad)}: ${show(r)}`);
    }
  });
}
test('P1-C 정점 수·인덱스 수 변경은 정확 일치 위반 1(G3.vertexCount·G3.indexCount)', () => {
  const v = chg((x) => { x.rows[4].vertexCount = 8; }); assert.strictEqual(v.exit, 1, show(v)); assert.ok(V.has(v, 'G3.vertexCount:fail'));
  const i = chg((x) => { x.rows[4].indexCount = 12; }); assert.strictEqual(i.exit, 1, show(i)); assert.ok(V.has(i, 'G3.indexCount:fail'));
  const same = chg(); assert.strictEqual(same.exit, 0, show(same)); assert.ok(V.has(same, 'G3.vertexCount:pass') && V.has(same, 'G3.indexCount:pass'));
});
test('P1-C 정점 0·인덱스 0 은 비정상 빈 메시 1(필드 존재와 값 유효성은 별개)', () => {
  const r = chg((x) => { x.rows[4].vertexCount = 0; x.rows[4].indexCount = 0; }); assert.strictEqual(r.exit, 1, show(r)); assert.ok(V.has(r, 'G3.emptyMesh:fail'));
});
test('P1-C 명시된 부재(hasCollider=false, sharedMesh="null")와 필드 자체의 누락을 구분한다', () => {
  assert.strictEqual(chg(setRow(2, 'hasCollider', false)).exit, 1, '명시 false → 회귀 1');
  assert.strictEqual(chg(setRow(2, 'hasCollider', DEL)).exit, 2, '필드 누락 → 2');
  assert.strictEqual(chg(setRow(2, 'sharedMesh', 'null')).exit, 1, '명시 null → 회귀 1');
  assert.strictEqual(chg(setRow(2, 'sharedMesh', DEL)).exit, 2, '필드 누락 → 2');
  assert.strictEqual(chg(setRow(2, 'readable', DEL)).exit, 2, 'readable 누락 → 2 (기존 0 이던 결함)');
});
test('P1-C 명시적 미수집 마커는 필드 한정 비교 불가 2, 정상값으로도 회귀로도 읽지 않는다', () => {
  const mk = { status: 'notCollected', reason: '합성' };
  for (const f of ['meshLocalHash', 'localToWorld', 'vertexCount', 'indexCount', 'readable', 'full', 'low', 'undergroundArg']) {
    const r = chg(setRow(3, f, mk)); assert.strictEqual(r.exit, 2, `${f}: ${show(r)}`);
  }
});
test('P1-C 기준선·변경 후 양쪽에서 같은 필드가 같은 방식으로 빠져도 같다고 판정하지 않는다', () => {
  for (const f of Object.keys(FIELD_BAD)) {
    const m = (x) => { x.rows.forEach((r) => { delete r[f]; }); };
    const r = Col.judgeCollisionChanged(P.colRun(m), P.colRun(m)); assert.strictEqual(r.exit, 2, `${f}: ${show(r)}`);
  }
});

// ================= P2-A: 잘못된 입력에서도 구조화된 판정 =================
const GARBAGE = [null, undefined, 0, 1, -1, 1.5, '', 'x', true, false, [], {}, [1], { a: 1 }, 'NaN', { status: 'notCollected' }];
function pathsOf(o, pre = [], out = []) { if (o && typeof o === 'object') for (const k of Object.keys(o)) { out.push([...pre, k]); pathsOf(o[k], [...pre, k], out); } return out; }
function withAt(o, p, v) { const c = JSON.parse(JSON.stringify(o)); let q = c; for (const k of p.slice(0, -1)) q = q[k]; if (v === undefined) delete q[p[p.length - 1]]; else q[p[p.length - 1]] = v; return c; }
const structured = (r, ctx) => { assert.ok(r && typeof r.exit === 'number' && [0, 1, 2, 3].includes(r.exit) && Array.isArray(r.checks), `구조화된 결과 아님: ${ctx}`); noInternalError(r); };
function fuzz(name, base, fn) {
  test(`P2-A ${name}: 모든 중첩 필드를 쓰레기 값으로 바꿔도 예외 없이 구조화된 판정`, () => {
    for (const p of pathsOf(base)) for (const g of GARBAGE) { let r; try { r = fn(withAt(base, p, g)); } catch (e) { assert.fail(`${p.join('.')}=${JSON.stringify(g)}: ${e.message}`); } structured(r, `${p.join('.')}=${JSON.stringify(g)}`); }
  });
}
fuzz('충돌 P0 기준선 실행', P.colRun(), (r) => Col.judgeCollisionBaseline(r, P.reps(3)));
fuzz('충돌 P0 반복 실행', P.colRun(), (r) => Col.judgeCollisionBaseline(P.colRun(), [r, P.colRun(), P.colRun()]));
fuzz('충돌 P1 변경 후', P.colRun(), (r) => Col.judgeCollisionChanged(P.colRun(), r));
fuzz('충돌 P1 기준선', P.colRun(), (r) => Col.judgeCollisionChanged(r, P.colRun()));
fuzz('충돌 P1 반복', P.colRun(), (r) => Col.judgeCollisionChanged(P.colRun(), P.colRun(), { repeats: [r] }));
fuzz('단면', P.cutRun(), (r) => Cut.judgeCutaway(r));
test('P2-A expected.formulaKeys 가 문자열·객체·숫자·null·비문자열 원소여도 예외 없이 2(P0)', () => {
  for (const bad of ['44,109', {}, 7, null, true, [1, 2], [null], ['a', 'a'], [], 'a,b']) {
    const m = (x) => { x.expected.formulaKeys = bad; };
    let r; assert.doesNotThrow(() => { r = p0(m, m); }, `formulaKeys=${JSON.stringify(bad)}`);
    structured(r, 'formulaKeys'); assert.strictEqual(r.exit, 2, `${JSON.stringify(bad)}: ${show(r)}`);
  }
});
test('P2-A 실행 기록 전체·하위 객체가 문자열·배열·null·숫자여도 예외 없음, 독립 검사 보고는 유지', () => {
  for (const bad of [null, undefined, 'run', 7, [], [1], true]) {
    for (const fn of [() => Col.judgeCollisionBaseline(bad, [bad, bad, bad]), () => Col.judgeCollisionBaseline(P.colRun(), bad), () => Col.judgeCollisionChanged(bad, P.colRun()), () => Col.judgeCollisionChanged(P.colRun(), bad), () => Col.judgeCollisionChanged(bad, bad), ]) {
      let r; assert.doesNotThrow(() => { r = fn(); }); structured(r, JSON.stringify(bad)); assert.notStrictEqual(r.exit, 0, `쓰레기 입력이 통과: ${JSON.stringify(bad)}`);
    }
    for (const fn of [() => Col.judgeCollisionChanged(P.colRun(), P.colRun(), { repeats: bad }), () => Col.judgeCollisionChanged(P.colRun(), P.colRun(), bad)]) { let r; assert.doesNotThrow(() => { r = fn(); }); structured(r, `선택 인자 ${JSON.stringify(bad)}`); }   // 선택 인자의 무효 값은 무시된다(정상 입력이므로 0 가능)
  }
  // 기준선의 access·world·clearPost·updateReturned 는 P0 의 B1~B5 사실이며 P1 은 다시 판정하지 않는다(P1 은 기준선의 sha·args·expected·counts·rows 를 입력으로 쓴다)
  const BASE_USED = ['expected', 'args', 'counts', 'collector', 'rows'];
  for (const k of ['expected', 'args', 'counts', 'clearPost', 'world', 'access', 'collector', 'rows']) for (const bad of ['s', 7, [], [null, 3, 'a', {}]]) {
    const m = (x) => { x[k] = bad; }; const a = Col.judgeCollisionChanged(P.colRun(), P.colRun(m)); structured(a, `chg.${k}`); assert.notStrictEqual(a.exit, 0, `chg.${k}=${JSON.stringify(bad)}`);
    const b = Col.judgeCollisionChanged(P.colRun(m), P.colRun()); structured(b, `base.${k}`); if (BASE_USED.includes(k)) assert.notStrictEqual(b.exit, 0, `base.${k}=${JSON.stringify(bad)}`);
    const c = p0(m, m); structured(c, `p0.${k}`); assert.notStrictEqual(c.exit, 0);
  }
});
test('P2-A 행이 null·원시값·배열이어도 그 행만 결함(2)이고 다른 구획의 회귀 1 은 보존', () => {
  for (const bad of [null, 7, 'row', [], undefined]) {
    const only = chg((x) => { x.rows[0] = bad; }); structured(only, 'row'); assert.strictEqual(only.exit, 2, `${JSON.stringify(bad)}: ${show(only)}`);
    const both = chg((x) => { x.rows[0] = bad; x.rows[5].meshLocalHash = '0000000000000010'; }); assert.strictEqual(both.exit, 1, `${JSON.stringify(bad)}: ${show(both)}`);
  }
});
const OBS = () => T.clone(T.REFS.B0);
const OV = () => JSON.parse(fs.readFileSync(path.join(ROOT, 'production/evidence/20261217-094105-T0-r2/captures/overlay/r2b-B0-natural-on-overlay.json'), 'utf8').replace(/^\uFEFF/, ''));
const smallObs = () => { const o = OBS(); o.samples = o.samples.slice(0, 3); o.chunks = o.chunks.slice(0, 2); return o; };
const smallOv = (obs) => { const ov = OV(); const ids = new Set(obs.samples.filter((r) => r.presence === 'present').map((r) => r.id)); ov.projected = ov.projected.filter((p) => ids.has(p.id)); return ov; };
test('P2-A 오버레이·변환기 면·가시성·호출 관찰·검사 A/B 보고기가 쓰레기 입력에서도 예외 없이 구조화된 판정', () => {
  const o = smallObs(), ov = smallOv(o);
  const run = (name, base, fn) => { for (const p of pathsOf(base)) for (const g of GARBAGE) { let r; try { r = fn(withAt(base, p, g)); } catch (e) { assert.fail(`${name} ${p.join('.')}=${JSON.stringify(g)}: ${e.message}`); } if (r && r.checks) structured(r, `${name} ${p.join('.')}`); } };
  const shallow = (x, d) => { const c = JSON.parse(JSON.stringify(x)); return c; };
  run('overlay-obs', o, (x) => O.checkOverlay(x, ov));
  run('overlay-ov', ov, (x) => O.checkOverlay(o, x));
  run('pixelLink', o.capture, (x) => O.checkPixelLink(x));
  run('cv', o, (x) => O.checkConverterFace(x));
  run('visB', o, (x) => VIS.compareVisibility(x, smallObs()));
  run('visC', o, (x) => VIS.compareVisibility(smallObs(), x, { pixelCompare: true, pixelDiffCount: 0 }));
  run('visSchema', o.samples[0].vis, (x) => VIS.checkVisSchema(x));
  run('call', { triggerMet: true, required: ['A'], observed: ['A'], forbidden: ['F'] }, (x) => CALL.judgeCallObservation(x));
  run('reportAB', { a: { status: 'pass' }, b: { status: 'pass' } }, (x) => ({ ...V.finish([]), checks: [], exit: Cut.reportAB(x).exit }));
  void shallow;
});

// ================= P1-5: 단면 판정의 시간·증거 조건 =================
const cut = (mut) => Cut.judgeCutaway(P.cutRun(mut));
test('P1-5 hold.frames=1(요청 유지를 N=60 프레임 관찰하지 않음)은 통과가 아니다 → 2', () => {
  const r = cut((x) => { x.hold.frames = 1; }); assert.strictEqual(r.exit, 2, show(r)); assert.ok(!V.has(r, 'C1.hold:pass'), show(r));
  assert.strictEqual(cut((x) => { x.hold.frames = 59; }).exit, 2);
  assert.strictEqual(cut((x) => { x.hold.frames = 60; }).exit, 0, '정확히 N=60 은 통과');
  assert.strictEqual(cut((x) => { x.hold.frames = 600; }).exit, 0);
  for (const bad of [DEL, null, '60', NaN, 59.5, 0, -60, true, {}]) { const r2 = cut((x) => { if (bad === DEL) delete x.hold.frames; else x.hold.frames = bad; }); assert.strictEqual(r2.exit, 2, `${String(bad)}: ${show(r2)}`); }
});
test('P1-5 reverted 가 관찰됐으면 프레임 수가 짧아도 요청 유지 실패(비교 불가 2)다', () => {
  const r = cut((x) => { x.hold.frames = 3; x.hold.reverted = true; }); assert.strictEqual(r.exit, 2, show(r)); assert.ok(V.has(r, 'C1.hold:incomparable'), show(r));
});
test('P1-5 E=-1·비정수·문자열·NaN·불리언은 정상 발동 입력이 아니다 → 2(E=0 미발동과 구분)', () => {
  for (const bad of [-1, 1.5, '3', NaN, Infinity, true, null, DEL, {}, [3]]) {
    const r = cut((x) => { if (bad === DEL) delete x.trigger.E; else x.trigger.E = bad; }); assert.strictEqual(r.exit, 2, `E=${String(bad)}: ${show(r)}`); assert.ok(!V.has(r, 'C2a.trigger:pass'), show(r));
  }
  assert.ok(V.has(cut((x) => { x.trigger.E = 0; }), 'C2a.trigger:untriggered'));
  assert.strictEqual(cut((x) => { x.trigger.E = 1; }).exit, 0);
});
test('P1-5 불리언 관찰값(reverted·valueChangedBySet·caveChangedAtSet·restore.ok)은 엄격한 boolean 이어야 한다', () => {
  const sets = [['hold', 'reverted'], ['trigger', 'valueChangedBySet'], ['trigger', 'caveChangedAtSet'], ['restore', 'ok']];
  for (const [o, f] of sets) for (const bad of ['false', 'true', 0, 1, DEL, null, {}]) {
    const r = cut((x) => { if (bad === DEL) delete x[o][f]; else x[o][f] = bad; }); assert.strictEqual(r.exit, 2, `${o}.${f}=${String(bad)}: ${show(r)}`);
  }
});
test('P1-5 환경: 문자열 비교·minTicks=0·paused 누락·timeScale 문자열은 정상 환경이 아니다 → 2', () => {
  const cases = [(x) => { x.env.ticksAdvanced = '120'; }, (x) => { x.env.minTicks = '60'; }, (x) => { x.env.minTicks = 0; x.env.ticksAdvanced = 0; }, (x) => { delete x.env.paused; }, (x) => { x.env.paused = 'false'; }, (x) => { x.env.timeScale = '1'; }, (x) => { delete x.env.ticksAdvanced; }, (x) => { x.env.minTicks = NaN; }];
  for (const m of cases) { const r = cut(m); assert.strictEqual(r.exit, 2, show(r)); assert.ok(!V.has(r, 'C1.hold:pass'), show(r)); }
});
test('P1-5 최종 서명 일치 필드는 엄격한 boolean true 일 때만 통과(문자열 "false"·1·누락은 통과 아님)', () => {
  for (const f of ['allStoredEqRecomputed', 'nearMatchesRequested']) for (const bad of ['false', 'yes', 1, DEL, null]) {
    const r = cut((x) => { if (bad === DEL) delete x.final[f]; else x.final[f] = bad; }); assert.strictEqual(r.exit, 2, `${f}=${String(bad)}: ${show(r)}`); assert.ok(!V.has(r, 'C2b.consume:pass'), show(r));
  }
  assert.strictEqual(cut((x) => { delete x.final; }).exit, 2);
  assert.strictEqual(cut((x) => { x.final.nearMatchesRequested = false; }).exit, 1, '엄격한 false 는 여전히 1(K10)');
});
test('P1-5 안정화 시각·상한이 무효이면 소비 판정을 하지 않는다(통과도 소비 누락 1 도 아님) → 2', () => {
  for (const [f, bad] of [['deadlineFrames', DEL], ['deadlineFrames', 0], ['deadlineFrames', -1], ['deadlineFrames', '600'], ['deadlineFrames', NaN], ['settledFrame', -5], ['settledFrame', 1.5], ['settledFrame', '40'], ['settledFrame', 0], ['settledFrame', DEL]]) {
    const r = cut((x) => { if (bad === DEL) delete x[f]; else x[f] = bad; }); assert.strictEqual(r.exit, 2, `${f}=${String(bad)}: ${show(r)}`); assert.ok(!V.has(r, 'C2b.consume:pass') && !V.has(r, 'C2b.consume:fail'), show(r));
  }
});
test('P1-5 표본 보존 최대 차: NaN·음수·문자열·무한대·누락은 회귀 1 이 아니라 2, 양수만 1, 0 만 통과', () => {
  for (const bad of ['abc', NaN, -1, Infinity, DEL, true, {}]) { const r = cut((x) => { if (bad === DEL) delete x.preserved; else x.preserved.maxDiff = bad; }); assert.strictEqual(r.exit, 2, `${String(bad)}: ${show(r)}`); }
  assert.strictEqual(cut((x) => { x.preserved.maxDiff = 0.5; }).exit, 1);
  assert.strictEqual(cut((x) => { x.preserved.maxDiff = 0; }).exit, 0);
});
test('P1-5 tickLiveness 는 열거값만 인정: 오타·불리언은 소비 누락 1 의 근거가 아니다(proven 만 1, 나머지 2)', () => {
  const stuck = (live) => (x) => { x.settledFrame = null; x.trace = P.trace(600, P.stuck); x.env.tickLiveness = live; };
  assert.strictEqual(cut(stuck('proven')).exit, 1, 'proven 만 1');
  for (const bad of ['PROVEN', 'Proven', true, 1, 'yes', undefined, null, 'notProven']) { const r = cut(stuck(bad)); assert.strictEqual(r.exit, 2, `${String(bad)}: ${show(r)}`); assert.ok(!V.has(r, 'C2b.consume:fail'), show(r)); }
});
test('P1-5 tickLiveness=proven 이어도 환경이 비정상이면(Tick 미진행) 소비 누락 1 을 낼 수 없다 → 2', () => {
  const r = cut((x) => { x.settledFrame = null; x.trace = P.trace(600, P.stuck); x.env.ticksAdvanced = 0; }); assert.strictEqual(r.exit, 2, show(r));
});
test('P1-5 소비 누락(1)·시간 초과(2)·미발동(2)의 의존 순서 유지: E=0 은 소비 판정을 미실행으로 남기고, 조건 1 실패는 2·3 미실행', () => {
  const a = cut((x) => { x.trigger.E = 0; x.settledFrame = null; x.trace = P.trace(600, P.stuck); }); assert.strictEqual(a.exit, 2, show(a)); assert.ok(V.has(a, 'C2b~C3:notrun'), show(a));
  const b = cut((x) => { x.hold.frames = 1; x.settledFrame = null; x.trace = P.trace(600, P.stuck); }); assert.strictEqual(b.exit, 2, show(b)); assert.ok(!V.has(b, 'C2b.consume:fail'), show(b));
});

// ================= P1-6: 필수 테스트 미실행의 PASS 오판 =================
const mkOut = (o) => `ℹ tests ${o.tests}\nℹ suites 0\nℹ pass ${o.pass}\nℹ fail ${o.fail || 0}\nℹ cancelled ${o.cancelled || 0}\nℹ skipped ${o.skipped || 0}\nℹ todo ${o.todo || 0}\nℹ duration_ms 10\n`;
test('P1-6 판정 모듈이 존재한다(순수 함수로 분리해 합성 출력으로 점검)', () => { assert.ok(Sel && typeof Sel.evaluateTestFile === 'function' && typeof Sel.runSelftest === 'function'); });
test('P1-6 skipped·todo 가 있으면 개수가 하한 이상이어도 통과가 아니다(필수 테스트 미실행=2)', () => {
  assert.ok(Sel, 'selftest 모듈');
  assert.strictEqual(Sel.evaluateTestFile({ status: 0, stdout: mkOut({ tests: 10, pass: 10 }) }, 10).status, 'pass');
  // 하한 이상을 통과했어도 skipped·todo 가 있으면 미실행 2, 하한 미만(전부 skip 포함)이면 필수 케이스 미통과 1(Judge-TestResult 와 같은 순서)
  for (const [o, min, want] of [[{ tests: 10, pass: 8, skipped: 2 }, 8, 'unverified'], [{ tests: 10, pass: 9, todo: 1 }, 9, 'unverified'], [{ tests: 10, pass: 0, skipped: 10 }, 8, 'fail']]) {
    const r = Sel.evaluateTestFile({ status: 0, stdout: mkOut(o) }, min); assert.strictEqual(r.status, want, JSON.stringify(o)); assert.notStrictEqual(V.codeOf(r.status), 0);
  }
});
test('P1-6 통과 수가 필수 하한 미만이면 실패(총 개수가 하한 이상이어도 skip 으로 채운 경우)', () => {
  assert.ok(Sel);
  assert.strictEqual(Sel.evaluateTestFile({ status: 0, stdout: mkOut({ tests: 12, pass: 9, skipped: 3 }) }, 10).status, 'fail');
  assert.strictEqual(Sel.evaluateTestFile({ status: 0, stdout: mkOut({ tests: 9, pass: 9 }) }, 10).status, 'fail');
});
test('P1-6 total=0·cancelled·요약 해석 불가·수치 불일치·종료 코드 불일치는 각각 통과가 아니다', () => {
  assert.ok(Sel);
  assert.strictEqual(Sel.evaluateTestFile({ status: 0, stdout: mkOut({ tests: 0, pass: 0 }) }, 5).status, 'nosample');
  assert.strictEqual(Sel.evaluateTestFile({ status: 1, stdout: mkOut({ tests: 5, pass: 4, cancelled: 1 }) }, 5).status, 'fail');
  assert.strictEqual(Sel.evaluateTestFile({ status: 0, stdout: mkOut({ tests: 5, pass: 5, cancelled: 1 }) }, 5).status, 'fail');
  assert.strictEqual(Sel.evaluateTestFile({ status: 0, stdout: '출력 형식 변경' }, 5).status, 'unverified');
  assert.strictEqual(Sel.evaluateTestFile({ status: 0, stdout: mkOut({ tests: 5, pass: 7 }) }, 5).status, 'unverified');
  assert.strictEqual(Sel.evaluateTestFile({ status: 1, stdout: mkOut({ tests: 5, pass: 5 }) }, 5).status, 'fail');
  assert.strictEqual(Sel.evaluateTestFile({ status: 0, stdout: mkOut({ tests: 5, pass: 4, fail: 1 }) }, 5).status, 'fail');
  assert.strictEqual(Sel.evaluateTestFile({ status: 0, stdout: mkOut({ tests: 5, pass: 5 }) }, undefined).status, 'unverified', '필수 목록에 없는 파일');
});
test('P1-6 실제 node --test 실행: skip·todo·누락 파일·하한 미달은 통과하지 않고, 정상은 0', () => {
  assert.ok(Sel);
  const NL = String.fromCharCode(10);
  const L = (...a) => a.join(NL) + NL;
  const header = L("'use strict';", "const test = require('node:test');");
  const scenario = (files, required) => {
    const dir = fs.mkdtempSync(path.join(os.tmpdir(), 'a2-sel-'));
    try {
      for (const [name, body] of Object.entries(files)) fs.writeFileSync(path.join(dir, name), header + body);
      const reqPath = path.join(dir, 'required.json'); fs.writeFileSync(reqPath, JSON.stringify({ files: required }));
      return Sel.runSelftest({ dir, requiredPath: reqPath });
    } finally { fs.rmSync(dir, { recursive: true, force: true }); }
  };
  const okBody = L("test('a', () => {});", "test('b', () => {});");
  const ok = scenario({ 'ok.test.js': okBody }, { 'ok.test.js': 2 }); assert.strictEqual(ok.exit, 0, show(ok));
  const allSkipped = scenario({ 'ok.test.js': okBody, 'skipped.test.js': L("test.skip('a', () => {});", "test.skip('b', () => {});") }, { 'ok.test.js': 2, 'skipped.test.js': 2 });
  assert.strictEqual(allSkipped.exit, 1, show(allSkipped)); assert.ok(!V.has(allSkipped, 'selftest.skipped.test.js:pass'), show(allSkipped));
  const someSkipped = scenario({ 'mix.test.js': L("test('a', () => {});", "test('b', () => {});", "test.skip('c', () => {});") }, { 'mix.test.js': 2 });
  assert.strictEqual(someSkipped.exit, 2, show(someSkipped)); assert.ok(V.has(someSkipped, 'selftest.mix.test.js:unverified'), show(someSkipped));
  const todo = scenario({ 'todo.test.js': L("test('a', () => {});", "test.todo('b');") }, { 'todo.test.js': 1 });
  assert.strictEqual(todo.exit, 2, show(todo));
  const notListed = scenario({ 'ok.test.js': okBody, 'extra.test.js': L("test('x', () => {});") }, { 'ok.test.js': 2 });
  assert.strictEqual(notListed.exit, 2, show(notListed));
  const miss = scenario({ 'ok.test.js': okBody }, { 'ok.test.js': 2, 'gone.test.js': 1 }); assert.strictEqual(miss.exit, 1, show(miss));
  const lower = scenario({ 'ok.test.js': okBody }, { 'ok.test.js': 3 }); assert.strictEqual(lower.exit, 1, show(lower));
  const failing = scenario({ 'bad.test.js': L("test('a', () => { throw new Error('x'); });", "test('b', () => {});") }, { 'bad.test.js': 2 }); assert.strictEqual(failing.exit, 1, show(failing));
});
test('P1-6 필수 테스트 목록 파일에 신규 테스트 파일이 등록되어 있다(목록 밖 파일은 통과가 아니다)', () => {
  const req = JSON.parse(read('tools/a2/rules/required-tests.json'));
  const files = fs.readdirSync(path.join(ROOT, 'tools/a2/test')).filter((f) => f.endsWith('.test.js'));
  for (const f of files) assert.ok(req.files[f] > 0, `required-tests.json 에 ${f} 없음`);
});

// ================= P2-1: CLI 와 내부 판정기의 종료 코드 합산 =================
test('P2-1 스위트 합산 함수가 존재하고 내부 판정기(V.finish)와 같은 규칙이다', () => { assert.strictEqual(typeof V.combineSuites, 'function'); });
test('P2-1 0·1·2·3·미실행 조합: 스위트 단위 합산 = 검사 단위 합산(전수 점검)', () => {
  assert.strictEqual(typeof V.combineSuites, 'function');
  const ST = ['pass', 'fail', 'nosample', 'unverified', 'notrun'];
  const suiteOf = (list) => V.finish(list.map((s, i) => V.check(`c${i}`, s)));
  const lists = [];
  for (const a of ST) { lists.push([a]); for (const b of ST) lists.push([a, b]); }
  let n = 0;
  for (const s1 of lists) for (const s2 of lists) for (const s3 of [[], ['notrun'], ['pass'], ['fail', 'notrun']]) {
    const parts = [s1, s2, s3].filter((l) => l.length);
    const flat = V.finish(parts.flat().map((s, i) => V.check(`f${i}`, s)));
    const combined = V.combineSuites(parts.map(suiteOf));
    assert.strictEqual(combined.exit, flat.exit, `${JSON.stringify(parts)}: 스위트 합산 ${combined.exit} ≠ 검사 합산 ${flat.exit}`); n++;
  }
  assert.ok(n > 1000);
});
test('P2-1 우선순위·전체 미실행: [0,미실행]=0, [2,미실행]=2, [1,3,미실행]=1, [3,0,미실행]=3, 전부 미실행=2, 빈 목록=2', () => {
  assert.strictEqual(typeof V.combineSuites, 'function');
  const mk = (...s) => V.finish(s.map((x, i) => V.check(`k${i}`, x)));
  const c = (...suites) => V.combineSuites(suites).exit;
  assert.strictEqual(c(mk('pass'), mk('notrun')), 0);
  assert.strictEqual(c(mk('unverified'), mk('notrun')), 2);
  assert.strictEqual(c(mk('fail'), mk('nosample'), mk('notrun')), 1);
  assert.strictEqual(c(mk('nosample'), mk('pass'), mk('notrun')), 3);
  assert.strictEqual(c(mk('notrun'), mk('notrun')), 2);
  assert.strictEqual(c(), 2);
});
const RUNJS = path.join(ROOT, 'tools/a2/run.js');
const cli = (...a) => cp.spawnSync(process.execPath, [RUNJS, ...a], { encoding: 'utf8' });
test('P2-1 CLI 실제 실행: 미실행 스위트는 집계에서 제외, 전부 미실행이면 2, 우선순위 1>3>2>0', () => {
  const code = (...a) => cli(...a).status;
  assert.strictEqual(code('fx-pass,fx-notrun'), 0, '통과 + 미실행 = 0');
  assert.strictEqual(code('fx-notrun'), 2, '전부 미실행 = 2');
  assert.strictEqual(code('fx-notrun,fx-notrun'), 2);
  assert.strictEqual(code('fx-fail,fx-notrun'), 1);
  assert.strictEqual(code('fx-nosample,fx-notrun,fx-pass'), 3);
  assert.strictEqual(code('fx-incomparable,fx-notrun'), 2);
  assert.strictEqual(code('fx-fail,fx-nosample,fx-incomparable,fx-pass'), 1);
  assert.strictEqual(code('fx-nosample,fx-incomparable'), 3);
  assert.strictEqual(code('fx-pass'), 0);
});
test('P2-1 --skip-dotnet 는 필수 해시 교차 검증을 건너뛴 것이므로 통과로 세지 않는다(2)', () => {
  const r = cli('hash,fx-pass', '--skip-dotnet'); assert.strictEqual(r.status, 2, r.stdout);
});

// ================= P2-2: px·py 및 양방향 연결 =================
const obsB0 = () => OBS();
const ovB0 = () => OV();
const reasonOf = (r, id) => (r.checks.find((c) => c.id === id) || {}).reason;
test('P2-2 기준: 실제 B0 오버레이는 통과(0)', () => { assert.strictEqual(O.checkOverlay(obsB0(), ovB0()).exit, 0); });
test('P2-2 오버레이 항목의 px·py 누락·무효는 픽셀 환산을 통과시키지 않는다 → 2', () => {
  for (const f of ['px', 'py']) for (const bad of [DEL, null, '640', NaN, Infinity, {}, [], { status: 'notCollected' }, true]) {
    const ov = ovB0(); if (bad === DEL) delete ov.projected[3][f]; else ov.projected[3][f] = bad;
    const r = O.checkOverlay(obsB0(), ov); assert.strictEqual(r.exit, 2, `${f}=${String(bad)}: ${show(r)}`); assert.ok(V.has(r, 'OV2.pixel:unverified'), show(r));
  }
});
test('P2-2 관찰 쪽 viewport 누락·미측정 → 픽셀 환산 불가 2(조용히 건너뛰지 않는다)', () => {
  for (const bad of [DEL, null, { status: 'notMeasured' }, { status: 'notCollected' }, [0.5, 0.5], 'x']) {
    const o = obsB0(); const row = o.samples.find((r) => r.presence === 'present' && r.vis && r.vis.viewport); if (bad === DEL) delete row.vis.viewport; else row.vis.viewport = bad;
    const r = O.checkOverlay(o, ovB0()); assert.strictEqual(r.exit, 2, `${JSON.stringify(bad)}: ${show(r)}`);
  }
  const o2 = obsB0(); const row2 = o2.samples.find((r) => r.presence === 'present'); delete row2.vis;
  assert.strictEqual(O.checkOverlay(o2, ovB0()).exit, 2, 'vis 전체 누락');
});
test('P2-2 양쪽 누락(관찰 viewport 도 오버레이 px·py 도 없음)은 통과가 아니다 → 2', () => {
  const o = obsB0(), ov = ovB0(); const row = o.samples.find((r) => r.id === ov.projected[3].id && r.presence === 'present'); delete row.vis.viewport; delete ov.projected[3].px; delete ov.projected[3].py;
  assert.strictEqual(O.checkOverlay(o, ov).exit, 2);
});
test('P2-2 연결 대칭: 관찰에만 있는 present(오버레이 부족)·오버레이에만 있는 항목(초과)·중복·알 수 없는 면은 각각 2', () => {
  const miss = ovB0(); miss.projected.splice(2, 1); assert.strictEqual(O.checkOverlay(obsB0(), miss).exit, 2);
  const extra = ovB0(); extra.projected.push({ id: 'ghost', px: 1, py: 1 }); assert.strictEqual(O.checkOverlay(obsB0(), extra).exit, 2);
  const dup = ovB0(); dup.projected.push({ ...dup.projected[0] }); assert.strictEqual(O.checkOverlay(obsB0(), dup).exit, 2);
  const face = ovB0(); face.projected[0].faceId = '9,9,9'; assert.strictEqual(O.checkOverlay(obsB0(), face).exit, 2);
  const wrongPx = ovB0(); wrongPx.projected[0].px += 50; assert.strictEqual(O.checkOverlay(obsB0(), wrongPx).exit, 2);
});
test('P2-2 관찰 쪽 같은 (면,ID) present 중복은 연결 모호성 2(오버레이 항목 하나로 통과하지 않는다)', () => {
  const o = obsB0(); const p = o.samples.find((r) => r.presence === 'present'); o.samples.push(JSON.parse(JSON.stringify(p)));
  assert.strictEqual(O.checkOverlay(o, ovB0()).exit, 2);
});
test('P2-2 오버레이 항목·배열 자체가 형식에 맞지 않으면 2(예외 없음)', () => {
  for (const bad of [null, 'x', 7, [], { id: 'feet' }]) { const ov = ovB0(); ov.projected[1] = bad; const r = O.checkOverlay(obsB0(), ov); assert.strictEqual(r.exit, 2, show(r)); }
  for (const bad of [null, undefined, 'x', {}]) { const ov = ovB0(); ov.projected = bad; assert.strictEqual(O.checkOverlay(obsB0(), ov).exit, 2); }
  const o = obsB0(); o.samples = null; assert.strictEqual(O.checkOverlay(o, ovB0()).exit, 2);
  assert.strictEqual(O.checkOverlay(null, ovB0()).exit, 2); assert.strictEqual(O.checkOverlay(obsB0(), null).exit, 2);
});
test('P2-2 해상도 필드 누락·무효도 통과가 아니다(width·height)', () => {
  for (const f of ['width', 'height']) for (const bad of [DEL, null, '1280', NaN, 0, -1]) { const ov = ovB0(); if (bad === DEL) delete ov[f]; else ov[f] = bad; assert.strictEqual(O.checkOverlay(obsB0(), ov).exit, 2, `${f}=${String(bad)}`); }
  void reasonOf;
});

// ================= P2-3: 정상 +Y 입력 =================
const FACES = [['-X', [-1, 0, 0], 0], ['+X', [1, 0, 0], 1], ['-Y', [0, -1, 0], 2], ['+Y', [0, 1, 0], 3], ['-Z', [0, 0, -1], 4], ['+Z', [0, 0, 1], 5]];
const asFace = (normal, index, viewUp) => {
  const o = OBS(); const id = normal.join(',');
  o.face.normal = normal; o.face.index = index; o.face.viewUp = viewUp || [0, 1, 0];
  o.scope = { mode: 'single', observedFaces: [id], activeFace: id };
  o.samples.forEach((r) => { r.faceId = id; }); o.chunks.forEach((r) => { r.faceId = id; });
  return o;
};
test('P2-3 FaceSlots 번호 규칙 대조: 0 -X, 1 +X, 2 -Y, 3 +Y, 4 -Z, 5 +Z (면 번호 = 축*2 + 부호)', () => {
  const src = read('Assets/Game/Runtime/World/FaceSlots.cs');
  assert.ok(src.includes('0 -X, 1 +X, 2 -Y, 3 +Y, 4 -Z, 5 +Z'), '게임 소스의 면 번호 표');
  for (const [, n, i] of FACES) { const axis = Math.floor(i / 2), sign = i % 2 === 1 ? 1 : -1; const e = [0, 0, 0]; e[axis] = sign; assert.deepStrictEqual(n, e); }
});
test('P2-3 6개 면 모두에서 정상 면 표기는 변환기 면 검사를 통과한다(+Y 포함, viewUp 은 모든 면에서 (0,1,0))', () => {
  for (const [name, n, i] of FACES) {
    const o = asFace(n, i); const r = O.checkConverterFace(o); assert.strictEqual(r.exit, 0, `${name}: ${show(r)}`);
    const v = S.validateObservation(o, { chunkSpec: 'T0' }); assert.ok(v.ok, `${name}: ${JSON.stringify(v.defects).slice(0, 200)}`);
  }
});
test('P2-3 +Y 의 viewUp 표기 변형(실수 잡음·-0·정규화되지 않은 크기)도 정상 면을 거부하지 않는다', () => {
  for (const vu of [[0, 1.0000001192092896, 1.1920928955078125e-7], [-0, 1, 0], [0, 0.9999999, -0], [1e-9, 1, 1e-9]]) {
    const r = O.checkConverterFace(asFace([0, 1, 0], 3, vu)); assert.strictEqual(r.exit, 0, `${JSON.stringify(vu)}: ${show(r)}`);
  }
});
test('P2-3 비정상 표현은 구분된다: +Y 법선인데 면 번호가 +Y 가 아님(복사)=1, 번호와 법선 불일치=1 또는 2, 형식 오류=2', () => {
  assert.strictEqual(O.checkConverterFace(asFace([0, 1, 0], 4)).exit, 1, 'viewUp 복사(번호는 -Z 그대로)');
  assert.strictEqual(O.checkConverterFace(asFace([0, 1, 0], 2)).exit, 1, '+Y 법선에 -Y 번호');
  assert.notStrictEqual(O.checkConverterFace(asFace([0, 0, -1], 3)).exit, 0, '-Z 법선에 +Y 번호');
  const o = asFace([0, 1, 0], 3); o.scope.activeFace = '0,0,1'; assert.strictEqual(O.checkConverterFace(o).exit, 2, '활성 면과 법선 불일치');
  const o2 = asFace([0, 1, 0], 3); o2.scope.activeFace = '+0,+1,+0'; assert.notStrictEqual(O.checkConverterFace(o2).exit, 0, '식별자 문자열 표기 오류');
  const o3 = asFace([0, 2, 0], 3); assert.notStrictEqual(O.checkConverterFace(o3).exit, 0, '정규화되지 않은 법선');
});
test('P2-3 기존 계약 유지: T0 면(-Z, 번호 4)과 viewUp 복사(B0 에서 법선만 +Y 로 바꿈)는 그대로(0 / 1)', () => {
  assert.strictEqual(O.checkConverterFace(T.REFS.B0).exit, 0);
  const bad = T.clone(T.REFS.B0); bad.face.normal = [0, 1, 0]; bad.scope.activeFace = '0,1,0'; bad.scope.observedFaces = ['0,1,0'];
  assert.strictEqual(O.checkConverterFace(bad).exit, 1);
});

// ================= P3-1: 문서·경로 문자 깨짐 =================
const DOCS = ['docs/architecture.md', 'docs/harness/verification.md', 'docs/harness/setup-new-machine.md', 'docs/harness/a2-checks.md', 'production/state.md', 'production/architecture-v2-progress.md', 'outputs/cube-architecture-v2/CUBE-architecture-v2.md', 'AGENTS.md', 'CLAUDE.md'];
test('P3-1 문서에 이스케이프로 깨진 경로(백슬래시 소실)와 제어 문자가 없다', () => {
  const bad = [];
  for (const rel of DOCS) {
    const t = read(rel);
    if (/[\u0000-\u0008\u000b\u000c\u000e-\u001f]/.test(t)) bad.push(`${rel}: 제어 문자`);
    if (/\r(?!\n)/.test(t)) bad.push(`${rel}: 단독 CR`);
    for (const m of t.matchAll(/tools(check|a2|verify|preview|fixtures|lib)[A-Za-z0-9.\-]*/g)) bad.push(`${rel}: ${m[0]}`);
  }
  assert.deepStrictEqual(bad, []);
});
test('P3-1 문서가 가리키는 tools 경로의 실제 파일이 존재한다(verification.md·a2-checks.md)', () => {
  const missing = [];
  for (const rel of ['docs/harness/verification.md', 'docs/harness/a2-checks.md', 'docs/harness/setup-new-machine.md', 'docs/architecture.md']) {
    for (const m of read(rel).matchAll(/tools[\\/](?:[A-Za-z0-9._-]+[\\/])*[A-Za-z0-9._-]+\.(?:ps1|json|js|txt)/g)) {
      const p = path.join(ROOT, m[0].split('\\').join('/')); if (!fs.existsSync(p)) missing.push(`${rel}: ${m[0]}`);
    }
  }
  assert.deepStrictEqual(missing, []);
});
test('P3-1 tools 아래 모든 .ps1 이 UTF-8 BOM 으로 저장되어 있다', () => {
  const bad = [];
  const walk = (d) => { for (const e of fs.readdirSync(d, { withFileTypes: true })) { const f = path.join(d, e.name); if (e.isDirectory()) { if (e.name !== 'node_modules' && e.name !== 'bin' && e.name !== 'obj') walk(f); } else if (e.name.endsWith('.ps1')) { const b = fs.readFileSync(f); if (!(b[0] === 0xef && b[1] === 0xbb && b[2] === 0xbf)) bad.push(f); } } };
  walk(path.join(ROOT, 'tools'));
  assert.deepStrictEqual(bad, []);
});

// ================= 추가 자체 검증: 여러 결함 동시 발생 시 우선순위·독립성(전수 조합) =================
test('교차 검증: 수집기 전체 결함(C)·확인된 게임 회귀(G3)·구획 증거 결함(C8)의 모든 조합 → C 있으면 2(G 미실행), 아니면 회귀 있으면 1, 아니면 증거 결함 2, 없으면 0', () => {
  const COL = [null, (x) => { x.collector.sha = 'sha-OTHER'; }, (x) => { x.access = { ok: false, errors: ['x'] }; }, (x) => { x.updateReturned = false; }];
  const REG = [(x) => { x.rows[5].meshLocalHash = '0000000000000021'; }, (x) => { x.rows[6].vertexCount = 8; }, (x) => { x.rows[7].hasCollider = false; }, (x) => { x.rows[8].low = P.CAVE_LOW_OTHER; }];
  const EVD = [(x) => { delete x.rows[0].readable; }, (x) => { delete x.rows[1].meshLocalHash; }, (x) => { x.rows[2].localToWorld = { status: 'notCollected' }; }, (x) => { delete x.rows[3].faceId; }];
  let n = 0;
  COL.forEach((col, ci) => { for (let rm = 0; rm < 16; rm++) for (let em = 0; em < 16; em++) {
    const mut = (x) => { if (col) col(x); REG.forEach((m, i) => { if (rm & (1 << i)) m(x); }); EVD.forEach((m, i) => { if (em & (1 << i)) m(x); }); };
    const want = col ? 2 : rm ? 1 : em ? 2 : 0;
    const r = chg(mut); assert.strictEqual(r.exit, want, `col=${ci} reg=${rm} evd=${em}: ${show(r)}`);
    if (col) assert.ok(V.has(r, 'G.*:notrun')); else assert.ok(!V.has(r, 'G.*:notrun'));
    n++;
  } });
  assert.strictEqual(n, 1024);
});
test('교차 검증: 기준선 쪽 증거 결함도 같은 규칙(그 구획만 2, 다른 구획의 회귀 1 보존)', () => {
  const BASE = [(x) => { delete x.rows[0].readable; }, (x) => { delete x.rows[1].meshLocalHash; }, (x) => { x.rows[2].low = true; }, (x) => { delete x.rows[3].faceId; }];
  for (let bm = 1; bm < 16; bm++) {
    const bmut = (x) => { BASE.forEach((m, i) => { if (bm & (1 << i)) m(x); }); };
    const only = Col.judgeCollisionChanged(P.colRun(bmut), P.colRun()); assert.strictEqual(only.exit, 2, `base=${bm}: ${show(only)}`); assert.ok(!V.has(only, 'G.*:notrun'));
    const reg = Col.judgeCollisionChanged(P.colRun(bmut), P.colRun((x) => { x.rows[6].vertexCount = 8; })); assert.strictEqual(reg.exit, 1, `base=${bm}+회귀: ${show(reg)}`);
  }
});
test('교차 검증: 기준선 표본 0(3)과 ClearCollision 위반(1)·개수 필드 누락(2)이 겹치면 1>3>2 로 합산', () => {
  const empty = { rows: [] };
  const a = Col.judgeCollisionChanged(P.colRun((x) => Object.assign(x, empty)), P.colRun((x) => { x.clearPost.countAfterClear = 4; })); assert.strictEqual(a.exit, 1, show(a));
  const b = Col.judgeCollisionChanged(P.colRun((x) => Object.assign(x, empty)), P.colRun((x) => { delete x.counts; })); assert.strictEqual(b.exit, 3, show(b));
  const c = Col.judgeCollisionChanged(P.colRun((x) => Object.assign(x, empty)), P.colRun()); assert.strictEqual(c.exit, 3, show(c));
});
test('교차 검증: 단면 판정 — 선행 조건 결함은 후속을 미실행으로 남기고, 복원 실패가 앞선 1 을 덮지 않으며, 모든 입력 변형에서 종료 코드는 0~3', () => {
  const r = cut((x) => { x.hold.frames = 1; x.restore.ok = false; }); assert.strictEqual(r.exit, 2, show(r)); assert.ok(V.has(r, 'C2~C3:notrun') && V.has(r, 'R.restore:incomparable'), show(r));
  const q = cut((x) => { x.preserved.maxDiff = 0.5; x.restore.ok = false; x.hold.frames = 600; }); assert.strictEqual(q.exit, 1, show(q));
  const w = cut((x) => { x.final.nearMatchesRequested = false; x.preserved.maxDiff = 'abc'; }); assert.strictEqual(w.exit, 1, '소비 실패 1 이면 보존(C3)은 미실행이고 1 유지: ' + show(w));
});
