// A2-E(A2-29) 숫자 직렬화·해시 고정 입력 테스트. 해시 기대값은 A1 증거의 기준 구현+독립 C# 교차검증(49/49)에서 온 것이며
// 신규 구현의 출력으로 만들지 않았다(fixtures/a1/hash-expected-a1-js.json, MANIFEST.sha256 로 무변경 확인).
'use strict';
const test = require('node:test');
const assert = require('node:assert');
const fs = require('node:fs');
const path = require('node:path');
const N = require('../lib/num.js');
const H = require('../lib/hash.js');

const FX = JSON.parse(fs.readFileSync(path.join(__dirname, '../fixtures/a1/hash-fixtures.json'), 'utf8'));
const EXP = JSON.parse(fs.readFileSync(path.join(__dirname, '../fixtures/a1/hash-expected-a1-js.json'), 'utf8'));

test('fullHash: 고정 입력 5건이 기대값과 일치(직접 비교)', () => {
  assert.strictEqual(Object.keys(EXP.fullHash).length, 5);
  for (const [k, m] of Object.entries(FX.meshes)) assert.strictEqual(H.fullHashBits(m), EXP.fullHash[k], k);
});
test('vhash: 고정 입력 3건(double 값 비교)', () => {
  assert.strictEqual(Object.keys(EXP.vhash).length, 3);
  for (const [k, v] of Object.entries(FX.vhash)) assert.strictEqual(H.vhashBits(v), EXP.vhash[k], k);
});
test('meshLocalHash: 고정 입력 3건(UInt32 인덱스 0 확장 포함)', () => {
  for (const [k, m] of Object.entries(FX.meshLocal)) assert.strictEqual(H.meshLocalHashBits(m), EXP.meshLocalHash[k], k);
});
test('subMeshRangesHash: 고정 입력 4건(음수 baseVertex 부호 확장 포함)', () => {
  for (const [k, d] of Object.entries(FX.subMesh)) assert.strictEqual(H.subMeshRangesHash(d), EXP.subMeshRangesHash[k], k);
});
test('숫자 정규화 20건: float32 비트·정수 판정이 기대값과 일치', () => {
  assert.strictEqual(FX.nums.length, 20);
  FX.nums.forEach((text, i) => {
    const e = EXP.nums[i], val = JSON.parse(text);
    assert.strictEqual(e.text, text);
    const f = N.normF32(val), n = N.normInt(val);
    assert.strictEqual(f.k === 'ok' ? f.v : f.k, e.f32, `f32 ${text}`);
    assert.strictEqual(n.k === 'ok' ? n.v : n.k, e.int, `int ${text}`);
    if (f.k === 'ok') assert.strictEqual(H.bits(f.v), e.f32bits === undefined ? H.bits(f.v) : e.f32bits === null ? H.bits(f.v) : e.f32bits, `bits ${text}`);
  });
});

// ---- 계약 의미 검사 14건(정본 §5.7.2·§5.7.3에서 손으로 도출) ----
test('의미 1: vhash 는 정점 순서를 보지 않는다(가중 합)', () => assert.strictEqual(EXP.vhash.exactA, EXP.vhash.exactB));
test('의미 2: fullHash 는 정점 순서를 본다', () => assert.notStrictEqual(H.fullHashBits(FX.meshes.H1), H.fullHashBits(FX.meshes.H1_vertex_order_swapped)));
test('의미 3: -0 과 +0 은 값 비교 같고 해시 비트는 다르다', () => {
  assert.strictEqual(N.normF32(-0).v, 0);
  assert.ok(Object.is(N.normF32(-0).v, 0));
  assert.notStrictEqual(H.fullHashBits(FX.meshes.H1), H.fullHashBits(FX.meshes.H1_negzero_to_poszero));
});
test('의미 4: 법선·UV 가 없는 메시도 16자리 대문자 16진 해시', () => assert.match(H.fullHashBits(FX.meshes.H1_no_normals_no_uv), /^[0-9A-F]{16}$/));
test('의미 5: meshLocalHash 인덱스는 UInt32 0 확장(큰 값이 달라진다)', () => {
  const big = FX.meshLocal.C1_index_big, small = FX.meshLocal.C1;
  assert.notStrictEqual(H.meshLocalHashBits(big), H.meshLocalHashBits(small));
  // 부호 확장했다면 4294967295 는 -1 로 섞인다: 계약과 다른 결과여야 한다
  assert.notStrictEqual(H.meshLocalHashBits(big, { signExtendIndices: true }), H.meshLocalHashBits(big));
});
test('의미 6: 서브메시 순서가 다르면 해시가 다르다', () => assert.notStrictEqual(H.subMeshRangesHash(FX.subMesh.S1), H.subMeshRangesHash(FX.subMesh.S1_swapped)));
test('의미 7: baseVertex 부호가 반영된다', () => assert.notStrictEqual(H.subMeshRangesHash(FX.subMesh.S1), H.subMeshRangesHash(FX.subMesh.S1_negBase)));
test('의미 8: 1·1.0·1E0·1e0·10e-1 은 같은 float32', () => {
  const bits = new Set(['1', '1.0', '1E0', '1e0', '10e-1'].map((t) => H.bits(N.normF32(JSON.parse(t)).v)));
  assert.strictEqual(bits.size, 1);
});
test('의미 9: r1 "1.00000012" 와 r2 "1.0000001192092896" 은 같은 float32', () => {
  assert.strictEqual(N.normF32(JSON.parse('1.00000012')).v, N.normF32(JSON.parse('1.0000001192092896')).v);
});
test('의미 10: float32 범위를 넘는 유한 double(1e39)은 범위 위반이며 비유한 값이 아니다', () => {
  assert.strictEqual(N.normF32(1e39).k, 'range');
  assert.strictEqual(N.normF32('NaN').k, 'nonFinite');
  assert.strictEqual(N.normF32('-Infinity').k, 'nonFinite');
});
test('의미 11: 정수 필드는 1.5 거부·int32 밖 거부·1.0 은 1', () => {
  assert.strictEqual(N.normInt(1.5).k, 'type');
  assert.strictEqual(N.normInt(2147483648).k, 'range');
  assert.strictEqual(N.normInt(-2147483649).k, 'range');
  assert.deepStrictEqual(N.normInt(1.0), { k: 'ok', v: 1 });
});
test('의미 12: 표준 FNV-1a64("a") = AF63DC4C8601EC8C (구현 점검)', () => assert.strictEqual(H.fnvStd([0x61]), 'AF63DC4C8601EC8C'));
test('의미 13: 계약의 시작값은 표준과 달라 같은 입력에서 값이 다르다', () => {
  assert.strictEqual(H.OFFSET, 1469598103934665603n);
  assert.notStrictEqual(H.OFFSET, H.STD_OFFSET);
  assert.notStrictEqual(H.hex(H.mix(H.OFFSET, 0x61n)), H.hex(H.mix(H.STD_OFFSET, 0x61n)));
});
test('의미 14: double 기원 값(vhash)은 float32 로 줄이지 않는다', () => {
  assert.strictEqual(N.normF64(0.1).v, 0.1);
  assert.notStrictEqual(N.normF32(0.1).v, 0.1);
});

// ---- 필드 3상태(값/명시 마커/조용한 누락)와 형 검사 ----
test('마커·누락·형 오류를 구분한다', () => {
  assert.strictEqual(N.normF32({ status: 'notCollected', reason: 'x' }).k, 'marker');
  assert.strictEqual(N.normF32({ status: 'notMeasured', reason: 'x' }).k, 'notMeasured');
  assert.strictEqual(N.normF32(undefined).k, 'missing');
  assert.strictEqual(N.normF32('abc').k, 'type');
  assert.strictEqual(N.normF32(true).k, 'type');
  assert.strictEqual(N.normF32(null).k, 'type');
  assert.strictEqual(N.normHex16('d4516b102ceb59ff').k, 'type', '해시는 대문자 16자리만');
  assert.strictEqual(N.NORM.f32x3([1, 2]).k, 'type');
  assert.strictEqual(N.NORM.f32x3([1, 2, 'NaN']).k, 'nonFinite');
  assert.deepStrictEqual(N.NORM.f32x3([1, 2, 3]), { k: 'ok', v: [1, 2, 3] });
});
test('센티널 -1 은 값이 아니다: geomOccluders 정규화는 notMeasured 마커만 허용', () => {
  assert.strictEqual(N.normOccluders(-1).k, 'sentinel');
  assert.strictEqual(N.normOccluders({ status: 'notMeasured', reason: 'x' }).k, 'notMeasured');
  assert.strictEqual(N.normOccluders(0).k, 'ok');
  assert.strictEqual(N.normOccluders(2.5).k, 'type');
});
test('localToWorld 행렬 전개 순서: 행 우선 m00,m01,m02,m03,m10,…,m33', () => {
  const m = { m00: 1, m01: 2, m02: 3, m03: 4, m10: 5, m11: 6, m12: 7, m13: 8, m20: 9, m21: 10, m22: 11, m23: 12, m30: 13, m31: 14, m32: 15, m33: 16 };
  assert.deepStrictEqual(H.flattenRowMajor(m), [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16]);
  // 열 우선으로 읽으면 [1,5,9,13,...] 이 된다: 이동 성분은 m03,m13,m23 이 마지막 열(인덱스 3,7,11)
  const t = { m00: 1, m01: 0, m02: 0, m03: 7, m10: 0, m11: 1, m12: 0, m13: 8, m20: 0, m21: 0, m22: 1, m23: 9, m30: 0, m31: 0, m32: 0, m33: 1 };
  assert.deepStrictEqual([H.flattenRowMajor(t)[3], H.flattenRowMajor(t)[7], H.flattenRowMajor(t)[11]], [7, 8, 9]);
});
