// A2-7 가시성 7개념(정본 §5.7.1 G8)을 한 이름으로 합치지 않고 개념마다 따로 판정한다. A2-30 가시성 스키마.
'use strict';
const V = require('./verdict.js');
const S = require('./schema.js');
const { NORM, isMarker, isNotMeasured } = require('./num.js');
const O = require('./overlay.js');

const marker = (v) => isMarker(v) || isNotMeasured(v);
const f32 = (v) => NORM.f32(v);

/** A2-30: 한 표본의 vis 하나. 비유한=1, 그 밖의 스키마 위반(센티널·재계산 불일치)=미검증 2. */
function checkVisSchemaImpl(vis) {
  const defects = S.visibilityDefects({ vis: isObj(vis) ? vis : undefined });
  const checks = [
    V.check('V.nonFinite', defects.some(([t]) => t === 'nonFinite') ? 'fail' : 'pass', '비유한 값'),
    V.check('V.schema', defects.some(([t]) => t === 'schema') ? 'unverified' : 'pass', defects.filter(([t]) => t === 'schema').map(([, d]) => d).join('; ')),
  ];
  return V.finish(checks);
}

const isObj = (v) => v !== null && typeof v === 'object' && !Array.isArray(v);
const tableOf = (o, name) => (isObj(o) && Array.isArray(o[name]) ? o[name].filter(isObj) : []);
const rowMap = (o) => new Map(tableOf(o, 'samples').map((r) => [`${r.faceId}|${r.id}`, r]));
/** 개념마다 (대상 행 수, 불일치 목록, 비교 불가 목록, 양쪽 미측정 수)를 모아 판정한다. */
function conceptCheck(id, why, B, C, pick, eq) {
  const bm = rowMap(B), cm = rowMap(C);
  const diff = [], inc = []; let compared = 0, bothNM = 0;
  for (const [k, br] of bm) {
    const cr = cm.get(k); if (!cr) continue;
    const bp = pick(br), cp = pick(cr);
    if (bp === undefined && cp === undefined) continue;
    if (bp === undefined || cp === undefined) { inc.push(k); continue; }
    const bn = marker(bp), cn = marker(cp);
    if (bn && cn) { bothNM++; continue; }
    if (bn !== cn) { inc.push(k); continue; }
    compared++; if (!eq(bp, cp)) diff.push(k);
  }
  if (diff.length) return V.check(id, 'fail', `${why} 불일치: ${diff.join(', ')}`, diff.length);
  if (inc.length) return V.check(id, 'incomparable', `${why}: 한쪽만 미측정·미수집(0 과 구분): ${inc.join(', ')}`, inc.length);
  if (compared === 0) return V.check(id, 'incomparable', `${why}: 비교 가능한 행 없음(양쪽 미측정 ${bothNM})`);
  return V.check(id, 'pass', '', compared);
}

const chunkMap = (o) => new Map(tableOf(o, 'chunks').map((c) => [`${c.faceId}|${c.key || c.id}`, c]));
function rendererCheck(B, C) {
  const bm = chunkMap(B), cm = chunkMap(C), diff = []; let n = 0;
  for (const [k, b] of bm) {
    const c = cm.get(k); if (!c || !b.x || !c.x) continue;
    for (const f of ['rendererEnabled', 'active']) { if (b.x[f] === undefined || c.x[f] === undefined) continue; n++; if (b.x[f] !== c.x[f]) diff.push(`${k}.${f}`); }
  }
  if (diff.length) return V.check('VIS6.renderer', 'fail', `렌더러 상태 불일치: ${diff.join(', ')}`, diff.length);
  return n === 0 ? V.check('VIS6.renderer', 'incomparable', '비교 가능한 렌더러 상태 없음') : V.check('VIS6.renderer', 'pass', '', n);
}

/** opts.pixelCompare: 개념 7(실제 화면 식별)을 요청. 요청이 없으면 미실행, 연결이 불명이면 비교 불가, pixelDiffCount 로 일치 여부를 받는다. */
function compareVisibilityImpl(B, C, opts) {
  opts = isObj(opts) ? opts : {};
  const checks = [];
  const cmp = (id, why, pick, eq) => checks.push(conceptCheck(id, why, B, C, pick, eq));
  const eqPlain = (a, b) => a === b;
  cmp('VIS1.presence', '표본 존재', (r) => r.presence, eqPlain);
  cmp('VIS2.chunkMesh', '청크 메시 존재', (r) => (r.vis ? r.vis.chunkExists : undefined), eqPlain);
  cmp('VIS3.meshDist', '메시 거리', (r) => (r.vis ? r.vis.meshDist : undefined), (a, b) => f32(a).v === f32(b).v);
  cmp('VIS4.frustum', '화면 범위', (r) => (r.vis ? r.vis.inFrustum : undefined), eqPlain);
  cmp('VIS5.occluders', '기하학적 가림', (r) => (r.vis ? r.vis.geomOccluders : undefined), eqPlain);
  checks.push(rendererCheck(B, C));
  if (!opts.pixelCompare) checks.push(V.check('VIS7.screenId', 'notrun', '픽셀 비교를 요청하지 않음'));
  else {
    const link = O.checkPixelLink(C.capture);
    if (link.exit !== 0) checks.push(V.check('VIS7.screenId', 'incomparable', 'ring↔PNG 연결 확인 전에는 화면 식별을 비교하지 않는다'));
    else if (typeof opts.pixelDiffCount !== 'number') checks.push(V.check('VIS7.screenId', 'unverified', '픽셀 차이 수가 제공되지 않음'));
    else checks.push(V.check('VIS7.screenId', opts.pixelDiffCount === 0 ? 'pass' : 'fail', '캡처 픽셀 차이', opts.pixelDiffCount));
  }
  return V.finish(checks);
}

const checkVisSchema = V.guarded('checkVisSchema', checkVisSchemaImpl);
const compareVisibility = V.guarded('compareVisibility', compareVisibilityImpl);
module.exports = { checkVisSchema, compareVisibility };
