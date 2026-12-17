// 외부 독립 검토가 제시한 반례 재현(수정 전/후 공용). 사용: node repro-r3.js <collision.js 가 있는 lib 폴더(절대경로)>
// 기대값은 정본 §3.4.1·HO-14 에서 정했다(구현 결과에 맞춘 값이 아니다).
'use strict';
const path = require('node:path');
const crypto = require('node:crypto');
const LIB = path.resolve(process.argv[2]);
const Col = require(path.join(LIB, 'collision.js'));
const A2 = path.resolve(LIB, '..');
const P = require(path.join(A2, 'test/helpers/physical.js'));
const colRun = P.colRun;
const low = (v, only) => (x) => x.rows.forEach((r, i) => { if (!only || only.includes(i)) r.low = v; });
const dupRows = (i) => (x) => x.rows.push(JSON.parse(JSON.stringify(x.rows[i])));
const sha = (s) => crypto.createHash('sha256').update(s).digest('hex');
const rows = [];
const add = (name, exp, r, extra) => { rows.push({ name, exp, act: r.exit, ok: r.exit === exp, extra: extra ? extra(r) : '' }); };
const st = (r, ids) => ids.map((id) => `${id}=${(r.checks.find((c) => c.id === id) || { status: '-' }).status}`).join(' ');
const reps3 = (f) => [0, 1, 2].map((k) => colRun(f ? f(k) : null));
// P1-1
add('P1-1 지하 low=0', 0, Col.judgeCollisionBaseline(colRun(low(0)), reps3(() => low(0))));
add('P1-1 지하 low=16', 0, Col.judgeCollisionBaseline(colRun(low(16)), reps3(() => low(16))));
add('P1-1 지하 low=1 (P0)', 2, Col.judgeCollisionBaseline(colRun(low(1)), reps3(() => low(1))));
add('P1-1 지하 low=1 (P1 기준선)', 2, Col.judgeCollisionChanged(colRun(low(1)), colRun(low(1))));
add('P1-1 같은 실행 일부 구획만 low=16 (P0)', 2, Col.judgeCollisionBaseline(colRun(low(16, [0, 3])), reps3()));
add('P1-1 같은 실행 일부 구획만 low=16 (P1 기준선)', 2, Col.judgeCollisionChanged(colRun(low(16, [0, 3])), colRun(low(16, [0, 3]))));
add('P1-1 변경 후 low 0→16 (정상 정수 회귀)', 1, Col.judgeCollisionChanged(colRun(), colRun(low(16))));
// P1-2
const o2 = { repeats: [colRun(), colRun(dupRows(4))] };
add('P1-2 최초 기록 동일 키 중복 행', 2, Col.judgeCollisionChanged(colRun(), colRun(dupRows(4))));
add('P1-2 반복 기록 count=2', 2, Col.judgeCollisionChanged(colRun(), colRun(), { repeats: [colRun((x) => { x.rows[4].count = 2; })] }));
add('P1-2 반복 기록 동일 키 행 2개(각각 count=1)', 2, Col.judgeCollisionChanged(colRun(), colRun(), o2), (r) => st(r, ['C7.duplicateAfterFilter']));
// P1-3
const mism = (x) => { x.rows.pop(); x.counts = { chunkCount: 8, buildsDelta: 9, registryCount: 8 }; };
add('P1-3 기준선 9·관찰 8·공개 8·사전 8·빌드 9 + 반복 다른 키 중복', 2, Col.judgeCollisionChanged(colRun(), colRun(mism), o2), (r) => st(r, ['C7.duplicateAfterFilter', 'G1.countConsistency', 'G2.missingKeys', 'G3.meshLocalHash']));
const o3 = { repeats: [colRun(), colRun((x) => { x.rows[4].count = 2; })] };
add('P1-3 (외부 반례 그대로) 반복 기록 count=2 중복 + 관찰 8·빌드 9', 2, Col.judgeCollisionChanged(colRun(), colRun(mism), o3), (r) => st(r, ['C7.duplicateAfterFilter', 'G1.countConsistency', 'G2.missingKeys', 'G3.meshLocalHash']));
// P2-1
add('P2-1 SHA A/A/A', 0, Col.judgeCollisionBaseline(colRun(), reps3()));
add('P2-1 SHA A/B/A', 2, Col.judgeCollisionBaseline(colRun(), [colRun(), colRun((x) => { x.collector = { sha: sha('B') }; }), colRun()]), (r) => st(r, ['B8.collectorSha', 'B8.determinism']));
add('P2-1 SHA 형식 오류 sha-A 모두 동일', 2, Col.judgeCollisionBaseline(colRun((x) => { x.collector = { sha: 'sha-A' }; }), reps3(() => (x) => { x.collector = { sha: 'sha-A' }; })));
let okN = 0;
for (const r of rows) { if (r.ok) okN++; console.log(`${r.ok ? 'OK  ' : 'DIFF'} 기대=${r.exp} 실제=${r.act} | ${r.name}${r.extra ? ' | ' + r.extra : ''}`); }
console.log(`일치 ${okN}/${rows.length}`);
