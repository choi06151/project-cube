// 판정 어휘·종료 코드 집계(정본 3부 §5.3, §5.3.1 S8). 기존 verify.ps1 의 우선순위(1 > 3 > 2 > 0)와 같은 규칙이며 별도 코드다.
// 게임 런타임은 이 파일에 의존하지 않는다(tools/ 아래 하네스).
'use strict';

/** 판정 → 종료 코드. 'notrun'(선행 조건 실패로 실행할 수 없음)은 코드가 없고 집계에서 빠진다. */
const CODE = {
  pass: 0, fail: 1, nosample: 3,
  incomparable: 2, unverified: 2, untriggered: 2, unattributed: 2,
};
const RANK = { 1: 4, 3: 3, 2: 2, 0: 1 };

function codeOf(status) {
  if (status === 'notrun') return null;
  if (!Object.prototype.hasOwnProperty.call(CODE, status)) throw new Error(`알 수 없는 판정: ${status}`);
  return CODE[status];
}

/** null/undefined(미실행)는 무시하고 1 > 3 > 2 > 0 으로 합친다. 비어 있으면 0(호출자가 finish 로 빈 경우를 막는다). */
function aggregate(codes) {
  let best = 0;
  for (const c of codes) {
    if (c === null || c === undefined) continue;
    if (!(c in RANK)) throw new Error(`알 수 없는 종료 코드: ${c}`);
    if (RANK[c] > RANK[best]) best = c;
  }
  return best;
}

function check(id, status, reason = '', n = null) {
  codeOf(status); // 어휘 검증
  return { id, status, reason, n };
}

/** 검사 목록 → 결과. 실행된 검사가 하나도 없으면 통과가 아니라 2(미검증)다. */
function finish(checks) {
  const executed = checks.filter((c) => codeOf(c.status) !== null);
  const notRun = checks.filter((c) => c.status === 'notrun');
  const exit = executed.length === 0 ? 2 : aggregate(executed.map((c) => codeOf(c.status)));
  return {
    checks, exit, executed: executed.length, notRun,
    failedIds: checks.filter((c) => c.status === 'fail').map((c) => c.id),
    note: executed.length === 0 ? '실행된 검사가 없어 통과로 보고하지 않는다' : '',
  };
}

/** "ID:status" 형식 질의(픽스처의 mustHave 와 같은 표기). */
function has(result, spec) {
  const i = spec.lastIndexOf(':');
  const id = spec.slice(0, i), status = spec.slice(i + 1);
  return result.checks.some((c) => c.id === id && c.status === status);
}

/** 서로 다른 도구의 종료 코드를 합친다. 각 도구의 코드는 그대로 두고 combined 만 우선순위로 정한다. */
function combineTools(codes) {
  return { ...codes, combined: aggregate(Object.values(codes)) };
}

function summarize(checks) {
  const s = { total: checks.length, pass: 0, fail: 0, nosample: 0, other2: 0, notrun: 0 };
  for (const c of checks) {
    if (c.status === 'pass') s.pass++;
    else if (c.status === 'fail') s.fail++;
    else if (c.status === 'nosample') s.nosample++;
    else if (c.status === 'notrun') s.notrun++;
    else s.other2++;
  }
  return s;
}


/**
 * 스위트(검사 묶음) 결과를 합친다. 내부 판정기(finish)와 같은 규칙이다: 실행된 검사가 하나도 없는 스위트(전부 미실행)는 집계에서 빼고,
 * 실행된 스위트가 하나도 없으면 통과가 아니라 2 다. 우선순위 1 > 3 > 2 > 0.
 */
function combineSuites(results) {
  const list = Array.isArray(results) ? results : [];
  const ran = list.filter((r) => r && typeof r.exit === 'number' && r.executed > 0);
  const notRun = list.filter((r) => !(r && typeof r.exit === 'number' && r.executed > 0));
  const exit = ran.length === 0 ? 2 : aggregate(ran.map((r) => r.exit));
  return { exit, executed: ran.length, notRun, note: ran.length === 0 ? '실행된 스위트가 없어 통과로 보고하지 않는다' : '' };
}

/**
 * 판정 함수의 최후 방어선: 예상하지 못한 입력 구조에서 예외가 나도 엔진이 중단되지 않고 구조화된 미검증(2)을 돌려준다.
 * 이 경로는 보고서에 `<이름>.internalError` 로 드러나며, 테스트는 정상 경로가 이 방어선에 기대지 않음을 확인한다.
 */
function guarded(name, fn) {
  return function guardedJudge(...args) {
    try { return fn.apply(this, args); } catch (e) {
      return finish([check(`${name}.internalError`, 'unverified', `판정기 내부 예외(입력 구조를 처리하지 못함): ${e && e.message}`)]);
    }
  };
}

module.exports = { CODE, codeOf, aggregate, check, finish, has, combineTools, summarize, combineSuites, guarded };
