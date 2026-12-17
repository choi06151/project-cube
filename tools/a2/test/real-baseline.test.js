// T1 전 실제 Unity 수집 결과(production/evidence/20261217-1520-T1-pre-baseline/raw)를 A2 판정기에 연결한 실데이터 테스트.
// 합성 입력이 아니라 실제 Unity 에서 수집한 원본을 읽는다(증거 폴더가 없으면 실패한다: 실제 데이터 없이 통과로 치지 않는다).
// 반례는 원본의 메모리 복사본에 단일 변경을 가해 만들며 원본 파일은 건드리지 않는다. 기대값은 정본 §3.4.1·§3.4.3·§5.7.2 와 실제 게임 소스에서 정했다.
'use strict';
const test = require('node:test');
const assert = require('node:assert');
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const V = require('../lib/verdict.js');
const Col = require('../lib/collision.js');
const CV = require('../lib/collector-v2.js');
const CMP = require('../lib/compare.js');
const S = require('../lib/schema.js');
const H = require('../lib/hash.js');
const CVT = require('../lib/convert.js');
const T = require('./helpers/cases.js');

const EV = path.join(T.ROOT, 'production/evidence/20261217-1520-T1-pre-baseline');
const RAW = path.join(EV, 'raw');
const POINTS = ['A', 'B', 'C'];
const clone = (o) => JSON.parse(JSON.stringify(o));
const sha = (b) => crypto.createHash('sha256').update(b).digest('hex');
const show = (r) => r.checks.map((c) => `${c.id}:${c.status}${c.n != null ? `(${c.n})` : ''}`).join(' ');
const flip = (h) => (h[0] === '0' ? '1' : '0') + h.slice(1);
const raw = (p, s, n) => CV.readJson(path.join(RAW, `${p}-${s}-${n}.json`));
const sess = (p, k) => [1, 2, 3, 4].map((i) => raw(p, k, `cycle${i}`));
const runs = (p, k) => sess(p, k).map(CV.collisionRunFromRaw);
const p0 = (p, k = 'K1') => { const r = runs(p, k); return Col.judgeCollisionBaseline(r[0], r.slice(1)); };
const p1 = (p, mut, opts) => { const b = runs(p, 'K1')[0], c = clone(runs(p, 'K2')[0]); if (mut) mut(c); return Col.judgeCollisionChanged(b, c, opts || {}); };
const rowKey = (r) => JSON.stringify([r.faceId, r.key, r.count, r.hasCollider, r.sharedMesh, r.readable, r.vertexCount, r.indexCount, r.subMeshCount, r.indexFormat, r.meshLocalHash, r.localToWorld.map(Math.fround), r.full, r.low, r.undergroundArg]);
const table = (r) => r.rows.map(rowKey).join('\n');
const screenRaw = (p, s, i) => { const f = path.join(RAW, `${p}-${s}-screen-${i}.json`); const buf = fs.readFileSync(f); return { j: JSON.parse(buf.toString('utf8').replace(/^﻿/, '')), buf, name: path.basename(f) }; };
const screenObs = (p, s = 'N1', i = 1) => { const x = screenRaw(p, s, i); return CV.screenObservationFromRaw(x.j, x.name, x.buf); };

test('실제 데이터 폴더와 원본 개수: 충돌 수집 60(3점×2세션×(자연 1+강제 4)) + 화면 18(3점×2세션×3회)', () => {
  const files = fs.readdirSync(RAW);
  assert.strictEqual(files.filter((f) => /^[ABC]-K[12]-cycle[1-4]\.json$/.test(f)).length, 24);
  assert.strictEqual(files.filter((f) => /^[ABC]-(N[12]|K[12])-natural-collision\.json$/.test(f)).length, 12);
  assert.strictEqual(files.filter((f) => /^[ABC]-N[12]-screen-[123]\.json$/.test(f)).length, 18);
});

// ---------- P0 B1~B8 (실제 수집) ----------
for (const p of POINTS) for (const k of ['K1', 'K2']) {
  test(`P0 ${p}-${k}: B1~B8 전부 통과(종료 코드 0), 반복 3회와 기준 실행 SHA·키·해시·행렬 동일`, () => {
    const r = p0(p, k);
    assert.strictEqual(r.exit, 0, show(r));
    for (const id of ['B1.access', 'B2.args', 'B3.world', 'B4.clearPost', 'B5.updateReturned', 'B6.formula', 'B6.counts', 'B7.objects', 'B7.evidence', 'B7.g7Reachable', 'B8.determinism', 'B8.collectorSha', 'B8.repeat[0]', 'B8.repeat[1]', 'B8.repeat[2]']) assert.ok(V.has(r, `${id}:pass`), `${id} 통과 기대: ${show(r)}`);
  });
}

// ---------- 결정성·자기 비교 ----------
for (const p of POINTS) {
  test(`결정성 ${p}: 세션 내 4회·K1↔K2 전 필드 동일(9개 구획, covered=true)`, () => {
    const a = sess(p, 'K1'), b = sess(p, 'K2');
    assert.strictEqual(a[0].rows.length, 9); assert.strictEqual(a[0].state.covered, true);
    for (const x of [...a.slice(1), ...b]) assert.strictEqual(table(x), table(a[0]));
  });
  test(`자기 비교 ${p}: 실제 기준선끼리 P1 judgeCollisionChanged 종료 코드 0`, () => {
    const r = p1(p, null, { repeats: runs(p, 'K2').slice(1) });
    assert.strictEqual(r.exit, 0, show(r));
    assert.ok(r.executed >= 10, '게임 측 검사까지 실제로 실행되어야 한다(미실행 통과 금지)');
  });
  test(`해시 교차 검증 ${p}: Unity C# 수집기의 meshLocalHash = 덤프한 정점·인덱스를 JS 기준 구현으로 재계산한 값`, () => {
    const c = raw(p, 'K1', 'cycle1'); let n = 0;
    for (const row of c.rows) {
      const buf = fs.readFileSync(path.join(RAW, `mesh-dumps-${p}`, row.dump));
      const vc = buf.readInt32LE(0), ic = buf.readInt32LE(4); let o = 8; const vertices = [], indices = [];
      for (let i = 0; i < vc; i++) { vertices.push([buf.readInt32LE(o), buf.readInt32LE(o + 4), buf.readInt32LE(o + 8)]); o += 12; }
      for (let i = 0; i < ic; i++) { indices.push(buf.readUInt32LE(o)); o += 4; }
      assert.strictEqual(vc, row.vertexCount); assert.strictEqual(ic, row.indexCount);
      assert.strictEqual(H.meshLocalHashBits({ vertices, indices }), row.meshLocalHash, row.key); n++;
    }
    assert.strictEqual(n, 9);
  });
  test(`low·키 ${p}: 모든 구획 low = 게임 소스 산식(상수 읽기), 16 의 음이 아닌 배수; 자연 충돌 키 = 산식 키`, () => {
    const c = raw(p, 'K1', 'cycle1');
    assert.strictEqual(c.gameConstants.CaveCollisionBucket, Col.GAME.LOW_BUCKET);
    for (const r of c.rows) { assert.strictEqual(r.low, c.derived.wantedLowFromSource); assert.ok(r.low >= 0 && r.low % 16 === 0); assert.strictEqual(r.full, true); assert.strictEqual(r.undergroundArg, true); }
    const nat = raw(p, 'N1', 'natural-collision').natural.entries.map((r) => r.key).sort();
    assert.deepStrictEqual(nat, [...c.expected.formulaKeys].sort());
  });
  test(`기준선 파일 ${p}: baseline/collision·screen 의 sourceRaw SHA-256 이 원본과 일치`, () => {
    for (const [f, rel] of [[`collision-${p}.json`, `${p}-K1-cycle1.json`], [`screen-${p}.json`, `${p}-N1-screen-1.json`]]) {
      const b = JSON.parse(fs.readFileSync(path.join(EV, 'baseline', f), 'utf8'));
      assert.strictEqual(b.sourceRaw.sha256, sha(fs.readFileSync(path.join(RAW, rel))));
    }
  });
}

// ---------- 충돌 반례(실제 기준선 복사본) ----------
const B = 'B';
test('반례: meshLocalHash 1자리 변경 → 1', () => { const r = p1(B, (c) => { c.rows[0].meshLocalHash = flip(c.rows[0].meshLocalHash); }); assert.strictEqual(r.exit, 1); assert.ok(V.has(r, 'G3.meshLocalHash:fail'), show(r)); });
test('반례: localToWorld 한 성분 변경 → 1', () => { const r = p1(B, (c) => { c.rows[2].localToWorld[5] += 0.001; }); assert.strictEqual(r.exit, 1); assert.ok(V.has(r, 'G3.localToWorld:fail'), show(r)); });
test('반례: full 반전 → 1, low +16 → 1, undergroundArg 반전 → 1', () => {
  for (const [mut, id] of [[(c) => { c.rows[0].full = !c.rows[0].full; }, 'G3.full'], [(c) => { c.rows[0].low += 16; }, 'G3.low'], [(c) => { c.rows[0].undergroundArg = !c.rows[0].undergroundArg; }, 'G3.undergroundArg']]) {
    const r = p1(B, mut); assert.strictEqual(r.exit, 1, show(r)); assert.ok(V.has(r, `${id}:fail`), show(r));
  }
});
test('반례: 구획 소실(개수 일관) → 1, 개수 불일치 소실 → 원인 미확정 2', () => {
  const a = p1(B, (c) => { c.rows.pop(); c.counts = { chunkCount: 8, buildsDelta: 8, registryCount: 8 }; }); assert.strictEqual(a.exit, 1); assert.ok(V.has(a, 'G2.missingKeys:fail'), show(a));
  const b = p1(B, (c) => { c.rows.pop(); }); assert.strictEqual(b.exit, 2); assert.ok(V.has(b, 'G1.countConsistency:unattributed'), show(b));
});
test('반례: 수집기 SHA-256 불일치 → 2, 게임 측 검사 미실행', () => { const r = p1(B, (c) => { c.collector.sha = flip(c.collector.sha); }); assert.strictEqual(r.exit, 2); assert.ok(V.has(r, 'C1.collectorSha:unverified') && V.has(r, 'G.*:notrun'), show(r)); });
test('반례: 같은 키 행 중복 → C7 원인 미확정 2', () => { const r = p1(B, (c) => { c.rows.push(clone(c.rows[0])); }); assert.strictEqual(r.exit, 2); assert.ok(V.has(r, 'C7.duplicateAfterFilter:unattributed'), show(r)); });
test('반례: 필수 증거 누락(미검증 2) + 다른 구획의 독립 회귀 동시 → 1 보존', () => {
  const r = p1(B, (c) => { delete c.rows[0].meshLocalHash; c.rows[1].localToWorld[3] += 1; });
  assert.strictEqual(r.exit, 1, show(r)); assert.ok(V.has(r, 'C8.rowEvidence:unverified') && V.has(r, 'G3.localToWorld:fail'), show(r));
});
test('반례: UpdateCollision 반환 미확인 → 미발동 2(빌드 증가가 정상이어도), 월드 불일치 → 2', () => {
  const a = p1(B, (c) => { c.updateReturned = false; }); assert.strictEqual(a.exit, 2); assert.ok(V.has(a, 'C5.updateReturned:untriggered'), show(a));
  const b = p1(B, (c) => { c.world.matchesExpected = false; }); assert.strictEqual(b.exit, 2); assert.ok(V.has(b, 'C4.world:unverified'), show(b));
});
test('P0 반례: 반복 3회차 해시 변경·반복 수집기 SHA 다름·low=1·반복 2회뿐 → 각각 2', () => {
  const cases = [
    [(run, reps) => { reps[2].rows[0].meshLocalHash = flip(reps[2].rows[0].meshLocalHash); }, 'B8.determinism'],
    [(run, reps) => { reps[1].collector.sha = flip(reps[1].collector.sha); }, 'B8.collectorSha'],
    [(run) => { run.rows[0].low = 1; }, 'B7.g7Reachable'],
    [(run, reps) => { reps.pop(); }, 'B8.determinism'],
  ];
  for (const [mut, id] of cases) { const r = runs(B, 'K1').map(clone); const run = r[0], reps = r.slice(1); mut(run, reps); const res = Col.judgeCollisionBaseline(run, reps); assert.strictEqual(res.exit, 2, show(res)); assert.ok(V.has(res, `${id}:unverified`), show(res)); }
});

// ---------- 수집기 식별·원본 구조 ----------
test('기록된 모든 수집기 SHA-256 = 현재 수집기 파일의 SHA-256 (실행된 바이트)', () => {
  const dir = path.join(T.ROOT, 'tools/collectors');
  const want = { 'collision-raw/1': sha(fs.readFileSync(path.join(dir, 'collision-collector.cs'))), 'screen-raw/2': sha(fs.readFileSync(path.join(dir, 'screen-collector.cs'))) };
  let n = 0;
  for (const f of fs.readdirSync(RAW)) {
    if (!/^[ABC]-.*\.json$/.test(f) || /^(meta|ready|console)/.test(f)) continue;
    const j = CV.readJson(path.join(RAW, f)); assert.ok(want[j.schema], `${f}: 알 수 없는 스키마 ${j.schema}`); assert.strictEqual(j.collector.sha, want[j.schema], f); n++;
  }
  assert.strictEqual(n, 54);
});
test('변환기 입력 가드: 자연 관찰(mode=observe)·다른 스키마는 거부한다', () => {
  assert.throws(() => CV.collisionRunFromRaw(raw('B', 'K1', 'natural-collision')), /강제 수집 기록이 아님/);
  assert.throws(() => CV.collisionRunFromRaw({ schema: 'x' }), /collision-raw\/1/);
  assert.throws(() => CV.screenObservationFromRaw({ schema: 'x' }, 'f', Buffer.alloc(0)), /screen-raw\/2/);
});

// ---------- 화면 ----------
for (const p of POINTS) {
  test(`화면 ${p}: 6회 수집(N1·N2 각 3회) 청크 144개 전 필드 동일, observation/1 검증 통과, 자기 비교 0`, () => {
    const all = [...[1, 2, 3].map((i) => screenRaw(p, 'N1', i)), ...[1, 2, 3].map((i) => screenRaw(p, 'N2', i))];
    const sig = (x) => JSON.stringify(x.j.chunks.map((c) => [c.key, c.storedSig, c.recomputedSig, c.verts, c.tris, c.vhash, c.fullHash, c.localToWorld.map(Math.fround), c.subMeshRangesHash, c.materials, c.subMeshes]));
    assert.strictEqual(all[0].j.chunks.length, 144);
    for (const x of all) assert.strictEqual(sig(x), sig(all[0]));
    const obs = all.map((x) => CV.screenObservationFromRaw(x.j, x.name, x.buf));
    for (const o of obs) { assert.strictEqual(o.source.kind, 'collector-v2'); const v = S.validateObservation(o, { chunkSpec: 'NEW' }); assert.ok(v.ok, JSON.stringify(v.defects)); }
    for (const o of obs.slice(1)) assert.strictEqual(CMP.compareObservations(obs[0], o, { spec: 'chunksNew' }).exit, 0);
  });
  test(`화면 ${p}: 기존 관찰 의미 보존 — T0 r2 원본과 같은 상태의 청크·표본 비교가 0`, () => {
    const st = { A: 'A-entrance-natural', B: 'B0-natural-on', C: 'C0-natural-on' }[p];
    const t0 = CVT.convertT0File(path.join(T.ROOT, 'production/evidence/20261217-094105-T0-r2/raw', `r2b-${st}-before.json`)), o = screenObs(p);
    assert.strictEqual(CMP.compareObservations(t0, o, { spec: 'chunksT0' }).exit, 0);
    assert.strictEqual(CMP.compareObservations(t0, o, { spec: 'samples' }).exit, 0);
  });
}
test('화면 반례: localToWorld 변경 → 1, subMeshRangesHash 변경 → 1, vhash 만 변경 → 미검증 2', () => {
  const base = screenObs('B');
  const run = (mut) => { const c = clone(base); mut(c); return CMP.compareObservations(base, c, { spec: 'chunksNew' }); };
  const a = run((c) => { c.chunks[5].f.localToWorld[13] += 0.5; }); assert.strictEqual(a.exit, 1); assert.ok(V.has(a, 'S7.values.mismatch:fail'), show(a));
  const b = run((c) => { c.chunks[7].f.subMeshRangesHash = flip(c.chunks[7].f.subMeshRangesHash); }); assert.strictEqual(b.exit, 1); assert.ok(V.has(b, 'S7.values.mismatch:fail'), show(b));
  const d = run((c) => { c.chunks[4].f.vhash += 1; }); assert.strictEqual(d.exit, 2); assert.ok(V.has(d, 'S7.vhashContradiction:unverified'), show(d));
});
test('화면 반례: 필수 증거 누락(subMeshRangesHash 삭제, 2) + 다른 청크 localToWorld 변경 → 1 보존; 청크 소실 → 1', () => {
  const base = screenObs('B');
  const c = clone(base); delete c.chunks[1].f.subMeshRangesHash; c.chunks[11].f.localToWorld[12] += 2;
  const r = CMP.compareObservations(base, c, { spec: 'chunksNew' }); assert.strictEqual(r.exit, 1); assert.ok(V.has(r, 'S2.chg.fieldMissing:unverified') && V.has(r, 'S7.values.mismatch:fail'), show(r));
  const d = clone(base); d.chunks.splice(10, 1); const r2 = CMP.compareObservations(base, d, { spec: 'chunksNew' }); assert.strictEqual(r2.exit, 1); assert.ok(V.has(r2, 'S5.lost:fail'), show(r2));
});
