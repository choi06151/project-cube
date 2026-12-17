// T1 전 기준선 평가기(검증 전용): 실제 Unity 수집 원본(raw/)을 A2 판정기에 연결해 P0 B1~B8·결정성·자기 비교·반례를 판정하고 기준선 파일을 만든다.
// 원본(raw/)은 읽기만 한다. 반례는 원본의 메모리 복사본에 단일 변경을 가해 만든다(파일을 수정하지 않는다). 출력: <증거폴더>/eval, <증거폴더>/baseline
// 사용: node tools/collectors/eval-baseline.js <증거폴더>
'use strict';
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const L = path.join(__dirname, '..', 'a2', 'lib');
const V = require(path.join(L, 'verdict.js'));
const Col = require(path.join(L, 'collision.js'));
const CV = require(path.join(L, 'collector-v2.js'));
const CMP = require(path.join(L, 'compare.js'));
const S = require(path.join(L, 'schema.js'));
const H = require(path.join(L, 'hash.js'));
const CVT = require(path.join(L, 'convert.js'));

const EV = path.resolve(process.argv[2] || '');
if (!fs.existsSync(path.join(EV, 'raw'))) { console.error('증거 폴더에 raw/ 가 없다'); process.exit(2); }
const RAW = path.join(EV, 'raw'), OUT = path.join(EV, 'eval'), BASE = path.join(EV, 'baseline');
fs.mkdirSync(OUT, { recursive: true }); fs.mkdirSync(BASE, { recursive: true });
const clone = (o) => JSON.parse(JSON.stringify(o));
const sha = (buf) => crypto.createHash('sha256').update(buf).digest('hex');
const writeJson = (p, o) => { if (fs.existsSync(p)) throw new Error(`덮어쓰기 금지: ${p}`); fs.writeFileSync(p, JSON.stringify(o, null, 1) + '\n', 'utf8'); };
const POINTS = ['A', 'B', 'C'];
const STATUS = { pass: 'PASS', fail: 'FAIL', nosample: '표본 없음', incomparable: '비교 불가', unverified: '미검증', untriggered: '미발동', unattributed: '원인 미확정', notrun: 'NOT_RUN' };
const md = [];                       // 마크다운 보고(콘솔에도 출력)
const say = (s = '') => { md.push(s); console.log(s); };
const issues = [];                   // 기대와 다른 결과(평가기 자체 실패)

// ---------------- 입력 ----------------
const rawFile = (p, s, n) => path.join(RAW, `${p}-${s}-${n}.json`);
function loadCollision(p, s) {
  const natural = CV.readJson(rawFile(p, s, 'natural-collision'));
  const cycles = [1, 2, 3, 4].map((i) => { const f = rawFile(p, s, `cycle${i}`); return fs.existsSync(f) ? CV.readJson(f) : null; });
  return { natural, cycles };
}
const runOf = (raw) => CV.collisionRunFromRaw(raw);

// ---------------- P0 판정 ----------------
const B_MAP = [
  ['B1 접근 경로 해석', ['B1.access']], ['B2 인자=게임 강제 경로', ['B2.args']], ['B3 대상 월드·면', ['B3.world']], ['B4 Clear 직후 개수 0', ['B4.clearPost']],
  ['B5 UpdateCollision 정상 반환', ['B5.updateReturned']],
  ['B6 키 집합·개수 일치', ['B6.formula', 'B6.counts', 'B6.expectedKeys', 'B6.duplicateKeys']],
  ['B7 객체·Collider·메시·증거', ['B0.collector', 'B7.objects', 'B7.evidence', 'B7.g7Reachable']],
  ['B8 3회 결정성', ['B8.determinism', 'B8.collectorSha', 'B8.repeat[0]', 'B8.repeat[1]', 'B8.repeat[2]']],
];
function p0Table(point, sess, r) {
  const rows = [];
  for (const [name, ids] of B_MAP) {
    const cs = ids.map((id) => r.checks.find((c) => c.id === id) || { id, status: 'notrun', reason: '검사 없음' });
    const bad = cs.filter((c) => c.status !== 'pass');
    rows.push({ b: name, ids, verdict: bad.length ? bad.map((c) => `${c.id}=${STATUS[c.status]}`).join(', ') : 'PASS', pass: bad.length === 0, reasons: cs.map((c) => `${c.id}:${c.status}${c.reason ? `(${c.reason})` : ''}`) });
  }
  return rows;
}

// ---------------- 시작 ----------------
const evalResults = { points: {} };
say(`# T1 전 기준선 평가 (${path.basename(EV)})`);
say('');
say('## 1. P0 수집기 자체 검증 B1~B8 (판정기: tools/a2/lib/collision.js judgeCollisionBaseline)');
const baselines = {};
for (const P of POINTS) {
  evalResults.points[P] = { p0: {}, determinism: {}, selfCompare: {}, natural: {} };
  const sess = {};
  for (const K of ['K1', 'K2']) {
    let d; try { d = loadCollision(P, K); } catch (e) { issues.push(`${P}-${K} 원본 읽기 실패: ${e.message}`); continue; }
    if (d.cycles.some((c) => c === null)) { issues.push(`${P}-${K} 강제 수집 4회가 모두 있지 않다`); continue; }
    sess[K] = d;
    const run = runOf(d.cycles[0]), reps = d.cycles.slice(1).map(runOf);
    const r = Col.judgeCollisionBaseline(run, reps);
    const table = p0Table(P, K, r);
    evalResults.points[P].p0[K] = { exit: r.exit, executed: r.executed, checks: r.checks, table };
    say(`### 기준점 ${P} · 세션 ${K} (기준 실행=cycle1, 반복=cycle2~4) → 종료 코드 ${r.exit}`);
    say('| B | 판정 | 근거 검사 |'); say('|---|---|---|');
    for (const t of table) say(`| ${t.b} | ${t.pass ? 'PASS' : t.verdict} | ${t.reasons.map((x) => x.replace(/\|/g, '/')).join('<br>')} |`);
    say('');
    if (r.exit !== 0) issues.push(`${P}-${K} P0 종료 코드 ${r.exit}`);
  }
  baselines[P] = sess;
}

// ---------------- 결정성 ----------------
say('## 2. 결정성(전 필드 비교: 세션 내 4회 · 세션 간 K1↔K2 · 자연 상태↔강제 수집)');
const fieldsOf = (row) => JSON.stringify([row.faceId, row.key, row.count, row.hasCollider, row.sharedMesh, row.readable, row.vertexCount, row.indexCount, row.subMeshCount, row.indexFormat, row.meshLocalHash, row.localToWorld.map(Math.fround), row.full, row.low, row.undergroundArg, row.layer]);
const tableOf = (raw) => new Map(raw.rows.map((r) => [r.key, fieldsOf(r)]));
const diffTables = (a, b) => { const out = []; for (const k of new Set([...a.keys(), ...b.keys()])) if (a.get(k) !== b.get(k)) out.push(k); return out; };
say('| 기준점 | K1 4회 | K2 4회 | K1↔K2 | 자연(K1 수집 전)↔강제 | 자연(K2)↔강제 | 키 수 | covered |'); say('|---|---|---|---|---|---|---|---|');
for (const P of POINTS) {
  const s = baselines[P]; if (!s.K1 || !s.K2) continue;
  const intra = (K) => { const t = s[K].cycles.map(tableOf); return t.slice(1).flatMap((x, i) => diffTables(t[0], x).map((k) => `c${i + 2}:${k}`)); };
  const cross = diffTables(tableOf(s.K1.cycles[0]), tableOf(s.K2.cycles[0]));
  const nat = (K) => { const nt = new Map(s[K].natural.natural.entries.map((r) => [r.key, fieldsOf({ ...r, undergroundArg: s[K].cycles[0].rows.find((x) => x.key === r.key)?.undergroundArg })])); return diffTables(nt, tableOf(s[K].cycles[0])); };
  const d = { intraK1: intra('K1'), intraK2: intra('K2'), crossK1K2: cross, naturalVsForcedK1: nat('K1'), naturalVsForcedK2: nat('K2') };
  evalResults.points[P].determinism = d;
  const f = (x) => (x.length ? `차이 ${x.length}: ${x.slice(0, 4).join(',')}` : '동일');
  say(`| ${P} | ${f(d.intraK1)} | ${f(d.intraK2)} | ${f(d.crossK1K2)} | ${f(d.naturalVsForcedK1)} | ${f(d.naturalVsForcedK2)} | ${s.K1.cycles[0].rows.length} | ${s.K1.cycles[0].state.covered} |`);
  if (d.intraK1.length || d.intraK2.length || d.crossK1K2.length) issues.push(`${P} 결정성 차이`);
}
say('');
say('(자연↔강제 비교에서 undergroundArg 는 자연 관찰에 호출 인자가 없어 강제 수집 값으로 맞춰 비교했다.)');
say('');
say('### 2.1 자연 충돌 상태의 세션 간 동일성(N1·N2·K1·K2 의 강제 수집 전 읽기 전용 관찰)과 low 의 게임 소스 산식 대조');
say('| 기준점 | 자연 상태 4세션 | 키 수 | 자연 키 = 산식 키 | rows.low 전부 = 소스 산식(wantedLow) | low 값 | 게임 상수(읽기) |'); say('|---|---|---|---|---|---|---|');
for (const P of POINTS) {
  const s2 = baselines[P]; if (!s2.K1 || !s2.K2) continue;
  const nat = {};
  for (const K of ['N1', 'N2']) nat[K] = CV.readJson(rawFile(P, K, 'natural-collision'));
  nat.K1 = s2.K1.natural; nat.K2 = s2.K2.natural;
  const ug = new Map(s2.K1.cycles[0].rows.map((r) => [r.key, r.undergroundArg]));
  const nt = (raw) => new Map(raw.natural.entries.map((r) => [r.key, fieldsOf({ ...r, undergroundArg: ug.get(r.key) })]));
  const ref = nt(nat.N1);
  const same = ['N2', 'K1', 'K2'].every((K) => diffTables(ref, nt(nat[K])).length === 0);
  const c1 = s2.K1.cycles[0];
  const fkeys = new Set(c1.expected.formulaKeys), nkeys = new Set(c1.natural ? [] : []);
  const natKeys = new Set(nat.N1.natural.entries.map((r) => r.key));
  const keysEq = natKeys.size === fkeys.size && [...natKeys].every((k) => fkeys.has(k));
  const lowOk = c1.rows.every((r) => r.low === c1.derived.wantedLowFromSource) && s2.K2.cycles[0].rows.every((r) => r.low === s2.K2.cycles[0].derived.wantedLowFromSource);
  evalResults.points[P].natural = { sameAcrossSessions: same, naturalKeysEqualFormula: keysEq, lowMatchesSourceFormula: lowOk, low: c1.derived.wantedLowFromSource, gameConstants: c1.gameConstants };
  say(`| ${P} | ${same ? '동일' : '**차이**'} | ${natKeys.size} | ${keysEq ? '일치' : '**불일치**'} | ${lowOk ? '일치' : '**불일치**'} | ${c1.derived.wantedLowFromSource} | ${JSON.stringify(c1.gameConstants)} |`);
  if (!same || !keysEq || !lowOk) issues.push(`${P} 자연 상태·low 산식 이상`);
}
say('');

// ---------------- 해시 교차 검증(C# 수집기 ↔ JS 기준 구현) ----------------
say('## 3. meshLocalHash 교차 검증(Unity C# 수집기 값 ↔ 덤프한 정점·인덱스를 JS 기준 구현 hash.js 로 재계산)');
say('| 기준점 | 덤프 청크 수 | 일치 | 불일치 |'); say('|---|---|---|---|');
for (const P of POINTS) {
  const dir = path.join(RAW, `mesh-dumps-${P}`); const s = baselines[P] && baselines[P].K1; if (!s || !fs.existsSync(dir)) { say(`| ${P} | 덤프 없음 | - | - |`); continue; }
  let ok = 0, bad = [];
  for (const row of s.cycles[0].rows) {
    if (!row.dump) continue;
    const buf = fs.readFileSync(path.join(dir, row.dump));
    const vc = buf.readInt32LE(0), ic = buf.readInt32LE(4); let o = 8;
    const vertices = []; for (let i = 0; i < vc; i++) { vertices.push([buf.readInt32LE(o), buf.readInt32LE(o + 4), buf.readInt32LE(o + 8)]); o += 12; }
    const indices = []; for (let i = 0; i < ic; i++) { indices.push(buf.readUInt32LE(o)); o += 4; }
    const h = H.meshLocalHashBits({ vertices, indices });
    if (h === row.meshLocalHash && vc === row.vertexCount && ic === row.indexCount) ok++; else bad.push(`${row.key}(js=${h},unity=${row.meshLocalHash})`);
  }
  evalResults.points[P].hashCrossCheck = { ok, bad };
  say(`| ${P} | ${ok + bad.length} | ${ok} | ${bad.length ? bad.join(' ') : '0'} |`);
  if (bad.length || ok === 0) issues.push(`${P} 해시 교차 검증 불일치/없음`);
}
say('');

// ---------------- 자기 비교(P1, 실제 기준선끼리) ----------------
say('## 4. 실제 기준선 자기 비교(P1 judgeCollisionChanged: 기준=K1 cycle1, 변경 후 자리=K2 cycle1 + 반복 기록)');
say('| 기준점 | 종료 코드 | FAIL·미검증 검사 | 실행된 검사 |'); say('|---|---|---|---|');
for (const P of POINTS) {
  const s = baselines[P]; if (!s.K1 || !s.K2) continue;
  const r = Col.judgeCollisionChanged(runOf(s.K1.cycles[0]), runOf(s.K2.cycles[0]), { repeats: s.K2.cycles.slice(1).map(runOf) });
  evalResults.points[P].selfCompare = { exit: r.exit, executed: r.executed, bad: r.checks.filter((c) => c.status !== 'pass').map((c) => `${c.id}:${c.status}`) };
  say(`| ${P} | ${r.exit} | ${r.checks.filter((c) => c.status !== 'pass').map((c) => `${c.id}:${c.status}`).join(', ') || '-'} | ${r.executed} |`);
  if (r.exit !== 0) issues.push(`${P} 자기 비교 종료 코드 ${r.exit}`);
}
say('');

// ---------------- 충돌 기준선 파일 ----------------
for (const P of POINTS) {
  const s = baselines[P]; if (!s.K1) continue;
  const c1 = s.K1.cycles[0];
  const baseline = {
    schema: 'collision-baseline/1', point: P, note: '변경 전 HEAD 의 충돌 기준선. 원본 raw/ 의 K1 cycle1 에서 판정기가 읽는 필드만 옮긴 것(값은 그대로). 모든 반복·K2 와 전 필드 동일함은 eval/ 에 기록.',
    sourceRaw: { file: `raw/${P}-K1-cycle1.json`, sha256: sha(fs.readFileSync(rawFile(P, 'K1', 'cycle1'))) }, collector: c1.collector, state: c1.state, gameConstants: c1.gameConstants,
    args: c1.args, expected: c1.expected, counts: c1.counts,
    rows: c1.rows.map((r) => ({ faceId: r.faceId, key: r.key, full: r.full, low: r.low, undergroundArg: r.undergroundArg, vertexCount: r.vertexCount, indexCount: r.indexCount, meshLocalHash: r.meshLocalHash, localToWorld: r.localToWorld, count: r.count, hasCollider: r.hasCollider, sharedMesh: r.sharedMesh, readable: r.readable })),
  };
  writeJson(path.join(BASE, `collision-${P}.json`), baseline);
}

// ---------------- 충돌 반례(원본 복사본에 단일 변경) ----------------
say('## 5. 실제 데이터 기반 충돌 반례(원본 기준선 복사본에 단일 필드 변조; 원본 불변)');
const cx = [];
const T = (id, desc, runner, expectExit, mustHave) => cx.push({ id, desc, runner, expectExit, mustHave });
const P1 = (mut, opts) => (P) => { const s = baselines[P]; const base = runOf(s.K1.cycles[0]), chg = clone(runOf(s.K2.cycles[0])); mut(chg, base); return Col.judgeCollisionChanged(base, chg, opts || {}); };
const P0 = (mut) => (P) => { const s = baselines[P]; const run = clone(runOf(s.K1.cycles[0])); const reps = s.K1.cycles.slice(1).map((c) => clone(runOf(c))); mut(run, reps); return Col.judgeCollisionBaseline(run, reps); };
const flipHex = (h) => (h[0] === '0' ? '1' : '0') + h.slice(1);
T('CX01', 'meshLocalHash 1자리 변경', P1((c) => { c.rows[0].meshLocalHash = flipHex(c.rows[0].meshLocalHash); }), 1, ['G3.meshLocalHash:fail']);
T('CX02', 'localToWorld 회전 성분 1개 변경', P1((c) => { c.rows[0].localToWorld[5] += 0.001; }), 1, ['G3.localToWorld:fail']);
T('CX03', 'localToWorld 이동 성분(m03) 변경', P1((c) => { c.rows[1].localToWorld[3] += 1; }), 1, ['G3.localToWorld:fail']);
T('CX04', 'full 반전', P1((c) => { c.rows[0].full = !c.rows[0].full; }), 1, ['G3.full:fail']);
T('CX05', 'low +16', P1((c) => { c.rows[0].low += 16; }), 1, ['G3.low:fail']);
T('CX06', 'undergroundArg 반전', P1((c) => { c.rows[0].undergroundArg = !c.rows[0].undergroundArg; }), 1, ['G3.undergroundArg:fail']);
T('CX07', 'vertexCount +1', P1((c) => { c.rows[0].vertexCount += 1; }), 1, ['G3.vertexCount:fail']);
T('CX08', 'indexCount +3', P1((c) => { c.rows[0].indexCount += 3; }), 1, ['G3.indexCount:fail']);
T('CX09', '구획 1개 소실(개수 필드도 일관되게 감소)', P1((c) => { c.rows.pop(); const n = c.rows.length; c.counts = { chunkCount: n, buildsDelta: n, registryCount: n }; }), 1, ['G2.missingKeys:fail']);
T('CX10', '구획 1개만 소실(개수 필드는 그대로: 불일치)', P1((c) => { c.rows.pop(); }), 2, ['G1.countConsistency:unattributed']);
T('CX11', '추가 구획(개수 일관)', P1((c) => { const r = clone(c.rows[0]); r.key = '99,99'; c.rows.push(r); const n = c.rows.length; c.counts = { chunkCount: n, buildsDelta: n, registryCount: n }; }), 1, ['G2.extraKeys:fail']);
T('CX12', 'MeshCollider 없음(hasCollider=false)', P1((c) => { c.rows[0].hasCollider = false; }), 1, ['G3.meshCollider:fail']);
T('CX13', 'sharedMesh=null', P1((c) => { c.rows[0].sharedMesh = 'null'; }), 1, ['G3.sharedMesh:fail']);
T('CX14', '빈 메시(정점·인덱스 0)', P1((c) => { c.rows[0].vertexCount = 0; c.rows[0].indexCount = 0; }), 1, ['G3.emptyMesh:fail']);
T('CX15', '같은 키 행 중복(C7)', P1((c) => { c.rows.push(clone(c.rows[0])); }), 2, ['C7.duplicateAfterFilter:unattributed']);
T('CX16', '수집기 SHA-256 다름(유효 형식)', P1((c) => { c.collector.sha = flipHex(c.collector.sha); }), 2, ['C1.collectorSha:unverified', 'G.*:notrun']);
T('CX17', '수집 인자 budget=32', P1((c) => { c.args.budget = 32; }), 2, ['C3.args:unverified']);
T('CX18', 'updateReturned=false', P1((c) => { c.updateReturned = false; }), 2, ['C5.updateReturned:untriggered']);
T('CX19', '대상 월드·면 불일치', P1((c) => { c.world.matchesExpected = false; }), 2, ['C4.world:unverified']);
T('CX20', '메시 읽기 불가(readable=false)', P1((c) => { c.rows[0].readable = false; }), 2, ['C6.readable:unverified']);
T('CX21', '필수 증거 누락(meshLocalHash 필드 삭제)', P1((c) => { delete c.rows[0].meshLocalHash; }), 2, ['C8.rowEvidence:unverified']);
T('CX22', '필수 증거 누락 + 다른 구획 독립 회귀 동시(localToWorld)', P1((c) => { delete c.rows[0].meshLocalHash; c.rows[1].localToWorld[3] += 1; }), 1, ['C8.rowEvidence:unverified', 'G3.localToWorld:fail']);
T('CX23', '필수 증거 누락 + 다른 구획 meshLocalHash 변경 동시', P1((c) => { delete c.rows[0].readable; c.rows[2].meshLocalHash = flipHex(c.rows[2].meshLocalHash); }), 1, ['C8.rowEvidence:unverified', 'G3.meshLocalHash:fail']);
T('CX24', 'Clear 직후 개수≠0', P1((c) => { c.clearPost.countAfterClear = 4; }), 1, ['G0.clearPost:fail']);
T('CX25', '필수 증거 누락 + 독립 회귀가 같은 키(해시 필드 삭제 vs 해시 변경은 한 필드에서 공존 불가: 누락이 우선)', P1((c) => { delete c.rows[0].localToWorld; c.rows[0].meshLocalHash = flipHex(c.rows[0].meshLocalHash); }), 1, ['C8.rowEvidence:unverified', 'G3.meshLocalHash:fail']);
T('PX01', 'P0: 반복 3회차 meshLocalHash 변경(결정성 위반)', P0((run, reps) => { reps[2].rows[0].meshLocalHash = flipHex(reps[2].rows[0].meshLocalHash); }), 2, ['B8.determinism:unverified']);
T('PX02', 'P0: 반복 2회차 수집기 SHA 다름', P0((run, reps) => { reps[1].collector.sha = flipHex(reps[1].collector.sha); }), 2, ['B8.collectorSha:unverified']);
T('PX03', 'P0: 공개 개수 불일치(buildsDelta -1)', P0((run) => { run.counts.buildsDelta -= 1; }), 2, ['B6.counts:unverified']);
T('PX04', 'P0: Clear 직후 개수 1', P0((run) => { run.clearPost.countAfterClear = 1; }), 2, ['B4.clearPost:unverified']);
T('PX05', 'P0: 산식 키 1개 누락', P0((run) => { run.expected.formulaKeys.pop(); }), 2, ['B6.formula:unverified']);
T('PX06', 'P0: low=1(게임 생성식으로 도달 불가)', P0((run) => { run.rows[0].low = 1; }), 2, ['B7.g7Reachable:unverified']);
T('PX07', 'P0: 같은 키 행 중복', P0((run) => { run.rows.push(clone(run.rows[0])); }), 2, ['B6.duplicateKeys:unverified']);
T('PX08', 'P0: 반복 2회만', (P) => { const s = baselines[P]; return Col.judgeCollisionBaseline(runOf(s.K1.cycles[0]), s.K1.cycles.slice(1, 3).map(runOf)); }, 2, ['B8.determinism:unverified']);
T('PX09', 'P0: 수집 인자 underground 반전', P0((run) => { run.args.underground = !run.args.underground; }), 2, ['B2.args:unverified']);
T('PX10', 'P0: UpdateCollision 반환 미확인', P0((run) => { run.updateReturned = false; }), 2, ['B5.updateReturned:unverified']);
say('| ID | 반례 | 기준점 | 기대 코드 | 실제 | 필수 검사 | 결과 |'); say('|---|---|---|---|---|---|---|');
const cxResults = [];
for (const c of cx) for (const P of POINTS) {
  if (!baselines[P] || !baselines[P].K1 || !baselines[P].K2) continue;
  const r = c.runner(P);
  const have = c.mustHave.map((m) => V.has(r, m));
  const ok = r.exit === c.expectExit && have.every(Boolean);
  cxResults.push({ id: c.id, point: P, desc: c.desc, expect: c.expectExit, got: r.exit, mustHave: c.mustHave.map((m, i) => `${m}=${have[i]}`), ok });
  if (!ok) issues.push(`반례 ${c.id}@${P}: 기대 ${c.expectExit} 실제 ${r.exit}`);
  say(`| ${c.id} | ${c.desc} | ${P} | ${c.expectExit} | ${r.exit} | ${c.mustHave.map((m, i) => `${m}${have[i] ? '' : ' ✗'}`).join('<br>')} | ${ok ? 'OK' : '**불일치**'} |`);
}
evalResults.counterexamples = cxResults;
say('');

// ---------------- 화면 기준선·결정성·반례 ----------------
say('## 6. 화면 수집기 확장(localToWorld·subMeshRangesHash)');
const screenRaw = (P, S2, i) => { const f = rawFile(P, S2, `screen-${i}`); const buf = fs.readFileSync(f); return { raw: JSON.parse(buf.toString('utf8').replace(/^﻿/, '')), buf, name: path.basename(f) }; };
const screenObs = (x) => CV.screenObservationFromRaw(x.raw, x.name, x.buf);
const f32q = (a) => JSON.stringify(a.map(Math.fround));
const chunkSig = (c) => JSON.stringify([c.key, c.storedSig, c.recomputedSig, c.near, c.passage, c.verts, c.tris, c.vhash, c.fullHash, f32q(c.localToWorld), c.subMeshRangesHash, c.materials, c.subMeshes, c.rendererEnabled, c.active]);
say('| 기준점 | 청크 수 | 세션 내 3회 동일 | N1↔N2 동일 | observation/1 검증 | 자기 비교(6쌍) 종료 코드 | localToWorld 서로 다른 값 수 | subMeshRangesHash 서로 다른 값 수 |'); say('|---|---|---|---|---|---|---|---|');
const screenObsBase = {};
for (const P of POINTS) {
  let all; try { all = { N1: [1, 2, 3].map((i) => screenRaw(P, 'N1', i)), N2: [1, 2, 3].map((i) => screenRaw(P, 'N2', i)) }; } catch (e) { issues.push(`${P} 화면 원본 읽기 실패: ${e.message}`); continue; }
  const sigs = (x) => x.raw.chunks.map(chunkSig);
  const ref = sigs(all.N1[0]);
  const intra = ['N1', 'N2'].every((S2) => all[S2].every((x) => JSON.stringify(sigs(x)) === JSON.stringify(sigs(all[S2][0]))));
  const cross = JSON.stringify(sigs(all.N1[0])) === JSON.stringify(sigs(all.N2[0]));
  const obsList = [...all.N1, ...all.N2].map(screenObs);
  const valid = obsList.map((o) => S.validateObservation(o, { chunkSpec: 'NEW' }));
  const exits = obsList.slice(1).map((o) => CMP.compareObservations(obsList[0], o, { spec: 'chunksNew' }).exit);
  const exitsSamples = obsList.slice(1).map((o) => CMP.compareObservations(obsList[0], o, { spec: 'samples' }).exit);
  const l2w = new Set(all.N1[0].raw.chunks.map((c) => f32q(c.localToWorld))), smr = new Set(all.N1[0].raw.chunks.map((c) => c.subMeshRangesHash));
  evalResults.points[P].screen = { chunks: ref.length, intra, cross, observationValid: valid.every((v) => v.ok), defects: valid.flatMap((v) => v.defects).slice(0, 5), chunkCompareExits: exits, sampleCompareExits: exitsSamples, distinctLocalToWorld: l2w.size, distinctSubMeshRangesHash: smr.size };
  say(`| ${P} | ${ref.length} | ${intra ? '동일' : '**차이**'} | ${cross ? '동일' : '**차이**'} | ${valid.every((v) => v.ok) ? '통과' : '**결함 ' + JSON.stringify(valid.flatMap((v) => v.defects).slice(0, 3)) + '**'} | 청크 ${exits.join('/')} · 표본 ${exitsSamples.join('/')} | ${l2w.size} | ${smr.size} |`);
  if (!intra || !cross || !valid.every((v) => v.ok) || exits.some((e) => e !== 0) || exitsSamples.some((e) => e !== 0)) issues.push(`${P} 화면 결정성·검증 이상`);
  screenObsBase[P] = { obs: obsList[0], all };
  // 화면 기준선 파일
  const c0 = all.N1[0].raw;
  writeJson(path.join(BASE, `screen-${P}.json`), {
    schema: 'screen-baseline/1', point: P, note: '변경 전 HEAD 의 화면 청크 기준선(T0 에 없는 localToWorld·subMeshRangesHash 포함). 원본 raw/ N1 screen-1 의 청크 필드(값 그대로). 6회 수집 동일 여부는 eval/ 에 기록.',
    sourceRaw: { file: `raw/${P}-N1-screen-1.json`, sha256: sha(all.N1[0].buf) }, collector: c0.collector, state: { seed: c0.explorer.seed, slot: c0.explorer.slot, faceNormal: c0.explorer.faceNormal, u: c0.explorer.u, v: c0.explorer.v, feet: c0.explorer.feet, covered: c0.explorer.covered, inCave: c0.explorer.inCave, worldCutawayNull: c0.explorer.worldCutawayNull },
    ready: c0.ready, chunks: c0.chunks.map((c) => ({ faceId: c0.explorer.faceNormal, key: c.key, vertexCount: c.verts, triangleCount: c.tris, fullHash: c.fullHash, vhash: c.vhash, localToWorld: c.localToWorld, subMeshRangesHash: c.subMeshRangesHash, materials: c.materials, subMeshCount: c.subMeshes })),
  });
  writeJson(path.join(BASE, `screen-${P}.observation.json`), obsList[0]);
}
say('');
say('### 6.1 기존 화면 관찰 의미 보존: T0 r2 원본(변환) ↔ 확장 수집기 같은 상태(compareObservations)');
const T0RAW = path.join(EV, '..', '20261217-094105-T0-r2', 'raw');
const T0_STATE = { A: 'A-entrance-natural', B: 'B0-natural-on', C: 'C0-natural-on' };
say('| 기준점 | T0 상태 | 청크 비교(chunksT0) | 표본 비교(samples) | 불일치 필드 | 비고 |'); say('|---|---|---|---|---|---|');
for (const P of POINTS) {
  if (!screenObsBase[P]) continue;
  const t0 = CVT.convertT0File(path.join(T0RAW, `r2b-${T0_STATE[P]}-before.json`));
  const rc = CMP.compareObservations(t0, screenObsBase[P].obs, { spec: 'chunksT0' });
  const rs = CMP.compareObservations(t0, screenObsBase[P].obs, { spec: 'samples' });
  const failing = [...rc.checks, ...rs.checks].filter((c) => c.status !== 'pass').map((c) => `${c.id}:${c.status}${c.reason ? `(${c.reason})` : ''}`);
  evalResults.points[P].t0Preservation = { chunkExit: rc.exit, sampleExit: rs.exit, notPass: failing };
  say(`| ${P} | ${T0_STATE[P]} | ${rc.exit} | ${rs.exit} | ${failing.join('<br>') || '-'} | 기준: T0 r2 ${T0_STATE[P]}-before.json |`);
}
say('');

say('### 6.2 화면 반례(원본 기준선 관찰의 복사본에 단일 변경)');
say('| ID | 반례 | 기준점 | 기대 | 실제 | 필수 검사 | 결과 |'); say('|---|---|---|---|---|---|---|');
const sx = [];
const X = (id, desc, mut, expectExit, mustHave) => sx.push({ id, desc, mut, expectExit, mustHave });
X('SX01', '청크 localToWorld 이동 성분 변경', (o) => { o.chunks[5].f.localToWorld[13] += 0.5; }, 1, ['S7.values.mismatch:fail']);
X('SX02', '청크 localToWorld 회전 성분 변경(1e-3)', (o) => { o.chunks[3].f.localToWorld[1] += 0.001; }, 1, ['S7.values.mismatch:fail']);
X('SX03', '청크 subMeshRangesHash 변경', (o) => { const h = o.chunks[7].f.subMeshRangesHash; o.chunks[7].f.subMeshRangesHash = (h[0] === '0' ? '1' : '0') + h.slice(1); }, 1, ['S7.values.mismatch:fail']);
X('SX04', 'fullHash 변경', (o) => { const h = o.chunks[2].f.fullHash; o.chunks[2].f.fullHash = (h[0] === '0' ? '1' : '0') + h.slice(1); }, 1, ['S7.values.mismatch:fail']);
X('SX05', 'vhash 만 변경(나머지 동등 4요소 동일: 수집기 모순)', (o) => { o.chunks[4].f.vhash += 1; }, 2, ['S7.vhashContradiction:unverified']);
X('SX06', 'localToWorld 명시 미수집 마커', (o) => { o.chunks[6].f.localToWorld = { status: 'notCollected', reason: '시험' }; }, 2, ['S7.values.fieldIncomparable:incomparable']);
X('SX07', 'subMeshRangesHash 필드 삭제(수집기 계약 위반)', (o) => { delete o.chunks[8].f.subMeshRangesHash; }, 2, ['S2.chg.fieldMissing:unverified']);
X('SX08', 'localToWorld 에 비유한 값("NaN")', (o) => { o.chunks[9].f.localToWorld[0] = 'NaN'; }, 1, ['S2.chg.nonFinite:fail']);
X('SX09', '청크 소실', (o) => { o.chunks.splice(10, 1); }, 1, ['S5.lost:fail']);
X('SX10', '필수 증거 누락 + 독립 회귀 동시(한 청크 subMeshRangesHash 삭제 + 다른 청크 localToWorld 변경)', (o) => { delete o.chunks[1].f.subMeshRangesHash; o.chunks[11].f.localToWorld[12] += 2; }, 1, ['S2.chg.fieldMissing:unverified', 'S7.values.mismatch:fail']);
X('SX11', '서브메시 구성(subMeshCount) 변경', (o) => { o.chunks[12].f.subMeshCount += 1; }, 1, ['S7.values.mismatch:fail']);
const sxResults = [];
for (const c of sx) for (const P of POINTS) {
  if (!screenObsBase[P]) continue;
  const base = screenObsBase[P].obs, chg = clone(screenObsBase[P].obs); c.mut(chg);
  const r = CMP.compareObservations(base, chg, { spec: 'chunksNew' });
  const have = c.mustHave.map((m) => V.has(r, m)); const ok = r.exit === c.expectExit && have.every(Boolean);
  sxResults.push({ id: c.id, point: P, desc: c.desc, expect: c.expectExit, got: r.exit, ok, mustHave: c.mustHave.map((m, i) => `${m}=${have[i]}`) });
  if (!ok) issues.push(`화면 반례 ${c.id}@${P}: 기대 ${c.expectExit} 실제 ${r.exit} ${r.checks.filter((x) => x.status !== 'pass').map((x) => `${x.id}:${x.status}`).join(',')}`);
  say(`| ${c.id} | ${c.desc} | ${P} | ${c.expectExit} | ${r.exit} | ${c.mustHave.map((m, i) => `${m}${have[i] ? '' : ' ✗'}`).join('<br>')} | ${ok ? 'OK' : '**불일치**'} |`);
}
evalResults.screenCounterexamples = sxResults;
say('');

// ---------------- 콘솔 ----------------
say('## 6.3 세션별 Unity 콘솔(각 세션 종료 시점, 누적 개수)');
say('| 세션 | error | warn | log | compilationFailed |'); say('|---|---|---|---|---|');
for (const P of POINTS) for (const K of ['N1', 'K1', 'K2', 'N2']) {
  const f = path.join(RAW, `console-after-${P}-${K}.json`); if (!fs.existsSync(f)) { say(`| ${P}-${K} | 파일 없음 | | | |`); issues.push(`${P}-${K} 콘솔 기록 없음`); continue; }
  const g = CV.readJson(f).data.result.groundTruth;
  say(`| ${P}-${K} | ${g.consoleErrors} | ${g.consoleWarnings} | ${g.consoleLogs} | ${g.compilationFailed} |`);
  if (g.consoleErrors !== 0 || g.compilationFailed) issues.push(`${P}-${K} 콘솔 오류 ${g.consoleErrors}`);
}
say('');

// ---------------- 수집기 SHA 대조 ----------------
say('## 6.4 기록된 수집기 SHA-256 ↔ 현재 수집기 파일(실행된 바이트)');
const fileSha = (f) => sha(fs.readFileSync(path.join(__dirname, f)));
const want = { collision: fileSha('collision-collector.cs'), screen: fileSha('screen-collector.cs') };
let shaBad = 0, shaN = 0;
for (const f of fs.readdirSync(RAW)) {
  if (!/.json$/.test(f) || /^(meta|ready|console)/.test(f)) continue;
  const j = CV.readJson(path.join(RAW, f)); if (!j.collector) continue;
  shaN++; const w = j.schema === 'screen-raw/2' ? want.screen : want.collision;
  if (j.collector.sha !== w) { shaBad++; issues.push(`${f}: collector.sha 불일치`); }
}
say(`- 수집 원본 ${shaN}개 중 SHA 불일치 ${shaBad}개. collision-collector.cs = ${want.collision}, screen-collector.cs = ${want.screen}`);
evalResults.collectorSha = { files: shaN, mismatches: shaBad, ...want };
say('');

// ---------------- 요약 ----------------
say('## 7. 요약');
say(`- 평가기 기대와 다른 결과(issues): ${issues.length}건`);
for (const i of issues) say(`  - ${i}`);
evalResults.issues = issues;
writeJson(path.join(OUT, 'eval-results.json'), evalResults);
if (fs.existsSync(path.join(OUT, 'eval-report.md'))) throw new Error('덮어쓰기 금지: eval-report.md');
fs.writeFileSync(path.join(OUT, 'eval-report.md'), md.join('\n') + '\n', 'utf8');
process.exit(issues.length ? 1 : 0);
