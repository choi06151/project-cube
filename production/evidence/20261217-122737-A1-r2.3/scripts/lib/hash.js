// 해시 기준 구현(설계 검증용). 계약: 3부 §5.7.2. 실제 Unity 수집기 구현이 아니다.
'use strict';
const MASK = (1n << 64n) - 1n, PRIME = 1099511628211n;
const OFFSET = 1469598103934665603n;            // 10-snapshot.cs 의 시작값(표준 FNV-1a 오프셋 14695981039346656037 과 다르다)
const STD_OFFSET = 14695981039346656037n;
const dv = new DataView(new ArrayBuffer(8));
const bits = x => { dv.setFloat32(0, x, true); return dv.getInt32(0, true); };  // BitConverter.SingleToInt32Bits (값 의미: 엔디언 무관)
const sx = i32 => BigInt.asUintN(64, BigInt(i32));  // C# (ulong)int(unchecked): 부호 확장
const zx = u32 => BigInt(u32 >>> 0);               // uint → ulong: 0 확장
const mix = (h, x) => ((h ^ (x & MASK)) * PRIME) & MASK;
const hex = h => h.toString(16).toUpperCase().padStart(16, '0');
function fnvStd(bytesArr) { let h = STD_OFFSET; for (const b of bytesArr) h = ((h ^ BigInt(b)) * PRIME) & MASK; return hex(h); }
// fullHash: 배열 단위 순차(정점 전체 위치 → 법선 전체 → colors32 전체 → UV0 전체 → UV1 전체 → 삼각형 인덱스 전체). 정점 안에서는 x,y,z. 길이·배열 경계 구분자 없음.
function fullHash(m) {
  let h = OFFSET;
  for (const p of m.positions) for (const c of p) h = mix(h, sx(bits(c)));
  for (const n of m.normals) for (const c of n) h = mix(h, sx(bits(c)));
  for (const [r, g, b, a] of m.colors32) h = mix(h, (BigInt(r) << 24n) | (BigInt(g) << 16n) | (BigInt(b) << 8n) | BigInt(a));
  for (const q of m.uv0) for (const c of q) h = mix(h, sx(bits(c)));
  for (const q of m.uv1) for (const c of q) h = mix(h, sx(bits(c)));
  for (const i of m.triangles) h = mix(h, sx(i | 0));
  return hex(h);
}
// vhash: 월드 정점마다 (double)x*1.0 + (double)y*3.0 + (double)z*7.0 을 double 로 누적(정점 순서대로)
function vhash(worldPositions) { let s = 0; for (const [x, y, z] of worldPositions) s += (Math.fround(x) * 1.0 + Math.fround(y) * 3.0 + Math.fround(z) * 7.0); return s; }
// 충돌 메시(신규): vertexCount, indexCount, 정점 x,y,z(로컬), UInt32 인덱스
function meshLocalHash(m) {
  let h = OFFSET;
  h = mix(h, zx(m.vertices.length)); h = mix(h, zx(m.indices.length));
  for (const p of m.vertices) for (const c of p) h = mix(h, sx(bits(c)));
  for (const i of m.indices) h = mix(h, zx(i));
  return hex(h);
}
// 서브메시 구간(신규): subMeshCount, 이어서 서브메시 순서대로 [indexStart,indexCount,topology,baseVertex]
function subMeshRangesHash(descs) {
  let h = OFFSET;
  h = mix(h, zx(descs.length));
  for (const d of descs) { h = mix(h, sx(d.indexStart)); h = mix(h, sx(d.indexCount)); h = mix(h, sx(d.topology)); h = mix(h, sx(d.baseVertex)); }
  return hex(h);
}
module.exports = { fullHash, vhash, meshLocalHash, subMeshRangesHash, fnvStd, mix, OFFSET, STD_OFFSET, bits, hex };
