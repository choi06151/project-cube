// A2-28 판정 독립성·선행 조건, HO-01~HO-06 및 필수 추가 반례. 기대값은 a2-handoff.md 와 정본 §5.3.1·§5.1.2 에서 정했다.
'use strict';
const test = require('node:test');
const assert = require('node:assert');
const V = require('../lib/verdict.js');
const X = require('../lib/compare.js');
const T = require('./helpers/cases.js');

const iso = (mut, id = 'c0_0') => { const o = T.clone(T.REFS.B0); o.samples = o.samples.filter((r) => r.id === id); if (mut) T.apply(o, mut); return o; };
const cmp = (b, c, opts) => X.compareObservations(b, c, { spec: 'samples', ...opts });
const show = (r) => r.checks.map((c) => `${c.id}:${c.status}${c.n != null ? `(${c.n})` : ''}`).join(' ');

test('HO-01 유일한 표본의 필수 좌표 필드 누락 → 2(가짜 3 금지)', () => {
  const r = cmp(iso(), iso([{ op: 'delField', id: 'c0_0', name: 'coords.display' }]));
  assert.strictEqual(r.exit, 2, show(r));
  assert.ok(V.has(r, 'S2.chg.fieldMissing:unverified'));
  assert.ok(!V.has(r, 'S6.target:nosample'));
  assert.ok(V.has(r, 'S6.target:incomparable'));
});

test('HO-02 같은 행의 필드 누락 + 다른 필드 NaN → 1, 두 결함 모두 보고(순서 무관)', () => {
  for (const [miss, nan] of [['coords.display', 'coords.canonical'], ['coords.canonical', 'coords.display']]) {
    const chg = iso([{ op: 'delField', id: 'c0_0', name: miss }, { op: 'setField', id: 'c0_0', name: nan, value: ['NaN', 0, 0] }]);
    const r = cmp(iso(), chg);
    assert.strictEqual(r.exit, 1, `${miss}/${nan}: ${show(r)}`);
    assert.ok(V.has(r, 'S2.chg.fieldMissing:unverified') && V.has(r, 'S2.chg.nonFinite:fail'), show(r));
  }
});

test('HO-03 NaN 단독(두 형태) → 1', () => {
  assert.strictEqual(cmp(iso(), iso([{ op: 'setField', id: 'c0_0', name: 'coords.display', value: ['NaN', 0, 0] }])).exit, 1);
  assert.strictEqual(cmp(iso(), iso([{ op: 'setField', id: 'c0_0', name: 'coords.canonical', value: [0, 'Infinity', 0] }])).exit, 1);
});

test('HO-04 한 쪽에 결함 종류 3개 이상(누락·NaN·스키마 위반·noFloor+좌표) 동시 → 독립 보고, 종료 코드는 우선순위 합', () => {
  const chg = T.clone(T.REFS.C0);
  T.apply(chg, [
    { op: 'delField', id: 'feet', name: 'coords.display' },
    { op: 'setField', id: 'feet', name: 'coords.canonical', value: [0, 'NaN', 0] },
    { op: 'setField', id: 'feet', name: 'logic.h', value: 1.5 },
    { op: 'setFields', id: 'cave0_2', fields: { 'coords.display': [1, 2, 3] } },
  ]);
  const r = cmp(T.REFS.C0, chg);
  assert.strictEqual(r.exit, 1, show(r));
  for (const id of ['S2.chg.fieldMissing:unverified', 'S2.chg.nonFinite:fail', 'S2.chg.schema:unverified', 'S2.chg.noFloorHasCoords:unverified']) assert.ok(V.has(r, id), `${id} 보고 누락: ${show(r)}`);
});

test('HO-05 비교 대상 0건 원인 6종 → 3/2/2/2/2/3, 선행 실패(1)가 있으면 S6 미실행', () => {
  const only = (state, reason) => ({ op: 'presence', id: 'c0_0', to: state, reason });
  const colcol = cmp(iso([only('noFloor', 'column')]), iso([only('noFloor', 'column')]));
  assert.strictEqual(colcol.exit, 3, show(colcol));                                            // (a) 전부 column noFloor
  assert.strictEqual(cmp(iso([only('notCollected')]), iso([only('notCollected')])).exit, 2);   // (b) notCollected
  for (const rs of ['mapAbsent', 'mapIncomplete', 'unknown']) assert.strictEqual(cmp(iso([only('noFloor', rs)]), iso([only('noFloor', rs)])).exit, 2, rs); // (c)
  assert.strictEqual(cmp(iso(), iso([{ op: 'delField', id: 'c0_0', name: 'logic.h' }])).exit, 2);                                                       // (d) 자체 결함 행
  assert.strictEqual(cmp(iso(), iso([{ op: 'face', id: 'c0_0', faceId: null }])).exit, 2);                                                              // (e) 소유 면 미확정
  assert.strictEqual(cmp(iso(), iso([{ op: 'face', id: 'c0_0', faceId: '1,0,0' }])).exit, 2);                                                          // (e) 잘못된 소유 면
  assert.strictEqual(cmp(iso([{ op: 'dropAll' }]), iso()).exit, 3);                                                                                     // (f) 기준선 0개
  const failed = cmp(iso([only('noFloor', 'column')]), iso([only('noFloor', 'column'), { op: 'dup', id: 'c0_0' }])); // 선행 실패 1
  assert.strictEqual(failed.exit, 1); assert.ok(V.has(failed, 'S6.target:notrun'), show(failed)); assert.ok(!V.has(failed, 'S6.target:nosample'));
});

test('HO-06 스키마 버전 불일치·status=ok 인데 complete=false: 기준선=전체 무효 2(변경 후 자체 유효성은 계속), 변경 후=미검증 2', () => {
  const badSchema = (o) => { o.schema = 'observation/2'; return o; };
  const incomplete = (o) => { o.collection = { status: 'ok', complete: false, errors: [] }; return o; };
  for (const mk of [badSchema, incomplete]) {
    const b = cmp(mk(T.clone(T.REFS.B0)), T.clone(T.REFS.B0));
    assert.strictEqual(b.exit, 2, `기준선 ${show(b)}`); assert.ok(V.has(b, 'S1.base:unverified'));
    const c = cmp(T.clone(T.REFS.B0), mk(T.clone(T.REFS.B0)));
    assert.strictEqual(c.exit, 2, `변경 후 ${show(c)}`); assert.ok(V.has(c, 'S1.chg:unverified'));
  }
  // 기준선 쪽이 무효여도 변경 후 자체 유효성(중복)은 계속 실행되어 1
  const dup = T.clone(T.REFS.B0); T.apply(dup, [{ op: 'dup', id: 'c0_0' }]);
  const r = cmp(badSchema(T.clone(T.REFS.B0)), dup);
  assert.strictEqual(r.exit, 1, show(r)); assert.ok(V.has(r, 'S2.chg.dup:fail'));
});

test('필수 반례: 기준선 0개와 변경 후 중복 동시 → 1(조기 종료 없음)', () => {
  const dup = T.clone(T.REFS.B0); T.apply(dup, [{ op: 'dup', id: 'c0_0' }]);
  const r = cmp(T.apply(T.clone(T.REFS.B0), [{ op: 'dropAll' }]), dup);
  assert.strictEqual(r.exit, 1, show(r)); assert.ok(V.has(r, 'S2.chg.dup:fail') && V.has(r, 'S4.expected:nosample'));
});

test('필수 반례: 기준선 결함(그 키만 2)과 다른 정상 키의 회귀 동시 → 1, 기준선 결함은 그 키 한정', () => {
  const base = T.clone(T.REFS.B0); T.apply(base, [{ op: 'dup', id: 'feet' }]);          // 기준선의 feet 중복 → feet 키만 무효
  const chg = T.clone(T.REFS.B0); T.apply(chg, [{ op: 'setField', id: 'c0_0', name: 'coords.canonical', value: [9, 9, 9] }]); // 다른 정상 키 회귀
  const r = cmp(base, chg);
  assert.strictEqual(r.exit, 1, show(r));
  assert.ok(V.has(r, 'S2.base.dup:incomparable') && V.has(r, 'S7.values.mismatch:fail'));
  const only = cmp(base, T.clone(T.REFS.B0)); assert.strictEqual(only.exit, 2, '회귀가 없으면 기준선 결함은 2'); 
});

test('독립 실패 보존: 소실(1) + 필드 누락(2) + NaN(1) + notCollected(2) + 값 변경(1) 동시 → 1, 각각 보고(I7)', () => {
  const chg = T.clone(T.REFS.B0);
  T.apply(chg, [{ op: 'drop', ids: ['cave0_0'] }, { op: 'delField', id: 'c0_0', name: 'coords.display' }, { op: 'setField', id: 'c4_0', name: 'coords.display', value: ['NaN', 0, 0] }, { op: 'presence', id: 'c-4_0', to: 'notCollected' }, { op: 'setField', id: 'feet', name: 'coords.canonical', value: [1, 1, 1] }]);
  const r = cmp(T.REFS.B0, chg);
  assert.strictEqual(r.exit, 1);
  for (const id of ['S5.lost:fail', 'S2.chg.fieldMissing:unverified', 'S2.chg.nonFinite:fail', 'S5.presence.notCollected:incomparable', 'S7.values.mismatch:fail']) assert.ok(V.has(r, id), `${id}: ${show(r)}`);
});

test('A2-9 허용 오차를 자동으로 넓히지 않는다: float32 로 다른 값은 불일치', () => {
  const chg = T.clone(T.REFS.B0); T.apply(chg, [{ op: 'setField', id: 'feet', name: 'coords.display', value: T.REFS.B0.samples[0].f['coords.display'].map((x) => x + 1e-3) }]);
  assert.strictEqual(cmp(T.REFS.B0, chg).exit, 1);
  // float32 로 같은 값(문자 표기만 다른 r1/r2 직렬화)은 일치
  const same = T.clone(T.REFS.B0); same.samples[0].f['coords.display'] = T.REFS.B0.samples[0].f['coords.display'].map((x) => Number(Math.fround(x).toPrecision(17)));
  assert.strictEqual(cmp(T.REFS.B0, same).exit, 0);
});

test('좌표 필드 3상태(값/명시 마커/조용한 누락): 마커·누락 모두 그 필드만 2, 값 다름은 1, 값=값만 0(F 10행의 의미)', () => {
  const mk = { op: 'markField', id: 'c0_0', name: 'coords.display' };
  assert.strictEqual(cmp(iso([mk]), iso()).exit, 2);
  assert.strictEqual(cmp(iso(), iso([mk])).exit, 2);
  assert.strictEqual(cmp(iso([mk]), iso([mk])).exit, 2);
  assert.strictEqual(cmp(iso(), iso()).exit, 0);
});
