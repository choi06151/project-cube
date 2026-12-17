// B류(정본 기대 결과는 명확하나 r2.3 참조 엔진이 아직 모르는 항목) 탐침. 엔진은 고치지 않는다(A2 이관). 사용: node b-class-probes.js <evidence 루트> <새 증거 폴더>
'use strict';
const fs = require('fs'), path = require('path');
const E = require('./lib/engine.js'); const { convertR2, rd } = require('./lib/convert-t0.js');
const [ev, outRoot] = process.argv.slice(2);
const B0 = convertR2(rd(path.join(ev, '20261217-094105-T0-r2', 'raw', 'r2b-B0-natural-on-before.json')), null, 'B0-natural-on');
const clone = o => JSON.parse(JSON.stringify(o)); const ID = 'c0_0';
const one = () => { const o = clone(B0); o.samples = o.samples.filter(r => r.id === ID); return o; };
const probes = [];
const probe = (id, desc, expect, mut, expectNote) => { const b = one(), c = one(); mut(c); const r = E.compareTable(E.SPEC.samples, b, c); probes.push({ id, desc, expect, got: r.exit, engineMatches: r.exit === expect, checks: r.checks.filter(x => x.status !== 'pass').map(x => `${x.id}:${x.status}`), expectNote }); };
const del = (c, n) => delete c.samples[0].f[n];
probe('BP1', '유일한 비교 대상의 필수 필드 누락(변경 후)', 2, c => del(c, 'coords.display'), '3부 기대: 2(자체 유효성 결함=수집기 계약 위반이라 비교 증거 없음. 가짜 3 금지)');
probe('BP2', '같은 행에 필수 필드 누락(logic.u 계열 앞 필드) + 뒤 필드 NaN', 1, c => { del(c, 'logic.h'); c.samples[0].f['coords.display'] = ['NaN', 0, 0]; }, '기대: 1(NaN 은 독립 사실). 결함을 첫 오류에서 멈추면 2 로 덮임');
probe('BP3', 'NaN 단독', 1, c => { c.samples[0].f['coords.display'] = ['NaN', 0, 0]; }, '기대: 1');
probe('BP4', '필드 누락 + NaN, NaN 이 앞 필드', 1, c => { c.samples[0].f['logic.u'] = 'NaN'; del(c, 'coords.canonical'); }, '기대: 1');
// ---- 충돌 기준선 수집기(P0) 반복 수집 ----
const PH = require('./run-cases-physical.js'); const { colRun, cut } = PH;
const col = [];
const cprobe = (id, desc, expect, run, repeats, note) => { const r = E.judgeCollisionBaseline(run, repeats); col.push({ id, desc, expect, got: r.exit, engineMatches: r.exit === expect, checks: r.checks.filter(x => x.status !== 'pass').map(x => `${x.id}:${x.status}`), expectNote: note }); };
const reps3 = mut => [colRun(), colRun(), colRun(mut)];
cprobe('BP5', '반복 수집 기록 없음(repeats 미제공)', 2, colRun(), undefined, 'B8: 3회 결정성 증거가 없으면 기준선 수집기 무효 2');
cprobe('BP6', '반복 3회 중 한 회 접근 경로 실패(메시 해시는 동일)', 2, colRun(), reps3(r => { r.access = { ok: false, errors: ['x'] }; }), '각 회 B1~B7 자체 검증이 반복마다 필요');
cprobe('BP7', '반복 3회 중 한 회 메시 읽기 불가(키·해시는 동일)', 2, colRun(), reps3(r => { r.rows[1].readable = false; }), '각 회 B7');
cprobe('BP8', '반복 3회 중 한 회 공개 개수≠빌드 증가(키·해시는 동일)', 2, colRun(), reps3(r => { r.counts = { chunkCount: 9, buildsDelta: 8, registryCount: 9 }; }), '각 회 B6');
cprobe('BP9', '반복 3회 중 한 회 undergroundArg 가 다름', 2, colRun(), reps3(r => { r.args.underground = false; }), '각 회 B2');
// ---- 단면(A2-26) ----
const cutp = [];
const kprobe = (id, desc, expect, mut, note) => { const r = E.judgeCutaway(cut(mut)); cutp.push({ id, desc, expect, got: r.exit, engineMatches: r.exit === expect, checks: r.checks.filter(x => x.status !== 'pass').map(x => `${x.id}:${x.status}`), expectNote: note }); };
const noSettle = r => { r.settledFrame = null; };
kprobe('BP10', 'tickLiveness=proven 이나 trace=[]', 2, r => { noSettle(r); r.trace = []; }, '관찰 기록이 없으면 정체(1)로 단정하지 않는다: 관찰 실패 2');
kprobe('BP11', '마지막 30프레임 기록 부족(5프레임)', 2, r => { noSettle(r); r.trace = r.trace.slice(0, 5); }, '30프레임 창을 채우지 못하면 2');
kprobe('BP12', '추적 필수 필드 누락(pending 없음)', 2, r => { noSettle(r); r.trace = r.trace.map(t => { const x = { ...t }; delete x.pending; return x; }); }, '추적 스키마 위반은 수집기 결함 2');
kprobe('BP13', '환경 오류(timeScale 0)에서도 복원 검사는 수행: 복원 실패', 2, r => { r.env.timeScale = 0; r.restore.ok = false; }, '환경 오류 2 + R.restore 가 실행·보고되어야 함');
kprobe('BP14', '선행 실패 1(조건 3 불일치) 뒤 복원 실패: 1 을 2 가 덮지 않음', 1, r => { r.preserved.maxDiff = 3; r.restore.ok = false; }, '우선순위 1>3>2>0');
kprobe('BP15', '관찰 실패(추적 필드 누락)와 실제 소비 정체를 구분', 2, r => { noSettle(r); r.trace = r.trace.map(t => ({ ...t, caveChanged: true, pending: undefined })); }, '필드 누락이면 정체가 아니라 관찰 실패');
probes.push(...col, ...cutp);
fs.writeFileSync(path.join(outRoot, 'out', 'b-class-probes.json'), JSON.stringify(probes, null, 1));
for (const p of probes) console.log(`${p.id} 기대 ${p.expect} 엔진 ${p.got} ${p.engineMatches ? '일치' : '불일치(B류: A2 구현·테스트로 이관)'} [${p.checks.join(' ')}]`);
