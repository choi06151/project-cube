// A2-C(A2-10·17·19·24·33) T0 원본 → observation/1 변환기 테스트. 기대값은 정본 §5.1.2·§5.7.1·§5.7.4 오라클에서 정했다.
'use strict';
const test = require('node:test');
const assert = require('node:assert');
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const C = require('../lib/convert.js');
const S = require('../lib/schema.js');

const ROOT = path.resolve(__dirname, '../../..');
const STATES = ['A-entrance-natural', 'B0-natural-on', 'B1-off', 'B2-on', 'B3-off', 'C0-natural-on', 'C1-off', 'C2-on', 'C3-off'];
const R1 = ['a-off-settled', 'a-off-switch', 'b-on-settled', 'b-on-switch', 'c-off-settled', 'c-off-switch'];
const sha = (f) => crypto.createHash('sha256').update(fs.readFileSync(f)).digest('hex');
const files = C.t0Files(ROOT);

test('T0 원본 15개 경로가 열거되고 모두 존재한다', () => {
  assert.strictEqual(files.length, 15);
  for (const f of files) assert.ok(fs.existsSync(f.path), f.path);
  assert.strictEqual(files.filter((f) => f.kind === 't0-r2').length, 9);
  assert.strictEqual(files.filter((f) => f.kind === 't0-r1').length, 6);
});

const all = files.map((f) => ({ f, obs: C.convertT0File(f.path) }));

test('스키마: 변환 결과 15/15 가 observation/1 스키마를 통과', () => {
  for (const { f, obs } of all) {
    const v = S.validateObservation(obs, { chunkSpec: 'T0' });
    assert.deepStrictEqual(v.defects, [], path.basename(f.path));
  }
});

test('오라클 41건(정본 §5.7.4)', () => {
  const r2 = Object.fromEntries(all.filter((x) => x.f.kind === 't0-r2').map((x) => [x.f.state, x.obs]));
  const r1 = all.filter((x) => x.f.kind === 't0-r1').map((x) => x.obs);
  let n = 0; const eq = (got, want, msg) => { n++; assert.deepStrictEqual(got, want, msg); };
  for (const s of STATES) {
    const o = r2[s], c = s.startsWith('C');
    eq(o.samples.length, 51, `${s} ID 수`);
    eq(o.samples.filter((x) => x.presence === 'present').length, c ? 46 : 51, `${s} present`);
    eq(o.samples.filter((x) => x.presence === 'noFloor').length, c ? 5 : 0, `${s} noFloor`);
    eq(o.chunks.length, 144, `${s} 청크`);
  }
  eq(STATES.reduce((a, s) => a + r2[s].samples.filter((x) => x.presence === 'present').length, 0), 439, 'present 좌표 합');
  eq(r2['C0-natural-on'].samples.filter((x) => x.presence === 'noFloor').map((x) => x.id).sort(), ['cave-2_2', 'cave0_2', 'cave2_-2', 'cave2_0', 'cave2_2'].sort(), 'noFloor ID');
  eq([...new Set(STATES.filter((s) => s.startsWith('C')).flatMap((s) => r2[s].samples.filter((x) => x.presence === 'noFloor').map((x) => x.noFloorReason)))], ['column'], 'noFloor 사유');
  eq(r1.map((o) => o.samples.length), [25, 25, 25, 25, 25, 25], 'r1 표본 수');
  eq(r1.map((o) => o.chunks.length), [144, 144, 144, 144, 144, 144], 'r1 서명 수');
  assert.strictEqual(n, 41);
});

test('면: derived 로 채우고 collected 로 표시하지 않으며 viewUp 을 면 법선에 대입하지 않는다(A2-24, CV2)', () => {
  for (const { obs } of all) {
    assert.deepStrictEqual(obs.face.normal, [0, 0, -1]);
    assert.strictEqual(obs.face.index, 4);
    assert.strictEqual(obs.face.source, 'derived');
    assert.ok(obs.face.evidence.length >= 2);
    assert.deepStrictEqual(obs.scope.observedFaces, ['0,0,-1']);
    assert.strictEqual(obs.scope.activeFace, '0,0,-1');
    assert.strictEqual(obs.scope.mode, 'single');
    assert.deepStrictEqual(obs.fixed.rotationHistory.value, []);
    assert.strictEqual(obs.fixed.rotationHistory.status, 'derived');
    assert.ok(Array.isArray(obs.face.viewUp));
    assert.notDeepStrictEqual(obs.face.viewUp.map(Math.round), obs.face.normal, 'viewUp 은 normal 이 아니다');
    assert.ok(obs.samples.every((r) => r.faceId === '0,0,-1'));
  }
});

test('원본에 없는 값은 명시 마커(notCollected)이며 임의 기본값이 아니다(A2-19)', () => {
  const r1 = all.find((x) => x.f.kind === 't0-r1').obs, r2 = all.find((x) => x.f.state === 'B0-natural-on').obs;
  const mk = (v) => v && v.status === 'notCollected';
  assert.ok(mk(r1.chunks[0].f.fullHash) && mk(r1.chunks[0].f.vhash));
  assert.ok(mk(r2.chunks[0].f.localToWorld) && mk(r2.chunks[0].f.subMeshRangesHash), 'T0 에 없는 화면 확장 필드');
  assert.ok(mk(r1.samples[0].f['logic.column']) && mk(r1.samples[0].f['logic.surfaceH']));
  assert.ok(mk(r1.snapshotCamera) && mk(r1.timeScale), 'r1 은 카메라 행렬·timeScale 미수집');
  assert.ok(!mk(r2.snapshotCamera) && r2.snapshotCamera.view.length === 16 && r2.snapshotCamera.proj.length === 16);
  assert.ok(mk(r1.ready.jobActive) && r1.ready.chunkCount === 144, 'r1 ready 는 chunkCount 만');
  assert.strictEqual(r2.ready.settled, true, 'settled 는 파생');
  assert.ok(mk(r2.capture.renderFrame), 'ring↔PNG 연결 불명');
  // 3.1.1 의미 키: 다른 키로 채우지 않는다
  for (const k of ['isUnderRoof', 'isSunk', 'inCaveSpace', 'needsFullCollision', 'seeThrough', 'arrivalReady']) assert.ok(mk(r2.stateKeys[k]), k);
  assert.strictEqual(typeof r2.stateKeys.legacyCovered, 'boolean');
  assert.strictEqual(typeof r2.stateKeys.worldCutawayActive, 'boolean');
});

test('센티널 -1 은 observation/1 에 없다(geomOccluders → notMeasured, 사유 보존)', () => {
  let sentinel = 0, notMeasured = 0;
  for (const { obs } of all) for (const r of obs.samples) if (r.vis) {
    if (r.vis.geomOccluders === -1 || r.vis.meshDist === -1) sentinel++;
    if (r.vis.geomOccluders && r.vis.geomOccluders.status === 'notMeasured') { notMeasured++; assert.ok(r.vis.geomOccluders.reason); }
  }
  assert.strictEqual(sentinel, 0);
  assert.ok(notMeasured > 0, '원본 far-terrain 의 -1 은 notMeasured 로 바뀐다');
});

test('고정 조건·청크 파생값: seed/slot/anchor, near=stored&3·passage=stored>>2, stored==recomputed', () => {
  const o = all.find((x) => x.f.state === 'B2-on').obs;
  assert.strictEqual(o.fixed.seed, 1900592945);
  assert.strictEqual(o.fixed.slotId, 6);
  for (const c of o.chunks) {
    assert.strictEqual(c.sig.near, c.sig.storedSig >= 0 ? c.sig.storedSig & 3 : -1);
    assert.strictEqual(c.sig.passage, c.sig.storedSig >= 0 ? c.sig.storedSig >> 2 : -1);
    assert.strictEqual(c.sig.recomputedSig, c.sig.storedSig);
  }
});

test('수집 표지: 정상 원본은 ok/complete, 소스 해시와 종류가 기록된다', () => {
  for (const { f, obs } of all) {
    assert.deepStrictEqual([obs.collection.status, obs.collection.complete], ['ok', true]);
    assert.strictEqual(obs.schema, 'observation/1');
    assert.strictEqual(obs.source.sha256[0], sha(f.path));
    assert.strictEqual(obs.source.kind, f.kind);
  }
});

test('깨진·불완전 원본은 collection=error(미검증 2 의 입력), 임의로 채우지 않는다', () => {
  const cut = C.convertText('{"label":"x","samples":[', 'broken.json', 't0-r2');
  assert.strictEqual(cut.collection.status, 'error');
  assert.ok(cut.collection.errors.length >= 1);
  const noSamples = C.convertText(JSON.stringify({ label: 'x', explorer: { seed: 1 }, ready: {}, chunks: [] }), 'nosamples.json', 't0-r2');
  assert.strictEqual(noSamples.collection.status, 'error');
  const empty = C.convertText('', 'empty.json', 't0-r2');
  assert.strictEqual(empty.collection.status, 'error');
});

test('원본은 읽기 전용: 변환 전후 해시 동일', () => {
  const before = files.map((f) => sha(f.path));
  for (const f of files) C.convertT0File(f.path);
  assert.deepStrictEqual(files.map((f) => sha(f.path)), before);
});

test('A2-10: r2.1 원본 해시 18개가 모두 일치한다', () => {
  const r = C.verifySourceHashes(path.join(ROOT, 'production/evidence/20261217-104014-T0-r2.1/raw-ref/r2-source-hashes.txt'), ROOT);
  assert.strictEqual(r.total, 18);
  assert.strictEqual(r.ok, 18);
  assert.deepStrictEqual(r.bad, []);
});

test('A2-10: 해시 불일치·파일 부재는 비교 불가(2) 사유로 보고된다', () => {
  const tmp = path.join(require('node:os').tmpdir(), `h-${process.pid}.txt`);
  fs.writeFileSync(tmp, `${'0'.repeat(64)}  production/evidence/20261217-094105-T0-r2/raw/r2p1-h7.json\n${'1'.repeat(64)}  production/evidence/none/missing.json\n`);
  const r = C.verifySourceHashes(tmp, ROOT);
  assert.strictEqual(r.ok, 0);
  assert.deepStrictEqual(r.bad.map((b) => b.reason).sort(), ['mismatch', 'missing']);
});

test('A2-17: r1 screen/screenH1 ≡ r2 display/displayH1 (같은 이름이 같은 공간), canonical 은 별개 공간', () => {
  const r1 = C.convertT0File(files.find((f) => f.kind === 't0-r1').path);
  const row = r1.samples[0];
  assert.ok(Array.isArray(row.f['coords.display']) && Array.isArray(row.f['coords.canonical']));
  assert.notDeepStrictEqual(row.f['coords.display'], row.f['coords.canonical'], 'display ≠ canonical(침하 열)');
  assert.throws(() => C.mapSpaceName('unknownSpace'), /알 수 없는 공간/);
  assert.strictEqual(C.mapSpaceName('screen'), 'coords.display');
  assert.strictEqual(C.mapSpaceName('display'), 'coords.display');
  assert.strictEqual(C.mapSpaceName('canonical'), 'coords.canonical');
  assert.strictEqual(C.mapSpaceName('world'), 'coords.unityWorld');
  assert.strictEqual(C.mapSpaceName('screenH1'), 'coords.displayH1');
});
