// T1 r3 R2-1: 실제 소품 생성 측정 전/후 비교. 사용: node props-analyze.js <r2-1-props 폴더>
'use strict';
const fs = require('fs'), path = require('path');
const D = process.argv[2];
const load = (f) => new Map(fs.readFileSync(path.join(D, f), 'utf8').split('\n').filter(Boolean).map((l) => { const o = JSON.parse(l); return [`${o.face.join(',')}|${o.u}|${o.v}`, o]; }));
const A = load('props-before.jsonl'), B = load('props-after.jsonl');
const out = []; const say = (s = '') => { out.push(s); };
const keys = new Set([...A.keys(), ...B.keys()]);
let missing = 0, hashDiff = 0, vertDiff = 0, matsDiff = 0, gapDiff = 0, maxGapDelta = 0, worstKey = '', tDiff = 0;
for (const k of keys) {
  const a = A.get(k), b = B.get(k); if (!a || !b) { missing++; continue; }
  if (a.vhash !== b.vhash) hashDiff++; if (a.nVerts !== b.nVerts) vertDiff++; if (a.mats !== b.mats) matsDiff++;
  const d = Math.abs(a.minGap - b.minGap); if (d > 0) gapDiff++; if (d > maxGapDelta) { maxGapDelta = d; worstKey = k; }
  if (JSON.stringify(a.T) !== JSON.stringify(b.T)) tDiff++;
}
say('## 대응·동일성'); say(`- 전 ${A.size}개 / 후 ${B.size}개, 한쪽에만 있음 ${missing}`);
say(`- 정점 비트 해시(vhash) 불일치 ${hashDiff}, 정점 수 불일치 ${vertDiff}, 재질/삼각형 구성 불일치 ${matsDiff}, 지면 기준점 T 불일치 ${tDiff}, 밑면 간격(minGap) 차이 있는 소품 ${gapDiff}, 최대 |Δ minGap| = ${maxGapDelta} (${worstKey || '-'})`);
const cats = { 전체: () => true, '안쪽 일반(가장자리 아님·침하 0)': (o) => !o.nearEdge && o.sunk === 0 && o.sunkEdge === 0, '경계 인접(PropScale 이내)': (o) => o.nearEdge === 1, '경계 걸침(u+PropScale>W 또는 v+PropScale>W)': (o) => o.overEdge === 1, '침하 열(sunk≠0)': (o) => o.sunk !== 0, '침하 인접(발자국 끝 열 sunk≠0)': (o) => o.sunkEdge !== 0, '발자국 높이차>0(hiCol>ground)': (o) => o.hiCol > o.ground, 'band(면 가장자리 곡면 띠)': (o) => o.pre === 'band', '고도 H≥1500': (o) => o.H >= 1500, '고도 H<5': (o) => o.H < 5 };
say(); say('## 조건별 표본(후 상태 기준 개수 / 전후 vhash 불일치 / 밑면 간격 minGap 분포, 블록 단위)');
say('| 조건 | 개수 | vhash 불일치 | minGap 최소 | 중앙 | 최대 | 대표 최악 지점(face,u,v,H,ground,sunk,minGap) |'); say('|---|---|---|---|---|---|---|');
for (const [name, fn] of Object.entries(cats)) {
  const rows = [...B.entries()].filter(([, o]) => fn(o)); if (!rows.length) { say(`| ${name} | 0 (관찰된 부재: 이 조건의 소품 없음) | - | - | - | - | - |`); continue; }
  const g = rows.map(([, o]) => o.minGap).sort((x, y) => x - y); let bad = 0; for (const [k, o] of rows) if (A.get(k) && A.get(k).vhash !== o.vhash) bad++;
  const w = rows.reduce((p, c) => (c[1].minGap < p[1].minGap ? c : p));
  say(`| ${name} | ${rows.length} | ${bad} | ${g[0].toFixed(4)} | ${g[g.length >> 1].toFixed(4)} | ${g[g.length - 1].toFixed(4)} | ${w[0]} H=${w[1].H} g=${w[1].ground} sunk=${w[1].sunk} ${w[1].minGap.toFixed(4)} |`);
}
say(); say('## 소품 종류(재질/삼각형 구성 시그니처) 별');
const by = new Map(); for (const o of B.values()) { const s = o.mats; if (!by.has(s)) by.set(s, []); by.get(s).push(o); }
const sig = [...by.entries()].sort((a, b) => b[1].length - a[1].length);
say(`종류(시그니처) 수 ${sig.length}. 상위 15:`); say('| 시그니처(재질:삼각형) | 개수 | minGap 최소 | 중앙 | 최대 | 전후 vhash 불일치 |'); say('|---|---|---|---|---|---|');
for (const [s, rows] of sig.slice(0, 15)) { const g = rows.map((o) => o.minGap).sort((x, y) => x - y); let bad = 0; for (const o of rows) { const a = A.get(`${o.face.join(',')}|${o.u}|${o.v}`); if (a && a.vhash !== o.vhash) bad++; } say(`| ${s.slice(0, 60)} | ${rows.length} | ${g[0].toFixed(4)} | ${g[g.length >> 1].toFixed(4)} | ${g[g.length - 1].toFixed(4)} | ${bad} |`); }
say(); say('## 전체 minGap 최악 5개(후)'); const all = [...B.values()].sort((a, b) => a.minGap - b.minGap).slice(0, 5); for (const o of all) say(`- u=${o.u} v=${o.v} H=${o.H} ground=${o.ground} hiCol=${o.hiCol} sunk=${o.sunk} minGap=${o.minGap} mats=${o.mats.slice(0, 40)}`);
const top = [...B.values()].sort((a, b) => b.minGap - a.minGap).slice(0, 3); say('## 전체 minGap 최대(뜬 정도) 3개(후)'); for (const o of top) say(`- u=${o.u} v=${o.v} H=${o.H} ground=${o.ground} hiCol=${o.hiCol} sunk=${o.sunk} minGap=${o.minGap}`);
fs.writeFileSync(path.join(D, 'props-analysis.md'), out.join('\n') + '\n'); console.log(out.join('\n'));
