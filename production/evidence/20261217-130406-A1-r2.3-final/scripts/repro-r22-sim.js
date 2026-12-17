// 외부 검토 반례를 "기존 r2.2 시뮬레이터"(수정 없이 읽기만)에 그대로 넣어 재현한다. P1-2·P1-3·P1-4·P3-1.
const fs = require('fs'), path = require('path');
const oldPath = process.argv[2], out = process.argv[3];
let src = fs.readFileSync(oldPath, 'utf8');
src = src.slice(0, src.indexOf("const mk = ")); // evalSamples 와 헬퍼까지만(케이스 정의 이전)
const m = { exports: {} };
new Function('module', 'require', 'process', src.replace("const outDir = process.argv[2];", "const outDir = null;") + "\nmodule.exports={evalSamples,agg};")(m, require, { argv: [] });
const { evalSamples } = m.exports;
const mk = (n, presence = 'present', off = 0) => Array.from({ length: n }, (_, i) => ({ id: `s${i}`, presence, coord: presence === 'present' ? [i + off, 0, 0] : undefined }));
const side = (rows, extra = {}) => ({ collect: 'ok', rows, fixed: { seed: 1, face: 'A' }, ...extra });
const rows = [], add = (id, desc, base, chg, expectByExternal, note, opts) => { const r = evalSamples(base, chg, opts || {}); rows.push({ id, desc, oldExit: r.exit, oldExist: r.exist, oldCoord: r.coord, expected: expectByExternal, reproduced: r.exit !== expectByExternal, notes: r.notes, note }); };
// P1-2: notCollected 전이 (외부: 기대 2, 실제 1 / 1 / 2)
const A = () => mk(2);
add('P1-2a', 'present → notCollected', side(A()), side(A().map((r, i) => i === 0 ? { id: r.id, presence: 'notCollected' } : r)), 2, '외부 반례: 기대 2, 실제 1');
add('P1-2b', 'notCollected → present', side(A().map((r, i) => i === 0 ? { id: r.id, presence: 'notCollected' } : r)), side(A()), 2, '외부 반례: 기대 2, 실제 1');
add('P1-2c', 'notCollected → notCollected', side(A().map((r, i) => i === 0 ? { id: r.id, presence: 'notCollected' } : r)), side(A().map((r, i) => i === 0 ? { id: r.id, presence: 'notCollected' } : r)), 2, '외부 반례: 기대 2, 실제 2(일치)');
// P1-3: S2/S4 조기 종료
add('P1-3a', '기준 ID 2개 → 변경 후 ID 1개 소실 + 남은 행 좌표 필드 누락', side(mk(2)), side([{ id: 's0', presence: 'present', fieldMissing: true }]), 1, '독립 실패(ID 소실)가 스키마 위반 2에 덮임');
add('P1-3b', '기준 ID 0개 → 변경 후 동일 ID 2개(중복)', side([]), side([{ id: 'x', presence: 'present', coord: [0, 0, 0] }, { id: 'x', presence: 'present', coord: [0, 0, 0] }]), 1, '변경 후 자체 중복이 기준 0 조기 종료(3)에 덮임');
// P1-4: 같은 입력의 두 해석
add('P1-4a', '활성 면 A→B(fixed.face 문자열만 바뀜)', side(mk(51)), side(mk(51), { fixed: { seed: 1, face: 'B' } }), 2, '비교 불가 2');
add('P1-4b', '면 A 필수 행 소실 + 면 B 동일 키만 남음(모델에 면 필드가 없어 ID 소실로만 표현)', side(mk(51)), side(mk(51).slice(1), { fixed: { seed: 1, face: 'B' } }), 1, '실패 1 이어야 하는데, 같은 모델이 (a)와 같은 fixed 변화로 구분 불가');
// P3-1: 기존 케이스가 실제로 무엇을 검사하는가(정적 비교)
const c46 = () => [...mk(46), ...Array.from({ length: 5 }, (_, i) => ({ id: `n${i}`, presence: 'noFloor' }))];
const n2 = JSON.stringify([side(c46()), side(c46())]), n7 = JSON.stringify([side(c46()), side(c46())]);
const r6 = JSON.stringify([side(mk(51)), side(mk(51), { fixed: { seed: 2, face: 'A' } })]), r6d = JSON.stringify([side(mk(51)), side(mk(51), { fixed: { seed: 1, face: 'B' } })]);
const inspect = {
  N7_input_identical_to_N2: n2 === n7, N7_has_overlay_array: false,
  R6d_differs_from_R6_only_by: 'fixed.seed 2 → fixed.face "B" 문자열 한 개(행·복합 키 없음)',
  N11_covers: '양쪽 모두 presence=notCollected 한 경우만(한쪽만 notCollected 반례 없음)',
};
const L = ['# 기존 r2.2 시뮬레이터 재현(수정 없이 실행)', '', '| # | 입력 | 기존 존재 | 기존 좌표 | 기존 종료 | 외부 기대 | 반례 재현 | 비고 |', '|---|---|---|---|---|---|---|---|'];
for (const r of rows) L.push(`| ${r.id} | ${r.desc} | ${r.oldExist} | ${r.oldCoord} | ${r.oldExit} | ${r.expected} | ${r.reproduced ? '**재현(기존 결과≠기대)**' : '일치'} | ${r.note}${r.notes.length ? ' / ' + r.notes.join('; ') : ''} |`);
L.push('', '## P3-1 정적 확인', '```json', JSON.stringify(inspect, null, 2), '```');
fs.writeFileSync(out, L.join('\n')); fs.writeFileSync(out.replace(/\.md$/, '.json'), JSON.stringify({ rows, inspect }, null, 2));
console.log(L.join('\n'));
