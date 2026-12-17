// A2 r1 외부 독립 검토(P1-1~P1-4) 반례의 자동화. 기대값은 정본 §5.3.1·§5.7.1~§5.7.3·§3.4.1 에서 정했고 구현 결과에 맞춰 바꾸지 않는다.
// 각 반례는 수정 전 구현에서 실패(FAIL)해야 하고 수정 뒤 통과해야 한다(증거: production/evidence/*A2-r1-*).
'use strict';
const test = require('node:test');
const assert = require('node:assert');
const V = require('../lib/verdict.js');
const X = require('../lib/compare.js');
const S = require('../lib/schema.js');
const Col = require('../lib/collision.js');
const T = require('./helpers/cases.js');
const P = require('./helpers/physical.js');

const show = (r) => r.checks.map((c) => `${c.id}:${c.status}${c.n != null ? `(${c.n})` : ''}`).join(' ');
const samples = (b, c, o) => X.compareObservations(b, c, { spec: 'samples', ...o });
const t0 = (b, c, o) => X.compareObservations(b, c, { spec: 'chunksT0', ...o });
const nw = (b, c, o) => X.compareObservations(b, c, { spec: 'chunksNew', ...o });
const B0 = () => T.clone(T.REFS.B0);
const SYN = () => T.SYN();
const sharp = (r, id) => assert.ok(V.has(r, id), `${id} 기대: ${show(r)}`);

// ================= P1-1 vhash double 정밀도 =================
const bumpVh = (o, d) => { o.chunks[0].f.vhash += d; return o; };
test('P1-1 실제 반례: vhash 3143680.875 → 3143680.8750001 은 double 로 다르다(float32 로는 같음)', () => {
  const a = 3143680.875, b = 3143680.8750001;
  assert.notStrictEqual(a, b); assert.strictEqual(Math.fround(a), Math.fround(b));
  const base = B0(), chg = B0(); base.chunks[0].f.vhash = a; chg.chunks[0].f.vhash = b;
  const r = t0(base, chg);
  assert.strictEqual(r.exit, 1, show(r)); sharp(r, 'S7.values.mismatch:fail');
});
test('P1-1 T0 비교(새 필드 없음): 다른 double 이 같은 float32 가 되는 vhash 도 불일치 1', () => {
  const base = B0(), chg = bumpVh(B0(), 1e-7);
  assert.strictEqual(Math.fround(base.chunks[0].f.vhash), Math.fround(chg.chunks[0].f.vhash));
  assert.notStrictEqual(base.chunks[0].f.vhash, chg.chunks[0].f.vhash);
  assert.strictEqual(t0(base, chg).exit, 1);
});
test('P1-1 신규 청크: 메시 동등 4요소가 같고 vhash 만 다르면 미검증 2(작은 double 차이 포함)', () => {
  for (const d of [1e-7, 1, 0.25]) {
    const r = nw(SYN(), bumpVh(SYN(), d));
    assert.strictEqual(r.exit, 2, `d=${d}: ${show(r)}`); sharp(r, 'S7.vhashContradiction:unverified');
    assert.ok(!V.has(r, 'S7.values.mismatch:fail'), show(r));
  }
});
test('P1-1 신규 청크: 4요소 중 하나라도 다르면 vhash 모순이 아니라 그 필드의 불일치 1', () => {
  const chg = bumpVh(SYN(), 1e-7); chg.chunks[0].f.fullHash = 'AAAAAAAAAAAAAAAA';
  const r = nw(SYN(), chg); assert.strictEqual(r.exit, 1, show(r)); assert.ok(!V.has(r, 'S7.vhashContradiction:unverified'));
});
test('P1-1 같은 double 의 다른 문자열 표현(3.160064875E6 = 3160064.875)은 같다', () => {
  const base = B0(); base.chunks[0].f.vhash = 3160064.875;
  const chg = B0(); chg.chunks[0].f.vhash = JSON.parse('{"v":3.160064875E6}').v;
  assert.strictEqual(t0(base, chg).exit, 0);
  assert.strictEqual(nw(SYN(), (() => { const o = SYN(); o.chunks[0].f.vhash = JSON.parse('{"v":316006487.5E-2}').v; return o; })()).exit, 0);
});
test('P1-1 float32 필드의 정규화는 유지: float32 로 같은 값·음수 0 은 같다(좌표), 다르면 1', () => {
  const mk = (u) => { const o = B0(); o.samples = o.samples.filter((r) => r.id === 'c0_0'); o.samples[0].f['logic.u'] = u; return o; };
  assert.strictEqual(samples(mk(0.1), mk(Math.fround(0.1))).exit, 0);
  assert.strictEqual(samples(mk(0), mk(-0)).exit, 0);
  assert.strictEqual(samples(mk(0.1), mk(Math.fround(0.1) + 0.001)).exit, 1);
});
test('P1-1 NORM 자료형 보존: f32 는 float32, f64 는 double 값 그대로', () => {
  const N = require('../lib/num.js');
  assert.strictEqual(N.NORM.f64(3143680.8750001).v, 3143680.8750001);
  assert.strictEqual(N.NORM.f32(3143680.8750001).v, Math.fround(3143680.8750001));
  assert.strictEqual(N.NORM.f64(-0).v, 0);
});

// ================= P1-2 청크 서명·준비 상태 =================
const ck = (o, i = 0) => o.chunks[i];
test('P1-2 정상 안정화 청크는 0, 서명 검사가 실제로 실행된다', () => {
  const r = t0(B0(), B0()); assert.strictEqual(r.exit, 0, show(r)); sharp(r, 'G6.sig.chg:pass'); sharp(r, 'G2.ready.chg:pass');
});
test('P1-2 안정화 후 recomputedSig 만 변경 → 1', () => {
  const chg = B0(); ck(chg).sig.recomputedSig = ck(chg).sig.storedSig + 4;
  const r = t0(B0(), chg); assert.strictEqual(r.exit, 1, show(r)); sharp(r, 'G6.sig.chg:fail');
});
test('P1-2 안정화 후 storedSig 만 변경 → 1', () => {
  const chg = B0(); ck(chg).sig.storedSig += 4;
  const r = t0(B0(), chg); assert.strictEqual(r.exit, 1, show(r)); sharp(r, 'G6.sig.chg:fail');
});
test('P1-2 안정화 후 음수 서명(stored=recomputed=-1, 파생도 -1) → 1', () => {
  const chg = B0(); Object.assign(ck(chg).sig, { storedSig: -1, recomputedSig: -1, near: -1, passage: -1 });
  const r = t0(B0(), chg); assert.strictEqual(r.exit, 1, show(r)); sharp(r, 'G6.sig.chg:fail');
});
test('P1-2 ready.settled=false → 비교 불가 2(서명·메시 값 비교는 실행하지 않는다)', () => {
  const chg = B0(); chg.ready.settled = false; chg.ready.jobActive = true;
  const r = t0(B0(), chg); assert.strictEqual(r.exit, 2, show(r)); sharp(r, 'G2.ready.chg:incomparable');
  const chg2 = B0(); chg2.ready.settled = false; chg2.ready.pendingList = 3; ck(chg2).f.fullHash = 'AAAAAAAAAAAAAAAA';
  const r2 = t0(B0(), chg2); assert.strictEqual(r2.exit, 2, `안정화 전 메시 차이는 1 이 아니다: ${show(r2)}`);
});
test('P1-2 준비 상태 필드 누락(ready 전체·settled 키) → 2, 임의 값으로 채우지 않는다', () => {
  const a = B0(); delete a.ready; const ra = t0(B0(), a); assert.strictEqual(ra.exit, 2, show(ra)); sharp(ra, 'G2.ready.chg:incomparable');
  const b = B0(); delete b.ready.settled; const rb = t0(B0(), b); assert.strictEqual(rb.exit, 2, show(rb));
  const c = B0(); c.ready.settled = { status: 'notCollected', reason: 'r1' }; assert.strictEqual(t0(B0(), c).exit, 2);
});
test('P1-2 settled=true 이나 구성 필드가 정체(jobActive=true) → 모순: 변경 후 2', () => {
  const chg = B0(); chg.ready.jobActive = true;
  const r = t0(B0(), chg); assert.strictEqual(r.exit, 2, show(r));
});
test('P1-2 near/passage 파생값 불일치 → 입력 결함 2', () => {
  const chg = B0(); ck(chg).sig.near = (ck(chg).sig.near + 1) & 3;
  const r = t0(B0(), chg); assert.strictEqual(r.exit, 2, show(r)); sharp(r, 'G6.sigDerived.chg:unverified');
  const chg2 = B0(); ck(chg2).sig.passage += 1;
  assert.strictEqual(t0(B0(), chg2).exit, 2);
});
test('P1-2 기준선 쪽 서명 결함은 변경 후 회귀(1)가 아니라 비교 불가 2', () => {
  const base = B0(); ck(base).sig.recomputedSig = ck(base).sig.storedSig + 4;
  const r = t0(base, B0()); assert.strictEqual(r.exit, 2, show(r)); sharp(r, 'G6.sig.base:incomparable'); assert.ok(!V.has(r, 'G6.sig.chg:fail'));
  const base2 = B0(); base2.ready.settled = false; base2.ready.jobActive = true;
  const r2 = t0(base2, B0()); assert.strictEqual(r2.exit, 2, show(r2)); sharp(r2, 'G2.ready.base:incomparable');
});
test('P1-2 r1 형 기준선(recomputedSig 미수집·ready 미수집)은 임의 값으로 채우지 않고 2', () => {
  const base = B0(); ck(base).sig.recomputedSig = { status: 'notCollected', reason: 'r1' };
  for (const k of ['jobActive', 'pendingList', 'signatureMinus1', 'streamRemaining', 'caveChanged', 'settled']) base.ready[k] = { status: 'notCollected', reason: 'r1' };
  const r = t0(base, B0()); assert.strictEqual(r.exit, 2, show(r));
});
test('P1-2 안정화 미완료와 독립 실패(청크 소실·필드 NaN)가 동시에 있어도 독립 실패 1 은 보존', () => {
  const chg = B0(); chg.ready.settled = false; chg.ready.jobActive = true; chg.chunks.pop();
  const r = t0(B0(), chg); assert.strictEqual(r.exit, 1, show(r)); sharp(r, 'S5.lost:fail'); sharp(r, 'G2.ready.chg:incomparable');
  const chg2 = B0(); chg2.ready.settled = false; chg2.ready.jobActive = true; ck(chg2).f.vhash = 'NaN';
  const r2 = t0(B0(), chg2); assert.strictEqual(r2.exit, 1, show(r2)); sharp(r2, 'S2.chg.nonFinite:fail');
});
test('P1-2 samples 비교에는 청크 준비 상태 검사를 적용하지 않는다(범위 보존)', () => {
  const chg = B0(); chg.ready.settled = false; chg.ready.jobActive = true;
  assert.strictEqual(samples(B0(), chg).exit, 0);
});

// ================= P1-3 필수 관찰 정보 누락·독립 실패 =================
const ONE = (o) => { o.samples = o.samples.filter((r) => r.id === 'c0_0' || r.id === 'feet'); return o; };
const sc = (mut) => { const o = ONE(B0()); if (mut) mut(o); return o; };
test('P1-3 변경 후 face 전체 누락 → 2', () => {
  const r = samples(sc(), sc((o) => { delete o.face; })); assert.strictEqual(r.exit, 2, show(r));
});
test('P1-3 변경 후 scope 전체 누락 → 예외 없이 2', () => {
  let r; assert.doesNotThrow(() => { r = samples(sc(), sc((o) => { delete o.scope; })); });
  assert.strictEqual(r.exit, 2, show(r));
});
test('P1-3 기준선의 face·scope 누락도 예외 없이 2', () => {
  for (const key of ['face', 'scope']) {
    let r; assert.doesNotThrow(() => { r = samples(sc((o) => { delete o[key]; }), sc()); }, key);
    assert.strictEqual(r.exit, 2, `${key}: ${show(r)}`);
  }
});
test('P1-3 samples 배열 자체 누락 → 2(수집기 스키마 위반), samples:[] 는 정상 수집된 빈 배열 → 소실 1', () => {
  const miss = samples(sc(), sc((o) => { delete o.samples; })); assert.strictEqual(miss.exit, 2, show(miss)); assert.ok(!V.has(miss, 'S5.lost:fail'), show(miss));
  const empty = samples(sc(), sc((o) => { o.samples = []; })); assert.strictEqual(empty.exit, 1, show(empty)); sharp(empty, 'S5.lost:fail');
  const bothEmpty = samples(sc((o) => { o.samples = []; }), sc((o) => { o.samples = []; })); assert.strictEqual(bothEmpty.exit, 3, show(bothEmpty));
  const baseMiss = samples(sc((o) => { delete o.samples; }), sc()); assert.strictEqual(baseMiss.exit, 2, show(baseMiss));
});
test('P1-3 chunks 배열 자체 누락 → 2, chunks:[] 는 소실 1', () => {
  const miss = t0(B0(), (() => { const o = B0(); delete o.chunks; return o; })()); assert.strictEqual(miss.exit, 2, show(miss));
  const empty = t0(B0(), (() => { const o = B0(); o.chunks = []; return o; })()); assert.strictEqual(empty.exit, 1, show(empty));
});
test('P1-3 noFloor 행의 logic.u·logic.v 누락 → 2, 자료형 오류 → 2, NaN → 1', () => {
  const nf = (mut) => sc((o) => { T.apply(o, [{ op: 'presence', id: 'c0_0', to: 'noFloor', reason: 'column' }]); if (mut) mut(o); });
  for (const name of ['logic.u', 'logic.v']) {
    const r = samples(nf(), nf((o) => { delete o.samples.find((x) => x.id === 'c0_0').f[name]; })); assert.strictEqual(r.exit, 2, `${name}: ${show(r)}`); sharp(r, 'S2.chg.fieldMissing:unverified');
    const t = samples(nf(), nf((o) => { o.samples.find((x) => x.id === 'c0_0').f[name] = 'abc'; })); assert.strictEqual(t.exit, 2, `${name} 형: ${show(t)}`);
    const n = samples(nf(), nf((o) => { o.samples.find((x) => x.id === 'c0_0').f[name] = 'NaN'; })); assert.strictEqual(n.exit, 1, `${name} NaN: ${show(n)}`);
  }
  assert.strictEqual(samples(nf(), nf()).exit, 0);
});
test('P1-3 noFloor 행 기준선의 logic.u 누락은 그 키 한정 비교 불가 2', () => {
  const nf = (mut) => sc((o) => { T.apply(o, [{ op: 'presence', id: 'c0_0', to: 'noFloor', reason: 'column' }]); if (mut) mut(o); });
  const r = samples(nf((o) => { delete o.samples.find((x) => x.id === 'c0_0').f['logic.u']; }), nf()); assert.strictEqual(r.exit, 2, show(r)); sharp(r, 'S2.base.fieldMissing:incomparable');
});
test('P1-3 좌표 배열에 null 과 "NaN" 이 함께 있으면 비유한 값 1(한 형태만 보고하고 멈추지 않는다)', () => {
  for (const arr of [[null, 'NaN', 0], ['NaN', null, 0], [null, 0, 'Infinity']]) {
    const r = samples(sc(), sc((o) => { o.samples.find((x) => x.id === 'c0_0').f['coords.display'] = arr; }));
    assert.strictEqual(r.exit, 1, `${JSON.stringify(arr)}: ${show(r)}`); sharp(r, 'S2.chg.nonFinite:fail'); sharp(r, 'S2.chg.schema:unverified');
  }
  const only = samples(sc(), sc((o) => { o.samples.find((x) => x.id === 'c0_0').f['coords.display'] = [null, 0, 0]; })); assert.strictEqual(only.exit, 2, show(only));
});
test('P1-3 face 하위 필드(normal·index·source) 누락·오류 → 변경 후 2', () => {
  const bad = [
    (o) => { delete o.face.normal; }, (o) => { o.face.normal = [0, 0]; }, (o) => { o.face.normal = [0, 'a', -1]; },
    (o) => { delete o.face.index; }, (o) => { o.face.index = 9; }, (o) => { o.face.index = 1.5; },
    (o) => { delete o.face.source; }, (o) => { o.face.source = 'guess'; }, (o) => { o.face.evidence = []; },
  ];
  bad.forEach((m, i) => { const r = samples(sc(), sc(m)); assert.strictEqual(r.exit, 2, `#${i}: ${show(r)}`); });
});
test('P1-3 face.normal 과 scope.activeFace 가 다르면 구조 모순 2', () => {
  const r = samples(sc(), sc((o) => { o.face.normal = [0, 0, 1]; })); assert.strictEqual(r.exit, 2, show(r));
});
test('P1-3 scope 관계: activeFace 가 observedFaces 밖·single 인데 면 2개·multi 인데 1개·빈 목록·중복 → 2', () => {
  const bad = [
    (o) => { o.scope.activeFace = '1,0,0'; },
    (o) => { o.scope.observedFaces = [T.FA, T.FB]; },
    (o) => { o.scope.mode = 'multi'; },
    (o) => { o.scope.observedFaces = []; },
    (o) => { o.scope.mode = 'multi'; o.scope.observedFaces = [T.FA, T.FA]; },
    (o) => { o.scope.mode = 'both'; },
  ];
  bad.forEach((m, i) => { let r; assert.doesNotThrow(() => { r = samples(sc(), sc(m)); }); assert.strictEqual(r.exit, 2, `#${i}: ${show(r)}`); });
});
test('P1-3 행별 faceId 와 observedFaces 관계: 면 없는 행·범위 밖 면 행 → 2(소유 면 미확정)', () => {
  const noFace = samples(sc(), sc((o) => { delete o.samples.find((x) => x.id === 'c0_0').faceId; })); assert.strictEqual(noFace.exit, 2, show(noFace));
  const outside = samples(sc(), sc((o) => { o.samples.find((x) => x.id === 'c0_0').faceId = '5,5,5'; })); assert.strictEqual(outside.exit, 2, show(outside));
});
test('P1-3 multi 관찰 범위: 변경 후 면이 한 개 줄면 그 면 행은 범위 밖(소실 아님)으로 2, 같은 범위의 행 소실은 1', () => {
  const m = (ref) => T.build(T.multi(ref));
  const fewer = m('B0'); fewer.scope = { mode: 'single', observedFaces: [T.FA], activeFace: T.FA }; fewer.samples = fewer.samples.filter((r) => r.faceId === T.FA);
  const r = samples(m('B0'), fewer); assert.strictEqual(r.exit, 2, show(r)); assert.ok(!V.has(r, 'S5.lost:fail'));
  const lost = m('B0'); lost.samples = lost.samples.filter((r2) => !(r2.faceId === T.FB && r2.id === 'c0_0'));
  assert.strictEqual(samples(m('B0'), lost).exit, 1);
});
test('P1-3 표본 id·청크 key 누락·잘못된 자료형 → 예외 없이 2(그 행만 무효)', () => {
  for (const bad of [undefined, null, 5, '', {}]) {
    let r; assert.doesNotThrow(() => { r = samples(sc(), sc((o) => { const x = o.samples.find((s) => s.id === 'c0_0'); if (bad === undefined) delete x.id; else x.id = bad; })); });
    assert.ok(r.exit === 2 || r.exit === 1, `id=${JSON.stringify(bad)}: ${show(r)}`);
    assert.ok(r.checks.some((c) => /idInvalid/.test(c.id)), `id 결함 보고: ${show(r)}`);
  }
  const rr = t0(B0(), (() => { const o = B0(); delete o.chunks[3].id; return o; })()); assert.ok(rr.exit >= 1, show(rr)); assert.ok(rr.checks.some((c) => /idInvalid/.test(c.id)), show(rr));
  let r3; assert.doesNotThrow(() => { r3 = samples(sc(), sc((o) => { o.samples.push(null); o.samples.push(7); })); });
  assert.ok(r3.exit >= 1, show(r3));
});
test('P1-3 독립 실패 보존: face 누락(2) + 다른 행 NaN(1) + 행 소실(1) 동시 → 1, 모두 보고', () => {
  const chg = sc((o) => { delete o.face; o.samples.find((x) => x.id === 'c0_0').f['coords.display'] = ['NaN', 0, 0]; o.samples = o.samples.filter((x) => x.id !== 'feet'); });
  const r = samples(sc(), chg); assert.strictEqual(r.exit, 1, show(r)); sharp(r, 'S2.chg.nonFinite:fail'); sharp(r, 'S5.lost:fail');
  assert.ok(r.checks.some((c) => /face/.test(c.id) && c.status === 'unverified'), `face 결함 보고: ${show(r)}`);
});
test('P1-3 scope 누락 + 독립 NaN → 1(스키마 실패가 독립 검사를 가리지 않는다)', () => {
  const chg = sc((o) => { delete o.scope; o.samples.find((x) => x.id === 'c0_0').f['coords.display'] = ['NaN', 0, 0]; });
  const r = samples(sc(), chg); assert.strictEqual(r.exit, 1, show(r));
});
test('P1-3 validateObservation 과 compareObservations 의 유효성 기준 일치: 위 변이는 둘 다 결함으로 본다', () => {
  const muts = [
    (o) => { delete o.face; }, (o) => { delete o.scope; }, (o) => { delete o.samples; }, (o) => { o.face.index = 9; },
    (o) => { o.face.normal = [0, 0, 1]; }, (o) => { o.scope.activeFace = '1,0,0'; }, (o) => { o.scope.mode = 'multi'; },
    (o) => { delete o.samples[0].id; }, (o) => { o.samples[0].f['coords.display'] = [null, 'NaN', 0]; },
  ];
  muts.forEach((m, i) => {
    const o = ONE(B0()); m(o);
    let v; assert.doesNotThrow(() => { v = S.validateObservation(o, { chunkSpec: 'T0' }); }, `#${i} validate`);
    assert.strictEqual(v.ok, false, `#${i} validateObservation 이 결함을 놓침`);
    const r = samples(sc(), o); assert.notStrictEqual(r.exit, 0, `#${i} compareObservations 가 0: ${show(r)}`);
  });
});

// ================= P1-4 충돌 기준선 필수 증거 =================
const p0 = (mut, reps) => Col.judgeCollisionBaseline(P.colRun(mut), reps || P.reps(3));
// 외부 재현은 모든 회차가 같은 결함을 가진 경우다(해시가 서로 같아 결정성만으로는 못 잡는다)
const p0all = (mut) => Col.judgeCollisionBaseline(P.colRun(mut), [P.colRun(mut), P.colRun(mut), P.colRun(mut)]);
const bothRows = (mut) => ({ run: P.colRun(mut), reps: P.reps(3) });
test('P1-4 정상 기준선은 여전히 0(필수 증거 포함)', () => { const r = p0(); assert.strictEqual(r.exit, 0, show(r)); });
test('P1-4 P0 meshLocalHash 누락(한 행·전 행) → 2', () => {
  for (const mut of [(r) => { delete r.rows[2].meshLocalHash; }, (r) => { r.rows.forEach((x) => { delete x.meshLocalHash; }); }, (r) => { r.rows[2].meshLocalHash = 'xyz'; }, (r) => { r.rows[2].meshLocalHash = '107e4e6ac285a77b'; }]) {
    const r = p0all(mut); assert.strictEqual(r.exit, 2, show(r));
  }
});
test('P1-4 P0 localToWorld 누락·길이·비유한·형 오류 → 2', () => {
  for (const mut of [(r) => { delete r.rows[1].localToWorld; }, (r) => { r.rows[1].localToWorld = r.rows[1].localToWorld.slice(1); }, (r) => { r.rows[1].localToWorld[3] = 'NaN'; }, (r) => { r.rows[1].localToWorld[3] = null; }, (r) => { r.rows[1].localToWorld[3] = 1e39; }, (r) => { r.rows[1].localToWorld = 'x'; }]) {
    const r = p0all(mut); assert.strictEqual(r.exit, 2, show(r));
  }
});
test('P1-4 P0 동일 복합 키 행 추가 → 2(개수를 맞춰도)', () => {
  const r = p0all((x) => { x.rows.push(JSON.parse(JSON.stringify(x.rows[0]))); }); assert.strictEqual(r.exit, 2, show(r));
  const r2 = p0all((x) => { x.rows.push(JSON.parse(JSON.stringify(x.rows[0]))); x.counts = { chunkCount: 10, buildsDelta: 10, registryCount: 10 }; }); assert.strictEqual(r2.exit, 2, show(r2));
});
test('P1-4 P0 수집기 식별 정보·SHA 누락·무효 → 2(승인 불가)', () => {
  for (const mut of [(r) => { delete r.collector.sha; }, (r) => { delete r.collector; }, (r) => { r.collector.sha = ''; }, (r) => { r.collector.sha = 7; }]) {
    const r = p0all(mut); assert.strictEqual(r.exit, 2, show(r));
  }
});
test('P1-4 P0 예상 키·관찰 키·빌드 수가 모두 0 → 2(0=0=0 을 통과로 보지 않는다)', () => {
  const r = p0all((x) => { x.expected.formulaKeys = []; x.rows = []; x.counts = { chunkCount: 0, buildsDelta: 0, registryCount: 0 }; }, P.reps(3, (x) => { x.expected.formulaKeys = []; x.rows = []; x.counts = { chunkCount: 0, buildsDelta: 0, registryCount: 0 }; }));
  assert.strictEqual(r.exit, 2, show(r));
  const none = (x) => { delete x.expected.formulaKeys; x.rows = []; x.counts = { chunkCount: 0, buildsDelta: 0, registryCount: 0 }; };
  assert.strictEqual(Col.judgeCollisionBaseline(P.colRun(none), [P.colRun(none), P.colRun(none), P.colRun(none)]).exit, 2);
});
test('P1-4 P0 full·low·undergroundArg 필수, 정점·인덱스 수 유효성 → 2', () => {
  for (const f of ['full', 'low', 'undergroundArg']) { const r = p0all((x) => { delete x.rows[3][f]; }); assert.strictEqual(r.exit, 2, `${f}: ${show(r)}`); }
  for (const mut of [(x) => { x.rows[0].vertexCount = 1.5; }, (x) => { x.rows[0].indexCount = -3; }, (x) => { delete x.rows[0].vertexCount; }, (x) => { x.rows[0].indexCount = '6'; }]) { const r = p0all(mut); assert.strictEqual(r.exit, 2, show(r)); }
});
test('P1-4 P0 모든 반복 기록이 같은 필수 증거를 빠뜨려도(해시 동일) 결정성 통과가 아니다', () => {
  const miss = (x) => { x.rows.forEach((r) => { delete r.meshLocalHash; }); };
  const r = Col.judgeCollisionBaseline(P.colRun(miss), [P.colRun(miss), P.colRun(miss), P.colRun(miss)]);
  assert.strictEqual(r.exit, 2, show(r)); assert.ok(!V.has(r, 'B8.determinism:pass'), show(r));
});
test('P1-4 P0 반복 한 회의 증거 누락은 그 회차에만 기록되고 2', () => {
  const r = p0(null, P.reps(3, (x) => { delete x.rows[0].localToWorld; })); assert.strictEqual(r.exit, 2, show(r));
  assert.ok(V.has(r, 'B8.repeat[2]:unverified') && V.has(r, 'B8.repeat[0]:pass'), show(r));
});
test('P1-4 P1 양쪽 모두 meshLocalHash·localToWorld 가 없으면 동일로 판정하지 않는다 → 2', () => {
  const miss = (x) => { x.rows.forEach((r) => { delete r.meshLocalHash; delete r.localToWorld; }); };
  const r = Col.judgeCollisionChanged(P.colRun(miss), P.colRun(miss)); assert.strictEqual(r.exit, 2, show(r));
  const onlyHash = (x) => { x.rows.forEach((r) => { delete r.meshLocalHash; }); };
  assert.strictEqual(Col.judgeCollisionChanged(P.colRun(onlyHash), P.colRun(onlyHash)).exit, 2);
  const onlyL2w = (x) => { x.rows.forEach((r) => { delete r.localToWorld; }); };
  assert.strictEqual(Col.judgeCollisionChanged(P.colRun(onlyL2w), P.colRun(onlyL2w)).exit, 2);
});
test('P1-4 P1 G7 필수 필드가 양쪽에서 모두 없으면 동일로 판정하지 않는다 → 2', () => {
  for (const f of ['full', 'low', 'undergroundArg']) {
    const miss = (x) => { x.rows.forEach((r) => { delete r[f]; }); };
    const r = Col.judgeCollisionChanged(P.colRun(miss), P.colRun(miss)); assert.strictEqual(r.exit, 2, `${f}: ${show(r)}`);
  }
});
test('P1-4 P1 변경 후 쪽만 증거 누락 → 수집기 계약 위반 2, 기준선만 누락 → 2', () => {
  const miss = (x) => { delete x.rows[2].meshLocalHash; };
  // r2(P1-B)로 보고 방식 갱신: 구획 한정 증거 누락은 G 전체를 미실행으로 만들지 않고 그 구획·필드만 비교 불가로 보고한다(종료 코드 2 는 그대로).
  const a = Col.judgeCollisionChanged(P.colRun(), P.colRun(miss)); assert.strictEqual(a.exit, 2, show(a)); sharp(a, 'C8.rowEvidence:unverified');
  const b = Col.judgeCollisionChanged(P.colRun(miss), P.colRun()); assert.strictEqual(b.exit, 2, show(b));
});
test('P1-4 P1 수집기 SHA 양쪽 누락·한쪽 누락 → 2(undefined==undefined 를 같다고 하지 않는다)', () => {
  const noSha = (x) => { delete x.collector.sha; };
  const both = Col.judgeCollisionChanged(P.colRun(noSha), P.colRun(noSha)); assert.strictEqual(both.exit, 2, show(both));
  assert.strictEqual(Col.judgeCollisionChanged(P.colRun(), P.colRun(noSha)).exit, 2);
  assert.strictEqual(Col.judgeCollisionChanged(P.colRun(noSha), P.colRun()).exit, 2);
});
test('P1-4 P1 변경 후 동일 복합 키 행 추가 → 원인 미확정 2(그 키 한정), 다른 키의 회귀 1 은 보존', () => {
  const dup = (x) => { x.rows.push(JSON.parse(JSON.stringify(x.rows[0]))); };
  const r = Col.judgeCollisionChanged(P.colRun(), P.colRun(dup)); assert.strictEqual(r.exit, 2, show(r));
  const r2 = Col.judgeCollisionChanged(P.colRun(), P.colRun((x) => { dup(x); x.rows[2].meshLocalHash = '0000000000000009'; })); assert.strictEqual(r2.exit, 1, show(r2));
});
test('P1-4 P1 기준선에 동일 복합 키 행이 있으면 기준선 무효 2', () => {
  const dup = (x) => { x.rows.push(JSON.parse(JSON.stringify(x.rows[0]))); };
  assert.strictEqual(Col.judgeCollisionChanged(P.colRun(dup), P.colRun()).exit, 2);
});
