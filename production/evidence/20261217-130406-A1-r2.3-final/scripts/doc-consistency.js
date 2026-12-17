// 문서 간 규칙 일치 점검(정적). 사용: node doc-consistency.js <저장소 루트>
'use strict'; const fs = require('fs'), path = require('path'); const root = process.argv[2];
const rd = f => fs.readFileSync(path.join(root, f), 'utf8');
const D = { p3: rd('docs/architecture-v2-a1-r2.md'), p1: rd('docs/architecture-v2-a1.md'), p2: rd('docs/architecture-v2-a1-target.md'), arch: rd('docs/architecture.md'), prog: rd('production/architecture-v2-progress.md'), plan: rd('outputs/cube-architecture-v2/CUBE-architecture-v2.md') };
const out = []; let bad = 0; const chk = (name, ok, detail = '') => { out.push(`${ok ? 'PASS' : 'FAIL'} ${name}${detail ? ' — ' + detail : ''}`); if (!ok) bad++; };
// 1) §5.5 의 A2 ID 33개가 §5.6.1 최소 구현 목록 문단에 모두 포함되는지
const t5 = D.p3.slice(D.p3.indexOf('### 5.5 A2 검사 목록'), D.p3.indexOf('### 5.6 A2 진입'));
const ids = [...new Set([...t5.matchAll(/\|\s*\*{0,2}A2-(\d+)\*{0,2}\s*\|/g)].map(m => +m[1]))].sort((a, b) => a - b);
chk('A2 검사 ID 1~33 모두 §5.5 에 존재', ids.length === 33 && ids[0] === 1 && ids[32] === 33, `발견 ${ids.length}개`);
const p561 = D.p3.slice(D.p3.indexOf('#### 5.6.1'), D.p3.indexOf('다음 표는 A2 이후 단계로 이관'));
const expandRange = txt => { const set = new Set(); for (const m of txt.matchAll(/A2-(\d+)(?:~(?:A2-)?(\d+))?((?:[·,]\d+)*)/g)) { const a = +m[1], b = m[2] ? +m[2] : a; for (let i = a; i <= b; i++) set.add(i); for (const x of (m[3] || '').split(/[·,]/).filter(Boolean)) set.add(+x); } return set; };
const listed = expandRange(p561.replace(/\*+/g, ''));
const missing = ids.filter(i => !listed.has(i));
chk('§5.6.1 목록이 A2-1~33 을 빠짐없이 분류', missing.length === 0, missing.length ? `누락 ${missing.join(',')}` : '');
const min = D.p3.slice(D.p3.indexOf('**A2에서 구현하는 최소 검사**'), D.p3.indexOf('#### 5.6.1'));
for (const n of [30, 31, 32, 33]) chk(`§5.6 최소 검사 문장이 A2-${n} 을 포함`, expandRange(min.replace(/\*+/g, '')).has(n));
// 2) 적용 단계 열: A2-30~33 은 'A2'
for (const n of [30, 31, 32, 33]) { const line = t5.split('\n').find(l => l.includes('**A2-' + n + '**')); chk(`A2-${n} 적용 단계=A2`, !!line && /\|\s*A2\s*\|\s*$/.test(line.trim())); }
// 3) 옛 서술 잔존 여부
const stale = [['충돌 빌드 증가 0=미발동', D.p3], ['`CollisionBuilds` 증가 0, 단면 `E=0`', D.p3], ['§5.3.2 8경우', D.p3], ['S5.noFloorReason:fail', D.p3], ['빌드 0 | C5 | **미발동', D.p3], ['A2-23~A2-26·28·29(', D.p3]];
for (const [pat, doc] of stale) chk(`옛 서술 없음: ${pat}`, !doc.includes(pat));
// 4) 문서 간 상태·정본 일치
chk('3부 상태=최종 정정 완료·한정 외부 검토 대기', D.p3.includes('A1 r2.3 최종 정정 완료, 한정 외부 검토 대기'));
chk('1부 상태 동일', D.p1.includes('A1 r2.3 최종 정정 완료, 한정 외부 검토 대기'));
chk('2부가 3부 정본(§5.3.2.2·§3.4.1·§5.6.1) 참조', ['§5.3.2.2', '§3.4.1', '§5.6.1'].every(k => D.p2.includes(k)));
chk('architecture.md 가 A2-1~33·§5.3.2.2 로 갱신', D.arch.includes('A2-1~33') && D.arch.includes('§5.3.2.2'));
chk('진행 시트가 최종 정정·한정 검토 상태', D.prog.includes('한정 외부 검토 대기') && D.prog.includes('20261217-130406-A1-r2.3-final'));
chk('계획 원본이 최종 정정 상태', D.plan.includes('한정 외부 검토 대기'));
// 5) noFloor 규칙: 정본 표들이 서로 같은 값을 말하는지(문자열 수준)
chk('§5.3.2 표가 사유 미확정=2 를 명시', D.p3.includes('`noFloor` 사유가 `mapIncomplete`·`unknown`이면 상대 상태와 무관하게 2'));
chk('§5.3.2.1 mapAbsent 쌍=바닥 비교 불가 2', D.p3.includes('양쪽 `mapAbsent`는 지도 상태 판정은 통과(유지)이나 그 열의 바닥을 증명한 적이 없어 바닥 비교는 불가 → 2'));
chk('G5 필드표 noFloorReason 행이 최종 규칙을 가리킴', D.p3.split('\n').find(l => l.startsWith('| `noFloorReason` |') && l.includes('최초') === false && l.includes('§5.3.2.2')) !== undefined);
// 6) 충돌 서술
chk('§3.4.1 최종 판정표 존재', D.p3.includes('**충돌 판정 최종표 (r2.3 최종 정정, A1-F2)**'));
chk('A2-8 이 빌드 증가 0 단독 미발동을 부정', D.p3.includes('`CollisionBuilds` 증가 0 단독으로는 미발동이 아니다'));
fs.writeFileSync(path.join(root, 'production/evidence/20261217-130406-A1-r2.3-final/out/doc-consistency.txt'), out.join('\n') + `\n\n불합격 ${bad}개`);
console.log(out.join('\n')); console.log(`불합격 ${bad}개`);
