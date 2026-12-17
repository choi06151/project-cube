// observation/1 스키마 검사(정본 §5.7.1). 한 행의 모든 결함을 모은다(첫 결함에서 멈추지 않는다: HO-02·HO-04).
// 결함 종류: dup · nonFinite · fieldMissing · schema · noFloorHasCoords · faceMissing · wrongOwner
'use strict';
const { NORM, normOccluders, isMarker, isNotMeasured } = require('./num.js');

/** [필드, 형, present 에서 필수, noFloor 에서 허용] */
const SAMPLE_FIELDS = [
  ['logic.u', 'f32', true, true], ['logic.v', 'f32', true, true], ['logic.h', 'int', true, false],
  ['logic.column', 'intx2', true, false], ['logic.sunk', 'int', true, false], ['logic.surfaceH', 'int', true, false],
  ['coords.display', 'f32x3', true, false], ['coords.canonical', 'f32x3', true, false],
];
const CHUNK_T0 = [['fullHash', 'hex16'], ['vhash', 'f64'], ['vertexCount', 'int'], ['triangleCount', 'int'], ['materials', 'strArr'], ['subMeshCount', 'int']];
const CHUNK_NEW = [...CHUNK_T0, ['localToWorld', 'f32x16'], ['subMeshRangesHash', 'hex16']];
const PRESENCE = ['present', 'noFloor', 'notCollected'];
const REASONS = ['column', 'mapAbsent', 'mapIncomplete', 'unknown'];

const getF = (row, name) => (row.f ? row.f[name] : undefined);
const keyOf = (r) => `${r.faceId}|${r.id}`;

function visibilityDefects(r) {
  const v = r.vis, out = [];
  if (!v) return out;
  if (v.viewport !== undefined) {
    const n = NORM.f32x3(v.viewport);
    if (n.k === 'nonFinite') out.push(['nonFinite', 'vis.viewport']);
    else if (n.k !== 'ok') out.push(['schema', 'vis.viewport']);
    else if (v.inFrustum !== undefined) {   // viewport 는 범위 제약이 없다. inFrustum 은 재계산 값과 같아야 하는 파생이다.
      const [x, y, z] = n.v; const re = z > 0 && x >= 0 && x <= 1 && y >= 0 && y <= 1;
      if (re !== v.inFrustum) out.push(['schema', 'vis.inFrustum 재계산 불일치']);
    }
  }
  if (v.geomOccluders !== undefined) {
    const n = normOccluders(v.geomOccluders);
    if (n.k === 'sentinel') out.push(['schema', 'vis.geomOccluders 센티널(-1): 미측정은 notMeasured 마커']);
    else if (!['ok', 'notMeasured', 'marker'].includes(n.k)) out.push(['schema', 'vis.geomOccluders']);
  }
  if (v.meshDist !== undefined && !isNotMeasured(v.meshDist) && !isMarker(v.meshDist)) {
    const n = NORM.f32(v.meshDist);
    if (n.k === 'nonFinite') out.push(['nonFinite', 'vis.meshDist']);
    else if (n.k !== 'ok' || n.v < 0) out.push(['schema', 'vis.meshDist 센티널·음수']);
  }
  return out;
}

/** 정규화 결과 하나의 결함 [[type, detail], …]. 배열은 나온 종류마다 하나씩(비유한과 형 오류가 함께 있어도 둘 다). */
function kindDefects(name, n) {
  const out = [];
  for (const k of n.ks || [n.k]) {
    if (k === 'nonFinite') out.push(['nonFinite', name]);
    else if (k === 'type' || k === 'range' || k === 'notMeasured') out.push(['schema', `${name}:${k}`]);
  }
  return out;
}

/** 한 행의 결함 목록 [[type, detail], …] */
function rowDefects(spec, r) {
  const defects = [];
  const pres = spec.hasPresence ? r.presence : 'present';
  if (spec.hasPresence && !PRESENCE.includes(pres)) { defects.push(['schema', 'presence 값']); return defects; }
  if (pres === 'present') {
    for (const [name, type, req] of spec.fields) {
      const n = NORM[type](getF(r, name));
      if (n.k === 'missing' && req) defects.push(['fieldMissing', name]);
      else defects.push(...kindDefects(name, n));
    }
    if (spec.hasPresence) defects.push(...visibilityDefects(r));
  } else if (pres === 'noFloor') {
    for (const [name, , , nfOk] of spec.fields) if (!nfOk && getF(r, name) !== undefined) defects.push(['noFloorHasCoords', name]);
    if (!REASONS.includes(r.noFloorReason)) defects.push(['schema', 'noFloorReason 누락·값']);
    // noFloor 최종 판정(§5.3.2.2)은 u·v 를 전제한다: 누락·형 오류=미검증, 비유한=실패. 명시 마커는 필드 한정 비교 불가로 남는다.
    for (const name of ['logic.u', 'logic.v']) {
      const n = NORM.f32(getF(r, name));
      if (n.k === 'missing') defects.push(['fieldMissing', name]); else defects.push(...kindDefects(name, n));
    }
  }
  return defects;
}

const isObj = (v) => v !== null && typeof v === 'object' && !Array.isArray(v);
const validId = (v) => typeof v === 'string' && v.length > 0;

/** 관찰 범위의 면 목록. scope 가 무효이면 null(소유 면을 판정할 수 없다). */
function scopeFaces(obs) {
  const sc = obs && obs.scope;
  const of = isObj(sc) ? sc.observedFaces : null;
  return Array.isArray(of) && of.length > 0 && of.every(validId) ? of : null;
}

/**
 * 표(samples|chunks) 한 쪽의 자체 유효성. 다른 쪽·기준선 내용과 독립이다.
 * 반환: tableOk(표 배열 존재), keysAll(소유 면이 확정된 행의 키), valid(Map key→row), invalid(Map key→[types]), defects({type: [keys]}), unassignedIds
 * 표 배열이 없는 것(수집기 스키마 위반)과 빈 배열(정상 수집된 0행)은 다르다. scope 가 무효이면 면 소속 검사만 건너뛰고 행 검사는 계속한다.
 */
function validateRows(spec, obs) {
  const table = obs ? obs[spec.table] : undefined;
  const rows = Array.isArray(table) ? table : [];
  const faces = scopeFaces(obs);
  const res = { tableOk: Array.isArray(table), keysAll: new Set(), valid: new Map(), invalid: new Map(), defects: {}, unassignedIds: new Set() };
  const add = (type, key) => { (res.defects[type] = res.defects[type] || []).push(key); };
  const seen = new Map(), usable = [];
  rows.forEach((r, i) => {
    if (!isObj(r)) { add('rowInvalid', `#${i}`); return; }
    if (!validId(r.id)) { add('idInvalid', `${typeof r.faceId === 'string' ? r.faceId : '?'}|#${i}`); return; }
    if (typeof r.faceId !== 'string' || !r.faceId) { add('faceMissing', `?|${r.id}`); res.unassignedIds.add(r.id); return; }
    if (faces && !faces.includes(r.faceId)) { add('wrongOwner', keyOf(r)); res.unassignedIds.add(r.id); return; }
    const k = keyOf(r); res.keysAll.add(k); seen.set(k, (seen.get(k) || 0) + 1); usable.push(r);
  });
  const dups = new Set([...seen].filter(([, c]) => c > 1).map(([k]) => k));
  for (const k of dups) { add('dup', k); res.invalid.set(k, ['dup']); }
  for (const r of usable) {
    const k = keyOf(r); if (dups.has(k)) continue;
    const ds = rowDefects(spec, r);
    if (ds.length) { res.invalid.set(k, ds.map((d) => d[0])); for (const [t] of ds) add(t, k); } else res.valid.set(k, r);
  }
  return res;
}

const SPECS = {
  samples: { table: 'samples', hasPresence: true, fields: SAMPLE_FIELDS },
  chunksT0: { table: 'chunks', hasPresence: false, fields: CHUNK_T0.map(([n, t]) => [n, t, true]) },
  chunksNew: { table: 'chunks', hasPresence: false, vhashConsistency: true, fields: CHUNK_NEW.map(([n, t]) => [n, t, true]) },
};

/** scope 구조 결함 목록(없으면 []). validateObservation 과 compareObservations 가 같은 기준을 쓴다. 활성 면 명시 마커는 S3 가 비교 불가로 처리한다. */
function scopeDefects(obs) {
  const sc = obs && obs.scope, out = [];
  if (!isObj(sc)) return ['scope 없음'];
  if (!['single', 'multi'].includes(sc.mode)) out.push('mode');
  const of = sc.observedFaces;
  if (!Array.isArray(of) || !of.length || !of.every(validId)) out.push('observedFaces');
  else {
    if (new Set(of).size !== of.length) out.push('observedFaces 중복');
    if (sc.mode === 'single' && of.length !== 1) out.push('single 인데 면 수≠1');
    if (sc.mode === 'multi' && of.length < 2) out.push('multi 인데 면 수<2');
  }
  if (typeof sc.activeFace === 'string') { if (Array.isArray(of) && of.length && !of.includes(sc.activeFace)) out.push('activeFace 가 observedFaces 밖'); }
  else if (!isMarker(sc.activeFace)) out.push('activeFace');
  return out;
}

/** face 구조 결함 목록(없으면 []). normal 은 활성 면과 같은 면의 법선이어야 한다. */
function faceDefects(obs) {
  const f = obs && obs.face, out = [];
  if (!isObj(f)) return ['face 없음'];
  if (!['collected', 'derived', 'notCollected'].includes(f.source)) out.push('source');
  else if (f.source === 'derived' && !(Array.isArray(f.evidence) && f.evidence.length)) out.push('derived 면의 근거(evidence) 없음');
  if (f.source === 'notCollected') return out;           // 법선 미수집은 S3 가 비교 불가로 처리
  const nOk = Array.isArray(f.normal) && f.normal.length === 3 && f.normal.every((x) => NORM.int(x).k === 'ok');
  if (!nOk) out.push('normal');
  const idx = NORM.int(f.index);
  if (idx.k !== 'ok' || idx.v < 0 || idx.v > 5) out.push('index');
  const af = obs.scope && obs.scope.activeFace;
  if (nOk && typeof af === 'string' && f.normal.join(',') !== af) out.push('normal≠scope.activeFace');
  return out;
}

/** observation/1 전체의 구조·표 검사. 정상 T0 데이터가 거부되지 않아야 한다. compareObservations 와 같은 scope·face·표 기준을 쓴다. */
function validateObservation(obs, { chunkSpec = 'T0' } = {}) {
  const defects = [];
  const bad = (type, where) => defects.push({ type, where });
  if (!obs || obs.schema !== 'observation/1') { bad('schemaVersion', obs && obs.schema); return { ok: false, defects }; }
  const c = obs.collection;
  if (!c || !['ok', 'error'].includes(c.status) || typeof c.complete !== 'boolean') bad('collection', '수집 표지(status/complete)');
  else if (c.status === 'ok' && c.complete !== true) bad('incompleteButOk', 'status=ok 인데 complete=false');
  if (c && c.status === 'error') return { ok: false, defects };
  for (const w of scopeDefects(obs)) bad('scope', w);
  const fx = obs.fixed || {};
  if (NORM.int(fx.seed).k !== 'ok') bad('fixed', 'seed');
  if (NORM.int(fx.slotId).k !== 'ok') bad('fixed', 'slotId');
  if (!fx.rotationHistory) bad('fixed', 'rotationHistory');
  if (!fx.anchor || ['u', 'v'].some((k) => NORM.f32(fx.anchor[k]).k !== 'ok') || NORM.int(fx.anchor.feet).k !== 'ok') bad('fixed', 'anchor');
  for (const w of faceDefects(obs)) bad('face', w);
  if (!obs.caveMap || !['present', 'absent', 'notCollected'].includes(obs.caveMap.state)) bad('caveMap', 'caveMap.state');
  for (const [name, spec] of [['samples', SPECS.samples], ['chunks', chunkSpec === 'NEW' ? SPECS.chunksNew : SPECS.chunksT0]]) {
    if (!Array.isArray(obs[name])) { bad('table', `${name} 배열 없음`); continue; }
    const v = validateRows(spec, obs);
    for (const [t, keys] of Object.entries(v.defects)) bad(`${name}.${t}`, keys.slice(0, 3).join(','));
  }
  for (const r of Array.isArray(obs.chunks) ? obs.chunks : []) {
    if (!isObj(r)) continue;
    const s = r.sig || {};
    if (typeof s.storedSig === 'number') {
      if (s.near !== undefined && s.near !== (s.storedSig >= 0 ? s.storedSig & 3 : -1)) bad('chunks.nearDerived', r.id);
      if (s.passage !== undefined && s.passage !== (s.storedSig >= 0 ? s.storedSig >> 2 : -1)) bad('chunks.passageDerived', r.id);
    }
    const m = getF(r, 'materials'), n = getF(r, 'subMeshCount');
    if (Array.isArray(m) && typeof n === 'number' && m.length !== n) bad('chunks.subMeshCountMismatch', r.id);
  }
  return { ok: defects.length === 0, defects };
}

module.exports = { scopeFaces, scopeDefects, faceDefects, kindDefects, visibilityDefects, SPECS, SAMPLE_FIELDS, validateRows, validateObservation, rowDefects, keyOf, getF, REASONS, PRESENCE };
