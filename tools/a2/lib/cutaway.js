// A2-F 단면 3조건 판정(정본 §3.3.1): O1·O2 관찰 조건 → C1 요청 유지 → C2a 발동 입력 → C2b 소비·안정화 → C3 표본 보존 → R 복원.
// 선행 조건이 어긋나면 후속은 미실행(코드 없음). 복원(R)은 앞선 결과와 무관하게 항상 실행·보고하되 선행 실패(1)를 덮지 않는다.
//
// r2(P1-5): 수집기가 기록한 관찰값은 형·범위가 맞을 때만 증거다. 형 오류·범위 밖(E=-1, hold.frames=1, 문자열 "false" 등)은
// 통과(0)도 게임 결함(1)도 아니라 수집기 결함(미검증 2)이다. 실제 tickLiveness 입증 방법은 T3 이관 상태 그대로이며
// 이 판정기는 입증이 불충분한 입력으로 PASS 도 소비 누락(1)도 내지 않는다.
'use strict';
const V = require('./verdict.js');
const { isMarker } = require('./num.js');

const TRACE_WINDOW = 30;
/** 정본 §3.3.1 수집 위치·시점: 요청 유지는 설정 직후부터 매 프레임, 최소 N=60 프레임 관찰한다. */
const HOLD_MIN_FRAMES = 60;
const TRACE_FIELDS = [['caveChanged', 'boolean'], ['jobActive', 'boolean'], ['pending', 'number'], ['sigMinus1', 'number'], ['streamRemaining', 'number']];
const isObj = (v) => v !== null && typeof v === 'object' && !Array.isArray(v);
const isBool = (v) => typeof v === 'boolean';
const isCount = (v) => typeof v === 'number' && Number.isInteger(v) && v >= 0;
const isFiniteNum = (v) => typeof v === 'number' && Number.isFinite(v);
const work = (t) => t.pending + t.sigMinus1 + t.streamRemaining + (t.jobActive ? 1 : 0);
const traceOk = (t) => isObj(t) && TRACE_FIELDS.every(([f, ty]) => typeof t[f] === ty && (ty !== 'number' || (Number.isFinite(t[f]) && t[f] >= 0)));
const TICK_LIVENESS = ['proven', 'notProven'];

function judgeCutawayImpl(run) {
  run = isObj(run) ? run : {};
  const checks = [];
  const push = (id, st, reason, n) => checks.push(V.check(id, st, reason, n));
  const tr = isObj(run.trigger) ? run.trigger : {}, env = isObj(run.env) ? run.env : {}, hold = isObj(run.hold) ? run.hold : {}, rs = isObj(run.restore) ? run.restore : {};
  const restoreStep = () => {
    if (isBool(rs.ok)) push('R.restore', rs.ok ? 'pass' : 'incomparable', rs.ok ? '' : '요청 상태 복원 실패(세션 오염: 이후 같은 세션 측정 폐기)');
    else push('R.restore', 'unverified', '복원 결과가 기록되지 않음');
    return V.finish(checks);
  };
  // O1: 수집기 관찰값. 형이 맞아야 증거다(문자열 "false"·음수 E·누락·명시 마커는 수집기 결함)
  const o1 = [];
  if (!isCount(tr.E)) o1.push(isMarker(tr.E) || tr.E === undefined ? 'trigger.E 미수집' : 'trigger.E 무효(음수·비정수·형 오류)');
  if (!isBool(tr.caveChangedAtSet)) o1.push('trigger.caveChangedAtSet');
  if (!isBool(tr.valueChangedBySet)) o1.push('trigger.valueChangedBySet');
  if (!isBool(hold.reverted)) o1.push('hold.reverted');
  if (!isCount(hold.frames)) o1.push('hold.frames');
  if (!isBool(rs.ok)) o1.push('restore.ok');
  if (o1.length) {
    push('O1.collector', 'unverified', `수집기가 필수 관찰값을 유효하게 기록하지 못함: ${o1.join(', ')}`);
    push('C1~C3', 'notrun', '선행 조건 실패: 수집기 관찰값');
    return restoreStep();
  }
  // O2: 관찰 환경. 값이 없거나 형이 틀리면 수집기 결함, 값이 비정상이면 비교 불가
  const envMalformed = !isCount(env.ticksAdvanced) || !isCount(env.minTicks) || env.minTicks < 1 || !isFiniteNum(env.timeScale) || !isBool(env.paused);
  if (envMalformed) {
    push('O2.environment', 'unverified', '관찰 환경 값(ticksAdvanced·minTicks≥1·timeScale·paused)이 기록되지 않았거나 형이 틀림');
    push('C1~C3', 'notrun', '선행 조건 실패: 관찰 환경');
    return restoreStep();
  }
  const envBad = !(env.ticksAdvanced >= env.minTicks) || !(env.timeScale > 0) || env.paused === true;
  push('O2.environment', envBad ? 'incomparable' : 'pass', envBad ? '관찰 환경 비정상(Tick 미진행·timeScale≤0·정지)' : '');
  if (envBad) { push('C1~C3', 'notrun', '선행 조건 실패: 관찰 환경'); return restoreStep(); }
  // 조건 1: 요청 유지(최소 N=60 프레임 관찰)
  if (hold.reverted === true) { push('C1.hold', 'incomparable', '요청 상태가 N프레임 안에 풀림(게임이 되돌림)'); push('C2~C3', 'notrun', '선행 조건 실패: 조건 1'); return restoreStep(); }
  if (tr.valueChangedBySet === false) { push('C1.hold', 'untriggered', '설정 쓰기가 값을 바꾸지 못함'); push('C2~C3', 'notrun', '선행 조건 실패: 조건 1'); return restoreStep(); }
  if (hold.frames < HOLD_MIN_FRAMES) { push('C1.hold', 'unverified', `요청 유지를 ${hold.frames}프레임만 관찰(최소 N=${HOLD_MIN_FRAMES}): 유지 증거 부족`); push('C2~C3', 'notrun', '선행 조건 실패: 조건 1'); return restoreStep(); }
  push('C1.hold', 'pass', '', hold.frames);
  // 조건 2a: 정상 발동 입력
  if (tr.E === 0) { push('C2a.trigger', 'untriggered', 'E=0: 서명이 달라질 변화가 없음'); push('C2b~C3', 'notrun', '선행 조건 실패: 발동 입력'); return restoreStep(); }
  if (tr.caveChangedAtSet === false) { push('C2a.trigger', 'unverified', '설정 직후 caveChanged=false(관찰 시점 오류=수집기 결함)'); push('C2b~C3', 'notrun', '선행 조건 실패: 발동 입력'); return restoreStep(); }
  push('C2a.trigger', 'pass', '', tr.E);
  // 조건 2b: 소비·안정화. 소비 누락(1)과 시간 초과(2)는 마지막 30프레임 추적과 tickLiveness 로 가른다
  let consumed = false;
  const dl = run.deadlineFrames, sf = run.settledFrame;
  // 안정화 시각은 설정 뒤 최소 한 Tick 이 지난 프레임(≥1)이어야 한다(소비는 다음 Tick 의 Stream 이 한다)
  const timeBad = !(isCount(dl) && dl >= 1) ? 'deadlineFrames 무효' : !(sf === null || (isCount(sf) && sf >= 1)) ? 'settledFrame 무효(null=미안정화, 아니면 1 이상 정수)' : '';
  if (timeBad) push('C2b.consume', 'unverified', `안정화 시각 기록 무효: ${timeBad}`);
  else if (sf !== null && sf <= dl) {
    const fin = isObj(run.final) ? run.final : {};
    if (!isBool(fin.allStoredEqRecomputed) || !isBool(fin.nearMatchesRequested)) push('C2b.consume', 'unverified', '최종 서명 관찰값(allStoredEqRecomputed·nearMatchesRequested)이 boolean 으로 기록되지 않음');
    else if (fin.allStoredEqRecomputed && fin.nearMatchesRequested) { push('C2b.consume', 'pass'); consumed = true; }
    else push('C2b.consume', 'fail', '안정화 후 서명 불일치 또는 요청이 아닌 상태 소비');
  } else {
    const tail = Array.isArray(run.trace) ? run.trace.slice(-TRACE_WINDOW) : [];
    const live = env.tickLiveness === 'proven';
    const liveNote = TICK_LIVENESS.includes(env.tickLiveness) ? '' : ' (tickLiveness 값이 열거값이 아님: 입증되지 않은 것으로 취급)';
    if (tail.length === 0) push('C2b.consume', 'incomparable', '추적 기록 없음: 관찰 기록 없음을 정체(1)로 단정하지 않는다');
    else if (tail.length < TRACE_WINDOW) push('C2b.consume', 'incomparable', `추적 ${tail.length}프레임(<${TRACE_WINDOW}): 소비 누락과 시간 초과를 가를 수 없음`);
    else if (!tail.every(traceOk)) push('C2b.consume', 'unverified', '추적 필수 필드 누락·형 오류(관찰 실패)');
    else {
      const stuck = tail.every((t) => t.caveChanged === true);
      const progress = work(tail[0]) > work(tail[tail.length - 1]);
      if (stuck && live) push('C2b.consume', 'fail', '소비 누락: Tick 진행이 입증됐는데 caveChanged 가 상한까지 유지(Stream 미소비)');
      else if (stuck) push('C2b.consume', 'incomparable', `caveChanged 유지이나 Tick·소비 경로 실행이 입증되지 않음(게임 결함과 관찰 실패를 가를 수 없음)${liveNote}`);
      else if (progress) push('C2b.consume', 'incomparable', '재빌드 진행 중 시간 초과(상한 확장 후 재측정)');
      else if (live) push('C2b.consume', 'fail', '재빌드 정체: 소비 후 남은 작업이 줄지 않음');
      else push('C2b.consume', 'incomparable', `정체이나 Tick 실행 미입증${liveNote}`);
    }
  }
  // 조건 3: 표본 보존(소비 완료가 선행). 최대 차는 유한한 0 이상 수여야 한다
  const md = isObj(run.preserved) ? run.preserved.maxDiff : undefined;
  if (!consumed) push('C3.preserve', 'notrun', '선행 조건 실패: 소비 완료 아님');
  else if (md === undefined || md === null || isMarker(md)) push('C3.preserve', 'unverified', '표본 보존 값 미수집');
  else if (!isFiniteNum(md) || md < 0) push('C3.preserve', 'unverified', '표본 보존 값 무효(비유한·음수·형 오류): 회귀로 읽지 않는다');
  else push('C3.preserve', md === 0 ? 'pass' : 'fail', '표본 최대 차', md);
  return restoreStep();
}

/** A2-22 검사 A(자연 상태)·B(강제 전환)를 따로 판정한다. B 미확보를 A 통과로 덮지 않고 자동 승인하지 않는다(정본 §3.3). 판정 값이 무효이면 미검증(2). */
function reportABImpl(input) {
  const { a, b } = isObj(input) ? input : {};
  const valid = (s) => typeof s === 'string' && (s === 'notrun' || Object.prototype.hasOwnProperty.call(V.CODE, s));
  const norm = (x, name) => (isObj(x) && valid(x.status) ? { status: x.status, reason: typeof x.reason === 'string' ? x.reason : '' } : { status: 'unverified', reason: `검사 ${name} 미확보 또는 판정 값 무효` });
  const A = norm(a, 'A'), B = norm(b, 'B');
  const out = { a: { ...A, exit: V.codeOf(A.status) }, b: { ...B, exit: V.codeOf(B.status) } };
  const ran = [out.a.exit, out.b.exit].filter((c) => c !== null);
  out.exit = ran.length === 0 ? 2 : V.aggregate(ran);   // 둘 다 미실행이면 통과가 아니라 2
  out.autoApprove = out.a.exit === 0 && out.b.exit === 0;
  return out;
}

const judgeCutaway = V.guarded('judgeCutaway', judgeCutawayImpl);
const reportAB = reportABImpl;
module.exports = { judgeCutaway, reportAB, TRACE_WINDOW, HOLD_MIN_FRAMES };
