// T1 r2 R1-2: Probe.cs 출력(PRE/POST) 분석 → H2·H3 측정표. 허용 오차는 정본에 없으므로 PASS 기준을 만들지 않고 수치와 float32 해상도를 함께 적는다.
// 사용: node h2h3-analyze.js <pre.json> <post.json> <outDir>
'use strict';
const fs = require('node:fs'), path = require('node:path');
const [PRE, POST, OUT] = process.argv.slice(2).map((p) => path.resolve(p));
fs.mkdirSync(OUT, { recursive: true });
const pre = JSON.parse(fs.readFileSync(PRE, 'utf8')), post = JSON.parse(fs.readFileSync(POST, 'utf8'));
const md = []; const say = (s = '') => { md.push(s); console.log(s); };
const same = (a, b) => JSON.stringify(a) === JSON.stringify(b);
const E = (x) => (x === 0 ? '0' : x.toExponential(3));
say('# R1-2 H2·H3 측정 (PRE = T1 직전 DetailSurface + 이전 ToPosition 산식 사본, POST = 현재 DetailSurface.GridPosition)');
say(`refine=${post.refine}, 회전 이력 복원 = 초기 배치와 같음: ${post.rotation.restoredIsInitial}`);
// ---- H2 ----
say('\n## H2 높이 보존');
say('관찰값 = dot(P − G, n) (G=ColumnPosition, n=SurfaceNormalAt, 둘 다 높이를 읽지 않는 공개 질의). 기대값 = 정본 산식 독립 도출: 표시 오프셋 h − reference − 침하·refine, 물리 오프셋 h − HeightAt − 침하·refine. 단위: 블록(상세 블록 1칸=월드 0.5 유닛).');
const h2 = post.h2, h2pre = pre.h2;
let preEqPost = h2.length === h2pre.length && h2.every((r, i) => same(r, h2pre[i]));
say(`PRE↔POST 행 ${h2.length}개 전체 필드 동일(표시·물리 위치 포함): **${preEqPost}**`);
let maxDev = 0, worst = null, maxUlp = 0, maxDevPhys = 0;
for (const r of h2) { const d = Math.abs(r.obsDisplay - r.expDisplay), dp = Math.abs(r.obsPhysical - r.expPhysical); if (d > maxDev) { maxDev = d; worst = r; } maxDevPhys = Math.max(maxDevPhys, dp); maxUlp = Math.max(maxUlp, r.ulp); }
say(`\n전 행 |관찰−기대|: 표시 최대 ${E(maxDev)} 블록, 물리 최대 ${E(maxDevPhys)} 블록. 위치 좌표의 float32 해상도(최대 ULP) ${E(maxUlp)}. 최악 표본: seed ${worst.seed} 면 ${worst.face} ${worst.case} (u=${worst.u},v=${worst.v}) h=${worst.h} ref=${worst.ref}`);
const groups = {}; for (const r of h2) { const k = `${r.seed}|${r.face}|${r.case}|${r.refLabel}`; (groups[k] = groups[k] || []).push(r); }
say('\n### H2-1 같은 열 h → h+1 (침하 0 열): 법선 오프셋 차');
say('| seed | 면 | 열(u,v) | H | h | h+1 | 관찰 Δ(표시) | 기대 Δ | 편차 | 관찰 Δ(물리) | 편차 | ULP |'); say('|---|---|---|---|---|---|---|---|---|---|---|---|');
const rowsH21 = []; let maxDev1 = 0, maxDevP1 = 0;
for (const [k, rs] of Object.entries(groups)) {
  if (!k.includes('same-column') || !k.includes('ref=W')) continue;
  const byH = (h) => rs.find((r) => Number(r.h) === h);
  for (let i = 0; i < rs.length - 1; i++) { const a = rs[i], b = rs[i + 1]; if (Number(b.h) - Number(a.h) !== 1) continue;
    const od = b.obsDisplay - a.obsDisplay, op = b.obsPhysical - a.obsPhysical; maxDev1 = Math.max(maxDev1, Math.abs(od - 1)); maxDevP1 = Math.max(maxDevP1, Math.abs(op - 1));
    rowsH21.push([a.seed, a.face, `${a.u},${a.v}`, a.H, a.h, b.h, od, 1, od - 1, op, op - 1, a.ulp]); }
}
for (const r of rowsH21.filter((_, i) => i % 4 === 0)) say(`| ${r[0]} | ${r[1]} | ${r[2]} | ${r[3]} | ${r[4]} | ${r[5]} | ${r[6]} | ${r[7]} | ${E(r[8])} | ${r[9]} | ${E(r[10])} | ${E(r[11])} |`);
say(`\n(표는 ${rowsH21.length}쌍 중 4쌍마다 1쌍만 표시) 전 ${rowsH21.length}쌍: 표시 Δ 편차 최대 ${E(maxDev1)}, 물리 Δ 편차 최대 ${E(maxDevP1)}.`);
say('\n### H2-2 높이가 다른 두 열(침하 0), 같은 h=7, 8: 공통 기준 높이에 대한 오프셋');
say('| seed | 면 | 열 A (H) | 열 B (H) | h | 표시 오프셋 A / B (기대 h−ref) | 물리 오프셋 A / B (기대 h−H) | 열 높이 차 H_A−H_B | 표시 A−B | 물리 A−B (= −(H_A−H_B) 기대) |'); say('|---|---|---|---|---|---|---|---|---|---|');
let maxAB = 0, maxABp = 0, nAB = 0;
const keys2 = new Set(Object.keys(groups).filter((k) => k.includes('|colA|') && k.includes('ref=W')).map((k) => k.split('|').slice(0, 2).join('|')));
for (const kk of keys2) {
  const [seed, face] = kk.split('|'); const A = groups[`${seed}|${face}|colA|ref=W`], B = groups[`${seed}|${face}|colB|ref=W`]; if (!A || !B) continue;
  for (const h of [7, 8]) { const a = A.find((r) => Number(r.h) === h), b = B.find((r) => Number(r.h) === h); if (!a || !b) continue; nAB++;
    const dd = a.obsDisplay - b.obsDisplay, dp = a.obsPhysical - b.obsPhysical; maxAB = Math.max(maxAB, Math.abs(dd)); maxABp = Math.max(maxABp, Math.abs(dp - (b.H - a.H)));
    say(`| ${seed} | ${face} | ${a.u},${a.v} (${a.H}) | ${b.u},${b.v} (${b.H}) | ${h} | ${a.obsDisplay.toFixed(5)} / ${b.obsDisplay.toFixed(5)} (${a.expDisplay}) | ${a.obsPhysical.toFixed(5)} / ${b.obsPhysical.toFixed(5)} (${a.expPhysical}/${b.expPhysical}) | ${a.H - b.H} | ${E(dd)} | ${dp.toFixed(5)} |`); }
}
say(`\n${nAB}쌍: 표시 오프셋 A−B 최대 절댓값 ${E(maxAB)} (0 이 기대: 공통 기준 높이), 물리 A−B 와 −(H_A−H_B) 편차 최대 ${E(maxABp)}.`);
say('\n### H2-3 침하량이 0이 아닌 열(입구 구덩이)');
say('| seed | 면 | 열 | H | 침하 | h | 기대 표시 오프셋 (= h−ref−침하·refine) | 관찰 표시 | 편차 | 기대 물리 | 관찰 물리 | 편차 | 같은 h 의 침하 0 열 대비 표시 오프셋 차(기대 −침하·refine) |'); say('|---|---|---|---|---|---|---|---|---|---|---|---|---|');
let nSunk = 0, maxSunk = 0;
for (const [k, rs] of Object.entries(groups)) { if (!k.includes('|sunk|') || !k.includes('ref=W')) continue;
  const r = rs.find((x) => Number(x.h) === 7); if (!r) continue; const nz = groups[k.replace('|sunk|', '|same-column|')]; const z = nz && nz.find((x) => Number(x.h) === 7); nSunk++;
  const dev = Math.abs(r.obsDisplay - r.expDisplay); maxSunk = Math.max(maxSunk, dev);
  say(`| ${r.seed} | ${r.face} | ${r.u},${r.v} | ${r.H} | ${r.sunk} | 7 | ${r.expDisplay} | ${r.obsDisplay.toFixed(5)} | ${E(dev)} | ${r.expPhysical} | ${r.obsPhysical.toFixed(5)} | ${E(Math.abs(r.obsPhysical - r.expPhysical))} | ${z ? (r.obsDisplay - z.obsDisplay).toFixed(5) + ' (기대 ' + (-r.sunk * post.refine) + ')' : '-'} |`); }
say(`\n침하 열 ${nSunk}개(seed·면별 입구): 편차 최대 ${E(maxSunk)}.`);
say('\n### H2-4 정본 H2 예시(R=100, 침하 0, 윗면 98 과 101 → 오프셋 −2 와 +1)');
say('| seed | 면 | 열 | h=98 관찰(기대 −2) | h=101 관찰(기대 +1) | 차(기대 3) |'); say('|---|---|---|---|---|---|');
let n100 = 0, max100 = 0;
for (const [k, rs] of Object.entries(groups)) { if (!k.includes('ref=100') || k.includes('|sunk|')) continue; const a = rs.find((r) => Number(r.h) === 98), b = rs.find((r) => Number(r.h) === 101); if (!a || !b) continue; n100++; max100 = Math.max(max100, Math.abs(a.obsDisplay + 2), Math.abs(b.obsDisplay - 1));
  if (n100 <= 8) say(`| ${a.seed} | ${a.face} | ${a.case} ${a.u},${a.v} | ${a.obsDisplay.toFixed(5)} | ${b.obsDisplay.toFixed(5)} | ${(b.obsDisplay - a.obsDisplay).toFixed(5)} |`); }
say(`\n(${n100}개 열 중 8개 표시) 편차 최대 ${E(max100)}.`);
// ---- H3 ----
say('\n## H3 경계와 소품'); const h3 = post.h3, h3pre = pre.h3;
const h3Eq = h3.length === h3pre.length && h3.every((r, i) => same(r, h3pre[i]));
say(`PRE↔POST 행 ${h3.length}개 전체 필드 동일: **${h3Eq}**`);
const kinds = {}; for (const r of h3) (kinds[r.kind] = kinds[r.kind] || []).push(r);
say('\n| 종류 | 행 수(PRE=POST) | 비고 |'); say('|---|---|---|'); for (const [k, v] of Object.entries(kinds)) say(`| ${k} | ${v.length} | |`);
const edges = kinds.edge || [], corners = kinds.corner || [];
const agg = (rows, f) => rows.reduce((m, r) => (f(r) > m.v ? { v: f(r), r } : m), { v: -1, r: null });
for (const [name, rows] of [['12개 모서리(이음선)', edges], ['8개 꼭짓점(세 면 접합, 면쌍 단위)', corners]]) {
  say(`\n### H3 ${name}: 대응 표본 쌍 ${rows.length}개 (seed 2 × 배치 3)`);
  const byP = {}; for (const r of rows) (byP[`${r.seed}|${r.placement}`] = byP[`${r.seed}|${r.placement}`] || []).push(r);
  say('| seed | 배치 | 쌍 수 | 기준면 점 간격 max(G_A,G_B) | **표시 간격(공통 h)** max | 물리 간격(공통 h) max | 표시 간격(각 면 윗면) − 의도된 높이차 max | 물리 간격(윗면) − 의도된 높이차 max | 의도된 높이차 max(블록) | 침하≠0 쌍 |'); say('|---|---|---|---|---|---|---|---|---|---|');
  for (const [k, rs] of Object.entries(byP)) {
    const g = Math.max(...rs.map((r) => r.gapBaseG)), dc = Math.max(...rs.map((r) => r.gapDisplayCommonH)), pc = Math.max(...rs.map((r) => r.gapPhysicalCommonH));
    const dt = Math.max(...rs.map((r) => Math.abs(r.gapDisplayTop - r.intendedStep))), pt = Math.max(...rs.map((r) => Math.abs(r.gapPhysicalTop - r.intendedStep))), st = Math.max(...rs.map((r) => r.intendedStep));
    say(`| ${k.split('|')[0]} | ${k.split('|')[1]} | ${rs.length} | ${E(g)} | **${E(dc)}** | ${E(pc)} | ${E(dt)} | ${E(pt)} | ${st} | ${rs.filter((r) => r.sunkA || r.sunkB).length} |`);
  }
  const w = agg(rows, (r) => r.gapDisplayCommonH), wp = agg(rows, (r) => Math.abs(r.gapDisplayTop - r.intendedStep));
  say(`최악(표시 간격, 공통 h): ${w.r ? `seed ${w.r.seed} ${w.r.placement} 면 ${w.r.faceA}(${w.r.edgeA}) ↔ ${w.r.faceB}(${w.r.edgeB}) uvA=${w.r.uvA} uvB=${w.r.uvB} → ${E(w.v)} 블록` : '-'}. 최악(윗면 간격−의도된 높이차): ${wp.r ? `seed ${wp.r.seed} ${wp.r.placement} 면 ${wp.r.faceA}↔${wp.r.faceB} → ${E(wp.v)} 블록 (H_A=${wp.r.HA}, H_B=${wp.r.HB})` : '-'}`);
}
const step = [...edges, ...corners]; const stepRows = step.filter((r) => r.intendedStep > 0);
say(`\n열 높이가 면마다 다른 이음 표본: ${stepRows.length}/${step.length}쌍(최대 높이차 ${Math.max(0, ...step.map((r) => r.intendedStep))} 블록). 이 쌍에서 물리(정규) 좌표는 같은 h 에서도 그 높이차만큼 어긋나 의도된 단차를 보이고(물리 간격(공통 h) 최대 위 표), 표시 좌표는 공통 기준 높이를 써서 같은 h 에서 이어진다(표시 간격(공통 h) 최대 위 표).`);
const cen = kinds.center || []; say(`\n### 6면 중앙: ${cen.length}행(2 seed × 3 배치 × 6면) — 면별 중앙 표시/물리 윗면 위치는 JSON 원본(h2h3-post.json)에 있고 PRE=POST 비트 동일(위 비교).`);
const outs = kinds.outside || [];
say(`\n### 경계 밖 장식(u<0, u>W): ${outs.length}행. 경계 밖 좌표가 경계 점에 붙는 정도`); say(`- 표시: 경계 점과의 거리 최대 ${E(Math.max(...outs.map((r) => r.gapOutsideToBoundaryDisplay)))} 블록, 물리: ${E(Math.max(...outs.map((r) => r.gapOutsideToBoundaryPhysical)))} 블록 (0 = 경계에 정확히 붙음)`);
const props = kinds.propBase || [];
say(`\n### 소품 밑면과 지형 윗면 사이 간격(법선 오프셋 차, 기대 = 소품 밑면 높이 − 지형 윗면 높이 = e): ${props.length}행`);
say('| e(밑면 띄움, 블록) | 행 수 | 표시 관찰−기대 최대 | 물리 관찰−기대 최대 | 표시−물리 간격 차 최대 | 침하≠0 열 포함 |'); say('|---|---|---|---|---|---|');
for (const e of [0, 0.12, 0.3, 0.7]) { const rs = props.filter((r) => Math.abs(r.e - e) < 1e-6); if (!rs.length) continue; say(`| ${e} | ${rs.length} | ${E(Math.max(...rs.map((r) => Math.abs(r.gapDisplay - r.expected))))} | ${E(Math.max(...rs.map((r) => Math.abs(r.gapPhysical - r.expected))))} | ${E(Math.max(...rs.map((r) => Math.abs(r.gapDisplay - r.gapPhysical))))} | ${rs.filter((r) => r.sunk).length} |`); }
fs.writeFileSync(path.join(OUT, 'h2h3-measurements.md'), md.join('\n') + '\n', 'utf8');
fs.copyFileSync(PRE, path.join(OUT, 'h2h3-pre.json')); fs.copyFileSync(POST, path.join(OUT, 'h2h3-post.json'));
