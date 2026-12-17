// A1-F2: 충돌 "빌드 증가 0" 판정 통일 검증. 기대값은 3부 §3.4.1 최종 판정표(F2)에서 손으로 정했다.
// P0(기준선 수집기 자체 검증)과 P1(변경 후 회귀)을 구분해 실행한다. 사용: node collision-final.js <새 증거 폴더>
'use strict';
const fs = require('fs'), path = require('path');
const E = require('./lib/engine.js'); const P = require('./run-cases-physical.js');
const { colRun } = P; const outRoot = process.argv[2];
const base = colRun(); const reps = () => Array.from({ length: 3 }, () => colRun());
const none = { chunkCount: 0, buildsDelta: 0, registryCount: 0 };
const rows = [];
const p1 = (id, desc, mut, exp, has = [], hasNot = [], baseOverride) => {
  const r = E.judgeCollisionChanged(baseOverride || base, colRun(mut));
  const have = new Set(r.checks.map(x => `${x.id}:${x.status}`));
  rows.push({ id, phase: 'P1', desc, expect: exp, got: r.exit, ok: r.exit === exp && has.every(h => have.has(h)) && hasNot.every(h => !have.has(h)), checks: r.checks.filter(x => x.status !== 'pass').map(x => `${x.id}:${x.status}`) });
};
const p0 = (id, desc, mut, exp, has = []) => {
  const r = E.judgeCollisionBaseline(colRun(mut), reps());
  const have = new Set(r.checks.map(x => `${x.id}:${x.status}`));
  rows.push({ id, phase: 'P0', desc, expect: exp, got: r.exit, ok: r.exit === exp && has.every(h => have.has(h)), checks: r.checks.filter(x => x.status !== 'pass').map(x => `${x.id}:${x.status}`) });
};
// ----- 3부 §3.4.1 최종 판정표 8행 (P1) -----
p1('F2-1a', '수집기 접근 오류', r => { r.access = { ok: false, errors: ['x'] }; }, 2, ['C2.access:unverified', 'G.*:notrun']);
p1('F2-1b', '수집 인자 오류', r => { r.args.budget = 8; }, 2, ['C3.args:unverified', 'G.*:notrun']);
p1('F2-1c', '대상 월드 오류', r => { r.world.matchesExpected = false; }, 2, ['C4.world:unverified', 'G.*:notrun']);
p1('F2-2a', 'UpdateCollision 호출·반환 미확인(빌드 증가 0·구획 0)', r => { r.updateReturned = false; r.counts = { ...none }; r.rows = []; }, 2, ['C5.updateReturned:untriggered', 'G.*:notrun'], ['G2.missingKeys:fail']);
p1('F2-2b', 'UpdateCollision 반환 미확인이나 빌드 증가는 9(관찰값이 있어도 반환 미확인은 미발동)', r => { r.updateReturned = false; }, 2, ['C5.updateReturned:untriggered', 'G.*:notrun']);
p1('F2-3', '정상 인자·정상 반환·빌드 0·구획 0', r => { r.rows = []; r.counts = { ...none }; }, 1, ['G2.missingKeys:fail'], ['C5.updateReturned:untriggered']);
p1('F2-4', '기대 9·실제 8·빌드 증가 8·공개 및 내부 개수 8', r => { r.rows.splice(5, 1); r.counts = { chunkCount: 8, buildsDelta: 8, registryCount: 8 }; }, 1, ['G2.missingKeys:fail', 'G1.countConsistency:pass']);
p1('F2-5', '빌드 증가 9·공개 개수 8·관찰 키 8(원인 미확정)', r => { r.rows.splice(5, 1); r.counts = { chunkCount: 8, buildsDelta: 9, registryCount: 8 }; }, 2, ['G1.countConsistency:unattributed', 'G2.missingKeys:unattributed'], ['G2.missingKeys:fail']);
p1('F2-6a', '정상 수집 후 필수 충돌 메시 소실(MeshCollider 누락)', r => { r.rows[1].hasCollider = false; }, 1, ['G3.meshCollider:fail']);
p1('F2-6b', '정상 수집 후 필수 충돌 메시 소실(sharedMesh=null)', r => { r.rows[1].sharedMesh = 'null'; }, 1, ['G3.sharedMesh:fail']);
p1('F2-7a', '정상 수집 후 메시 해시 변경', r => { r.rows[2].meshLocalHash = 'DEADBEEFDEADBEEF'; }, 1, ['G3.meshLocalHash:fail']);
p1('F2-7b', '정상 수집 후 물리 배치(localToWorld)만 변경', r => { r.rows[2].localToWorld = r.rows[2].localToWorld.slice(); r.rows[2].localToWorld[12] = 5; }, 1, ['G3.localToWorld:fail']);
p1('F2-8', '기준선 표본 자체가 0인 방어적 입력', null, 3, ['G2.keys:nosample'], [], { ...base, rows: [] });
// ----- 추가 경계: 빌드 증가 0 만으로 미발동 처리하지 않는다 -----
p1('F2-9a', '빌드 증가 0 이나 반환 확인·공개 개수 9·관찰 9(카운터와 관찰 모순) → 원인 미확정', r => { r.counts = { chunkCount: 9, buildsDelta: 0, registryCount: 9 }; }, 2, ['G1.countConsistency:unattributed'], ['C5.updateReturned:untriggered']);
p1('F2-9b', '빌드 증가 0·키 8(반환 확인): 개수 불일치라 소실은 원인 미확정', r => { r.rows.splice(5, 1); r.counts = { chunkCount: 8, buildsDelta: 0, registryCount: 8 }; }, 2, ['G1.countConsistency:unattributed', 'G2.missingKeys:unattributed'], ['C5.updateReturned:untriggered']);
p1('F2-9c', '빌드 증가 0 이나 반환 미확인 + 필수 메시 해시도 변경: 수집기 측이 선행(게임 판정 미실행)', r => { r.updateReturned = false; r.counts = { ...none }; r.rows[2].meshLocalHash = 'DEADBEEFDEADBEEF'; }, 2, ['C5.updateReturned:untriggered', 'G.*:notrun']);
// ----- P0: 기준선 수집기 자체 검증(게임 회귀 판정이 없다) -----
p0('F2-P0a', 'P0 정상', null, 0);
p0('F2-P0b', 'P0 반환 미확인', r => { r.updateReturned = false; }, 2, ['B5.updateReturned:unverified']);
p0('F2-P0c', 'P0 빌드 증가 0·공개 개수 9(수집기 계약 불일치 → 시작 금지)', r => { r.counts = { chunkCount: 9, buildsDelta: 0, registryCount: 9 }; }, 2, ['B6.counts:unverified']);
p0('F2-P0d', 'P0 빌드 0·구획 0(기준선에서 산식 키 9개를 못 읽음 → 수집기 무효)', r => { r.rows = []; r.counts = { ...none }; }, 2, ['B6.formula:unverified']);
const bad = rows.filter(r => !r.ok);
fs.writeFileSync(path.join(outRoot, 'out', 'collision-final.json'), JSON.stringify({ total: rows.length, bad: bad.length, rows }, null, 1));
console.log(`충돌 F2 케이스 ${rows.length}개, 기대 불일치 ${bad.length}개`);
for (const r of bad) console.log(`  ❌ ${r.id} ${r.desc}: 기대 ${r.expect} 실제 ${r.got} [${r.checks.join(' ')}]`);
