// 충돌 수집기(P1-5)·단면 3조건(P2-1) 판정 픽스처. 입력은 계약 필드를 가진 실제 구조 객체이며 합성 값이다(실제 Unity 수집이 아님).
// 기대값은 3부 r2.3 §3.3.1·§3.4.1 의 규칙에서 손으로 정했다.
'use strict';
const fs = require('fs'), path = require('path');
const E = require('./lib/engine.js'); const H = require('./lib/hash.js');
const clone = o => JSON.parse(JSON.stringify(o));
const FA = '0,0,-1';
// 충돌 구획 산식: width 2376, 기준점 B(u=731.5, v=1762.5), covered → radius 1 → 9개
const last = Math.floor((2376 - 1) / 16), cu = Math.min(last, Math.floor(731.5 / 16)), cv = Math.min(last, Math.floor(1762.5 / 16));
const FKEYS = []; for (let x = cu - 1; x <= cu + 1; x++) for (let z = cv - 1; z <= cv + 1; z++) FKEYS.push(`${x},${z}`);
const mesh = (i) => { const v = [[0, 0, 0], [16, i, 0], [16, i, 16], [0, 0, 16]]; return { v, idx: [0, 1, 2, 0, 2, 3] }; };
const l2w = [1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1];
function colRun(mut) {
  const rows = FKEYS.map((k, i) => { const m = mesh(i); return { faceId: FA, key: k, count: 1, hasCollider: true, sharedMesh: 'ok', readable: true, vertexCount: 4, indexCount: 6, meshLocalHash: H.meshLocalHash({ vertices: m.v, indices: m.idx }), localToWorld: [...l2w] }; });
  const run = { collector: { sha: 'sha-A' }, access: { ok: true, errors: [] }, args: { underground: true, budget: 64, ms: 0 }, expected: { underground: true, faceId: FA, formulaKeys: FKEYS }, clearPost: { countAfterClear: 0 }, updateReturned: true, world: { matchesExpected: true }, counts: { chunkCount: 9, buildsDelta: 9, registryCount: 9 }, rows };
  if (mut) mut(run); return run;
}
const cases = []; const addB = (id, desc, run, repeats, exp, has = []) => cases.push({ id, group: 'CB', desc, kind: 'baseline', run, repeats, expectExit: exp, has });
const addC = (id, desc, mut, exp, has = [], opts) => cases.push({ id, group: 'CC', desc, kind: 'changed', mut, expectExit: exp, has, opts });
const reps = (n, mutLast) => Array.from({ length: n }, (_, i) => colRun(i === n - 1 && mutLast ? mutLast : null));
// 기준선 수집기 자체 검증(P0)
addB('CB0', '정상: 9구획 일치·3회 결정성', colRun(), reps(3), 0);
addB('CB1', '결정성 3회 중 1회 해시 다름', colRun(), reps(3, r => { r.rows[2].meshLocalHash = 'DEADBEEFDEADBEEF'; }), 2, ['B8.determinism:unverified']);
addB('CB2', '2회만 수집(3회 미만)', colRun(), reps(2), 2, ['B8.determinism:unverified']);
addB('CB3', '수집 인자 오류(underground=false 로 호출)', colRun(r => { r.args.underground = false; }), reps(3), 2, ['B2.args:unverified']);
addB('CB4', '접근 경로 해석 실패', colRun(r => { r.access = { ok: false, errors: ['_collisionRoot null'] }; }), reps(3), 2, ['B1.access:unverified']);
addB('CB5', 'Clear 직후 개수가 0 이 아님(깨끗한 출발 미확보)', colRun(r => { r.clearPost.countAfterClear = 4; }), reps(3), 2, ['B4.clearPost:unverified']);
addB('CB6', '갱신 호출이 반환하지 않음', colRun(r => { r.updateReturned = false; }), reps(3), 2, ['B5.updateReturned:unverified']);
addB('CB7', '기준선에서 관찰 키 8 ≠ 산식 키 9(기존 게임 결함 또는 수집기 결함, 구분 불가 → 시작 금지)', colRun(r => { r.rows.pop(); r.counts = { chunkCount: 8, buildsDelta: 8, registryCount: 8 }; }), reps(3), 2, ['B6.formula:unverified']);
addB('CB8', '기준선 개수 불일치(빌드 증가 9, 공개 개수 8)', colRun(r => { r.counts.chunkCount = 8; }), reps(3), 2, ['B6.counts:unverified']);
addB('CB9', '기준선 지연 파괴 중복(같은 키 객체 2개)', colRun(r => { r.rows[0].count = 2; }), reps(3), 2, ['B7.objects:unverified']);
addB('CB10', '기준선 MeshCollider 누락', colRun(r => { r.rows[1].hasCollider = false; }), reps(3), 2, ['B7.objects:unverified']);
addB('CB11', '기준선 sharedMesh=null', colRun(r => { r.rows[1].sharedMesh = 'null'; }), reps(3), 2, ['B7.objects:unverified']);
addB('CB12', '기준선 비정상 빈 메시', colRun(r => { r.rows[1].vertexCount = 0; r.rows[1].indexCount = 0; }), reps(3), 2, ['B7.objects:unverified']);
addB('CB13', '기준선 메시 읽기 불가', colRun(r => { r.rows[1].readable = false; }), reps(3), 2, ['B7.objects:unverified']);
// 변경 후 회귀(P1): 외부 반례 포함
addC('CC0', '정상: 기준선과 동일', null, 0);
addC('CC1', '수집기 파일 해시가 기준선과 다름', r => { r.collector.sha = 'sha-B'; }, 2, ['C1.collectorSha:unverified', 'G.*:notrun']);
addC('CC2', '접근 경로 실패(리팩토링으로 비공개 필드 이름 변경)', r => { r.access = { ok: false, errors: ['field _collisionRoot not found'] }; }, 2, ['C2.access:unverified']);
addC('CC3', '수집 인자 오류', r => { r.args.budget = 8; }, 2, ['C3.args:unverified']);
addC('CC4', '대상 월드·면 불일치', r => { r.world.matchesExpected = false; }, 2, ['C4.world:unverified']);
addC('CC5', '충돌 갱신 호출·반환 미확인(미발동)', r => { r.updateReturned = false; r.counts = { chunkCount: 0, buildsDelta: 0, registryCount: 0 }; r.rows = []; }, 2, ['C5.updateReturned:untriggered']);
addC('CC6', '메시 읽기 불가(수집기가 읽지 못함)', r => { r.rows[3].readable = false; }, 2, ['C6.readable:unverified']);
addC('CC7', '지연 파괴 혼입: 필터 뒤에도 한 키가 두 객체(그 키만 원인 미확정)', r => { r.rows[4].count = 2; r.counts = { chunkCount: 9, buildsDelta: 9, registryCount: 9 }; }, 2, ['C7.duplicateAfterFilter:unattributed']);
addC('CC7b', '지연 파괴 혼입 + 다른 키의 해시 불일치(독립 실패 보존)', r => { r.rows[4].count = 2; r.rows[2].meshLocalHash = 'DEADBEEFDEADBEEF'; }, 1, ['C7.duplicateAfterFilter:unattributed', 'G3.meshLocalHash:fail']);
addC('CC8', '외부 반례: 기대 9, 유효 8, 빌드 증가 8, 공개 개수 8, 수집기 인자·접근 정상', r => { r.rows.splice(5, 1); r.counts = { chunkCount: 8, buildsDelta: 8, registryCount: 8 }; }, 1, ['G2.missingKeys:fail', 'G1.countConsistency:pass']);
addC('CC9', '빌드 증가 9, 공개 개수 8, 키 8(만들었다가 사라짐: 원인 미확정)', r => { r.rows.splice(5, 1); r.counts = { chunkCount: 8, buildsDelta: 9, registryCount: 8 }; }, 2, ['G1.countConsistency:unattributed', 'G2.missingKeys:unattributed']);
addC('CC10', '빌드 0, 구획 0, 갱신은 반환(서 있는 구획은 항상 빌드되는 게임 규칙 위반)', r => { r.rows = []; r.counts = { chunkCount: 0, buildsDelta: 0, registryCount: 0 }; }, 1, ['G2.missingKeys:fail']);
addC('CC11', '구획 하나 MeshCollider 누락', r => { r.rows[2].hasCollider = false; }, 1, ['G3.meshCollider:fail']);
addC('CC12', '구획 하나 sharedMesh=null', r => { r.rows[2].sharedMesh = 'null'; }, 1, ['G3.sharedMesh:fail']);
addC('CC13', '구획 하나 비정상 빈 메시(정점·인덱스 0)', r => { r.rows[2].vertexCount = 0; r.rows[2].indexCount = 0; }, 1, ['G3.emptyMesh:fail']);
addC('CC14', '구획 하나 로컬 메시 해시 불일치', r => { r.rows[2].meshLocalHash = '0000000000000001'; }, 1, ['G3.meshLocalHash:fail']);
addC('CC15', '변환 행렬만 변경(로컬 해시 같음)', r => { r.rows[2].localToWorld[12] = 5; }, 1, ['G3.localToWorld:fail'], []);
addC('CC15b', '변환 행렬 변경이 허용 목록(면 회전이 의도인 단계)에 있음', r => { r.rows[2].localToWorld[12] = 5; }, 0, [], { allowL2W: true });
addC('CC16', '기준선에 없던 구획이 추가됨(수집기 정상 확인)', r => { r.rows.push({ ...clone(r.rows[0]), key: '99,99' }); r.counts = { chunkCount: 10, buildsDelta: 10, registryCount: 10 }; }, 1, ['G2.extraKeys:fail']);
addC('CC17', 'ClearCollision 사후 조건 위반(공개 개수가 0 이 아님)', r => { r.clearPost.countAfterClear = 3; }, 1, ['G0.clearPost:fail']);
addC('CC18', '복합: 필수 구획 소실 + 다른 구획 해시 불일치 + MeshCollider 누락', r => { r.rows.splice(5, 1); r.counts = { chunkCount: 8, buildsDelta: 8, registryCount: 8 }; r.rows[2].meshLocalHash = '0000000000000002'; r.rows[3].hasCollider = false; }, 1, ['G2.missingKeys:fail', 'G3.meshLocalHash:fail', 'G3.meshCollider:fail']);
addC('CC19', '수집기 무효(sha 다름)와 게임 결함(키 소실)이 함께: 수집기 신뢰 불가 → 게임 판정 미실행', r => { r.collector.sha = 'sha-B'; r.rows.splice(5, 1); r.counts = { chunkCount: 8, buildsDelta: 8, registryCount: 8 }; }, 2, ['G.*:notrun'], null);
addC('CC20', '개수 불일치 + 다른 구획 해시 불일치(독립 사실은 1 로 보존)', r => { r.rows.splice(5, 1); r.counts = { chunkCount: 8, buildsDelta: 9, registryCount: 8 }; r.rows[2].meshLocalHash = '0000000000000003'; }, 1, ['G3.meshLocalHash:fail', 'G2.missingKeys:unattributed']);
cases.push({ id: 'CC21', group: 'CC', desc: '기준선 충돌 구획 0(방어적 입력)', kind: 'changedEmptyBase', expectExit: 3, has: ['G2.keys:nosample'] });

// 단면(P2-1)
function trace(n, f) { return Array.from({ length: n }, (_, i) => f(i)); }
function cut(mut) {
  const r = { requested: 'forcedOn', env: { ticksAdvanced: 120, minTicks: 60, timeScale: 1, paused: false, tickLiveness: 'proven' }, hold: { frames: 60, reverted: false }, trigger: { valueChangedBySet: true, E: 144, caveChangedAtSet: true },
    trace: trace(40, i => ({ frame: i, caveChanged: i < 1, jobActive: i < 30, pending: Math.max(0, 140 - i * 5), sigMinus1: Math.max(0, 138 - i * 5), streamRemaining: Math.max(0, 138 - i * 5) })), deadlineFrames: 600, settledFrame: 40,
    final: { allStoredEqRecomputed: true, nearMatchesRequested: true }, preserved: { maxDiff: 0 }, restore: { ok: true } };
  if (mut) mut(r); return r;
}
const stuck = i => ({ frame: i, caveChanged: true, jobActive: false, pending: 0, sigMinus1: 0, streamRemaining: 0 });
const cutCases = []; const addK = (id, desc, mut, exp, has = []) => cutCases.push({ id, group: 'K', desc, mut, expectExit: exp, has });
addK('K0', '정상: 요청 유지·소비·보존·복원 모두 성립', null, 0, ['C1.hold:pass', 'C2b.consume:pass', 'C3.preserve:pass']);
addK('K1', 'E=0(이미 같은 상태): 미발동', r => { r.trigger.E = 0; }, 2, ['C2a.trigger:untriggered', 'C2b~C3:notrun']);
addK('K2', '요청 상태가 N프레임 안에 풀림(reverted)', r => { r.hold.reverted = true; }, 2, ['C1.hold:incomparable', 'C2~C3:notrun']);
addK('K3', '설정 쓰기가 값을 바꾸지 못함', r => { r.trigger.valueChangedBySet = false; }, 2, ['C1.hold:untriggered']);
addK('K4', '외부 반례: E≥1·caveChangedAtSet=true·요청 유지 성공, Stream 이 소비하지 않음(caveChanged 지속), Tick 진행 입증됨', r => { r.settledFrame = null; r.trace = trace(600, stuck); }, 1, ['C2b.consume:fail']);
addK('K4b', '같은 증상이나 Tick·소비 경로 실행이 입증되지 않음', r => { r.settledFrame = null; r.trace = trace(600, stuck); r.env.tickLiveness = 'notProven'; }, 2, ['C2b.consume:incomparable']);
addK('K5', '소비는 됐고(caveChanged=false) 재빌드가 진행 중인데 시간 초과', r => { r.settledFrame = null; r.trace = trace(600, i => ({ frame: i, caveChanged: false, jobActive: true, pending: 144 - Math.floor(i / 5), sigMinus1: 144 - Math.floor(i / 5), streamRemaining: 144 - Math.floor(i / 5) })); }, 2, ['C2b.consume:incomparable']);
addK('K6', '소비 뒤 재빌드 정체(남은 작업 불변, Tick 입증됨)', r => { r.settledFrame = null; r.trace = trace(600, i => ({ frame: i, caveChanged: false, jobActive: false, pending: 30, sigMinus1: 30, streamRemaining: 30 })); }, 1, ['C2b.consume:fail']);
addK('K6b', '재빌드 정체이나 Tick 미입증', r => { r.settledFrame = null; r.env.tickLiveness = 'notProven'; r.trace = trace(600, i => ({ frame: i, caveChanged: false, jobActive: false, pending: 30, sigMinus1: 30, streamRemaining: 30 })); }, 2, ['C2b.consume:incomparable']);
addK('K7', '관찰 환경 비정상: Tick 이 진행되지 않음', r => { r.env.ticksAdvanced = 0; }, 2, ['O2.environment:incomparable', 'C1~C3:notrun']);
addK('K7b', '관찰 환경 비정상: timeScale=0', r => { r.env.timeScale = 0; }, 2, ['O2.environment:incomparable']);
addK('K8', '수집기가 설정 직후 E 를 기록하지 못함(notCollected)', r => { r.trigger.E = { status: 'notCollected' }; }, 2, ['O1.collector:unverified']);
addK('K9', '설정 직후 caveChanged=false 인데 E≥1(관찰 시점 오류=수집기 결함)', r => { r.trigger.caveChangedAtSet = false; }, 2, ['C2a.trigger:unverified']);
addK('K10', '안정화 후 near 가 요청 상태와 다름(다른 상태 소비)', r => { r.final.nearMatchesRequested = false; }, 1, ['C2b.consume:fail']);
addK('K11', '안정화 후 저장 서명 ≠ 재계산 서명', r => { r.final.allStoredEqRecomputed = false; }, 1, ['C2b.consume:fail']);
addK('K12', '표본 보존 위반(최대 차 > 0)', r => { r.preserved.maxDiff = 0.5; }, 1, ['C3.preserve:fail']);
addK('K13', '표본 보존 값 미수집', r => { r.preserved.maxDiff = null; }, 2, ['C3.preserve:unverified']);
addK('K14', '모두 정상이나 요청 상태 복원 실패(세션 오염)', r => { r.restore.ok = false; }, 2, ['R.restore:incomparable']);
addK('K15', '소비 누락(1) + 복원 실패(2): 우선순위 1', r => { r.settledFrame = null; r.trace = trace(600, stuck); r.restore.ok = false; }, 1, ['C2b.consume:fail', 'R.restore:incomparable']);
addK('K16', '안정화가 상한을 넘겨 도달(settledFrame>deadline) + 진행 중', r => { r.settledFrame = 700; r.deadlineFrames = 600; r.trace = trace(600, i => ({ frame: i, caveChanged: false, jobActive: true, pending: 200 - Math.floor(i / 4), sigMinus1: 200 - Math.floor(i / 4), streamRemaining: 200 - Math.floor(i / 4) })); }, 2, ['C2b.consume:incomparable']);

// ---- 실행 ----
const results = [];
const baseRun = colRun();
for (const c of cases) {
  let r;
  if (c.kind === 'baseline') r = E.judgeCollisionBaseline(c.run, c.repeats);
  else if (c.kind === 'changed') { const chg = colRun(c.mut); r = E.judgeCollisionChanged(baseRun, chg, c.opts || {}); }
  else r = E.judgeCollisionChanged({ ...baseRun, rows: [] }, colRun());
  const have = new Set(r.checks.map(x => `${x.id}:${x.status}`));
  const miss = c.has.filter(h => !have.has(h));
  results.push({ id: c.id, group: c.group, desc: c.desc, expect: c.expectExit, got: r.exit, ok: r.exit === c.expectExit && !miss.length, missingHas: miss, checks: r.checks.filter(x => x.status !== 'pass').map(x => `${x.id}:${x.status}${x.n != null ? '(' + x.n + ')' : ''}`) });
}
for (const c of cutCases) {
  const run = cut(c.mut); const r = E.judgeCutaway(run);
  const have = new Set(r.checks.map(x => `${x.id}:${x.status}`)); const miss = c.has.filter(h => !have.has(h));
  results.push({ id: c.id, group: c.group, desc: c.desc, expect: c.expectExit, got: r.exit, ok: r.exit === c.expectExit && !miss.length, missingHas: miss, checks: r.checks.filter(x => x.status !== 'pass').map(x => `${x.id}:${x.status}`) });
}
module.exports = { results, colRun, FKEYS, FA, cut };
if (require.main === module) {
  const outRoot = process.argv[2]; const bad = results.filter(r => !r.ok);
  fs.writeFileSync(path.join(outRoot, 'out', 'cases-physical.json'), JSON.stringify(results, null, 1));
  fs.writeFileSync(path.join(outRoot, 'fixtures', 'collision-cutaway-fixtures.json'), JSON.stringify({ note: '합성 입력. 실제 Unity 수집이 아님.', formulaKeys: FKEYS, collisionBaseRun: baseRun, collisionCases: cases.map(c => ({ id: c.id, desc: c.desc, kind: c.kind, expectExit: c.expectExit, mustHave: c.has, mutation: c.mut ? c.mut.toString() : null, opts: c.opts || null })), cutawayBaseRun: cut(null), cutawayCases: cutCases.map(c => ({ id: c.id, desc: c.desc, expectExit: c.expectExit, mustHave: c.has, mutation: c.mut ? c.mut.toString() : null })) }, null, 1));
  console.log(`충돌·단면 케이스 ${results.length}개, 기대 불일치 ${bad.length}개`);
  for (const r of bad) console.log(`❌ ${r.id} ${r.desc}: 기대 ${r.expect} 실제 ${r.got} 누락[${r.missingHas}] checks=${r.checks.join(' ')}`);
  process.exit(bad.length ? 1 : 0);
}
