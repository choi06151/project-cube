// A1 r2.3 읽기 전용(r2.2 스크립트 사본 + r2.3 행 추가): observation/1 필드가 r1·r2 원본의 어느 경로에서 오는지 파일별로 실제 존재·타입을 대조한다.
// 사용: node contract-check.js <evidence 루트> <출력 폴더>
const fs = require('fs'), path = require('path');
const [ev, outDir] = process.argv.slice(2);
const rd = f => JSON.parse(fs.readFileSync(f, 'utf8').replace(/^﻿/, ''));
const R1 = path.join(ev, '20261216-200454-T0-r1'), R2 = path.join(ev, '20261217-094105-T0-r2');
const states = ['A-entrance-natural', 'B0-natural-on', 'B1-off', 'B2-on', 'B3-off', 'C0-natural-on', 'C1-off', 'C2-on', 'C3-off'];
const r2before = states.map(s => rd(path.join(R2, 'raw', `r2b-${s}-before.json`)));
const r1samples = ['a-off-settled', 'a-off-switch', 'b-on-settled', 'b-on-switch', 'c-off-settled', 'c-off-switch'].map(n => rd(path.join(R1, `sample-${n}.json`)));
const r2run = rd(path.join(R2, 'run.json')), r1run = rd(path.join(R1, 'run.json'));
const rings = states.map(s => rd(path.join(R2, 'raw', `r2b-${s}-ring.json`)));
const overlays = states.map(s => rd(path.join(R2, 'captures/overlay', `r2b-${s}-overlay.json`)));
// 경로 해석: a.b[].c → 배열이면 모든 원소의 값 목록
function get(o, p) { let cur = [o]; for (const seg of p.split('.')) { const arr = seg.endsWith('[]'); const k = arr ? seg.slice(0, -2) : seg; const nx = []; for (const c of cur) { if (c == null || !(k in c)) continue; const v = c[k]; if (arr) { if (Array.isArray(v)) nx.push(...v); } else nx.push(v); } cur = nx; } return cur; }
function typ(v) { if (Array.isArray(v)) return `array[${v.length}]`; if (v === null) return 'null'; return typeof v; }
function probe(files, p, elemPath) { let present = 0, total = files.length, types = new Set(), ex; for (const f of files) { const vs = get(f, p); if (vs.length) { present++; types.add(typ(vs[0])); ex = ex === undefined ? vs[0] : ex; } } return { present, total, types: [...types].join('/'), ex }; }
const fmt = r => r ? `${r.present}/${r.total} ${r.types}` : '—';
// [observation/1 필드, r1 파일군/경로, r2 파일군/경로]
const rows = [
  ['face.viewUp (← faceUp)', ['r1s', 'faceUp'], ['r2b', 'explorer.faceUp']],
  ['seed', ['r1s', 'seed'], ['r2b', 'explorer.seed']],
  ['slotId (StandingSlotId)', ['r1s', 'slot'], ['r2b', 'explorer.slot']],
  ['anchor.u', ['r1s', 'u'], ['r2b', 'explorer.u']],
  ['anchor.v', ['r1s', 'v'], ['r2b', 'explorer.v']],
  ['anchor.feet', ['r1s', 'feet'], ['r2b', 'explorer.feet']],
  ['entry.normal (← entryDirection)', ['r1run', 'entryDirection'], ['r2run', 'entryDirection']],
  ['legacyCovered', ['r1s', 'covered'], ['r2b', 'explorer.covered']],
  ['inCave', ['r1s', 'inCave'], ['r2b', 'explorer.inCave']],
  ['worldCutawayNull', ['r1s', 'worldCutawayNull'], ['r2b', 'explorer.worldCutawayNull']],
  ['explorerCutawayNull', ['r1s', 'explorerCutawayNull'], ['r2b', 'explorer.explorerCutawayNull']],
  ['collisionMode (collisionLeak)', ['r1s', 'collisionMode'], ['r2b', 'explorer.collisionMode']],
  ['generation.gridReference', ['r1s', 'gridReference'], ['r2b', 'explorer.gridReference']],
  ['snapshotCamera.pos', ['r1s', 'camPos'], ['r2b', 'camera.pos']],
  ['snapshotCamera.view[16]', null, ['r2b', 'camera.view']],
  ['snapshotCamera.proj[16]', null, ['r2b', 'camera.proj']],
  ['snapshotCamera.pixelW', null, ['r2b', 'camera.pixelW']],
  ['snapshotCamera.screen', ['r1s', 'screen'], ['r2b', 'camera.screenW']],
  ['timeScale', null, ['r2b', 'timeScale']],
  ['ready.jobActive', null, ['r2b', 'ready.jobActive']],
  ['ready.pendingList', null, ['r2b', 'ready.pendingList']],
  ['ready.caveChanged', null, ['r2b', 'ready.caveChanged']],
  ['ready.signatureMinus1', null, ['r2b', 'ready.signatureMinus1']],
  ['ready.streamRemaining', null, ['r2b', 'ready.streamRemaining']],
  ['ready.buildingCave', null, ['r2b', 'ready.buildingCave']],
  ['ready.chunkCount', ['r1s', 'chunkCount'], ['r2b', 'ready.chunkCount']],
  ['samples[].id', ['r1s', 'samples[].id'], ['r2b', 'samples[].id']],
  ['samples[].kind', null, ['r2b', 'samples[].kind']],
  ['samples[].presence (noFloor)', null, ['r2b', 'samples[].noFloor']],
  ['samples[].logic{u,v,h,sunk,surfaceH}', ['r1s', 'samples[].u'], ['r2b', 'samples[].logic']],
  ['samples[].coords.display (← screen)', ['r1s', 'samples[].screen'], ['r2b', 'samples[].display']],
  ['samples[].coords.displayH1 (← screenH1)', ['r1s', 'samples[].screenH1'], ['r2b', 'samples[].displayH1']],
  ['samples[].coords.canonical', ['r1s', 'samples[].canonical'], ['r2b', 'samples[].canonical']],
  ['samples[].coords.unityWorld', null, ['r2b', 'samples[].world']],
  ['samples[].coords.viewport', null, ['r2b', 'samples[].viewport']],
  ['samples[].inFrustum', null, ['r2b', 'samples[].inFrustum']],
  ['samples[].meshDist', null, ['r2b', 'samples[].meshDist']],
  ['samples[].geomOccluders', null, ['r2b', 'samples[].geomOccluders']],
  ['chunks[].key', null, ['r2b', 'chunks[].key']],
  ['chunks[].storedSig', ['r1s', 'signatures'], ['r2b', 'chunks[].storedSig']],
  ['chunks[].recomputedSig', null, ['r2b', 'chunks[].recomputedSig']],
  ['chunks[].near (파생)', null, ['r2b', 'chunks[].near']],
  ['chunks[].passage (파생)', null, ['r2b', 'chunks[].passage']],
  ['chunks[].vertexCount (← verts)', null, ['r2b', 'chunks[].verts']],
  ['chunks[].triangleCount (← tris)', null, ['r2b', 'chunks[].tris']],
  ['chunks[].vhash', null, ['r2b', 'chunks[].vhash']],
  ['chunks[].fullHash', null, ['r2b', 'chunks[].fullHash']],
  ['chunks[].materials', null, ['r2b', 'chunks[].materials']],
  ['chunks[].subMeshCount (← subMeshes)', null, ['r2b', 'chunks[].subMeshes']],
  ['chunks[].nearByCutaway', null, ['r2b', 'chunks[].nearByCutaway']],
  ['chunks[].rendererEnabled/active', null, ['r2b', 'chunks[].rendererEnabled']],
  ['chunks[].bounds{center,size}', null, ['r2b', 'chunks[].boundsCenter']],
  ['chunks[].goId/meshId (식별 전용)', null, ['r2b', 'chunks[].goId']],
  ['chunks[].localToWorld[16]', null, ['r2b', 'chunks[].localToWorld']],
  ['chunks[].subMeshRangesHash', null, ['r2b', 'chunks[].subMeshRanges']],
  ['collisionChunks[]', null, ['r2b', 'collisionChunks']],
  ['capture.ring[].{frame,view,proj,pixelW,pixelH}', null, ['ring', 'entries[].frame']],
  ['capture.ring[].view', null, ['ring', 'entries[].view']],
  ['capture.imageW/H (overlay.width/height)', null, ['overlay', 'width']],
  ['capture.overlay.projected[].{px,py,inFrustum}', null, ['overlay', 'projected[].px']],
  ['capture.pixelOrigin/yAxis (기록)', null, ['overlay', 'pixelOrigin']],
  ['capture.ringEntryLink (기록)', null, ['overlay', 'ringFrame']],
  ['hero.meshNearest', null, ['r2b', 'hero.meshNearest']],
  ['[r2.3] samples[].coords.viewport (범위 제한 없음, z≤0 허용)', null, ['r2b', 'samples[].viewport']],
  ['[r2.3] samples[].geomOccluders (원본 센티널 −1 → notMeasured)', null, ['r2b', 'samples[].geomOccluders']],
  ['[r2.3] samples[].meshDist (센티널 −1 → notMeasured)', null, ['r2b', 'samples[].meshDist']],
  ['[r2.3] samples[].chunkExists', null, ['r2b', 'samples[].chunkExists']],
  ['[r2.3] caveMap 존재·전개 완료(ready.buildingCave)', null, ['r2b', 'ready.buildingCave']],
  ['[r2.3] caveMap.state (원본 필드 없음 → 파생: cave-floor present≥1)', null, ['r2b', 'caveMap']],
  ['[r2.3] scope.observedFaces / activeFace (원본 필드 없음 → derived)', null, ['r2b', 'scope']],
  ['[r2.3] chunks[].materials (파이프 구분 문자열, 재질 이름에 파이프 없음은 별도 확인)', null, ['r2b', 'chunks[].materials']],
];
const sets = { r1s: r1samples, r1run: [r1run], r2b: r2before, r2run: [r2run], ring: rings, overlay: overlays };
const L = ['# observation/1 필드 ↔ 원본 경로 대조 (contract-check.js, 실제 파일 열람)', '', '| observation/1 필드 | r1 경로 → 존재/타입 | r2 경로 → 존재/타입 |', '|---|---|---|'];
const res = [];
for (const [name, a, b] of rows) {
  const x = a ? probe(sets[a[0]], a[1]) : null, y = b ? probe(sets[b[0]], b[1]) : null;
  L.push(`| ${name} | ${a ? `\`${a[1]}\` → ${fmt(x)}` : '원본 없음'} | ${b ? `\`${b[1]}\` → ${fmt(y)}` : '원본 없음'} |`);
  res.push({ field: name, r1: a ? { path: a[1], ...x, ex: undefined } : null, r2: b ? { path: b[1], ...y, ex: undefined } : null });
}
// 원본에 없는 필드는 "미수집" 이어야 한다: 0/N 인 행을 요약
const missing = res.filter(r => (r.r2 && r.r2.present === 0)).map(r => r.field);
L.push('', `r2 원본에 **없는**(0/N) 필드: ${missing.join(', ') || '없음'}`);
L.push('', '참고(r2 raw 외 위치): 입구 면 법선은 `run.json.entryDirection`=' + JSON.stringify(r2run.entryDirection) + ' (r1은 `review.md` 38행의 `EnterSlot(6,(0,0,-1))` 텍스트 기록, run.json 필드는 없음)');
fs.mkdirSync(outDir, { recursive: true });
fs.writeFileSync(path.join(outDir, 'observation-contract-check.table.md'), L.join('\n'));
fs.writeFileSync(path.join(outDir, 'observation-contract-check.json'), JSON.stringify(res, null, 1));
console.log(L.join('\n'));
