// A1 r2.2 읽기 전용 분석: T0 r2/r1 원본의 표본 구조·noFloor·오버레이 좌표·메시 해시·faceUp·직렬화 정밀도를 집계한다.
// 사용: node t0-sample-analysis.js <T0-r2 폴더> <T0-r1 폴더> <출력 폴더>
const fs = require('fs'), path = require('path');
const [r2, r1, outDir] = process.argv.slice(2);
const rd = f => JSON.parse(fs.readFileSync(f, 'utf8').replace(/^﻿/, ''));
const R = {};
const states9 = ['A-entrance-natural', 'B0-natural-on', 'B1-off', 'B2-on', 'B3-off', 'C0-natural-on', 'C1-off', 'C2-on', 'C3-off'];

// ---------- 1. 표본 구조 (r2b 9상태, v1 5상태) ----------
function sampleStats(j) {
  const ids = j.samples.map(s => s.id);
  const kinds = {}; let noFloor = 0, withDisplay = 0, withCanonical = 0, withViewport = 0, withLogic = 0, noFloorNoDisplay = 0;
  const noFloorIds = [], fieldPresence = {};
  for (const s of j.samples) {
    kinds[s.kind] = (kinds[s.kind] || 0) + 1;
    if (s.noFloor) { noFloor++; noFloorIds.push(s.id); }
    if (s.display) withDisplay++; if (s.canonical) withCanonical++; if (s.viewport) withViewport++; if (s.logic) withLogic++;
    if (s.noFloor && !s.display) noFloorNoDisplay++;
    for (const k of Object.keys(s)) fieldPresence[k] = (fieldPresence[k] || 0) + 1;
  }
  return { idCount: ids.length, uniqueIds: new Set(ids).size, noFloor, noFloorIds, coordCount: withDisplay, withCanonical, withViewport, withLogic, noFloorNoDisplay, kinds, fieldPresence, ids };
}
R.r2b = {}; R.v1 = {};
for (const st of states9) {
  const j = rd(path.join(r2, 'raw', `r2b-${st}-before.json`)); R.r2b[st] = sampleStats(j);
  const o = rd(path.join(r2, 'captures/overlay', `r2b-${st}-overlay.json`));
  R.r2b[st].overlayProjected = o.projected.length;
  R.r2b[st].overlayIdsEqualCoordIds = JSON.stringify(o.projected.map(p => p.id).sort()) === JSON.stringify(j.samples.filter(s => !s.noFloor).map(s => s.id).sort());
}
for (const st of ['A-entrance-natural', 'B0-natural-on', 'B1-off', 'B2-on', 'B3-off']) {
  const f = path.join(r2, 'raw', `v1-${st}-before.json`); if (fs.existsSync(f)) R.v1[st] = sampleStats(rd(f));
}
const tot = (o, k) => Object.values(o).reduce((a, s) => a + s[k], 0);
R.totals = { r2bStates: 9, idsPerState: [...new Set(Object.values(R.r2b).map(s => s.idCount))], noFloorTotal: tot(R.r2b, 'noFloor'), coordTotal: tot(R.r2b, 'coordCount'), overlayTotal: tot(R.r2b, 'overlayProjected'), v1IdCount: Object.values(R.v1).map(s => s.idCount), v1NoFloor: Object.values(R.v1).map(s => s.noFloor), v1Coord: Object.values(R.v1).map(s => s.coordCount) };
const idSets = Object.values(R.r2b).map(s => JSON.stringify(s.ids)); R.totals.allStatesSameIdOrder = new Set(idSets).size;
// C 상태에서만 noFloor가 나온다. noFloor 위치의 id가 C0~C3에서 같은가?
R.noFloorIdsByState = Object.fromEntries(Object.entries(R.r2b).map(([k, s]) => [k, s.noFloorIds]));
// r1
R.r1 = {};
for (const n of ['a-off-settled', 'a-off-switch', 'b-on-settled', 'b-on-switch', 'c-off-settled', 'c-off-switch']) {
  const f = path.join(r1, `sample-${n}.json`); if (!fs.existsSync(f)) continue; const j = rd(f);
  R.r1[n] = { samples: j.samples.length, uniqueIds: new Set(j.samples.map(s => s.id)).size, noFloor: j.samples.filter(s => s.noFloor).length, signatures: Array.isArray(j.signatures) ? j.signatures.length : typeof j.signatures, chunkCount: j.chunkCount, faceUp: j.faceUp, sampleFields: Object.keys(j.samples[0]) };
}

// ---------- 2. faceUp 전수 ----------
const faceUps = {};
for (const f of fs.readdirSync(path.join(r2, 'raw')).filter(n => /-(before|after)\.json$/.test(n))) { const j = rd(path.join(r2, 'raw', f)); const k = JSON.stringify(j.explorer.faceUp); (faceUps[k] = faceUps[k] || []).push(f); }
R.faceUpDistinctR2 = Object.fromEntries(Object.entries(faceUps).map(([k, v]) => [k, v.length]));
const faceUpR1 = {};
for (const f of fs.readdirSync(r1).filter(n => /^sample-.*\.json$/.test(n))) { const j = rd(path.join(r1, f)); const k = JSON.stringify(j.faceUp); faceUpR1[k] = (faceUpR1[k] || 0) + 1; }
R.faceUpDistinctR1 = faceUpR1;

// ---------- 3. 오버레이 좌표 재계산 (P3-1) ----------
const F32 = Math.fround;
R.overlay = { states: {}, summary: {} };
let nAll = 0, nMatchExact = 0, nWithin005 = 0, maxDx = 0, maxDy = 0, frustumMismatch = 0, rangeIssues = 0, ids = 0;
for (const st of states9) {
  const j = rd(path.join(r2, 'raw', `r2b-${st}-before.json`));
  const o = rd(path.join(r2, 'captures/overlay', `r2b-${st}-overlay.json`));
  const W = o.width, H = o.height; const byId = new Map(j.samples.map(s => [s.id, s]));
  let n = 0, exact = 0, w005 = 0, mdx = 0, mdy = 0, fm = 0, topLeftCheck = 0, flippedCheck = 0;
  for (const p of o.projected) {
    const s = byId.get(p.id); const vp = s.viewport; n++;
    const px = vp[0] * W, py = (1 - vp[1]) * H;               // images.ps1:66 의 식
    const rpx = Math.round(px * 10) / 10, rpy = Math.round(py * 10) / 10;
    const dx = Math.abs(p.px - px), dy = Math.abs(p.py - py);
    // [Math]::Round(x,1) 은 PS 5.1에서 은행가 반올림 → 한 자리 반올림 오차 허용폭 0.05
    if (p.px === rpx && p.py === rpy) exact++; if (dx <= 0.0500001 && dy <= 0.0500001) w005++;
    mdx = Math.max(mdx, dx); mdy = Math.max(mdy, dy);
    const frustum = vp[2] > 0 && vp[0] >= 0 && vp[0] <= 1 && vp[1] >= 0 && vp[1] <= 1;
    if (frustum !== p.inFrustum || s.inFrustum !== p.inFrustum) fm++;
    // 원점 판별: 뷰포트 y(아래=0)를 그대로 쓰면(좌하단 원점) py' = vp[1]*H 와 같아지는지
    if (Math.abs(p.py - vp[1] * H) <= 0.0500001) flippedCheck++; else topLeftCheck++;
  }
  R.overlay.states[st] = { width: W, height: H, aspect: W / H, count: n, exactRoundMatch: exact, within005: w005, maxDx: mdx, maxDy: mdy, inFrustumMismatch: fm, pyEqualsBottomLeftOrigin: flippedCheck, pyEqualsTopLeftOrigin: topLeftCheck };
  nAll += n; nMatchExact += exact; nWithin005 += w005; maxDx = Math.max(maxDx, mdx); maxDy = Math.max(maxDy, mdy); frustumMismatch += fm;
}
R.overlay.summary = { overlayCoordsTotal: nAll, exactRoundMatch: nMatchExact, within005: nWithin005, mismatchBeyond005: nAll - nWithin005, maxDx, maxDy, inFrustumMismatch: frustumMismatch };
// 이미지 해상도와 스냅샷 카메라 종횡비
R.overlay.aspect = { snapshot: [1920, 1080], image: [1280, 720], same: 1920 / 1080 === 1280 / 720 };

// ---------- 4. 청크/메시 필드와 해시 의미 ----------
const chunkFields = {}, vhEqFullNe = [], fullEqVhNe = [];
let chunkCount = 0, nullMesh = 0;
const refState = rd(path.join(r2, 'raw', 'r2b-B0-natural-on-before.json'));
R.chunk = { fieldList: Object.keys(refState.chunks[0]), count: refState.chunks.length, materialsExample: refState.chunks.find(c => c.materials).materials, subMeshesDistinct: [...new Set(refState.chunks.map(c => c.subMeshes))] };
for (const c of refState.chunks) { chunkCount++; if (!c.verts) nullMesh++; }
R.chunk.noMeshChunks = nullMesh;
R.chunk.nearHistogram = refState.chunks.reduce((a, c) => (a[c.near] = (a[c.near] || 0) + 1, a), {});
R.chunk.passageHistogram = refState.chunks.reduce((a, c) => (a[c.passage] = (a[c.passage] || 0) + 1, a), {});
// 같은 키 비교: 상태 쌍(B0 vs B1/B2/B3, C0 vs C1.., A)에서 vhash/fullHash 일치 여부를 교차 집계
const stateChunks = Object.fromEntries(states9.map(st => [st, new Map(rd(path.join(r2, 'raw', `r2b-${st}-before.json`)).chunks.map(c => [c.key, c]))]));
let pairs = 0, bothEq = 0, vEqFNe = 0, vNeFEq = 0, bothNe = 0; const exVEqFNe = [];
for (let i = 0; i < states9.length; i++) for (let k = i + 1; k < states9.length; k++) {
  const A = stateChunks[states9[i]], B = stateChunks[states9[k]];
  for (const [key, a] of A) { const b = B.get(key); if (!b) continue; pairs++;
    const ve = a.vhash === b.vhash, fe = a.fullHash === b.fullHash;
    if (ve && fe) bothEq++; else if (ve && !fe) { vEqFNe++; if (exVEqFNe.length < 5) exVEqFNe.push({ pair: [states9[i], states9[k]], key, vhash: a.vhash, fullA: a.fullHash, fullB: b.fullHash }); } else if (!ve && fe) vNeFEq++; else bothNe++; }
}
R.hashCrossStates = { chunkPairsCompared: pairs, bothEqual: bothEq, vhashEqualFullDifferent: vEqFNe, vhashDifferentFullEqual: vNeFEq, bothDifferent: bothNe, examples: exVEqFNe };
// 같은 상태 안에서 vhash가 같은 서로 다른 청크가 있는가(가중 합의 충돌 가능성)
const vcount = {}; for (const c of refState.chunks) { if (c.verts) { const k = c.vhash; (vcount[k] = vcount[k] || []).push(c.key); } }
R.vhashCollisionWithinState = Object.values(vcount).filter(a => a.length > 1).length;

// ---------- 5. 직렬화 정밀도 (r1 vs r2, float32 시각) ----------
const j1 = rd(path.join(r1, 'sample-b-on-settled.json'));
const j2 = rd(path.join(r2, 'raw', 'v1-B0-natural-on-before.json')); // r1 B 위치와 같은 기준점의 r2 수집기 값
const cmp = { camPosDoubleEqual: 0, camPosFloat32Equal: 0, camPosN: 3, faceUpDoubleEqual: 0, faceUpFloat32Equal: 0, faceUpN: 3, focusDoubleEqual: 0, focusFloat32Equal: 0, focusN: 3 };
for (let i = 0; i < 3; i++) {
  // r1 camPos / r2 camera.pos; r1 faceUp / r2 explorer.faceUp
  if (j1.camPos[i] === j2.camera.pos[i]) cmp.camPosDoubleEqual++; if (F32(j1.camPos[i]) === F32(j2.camera.pos[i])) cmp.camPosFloat32Equal++;
  if (j1.faceUp[i] === j2.explorer.faceUp[i]) cmp.faceUpDoubleEqual++; if (F32(j1.faceUp[i]) === F32(j2.explorer.faceUp[i])) cmp.faceUpFloat32Equal++;
  if (j1.focus[i] === j2.explorer.focus[i]) cmp.focusDoubleEqual++; if (F32(j1.focus[i]) === F32(j2.explorer.focus[i])) cmp.focusFloat32Equal++;
}
cmp.example = { r1FaceUp: j1.faceUp, r2FaceUp: j2.explorer.faceUp, r1CamPos: j1.camPos, r2CamPos: j2.camera.pos };
// 표본 좌표 직렬화: r1 screen vs r2 display(같은 id)
let sNum = 0, sDbl = 0, sF32 = 0;
const m2 = new Map(j2.samples.filter(s => !s.noFloor).map(s => [s.id, s]));
for (const s of j1.samples) { const t = m2.get(s.id); if (!t) continue; for (let i = 0; i < 3; i++) { sNum++; if (s.screen[i] === t.display[i]) sDbl++; if (F32(s.screen[i]) === F32(t.display[i])) sF32++; } }
cmp.sampleScreenVsDisplay = { components: sNum, doubleEqual: sDbl, float32Equal: sF32, idsCommon: j1.samples.filter(s => m2.has(s.id)).length };
R.serialization = cmp;

fs.mkdirSync(outDir, { recursive: true });
fs.writeFileSync(path.join(outDir, 't0-sample-analysis.json'), JSON.stringify(R, (k, v) => k === 'ids' ? undefined : v, 1));
// 요약 출력
const L = [];
L.push('# T0 r2 표본·noFloor·오버레이 집계 (t0-sample-analysis.js)');
L.push('| 상태 | ID 수 | 고유 ID | noFloor | 좌표(display) 수 | 오버레이 좌표 | 오버레이 id=좌표 id |'); L.push('|---|---|---|---|---|---|---|');
for (const st of states9) { const s = R.r2b[st]; L.push(`| ${st} | ${s.idCount} | ${s.uniqueIds} | ${s.noFloor} | ${s.coordCount} | ${s.overlayProjected} | ${s.overlayIdsEqualCoordIds} |`); }
L.push(`\n합계: noFloor ${R.totals.noFloorTotal}, 좌표 ${R.totals.coordTotal}, 오버레이 좌표 ${R.totals.overlayTotal}; 9상태 ID 순서 동일 집합 수 ${R.totals.allStatesSameIdOrder}`);
L.push(`v1(r2 수집기, r1 위치) 5상태: ID ${R.totals.v1IdCount}, noFloor ${R.totals.v1NoFloor}, 좌표 ${R.totals.v1Coord}`);
L.push('\nnoFloor id (C 상태): ' + JSON.stringify(R.noFloorIdsByState['C0-natural-on']));
L.push('\n## 오버레이 좌표 재계산'); L.push('| 상태 | 크기 | 개수 | 반올림 일치 | ±0.05 이내 | 최대 dx | 최대 dy | inFrustum 불일치 | py=상단원점식 | py=하단원점식 |'); L.push('|---|---|---|---|---|---|---|---|---|---|');
for (const st of states9) { const s = R.overlay.states[st]; L.push(`| ${st} | ${s.width}x${s.height} | ${s.count} | ${s.exactRoundMatch} | ${s.within005} | ${s.maxDx.toExponential(2)} | ${s.maxDy.toExponential(2)} | ${s.inFrustumMismatch} | ${s.pyEqualsTopLeftOrigin} | ${s.pyEqualsBottomLeftOrigin} |`); }
L.push('\n요약: ' + JSON.stringify(R.overlay.summary));
L.push('\nfaceUp 서로 다른 값(r2 raw before/after): ' + JSON.stringify(R.faceUpDistinctR2) + '\nfaceUp 서로 다른 값(r1 sample): ' + JSON.stringify(R.faceUpDistinctR1));
L.push('\n청크 필드: ' + R.chunk.fieldList.join(', ') + `; 청크 ${R.chunk.count}, 메시 없는 청크 ${R.chunk.noMeshChunks}; subMeshes 값 ${JSON.stringify(R.chunk.subMeshesDistinct)}; materials 예 ${R.chunk.materialsExample}`);
L.push('near 분포 ' + JSON.stringify(R.chunk.nearHistogram) + ' passage 분포 ' + JSON.stringify(R.chunk.passageHistogram));
L.push('상태 쌍 교차 청크 비교: ' + JSON.stringify({ ...R.hashCrossStates, examples: undefined }) + `; 같은 상태 안 vhash 충돌 그룹 ${R.vhashCollisionWithinState}`);
L.push('직렬화(r1 vs r2 수집기, 같은 B 위치): ' + JSON.stringify(R.serialization));
L.push('r1 표본 구조: ' + JSON.stringify(R.r1));
fs.writeFileSync(path.join(outDir, 't0-sample-analysis.md'), L.join('\n'));
console.log(L.join('\n'));
