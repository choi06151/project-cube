// A2 검증 하네스 CLI. 사용: node run.js <suite>[,<suite>…] [--stage A2] [--out <폴더>] [--skip-dotnet]
// suite: selftest | arch | t0 | hash | all.  종료 코드: 0 통과, 1 실패, 2 비교 불가·미검증·미발동, 3 표본 없음(우선순위 1>3>2>0).
// 미실행(notrun) 스위트는 종료 코드 집계에서 빼고 따로 보고한다. 아무 스위트도 실행하지 못하면 2 다(통과 아님).
'use strict';
const fs = require('node:fs');
const path = require('node:path');
const V = require('./lib/verdict.js');
const A = require('./lib/arch.js');
const C = require('./lib/convert.js');
const S = require('./lib/schema.js');
const Sel = require('./lib/selftest.js');

const ROOT = path.resolve(__dirname, '../..');
const args = process.argv.slice(2);
const opt = (name, def) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : def; };
const stage = opt('--stage', 'A2');
const outDir = opt('--out', null);
const wanted = (args.find((a) => !a.startsWith('--') && args[args.indexOf(a) - 1] !== '--stage' && args[args.indexOf(a) - 1] !== '--out') || 'all').split(',');

function selftest() {
  return Sel.runSelftest({ dir: path.join(__dirname, 'test'), requiredPath: path.join(__dirname, 'rules/required-tests.json'), cwd: __dirname });
}
function arch() {
  const rules = JSON.parse(fs.readFileSync(path.join(__dirname, 'rules/architecture-rules.json'), 'utf8'));
  return A.checkArchitecture({ root: ROOT, rules, stage });
}
function t0() {
  const checks = [];
  const files = C.t0Files(ROOT);
  let bad = 0;
  for (const f of files) {
    const obs = C.convertT0File(f.path);
    const v = S.validateObservation(obs, { chunkSpec: 'T0' });
    if (!v.ok) { bad++; checks.push(V.check(`t0.schema.${path.basename(f.path)}`, 'unverified', JSON.stringify(v.defects).slice(0, 200))); }
  }
  checks.push(V.check('t0.schema', bad ? 'unverified' : 'pass', `${files.length}개 중 ${bad}개 스키마 위반`, files.length));
  const h = C.verifySourceHashes(path.join(ROOT, 'production/evidence/20261217-104014-T0-r2.1/raw-ref/r2-source-hashes.txt'), ROOT);
  checks.push(V.check('t0.sourceHashes', h.bad.length ? 'incomparable' : h.total ? 'pass' : 'nosample', h.bad.map((b) => `${b.file}:${b.reason}`).join(', '), h.total));
  return V.finish(checks);
}
function hash() {
  // 필수 교차 검증을 사용자가 건너뛴 것이다(선행 조건 실패가 아니다). 통과로 세지 않는다: 미검증 2. 재검증: 플래그 없이 다시 실행
  if (args.includes('--skip-dotnet')) return V.finish([V.check('hash.crossLanguage', 'unverified', '--skip-dotnet 지정: 필수 해시 교차 검증을 건너뜀')]);
  const r = require('./crosscheck/run.js').run();
  return V.finish([V.check('hash.crossLanguage', r.state === 'pass' ? 'pass' : r.state === 'fail' ? 'fail' : r.state === 'notrun' ? 'unverified' : 'unverified', r.reason || r.bad.join(', '), r.rows)]);
}


// ---- 자체 점검용 합성 스위트(fx-*): 실제 판정 코드를 의도적 결함 픽스처에 돌려 종료 코드 전달을 확인한다(격리: 게임 파일을 건드리지 않는다) ----
function fxBase() { const H = require('./test/helpers/cases.js'); return H; }
function fx(kind) {
  const X = require('./lib/compare.js'); const T = fxBase();
  const one = (mut) => { const o = T.clone(T.REFS.B0); o.samples = o.samples.filter((r) => r.id === 'c0_0'); if (mut) T.apply(o, mut); return o; };
  const cmp = (b, c) => X.compareObservations(b, c, { spec: 'samples' });
  switch (kind) {
    case 'pass': return cmp(one(), one());
    case 'fail': return cmp(one(), one([{ op: 'setField', id: 'c0_0', name: 'coords.display', value: ['NaN', 0, 0] }]));
    case 'incomparable': return X.compareObservations(T.REFS.A, T.REFS.B0, { spec: 'samples' });
    case 'unverified': return cmp(one(), one([{ op: 'delField', id: 'c0_0', name: 'logic.h' }]));
    case 'nosample': return cmp(one([{ op: 'dropAll' }]), one());
    case 'notrun': return V.finish([V.check('fx.notrun', 'notrun', '실행하지 않은 검사만 있음')]);
    default: return V.finish([V.check('fx.unknown', 'unverified', kind)]);
  }
}
const SUITES = { selftest, arch, t0, hash };
const FX = ['pass', 'fail', 'incomparable', 'unverified', 'nosample', 'notrun'];
for (const k of FX) SUITES[`fx-${k}`] = () => fx(k);
const names = wanted.includes('all') ? ['selftest', 'arch', 't0', 'hash'] : wanted;
const results = {};
for (const n of names) {
  if (!SUITES[n]) { results[n] = V.finish([V.check(`suite.${n}`, 'unverified', '알 수 없는 스위트')]); continue; }
  try { results[n] = SUITES[n](); } catch (e) { results[n] = V.finish([V.check(`suite.${n}`, 'unverified', `예외: ${e.message}`)]); }
}
// 스위트 합산은 내부 판정기(V.finish)와 같은 규칙이다: 실행된 검사가 없는 스위트(전부 미실행)는 집계에서 빼고, 실행된 스위트가 하나도 없으면 2(P2-1)
const combined = V.combineSuites(Object.values(results));
const exit = combined.exit;
const summary = {
  stage, exit, notRunSuites: Object.entries(results).filter(([, r]) => !(r.executed > 0)).map(([k]) => k),
  suites: Object.fromEntries(Object.entries(results).map(([k, r]) => [k, { exit: r.exit, executed: r.executed, summary: V.summarize(r.checks), failedIds: r.failedIds }])),
  counts: results.selftest && results.selftest.counts,
};
for (const [k, r] of Object.entries(results)) {
  console.log(`[${k}] exit=${r.exit} ${r.executed > 0 ? '' : '(미실행: 집계 제외) '}${JSON.stringify(V.summarize(r.checks))}`);
  for (const c of r.checks) if (c.status !== 'pass') console.log(`    ${c.id}: ${c.status}${c.n != null ? `(${c.n})` : ''} ${c.reason || ''}`);
}
console.log(`A2 합산 종료 코드 ${exit} (0 통과, 1 실패, 2 비교 불가·미검증·미발동, 3 표본 없음)`);
if (outDir) { fs.mkdirSync(outDir, { recursive: true }); fs.writeFileSync(path.join(outDir, 'a2-summary.json'), JSON.stringify({ summary, results }, null, 2)); }
process.exit(exit);
