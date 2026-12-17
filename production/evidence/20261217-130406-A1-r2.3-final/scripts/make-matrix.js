// 모든 픽스처 결과를 모아 verdict-matrix.md 와 집계 JSON 을 만든다.
const fs = require('fs'), path = require('path'); const root = process.argv[2];
const rd = f => JSON.parse(fs.readFileSync(path.join(root, 'out', f), 'utf8'));
const a = rd('cases-samples-chunks.json'), b = rd('cases-physical.json');
const all = [...a, ...b]; const bad = all.filter(r => !r.ok);
const GN = { R: '표본 판정표(R)', N: 'noFloor(N)', P: 'presence 3×3(P)', F: '좌표 필드 3×3(F)', I: '독립성·복합 결함(I)', FA: '면·복합 키(FA)', V: '가시성 스키마(V)', M: '화면 메시 해시(M, A2-25)', OV: '오버레이 실제 배열(OV)', CV: '변환기 적합성(CV)', CB: '충돌 기준선 수집기 자체 검증(CB)', CC: '충돌 변경 후 회귀(CC)', K: '단면 3조건(K, A2-26)' };
const L = ['# 판정 행렬 (r2.3) — 설계 검증, A2 실행이 아님', '', `총 ${all.length}행, 기대 일치 ${all.length - bad.length}, 불일치 ${bad.length}.`, '기대 종료 코드는 3부 r2.3 의 규칙에서 **손으로** 정했다(엔진 출력 복사 아님). 입력: 실제 T0 관찰을 변환한 행·복합 키(R·N·P·F·I·FA·V·M·OV·CV), 계약 필드를 가진 합성 입력(CB·CC·K, 실제 Unity 수집 아님).', ''];
const groups = [...new Set(all.map(r => r.group))];
for (const g of groups) {
  const rows = all.filter(r => r.group === g);
  L.push(`## ${GN[g] || g} — ${rows.length}행`, '', '| # | 상황 | 기대 | 실제 | 일치 | 비정상 검사(통과·미실행 제외 또는 미실행 표시) |', '|---|---|---|---|---|---|');
  for (const r of rows) L.push(`| ${r.id} | ${r.desc.replace(/\|/g, '/')} | ${r.expect} | ${r.got} | ${r.ok ? '✅' : '❌'} | ${(r.checks || []).filter(x => !x.endsWith(':pass')).join(' ')} |`);
  L.push('');
}
L.push('## 종료 코드 우선순위 1>3>2>0', '16조합(0~3 두 개) 집계 위반 없음은 `scripts/priority-check.js` 가 별도로 확인한다. 이 행렬은 **복합 결함이 실제로 S1~S8·C·G 검사를 모두 통과해** 집계된 행(I·FA·CC·K)을 포함한다.');
fs.writeFileSync(path.join(root, 'verdict-matrix.md'), L.join('\n'));
const sum = {}; for (const g of groups) { const rows = all.filter(r => r.group === g); sum[g] = { rows: rows.length, ok: rows.filter(r => r.ok).length }; }
fs.writeFileSync(path.join(root, 'out', 'verdict-summary.json'), JSON.stringify({ total: all.length, ok: all.length - bad.length, bad: bad.length, groups: sum }, null, 1));
console.log(JSON.stringify({ total: all.length, ok: all.length - bad.length, bad: bad.length, groups: sum }));
