// P2-4: 고정된 합성 입력(float 은 IEEE 비트 정수로 적어 파싱 모호성을 없앤다)과 JS 기준 구현의 기대 결과를 만든다.
// 합성 입력은 실제 증거가 아니다(원본에서 수집할 수 없는 값을 실데이터로 쓰지 않는다).
const fs = require('fs'), path = require('path');
const H = require('./lib/hash.js');
const [fixDir, outDir] = process.argv.slice(2);
const dv = new DataView(new ArrayBuffer(4));
const f2b = x => { dv.setFloat32(0, x, true); return dv.getInt32(0, true); };
const b2f = b => { dv.setInt32(0, b, true); return dv.getFloat32(0, true); };
const NEGZ = -0;
const posF = [[0, 0, 0], [1, 0, NEGZ], [-1.5, 0.1, 1 / 3], [123456.789, -0.0001, 7]];     // 0.1, 1/3 은 float32 로 반올림됨, -0 포함
const nrmF = [[0, 1, 0], [0, 1, 0], [-1, 0, 0], [0, 0, -1]];
const col = [[0, 0, 0, 255], [255, 128, 1, 0], [10, 20, 30, 40], [255, 255, 255, 255]];
const uv0F = [[0, 0], [1, 0], [1, 1], [0, 1]], uv1F = [[0.25, 0.75], [0.5, 0.5], [0.125, 0.875], [1, 1]];
const tri = [0, 1, 2, 0, 2, 3];
const toBits = a => a.map(r => r.map(f2b));
const meshes = {
  H1: { positions: posF, normals: nrmF, colors32: col, uv0: uv0F, uv1: uv1F, triangles: tri },
  H1_negzero_to_poszero: { positions: posF.map((p, i) => i === 1 ? [1, 0, 0] : p), normals: nrmF, colors32: col, uv0: uv0F, uv1: uv1F, triangles: tri },
  H1_vertex_order_swapped: { positions: [posF[1], posF[0], posF[2], posF[3]], normals: [nrmF[1], nrmF[0], nrmF[2], nrmF[3]], colors32: [col[1], col[0], col[2], col[3]], uv0: [uv0F[1], uv0F[0], uv0F[2], uv0F[3]], uv1: [uv1F[1], uv1F[0], uv1F[2], uv1F[3]], triangles: [1, 0, 2, 1, 2, 3] },
  H1_color_changed: { positions: posF, normals: nrmF, colors32: col.map((c, i) => i === 2 ? [10, 20, 30, 41] : c), uv0: uv0F, uv1: uv1F, triangles: tri },
  H1_no_normals_no_uv: { positions: posF, normals: [], colors32: col, uv0: [], uv1: [], triangles: tri },
};
const fixtures = { note: '합성 입력. float 은 IEEE-754 binary32 비트(int32, 부호 있음). 실제 T0 증거가 아니다.', meshes: {}, vhash: {}, meshLocal: {}, subMesh: {}, nums: [], fnvSanity: [] };
const out = { fullHash: {}, vhash: {}, meshLocalHash: {}, subMeshRangesHash: {}, nums: [], fnvSanity: [] };
for (const [k, m] of Object.entries(meshes)) {
  const r = { positions: m.positions.map(p => p.map(Math.fround)), normals: m.normals, colors32: m.colors32, uv0: m.uv0, uv1: m.uv1, triangles: m.triangles };
  fixtures.meshes[k] = { positions: toBits(m.positions), normals: toBits(m.normals), colors32: m.colors32, uv0: toBits(m.uv0), uv1: toBits(m.uv1), triangles: m.triangles };
  out.fullHash[k] = H.fullHash({ ...r, positions: m.positions.map(p => p.map(Math.fround)) });
}
// vhash: 월드 위치 = 로컬 + (10,20,30) float32 덧셈 결과(Unity TransformPoint 단순화), 합산 순서 = 정점 순서
const worldOf = p => p.map((c, i) => Math.fround(Math.fround(c) + [10, 20, 30][i]));
fixtures.vhash.H1 = toBits(posF.map(worldOf)); out.vhash.H1 = H.vhash(posF.map(worldOf));
// 정점 순서만 바꾼 경우 합이 같은가(가중 합 한계: 순서 정보 없음) — 정확히 표현되는 값 4개로 시험
const exactA = [[1, 2, 3], [4, 5, 6], [0.5, 0.25, 0.125]]; const exactB = [exactA[2], exactA[0], exactA[1]];
fixtures.vhash.exactA = toBits(exactA); fixtures.vhash.exactB = toBits(exactB);
out.vhash.exactA = H.vhash(exactA); out.vhash.exactB = H.vhash(exactB);
// 충돌 메시
const cm = { v: [[0, 0, 0], [16, 0, 0], [16, 0, 16], [0, 0, 16]], i: [0, 1, 2, 0, 2, 3] };
fixtures.meshLocal.C1 = { vertices: toBits(cm.v), indices: cm.i };
out.meshLocalHash.C1 = H.meshLocalHash({ vertices: cm.v, indices: cm.i });
fixtures.meshLocal.C1_index_big = { vertices: toBits(cm.v), indices: [0, 1, 2, 0, 2, 3, 4294967295, 2147483648] };  // UInt32 상위 값: 0 확장 시험(부호 확장하면 달라진다)
out.meshLocalHash.C1_index_big = H.meshLocalHash({ vertices: cm.v, indices: [0, 1, 2, 0, 2, 3, 4294967295, 2147483648] });
fixtures.meshLocal.C1_vertex_changed = { vertices: toBits(cm.v.map((p, i) => i === 2 ? [16, 0.5, 16] : p)), indices: cm.i };
out.meshLocalHash.C1_vertex_changed = H.meshLocalHash({ vertices: cm.v.map((p, i) => i === 2 ? [16, 0.5, 16] : p), indices: cm.i });
// 서브메시 구간
const sm = {
  S1: [{ indexStart: 0, indexCount: 6, topology: 0, baseVertex: 0 }, { indexStart: 6, indexCount: 12, topology: 0, baseVertex: 0 }],
  S1_swapped: [{ indexStart: 6, indexCount: 12, topology: 0, baseVertex: 0 }, { indexStart: 0, indexCount: 6, topology: 0, baseVertex: 0 }],
  S1_negBase: [{ indexStart: 0, indexCount: 6, topology: 0, baseVertex: -3 }, { indexStart: 6, indexCount: 12, topology: 0, baseVertex: 0 }],
  S1_one: [{ indexStart: 0, indexCount: 18, topology: 0, baseVertex: 0 }],
};
for (const [k, v] of Object.entries(sm)) { fixtures.subMesh[k] = v; out.subMeshRangesHash[k] = H.subMeshRangesHash(v); }
// 숫자 동등성(텍스트 → 값): JSON 원문 보존, 비교는 파싱한 값으로
const numTexts = ['1', '1.0', '1E0', '1e0', '10e-1', '0.1', '0.10000000149011612', '1.00000012', '1.0000001192092896', '-0', '0', '0.0', '1e39', '16777217', '3.4028235e38', '3.5e38', '1.401298464324817e-45', '2147483647', '2147483648', '1.5'];
fixtures.nums = numTexts;
const N = require('./lib/num.js');
for (const t of numTexts) {
  const val = JSON.parse(t); const f = N.normF32(val), i = N.normInt(val);
  out.nums.push({ text: t, double: val, f32: f.k === 'ok' ? f.v : f.k, f32bits: f.k === 'ok' ? H.bits(f.v) : null, rawBits: Number.isFinite(Math.fround(val)) ? H.bits(Math.fround(val)) : null, negZeroIn: Object.is(val, -0), int: i.k === 'ok' ? i.v : i.k });
}
// FNV 비표준성 확인: 바이트 단위 표준 FNV-1a("a") = AF63DC4C8601EC8C, 이 계약의 워드 단위 변형은 같은 입력 하나에도 값이 다르다
out.fnvSanity.push({ what: 'standard FNV-1a64("a")', got: H.fnvStd([0x61]), expected: 'AF63DC4C8601EC8C' });
out.fnvSanity.push({ what: 'contract mix(OFFSET, 0x61)', got: H.hex(H.mix(H.OFFSET, 0x61n)), note: '표준 오프셋·바이트 단위와 다름' });
out.fnvSanity.push({ what: 'contract mix(STD_OFFSET, 0x61)', got: H.hex(H.mix(H.STD_OFFSET, 0x61n)), note: '시작값만 표준이면 같다(워드=1바이트일 때)' });
fs.mkdirSync(fixDir, { recursive: true }); fs.mkdirSync(outDir, { recursive: true });
fs.writeFileSync(path.join(fixDir, 'hash-fixtures.json'), JSON.stringify(fixtures, null, 1));
fs.writeFileSync(path.join(outDir, 'hash-expected-js.json'), JSON.stringify(out, null, 1));
console.log(JSON.stringify(out, null, 1));
