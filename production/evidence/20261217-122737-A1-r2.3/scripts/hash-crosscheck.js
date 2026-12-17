// JS 기준 구현 vs C#(독립 구현) 결과 비교. 같은 합성 입력 → 같은 해시여야 한다.
const fs = require('fs'); const [dir] = process.argv.slice(2);
const js = JSON.parse(fs.readFileSync(dir + '/hash-expected-js.json', 'utf8')), cs = JSON.parse(fs.readFileSync(dir + '/hash-csharp.json', 'utf8').replace(/^﻿/, ''));
const H = require('./lib/hash.js');
let n = 0, bad = 0; const L = ['# 해시·숫자 교차 검증 (JS 기준 구현 ↔ C# 독립 구현)', '', '| 종류 | 이름 | JS | C# | 일치 |', '|---|---|---|---|---|'];
for (const kind of ['fullHash', 'meshLocalHash', 'subMeshRangesHash']) for (const k of Object.keys(js[kind])) { n++; const ok = js[kind][k] === cs[kind][k]; if (!ok) bad++; L.push(`| ${kind} | ${k} | ${js[kind][k]} | ${cs[kind][k]} | ${ok ? '✅' : '❌'} |`); }
for (const k of Object.keys(js.vhash)) { n++; const ok = js.vhash[k] === Number(cs.vhash[k]); if (!ok) bad++; L.push(`| vhash(double 값) | ${k} | ${js.vhash[k]} | ${cs.vhash[k]} | ${ok ? '✅' : '❌'} |`); }
for (let i = 0; i < js.nums.length; i++) { n++; const a = js.nums[i], b = cs.nums[i]; const jb = a.rawBits, cb = b.inf ? null : b.f32bits; const ok = jb === cb || (jb === null && b.inf); if (!ok) bad++; L.push(`| float32 정규화 | \`${a.text}\` | ${a.rawBits === null ? a.f32 : a.rawBits} | ${b.inf ? 'Infinity(범위 초과)' : b.f32bits} | ${ok ? '✅' : '❌'} |`); }
// 의미 확인(합성 입력으로 계약의 의도를 점검)
const chk = [];
chk.push(['vhash: 정점 순서만 다르면 합 동일(순서 정보 없음)', js.vhash.exactA === js.vhash.exactB]);
chk.push(['fullHash: 정점 순서가 다르면 해시 다름', js.fullHash.H1 !== js.fullHash.H1_vertex_order_swapped]);
chk.push(['fullHash: -0 과 +0 은 비트가 달라 해시 다름(값 비교는 같음)', js.fullHash.H1 !== js.fullHash.H1_negzero_to_poszero]);
chk.push(['fullHash: 배열 길이 구분자 없음 → 법선·UV 없는 메시도 값이 정의됨', /^[0-9A-F]{16}$/.test(js.fullHash.H1_no_normals_no_uv)]);
chk.push(['meshLocalHash: UInt32 큰 인덱스는 0 확장(부호 확장하면 다른 값)', (() => { const m = { vertices: [[0,0,0],[16,0,0],[16,0,16],[0,0,16]], indices: [0,1,2,0,2,3,4294967295,2147483648] }; let h = H.OFFSET; h = H.mix(h, 4n); h = H.mix(h, 8n); for (const p of m.vertices) for (const c of p) h = H.mix(h, BigInt.asUintN(64, BigInt(H.bits(c)))); for (const i of m.indices) h = H.mix(h, BigInt.asUintN(64, BigInt(i | 0))); return H.hex(h) !== js.meshLocalHash.C1_index_big; })()]);
chk.push(['subMeshRangesHash: 서브메시 순서가 다르면 다름', js.subMeshRangesHash.S1 !== js.subMeshRangesHash.S1_swapped]);
chk.push(['subMeshRangesHash: baseVertex 부호(−3) 반영', js.subMeshRangesHash.S1 !== js.subMeshRangesHash.S1_negBase]);
chk.push(['숫자: 1 · 1.0 · 1E0 · 1e0 · 10e-1 이 같은 float32 비트', new Set(js.nums.slice(0, 5).map(x => x.f32bits)).size === 1]);
chk.push(['숫자: r1 "1.00000012" 와 r2 "1.0000001192092896" 이 같은 float32', js.nums.find(x => x.text === '1.00000012').f32bits === js.nums.find(x => x.text === '1.0000001192092896').f32bits]);
chk.push(['숫자: "-0" 은 입력에서 −0 이지만 값 비교는 +0 과 같음(f32=0)', js.nums.find(x => x.text === '-0').negZeroIn && js.nums.find(x => x.text === '-0').f32 === 0]);
chk.push(['숫자: "1e39" 는 float32 범위 초과(스키마 위반, Infinity 로 취급하지 않음)', js.nums.find(x => x.text === '1e39').f32 === 'range']);
chk.push(['숫자: 정수 필드에 "1.5" 거부, "2147483648" 범위 초과, "1.0" 은 정수 1', js.nums.find(x => x.text === '1.5').int === 'type' && js.nums.find(x => x.text === '2147483648').int === 'range' && js.nums.find(x => x.text === '1.0').int === 1]);
chk.push(['FNV: 표준 FNV-1a64("a") 구현 점검', js.fnvSanity[0].got === js.fnvSanity[0].expected]);
chk.push(['FNV: 계약의 시작값은 표준과 달라 같은 입력에서 값이 다름', js.fnvSanity[1].got !== js.fnvSanity[2].got]);
L.push('', `교차 검증 ${n}건, 불일치 ${bad}건.`, '', '## 계약 의도 점검(합성 입력)', '| 점검 | 결과 |', '|---|---|');
for (const [d, ok] of chk) { n++; if (!ok) bad++; L.push(`| ${d} | ${ok ? '✅' : '❌'} |`); }
L.push('', `전체 ${n}건, 불일치 ${bad}건.`);
fs.writeFileSync(dir + '/hash-crosscheck.md', L.join('\n')); console.log(L.slice(-22).join('\n')); process.exit(bad ? 1 : 0);
