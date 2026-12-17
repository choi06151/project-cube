// A2-D 표본·청크 비교 및 독립 판정 엔진(정본 §5.1.2, §5.3.1~§5.3.2.2). 조기 종료가 없다: 실행할 수 있는 검사는 항상 실행하고
// 실행할 수 없는 검사만 notrun 으로 사유를 남긴다. 한 검사가 다른 검사의 결과를 숨기지 않는다.
'use strict';
const V = require('./verdict.js');
const { NORM, isMarker } = require('./num.js');
const S = require('./schema.js');

const FACE_FIXED = ['seed', 'slotId', 'rotationHistory', 'anchor', 'gridReference'];
const unwrap = (x) => (x !== null && typeof x === 'object' && x.status === 'derived' ? x.value : x);
// 고정 조건(S3) 전용: 모두 정수 또는 float32 기원 값이라 float32 로 맞춰 비교한다. 필드 값 비교(S7)에는 쓰지 않는다.
const flat = (x) => JSON.stringify(x, (k, v) => (typeof v === 'number' ? (Object.is(v, -0) ? 0 : Number.isInteger(v) ? v : Math.fround(v)) : v));
// 필드 값 비교: NORM 이 이미 필드 형(float32 → fround, double → 그대로, 정수, 문자열)에 맞게 정규화한 값이다. 다시 줄이지 않는다.
const same = (a, b) => JSON.stringify(a) === JSON.stringify(b);
function eqFixed(a, b) {
  a = unwrap(a); b = unwrap(b);
  if (a === undefined || b === undefined || isMarker(a) || isMarker(b)) return 'unknown';
  return flat(a) === flat(b) ? 'equal' : 'mismatch';
}
/** S3 고정 조건. 시드·슬롯·회전 이력·기준 위치·격자·활성 면·면 법선(derived 와 collected 는 값이 같으면 같다). */
function compareFixed(B, C) {
  const diffs = [], unknown = [];
  const rec = (name, r) => { if (r === 'mismatch') diffs.push(name); else if (r === 'unknown') unknown.push(name); };
  for (const k of FACE_FIXED) rec(k, eqFixed(B.fixed && B.fixed[k], C.fixed && C.fixed[k]));
  rec('activeFace', eqFixed(B.scope && B.scope.activeFace, C.scope && C.scope.activeFace));
  rec('face.normal', eqFixed(B.face && B.face.normal, C.face && C.face.normal));   // face 전체·법선 누락은 비교 불가(조용히 건너뛰지 않는다)
  return { state: diffs.length ? 'mismatch' : unknown.length ? 'unknown' : 'equal', diffs, unknown };
}

// ---- 존재·지도·좌표 판정(§5.3.2.2): L 행 소실 → NC 미수집 → I 미확정 사유 → M 지도 존재 상태 → F 바닥 존재 → 좌표 ----
const isUnconfirmed = (r) => r.presence === 'noFloor' && (r.noFloorReason === 'unknown' || r.noFloorReason === 'mapIncomplete');
const mapExists = (r) => !(r.presence === 'noFloor' && r.noFloorReason === 'mapAbsent');
function classifyPair(rb, rc, fixedEqual, allowed) {
  const out = (map, presence, coord, status, check, target = false, id = 'ok') => ({ id, map, presence, coord, status, check, target });
  if (rc === null) return out('NA', 'n/a', 'n/a', 'fail', 'S5.lost', false, 'lost');
  if (rb.presence === 'notCollected' || rc.presence === 'notCollected') return out('NA', 'notCollected', 'unv', 'incomparable', 'S5.presence.notCollected');
  if (isUnconfirmed(rb) || isUnconfirmed(rc)) return out('UC', 'unconfirmed', 'unv', 'incomparable', 'S5.noFloorReason.unconfirmed');
  const mb = mapExists(rb), mc = mapExists(rc);
  if (mb !== mc) {
    const map = mb ? 'LO' : 'CR';
    if (!fixedEqual) return out(map, 'map-change', 'n/a', 'incomparable', 'S5.map.fixedMismatch');
    return allowed ? out(map, 'map-change(allowed)', 'n/a', 'pass', 'S5.map.allowed') : out(map, 'map-change', 'n/a', 'fail', 'S5.map.change');
  }
  if (!mb) return out('SA', 'same', 'unv', 'incomparable', 'S5.noFloor.mapAbsentPair');   // 지도 상태는 유지(통과), 그 열의 바닥은 증명한 적이 없어 비교 불가
  if (rb.presence !== rc.presence) {
    if (!fixedEqual) return out('SP', 'floor-change', 'n/a', 'incomparable', 'S5.presence.fixedMismatch');
    return allowed ? out('SP', 'floor-change(allowed)', 'n/a', 'pass', 'S5.presence.allowed') : out('SP', 'floor-change', 'n/a', 'fail', 'S5.presence.change');
  }
  if (rb.presence === 'noFloor') return out('SP', 'same', 'n/a', 'pass', 'S5.presence.same');     // column ↔ column: 정상 부재 유지(좌표 대상 아님)
  return out('SP', 'same', 'compare', 'pass', 'S5.presence.same', true);
}

const okSide = (o) => !!o && o.schema === 'observation/1' && o.collection && o.collection.status === 'ok' && o.collection.complete === true;
function whyBad(o) {
  if (!o || o.schema !== 'observation/1') return `스키마 버전이 observation/1 이 아님(${o && o.schema})`;
  if (!o.collection || o.collection.status !== 'ok') return '수집 실패(collection.status≠ok)';
  if (o.collection.complete !== true) return 'status=ok 이나 collection.complete=true 가 아님(수집 완료 표지 없음)';
  return '';
}
const splitKey = (k) => { const i = k.indexOf('|'); return [k.slice(0, i), k.slice(i + 1)]; };

// ---- 청크 준비 상태·서명(정본 §5.7.1 G2 ready, G6): 안정화 전이면 서명·메시 비교 불가, 안정화 후 stored==recomputed≥0 ----
const READY_PARTS = { jobActive: false, pendingList: 0, signatureMinus1: 0, streamRemaining: 0, caveChanged: false };
/** settled(파생)를 구성 필드로 대조한다. 구성 필드가 수집되지 않은 것은 임의 값으로 채우지 않는다. */
function readyState(o) {
  const r = o && o.ready;
  if (r === null || typeof r !== 'object' || Array.isArray(r)) return { st: 'unknown', why: 'ready 없음' };
  if (typeof r.settled !== 'boolean') return { st: 'unknown', why: isMarker(r.settled) ? 'ready.settled 미수집' : 'ready.settled 없음·형 오류' };
  const known = Object.entries(READY_PARTS).filter(([k]) => r[k] !== undefined && !isMarker(r[k]));
  const violated = known.some(([k, v]) => r[k] !== v);
  if (r.settled === true && violated) return { st: 'inconsistent', why: 'settled=true 인데 구성 필드가 안정 조건을 위반' };
  if (r.settled === false && known.length === Object.keys(READY_PARTS).length && !violated) return { st: 'inconsistent', why: 'settled=false 인데 구성 필드가 모두 안정 조건을 만족' };
  return { st: r.settled ? 'settled' : 'unsettled', why: r.settled ? '' : '안정화 전(settled=false)' };
}
/** 안정화된 쪽의 청크 서명 검사. 반환 {sig, derived, marker, bad} — 위반 키 목록(stored≠recomputed 또는 음수 / 파생 불일치 / 명시 미수집 / 누락·형 오류). */
function sigViolations(side) {
  const sig = [], derived = [], marker = [], bad = [];
  for (const [k, r] of side.valid) {
    const s = r.sig && typeof r.sig === 'object' ? r.sig : {};
    const st = NORM.int(s.storedSig), re = NORM.int(s.recomputedSig);
    if (st.k === 'marker' || re.k === 'marker') { marker.push(k); continue; }
    if (st.k !== 'ok' || re.k !== 'ok') { bad.push(k); continue; }
    if (st.v !== re.v || st.v < 0) sig.push(k);
    for (const [name, want] of [['near', st.v >= 0 ? st.v & 3 : -1], ['passage', st.v >= 0 ? st.v >> 2 : -1]]) {
      if (s[name] === undefined || isMarker(s[name])) continue;
      const n = NORM.int(s[name]);
      if (n.k !== 'ok' || n.v !== want) derived.push(k);
    }
  }
  return { sig, derived: [...new Set(derived)], marker, bad };
}

/**
 * 같은 종류의 표(samples | chunks)를 두 관찰에서 비교한다.
 * opts: spec('samples'|'chunksT0'|'chunksNew'), allowMap(key)→bool(지도·바닥 변화 허용 목록), allow(key,field)→bool(값 변화 허용 목록)
 */
function compareObservations(B, C, opts = {}) {
  const spec = S.SPECS[opts.spec || 'samples'];
  const checks = []; const push = (id, st, reason, n) => checks.push(V.check(id, st, reason, n));
  const bOk = okSide(B), cOk = okSide(C);
  if (!bOk) push('S1.base', 'unverified', `기준선 ${whyBad(B)}`);
  if (!cOk) push('S1.chg', 'unverified', `변경 후 ${whyBad(C)}`);
  const bv = bOk ? S.validateRows(spec, B) : null, cv = cOk ? S.validateRows(spec, C) : null;
  // S2.chg 변경 후 자체 유효성: 기준선과 무관. 중복·비유한 값=1, 그 밖=미검증 2(그 행 한정)
  if (cv) for (const [type, keys] of Object.entries(cv.defects)) {
    const hard = type === 'dup' || type === 'nonFinite';
    push(`S2.chg.${type}`, hard ? 'fail' : 'unverified', hard ? `변경 후 ${type}` : `변경 후 ${type}(수집기 계약 위반)`, keys.length);
  }
  // S2.base 기준선 자체 유효성: 결함이 있는 키 한정 비교 불가(게임 회귀가 아님)
  if (bv) for (const [type, keys] of Object.entries(bv.defects)) push(`S2.base.${type}`, 'incomparable', `기준선 ${type}: 해당 키만 무효`, keys.length);
  // 구조 결함(validateObservation 과 같은 기준): 표 배열 없음·scope·face. 변경 후=수집기 스키마 위반(미검증 2), 기준선=비교 불가 2.
  // 표 배열이 없는 것과 빈 배열(정상 수집된 0행)은 다르다. 구조 결함이 있어도 실행할 수 있는 독립 검사는 계속한다.
  for (const [side, o, v, ok, st] of [['base', B, bv, bOk, 'incomparable'], ['chg', C, cv, cOk, 'unverified']]) {
    if (!ok) continue;
    if (!v.tableOk) push(`S2.${side}.table`, st, `${side === 'base' ? '기준선' : '변경 후'} ${spec.table} 배열 없음(수집기 스키마 위반)`);
    for (const [name, defs] of [['scope', S.scopeDefects(o)], ['face', S.faceDefects(o)]]) {
      if (defs.length) push(`S2.${side}.${name}`, st, `${side === 'base' ? '기준선' : '변경 후'} ${name}: ${defs.join(', ')}`, defs.length);
    }
  }
  // S4 기대 집합 = 기준선만 필요(변경 후 수집 실패와 독립). 정상 수집 0개 = 표본 없음, 표 배열 없음 = 비교 불가
  if (bOk && !bv.tableOk) push('S4.expected', 'incomparable', '기준선 표 배열 없음: 기대 집합을 알 수 없음');
  else if (bOk && bv.keysAll.size === 0 && bv.unassignedIds.size === 0) {
    if (Object.keys(bv.defects).length) push('S4.expected', 'incomparable', '기준선 행이 모두 무효(키를 정할 수 없음): 기대 집합을 알 수 없음');
    else push('S4.expected', 'nosample', '기준선 표본 0(정상 수집)');
  }
  const result = (extra = {}) => ({ ...V.finish(checks), axes: new Map(), ...extra });
  if (!bOk || !cOk || checks.some((c) => c.id === 'S4.expected')) return result();

  const fx = compareFixed(B, C);
  push('S3.fixed', fx.state === 'equal' ? 'pass' : 'incomparable', fx.state === 'equal' ? '' : `고정 조건 ${fx.state}: ${[...fx.diffs, ...fx.unknown].join(',')}`);
  push('S4.expected', 'pass', '', bv.keysAll.size);

  // S5.ids 소실: 관찰 범위가 정한다(§5.1.2). 고정 조건과 독립
  // 변경 후 scope 가 무효이거나 표가 없으면 소실 여부를 알 수 없다(소실 1 로 단정하지 않는다)
  const cFaces = S.scopeFaces(C), lost = [], scopeOut = [], unresolved = [], matched = [];
  for (const k of bv.keysAll) {
    const [face, id] = splitKey(k);
    if (!cv.tableOk) unresolved.push(k);
    else if (cFaces === null) { if (cv.keysAll.has(k)) matched.push(k); else unresolved.push(k); }
    else if (!cFaces.includes(face)) scopeOut.push(k);
    else if (cv.keysAll.has(k)) matched.push(k);
    else if (cv.unassignedIds.has(id)) unresolved.push(k);
    else lost.push(k);
  }
  push('S5.lost', lost.length ? 'fail' : 'pass', '필수 키 소실(관찰 범위 안)', lost.length);
  if (scopeOut.length) push('S5.scope', 'incomparable', '변경 후 관찰 범위 밖 면의 기준선 행(소실이 아님)', scopeOut.length);
  if (unresolved.length) push('S5.unresolved', 'incomparable', '변경 후 소유 면 미확정 행 때문에 소실 여부 판단 불가', unresolved.length);
  push('S5.extras', 'pass', '추가 키는 기록만(자체 유효성은 S2.chg)', [...cv.keysAll].filter((k) => !bv.keysAll.has(k)).length);

  // 행마다 존재·지도·좌표 축 판정
  const axes = new Map(), targets = [], cnt = {};
  const bump = (c) => { cnt[c] = (cnt[c] || 0) + 1; };
  let skippedInvalid = 0;
  for (const k of lost) if (spec.hasPresence) axes.set(k, classifyPair({}, null, true, false));
  for (const k of matched) {
    if (bv.invalid.has(k) || cv.invalid.has(k)) { skippedInvalid++; continue; }   // 각자의 S2 가 판정. 값 비교 대상에서 빠진다
    if (!spec.hasPresence) { targets.push(k); continue; }
    const v = classifyPair(bv.valid.get(k), cv.valid.get(k), fx.state === 'equal', opts.allowMap ? opts.allowMap(k) : false);
    axes.set(k, v); bump(v.check); if (v.target) targets.push(k);
  }
  if (spec.hasPresence) {
    const c = (id) => cnt[id] || 0;
    push('S5.presence.change', c('S5.presence.change') ? 'fail' : 'pass', '바닥 존재 변화(같은 지도 상태에서 바닥↔column, 허용 목록 밖, 고정 조건 일치)', c('S5.presence.change'));
    if (c('S5.presence.fixedMismatch')) push('S5.presence.fixedMismatch', 'incomparable', '고정 조건 불일치: 바닥 존재 변화는 지형 의존이라 판정 보류', c('S5.presence.fixedMismatch'));
    if (c('S5.presence.notCollected')) push('S5.presence.notCollected', 'incomparable', '존재 상태를 수집하지 못한 행(어느 쪽이든)', c('S5.presence.notCollected'));
    if (c('S5.map.change')) push('S5.map.change', 'fail', '굴 지도 존재 상태 변화(소실·생성, 허용 목록 밖, 고정 조건 일치)', c('S5.map.change'));
    if (c('S5.map.fixedMismatch')) push('S5.map.fixedMismatch', 'incomparable', '고정 조건 불일치: 지도 변화는 지형 의존이라 판정 보류', c('S5.map.fixedMismatch'));
    if (c('S5.noFloor.mapAbsentPair')) push('S5.noFloor.mapAbsentPair', 'incomparable', '양쪽 mapAbsent: 지도 상태 유지(통과), 바닥 비교 불가(그 키 한정)', c('S5.noFloor.mapAbsentPair'));
    if (c('S5.noFloorReason.unconfirmed')) push('S5.noFloorReason.unconfirmed', 'incomparable', 'noFloor 사유 미확정(mapIncomplete·unknown: 상대 상태와 무관)', c('S5.noFloorReason.unconfirmed'));
  }

  // 청크 준비 상태·서명(G2 ready, G6). 고정 조건과 독립이며 ID 소실·중복 등 다른 검사 결과를 덮지 않는다.
  let chunkReady = true;
  if (spec.table === 'chunks') {
    for (const [side, o, v, st] of [['base', B, bv, 'incomparable'], ['chg', C, cv, 'unverified']]) {
      const who = side === 'base' ? '기준선' : '변경 후';
      const rs = readyState(o);
      if (rs.st === 'settled') push(`G2.ready.${side}`, 'pass', '');
      else { chunkReady = false; push(`G2.ready.${side}`, rs.st === 'inconsistent' ? st : 'incomparable', `${who} ${rs.why}: 서명·메시 비교 불가`); continue; }
      const sv = sigViolations(v);
      push(`G6.sig.${side}`, sv.sig.length ? (side === 'chg' ? 'fail' : 'incomparable') : 'pass', sv.sig.length ? `${who} 안정화 후 storedSig≠recomputedSig 또는 음수: ${sv.sig.join(', ')}` : '', sv.sig.length);
      if (sv.derived.length) push(`G6.sigDerived.${side}`, st, `${who} near/passage 가 storedSig 의 파생값과 다름(입력 결함): ${sv.derived.join(', ')}`, sv.derived.length);
      if (sv.bad.length) push(`G6.sigFields.${side}`, st, `${who} 서명 필드 누락·형 오류: ${sv.bad.join(', ')}`, sv.bad.length);
      if (sv.marker.length) push(`G6.sigMarker.${side}`, 'incomparable', `${who} 서명 필드 명시 미수집(해당 키만 비교 불가): ${sv.marker.join(', ')}`, sv.marker.length);
    }
  }

  // S6/S7 값 비교는 S3 일치가 선행 조건
  if (fx.state !== 'equal') { push('S7.values', 'notrun', '선행 조건 실패: 고정 조건(S3)'); return result({ axes }); }
  if (!chunkReady) { push('S7.values', 'incomparable', '청크 준비 상태 미충족(G2.ready): 서명·메시 값 비교 불가'); return result({ axes }); }
  if (targets.length === 0) {
    const anyFail = checks.some((c) => c.status === 'fail');
    const incReasons = skippedInvalid + unresolved.length + scopeOut.length + Object.entries(cnt).filter(([id]) => /notCollected|unconfirmed|mapAbsentPair|fixedMismatch/.test(id)).reduce((a, [, n]) => a + n, 0);
    if (anyFail) push('S6.target', 'notrun', '선행 실패로 값 비교 미실행(가짜 표본 없음 집계 금지)');
    else if (incReasons) push('S6.target', 'incomparable', '비교 대상이 비교 불가 사유(미수집·미확정·자체 결함 행·소유 면 미확정·관찰 범위 밖)로 0건');
    else push('S6.target', 'nosample', '값 비교 적용 대상 0(정상 사유)');
    return result({ axes });
  }
  push('S6.target', 'pass', '', targets.length);
  let mism = 0, fieldInc = 0, vhashContra = 0; const mismFields = new Set();
  for (const k of targets) {
    const rb = bv.valid.get(k), rc = cv.valid.get(k), eq = {};
    for (const [name, type] of spec.fields) {
      const a = NORM[type](S.getF(rb, name)), c = NORM[type](S.getF(rc, name));
      if (a.k !== 'ok' || c.k !== 'ok') { fieldInc++; eq[name] = 'inc'; continue; }
      eq[name] = same(a.v, c.v) ? 'eq' : 'ne';
      const consistencyOnly = spec.vhashConsistency && name === 'vhash';
      if (eq[name] === 'ne' && !consistencyOnly && !(opts.allow && opts.allow(k, name))) { mism++; mismFields.add(name); }
    }
    // vhash 는 정합성 검사: 화면 메시 동등 4요소가 같은데 vhash 만 다르면 수집기 모순(미검증)
    if (spec.vhashConsistency && ['fullHash', 'localToWorld', 'subMeshRangesHash', 'materials'].every((n) => eq[n] === 'eq') && eq.vhash === 'ne') vhashContra++;
  }
  push('S7.values.mismatch', mism ? 'fail' : 'pass', mism ? `값 불일치 필드: ${[...mismFields].join(',')}` : '', mism);
  if (fieldInc) push('S7.values.fieldIncomparable', 'incomparable', '한 쪽 필드가 명시 마커·누락: 해당 필드만 비교 불가', fieldInc);
  if (vhashContra) push('S7.vhashContradiction', 'unverified', 'vhash 정합성 모순(수집기 의심)', vhashContra);
  return result({ axes });
}

module.exports = { compareObservations, classifyPair, compareFixed };
