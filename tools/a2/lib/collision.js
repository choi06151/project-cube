// A2-F 충돌 수집기 판정(정본 §3.4.1): P0 기준선 수집기 자체 검증(B1~B8)과 P1 변경 후 회귀(C 수집기 측 → G 게임 측).
// 입력은 합성 실행 기록이다(실제 Unity 수집기는 T1 전 단계의 몫이며 이 파일은 그 출력의 판정만 한다).
//
// r2 원칙(외부 재검토 P1-A·B·C, P2-A):
//  · 필드 자료형은 실제 게임 소스(DetailWorld.Collision.cs)와 같다: CollisionChunk.Full=bool, Low=int, BuildCollisionChunk(key, bool full, int low).
//    지상 경로(UpdateCollision underground=false)는 full=false·low=-1, 지하 경로는 full=true·low=max(0,…)≥0 이고 undergroundArg 는 그 호출 인자(=full)다.
//  · 증거 부족은 "그 구획·그 필드"만 막는다. 수집기 전체의 신뢰를 잃은 경우(C0~C6)만 게임 측 검사를 미실행으로 둔다.
//  · 필드의 조용한 누락/형 오류(수집기 결함, 2)·명시적 미수집 마커(필드 한정 비교 불가, 2)·관찰된 부재(hasCollider=false, sharedMesh="null" → 게임 회귀 1)를 구분한다.
//  · 유효성 검사(값이 게임에서 만들어질 수 있는가·형이 맞는가)와 기준선 대비 값 비교(정확 일치)는 별개다.
'use strict';
const V = require('./verdict.js');
const { isMarker } = require('./num.js');

const keyOf = (r) => `${r.faceId}|${r.key}`;
const f32s = (a) => JSON.stringify(a, (k, v) => (typeof v === 'number' ? Math.fround(v) : v));
const isObj = (v) => v !== null && typeof v === 'object' && !Array.isArray(v);
const rowsOf = (run) => (isObj(run) && Array.isArray(run.rows) ? run.rows : []);

// ---- 필드 유효성(형) ----
const HASH16 = /^[0-9A-F]{16}$/;
const nonEmpty = (v) => typeof v === 'string' && v.length > 0;
const isCount = (v) => typeof v === 'number' && Number.isInteger(v) && v >= 0;
const isF32 = (v) => typeof v === 'number' && Number.isFinite(v) && Number.isFinite(Math.fround(v));
const isBool = (v) => typeof v === 'boolean';
const isInt32 = (v) => typeof v === 'number' && Number.isInteger(v) && v >= -2147483648 && v <= 2147483647;
const G7_FIELDS = ['full', 'low', 'undergroundArg'];
// r3(P1-1): 게임이 만들 수 있는 low 의 규칙. DetailWorld.Collision.cs 의 wantedLow = underground ? Mathf.Max(0, (몫) * CaveCollisionBucket) : -1 이고
// CaveCollisionBucket = 8 * Refine(= SlotScale.DetailRefine = 2) = 16. 지하 low 는 Bucket 의 음이 아닌 배수, 지상은 -1 이다.
// 이 값들은 게임의 PROVISIONAL 상수를 판정기가 따라 쓴 것이다(영구 규칙이 아님). 게임 상수가 바뀌면 review-r3.test.js 의 소스 대조 테스트가 불일치를 알린다.
const GAME = { LOW_BUCKET: 16, SURFACE_LOW: -1 };
// r3(P2-1): 수집기 파일 SHA-256(64자리 16진수). 형식이 틀린 값은 같아도 수집기 식별이 아니다.
const SHA256 = /^[0-9a-fA-F]{64}$/;
const shaOf = (run) => (isObj(run) && isObj(run.collector) && typeof run.collector.sha === 'string' && SHA256.test(run.collector.sha) ? run.collector.sha.toLowerCase() : null);
/** 한 실행 기록 안에서 같은 복합 키가 둘 이상(행 중복 또는 한 행 count>1)인 키. 서로 다른 실행 사이의 반복은 중복이 아니다. */
function dupKeysOf(run) {
  const seen = new Map(), out = new Set();
  for (const r of rowsOf(run)) {
    if (!isObj(r) || !nonEmpty(r.faceId) || !nonEmpty(r.key)) continue;
    const k = keyOf(r); seen.set(k, (seen.get(k) || 0) + 1);
    if (isCount(r.count) && r.count > 1) out.add(k);
  }
  for (const [k, n] of seen) if (n > 1) out.add(k);
  return out;
}
const COUNT_FIELDS = ['chunkCount', 'buildsDelta', 'registryCount'];

/** need: always=항상 필수, collider=MeshCollider 가 있을 때, mesh=메시를 읽을 수 있을 때(관찰된 부재가 없을 때). */
const FIELDS = {
  count: { ok: (v) => isCount(v) && v >= 1, need: 'always' },
  hasCollider: { ok: isBool, need: 'always' },
  sharedMesh: { ok: (v) => v === 'ok' || v === 'null', need: 'collider' },
  readable: { ok: isBool, need: 'mesh' },
  vertexCount: { ok: isCount, need: 'mesh' },
  indexCount: { ok: isCount, need: 'mesh' },
  meshLocalHash: { ok: (v) => typeof v === 'string' && HASH16.test(v), need: 'mesh' },
  localToWorld: { ok: (v) => Array.isArray(v) && v.length === 16 && v.every(isF32), need: 'mesh' },
  full: { ok: isBool, need: 'always' },
  low: { ok: isInt32, need: 'always' },
  undergroundArg: { ok: isBool, need: 'always' },
};
const FIELD_NAMES = Object.keys(FIELDS);

/**
 * 행 하나를 분석한다. st[필드] = ok | missing | marker | type. defects = 필수인데 ok 가 아닌 필드 [필드, 상태].
 * absent: 관찰된 부재 — 'collider'(hasCollider=false) 또는 'sharedMesh'(sharedMesh="null"). 부재가 관찰되면 메시에서 파생되는 증거는 요구하지 않는다
 * (없는 메시에서 해시를 만들 수 없다). 필드가 조용히 없는 것과는 다르다.
 */
function analyzeRow(r, i) {
  const a = { index: i, row: r, valid: isObj(r), keyed: false, key: `#${i}`, st: {}, defects: [], absent: null };
  if (!a.valid) { a.defects.push(['행', 'type']); return a; }
  a.keyed = nonEmpty(r.faceId) && nonEmpty(r.key);
  if (a.keyed) a.key = keyOf(r);
  else a.defects.push([nonEmpty(r.faceId) ? 'key' : 'faceId', 'missing']);
  for (const f of FIELD_NAMES) {
    const v = r[f];
    a.st[f] = v === undefined ? 'missing' : isMarker(v) ? 'marker' : FIELDS[f].ok(v) ? 'ok' : 'type';
  }
  const noCollider = a.st.hasCollider === 'ok' && r.hasCollider === false;
  const noMesh = !noCollider && a.st.sharedMesh === 'ok' && r.sharedMesh === 'null';
  a.absent = noCollider ? 'collider' : noMesh ? 'sharedMesh' : null;
  for (const f of FIELD_NAMES) {
    const need = FIELDS[f].need;
    const required = need === 'always' || (need === 'collider' && !noCollider) || (need === 'mesh' && !a.absent);
    if (required && a.st[f] !== 'ok') a.defects.push([f, a.st[f]]);
  }
  return a;
}

/** 게임에서 만들 수 없는 G7 조합(기준선 전용): full=undergroundArg(둘 다 호출 인자), full → low≥0, !full → low=-1, undergroundArg=수집 인자. */
function g7Unreachable(a, underground) {
  if (!a.valid || !G7_FIELDS.every((f) => a.st[f] === 'ok')) return [];
  const r = a.row, d = [];
  if (r.full !== r.undergroundArg) d.push('full≠undergroundArg');
  if (r.full === true && r.low < 0) d.push('full=true 인데 low<0');
  else if (r.full === true && r.low % GAME.LOW_BUCKET !== 0) d.push(`full=true 인데 low=${r.low} 가 ${GAME.LOW_BUCKET} 의 배수가 아님(게임 생성식으로 만들 수 없음)`);
  if (r.full === false && r.low !== GAME.SURFACE_LOW) d.push('full=false 인데 low≠-1');
  if (typeof underground === 'boolean' && r.undergroundArg !== underground) d.push('undergroundArg≠args.underground');
  return d;
}

/**
 * 한 번의 수집 기록 전체의 필수 증거 결함. strict=true(P0 기준선 수집기 검증)는 명시 마커도 결함으로 본다(기준선은 실제 값이어야 한다).
 * 반환: {collector, expected, counts, rowsMissing, rows, dups, unkeyed, reach, analysis}
 */
function runEvidence(run, strict) {
  const out = { collector: [], expected: [], counts: [], rowsMissing: false, rows: [], dups: [], unkeyed: 0, reach: [], analysis: [] };
  if (!isObj(run)) { out.collector.push('실행 기록 없음'); out.rowsMissing = true; out.rows.push('rows 배열 없음'); return out; }
  if (shaOf(run) === null) out.collector.push('collector.sha 누락·무효(SHA-256 64자리 16진수가 아님: 수집기 식별 불가)');
  const exp = isObj(run.expected) ? run.expected : {};
  const fk = exp.formulaKeys;
  if (!nonEmpty(exp.faceId)) out.expected.push('expected.faceId');
  if (!Array.isArray(fk) || fk.length === 0 || !fk.every(nonEmpty) || new Set(fk).size !== fk.length) out.expected.push('expected.formulaKeys 없음·빈 집합·중복·무효(0=0=0 은 증거가 아님)');
  const c = run.counts;
  if (!isObj(c) || !COUNT_FIELDS.every((k) => isCount(c[k]))) out.counts.push('counts');
  if (!Array.isArray(run.rows)) { out.rowsMissing = true; out.rows.push('rows 배열 없음'); return out; }
  const underground = isObj(run.args) && typeof run.args.underground === 'boolean' ? run.args.underground : undefined;
  const seen = new Map();
  run.rows.forEach((r, i) => {
    const a = analyzeRow(r, i);
    a.report = a.defects.filter(([, k]) => strict || k !== 'marker');
    out.analysis.push(a);
    if (a.report.length) out.rows.push(`${a.key}:${a.report.map(([f, k]) => (k === 'missing' ? f : `${f}(${k})`)).join('+')}`);
    if (!a.keyed) out.unkeyed++; else seen.set(a.key, (seen.get(a.key) || 0) + 1);
    const un = g7Unreachable(a, underground);
    a.unreachable = un.length > 0;
    if (un.length) out.reach.push(`${a.key}:${un.join(',')}`);
  });
  out.dups = [...seen].filter(([, n]) => n > 1).map(([k]) => k);
  // r3(P1-1): 한 번의 UpdateCollision 이 만든 지하 구획은 모두 같은 wantedLow 로 빌드된다. 같은 실행의 지하 구획끼리 low 가 다르면 생성 불가능한 기록이다.
  const lows = new Set(out.analysis.filter((a) => a.valid && a.st.full === 'ok' && a.row.full === true && a.st.low === 'ok').map((a) => a.row.low));
  if (lows.size > 1) {
    out.reach.push(`같은 실행의 지하 구획 low 가 서로 다름(${[...lows].sort((x, y) => x - y).join('/')}): 한 번의 갱신은 구획마다 같은 low 로 빌드한다`);
    for (const a of out.analysis) if (a.valid && a.row.full === true) a.unreachable = true;
  }
  return out;
}
const evidenceOk = (e) => !e.collector.length && !e.expected.length && !e.counts.length && !e.rowsMissing && !e.rows.length && !e.dups.length && !e.reach.length;

/** 한 번의 수집 기록에 대한 B1~B7 사실. 반환: [id, 통과 여부, 사유] */
function singleRunFacts(run) {
  run = isObj(run) ? run : {};
  const rows = rowsOf(run).filter(isObj), keys = new Set(rows.map(keyOf));
  const c = isObj(run.counts) ? run.counts : {};
  const exp = isObj(run.expected) ? run.expected : {};
  const formula = new Set((Array.isArray(exp.formulaKeys) ? exp.formulaKeys : []).filter(nonEmpty).map((k) => `${exp.faceId}|${k}`));
  const sameSet = keys.size > 0 && keys.size === formula.size && [...keys].every((k) => formula.has(k));
  const ev = runEvidence(run, true);
  const args = isObj(run.args) ? run.args : {};
  const mesh = (r) => r.count === 1 && r.hasCollider === true && r.sharedMesh === 'ok' && r.readable === true && isCount(r.vertexCount) && r.vertexCount > 0 && isCount(r.indexCount) && r.indexCount > 0 && r.indexCount % 3 === 0;
  return [
    ['B0.collector', ev.collector.length === 0, ev.collector.join('; ') || '수집기 식별(sha)'],
    ['B6.expectedKeys', ev.expected.length === 0 && ev.counts.length === 0, [...ev.expected, ...ev.counts].join('; ') || '예상 키 집합·개수 필드 유효'],
    ['B6.duplicateKeys', ev.dups.length === 0, ev.dups.length ? `같은 복합 키 행 중복: ${ev.dups.join(', ')}` : '복합 키 유일'],
    ['B7.evidence', ev.rows.length === 0, ev.rows.length ? `필수 증거 누락·무효: ${ev.rows.join(', ')}` : 'meshLocalHash·localToWorld·G7 인자(full·low=정수·undergroundArg)·정점/인덱스 수 유효'],
    ['B7.g7Reachable', ev.reach.length === 0, ev.reach.length ? `게임에서 만들 수 없는 빌드 인자 조합: ${ev.reach.join(', ')}` : '빌드 인자가 실제 생성 경로(지상 -1/지하 ≥0)와 일치'],
    ['B1.access', isObj(run.access) && run.access.ok === true, '접근 경로(읽기 전용 리플렉션) 해석'],
    ['B2.args', typeof args.underground === 'boolean' && args.underground === exp.underground && args.budget === 64 && args.ms === 0, '수집 인자 = 게임 강제 경로 인자(underground=_covered, budget=64, ms=0)'],
    ['B3.world', isObj(run.world) && run.world.matchesExpected === true, '대상 월드·면 일치'],
    ['B4.clearPost', isObj(run.clearPost) && run.clearPost.countAfterClear === 0, 'Clear 직후 공개 CollisionChunkCount=0(깨끗한 출발)'],
    ['B5.updateReturned', run.updateReturned === true, 'UpdateCollision 이 예외 없이 반환'],
    ['B6.formula', sameSet, '관찰 키 = 산식 키'],
    ['B6.counts', c.chunkCount === keys.size && c.buildsDelta === keys.size && c.registryCount === keys.size, '키 수 = 공개 개수 = 빌드 증가 = 내부 사전 개수'],
    ['B7.objects', rows.length > 0 && rows.every(mesh), '구획마다 객체 1·MeshCollider·sharedMesh·읽기 가능·정점/인덱스>0(인덱스%3=0)'],
  ];
}
const signature = (run) => JSON.stringify(rowsOf(run).filter(isObj).map((r) => [r.faceId, r.key, r.meshLocalHash, Array.isArray(r.localToWorld) ? f32s(r.localToWorld) : null]).sort());

/** P0: 변경 전 HEAD 에서 수집기가 정상 게임을 정확히 읽는가. 하나라도 어긋나면 수집기 무효(2). 이 단계에는 게임 회귀 판정이 없다. */
function judgeCollisionBaselineImpl(run, repeats) {
  const checks = [];
  const push = (id, st, reason, n) => checks.push(V.check(id, st, reason, n));
  for (const [id, ok, why] of singleRunFacts(run)) push(id, ok ? 'pass' : 'unverified', why);
  const reps = Array.isArray(repeats) ? repeats : [];
  if (reps.length < 3) {
    push('B8.determinism', 'unverified', reps.length === 0 ? '반복 수집 기록 없음(결정성 증거 없음=수집기 무효)' : `반복 수집 ${reps.length}회(3회 미만)`);
    return V.finish(checks);
  }
  // 반복마다 B1~B7 을 따로 검증하고 회차별 결과를 남긴다(해시가 같아도 접근 경로·읽기·인자가 틀릴 수 있다)
  reps.forEach((r, i) => {
    const bad = singleRunFacts(r).filter(([, ok]) => !ok);
    push(`B8.repeat[${i}]`, bad.length ? 'unverified' : 'pass', bad.map(([id]) => id).join(','));
    for (const [id, , why] of bad) push(`B8.repeat[${i}].${id}`, 'unverified', why);
  });
  const all = [run, ...reps];
  // r3(P2-1): 기준 실행과 모든 반복이 같은 수집기 파일이어야 한다(결정성은 같은 수집기에서만 의미가 있다). 형식 오류는 B0 이 따로 보고한다.
  const shas = all.map(shaOf);
  if (shas.some((x) => x === null) || new Set(shas).size > 1) push('B8.collectorSha', 'unverified', shas.some((x) => x === null) ? '수집기 SHA-256 이 없거나 형식이 틀린 기록이 있음: 같은 수집기임을 확인할 수 없음' : `수집기 파일 SHA-256 이 기록마다 다름(${[...new Set(shas)].map((x) => x.slice(0, 8)).join(', ')}…): 서로 다른 수집기의 기록이 섞임`);
  else push('B8.collectorSha', 'pass', '기준 실행·반복 모두 같은 수집기 SHA-256');
  const sigs = all.map(signature);
  const evBad = all.filter((r) => !evidenceOk(runEvidence(r, true))).length;
  if (evBad) push('B8.determinism', 'unverified', `필수 증거가 유효하지 않은 수집 기록 ${evBad}건: 결정성 증거 아님(해시가 같아도 통과 아님)`);
  else push('B8.determinism', sigs.every((s) => s === sigs[0]) ? 'pass' : 'unverified', '같은 HEAD 3회 키·meshLocalHash·localToWorld 동일');
  return V.finish(checks);
}

const list = (a, max = 8) => (a.length > max ? `${a.slice(0, max).join(', ')} 외 ${a.length - max}건` : a.join(', '));

/**
 * P1: 같은 수집기 파일·같은 인자로 변경 후 회귀를 본다. C(수집기 측)가 먼저, 정상일 때만 G(게임 측)를 게임 판정으로 쓴다.
 * 수집기 전체의 신뢰를 잃은 경우(C0~C6)만 G 전체가 미실행이다. 구획·필드 단위 증거 부족은 그 구획·필드만 막고 다른 검사는 계속한다.
 */
function judgeCollisionChangedImpl(base, chg, opts) {
  base = isObj(base) ? base : {}; chg = isObj(chg) ? chg : {}; opts = isObj(opts) ? opts : {};
  const repeats = Array.isArray(opts.repeats) ? opts.repeats : [];
  const checks = [];
  const push = (id, st, reason, n) => checks.push(V.check(id, st, reason, n));
  const colFail = [];
  const evB = runEvidence(base, false), evC = runEvidence(chg, false);
  // ---- C0~C6: 수집기 전체 신뢰. 없는 값끼리는 같지 않다: 양쪽 sha 가 유효할 때만 일치 여부를 말한다 ----
  if (evB.collector.length) colFail.push(['C0.baseCollector', 'unverified', `기준선 ${evB.collector.join('; ')}`]);
  if (evC.collector.length) colFail.push(['C1.collectorSha', 'unverified', `변경 후 ${evC.collector.join('; ')}`]);
  else if (!evB.collector.length && shaOf(chg) !== shaOf(base)) colFail.push(['C1.collectorSha', 'unverified', '수집기 파일 해시가 기준선과 다름']);
  if (!(isObj(chg.access) && chg.access.ok === true)) colFail.push(['C2.access', 'unverified', `접근 경로 해석 실패: ${(isObj(chg.access) && Array.isArray(chg.access.errors) ? chg.access.errors : []).join(',')}`]);
  if (!isObj(chg.args) || !isObj(base.args) || ['underground', 'budget', 'ms'].some((k) => chg.args[k] === undefined || chg.args[k] !== base.args[k])) colFail.push(['C3.args', 'unverified', '수집 인자가 기준선과 다름']);
  if (!(isObj(chg.world) && chg.world.matchesExpected === true)) colFail.push(['C4.world', 'unverified', '대상 월드·면 불일치']);
  if (chg.updateReturned !== true) colFail.push(['C5.updateReturned', 'untriggered', '충돌 갱신 호출·반환 미확인(빌드 증가 0 만으로는 판단하지 않는다)']);
  if (rowsOf(chg).some((r) => isObj(r) && r.readable === false)) colFail.push(['C6.readable', 'unverified', '메시 읽기 불가(수집기가 읽지 못함)']);
  for (const [id, st, why] of colFail) push(id, st, why);
  if (colFail.length) { push('G.*', 'notrun', '선행 조건 실패: 수집기 무효(관찰을 신뢰할 수 없음)'); return V.finish(checks); }

  // ---- G0: ClearCollision 사후 조건. 값이 관찰되지 않았으면 통과도 실패도 아니다 ----
  const after = isObj(chg.clearPost) ? chg.clearPost.countAfterClear : undefined;
  if (!isCount(after)) push('G0.clearPost', 'unverified', 'ClearCollision 사후 공개 개수가 관찰되지 않음(누락·형 오류)');
  else push('G0.clearPost', after === 0 ? 'pass' : 'fail', 'ClearCollision 사후 조건(공개 개수 0)');

  // ---- 관찰 자체가 없음(rows 배열 없음)이면 행 기반 G 는 실행할 수 없다 ----
  if (evC.rowsMissing) push('C8.rows', 'unverified', '변경 후 rows 배열이 없음: 관찰이 수행되지 않음');
  if (evB.rowsMissing) push('C8.baseRows', 'unverified', '기준선 rows 배열이 없음: 비교 기준 없음');
  if (evC.rowsMissing || evB.rowsMissing) { push('G1~G3', 'notrun', '선행 조건 실패: 비교할 행 관찰 없음'); return V.finish(checks); }

  // ---- C8: 실행 기록 수준 필수 증거(예상 키 집합). 게임 측 판정을 막지는 않지만 유효하지 않은 기록을 통과로 읽지 않는다 ----
  if (evC.expected.length) push('C8.runEvidence', 'unverified', `변경 후 실행 기록 증거 무효: ${evC.expected.join('; ')}`);
  if (evB.expected.length || evB.counts.length) push('C8.baseRunEvidence', 'unverified', `기준선 실행 기록 증거 무효: ${[...evB.expected, ...evB.counts].join('; ')}`);
  // ---- C8: 행·필드 단위 필수 증거(키 한정) ----
  const aC = evC.analysis, aB = evB.analysis;
  const bUnkeyed = evB.unkeyed;
  const baseMesh = (a) => a.keyed && a.absent === null;   // 기준선 행은 메시가 있어야 비교 기준이다
  if (evC.rows.length) push('C8.rowEvidence', 'unverified', `변경 후 필수 증거 누락·무효(수집기 계약 위반, 해당 구획·필드만 비교 불가): ${list(evC.rows)}`, evC.rows.length);
  const baseBad = [...evB.rows];
  for (const a of aB) if (a.keyed && a.absent) baseBad.push(`${a.key}:기준선에 ${a.absent === 'collider' ? 'MeshCollider' : 'sharedMesh'} 없음(기준 아님)`);
  for (const k of evB.dups) baseBad.push(`${k}:중복`);
  for (const k of evB.reach) baseBad.push(`${k}:게임에서 만들 수 없는 빌드 인자 조합`);
  if (baseBad.length) push('C8.baseEvidence', 'unverified', `기준선 필수 증거 무효(해당 구획만 비교 불가, 게임 회귀 아님): ${list(baseBad)}`, baseBad.length);

  // C7: 지연 파괴 필터 뒤에도 같은 키가 둘 이상(반복 수집 포함) → 그 키만 원인 미확정
  // r3(P1-2): 최초 기록과 모든 반복 기록에서 같은 검사(같은 실행 안의 행 중복·한 행 count>1). 실행 사이의 같은 키는 중복이 아니다.
  const dupKeys = new Set();
  for (const run of [chg, ...repeats]) for (const k of dupKeysOf(run)) dupKeys.add(k);
  if (dupKeys.size) push('C7.duplicateAfterFilter', 'unattributed', `같은 키 중복(원인 미확정, 재귀속 R-ATTR 필요): ${[...dupKeys].join(', ')}`, dupKeys.size);

  // G1: 개수 일관성. 개수 필드가 없거나 키 없는 행이 있으면 "불일치"가 아니라 "확인 불가"다
  const uniq = new Set(aC.filter((a) => a.keyed).map((a) => a.key));
  const cnt = isObj(chg.counts) ? chg.counts : {};
  const countsOk = COUNT_FIELDS.every((k) => isCount(cnt[k]));
  const consistent = countsOk && evC.unkeyed === 0 && COUNT_FIELDS.every((k) => cnt[k] === uniq.size);   // 유일 키 수 기준: C7 의 중복 객체는 공개 개수·내부 사전에 이중으로 잡히지 않는다
  // r3(P1-3): C7 중복이 있어도 G1 을 무조건 통과로 두지 않는다. C7 은 그 키의 중복만 설명하고, 개수 불일치·확인 불가는 독립적으로 보고한다.
  if (!countsOk) push('G1.countConsistency', 'unverified', '개수 필드(공개 개수·빌드 증가·내부 사전) 누락·무효: 일관성 확인 불가');
  else if (evC.unkeyed > 0) push('G1.countConsistency', 'unverified', `키가 없는 행 ${evC.unkeyed}개: 개수 대조 불가`);
  else push('G1.countConsistency', consistent ? 'pass' : 'unattributed', consistent ? '' : '공개 개수·빌드 증가·내부 사전·키 수 불일치: 원인 미확정(재귀속 R-ATTR 필요)');

  const bmap = new Map();
  for (const a of aB) if (a.keyed && !evB.dups.includes(a.key)) bmap.set(a.key, a);
  const baseKeys = new Set(aB.filter((a) => a.keyed).map((a) => a.key));
  if (baseKeys.size === 0) { push('G2.keys', 'nosample', '기준선 충돌 구획 0'); return V.finish(checks); }
  const keys = new Set([...uniq].filter((k) => !dupKeys.has(k)));
  const missing = [...baseKeys].filter((k) => !keys.has(k) && !dupKeys.has(k)), extra = [...keys].filter((k) => !baseKeys.has(k));
  const inconsistent = !consistent;
  const uncertain = bUnkeyed > 0;   // 기준선에 키 없는 행이 있으면 기준 키 집합을 확정할 수 없다
  const keyStatus = (n, failOk) => (!n ? 'pass' : inconsistent ? 'unattributed' : uncertain ? 'unverified' : failOk ? 'fail' : 'pass');
  push('G2.missingKeys', keyStatus(missing.length, true), inconsistent && missing.length ? '필수 구획 부족이나 개수 불일치로 귀속 불가' : uncertain && missing.length ? '기준선에 키 없는 행이 있어 소실 확정 불가' : `필수 구획 소실: ${missing.join(', ')}`, missing.length);
  push('G2.extraKeys', keyStatus(extra.length, !opts.allowExtra), `기준선에 없던 구획: ${extra.join(', ')}`, extra.length);

  // ---- G3: 구획·필드 단위 독립 비교. 양쪽 유효 값만 정확 일치로 비교하고, 관찰된 부재는 먼저 회귀로 판정한다 ----
  const hit = { collider: [], mesh: [], empty: [] };
  const diff = { meshLocalHash: [], localToWorld: [], vertexCount: [], indexCount: [], full: [], low: [], undergroundArg: [] };
  const skip = { meshLocalHash: [], localToWorld: [], vertexCount: [], indexCount: [], full: [], low: [], undergroundArg: [] };
  const mark = [], markOther = [];
  const COMPARED = ['meshLocalHash', 'localToWorld', 'vertexCount', 'indexCount', ...G7_FIELDS];
  const EQ = { localToWorld: (x, y) => f32s(x) === f32s(y) };
  for (const a of aC) {
    if (!a.keyed || dupKeys.has(a.key)) continue;
    const b = bmap.get(a.key);
    if (!b || !baseMesh(b)) continue;
    const r = a.row;
    if (a.absent === 'collider') { hit.collider.push(a.key); continue; }
    if (a.absent === 'sharedMesh') { hit.mesh.push(a.key); continue; }
    if ((a.st.vertexCount === 'ok' && r.vertexCount === 0) || (a.st.indexCount === 'ok' && r.indexCount === 0)) { hit.empty.push(a.key); continue; }
    for (const [f, k] of a.defects) if (k === 'marker' && !COMPARED.includes(f)) markOther.push(`${a.key}.${f}`);
    for (const f of COMPARED) {
      if (f === 'localToWorld' && opts.allowL2W) continue;
      const sc = a.st[f], sb = b.st[f];
      if (G7_FIELDS.includes(f) && b.unreachable) skip[f].push(a.key);   // 기준선 값이 게임에서 만들 수 없는 조합: 그 키의 G7 은 비교 기준이 아니다(C8.baseEvidence 가 보고)
      else if (sc === 'ok' && sb === 'ok') { if (!(EQ[f] || ((x, y) => x === y))(r[f], b.row[f])) diff[f].push(a.key); }
      else if (sc === 'marker' || sb === 'marker') (G7_FIELDS.includes(f) ? mark : markOther).push(`${a.key}.${f}`);
      else skip[f].push(a.key);   // 누락·형 오류: C8 이 이미 결함으로 보고했다(여기서는 그 필드를 비교하지 않았음만 기록)
    }
  }
  const rep = (id, found, why) => push(id, found.length ? 'fail' : 'pass', found.length ? `${why}: ${list(found)}` : why, found.length);
  rep('G3.meshCollider', hit.collider, 'MeshCollider 누락');
  rep('G3.sharedMesh', hit.mesh, 'sharedMesh=null');
  rep('G3.emptyMesh', hit.empty, '비정상적으로 빈 메시');
  const field = (id, f, why) => {
    const d = diff[f], s = skip[f];
    if (d.length) push(id, 'fail', `${why}: ${list(d)}`, d.length);
    else if (s.length) push(id, 'incomparable', `${why}: 증거 누락·무효로 비교하지 못한 구획 ${list(s)}`, s.length);
    else push(id, 'pass', why, 0);
  };
  field('G3.meshLocalHash', 'meshLocalHash', '로컬 메시 해시 불일치');
  field('G3.localToWorld', 'localToWorld', '변환 행렬만 변경(물리 배치 변경)');
  field('G3.vertexCount', 'vertexCount', '정점 수 불일치');
  field('G3.indexCount', 'indexCount', '인덱스 수 불일치');
  for (const f of G7_FIELDS) { if (diff[f].length) push(`G3.${f}`, 'fail', `구획 빌드 인자 ${f} 가 기준선과 다름: ${list(diff[f])}`, diff[f].length); else if (skip[f].length) push(`G3.${f}`, 'incomparable', `구획 빌드 인자 ${f}: 증거 누락·무효로 비교하지 못한 구획 ${list(skip[f])}`, skip[f].length); }
  if (markOther.length) push('G3.evidenceIncomparable', 'incomparable', `한 쪽에만 있거나 마커인 증거(필드 한정 비교 불가): ${list(markOther)}`, markOther.length);
  if (mark.length) push('G3.g7Incomparable', 'incomparable', `한 쪽에만 있거나 마커인 증거(필드 한정 비교 불가): ${list(mark)}`, mark.length);
  return V.finish(checks);
}

/** A2-15 소유 면: 동굴 빌드 소유 면과 결과가 적용된 월드의 면이 같을 때만 통과. 실제 적용 실증은 T3. */
function checkOwnershipImpl(input) {
  const { ownerFace, appliedToFace } = isObj(input) ? input : {};
  const unknown = (v) => v === undefined || v === null || isMarker(v);
  if (unknown(ownerFace) || unknown(appliedToFace)) return V.finish([V.check('A2-15.owner', 'incomparable', '소유 면 또는 적용 대상 면 미확정')]);
  return V.finish([V.check('A2-15.owner', ownerFace === appliedToFace ? 'pass' : 'fail', ownerFace === appliedToFace ? '' : `면 ${ownerFace} 소유 결과가 면 ${appliedToFace} 월드에 적용됨`)]);
}

const judgeCollisionBaseline = V.guarded('judgeCollisionBaseline', judgeCollisionBaselineImpl);
const judgeCollisionChanged = V.guarded('judgeCollisionChanged', judgeCollisionChangedImpl);
const checkOwnership = V.guarded('checkOwnership', checkOwnershipImpl);
module.exports = { judgeCollisionBaseline, judgeCollisionChanged, checkOwnership, singleRunFacts, GAME };
