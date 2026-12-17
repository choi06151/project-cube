// R1-3: 변경 전(기준선 raw) ↔ 변경 후(T1 r1 post-collect raw) 의 viewport(투영) 값 독립 비교. 원본은 읽기만 한다.
// 사용: node viewport-compare.js <repoRoot> <outDir>
'use strict';
const fs = require('node:fs'), path = require('node:path');
const [ROOT, OUT] = process.argv.slice(2).map((p) => path.resolve(p));
fs.mkdirSync(OUT, { recursive: true });
const PRE = path.join(ROOT, 'production/evidence/20261217-1520-T1-pre-baseline/raw');
const POST = path.join(ROOT, 'production/evidence/20261217-1715-T1-r1/post-collect/raw');
const rd = (f) => JSON.parse(fs.readFileSync(f, 'utf8').replace(/^﻿/, ''));
const f32 = Math.fround;
const same16 = (a, b) => a.length === b.length && a.every((x, i) => f32(x) === f32(b[i]));
const md = []; const say = (s = '') => { md.push(s); console.log(s); };
const result = { cameraCompare: {}, perSession: [], summary: {} };
say('# R1-3 viewport 전후 독립 비교 (원본 raw, 읽기 전용)');
say('');
say('| 점 | 세션 | 카메라 view 동일 | proj 동일 | 해상도(전/후) | pinned(전/후) | 표본 수 | viewport 비교 가능 | 불가 | 최대 |Δx| | 최대 |Δy| | 최대 |Δz| | 최악 표본(필드 최대) |');
say('|---|---|---|---|---|---|---|---|---|---|---|---|---|');
let allMax = { dx: 0, dy: 0, dz: 0 };
for (const P of ['A', 'B', 'C']) for (const S of ['N1', 'N2']) for (const i of [1, 2, 3]) {
  const fn = `${P}-${S}-screen-${i}.json`;
  const a = rd(path.join(PRE, fn)), b = rd(path.join(POST, fn));
  const ca = a.camera, cb = b.camera;
  const viewSame = same16(ca.view, cb.view), projSame = same16(ca.proj, cb.proj);
  const resSame = ca.pixelW === cb.pixelW && ca.pixelH === cb.pixelH;
  const A = new Map(a.samples.map((s) => [s.id, s])), B = new Map(b.samples.map((s) => [s.id, s]));
  let comparable = 0, notComparable = 0, mx = { dx: 0, dy: 0, dz: 0, id: '' }; const reasons = {};
  let worst = { id: '', d: -1, comp: '' };
  const rows = [];
  for (const id of new Set([...A.keys(), ...B.keys()])) {
    const sa = A.get(id), sb = B.get(id);
    if (!sa || !sb) { notComparable++; reasons['표본 한쪽 없음'] = (reasons['표본 한쪽 없음'] || 0) + 1; continue; }
    if (!sa.viewport || !sb.viewport) { notComparable++; reasons['viewport 필드 없음'] = (reasons['viewport 필드 없음'] || 0) + 1; continue; }
    comparable++;
    const d = sa.viewport.map((x, k) => Math.abs(f32(x) - f32(sb.viewport[k])));
    rows.push({ id, pre: sa.viewport, post: sb.viewport, d, inFrustumPre: sa.inFrustum, inFrustumPost: sb.inFrustum });
    if (d[0] > mx.dx) mx.dx = d[0]; if (d[1] > mx.dy) mx.dy = d[1]; if (d[2] > mx.dz) mx.dz = d[2];
    const m = Math.max(...d); if (m > worst.d) worst = { id, d: m, comp: ['x', 'y', 'z'][d.indexOf(m)] };
  }
  allMax.dx = Math.max(allMax.dx, mx.dx); allMax.dy = Math.max(allMax.dy, mx.dy); allMax.dz = Math.max(allMax.dz, mx.dz);
  const rec = { file: fn, viewSame, projSame, resSame, resPre: [ca.pixelW, ca.pixelH], resPost: [cb.pixelW, cb.pixelH], pinnedPre: ca.pinned, pinnedPost: cb.pinned, samples: [A.size, B.size], comparable, notComparable, reasons, max: mx, worst, frustumFlips: rows.filter((r) => r.inFrustumPre !== r.inFrustumPost).length, rows };
  result.perSession.push(rec);
  say(`| ${P} | ${S}-${i} | ${viewSame} | ${projSame} | ${ca.pixelW}x${ca.pixelH}/${cb.pixelW}x${cb.pixelH} | ${ca.pinned}/${cb.pinned} | ${A.size}/${B.size} | ${comparable} | ${notComparable} | ${mx.dx.toExponential(3)} | ${mx.dy.toExponential(3)} | ${mx.dz.toExponential(3)} | ${worst.id}(${worst.comp} ${worst.d.toExponential(3)}) |`);
}
// 카메라가 전후 같은 세션쌍(view·proj 완전 일치)에서만 viewport 차이가 "투영 입력이 같은 비교"다.
const sameCam = result.perSession.filter((r) => r.viewSame && r.projSame && r.resSame);
const nonCam = result.perSession.filter((r) => !(r.viewSame && r.projSame && r.resSame));
say('');
say(`- 비교한 파일 쌍 ${result.perSession.length}개(점 3 × 세션 N1·N2 × 3회). 카메라 view·proj·해상도가 전후 **완전 일치**하는 쌍: ${sameCam.length}개, 불일치: ${nonCam.length}개.`);
const agg = (arr) => ({ pairs: arr.length, comparable: arr.reduce((s, r) => s + r.comparable, 0), notComparable: arr.reduce((s, r) => s + r.notComparable, 0), maxDx: Math.max(0, ...arr.map((r) => r.max.dx)), maxDy: Math.max(0, ...arr.map((r) => r.max.dy)), maxDz: Math.max(0, ...arr.map((r) => r.max.dz)), nonzero: arr.reduce((s, r) => s + r.rows.filter((x) => x.d.some((v) => v > 0)).length, 0), flips: arr.reduce((s, r) => s + r.frustumFlips, 0) });
result.summary = { all: agg(result.perSession), sameCamera: agg(sameCam), differentCamera: agg(nonCam) };
say('- 요약(JSON): ' + JSON.stringify(result.summary));
// 점별 카메라 정착 상태
say(''); say('## 점별 카메라 행렬 차이(전 첫 세션 vs 후 첫 세션)');
for (const P of ['A', 'B', 'C']) {
  const a = rd(path.join(PRE, `${P}-N1-screen-1.json`)).camera, b = rd(path.join(POST, `${P}-N1-screen-1.json`)).camera;
  const dv = Math.max(...a.view.map((x, k) => Math.abs(f32(x) - f32(b.view[k])))), dp = Math.max(...a.proj.map((x, k) => Math.abs(f32(x) - f32(b.proj[k]))));
  const dpos = a.pos.map((x, k) => f32(b.pos[k]) - f32(x));
  result.cameraCompare[P] = { maxViewDiff: dv, maxProjDiff: dp, posDelta: dpos, pinnedPre: a.pinned, pinnedPost: b.pinned };
  say(`- ${P}: view 최대 성분차 ${dv}, proj 최대 성분차 ${dp}, pos Δ [${dpos.join(', ')}], pinned ${a.pinned}/${b.pinned}`);
}
fs.writeFileSync(path.join(OUT, 'viewport-compare.md'), md.join('\n') + '\n', 'utf8');
fs.writeFileSync(path.join(OUT, 'viewport-compare.json'), JSON.stringify(result, null, 1) + '\n', 'utf8');
