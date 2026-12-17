// A2-8 실경로 호출 관찰 판정(합성 호출 기록의 판정만. 실제 호출 관찰 구현은 T1·T2 몫).
// 정상 발동 조건이 충족된 뒤에만 "필수 호출 없음"을 게임 결함(1)으로 본다. 발동 미확보는 미발동(2)이다.
// 금지 호출(충돌 분기가 화면 API 를 부름 등)은 발동 여부와 독립인 사실이다. 빌드 증가 0 단독으로는 어떤 판정도 내리지 않는다(정본 §3.4.1).
'use strict';
const V = require('./verdict.js');

function judgeCallObservationImpl(input) {
  const { triggerMet, observed, baselineDefect } = input !== null && typeof input === 'object' ? input : {};
  const required = Array.isArray(input && input.required) ? input.required : [];
  const forbidden = Array.isArray(input && input.forbidden) ? input.forbidden : [];
  const checks = [];
  const push = (id, st, reason, n) => checks.push(V.check(id, st, reason, n));
  if (baselineDefect) push('CALL0.baseline', 'incomparable', `기준선 자체 결함(${baselineDefect}): 비교 불가`);
  if (!Array.isArray(observed)) {
    push('CALL1.observed', 'unverified', '호출 관찰 기록 없음(빌드 증가만으로는 판정하지 않음)');
    return V.finish(checks);
  }
  const seen = new Set(observed);
  const hit = forbidden.filter((f) => seen.has(f));
  push('CALL3.forbidden', hit.length ? 'fail' : 'pass', hit.length ? `금지 호출 관찰: ${hit.join(', ')}` : '', hit.length);
  if (triggerMet !== true) { push('CALL1.triggered', 'untriggered', '정상 발동 조건 미확보'); push('CALL2.required', 'notrun', '선행 조건 실패: 발동'); return V.finish(checks); }
  push('CALL1.triggered', 'pass');
  const miss = required.filter((r) => !seen.has(r));
  push('CALL2.required', miss.length ? 'fail' : 'pass', miss.length ? `필수 호출 없음: ${miss.join(', ')}` : '', miss.length);
  return V.finish(checks);
}

const judgeCallObservation = V.guarded('judgeCallObservation', judgeCallObservationImpl);
module.exports = { judgeCallObservation };
