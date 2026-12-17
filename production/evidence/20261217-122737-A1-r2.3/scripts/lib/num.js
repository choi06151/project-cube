// observation/1 r2.3 숫자 규칙의 기준 구현(설계 검증용). 계약: 3부 §5.7.3.
'use strict';
const NONFINITE = new Set(['NaN', 'Infinity', '-Infinity']);
const isMarker = v => v !== null && typeof v === 'object' && !Array.isArray(v) && v.status === 'notCollected';
const isNotMeasured = v => v !== null && typeof v === 'object' && !Array.isArray(v) && v.status === 'notMeasured';
// 정규화 결과: {k:'ok',v} | {k:'nonFinite',tok} | {k:'range'} | {k:'type'} | {k:'marker'} | {k:'missing'}
function normF32(raw) {
  if (raw === undefined) return { k: 'missing' };
  if (isMarker(raw)) return { k: 'marker' };
  if (typeof raw === 'string') return NONFINITE.has(raw) ? { k: 'nonFinite', tok: raw } : { k: 'type' };
  if (typeof raw !== 'number') return { k: 'type' };
  if (!Number.isFinite(raw)) return { k: 'nonFinite', tok: String(raw) };
  const f = Math.fround(raw);
  if (!Number.isFinite(f)) return { k: 'range' }; // 유한 double 이 float32 범위를 넘음: Infinity 로 취급하지 않고 스키마 위반
  return { k: 'ok', v: f === 0 ? 0 : f }; // -0 은 값 비교에서 +0 과 같다(해시 입력 비트는 별개: hash.js)
}
function normInt(raw) {
  if (raw === undefined) return { k: 'missing' };
  if (isMarker(raw)) return { k: 'marker' };
  if (typeof raw !== 'number' || !Number.isFinite(raw)) return { k: 'type' };
  if (!Number.isInteger(raw)) return { k: 'type' }; // 1.5 거부. 1, 1.0, 1E0 은 파싱 뒤 같은 정수 1
  if (raw < -2147483648 || raw > 2147483647) return { k: 'range' };
  return { k: 'ok', v: raw === 0 ? 0 : raw };
}
function normF64(raw) { // vhash 등 double 기원: float32 로 줄이지 않는다
  if (raw === undefined) return { k: 'missing' };
  if (isMarker(raw)) return { k: 'marker' };
  if (typeof raw === 'string') return NONFINITE.has(raw) ? { k: 'nonFinite', tok: raw } : { k: 'type' };
  if (typeof raw !== 'number') return { k: 'type' };
  if (!Number.isFinite(raw)) return { k: 'nonFinite', tok: String(raw) };
  return { k: 'ok', v: raw === 0 ? 0 : raw };
}
const normBool = raw => raw === undefined ? { k: 'missing' } : isMarker(raw) ? { k: 'marker' } : typeof raw === 'boolean' ? { k: 'ok', v: raw } : { k: 'type' };
const normStr = raw => raw === undefined ? { k: 'missing' } : isMarker(raw) ? { k: 'marker' } : typeof raw === 'string' ? { k: 'ok', v: raw } : { k: 'type' };
const normHex16 = raw => raw === undefined ? { k: 'missing' } : isMarker(raw) ? { k: 'marker' } : (typeof raw === 'string' && /^[0-9A-F]{16}$/.test(raw)) ? { k: 'ok', v: raw } : { k: 'type' };
function normArr(raw, len, elem) {
  if (raw === undefined) return { k: 'missing' };
  if (isMarker(raw)) return { k: 'marker' };
  if (!Array.isArray(raw) || (len != null && raw.length !== len)) return { k: 'type' };
  const out = [];
  let worst = null;
  for (const e of raw) { const n = elem(e); if (n.k !== 'ok') { worst = worst || n; } else out.push(n.v); }
  return worst ? worst : { k: 'ok', v: out };
}
const NORM = {
  f32: normF32, int: normInt, f64: normF64, bool: normBool, str: normStr, hex16: normHex16,
  f32x3: r => normArr(r, 3, normF32), f32x16: r => normArr(r, 16, normF32), intx2: r => normArr(r, 2, normInt), strArr: r => normArr(r, null, normStr),
};
const same = (a, b) => JSON.stringify(a) === JSON.stringify(b);
module.exports = { NORM, normF32, normInt, normF64, isMarker, isNotMeasured, same, NONFINITE };
