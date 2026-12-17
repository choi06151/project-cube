// A1 r2.2 설계 적합성 시뮬레이터(A2 검사기가 아니다): 3부 §5.8 의 판정 순서를 추상 입력에 적용해
// 판정표 행들이 서로 모순되지 않는지, 종료 코드 우선순위(1>3>2>0)가 지켜지는지 확인한다. 게임·Unity 와 무관, 구현물이 아니라 문서의 기계적 점검.
const fs = require('fs'), path = require('path');
const outDir = process.argv[2];
const PRI = { 1: 4, 3: 3, 2: 2, 0: 1 };
const agg = codes => codes.reduce((a, c) => (PRI[c] > PRI[a] ? c : a), 0);
const isFinite_ = v => typeof v === 'number' && Number.isFinite(v);

// 입력 모델: side = { collect:'ok'|'error'|'empty', rows:[{id, presence:'present'|'noFloor'|'notCollected', coord?:[x,y,z]|'notCollected'|'NaN', fieldMissing?:bool}], fixed:{...}, dupIds?:[] }
// opts = { allow: (id)=>bool 허용된 의도적 변경 id 판별, tol:0 }
function evalSamples(base, chg, opts = {}) {
  const log = []; const res = { exist: null, coord: null, notes: log };
  // S1 입력 파싱·수집 성공
  if (base.collect !== 'ok' || chg.collect !== 'ok') { res.exist = 2; res.coord = 2; log.push(`S1 수집 실패(${base.collect}/${chg.collect}) → 미검증`); return fin(res); }
  // S2 스키마·필드 유효성 (기준선 쪽 결함은 기준선 무효=2, 변경 후 쪽 결함은 위반)
  const dup = s => new Set(s.rows.map(r => r.id)).size !== s.rows.length;
  const nonFinite = s => s.rows.some(r => r.coord === 'NaN' || (Array.isArray(r.coord) && r.coord.some(v => !isFinite_(v))));
  const schemaBad = s => s.rows.some(r => (r.presence === 'noFloor' && r.coord && r.coord !== 'notCollected') || (r.presence === 'present' && r.fieldMissing));
  let s2 = 0, s2base = 0;
  if (dup(base) || nonFinite(base) || schemaBad(base)) { s2base = 2; log.push('S2 기준선 무효(중복·비유한·스키마)'); }
  if (s2base) { res.exist = 2; res.coord = 2; return fin(res); }
  const chgSchema = schemaBad(chg);
  if (chgSchema) { log.push('S2 변경 후 스키마 위반(수집기 계약 위반) → 미검증'); res.exist = 2; res.coord = 2; return fin(res); }
  const chgDup = dup(chg), chgNan = nonFinite(chg);
  // S3 비교 조건 성립 여부 (값 비교 단계에만 영향. ID 존재 검사는 계획 ID 집합이 수집기에서 오므로 독립)
  const fixedOk = JSON.stringify(base.fixed) === JSON.stringify(chg.fixed);
  // S4 필수 표본 기대 집합 = 기준선의 id 전체(noFloor 포함). 기준선이 비면 기준 없음
  const exp = base.rows;
  if (exp.length === 0) { res.exist = 3; res.coord = 3; log.push('S4 기준 표본 0 → 표본 없음'); return fin(res); }
  // S5 존재·중복·소실 (id 계획 집합은 수집기가 정하므로 고정 조건과 독립. 존재 상태(present/noFloor)는 지형에 의존하므로 고정 조건이 맞을 때만 판정)
  const cmap = new Map(chg.rows.map(r => [r.id, r]));
  const lost = exp.filter(r => !cmap.has(r.id));
  const stateDiff = exp.filter(r => cmap.has(r.id) && cmap.get(r.id).presence !== r.presence);
  const nc = exp.filter(r => r.presence === 'notCollected' || (cmap.get(r.id) && cmap.get(r.id).presence === 'notCollected'));
  if (chgDup || chgNan || lost.length || (fixedOk && stateDiff.length)) res.exist = 1; else res.exist = (nc.length || (!fixedOk && stateDiff.length)) ? 2 : 0; // 존재 상태 자체를 수집하지 못한 id 가 있으면(실패가 없을 때) 비교 불가
  if (chgDup) log.push('S5 변경 후 중복 id → 실패'); if (chgNan) log.push('S5 변경 후 NaN/Infinity → 실패');
  if (lost.length) log.push(`S5 필수 id 소실 ${lost.length} → 실패`); if (stateDiff.length) log.push(`S5 존재 상태 변화 ${stateDiff.length} → ${fixedOk ? '실패(허용 목록 밖)' : '비교 불가(고정 조건 불일치)'}`);
  // S6 좌표 비교 적용 대상: 양쪽 present 이고 notCollected 아님. 고정 조건 불일치면 실행하지 않는다(가짜 실패 금지)
  if (!fixedOk) { res.coord = 2; log.push('S3 고정 조건 불일치 → 좌표 비교 불가(실행 안 함)'); return fin(res); }
  const targets = exp.filter(r => r.presence === 'present' && cmap.get(r.id) && cmap.get(r.id).presence === 'present');
  if (nc.length && targets.length === 0) { res.coord = 2; log.push('S6 미수집 필드만 → 비교 불가'); return fin(res); }
  if (targets.length === 0 && res.exist === 1) { res.coord = null; log.push('S6 선행 실패(존재 검사)로 좌표 비교 미실행 — 가짜 실패·가짜 표본 없음으로 집계하지 않는다'); return fin(res); }
  if (targets.length === 0) { res.coord = 3; log.push('S6 좌표 비교 적용 대상 0 → 표본 없음'); return fin(res); }
  // S7 실제 값 비교
  let bad = 0; for (const r of targets) { const c = cmap.get(r.id); const same = JSON.stringify(r.coord) === JSON.stringify(c.coord); if (!same && !(opts.allow && opts.allow(r.id))) bad++; }
  res.coord = bad ? 1 : 0; if (bad) log.push(`S7 좌표 불일치 ${bad} → 실패`);
  return fin(res);
  function fin(r) { r.exit = agg([r.exist, r.coord].filter(x => x !== null)); return r; }
}
const mk = (n, presence = 'present', off = 0) => Array.from({ length: n }, (_, i) => ({ id: `s${i}`, presence, coord: presence === 'present' ? [i + off, 0, 0] : undefined }));
const side = (rows, extra = {}) => ({ collect: 'ok', rows, fixed: { seed: 1, face: 'A' }, ...extra });
const cases = [];
const add = (id, desc, base, chg, expect, opts) => cases.push({ id, desc, base, chg, expect, opts });
add('R1', '51 → 정상 수집 0개', side(mk(51)), side([]), 1);
add('R2', '51 → 완전히 다른 ID 51개', side(mk(51)), side(mk(51).map(r => ({ ...r, id: 'x' + r.id }))), 1);
add('R3', '51 → 필수 ID 1개 누락', side(mk(51)), side(mk(51).slice(1)), 1);
add('R4', '0 → 0 정상 수집', side([]), side([]), 3);
add('R5', '51 → 수집기 예외·출력 없음', side(mk(51)), { collect: 'error', rows: [], fixed: { seed: 1, face: 'A' } }, 2);
add('R5b', '기준선 수집 실패', { collect: 'empty', rows: [], fixed: { seed: 1, face: 'A' } }, side(mk(51)), 2);
add('R6', '동일 ID → 고정 조건 불일치', side(mk(51)), side(mk(51), { fixed: { seed: 2, face: 'A' } }), 2);
add('R6b', '고정 조건 불일치 + ID 1개 소실(독립 실패는 덮이지 않음)', side(mk(51)), side(mk(51).slice(1), { fixed: { seed: 2, face: 'A' } }), 1);
add('R6c', '고정 조건 불일치 + 존재 상태(바닥→noFloor)만 다름', side(mk(51)), side(mk(51).map((r, i) => i === 4 ? { id: r.id, presence: 'noFloor' } : r), { fixed: { seed: 2, face: 'A' } }), 2);
add('R6d', '면(face) 고정 조건 불일치(같은 viewUp·같은 청크 키, 다른 면)', side(mk(51)), side(mk(51), { fixed: { seed: 1, face: 'B' } }), 2);
add('R7', '동일 ID → 변경 후 중복 ID', side(mk(3)), side([...mk(3), { id: 's1', presence: 'present', coord: [1, 0, 0] }]), 1);
add('R7b', '기준선 중복 ID(기준선 무효)', side([...mk(3), { id: 's1', presence: 'present', coord: [1, 0, 0] }]), side(mk(3)), 2);
add('R8', '동일 ID → 변경 후 NaN', side(mk(3)), side(mk(3).map((r, i) => i === 1 ? { ...r, coord: [NaN, 0, 0] } : r)), 1);
add('R8b', '기준선 NaN(기준선 무효)', side(mk(3).map((r, i) => i === 1 ? { ...r, coord: [Infinity, 0, 0] } : r)), side(mk(3)), 2);
add('R9a', '허용된 의도적 변경(허용 id 만 다름)', side(mk(3)), side(mk(3).map((r, i) => i === 1 ? { ...r, coord: [99, 0, 0] } : r)), 0, { allow: id => id === 's1' });
add('R9b', '허용 목록 밖 변경', side(mk(3)), side(mk(3).map((r, i) => i === 2 ? { ...r, coord: [99, 0, 0] } : r)), 1, { allow: id => id === 's1' });
add('R10', '기준선 0 → 변경 후 51(기준 없음)', side([]), side(mk(51)), 3);
// noFloor 8경우 (P1-1)
const c46 = () => [...mk(46), ...Array.from({ length: 5 }, (_, i) => ({ id: `n${i}`, presence: 'noFloor' }))];
add('N1', '양쪽 정상 바닥, 좌표 동일', side(mk(51)), side(mk(51)), 0);
add('N2', '양쪽 모두 noFloor(C0~C3: 46 present + 5 noFloor)', side(c46()), side(c46()), 0);
add('N3', '정상 바닥 → noFloor', side(mk(51)), side(mk(51).map((r, i) => i === 4 ? { id: r.id, presence: 'noFloor' } : r)), 1);
add('N4', 'noFloor → 정상 바닥', side(c46()), side(c46().map((r, i) => i === 47 ? { id: r.id, presence: 'present', coord: [0, 0, 0] } : r)), 1);
add('N5', '기존 필수 ID 자체 소실(noFloor ID 포함)', side(c46()), side(c46().slice(0, 50)), 1);
add('N6', '수집기 오류로 present 행의 좌표 필드 누락', side(mk(3)), side(mk(3).map((r, i) => i === 0 ? { id: r.id, presence: 'present', fieldMissing: true } : r)), 2);
add('N7', '오버레이가 noFloor 를 정상 제외(개수 46)', side(c46()), side(c46()), 0);
add('N8', '전체 표본이 noFloor → 좌표 비교 대상 0', side(mk(5, 'noFloor')), side(mk(5, 'noFloor')), 3);
add('N9', 'noFloor 행이 좌표를 가짐(수집기 계약 위반)', side(c46()), side(c46().map((r, i) => i === 47 ? { ...r, coord: [0, 0, 0] } : r)), 2);
add('N10', '변경 후에 기준선에 없던 추가 id(기록만)', side(mk(51)), side([...mk(51), { id: 'extra', presence: 'present', coord: [0, 0, 0] }]), 0);
add('N11', '필드 notCollected 만 있는 기준선(예: r1 에 없던 필드)', side(mk(3).map(r => ({ id: r.id, presence: 'notCollected' }))), side(mk(3).map(r => ({ id: r.id, presence: 'notCollected' }))), 2);
const rows = cases.map(c => { const r = evalSamples(c.base, c.chg, c.opts || {}); return { ...c, got: r.exit, exist: r.exist, coord: r.coord, notes: r.notes, ok: r.exit === c.expect }; });
const bad = rows.filter(r => !r.ok);
const L = ['# 판정표 적합성 시뮬레이션 (verdict-sim.js) — 설계 모순 점검이며 A2 검사기 실행이 아니다', '', '| # | 상황 | 존재 판정 | 좌표 판정 | 종료 코드 | 기대 | 일치 | 근거 |', '|---|---|---|---|---|---|---|---|'];
for (const r of rows) L.push(`| ${r.id} | ${r.desc} | ${r.exist} | ${r.coord} | ${r.got} | ${r.expect} | ${r.ok ? '✅' : '❌'} | ${r.notes.join('; ') || '모두 통과'} |`);
L.push('', `행 ${rows.length}개, 불일치 ${bad.length}개.`);
// 집계 우선순위 전 조합
const codes = [0, 1, 2, 3]; let prioOk = true; const prio = [];
for (const a of codes) for (const b of codes) { const g = agg([a, b]); const w = [a, b].includes(1) ? 1 : [a, b].includes(3) ? 3 : [a, b].includes(2) ? 2 : 0; if (g !== w) prioOk = false; prio.push(`${a}+${b}→${g}`); }
L.push(`종료 코드 집계 16조합 우선순위(1>3>2>0) 위반: ${prioOk ? 0 : '있음'}`);
fs.mkdirSync(outDir, { recursive: true });
fs.writeFileSync(path.join(outDir, 'verdict-sim.md'), L.join('\n'));
console.log(L.join('\n')); process.exit(bad.length ? 1 : 0);
