// observation/1 숫자 규칙(정본 3부 §5.7.3). 정규화 결과는 {k, v?} 이며 k 는
// ok | missing | marker | notMeasured | type | range | nonFinite | sentinel 중 하나다.
// 규칙: 파싱 → 정규화 → 스키마 검사 → 비교. 비교 단계에서 문자열 비교를 하지 않는다.
'use strict';
const NONFINITE = new Set(['NaN', 'Infinity', '-Infinity']);
const isObj = (v) => v !== null && typeof v === 'object' && !Array.isArray(v);
const isMarker = (v) => isObj(v) && v.status === 'notCollected';
const isNotMeasured = (v) => isObj(v) && v.status === 'notMeasured';
const pre = (raw) => (raw === undefined ? { k: 'missing' } : isMarker(raw) ? { k: 'marker' } : isNotMeasured(raw) ? { k: 'notMeasured' } : null);

function normF32(raw) {
  const p = pre(raw); if (p) return p;
  if (typeof raw === 'string') return NONFINITE.has(raw) ? { k: 'nonFinite', tok: raw } : { k: 'type' };
  if (typeof raw !== 'number') return { k: 'type' };
  if (!Number.isFinite(raw)) return { k: 'nonFinite', tok: String(raw) };
  const f = Math.fround(raw);
  if (!Number.isFinite(f)) return { k: 'range' }; // 유한 double 이 float32 범위 밖: 비유한 값이 아니라 스키마 위반
  return { k: 'ok', v: f === 0 ? 0 : f }; // -0 은 값 비교에서 +0 과 같다(해시 입력 비트는 hash.js 가 원본 비트를 쓴다)
}
function normF64(raw) { // vhash·time 등 double 기원: float32 로 줄이지 않는다
  const p = pre(raw); if (p) return p;
  if (typeof raw === 'string') return NONFINITE.has(raw) ? { k: 'nonFinite', tok: raw } : { k: 'type' };
  if (typeof raw !== 'number') return { k: 'type' };
  if (!Number.isFinite(raw)) return { k: 'nonFinite', tok: String(raw) };
  return { k: 'ok', v: raw === 0 ? 0 : raw };
}
function normInt(raw) {
  const p = pre(raw); if (p) return p;
  if (typeof raw !== 'number' || !Number.isFinite(raw) || !Number.isInteger(raw)) return { k: 'type' }; // 1.5 거부, 1·1.0·1E0 은 같은 1
  if (raw < -2147483648 || raw > 2147483647) return { k: 'range' };
  return { k: 'ok', v: raw === 0 ? 0 : raw };
}
const normBool = (raw) => pre(raw) || (typeof raw === 'boolean' ? { k: 'ok', v: raw } : { k: 'type' });
const normStr = (raw) => pre(raw) || (typeof raw === 'string' ? { k: 'ok', v: raw } : { k: 'type' });
const normHex16 = (raw) => pre(raw) || (typeof raw === 'string' && /^[0-9A-F]{16}$/.test(raw) ? { k: 'ok', v: raw } : { k: 'type' });
/** 가려진 개수: 음수 센티널(-1)은 값이 아니다. 미측정은 notMeasured 마커로만 표현한다. */
function normOccluders(raw) {
  const p = pre(raw); if (p) return p;
  if (typeof raw !== 'number' || !Number.isInteger(raw)) return { k: 'type' };
  return raw < 0 ? { k: 'sentinel' } : { k: 'ok', v: raw };
}
/** 배열: 원소 오류를 전부 모은다(첫 오류에서 멈추지 않는다). k 는 대표 종류(비유한 > 범위 > 형), ks 는 나온 종류 전체. */
function normArr(raw, len, elem) {
  const p = pre(raw); if (p) return p;
  if (!Array.isArray(raw) || (len != null && raw.length !== len)) return { k: 'type' };
  const out = [], kinds = new Set();
  for (const e of raw) {
    const n = elem(e);
    if (n.k === 'ok') out.push(n.v);
    else kinds.add(n.k === 'missing' || n.k === 'marker' || n.k === 'notMeasured' ? 'type' : n.k);
  }
  if (!kinds.size) return { k: 'ok', v: out };
  const k = ['nonFinite', 'sentinel', 'range', 'type'].find((x) => kinds.has(x)) || [...kinds][0];
  return { k, ks: [...kinds] };
}
const NORM = {
  f32: normF32, f64: normF64, int: normInt, bool: normBool, str: normStr, hex16: normHex16,
  f32x3: (r) => normArr(r, 3, normF32), f32x16: (r) => normArr(r, 16, normF32),
  intx2: (r) => normArr(r, 2, normInt), strArr: (r) => normArr(r, null, normStr),
};
module.exports = { NORM, normF32, normF64, normInt, normBool, normStr, normHex16, normOccluders, isMarker, isNotMeasured, NONFINITE };
