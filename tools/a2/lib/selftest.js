// A2 자체 테스트 실행 판정(P1-6): 필수 테스트가 skip·todo·cancelled 이거나 실행되지 않았는데 통과로 처리되는 경로를 막는다.
// 순서(기존 Judge-TestResult.ps1 과 같은 의미): 실패·취소·종료 코드 → 수치 일치 → total=0 → 필수 목록 → 필수 하한(통과 수) → 미실행(skipped·todo) → 통과.
// 개별 검사의 "미실행(notrun) 제외" 규칙과는 별개다: 이 파일은 필수 테스트의 실행 보장만 다룬다.
'use strict';
const fs = require('node:fs');
const path = require('node:path');
const cp = require('node:child_process');
const V = require('./verdict.js');

const KEYS = ['tests', 'suites', 'pass', 'fail', 'cancelled', 'skipped', 'todo'];
const NUM = '0123456789';

/** node --test 요약("ℹ tests 93" 형식 줄)을 읽는다. 필수 키가 하나라도 없으면 null(형식이 바뀐 것을 통과로 읽지 않는다). */
function parseSummary(stdout) {
  const found = {};
  for (const line of String(stdout || '').split('\n')) {
    const t = line.trim();
    if (!t.startsWith('ℹ ')) continue;
    const [k, v] = t.slice(2).split(' ');
    if (KEYS.includes(k) && v !== undefined && v.length > 0 && [...v].every((c) => NUM.includes(c))) found[k] = Number(v);
  }
  return ['tests', 'pass', 'fail', 'cancelled', 'skipped', 'todo'].every((k) => typeof found[k] === 'number') ? found : null;
}

/**
 * 테스트 파일 하나의 실행 결과 → {status, reason, n}. min = 필수 최소 통과 수(없으면 필수 목록 밖 파일).
 * n 은 실제 통과 수다(전체 테스트 수가 아니다).
 */
function evaluateTestFile(res, min) {
  const r = res || {};
  const s = parseSummary(r.stdout);
  if (!s) return { status: r.status === 0 ? 'unverified' : 'fail', reason: r.status === 0 ? '테스트 요약을 해석할 수 없음(실행 여부 확인 불가)' : `테스트 요약을 해석할 수 없고 종료 코드 ${r.status}`, n: 0 };
  if (s.fail > 0 || s.cancelled > 0 || r.status !== 0) return { status: 'fail', reason: `실패 ${s.fail}건, 취소 ${s.cancelled}건, 종료 코드 ${r.status}`, n: s.pass };
  if (s.pass > s.tests) return { status: 'unverified', reason: `수치 불일치: pass ${s.pass} > tests ${s.tests}`, n: s.pass };
  if (s.tests === 0) return { status: 'nosample', reason: '테스트 0개', n: 0 };
  if (!(typeof min === 'number' && min >= 0)) return { status: 'unverified', reason: '필수 목록(rules/required-tests.json)에 없는 테스트 파일', n: s.pass };
  if (s.pass < min) return { status: 'fail', reason: `통과 ${s.pass}개 < 필수 최소 ${min}개(총 ${s.tests}, skipped ${s.skipped}, todo ${s.todo}; 검사를 지우거나 건너뛰어 통과시킬 수 없다)`, n: s.pass };
  if (s.skipped > 0 || s.todo > 0) return { status: 'unverified', reason: `일부 미실행: skipped ${s.skipped}, todo ${s.todo}(통과 ${s.pass}/${s.tests}). 필수 테스트는 모두 실행되어야 한다`, n: s.pass };
  return { status: 'pass', reason: '', n: s.pass };
}

/** 폴더의 *.test.js 를 모두 실행해 필수 목록과 대조한다. 반환: V.finish 결과 + counts. */
function runSelftest({ dir, requiredPath, cwd }) {
  const req = JSON.parse(fs.readFileSync(requiredPath, 'utf8'));
  const required = req && typeof req.files === 'object' && req.files ? req.files : {};
  const files = fs.readdirSync(dir).filter((f) => f.endsWith('.test.js')).sort();
  const env = { ...process.env };
  delete env.NODE_TEST_CONTEXT;   // 중첩 실행에서 자식이 요약을 내지 않는 것을 막는다
  const checks = [];
  const counts = { total: 0, pass: 0, fail: 0, skipped: 0 };
  for (const f of files) {
    const r = cp.spawnSync(process.execPath, ['--test', path.join(dir, f)], { encoding: 'utf8', cwd: cwd || dir, env, timeout: 600000 });
    const res = r.error || r.signal ? { status: r.status === 0 ? 1 : r.status, stdout: r.stdout } : { status: r.status, stdout: r.stdout };
    const ev = evaluateTestFile(res, required[f]);
    const s = parseSummary(r.stdout);
    if (s) { counts.total += s.tests; counts.pass += s.pass; counts.fail += s.fail; counts.skipped += s.skipped + s.todo; }
    checks.push(V.check(`selftest.${f}`, ev.status, ev.reason, ev.n));
  }
  const missing = Object.keys(required).filter((f) => !files.includes(f));
  if (missing.length) checks.push(V.check('selftest.missingFiles', 'fail', `필수 테스트 파일 없음: ${missing.join(', ')}`, missing.length));
  return { ...V.finish(checks), counts };
}

module.exports = { parseSummary, evaluateTestFile, runSelftest };
