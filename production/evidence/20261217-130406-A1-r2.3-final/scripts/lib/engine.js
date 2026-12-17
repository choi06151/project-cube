// A1 r2.3 판정 엔진(설계 검증용 기준 모델). A2 검사기가 아니다. 계약: 3부 §5.3(판정 순서·독립성), §5.1.2(면), §3.3.1(단면), §3.4.1(충돌).
// 입력은 observation/1 r2.3 형태의 객체이며 추상 문자열이 아니라 실제 행(복합 키 포함)이다.
'use strict';
const { NORM, isMarker, isNotMeasured } = require('./num.js');

// 판정 → 종료 코드. notrun 은 코드 없음(집계 제외, 보고에는 사유 기재)
const CODE = { pass: 0, fail: 1, nosample: 3, incomparable: 2, unverified: 2, untriggered: 2, unattributed: 2, notrun: null };
const PRI = { 1: 4, 3: 3, 2: 2, 0: 1 };
const agg = codes => codes.filter(c => c !== null && c !== undefined).reduce((a, c) => (PRI[c] > PRI[a] ? c : a), 0);
function finish(checks) { const codes = checks.map(c => CODE[c.status]); return { checks, exit: agg(codes), failedIds: checks.filter(c => c.status === 'fail').map(c => c.id) }; }
const mk = (checks) => (id, status, reason, n) => checks.push({ id, status, reason, n: n === undefined ? null : n });

const faceKey = n => n.join(','); // 면 식별자: 큐브 월드 축 정수 법선 "x,y,z". viewUp 은 쓰지 않는다.

// ---- 표 사양 ----
const SPEC = {
  samples: {
    table: 'samples', hasPresence: true,
    fields: [ // [이름, 형, present 필수, noFloor 허용]
      ['logic.u', 'f32', true, true], ['logic.v', 'f32', true, true], ['logic.h', 'int', true, false], ['logic.column', 'intx2', true, false], ['logic.sunk', 'int', true, false], ['logic.surfaceH', 'int', true, false],
      ['coords.display', 'f32x3', true, false], ['coords.canonical', 'f32x3', true, false],
    ],
    // 가시성(G8) 필드는 값 비교 대상이 아니라 스키마 검사 대상(범위·센티널)이다
    visibility: true,
  },
  chunksT0: { table: 'chunks', hasPresence: false, fields: [['fullHash', 'hex16', true], ['vhash', 'f64', true], ['vertexCount', 'int', true], ['triangleCount', 'int', true], ['materials', 'strArr', true], ['subMeshCount', 'int', true]] },
  chunksNew: { table: 'chunks', hasPresence: false, consistency: ['vhash'], fields: [['fullHash', 'hex16', true], ['vhash', 'f64', true], ['vertexCount', 'int', true], ['triangleCount', 'int', true], ['materials', 'strArr', true], ['subMeshCount', 'int', true], ['localToWorld', 'f32x16', true], ['subMeshRangesHash', 'hex16', true]] },
};
const getF = (row, name) => row.f ? row.f[name] : undefined;
const keyOf = r => `${typeof r.faceId === 'string' ? r.faceId : '?'}|${r.id}`;

// ---- 한 쪽 관찰의 자체 유효성(다른 쪽·기준선 내용과 독립) ----
function validateSide(spec, obs, role) {
  const rows = obs[spec.table] || [];
  const faces = (obs.scope && obs.scope.observedFaces) || [];
  const res = { keysAll: new Set(), valid: new Map(), invalid: new Map(), unassignedIds: new Set(), defects: {}, extras: 0 };
  const defect = (type, key) => { (res.defects[type] = res.defects[type] || []).push(key); };
  const seen = new Map();
  for (const r of rows) {
    if (typeof r.faceId !== 'string') { defect('faceMissing', `?|${r.id}`); res.unassignedIds.add(r.id); continue; }
    if (!faces.includes(r.faceId)) { defect('wrongOwner', keyOf(r)); res.unassignedIds.add(r.id); continue; }
    const k = keyOf(r); res.keysAll.add(k);
    seen.set(k, (seen.get(k) || 0) + 1);
  }
  const dupKeys = new Set([...seen].filter(([, c]) => c > 1).map(([k]) => k));
  for (const k of dupKeys) { defect('dup', k); res.invalid.set(k, 'dup'); }
  for (const r of rows) {
    if (typeof r.faceId !== 'string' || !faces.includes(r.faceId)) continue;
    const k = keyOf(r); if (dupKeys.has(k)) continue;
    let bad = null;
    const pres = spec.hasPresence ? r.presence : 'present';
    if (spec.hasPresence && !['present', 'noFloor', 'notCollected'].includes(pres)) bad = ['schema', 'presence 값 위반'];
    if (!bad && pres === 'present') {
      for (const [name, type, req] of spec.fields) {
        const n = NORM[type](getF(r, name));
        if (n.k === 'nonFinite') { bad = ['nonFinite', name]; break; }
        if (n.k === 'missing' && req) { bad = ['fieldMissing', name]; break; }
        if (n.k === 'type' || n.k === 'range') { bad = ['schema', `${name}:${n.k}`]; break; }
      }
      if (!bad && spec.visibility) bad = visibilityDefect(r);
    }
    if (!bad && pres === 'noFloor') {
      for (const [name, , , nfOk] of spec.fields) if (!nfOk && getF(r, name) !== undefined) { bad = ['noFloorHasCoords', name]; break; }
      if (!bad && !['column', 'mapAbsent', 'mapIncomplete', 'unknown'].includes(r.noFloorReason)) bad = ['schema', 'noFloorReason 누락'];
    }
    if (bad) { defect(bad[0], k); res.invalid.set(k, bad[0]); } else res.valid.set(k, r);
  }
  return res;
}
// 가시성 필드 스키마: viewport 는 임의의 유한 float(범위 제한 없음), 센티널 -1 금지, 미측정은 마커, inFrustum 은 viewport 로 재계산해 일치
function visibilityDefect(r) {
  const v = r.vis; if (!v) return null; // 가시성 미수집은 허용(필드 마커 아님: 선택 그룹)
  if (v.viewport !== undefined) {
    const n = NORM.f32x3(v.viewport);
    if (n.k === 'nonFinite') return ['nonFinite', 'vis.viewport'];
    if (n.k !== 'ok') return ['schema', 'vis.viewport'];
    if (v.inFrustum !== undefined) { const [x, y, z] = n.v; const re = z > 0 && x >= 0 && x <= 1 && y >= 0 && y <= 1; if (re !== v.inFrustum) return ['schema', 'inFrustum 재계산 불일치']; }
  }
  for (const f of ['geomOccluders', 'meshDist']) {
    const x = v[f]; if (x === undefined) continue;
    if (isNotMeasured(x)) continue;
    if (f === 'geomOccluders') { if (!Number.isInteger(x) || x < 0) return ['schema', `vis.${f}: 센티널·음수 금지(미측정은 notMeasured)`]; }
    else if (typeof x !== 'number' || !Number.isFinite(x) || x < 0) return ['schema', `vis.${f}: 센티널·음수 금지`];
  }
  return null;
}

// ---- 고정 조건 ----
const unwrap = x => (x !== null && typeof x === 'object' && x.status === 'derived') ? x.value : x; // derived 값은 값만 비교(근거는 기록용)
function eqNorm(a, b) {
  a = unwrap(a); b = unwrap(b);
  if (a === undefined || b === undefined || isMarker(a) || isMarker(b)) return 'unknown';
  const flat = (x) => JSON.stringify(x, (k, v) => typeof v === 'number' ? (Object.is(v, -0) ? 0 : (Number.isInteger(v) ? v : Math.fround(v))) : v);
  return flat(a) === flat(b) ? 'equal' : 'mismatch';
}
const FIXED_KEYS = ['seed', 'slotId', 'rotationHistory', 'anchor', 'gridReference'];
function compareFixed(B, C) {
  const diffs = [], unknown = [];
  for (const k of FIXED_KEYS) { const r = eqNorm(B.fixed && B.fixed[k], C.fixed && C.fixed[k]); if (r === 'mismatch') diffs.push(k); else if (r === 'unknown') unknown.push(k); }
  const af = eqNorm(B.scope && B.scope.activeFace, C.scope && C.scope.activeFace);
  if (af === 'mismatch') diffs.push('activeFace'); else if (af === 'unknown') unknown.push('activeFace');
  return { state: diffs.length ? 'mismatch' : unknown.length ? 'unknown' : 'equal', diffs, unknown };
}

// ---- 행 한 쌍의 존재·지도·좌표 판정(r2.3 final §5.3.2.2). rc===null 은 변경 후 행 소실 ----
// 판정 순서(앞이 우선): L 행 소실 → NC 미수집 → I mapIncomplete/unknown(상대 상태와 무관) → M 지도 존재 상태 → F 바닥 존재 → 좌표
const isUnconf = r => r.presence === 'noFloor' && (r.noFloorReason === 'unknown' || r.noFloorReason === 'mapIncomplete');
const mapStateOf = r => (r.presence === 'noFloor' && r.noFloorReason === 'mapAbsent') ? 'absent' : 'present';
function classifyPair(rb, rc, fixedEqual, allowMap) // allowMap: 단계별 허용 목록에 있는 키(지도 상태·바닥 존재 변화를 통과로 기록)
 {
  if (rc === null) return { id: 'lost', map: 'n/a', presence: 'n/a', coord: 'n/a', target: false, check: 'S5.lost', status: 'fail' };
  if (rb.presence === 'notCollected' || rc.presence === 'notCollected') return { id: 'ok', map: 'n/a', presence: 'notCollected', coord: 'unverifiable', target: false, check: 'S5.presence.notCollected', status: 'incomparable' };
  if (isUnconf(rb) || isUnconf(rc)) return { id: 'ok', map: 'unconfirmed', presence: 'unconfirmed', coord: 'unverifiable', target: false, check: 'S5.noFloorReason.unconfirmed', status: 'incomparable' };
  const mb = mapStateOf(rb), mc = mapStateOf(rc);
  if (mb !== mc) {
    const map = mb === 'present' ? 'lost' : 'created';
    if (!fixedEqual) return { id: 'ok', map, presence: 'map-change', coord: 'n/a', target: false, check: 'S5.map.fixedMismatch', status: 'incomparable' };
    if (allowMap) return { id: 'ok', map, presence: 'map-change(allowed)', coord: 'n/a', target: false, check: 'S5.map.allowed', status: 'pass' };
    return { id: 'ok', map, presence: 'map-change', coord: 'n/a', target: false, check: 'S5.map.change', status: 'fail' };
  }
  if (mb === 'absent') return { id: 'ok', map: 'same-absent', presence: 'same', coord: 'unverifiable', target: false, check: 'S5.noFloor.mapAbsentPair', status: 'incomparable' };
  // 지도 존재 상태가 같고(둘 다 present): 바닥 존재
  if (rb.presence !== rc.presence) {
    if (!fixedEqual) return { id: 'ok', map: 'same-present', presence: 'floor-change', coord: 'n/a', target: false, check: 'S5.presence.fixedMismatch', status: 'incomparable' };
    if (allowMap) return { id: 'ok', map: 'same-present', presence: 'floor-change(allowed)', coord: 'n/a', target: false, check: 'S5.presence.allowed', status: 'pass' };
    return { id: 'ok', map: 'same-present', presence: 'floor-change', coord: 'n/a', target: false, check: 'S5.presence.change', status: 'fail' };
  }
  if (rb.presence === 'noFloor') return { id: 'ok', map: 'same-present', presence: 'same', coord: 'n/a', target: false, check: 'S5.presence.same', status: 'pass' };
  return { id: 'ok', map: 'same-present', presence: 'same', coord: 'compare', target: true, check: 'S5.presence.same', status: 'pass' };
}

// ---- 키 있는 표 비교(samples / chunks) ----
function compareTable(spec, B, C, opts = {}) {
  const checks = []; const push = mk(checks);
  const bOk = B.collection && B.collection.status === 'ok', cOk = C.collection && C.collection.status === 'ok';
  if (!bOk) push('S1.base', 'unverified', '기준선 수집 실패');
  if (!cOk) push('S1.chg', 'unverified', '변경 후 수집 실패');
  let bv = null, cv = null;
  if (bOk) bv = validateSide(spec, B, 'base');
  if (cOk) cv = validateSide(spec, C, 'chg');
  // 한 쪽 자체 유효성: 변경 후 쪽 결함은 결함 종류별, 기준선 쪽은 해당 키 한정 무효(2)
  if (cv) for (const [type, keys] of Object.entries(cv.defects)) {
    const st = (type === 'dup' || type === 'nonFinite') ? 'fail' : 'unverified';
    push(`S2.chg.${type}`, st, st === 'fail' ? `변경 후 ${type}(수집기 계약 밖 게임 결함으로 본다)` : `변경 후 ${type}(수집기 계약 위반)`, keys.length);
  }
  if (bv) for (const [type, keys] of Object.entries(bv.defects)) push(`S2.base.${type}`, 'incomparable', `기준선 ${type}: 해당 키만 무효(게임 회귀 아님)`, keys.length);
  // S4 기대 집합은 기준선만 필요하다(변경 후 수집 실패와 독립). 정상 수집된 기준선이 비어 있으면 표본 없음
  if (bOk && bv.keysAll.size === 0 && bv.unassignedIds.size === 0) { push('S4.expected', 'nosample', '기준선 표본 0(정상 수집)'); return finish(checks); }
  if (!(bOk && cOk)) return finish(checks);
  // S3 고정 조건
  const fx = compareFixed(B, C);
  push('S3.fixed', fx.state === 'equal' ? 'pass' : 'incomparable', fx.state === 'equal' ? '' : `고정 조건 ${fx.state}: ${[...fx.diffs, ...fx.unknown].join(',')}`);
  // S4 기대 집합
  push('S4.expected', 'pass', '', bv.keysAll.size);
  // S5 ID 소실·범위·미해결
  const cFaces = C.scope.observedFaces, lost = [], scopeOut = [], unresolved = [], matched = [];
  for (const k of bv.keysAll) {
    const [face, id] = [k.slice(0, k.indexOf('|')), k.slice(k.indexOf('|') + 1)];
    if (!cFaces.includes(face)) scopeOut.push(k);
    else if (cv.keysAll.has(k)) matched.push(k);
    else if (cv.unassignedIds.has(id)) unresolved.push(k);
    else lost.push(k);
  }
  const extras = [...cv.keysAll].filter(k => !bv.keysAll.has(k)).length;
  push('S5.lost', lost.length ? 'fail' : 'pass', '필수 키 소실(관찰 범위 안)', lost.length);
  if (scopeOut.length) push('S5.scope', 'incomparable', '변경 후 관찰 범위 밖 면의 기준선 행(소실로 판단하지 않음)', scopeOut.length);
  if (unresolved.length) push('S5.unresolved', 'incomparable', '변경 후 소유 면 미확정 행 때문에 소실 여부 판단 불가', unresolved.length);
  push('S5.extras', 'pass', '추가 키는 기록만(자체 유효성은 S2.chg 가 판정)', extras);
  // 존재 상태(presence)·지도 상태 비교: 행마다 classifyPair 가 판정(r2.3 final §5.3.2.2 판정 순서)
  const targets = []; const cnt = { presFail: 0, presInc: 0, ncRows: 0, reasonInc: 0, mapFail: 0, mapInc: 0, mapAbsPair: 0 };
  for (const k of matched) {
    if (bv.invalid.has(k) || cv.invalid.has(k)) continue; // 한 쪽이 자체 결함: 각자의 S2 가 판정, 값 비교는 하지 않는다
    const rb = bv.valid.get(k), rc = cv.valid.get(k);
    if (!spec.hasPresence) { targets.push(k); continue; }
    const v = classifyPair(rb, rc, fx.state === 'equal', opts.allowMap ? opts.allowMap(k) : false);
    if (v.check === 'S5.presence.notCollected') cnt.ncRows++;
    else if (v.check === 'S5.noFloorReason.unconfirmed') cnt.reasonInc++;
    else if (v.check === 'S5.map.change') cnt.mapFail++;
    else if (v.check === 'S5.map.fixedMismatch') cnt.mapInc++;
    else if (v.check === 'S5.noFloor.mapAbsentPair') cnt.mapAbsPair++;
    else if (v.check === 'S5.presence.change') cnt.presFail++;
    else if (v.check === 'S5.presence.fixedMismatch') cnt.presInc++;
    if (v.target) targets.push(k);
  }
  const { presFail, presInc, ncRows, reasonInc, mapFail, mapInc, mapAbsPair } = cnt;
  if (spec.hasPresence) {
    push('S5.presence.change', presFail ? 'fail' : 'pass', '바닥 존재 변화(같은 지도 상태에서 바닥↔column noFloor, 허용 목록 밖, 고정 조건 일치 시)', presFail);
    if (presInc) push('S5.presence.fixedMismatch', 'incomparable', '고정 조건 불일치: 바닥 존재 변화는 지형 의존이라 판정 보류', presInc);
    if (ncRows) push('S5.presence.notCollected', 'incomparable', '존재 상태를 수집하지 못한 행(어느 쪽이든)', ncRows);
    if (mapFail) push('S5.map.change', 'fail', '굴 지도 존재 상태 변화(소실·생성, 사유가 확정된 쪽끼리, 허용 목록 밖, 고정 조건 일치 시)', mapFail);
    if (mapInc) push('S5.map.fixedMismatch', 'incomparable', '고정 조건 불일치: 지도 존재 변화는 지형 의존이라 판정 보류', mapInc);
    if (mapAbsPair) push('S5.noFloor.mapAbsentPair', 'incomparable', '양쪽 mapAbsent: 지도 상태는 유지(통과)이나 그 열의 바닥을 증명한 적이 없어 바닥 비교 불가(그 키 한정)', mapAbsPair);
    if (reasonInc) push('S5.noFloorReason.unconfirmed', 'incomparable', 'noFloor 사유 미확정(unknown·mapIncomplete가 어느 쪽에든 있으면 상대 상태와 무관하게 비교 증거 불충분)', reasonInc);
  }
  // S6/S7 값 비교
  if (fx.state !== 'equal') { push('S7.values', 'notrun', '선행 조건 실패: 고정 조건'); return finish(checks); }
  if (targets.length === 0) {
    const anyFail = checks.some(c => c.status === 'fail');
    if (anyFail) push('S6.target', 'notrun', '선행 실패로 값 비교 미실행(가짜 표본 없음 집계 금지)');
    else if (ncRows || presInc || reasonInc || mapInc || mapAbsPair || unresolved.length || scopeOut.length) push('S6.target', 'incomparable', '비교 대상이 비교 불가 사유로 없음');
    else push('S6.target', 'nosample', '값 비교 적용 대상 0');
    return finish(checks);
  }
  push('S6.target', 'pass', '', targets.length);
  let mism = 0, fieldInc = 0, vhashContra = 0; const mismFields = new Set();
  for (const k of targets) {
    const rb = bv.valid.get(k), rc = cv.valid.get(k);
    const eqf = {};
    for (const [name, type] of spec.fields) {
      const a = NORM[type](getF(rb, name)), c = NORM[type](getF(rc, name));
      if (a.k === 'marker' || c.k === 'marker' || a.k === 'missing' || c.k === 'missing') { fieldInc++; eqf[name] = 'inc'; continue; }
      const same = JSON.stringify(a.v) === JSON.stringify(c.v);
      eqf[name] = same ? 'eq' : 'ne';
      if (!same && !(spec.consistency && spec.consistency.includes(name)) && !(opts.allow && opts.allow(k, name))) { mism++; mismFields.add(name); }
    }
    // vhash 정합성: 화면 메시 동등 4요소(fullHash,localToWorld,subMeshRangesHash,materials)가 모두 같은데 vhash 가 다르면 수집기 모순
    if (spec === SPEC.chunksNew && ['fullHash', 'localToWorld', 'subMeshRangesHash', 'materials'].every(n => eqf[n] === 'eq') && eqf.vhash === 'ne') vhashContra++;
  }
  push('S7.values.mismatch', mism ? 'fail' : 'pass', mism ? `값 불일치 필드: ${[...mismFields].join(',')}` : '', mism);
  if (fieldInc) push('S7.values.fieldIncomparable', 'incomparable', '한 쪽 필드 미수집(마커/누락): 해당 필드만 비교 불가', fieldInc);
  if (vhashContra) push('S7.vhashContradiction', 'unverified', 'vhash 정합성 모순(수집기 의심)', vhashContra);
  return finish(checks);
}

// ---- 충돌 구획 ----
// 기준선 수집기 자체 검증(P0): 게임 변경 전 HEAD 에서 수행. 하나라도 어긋나면 수집기 무효(2) → T1 시작 금지.
function judgeCollisionBaseline(run, repeats) {
  const checks = []; const push = mk(checks);
  const rows = run.rows || [], keys = new Set(rows.map(r => `${r.faceId}|${r.key}`));
  push('B1.access', run.access && run.access.ok ? 'pass' : 'unverified', '접근 경로(읽기 전용 리플렉션) 해석');
  push('B2.args', run.args && run.args.underground === run.expected.underground && run.args.budget === 64 && run.args.ms === 0 ? 'pass' : 'unverified', '수집 인자 = 게임 강제 경로 인자');
  push('B3.world', run.world && run.world.matchesExpected ? 'pass' : 'unverified', '대상 월드·면 일치');
  push('B4.clearPost', run.clearPost && run.clearPost.countAfterClear === 0 ? 'pass' : 'unverified', 'Clear 직후 공개 CollisionChunkCount=0(깨끗한 출발)');
  push('B5.updateReturned', run.updateReturned === true ? 'pass' : 'unverified', 'UpdateCollision 가 예외 없이 반환');
  const n = keys.size, c = run.counts || {};
  push('B6.formula', [...keys].sort().join() === [...run.expected.formulaKeys].map(k => `${run.expected.faceId}|${k}`).sort().join() ? 'pass' : 'unverified', '관찰 키 = 산식 키');
  push('B6.counts', c.chunkCount === n && c.buildsDelta === n && c.registryCount === n ? 'pass' : 'unverified', '키 수 = 공개 개수 = 빌드 증가 = 내부 사전 개수');
  push('B7.objects', rows.every(r => r.count === 1 && r.hasCollider && r.sharedMesh === 'ok' && r.readable && r.vertexCount > 0 && r.indexCount > 0 && r.indexCount % 3 === 0) ? 'pass' : 'unverified', '구획마다 객체 1·MeshCollider·sharedMesh·읽기 가능·정점/인덱스>0');
  if (repeats) { const sig = r => JSON.stringify((r.rows || []).map(x => [x.faceId, x.key, x.meshLocalHash, x.localToWorld]).sort()); push('B8.determinism', repeats.length >= 3 && repeats.every(r => sig(r) === sig(repeats[0])) ? 'pass' : 'unverified', '같은 HEAD 3회 해시 동일'); }
  return finish(checks);
}
// 변경 후 회귀 검사(P1): 같은 수집기 파일·같은 인자. 원인 귀속 규칙은 3부 §3.4.1.
function judgeCollisionChanged(base, chg, opts = {}) {
  const checks = []; const push = mk(checks);
  const colFail = [];
  if (chg.collector.sha !== base.collector.sha) colFail.push(['C1.collectorSha', '수집기 파일 해시 다름']);
  if (!chg.access.ok) colFail.push(['C2.access', `접근 경로 해석 실패: ${(chg.access.errors || []).join(',')}`]);
  if (chg.args.underground !== base.args.underground || chg.args.budget !== base.args.budget || chg.args.ms !== base.args.ms) colFail.push(['C3.args', '수집 인자가 기준선과 다름']);
  if (!chg.world.matchesExpected) colFail.push(['C4.world', '대상 월드·면 불일치']);
  if (chg.updateReturned !== true) colFail.push(['C5.updateReturned', '충돌 갱신 미발동(호출/반환 미확인)']);
  if ((chg.rows || []).some(r => r.readable === false)) colFail.push(['C6.readable', '메시 읽기 불가']);
  for (const [id, why] of colFail) push(id, id === 'C5.updateReturned' ? 'untriggered' : 'unverified', why);
  if (colFail.length) { push('G.*', 'notrun', '선행 조건 실패: 수집기 무효(관찰을 신뢰할 수 없음)'); return finish(checks); }
  // 지연 파괴 혼입: 필터 뒤에도 같은 키가 둘 이상 → 그 키만 원인 미확정
  const dupKeys = new Set((chg.rows || []).filter(r => r.count > 1).map(r => `${r.faceId}|${r.key}`));
  if (dupKeys.size) push('C7.duplicateAfterFilter', 'unattributed', '필터 뒤에도 같은 키 중복: 원인 미확정(재귀속 절차 R-ATTR 필요)', dupKeys.size);
  // 게임 측 사후 조건
  push('G0.clearPost', chg.clearPost.countAfterClear === 0 ? 'pass' : 'fail', 'ClearCollision 사후 조건(공개 개수 0)');
  const keys = new Set((chg.rows || []).filter(r => !dupKeys.has(`${r.faceId}|${r.key}`)).map(r => `${r.faceId}|${r.key}`));
  const uniq = new Set((chg.rows || []).map(r => `${r.faceId}|${r.key}`));
  const c = chg.counts; const consistent = c.chunkCount === uniq.size && c.buildsDelta === uniq.size && c.registryCount === uniq.size && dupKeys.size === 0;
  push('G1.countConsistency', consistent ? 'pass' : (dupKeys.size ? 'pass' : 'unattributed'), consistent ? '' : '공개 개수·빌드 증가·내부 사전·키 수 불일치: 원인 미확정(재귀속 절차 R-ATTR 필요)');
  const bkeys = new Set(base.rows.map(r => `${r.faceId}|${r.key}`));
  if (bkeys.size === 0) { push('G2.keys', 'nosample', '기준선 충돌 구획 0'); return finish(checks); }
  const missing = [...bkeys].filter(k => !keys.has(k) && !dupKeys.has(k)), extra = [...keys].filter(k => !bkeys.has(k));
  const inconsistent = !consistent && !dupKeys.size;
  push('G2.missingKeys', missing.length ? (inconsistent ? 'unattributed' : 'fail') : 'pass', inconsistent ? '필수 구획 부족이나 개수 불일치로 귀속 불가' : '필수 구획 소실(수집기 정상 확인 후)', missing.length);
  push('G2.extraKeys', extra.length && !(opts.allowExtra) ? (inconsistent ? 'unattributed' : 'fail') : 'pass', '기준선에 없던 구획', extra.length);
  const bmap = new Map(base.rows.map(r => [`${r.faceId}|${r.key}`, r]));
  let noCol = 0, nullMesh = 0, empty = 0, hash = 0, l2w = 0;
  for (const r of chg.rows) {
    const k = `${r.faceId}|${r.key}`; if (dupKeys.has(k) || !bmap.has(k)) continue; const b = bmap.get(k);
    if (!r.hasCollider) { noCol++; continue; }
    if (r.sharedMesh !== 'ok') { nullMesh++; continue; }
    if (r.vertexCount === 0 || r.indexCount === 0) { empty++; continue; }
    if (r.meshLocalHash !== b.meshLocalHash) hash++;
    if (JSON.stringify(r.localToWorld) !== JSON.stringify(b.localToWorld) && !(opts.allowL2W)) l2w++;
  }
  push('G3.meshCollider', noCol ? 'fail' : 'pass', 'MeshCollider 누락', noCol);
  push('G3.sharedMesh', nullMesh ? 'fail' : 'pass', 'sharedMesh=null', nullMesh);
  push('G3.emptyMesh', empty ? 'fail' : 'pass', '비정상적으로 빈 메시', empty);
  push('G3.meshLocalHash', hash ? 'fail' : 'pass', '로컬 메시 해시 불일치', hash);
  push('G3.localToWorld', l2w ? 'fail' : 'pass', '변환 행렬만 변경(물리 배치 변경)', l2w);
  return finish(checks);
}

// ---- 단면 3조건 ----
function judgeCutaway(run) {
  const checks = []; const push = mk(checks);
  const nc = v => isMarker(v) || v === undefined;
  // 관찰 환경·수집기
  if (nc(run.trigger.E) || nc(run.trigger.caveChangedAtSet) || nc(run.hold.reverted) || nc(run.restore && run.restore.ok)) {
    push('O1.collector', 'unverified', '수집기가 필수 관찰값(E·caveChangedAtSet·reverted·restore)을 기록하지 못함'); return finish(checks);
  }
  const envBad = run.env.ticksAdvanced < run.env.minTicks || !(run.env.timeScale > 0) || run.env.paused;
  push('O2.environment', envBad ? 'incomparable' : 'pass', envBad ? '관찰 환경 비정상(Tick 미진행·timeScale≤0·정지)' : '');
  if (envBad) { push('C1~C3', 'notrun', '선행 조건 실패: 관찰 환경'); return finish(checks); }
  // 조건 1
  if (run.hold.reverted === true) { push('C1.hold', 'incomparable', '요청 상태가 N프레임 안에 풀림(게임이 되돌림)'); push('C2~C3', 'notrun', '선행 조건 실패: 조건 1'); return restoreStep(); }
  if (run.trigger.valueChangedBySet === false) { push('C1.hold', 'untriggered', '설정 쓰기가 값을 바꾸지 못함'); push('C2~C3', 'notrun', '선행 조건 실패: 조건 1'); return restoreStep(); }
  push('C1.hold', 'pass');
  // 조건 2a 발동 입력
  if (run.trigger.E === 0) { push('C2a.trigger', 'untriggered', 'E=0: 서명이 달라질 변화가 없음'); push('C2b~C3', 'notrun', '선행 조건 실패: 발동 입력'); return restoreStep(); }
  if (run.trigger.caveChangedAtSet === false) { push('C2a.trigger', 'unverified', '설정 직후 caveChanged=false(관찰 시점 오류=수집기 결함)'); push('C2b~C3', 'notrun', '선행 조건 실패: 발동 입력'); return restoreStep(); }
  push('C2a.trigger', 'pass', '', run.trigger.E);
  // 조건 2b 소비·안정화
  let c2ok = false;
  if (run.settledFrame != null && run.settledFrame <= run.deadlineFrames) {
    if (run.final && run.final.allStoredEqRecomputed && run.final.nearMatchesRequested) { push('C2b.consume', 'pass'); c2ok = true; }
    else push('C2b.consume', 'fail', '안정화 후 서명 불일치 또는 요청이 아닌 상태 소비');
  } else {
    const W = run.trace.slice(-30), live = run.env.tickLiveness === 'proven';
    const stuck = W.length > 0 && W.every(t => t.caveChanged === true);
    const work = t => t.pending + t.sigMinus1 + t.streamRemaining + (t.jobActive ? 1 : 0);
    const progress = W.length > 1 && work(W[0]) > work(W[W.length - 1]);
    if (stuck && live) push('C2b.consume', 'fail', '소비 누락: Tick 진행 확인됐는데 caveChanged 가 상한까지 유지(Stream 미소비)');
    else if (stuck && !live) push('C2b.consume', 'incomparable', 'caveChanged 유지이나 Tick·소비 경로 실행이 입증되지 않음(관찰 실패와 구분 불가)');
    else if (progress) push('C2b.consume', 'incomparable', '재빌드 진행 중 시간 초과(상한 확장 후 재측정)');
    else if (live) push('C2b.consume', 'fail', '재빌드 정체: 소비 후 남은 작업이 줄지 않음');
    else push('C2b.consume', 'incomparable', '정체이나 Tick 실행 미입증');
  }
  // 조건 3
  if (!c2ok) push('C3.preserve', 'notrun', '선행 조건 실패: 소비 완료 아님');
  else if (run.preserved.maxDiff == null) push('C3.preserve', 'unverified', '표본 보존 값 미수집');
  else push('C3.preserve', run.preserved.maxDiff === 0 ? 'pass' : 'fail', '표본 최대 차', run.preserved.maxDiff);
  return restoreStep();
  function restoreStep() {
    push('R.restore', run.restore.ok ? 'pass' : 'incomparable', run.restore.ok ? '' : '요청 상태 복원 실패(세션 오염: 이후 같은 세션 측정 폐기)');
    return finish(checks);
  }
}


// ---- 오버레이 입력 검사(실제 overlay.projected[] 배열): ID 집합 = present ID 집합, 픽셀 환산 일치 ----
function checkOverlay(obs, overlay) {
  const checks = []; const push = mk(checks);
  const pres = new Set(obs.samples.filter(r => r.presence === 'present').map(r => r.id));
  const ov = overlay.projected.map(p => p.id); const ovSet = new Set(ov);
  const extra = [...ovSet].filter(i => !pres.has(i)), missing = [...pres].filter(i => !ovSet.has(i));
  push('OV1.idSet', extra.length || missing.length || ov.length !== ovSet.size ? 'unverified' : 'pass', `오버레이 ID 집합 ≠ present 집합(초과 ${extra.length}, 부족 ${missing.length}, 중복 ${ov.length - ovSet.size})`, extra.length + missing.length);
  let badPx = 0, nonPresentExcl = 0;
  const byId = new Map(obs.samples.map(r => [r.id, r]));
  for (const p of overlay.projected) {
    const r = byId.get(p.id); if (!r || r.presence !== 'present' || !r.vis) continue;
    const [vx, vy] = r.vis.viewport; const px = vx * overlay.width, py = (1 - vy) * overlay.height;
    if (Math.abs(px - p.px) > 0.05 + 1e-9 || Math.abs(py - p.py) > 0.05 + 1e-9) badPx++;
  }
  push('OV2.pixel', badPx ? 'unverified' : 'pass', '픽셀 환산 px=vx·W, py=(1−vy)·H (±0.05)', badPx);
  return finish(checks);
}
// ---- 변환기 적합성: viewUp 을 면 식별자로 복사하면 불합격(A2-24) ----
function checkConverterFace(obs) {
  const r3 = a => a.map(x => Math.round(x));
  const vu = obs.viewUp ? r3(obs.viewUp).join(',') : null;
  const bad = vu !== null && (obs.scope.activeFace === vu || obs.scope.observedFaces.includes(vu) && obs.scope.observedFaces.length === 1 && obs.scope.activeFace === vu);
  return finish([{ id: 'CV1.viewUpNotFace', status: bad ? 'fail' : 'pass', reason: 'viewUp 을 face 로 복사한 변환', n: bad ? 1 : 0 }]);
}

module.exports = { classifyPair, checkOverlay, checkConverterFace, CODE, agg, finish, SPEC, compareTable, judgeCollisionBaseline, judgeCollisionChanged, judgeCutaway, faceKey, validateSide, compareFixed, visibilityDefect };
