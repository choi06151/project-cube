// 해시 정의(정본 3부 §5.7.2). 설계 계약의 구현이며 게임 런타임·실제 Unity 수집기가 아니다.
// FNV-1a 변형 64비트 워드 단위: h = (h xor x) * 1099511628211 (unchecked). 시작값은 표준과 다르다.
'use strict';
const MASK = (1n << 64n) - 1n, PRIME = 1099511628211n;
const OFFSET = 1469598103934665603n;          // 수집기(10-snapshot.cs)의 시작값
const STD_OFFSET = 14695981039346656037n;      // 표준 FNV-1a 오프셋(이 계약과 다르다)
const dv = new DataView(new ArrayBuffer(8));
const bits = (x) => { dv.setFloat32(0, x, true); return dv.getInt32(0, true); };    // float → IEEE 비트(int32)
const fromBits = (b) => { dv.setInt32(0, b, true); return dv.getFloat32(0, true); };
const sx = (i32) => BigInt.asUintN(64, BigInt(i32));   // (ulong)int: 부호 확장
const zx = (u32) => BigInt(u32 >>> 0);                  // uint → ulong: 0 확장
const mix = (h, x) => ((h ^ (x & MASK)) * PRIME) & MASK;
const hex = (h) => h.toString(16).toUpperCase().padStart(16, '0');
function fnvStd(bytes) { let h = STD_OFFSET; for (const b of bytes) h = ((h ^ BigInt(b)) * PRIME) & MASK; return hex(h); }

/** m 의 float 은 IEEE 비트(int32). 순서: 정점 위치 전체 → 법선 전체 → colors32 → UV0 → UV1 → 인덱스. 길이 구분자 없음. */
function fullHashBits(m) {
  let h = OFFSET;
  for (const p of m.positions) for (const c of p) h = mix(h, sx(c));
  for (const n of m.normals) for (const c of n) h = mix(h, sx(c));
  for (const [r, g, b, a] of m.colors32) h = mix(h, (BigInt(r) << 24n) | (BigInt(g) << 16n) | (BigInt(b) << 8n) | BigInt(a));
  for (const q of m.uv0) for (const c of q) h = mix(h, sx(c));
  for (const q of m.uv1) for (const c of q) h = mix(h, sx(c));
  for (const i of m.triangles) h = mix(h, sx(i | 0));
  return hex(h);
}
const toBitsArr = (a) => a.map((r) => r.map(bits));
/** float 입력 편의 함수(-0 의 비트를 보존한다). */
function fullHash(m) { return fullHashBits({ positions: toBitsArr(m.positions), normals: toBitsArr(m.normals), colors32: m.colors32, uv0: toBitsArr(m.uv0), uv1: toBitsArr(m.uv1), triangles: m.triangles }); }
/** 월드 정점 위치(float 비트)의 가중 합: Σ x·1.0 + y·3.0 + z·7.0, double 누적, 정점 순서대로. */
function vhashBits(worldBits) { let s = 0; for (const [x, y, z] of worldBits) s += fromBits(x) * 1.0 + fromBits(y) * 3.0 + fromBits(z) * 7.0; return s; }
/** 충돌 메시: vertexCount, indexCount, 정점 x,y,z(로컬), UInt32 인덱스(0 확장). */
function meshLocalHashBits(m, opts = {}) {
  let h = mix(mix(OFFSET, zx(m.vertices.length)), zx(m.indices.length));
  for (const p of m.vertices) for (const c of p) h = mix(h, sx(c));
  for (const i of m.indices) h = mix(h, opts.signExtendIndices ? sx(i | 0) : zx(i));
  return hex(h);
}
/** 서브메시 구간: subMeshCount 다음 서브메시마다 indexStart, indexCount, topology, baseVertex(각각 int32 부호 확장). */
function subMeshRangesHash(descs) {
  let h = mix(OFFSET, zx(descs.length));
  for (const d of descs) for (const x of [d.indexStart, d.indexCount, d.topology, d.baseVertex]) h = mix(h, sx(x));
  return hex(h);
}
/** localToWorldMatrix 를 행 우선 m00,m01,m02,m03,m10,…,m33 순서로 편다. */
function flattenRowMajor(m) {
  const out = [];
  for (let r = 0; r < 4; r++) for (let c = 0; c < 4; c++) out.push(m[`m${r}${c}`]);
  return out;
}
module.exports = { OFFSET, STD_OFFSET, bits, fromBits, mix, hex, fnvStd, fullHashBits, fullHash, vhashBits, meshLocalHashBits, subMeshRangesHash, flattenRowMajor };
