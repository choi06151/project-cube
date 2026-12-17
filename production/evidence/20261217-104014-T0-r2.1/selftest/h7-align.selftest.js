// T0 r2.1 H7 분석기 자체 검증(합성 데이터 전용). 게임 런타임·게임 테스트 어셈블리와 무관하다.
// 사용: node h7-align.selftest.js <분석기 모듈 경로>   (예: ../scripts/h7-legacy-r2.js → FAIL 기대, ../scripts/h7-align.js → PASS 기대)
// 합성 데이터의 규칙(= 실측에서 확인한 규칙을 그대로 모사):
//  - 행 f 의 ev/job/pend/stable/ph 는 "프레임 f 의 Update 직후" 상태다.
//  - 행 f 의 ms(마커)·dt 는 "프레임 f-1" 의 값이다(ProfilerRecorder 표본은 프레임 끝에 생기고, unscaledDeltaTime 은 직전 프레임 길이).
//  - 아래 `lag0` 사례만 마커가 같은 행에 오는 가상 데이터(분석기가 일괄 이동하지 않음을 확인).
'use strict';
const path = require('path');
const modPath = path.resolve(process.cwd(), process.argv[2] || '../scripts/h7-align.js');
const M = require(modPath);
let pass = 0, fail = 0; const failures = [];
const eq = (a, b, eps = 1e-9) => (typeof a === 'number' && typeof b === 'number') ? Math.abs(a - b) <= eps : JSON.stringify(a) === JSON.stringify(b);
function check(name, actual, expected, eps) { if (eq(actual, expected, eps)) { pass++; } else { fail++; failures.push(`${name}: 기대 ${JSON.stringify(expected)} / 실제 ${JSON.stringify(actual)}`); } }
function test(name, fn) { try { fn(); } catch (e) { fail++; failures.push(`${name}: 예외 ${e.message}`); } }

const NAMES = ['DetailWorld.BuildChunk', 'DetailWorld.BuildChunk.Voxels', 'DetailWorld.BuildChunk.Columns', 'DetailWorld.BuildChunk.Corners', 'DetailWorld.BuildChunk.MeshBuild', 'DetailWorld.BuildChunk.Billboards', 'SlotExplorer.StreamNearbyFaces', 'SlotExplorer.UpdateCave'];
// 행 생성. gen=BuildChunk ms, mesh=MeshBuild ms, bill=Billboards ms
const R = (f, ph, o = {}) => ({ f, ph, dt: o.dt ?? 10, cn: [1, 1, 1, 1, 1, 1, 1, 1], ms: [o.gen ?? 0, 0, 0, 0, o.mesh ?? 0, o.bill ?? 0, 0.02, 0.004], job: o.job ?? '', pend: 0, blend: 1, stable: o.stable ?? 0, ev: o.ev ?? '' });
const D = rows => ({ finishReason: 'completed', params: { stableFrames: 2 }, markers: NAMES, rows });
const A = (data, opts = {}) => M.analyzeSession(data, Object.assign({ nearSet: new Set() }, opts));
const ph = (res, name) => res.phases.find(p => p.phase === name);
const LAG1 = { lags: { work: 1, dt: 1 } };

// 1. 마커가 한 프레임 늦게 도착: 적용 이벤트(프레임 11), BuildChunk 6ms(프레임 10 작업)=행 11, 3ms(프레임 11)=행 12
test('1 마커 한 프레임 늦음', () => {
  const rows = [R(10, 'm00-OFF', { ev: 'S1,1:1>-1', job: '(1, 1)' }), R(11, 'm00-OFF', { ev: 'S1,1:-1>5', gen: 6 }), R(12, 'm00-OFF', { stable: 1, gen: 3, mesh: 0.1 }), R(13, 'm00-OFF', { stable: 1 }), R(14, 'm00-OFF', { stable: 1 })];
  const p = ph(A(D(rows)), 'm00-OFF');
  check('1 키 총비용(생성9+적용0.1)', p.perKey['1,1'].totalMs, 9.1);
  check('1 미배분', p.unallocatedMs, 0);
  check('1 생성 합계', p.generationMs, 9);
  check('1 정확(단일 키 프레임만)', p.perKey['1,1'].exact, true);
});

// 2. 마커가 같은 행에 오는 가상 데이터: 추정 지연은 0이어야 하고 일괄 이동하면 안 된다
test('2 같은 프레임 마커(lag0 가상)', () => {
  const rows = [R(10, 'm00-OFF', { ev: 'S1,1:1>-1', job: '(1, 1)', gen: 6 }), R(11, 'm00-OFF', { ev: 'S1,1:-1>5', gen: 3, mesh: 0.1 }), R(12, 'm00-OFF', { stable: 1 }), R(13, 'm00-OFF', { stable: 1 }), R(14, 'm00-OFF', { stable: 1 })];
  const res = A(D(rows));
  check('2 추정 work 지연', res.lag.work, 0);
  check('2 키 총비용', ph(res, 'm00-OFF').perKey['1,1'].totalMs, 9.1);
  check('2 미배분', ph(res, 'm00-OFF').unallocatedMs, 0);
});

// 3. 한 프레임에 여러 청크 적용: 근사 배분(정확 아님), 합 보존
test('3 한 프레임 여러 청크', () => {
  const rows = [R(20, 'm00-OFF', { ev: 'S1,1:1>-1 S1,2:1>-1' }), R(21, 'm00-OFF', { ev: 'S1,1:-1>5 S1,2:-1>6' }), R(22, 'm00-OFF', { stable: 1, gen: 10, mesh: 0.2 }), R(23, 'm00-OFF', { stable: 1 }), R(24, 'm00-OFF', { stable: 1 })];
  const p = ph(A(D(rows)), 'm00-OFF');
  check('3 키1 총', p.perKey['1,1'].totalMs, 5.1); check('3 키2 총', p.perKey['1,2'].totalMs, 5.1);
  check('3 근사 표시', p.perKey['1,1'].exact, false);
  check('3 다중 키 프레임 수', p.multiKeyFrames, 1);
  check('3 미배분', p.unallocatedMs, 0); check('3 중복', p.duplicateMs, 0);
});

// 4. 한 청크가 여러 프레임에 걸쳐 생성
test('4 여러 프레임 한 청크', () => {
  const rows = [R(30, 'm00-OFF', { ev: 'S1,1:1>-1', job: '(1, 1)' }), R(31, 'm00-OFF', { job: '(1, 1)', gen: 6 }), R(32, 'm00-OFF', { ev: 'S1,1:-1>5', gen: 6 }), R(33, 'm00-OFF', { stable: 1, gen: 3, mesh: 0.1 }), R(34, 'm00-OFF', { stable: 1 }), R(35, 'm00-OFF', { stable: 1 })];
  const p = ph(A(D(rows)), 'm00-OFF');
  check('4 키 총', p.perKey['1,1'].totalMs, 15.1); check('4 정확', p.perKey['1,1'].exact, true); check('4 미배분', p.unallocatedMs, 0);
});

// 5. 마지막 적용 직후 안정: 작업 구간·마지막 적용 시간에 마지막 프레임의 길이가 들어간다(행 f 의 dt = 프레임 f-1)
test('5 마지막 적용 직후 안정', () => {
  // 프레임 길이: f40=10, f41=20 → dt(행41)=10, dt(행42)=20. 행 40 의 dt=1(이전 단계 프레임)
  const rows = [R(40, 'm00-OFF', { dt: 1, ev: 'S1,1:1>-1', job: '(1, 1)' }), R(41, 'm00-OFF', { dt: 10, ev: 'S1,1:-1>5', stable: 1, gen: 5 }), R(42, 'm00-OFF', { dt: 20, stable: 1, gen: 4, mesh: 0.1 }), R(43, 'm00-OFF', { dt: 1, stable: 1 }), R(44, 'm00-OFF', { dt: 1, stable: 1 })];
  const p = ph(A(D(rows)), 'm00-OFF');
  check('5 마지막 적용까지(f40+f41 길이)', p.lastApplyMs, 30);
  check('5 안정화까지(마지막 불안정 프레임 f40 의 길이)', p.settleMs, 10);
});

// 6. 작업 키가 없는 마커 표본은 조용히 버리지 않고 미배분으로 보고
test('6 키 없는 마커', () => {
  const rows = [R(50, 'm00-OFF', { stable: 1 }), R(51, 'm00-OFF', { stable: 1, gen: 2 }), R(52, 'm00-OFF', { stable: 1 }), R(53, 'm00-OFF', { stable: 1 })];
  const p = ph(A(D(rows), LAG1), 'm00-OFF');
  check('6 미배분', p.unallocatedMs, 2); check('6 생성 합계 보존', p.generationMs, 2);
});

// 7. 프레임 누락·중복: 인덱스 이동 금지, 행 f63 의 마커는 어느 프레임 작업인지 알 수 없어 고아로 분류
test('7 프레임 누락·중복', () => {
  const rows = [R(60, 'm00-OFF', {}), R(61, 'm00-OFF', { ev: 'S1,1:1>-1', job: '(1, 1)' }), R(63, 'm00-OFF', { gen: 7 }), R(63, 'm00-OFF', { gen: 1 }), R(64, 'm00-OFF', { stable: 1 })];
  const res = A(D(rows), LAG1);
  check('7 누락', res.frameIssues.gaps.length, 1); check('7 중복', res.frameIssues.dups.length, 1);
  check('7 고아 마커 ms(생성)', res.orphanGenMs >= 7, true);
  check('7 키 1,1 에 7ms 가 붙지 않음', (ph(res, 'm00-OFF').perKey['1,1'] || { totalMs: 0 }).totalMs, 0);
});

// 8. 전환 경계: 단계 P1 마지막 프레임(52)의 작업 마커가 P2 첫 행(53)에 온다 → P1 에 귀속, P2 는 '들어온 이월'로 별도 표시
test('8 전환 경계', () => {
  const rows = [R(50, 'm00-OFF', { ev: 'S1,1:1>-1', job: '(1, 1)' }), R(51, 'm00-OFF', { job: '(1, 1)', gen: 5 }), R(52, 'm00-OFF', { ev: 'S1,1:-1>5', stable: 1, gen: 5 }),
    R(53, 'm00-ON', { stable: 1, gen: 4, mesh: 0.1 }), R(54, 'm00-ON', { stable: 1 }), R(55, 'm00-ON', { stable: 1 })];
  const res = A(D(rows)); const p1 = ph(res, 'm00-OFF'), p2 = ph(res, 'm00-ON');
  check('8 P1 생성(5+5+4)', p1.generationMs, 14); check('8 P2 생성', p2.generationMs, 0); check('8 P2 이월 입력', p2.boundaryCarryInMs, 4.1, 1e-9);
  check('8 키 1,1', p1.perKey['1,1'].totalMs, 14.1);
});

// 9. 총비용 보존·중복 배분 검출(순수 함수)
test('9 배분 검증기', () => {
  const dup = M.validateAllocation({ a: 5, b: 5 }, 8), under = M.validateAllocation({ a: 3, b: 3 }, 8), ok = M.validateAllocation({ a: 4, b: 4 }, 8);
  check('9 중복', dup.duplicatedMs, 2); check('9 미배분(중복 사례)', dup.unallocatedMs, 0);
  check('9 미배분', under.unallocatedMs, 2); check('9 중복(미배분 사례)', under.duplicatedMs, 0); check('9 일치', ok.ok, true);
});

// 10. 지연 추정은 실제 이벤트-마커 대응에서 정한다(1행 늦음 → 1, 같은 행 → 0, 증거 없음 → 미확정)
test('10 지연 추정', () => {
  const lag1 = [R(10, 'x', { ev: 'S1,1:1>-1', job: '(1, 1)' }), R(11, 'x', { ev: 'S1,1:-1>5', gen: 5 }), R(12, 'x', { gen: 3, mesh: 0.1, stable: 1 }), R(13, 'x', { stable: 1 })];
  const lag0 = [R(10, 'x', { ev: 'S1,1:1>-1', job: '(1, 1)', gen: 5 }), R(11, 'x', { ev: 'S1,1:-1>5', gen: 3, mesh: 0.1 }), R(12, 'x', { stable: 1 }), R(13, 'x', { stable: 1 })];
  const none = [R(10, 'x', {}), R(11, 'x', {}), R(12, 'x', {})];
  check('10 lag1', M.estimateLag(D(lag1)).work, 1); check('10 lag0', M.estimateLag(D(lag0)).work, 0); check('10 증거 없음', M.estimateLag(D(none)).verified, false);
});

console.log(`selftest: module=${path.relative(process.cwd(), modPath)} pass=${pass} fail=${fail}`);
for (const f of failures) console.log('  FAIL ' + f);
process.exit(fail ? 1 : 0);
