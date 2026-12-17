// T0 원본(r1·r2) → observation/1 변환기(A2-C). 원본은 읽기 전용이다. 원본에 없는 값은 임의 기본값 없이
// 명시 마커(notCollected/notMeasured)나 근거를 단 derived 로 표시한다(정본 §5.1.2, §5.7.1).
'use strict';
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');

const FACE = '0,0,-1';           // derived: 입력 기록(entryDirection)+직렬화 값(_startScrambled=0)+지형 지문(r2 142/142, r1 25/25)
const mark = (reason) => ({ status: 'notCollected', reason });
const notMeasured = (reason) => ({ status: 'notMeasured', reason });
const sha256 = (buf) => crypto.createHash('sha256').update(buf).digest('hex');

const SPACE = { screen: 'coords.display', display: 'coords.display', screenH1: 'coords.displayH1', displayH1: 'coords.displayH1', canonical: 'coords.canonical', world: 'coords.unityWorld', viewport: 'coords.viewport' };
/** r1·r2 의 공간 이름을 observation/1 이름으로. 이름만 같고 의미가 다른 변환을 막기 위해 미지의 이름은 거부한다(A2-17). */
function mapSpaceName(name) { if (!Object.prototype.hasOwnProperty.call(SPACE, name)) throw new Error(`알 수 없는 공간 이름: ${name}`); return SPACE[name]; }

function faceBlock(source, evidence, viewUp) {
  return { normal: [0, 0, -1], index: 4, source, evidence, viewUp: viewUp === undefined ? mark('원본에 faceUp 없음') : viewUp };
}
const scopeDerived = () => ({ mode: 'single', observedFaces: [FACE], activeFace: FACE });

function ready2(r) {
  const settled = r.jobActive === false && r.pendingList === 0 && r.signatureMinus1 === 0 && r.streamRemaining === 0 && r.caveChanged === false;
  return { ...r, settled };
}
const STATE_KEYS_MISSING = ['isUnderRoof', 'isSunk', 'inCaveSpace', 'needsFullCollision', 'seeThrough', 'arrivalReady'];
function stateKeys(covered, inCave, cutawayNull) {
  const o = { legacyCovered: covered, inCave, worldCutawayActive: !cutawayNull };
  for (const k of STATE_KEYS_MISSING) o[k] = mark('원본에 의미 키 없음(다른 키로 채우지 않는다)');
  return o;
}

function convertR2(b, fileName, ringEntries) {
  const caveSamples = b.samples.filter((s) => s.kind === 'cave-floor');
  const mapPresent = caveSamples.some((s) => !s.noFloor);
  const complete = b.ready.buildingCave === false;
  const caveMap = mapPresent
    ? { state: 'present', complete, source: 'derived', evidence: 'cave-floor 표본 중 바닥 있음 ≥1(굴 지도 존재의 구성적 증명) + ready.buildingCave 로 전개 완료 판정' }
    : { state: 'notCollected', complete: mark('지도 존재를 증명할 표본이 없음'), source: 'derived-unknown', evidence: 'cave-floor 표본이 모두 noFloor: 지도 null·미완성·연결 없음을 구분할 수 없음' };
  const samples = b.samples.map((s) => {
    const row = { faceId: FACE, id: s.id, kind: s.kind };
    if (s.noFloor) {
      row.presence = 'noFloor';
      row.noFloorReason = caveMap.state === 'present' && caveMap.complete === true ? 'column' : 'unknown';
      row.f = { 'logic.u': s.logic.u, 'logic.v': s.logic.v };
      return row;
    }
    row.presence = 'present';
    row.f = { 'logic.u': s.logic.u, 'logic.v': s.logic.v, 'logic.h': s.logic.h, 'logic.column': s.logic.column, 'logic.sunk': s.logic.sunk, 'logic.surfaceH': s.logic.surfaceH, [mapSpaceName('display')]: s.display, [mapSpaceName('canonical')]: s.canonical };
    row.x = { [mapSpaceName('displayH1')]: s.displayH1, [mapSpaceName('world')]: s.world };
    row.vis = {
      viewport: s.viewport, inFrustum: s.inFrustum, chunkExists: s.chunkExists,
      // 원본 센티널 -1 은 observation/1 에 들어오지 않는다: 미측정 마커로 바꾸고 원본 의미를 사유로 남긴다
      geomOccluders: s.geomOccluders === -1 ? notMeasured(s.kind === 'far-terrain' ? 'notRequested(수집기가 먼 지형은 가림을 재지 않음)' : !s.chunkExists ? 'noChunk' : 'unknown') : s.geomOccluders,
      meshDist: s.meshDist === -1 ? notMeasured('noNeighborMesh') : s.meshDist,
    };
    return row;
  });
  const chunks = b.chunks.map((c) => ({
    faceId: FACE, id: c.key,
    f: { fullHash: c.fullHash, vhash: c.vhash, vertexCount: c.verts, triangleCount: c.tris, materials: c.materials === '' ? [] : c.materials.split('|'), subMeshCount: c.subMeshes, localToWorld: mark('T0 원본에 없음'), subMeshRangesHash: mark('T0 원본에 없음') },
    sig: { storedSig: c.storedSig, recomputedSig: c.recomputedSig, near: c.near, passage: c.passage },
    x: { nearByCutaway: c.nearByCutaway, rendererEnabled: c.rendererEnabled, active: c.active, boundsCenter: c.boundsCenter, boundsSize: c.boundsSize },
  }));
  const ring = (ringEntries || []).filter((e) => e.pixelW === 1280 && e.pixelH === 720);
  return {
    caveMap, samples, chunks,
    face: faceBlock('derived', ['run.json.entryDirection=[0,0,-1]', 'scene _startScrambled=0 → CompletedForSeed(ScrambleMoves=[])', '지형 지문(face-find) r2 142/142'], b.explorer.faceUp),
    scope: scopeDerived(),
    fixed: {
      seed: b.explorer.seed, slotId: b.explorer.slot,
      rotationHistory: { status: 'derived', value: [], evidence: '_startScrambled=0 → CompletedForSeed(ScrambleMoves=[]); 복원 스크립트에 회전 호출 없음' },
      anchor: { u: b.explorer.u, v: b.explorer.v, feet: b.explorer.feet }, gridReference: b.explorer.gridReference,
    },
    snapshotCamera: { ...b.camera },
    capture: {
      renderFrame: mark('ring↔PNG 연결 정보 없음(1280×720 항목이 둘 이상이면 어느 것인지 기록돼 있지 않다)'),
      renderW: ring.length ? 1280 : mark('ring 항목 없음'), renderH: ring.length ? 720 : mark('ring 항목 없음'), imageW: mark('PNG 를 읽지 않음'), imageH: mark('PNG 를 읽지 않음'),
      pixelOrigin: 'top-left', yAxis: 'down', pixelConvention: 'edge', originSource: 'images.ps1:66',
    },
    timeScale: b.timeScale, ready: ready2(b.ready),
    stateKeys: stateKeys(b.explorer.covered, b.explorer.inCave, b.explorer.worldCutawayNull),
    cutawayState: { worldCutawayNull: b.explorer.worldCutawayNull, explorerCutawayNull: b.explorer.explorerCutawayNull },
    meta: { label: b.label, frame: b.frame },
  };
}

function convertR1(s) {
  const samples = s.samples.map((r) => ({
    faceId: FACE, id: r.id, presence: 'present',
    f: { 'logic.u': r.u, 'logic.v': r.v, 'logic.h': r.h, 'logic.column': mark('r1 원본에 없음'), 'logic.sunk': r.sunk, 'logic.surfaceH': mark('r1 원본에 없음'), [mapSpaceName('screen')]: r.screen, [mapSpaceName('canonical')]: r.canonical },
    x: { [mapSpaceName('screenH1')]: r.screenH1 },
  }));
  const chunks = Object.entries(s.signatures).map(([k, v]) => ({
    faceId: FACE, id: k.replace(/[() ]/g, ''),
    f: { fullHash: mark('r1 원본에 없음'), vhash: mark('r1 원본에 없음'), vertexCount: mark('r1 원본에 없음'), triangleCount: mark('r1 원본에 없음'), materials: mark('r1 원본에 없음'), subMeshCount: mark('r1 원본에 없음'), localToWorld: mark('r1 원본에 없음'), subMeshRangesHash: mark('r1 원본에 없음') },
    sig: { storedSig: v, recomputedSig: mark('r1 원본에 없음') },
  }));
  const ready = { chunkCount: s.chunkCount };
  for (const k of ['jobActive', 'jobKey', 'pendingList', 'signatureMinus1', 'streamRemaining', 'buildingCave', 'caveChanged', 'settled']) ready[k] = mark('r1 원본에 없음');
  return {
    caveMap: { state: 'notCollected', complete: mark('r1 원본에 없음') }, samples, chunks,
    face: faceBlock('derived', ['review.md:38 EnterSlot(6,(0,0,-1))', '지형 지문(face-find) r1 25/25'], s.faceUp),
    scope: scopeDerived(),
    fixed: { seed: s.seed, slotId: s.slot, rotationHistory: { status: 'derived', value: [], evidence: '_startScrambled=0' }, anchor: { u: s.u, v: s.v, feet: s.feet }, gridReference: s.gridReference },
    snapshotCamera: mark('r1 원본에 view/proj 행렬 없음'), capture: { renderFrame: mark('r1 해당 없음') }, timeScale: mark('r1 원본에 없음'), ready,
    stateKeys: stateKeys(s.covered, s.inCave, s.worldCutawayNull),
    cutawayState: { worldCutawayNull: s.worldCutawayNull, explorerCutawayNull: s.explorerCutawayNull },
    meta: { mode: s.mode, frame: s.frame },
  };
}

function base(kind, fileName, sha) {
  return { schema: 'observation/1', contractRevision: 'r2.3', source: { kind, files: [fileName], sha256: [sha] }, collection: { status: 'ok', complete: true, errors: [] } };
}
const failed = (kind, fileName, sha, msg) => ({ schema: 'observation/1', contractRevision: 'r2.3', source: { kind, files: [fileName], sha256: [sha] }, collection: { status: 'error', complete: false, errors: [msg] } });

/** 원문(JSON 텍스트) → observation/1. 파싱 실패·필수 구조 부재는 collection=error 로 표시하고 값을 만들지 않는다. */
function convertText(text, fileName, kind, ringEntries) {
  const sha = sha256(Buffer.from(text, 'utf8'));
  let j;
  try { j = JSON.parse(String(text).replace(/^﻿/, '')); } catch (e) { return failed(kind, fileName, sha, `JSON 파싱 실패: ${e.message}`); }
  try {
    if (kind === 't0-r2') {
      if (!Array.isArray(j.samples) || !Array.isArray(j.chunks) || !j.ready || !j.explorer || !j.camera) throw new Error('필수 구조(samples·chunks·ready·explorer·camera) 없음');
      return { ...base(kind, fileName, sha), ...convertR2(j, fileName, ringEntries) };
    }
    if (kind === 't0-r1') {
      if (!Array.isArray(j.samples) || !j.signatures || typeof j.seed !== 'number') throw new Error('필수 구조(samples·signatures·seed) 없음');
      return { ...base(kind, fileName, sha), ...convertR1(j) };
    }
    throw new Error(`알 수 없는 종류: ${kind}`);
  } catch (e) { return failed(kind, fileName, sha, e.message); }
}

function kindOf(file) {
  const n = path.basename(file);
  if (/^r2b-.*-before\.json$/.test(n)) return 't0-r2';
  if (/^sample-.*\.json$/.test(n)) return 't0-r1';
  return null;
}
function convertT0File(file) {
  const kind = kindOf(file);
  if (!kind) throw new Error(`T0 원본 파일 이름이 아님: ${file}`);
  const buf = fs.readFileSync(file);
  const obs = convertText(buf.toString('utf8'), path.basename(file), kind, readRing(file, kind));
  obs.source.sha256 = [sha256(buf)];   // 원문 텍스트가 아니라 파일 바이트의 해시(A2-10 과 같은 정의)
  return obs;
}
function readRing(file, kind) {
  if (kind !== 't0-r2') return undefined;
  try { return JSON.parse(fs.readFileSync(file.replace(/-before\.json$/, '-ring.json'), 'utf8').replace(/^﻿/, '')).entries; } catch { return undefined; }
}

const STATES = ['A-entrance-natural', 'B0-natural-on', 'B1-off', 'B2-on', 'B3-off', 'C0-natural-on', 'C1-off', 'C2-on', 'C3-off'];
const R1_NAMES = ['a-off-settled', 'a-off-switch', 'b-on-settled', 'b-on-switch', 'c-off-settled', 'c-off-switch'];
/** T0 원본 15개의 경로. r2 9상태 + r1 6표본. */
function t0Files(root) {
  const ev = path.join(root, 'production/evidence');
  return [
    ...STATES.map((s) => ({ kind: 't0-r2', state: s, path: path.join(ev, '20261217-094105-T0-r2/raw', `r2b-${s}-before.json`) })),
    ...R1_NAMES.map((n) => ({ kind: 't0-r1', state: n, path: path.join(ev, '20261216-200454-T0-r1', `sample-${n}.json`) })),
  ];
}

/** "<sha256>  <상대경로>" 목록의 원본 해시 검증(A2-10). 불일치·부재는 보고하고 호출자가 비교 불가(2)로 처리한다. */
function verifySourceHashes(listFile, root) {
  const lines = fs.readFileSync(listFile, 'utf8').split(/\r?\n/).map((l) => l.trim()).filter(Boolean);
  const bad = []; let ok = 0;
  for (const l of lines) {
    const m = /^([0-9a-fA-F]{64})\s+\*?(.+)$/.exec(l);
    if (!m) { bad.push({ file: l, reason: 'format' }); continue; }
    const p = path.join(root, m[2]);
    if (!fs.existsSync(p)) { bad.push({ file: m[2], reason: 'missing' }); continue; }
    if (sha256(fs.readFileSync(p)) !== m[1].toLowerCase()) bad.push({ file: m[2], reason: 'mismatch' }); else ok++;
  }
  return { total: lines.length, ok, bad };
}

module.exports = { convertText, convertT0File, t0Files, verifySourceHashes, mapSpaceName, FACE, kindOf, sha256 };
