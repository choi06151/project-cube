// T0 원본(r1·r2) → observation/1 r2.3 변환 기준 모델(설계 검증용). 원본을 수정하지 않고 읽기만 한다.
// 원본에 없는 값은 임의로 채우지 않고 마커로 표시하거나 근거와 함께 derived 로 표기한다.
'use strict';
const fs = require('fs');
const rd = f => JSON.parse(fs.readFileSync(f, 'utf8').replace(/^﻿/, ''));
const MARK = reason => ({ status: 'notCollected', reason });
const FACE = '0,0,-1'; // derived: run.json.entryDirection(r2)/review.md 38행(r1) + 지형 지문(face-find r2 142/142, r1 25/25)

function convertR2(before, run, fileName) {
  const caveSamples = before.samples.filter(s => s.kind === 'cave-floor');
  const mapPresent = caveSamples.some(s => !s.noFloor);
  const complete = before.ready.buildingCave === false;
  const caveMap = mapPresent
    ? { state: 'present', complete: complete ? true : false, source: 'derived', evidence: 'cave-floor 표본 중 바닥 있음 ≥1(굴 지도 존재의 증명) + ready.buildingCave=false(전개 완료)' }
    : { state: 'notCollected', complete: MARK('지도 존재를 증명할 표본이 없음'), source: 'derived-unknown', evidence: 'cave-floor 표본이 모두 noFloor: 지도 null/미완성/연결 없음을 구분할 수 없음' };
  const samples = before.samples.map(s => {
    const row = { faceId: FACE, id: s.id, kind: s.kind };
    if (s.noFloor) {
      row.presence = 'noFloor';
      row.noFloorReason = (caveMap.state === 'present' && caveMap.complete === true) ? 'column' : 'unknown';
      row.f = { 'logic.u': s.logic.u, 'logic.v': s.logic.v };
      return row;
    }
    row.presence = 'present';
    row.f = { 'logic.u': s.logic.u, 'logic.v': s.logic.v, 'logic.h': s.logic.h, 'logic.column': s.logic.column, 'logic.sunk': s.logic.sunk, 'logic.surfaceH': s.logic.surfaceH, 'coords.display': s.display, 'coords.canonical': s.canonical };
    row.vis = { viewport: s.viewport, inFrustum: s.inFrustum, chunkExists: s.chunkExists };
    // 원본 센티널 -1 은 observation/1 에서 금지: 미측정 마커로 바꾸고 사유를 원본 의미로 복원한다
    row.vis.geomOccluders = s.geomOccluders === -1 ? { status: 'notMeasured', reason: s.kind === 'far-terrain' ? 'notRequested(수집기가 먼 지형은 가림을 재지 않음)' : (!s.chunkExists ? 'noChunk' : 'unknown') } : s.geomOccluders;
    row.vis.meshDist = s.meshDist === -1 ? { status: 'notMeasured', reason: 'noNeighborMesh' } : s.meshDist;
    return row;
  });
  const chunks = before.chunks.map(c => ({
    faceId: FACE, id: c.key,
    f: { fullHash: c.fullHash, vhash: c.vhash, vertexCount: c.verts, triangleCount: c.tris, materials: c.materials === '' ? [] : c.materials.split('|'), subMeshCount: c.subMeshes, localToWorld: MARK('T0 원본에 없음'), subMeshRangesHash: MARK('T0 원본에 없음') },
    sig: { storedSig: c.storedSig, recomputedSig: c.recomputedSig, near: c.near, passage: c.passage },
  }));
  return {
    schema: 'observation/1', contractRevision: 'r2.3', source: { kind: 't0-r2', file: fileName },
    collection: { status: 'ok', complete: true, errors: [] },
    scope: { mode: 'single', observedFaces: [FACE], activeFace: FACE, faceSource: 'derived', faceEvidence: ['run.json.entryDirection=[0,0,-1]', 'face-find r2 142/142', 'face-find r1 25/25', 'scene _startScrambled=0 → CompletedForSeed(rotation [])'] },
    fixed: { seed: before.explorer.seed, slotId: before.explorer.slot, rotationHistory: { status: 'derived', value: [], evidence: '_startScrambled=0 → RunLayout.CompletedForSeed(ScrambleMoves=[]) + 복원 스크립트에 회전 호출 없음' }, anchor: { u: before.explorer.u, v: before.explorer.v, feet: before.explorer.feet }, gridReference: before.explorer.gridReference },
    caveMap, samples, chunks,
    cutawayState: { worldCutawayNull: before.explorer.worldCutawayNull, explorerCutawayNull: before.explorer.explorerCutawayNull },
    ready: before.ready, viewUp: before.explorer.faceUp, label: before.label,
  };
}
function convertR1(sample, fileName) {
  const samples = sample.samples.map(s => ({
    faceId: FACE, id: s.id, presence: 'present',
    f: { 'logic.u': s.u, 'logic.v': s.v, 'logic.h': s.h, 'logic.column': MARK('r1 원본에 없음'), 'logic.sunk': s.sunk, 'logic.surfaceH': MARK('r1 원본에 없음'), 'coords.display': s.screen, 'coords.canonical': s.canonical },
  }));
  const chunks = Object.entries(sample.signatures).map(([k, v]) => ({
    faceId: FACE, id: k.replace(/[() ]/g, ''),
    f: { fullHash: MARK('r1 원본에 없음'), vhash: MARK('r1 원본에 없음'), vertexCount: MARK('r1 원본에 없음'), triangleCount: MARK('r1 원본에 없음'), materials: MARK('r1 원본에 없음'), subMeshCount: MARK('r1 원본에 없음'), localToWorld: MARK('r1 원본에 없음'), subMeshRangesHash: MARK('r1 원본에 없음') },
    sig: { storedSig: v, recomputedSig: MARK('r1 원본에 없음') },
  }));
  return {
    schema: 'observation/1', contractRevision: 'r2.3', source: { kind: 't0-r1', file: fileName },
    collection: { status: 'ok', complete: true, errors: [] },
    scope: { mode: 'single', observedFaces: [FACE], activeFace: FACE, faceSource: 'derived', faceEvidence: ['review.md:38 EnterSlot(6,(0,0,-1))', 'face-find r1 25/25'] },
    fixed: { seed: sample.seed, slotId: sample.slot, rotationHistory: { status: 'derived', value: [] }, anchor: { u: sample.u, v: sample.v, feet: sample.feet }, gridReference: sample.gridReference },
    caveMap: { state: 'notCollected', complete: MARK('r1 원본에 없음') }, samples, chunks, viewUp: sample.faceUp,
  };
}
module.exports = { convertR2, convertR1, FACE, rd, MARK };
