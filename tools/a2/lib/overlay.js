// A2-21(오버레이 원점·해상도·캡처 연결)과 A2-24 CV(변환기 면 적합성). 정본 §5.1.1·§5.1.2.
//
// r2(P2-2·P2-3): 오버레이 항목의 px·py 와 관찰의 viewport 는 양쪽 모두 유효한 값이어야 픽셀 환산을 비교할 수 있다(누락·무효·마커는 비교 불가 2).
// 면 표기는 FaceSlots 규칙(0 -X, 1 +X, 2 -Y, 3 +Y, 4 -Z, 5 +Z)으로 대조한다: 법선이 viewUp(0,1,0)과 같은 것은 +Y 면(번호 3)일 때만 정상이다.
'use strict';
const V = require('./verdict.js');
const { NORM, isMarker } = require('./num.js');

const TOL = 0.05; // 오버레이 px,py 는 소수 한 자리 반올림(정본 §5.1.1)
const isObj = (v) => v !== null && typeof v === 'object' && !Array.isArray(v);
const nc = (v) => v === undefined || v === null || isMarker(v);
const nonEmpty = (v) => typeof v === 'string' && v.length > 0;
const isPosInt = (v) => typeof v === 'number' && Number.isInteger(v) && v > 0;
const isFin = (v) => typeof v === 'number' && Number.isFinite(v);
const num3 = (a) => Array.isArray(a) && a.length === 3 && a.every(isFin);
const R = (a) => a.map((x) => Math.round(x)).join(',');
/** 면 번호 → 바깥 단위 법선(게임 FaceSlots.Normal: 번호 = 축*2 + (0 음, 1 양)). */
const FACE_NORMALS = [[-1, 0, 0], [1, 0, 0], [0, -1, 0], [0, 1, 0], [0, 0, -1], [0, 0, 1]];
const list = (a, max = 6) => (a.length > max ? `${a.slice(0, max).join(', ')} 외 ${a.length - max}건` : a.join(', '));

/** 오버레이 입력 검사. ID 집합 = present 집합(복합 키), 픽셀 환산 px=vx·W, py=(1−vy)·H(원점 좌상단), 해상도 = capture.renderW/H. */
function checkOverlayImpl(obsIn, overlayIn) {
  const obs = isObj(obsIn) ? obsIn : {}, overlay = isObj(overlayIn) ? overlayIn : {};
  const checks = [];
  const push = (id, st, reason, n) => checks.push(V.check(id, st, reason, n));
  const sc = isObj(obs.scope) ? obs.scope : {};
  const multi = sc.mode === 'multi';
  const activeFace = sc.activeFace;
  const faceOf = (p) => (nonEmpty(p.faceId) ? p.faceId : multi ? null : nonEmpty(activeFace) ? activeFace : null);
  const keyOf = (f, id) => `${f}|${id}`;
  const cap = isObj(obs.capture) ? obs.capture : {};

  // OV3: 해상도(다른 검사와 독립)
  const resBad = nc(cap.renderW) || nc(cap.renderH) || !isPosInt(overlay.width) || !isPosInt(overlay.height) || overlay.width !== cap.renderW || overlay.height !== cap.renderH;

  if (!Array.isArray(obs.samples) || !Array.isArray(overlay.projected)) {
    push('OV1.idSet', 'unverified', `입력 형식 오류: ${!Array.isArray(obs.samples) ? '관찰 samples 배열 없음' : ''}${!Array.isArray(overlay.projected) ? ' 오버레이 projected 배열 없음' : ''}`.trim());
    push('OV3.resolution', resBad ? 'unverified' : 'pass', `오버레이 해상도 ${overlay.width}×${overlay.height} ≠ capture.renderW/H(${cap.renderW}×${cap.renderH})`);
    push('OV2.pixel', 'notrun', '선행 조건 실패: 연결할 관찰·오버레이 항목 없음');
    return V.finish(checks);
  }

  // 관찰 쪽: present 행(복합 키). 형식이 틀린 행·같은 키 중복은 연결을 모호하게 하므로 보고한다
  const pres = new Map(), presDup = new Set(); let obsInvalid = 0;
  for (const r of obs.samples) {
    if (!isObj(r) || !nonEmpty(r.id) || !nonEmpty(r.faceId)) { obsInvalid++; continue; }
    if (r.presence !== 'present') continue;
    const k = keyOf(r.faceId, r.id);
    if (pres.has(k)) presDup.add(k); else pres.set(k, r);
  }
  // 오버레이 쪽: 항목 형식·귀속 면·중복
  const keys = [], unattributed = [], ovInvalid = [], entries = [];
  overlay.projected.forEach((p, i) => {
    if (!isObj(p) || !nonEmpty(p.id)) { ovInvalid.push(`#${i}`); return; }
    const f = faceOf(p);
    if (f === null) { unattributed.push(p.id); return; }
    const k = keyOf(f, p.id); keys.push(k); entries.push([k, p]);
  });
  const set = new Set(keys);
  const extra = [...set].filter((k) => !pres.has(k)), missing = [...pres.keys()].filter((k) => !set.has(k));
  const dup = keys.length - set.size;
  const bad = extra.length + missing.length + dup + unattributed.length + ovInvalid.length + presDup.size + obsInvalid;
  push('OV1.idSet', bad ? 'unverified' : 'pass', bad ? `오버레이 키 집합 ≠ present 집합(초과 ${extra.length}, 부족 ${missing.length}, 중복 ${dup}, 면 귀속 불가 ${unattributed.length}, 오버레이 항목 형식 오류 ${ovInvalid.length}, 관찰 present 중복 ${presDup.size}, 관찰 행 형식 오류 ${obsInvalid})` : '', bad);
  push('OV3.resolution', resBad ? 'unverified' : 'pass', `오버레이 해상도 ${overlay.width}×${overlay.height} ≠ capture.renderW/H(${cap.renderW}×${cap.renderH})`);

  // OV2: 픽셀 환산. 양쪽(관찰 viewport·오버레이 px,py) 값이 유효해야 비교한다. 누락·무효·마커는 조용히 건너뛰지 않고 비교 불가(2)
  const pxBad = [], vpBad = [], mismatch = []; let pairs = 0;
  for (const [k, p] of entries) {
    const r = pres.get(k); if (!r) continue;                    // 짝이 없는 항목은 OV1 이 보고한다
    const vp = isObj(r.vis) ? NORM.f32x3(r.vis.viewport) : { k: 'missing' };
    const okPx = isFin(p.px) && isFin(p.py);
    if (!okPx) pxBad.push(k);
    if (vp.k !== 'ok') vpBad.push(k);
    if (!okPx || vp.k !== 'ok' || resBad) continue;
    pairs++;
    const [vx, vy] = vp.v;
    if (Math.abs(vx * overlay.width - p.px) > TOL + 1e-9 || Math.abs((1 - vy) * overlay.height - p.py) > TOL + 1e-9) mismatch.push(k);
  }
  const why = [];
  if (pxBad.length) why.push(`오버레이 px·py 누락·무효: ${list(pxBad)}`);
  if (vpBad.length) why.push(`관찰 viewport 누락·미측정·무효: ${list(vpBad)}`);
  if (mismatch.length) why.push(`환산 불일치: ${list(mismatch)}`);
  if (why.length) push('OV2.pixel', 'unverified', `${why.join('; ')} (px=vx·W, py=(1−vy)·H ±0.05, 원점 좌상단)`, pxBad.length + vpBad.length + mismatch.length);
  else if (resBad) push('OV2.pixel', 'notrun', '선행 조건 실패: 해상도 불일치(환산 기준 없음)');
  else if (pairs === 0) push('OV2.pixel', bad ? 'notrun' : 'nosample', bad ? '선행 조건 실패: 연결된 쌍이 없음(OV1 이 연결 결함을 보고)' : '환산을 비교한 연결 쌍이 없음');
  else push('OV2.pixel', 'pass', '픽셀 환산 px=vx·W, py=(1−vy)·H (±0.05, 원점 좌상단)', pairs);
  return V.finish(checks);
}

/** ring↔PNG 연결: renderFrame·imageW/H 가 없거나 렌더 해상도와 다르면 픽셀 비교는 비교 불가. */
function checkPixelLinkImpl(capture) {
  const c = isObj(capture) ? capture : {};
  const ok = !nc(c.renderFrame) && isPosInt(c.imageW) && isPosInt(c.imageH) && c.imageW === c.renderW && c.imageH === c.renderH;
  return V.finish([V.check('OV4.pixelLink', ok ? 'pass' : 'incomparable', ok ? '' : 'ring↔PNG 연결 정보 없음 또는 PNG 해상도가 렌더 해상도와 다름: 픽셀 비교 불가')]);
}

/**
 * A2-24 CV: 변환기가 viewUp 을 면 법선으로 복사하면 불합격(1). 면 표기끼리 어긋나면 미검증(2).
 * viewUp 은 모든 면에서 (0,1,0)이라 +Y 면의 법선과 값이 같다. 그래서 "값이 같다"는 복사의 증거가 아니다:
 * 법선이 viewUp 과 같으면서 면 번호가 그 법선의 번호와 다를 때(또는 활성 면만 viewUp 과 같을 때)만 복사로 본다.
 */
function checkConverterFaceImpl(obsIn) {
  const obs = isObj(obsIn) ? obsIn : {};
  const f = isObj(obs.face) ? obs.face : {};
  const sc = isObj(obs.scope) ? obs.scope : null;
  const vuRaw = Array.isArray(f.viewUp) ? f.viewUp : Array.isArray(obs.viewUp) ? obs.viewUp : null;
  const vuKey = num3(vuRaw) ? R(vuRaw) : null;
  const normalVec = num3(f.normal) ? f.normal : null;
  const normalKey = normalVec ? R(normalVec) : null;
  const idx = f.index;
  const idxOk = Number.isInteger(idx) && idx >= 0 && idx <= 5;
  const normalIsAxis = !!normalVec && normalVec.every(Number.isInteger) && FACE_NORMALS.some((n) => n.join(',') === normalVec.join(','));
  const indexMatches = normalIsAxis && idxOk && FACE_NORMALS[idx].join(',') === normalVec.join(',');
  const active = sc ? sc.activeFace : undefined;
  const copiedNormal = !!vuKey && normalKey === vuKey && !indexMatches;
  const copiedActive = !!vuKey && active === vuKey && !(normalKey === vuKey && indexMatches);
  const checks = [];
  checks.push(V.check('CV1.viewUpNotFace', copiedNormal || copiedActive ? 'fail' : 'pass', 'viewUp 을 면 식별자로 복사한 변환(viewUp 은 모든 면에서 (0,1,0), 법선이 같은 값인 면은 +Y(번호 3)뿐)'));
  const consistent = !normalVec || !sc || active === normalKey;
  checks.push(V.check('CV2.faceConsistent', consistent ? 'pass' : 'unverified', 'scope.activeFace 와 face.normal 이 같은 면을 가리킴'));
  if (f.source !== 'notCollected' && (normalVec || f.index !== undefined)) {
    const formOk = normalIsAxis && idxOk && indexMatches;
    checks.push(V.check('CV3.faceForm', formOk ? 'pass' : 'unverified', formOk ? '' : `면 표기 형식 오류: 법선은 축 단위 정수 벡터여야 하고 면 번호(0 -X, 1 +X, 2 -Y, 3 +Y, 4 -Z, 5 +Z)와 일치해야 한다(normal=${JSON.stringify(f.normal)}, index=${JSON.stringify(f.index)})`));
  }
  return V.finish(checks);
}

const checkOverlay = V.guarded('checkOverlay', checkOverlayImpl);
const checkPixelLink = V.guarded('checkPixelLink', checkPixelLinkImpl);
const checkConverterFace = V.guarded('checkConverterFace', checkConverterFaceImpl);
module.exports = { checkOverlay, checkPixelLink, checkConverterFace, TOL, FACE_NORMALS };
