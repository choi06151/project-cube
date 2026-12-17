// A2-E 오버레이(A2-21)·가시성 7개념(A2-7·30)·변환기 면(A2-24 CV)·호출 관찰(A2-8). 기대값은 정본 §5.1.1·§5.7.1 G8·A1 verdict-matrix(OV1~5, CV1~2)에서 정했다.
'use strict';
const test = require('node:test');
const assert = require('node:assert');
const fs = require('node:fs');
const path = require('node:path');
const T = require('./helpers/cases.js');
const O = require('../lib/overlay.js');
const VIS = require('../lib/visibility.js');
const CALL = require('../lib/callobs.js');

const R2 = path.join(T.ROOT, 'production/evidence/20261217-094105-T0-r2');
const ovRaw = (s) => JSON.parse(fs.readFileSync(path.join(R2, 'captures/overlay', `r2b-${s}-overlay.json`), 'utf8').replace(/^﻿/, ''));
const show = (r) => r.checks.map((c) => `${c.id}:${c.status}`);

test('OV1 실제 C0 오버레이 46개 = present 46개', () => { const r = O.checkOverlay(T.REFS.C0, ovRaw('C0-natural-on')); assert.strictEqual(r.exit, 0); });
test('OV4 실제 A 오버레이 51개', () => { assert.strictEqual(O.checkOverlay(T.REFS.A, ovRaw('A-entrance-natural')).exit, 0); });
test('OV2 noFloor ID 를 포함 → 2', () => {
  const ov = ovRaw('C0-natural-on'); ov.projected.push({ id: 'cave0_2', kind: 'cave-floor', px: 0, py: 0, inFrustum: false });
  const r = O.checkOverlay(T.REFS.C0, ov); assert.strictEqual(r.exit, 2); assert.ok(show(r).includes('OV1.idSet:unverified'));
});
test('OV3 present ID 를 빠뜨림 → 2', () => { const ov = ovRaw('C0-natural-on'); ov.projected = ov.projected.slice(1); assert.strictEqual(O.checkOverlay(T.REFS.C0, ov).exit, 2); });
test('OV5 하단 원점으로 뒤집힌 py → 2', () => {
  const ov = ovRaw('B0-natural-on'); ov.projected[3].py = ov.height - ov.projected[3].py;
  const r = O.checkOverlay(T.REFS.B0, ov); assert.strictEqual(r.exit, 2); assert.ok(show(r).includes('OV2.pixel:unverified'));
});
test('±0.05 허용: 정확한 환산값에서 0.04 어긋남 통과, 0.2 어긋남 2', () => {
  const exact = (d) => { const ov = ovRaw('B0-natural-on'); const p = ov.projected[2]; const s = T.REFS.B0.samples.find((x) => x.id === p.id); p.px = s.vis.viewport[0] * ov.width + d; p.py = (1 - s.vis.viewport[1]) * ov.height; return ov; };
  assert.strictEqual(O.checkOverlay(T.REFS.B0, exact(0.04)).exit, 0);
  assert.strictEqual(O.checkOverlay(T.REFS.B0, exact(0.2)).exit, 2);
});
test('A2-21 실제 9상태 오버레이 439개 전부 px=vx·W, py=(1−vy)·H 재계산 일치(원본 snapshot 에서 독립 재계산)', () => {
  const files = fs.readdirSync(path.join(R2, 'captures/overlay')).filter((f) => /^r2b-.*-overlay\.json$/.test(f));
  assert.strictEqual(files.length, 9);
  let total = 0, bad = 0;
  for (const f of files) {
    const ov = JSON.parse(fs.readFileSync(path.join(R2, 'captures/overlay', f), 'utf8').replace(/^﻿/, ''));
    const snap = JSON.parse(fs.readFileSync(path.join(R2, 'raw', `${f.replace('-overlay.json', '')}-before.json`), 'utf8').replace(/^﻿/, ''));
    const byId = new Map(snap.samples.map((s) => [s.id, s]));
    for (const p of ov.projected) {
      total++; const s = byId.get(p.id);
      const px = s.viewport[0] * ov.width, py = (1 - s.viewport[1]) * ov.height;
      if (Math.abs(px - p.px) > 0.05 + 1e-9 || Math.abs(py - p.py) > 0.05 + 1e-9) bad++;
    }
  }
  assert.strictEqual(total, 439); assert.strictEqual(bad, 0);
});
test('A2-21 해상도 혼용: 오버레이 width/height 가 capture.renderW/H 와 다르면 2', () => {
  const ov = ovRaw('B0-natural-on'); ov.width = 1920; ov.height = 1080;
  const r = O.checkOverlay(T.REFS.B0, ov); assert.strictEqual(r.exit, 2); assert.ok(show(r).includes('OV3.resolution:unverified'));
});
test('A2-21 ring↔PNG 연결 불명 → 픽셀 비교는 비교 불가 2, 연결 정보가 있으면 통과', () => {
  assert.strictEqual(O.checkPixelLink(T.REFS.B0.capture).exit, 2);
  const c = { ...T.REFS.B0.capture, renderFrame: 1234, imageW: 1280, imageH: 720 };
  assert.strictEqual(O.checkPixelLink(c).exit, 0);
  assert.strictEqual(O.checkPixelLink({ ...c, imageW: 1920 }).exit, 2);
});
test('HO-31 다중 면 같은 ID: (faceId,id) 복합 키로 짝지음', () => {
  const o = T.multi ? null : null; void o;
  const obs = T.clone(T.REFS.B0); T.apply(obs, [{ op: 'cloneFace', from: '0,0,-1', to: '0,0,1' }, { op: 'scope', observedFaces: ['0,0,-1', '0,0,1'], activeFace: '0,0,-1' }]);
  const ov = ovRaw('B0-natural-on'); const base = ov.projected.map((p) => ({ ...p, faceId: '0,0,-1' }));
  ov.projected = base.concat(base.map((p) => ({ ...p, faceId: '0,0,1' })));
  assert.strictEqual(O.checkOverlay(obs, ov).exit, 0);
  const missingB = { ...ov, projected: base }; // 면 B 항목이 없음 → 부족
  assert.strictEqual(O.checkOverlay(obs, missingB).exit, 2);
  const noFace = { ...ov, projected: ov.projected.map(({ faceId, ...p }) => p) }; // 다중 면에서 면 표기 없음 → 귀속 불가
  assert.strictEqual(O.checkOverlay(obs, noFace).exit, 2);
});

test('CV1 변환기가 T0 면을 법선 (0,0,−1)로 채움 → 0', () => { assert.strictEqual(O.checkConverterFace(T.REFS.B0).exit, 0); });
test('CV2 viewUp(0,1,0)을 face 로 복사 → 1', () => {
  const bad = T.clone(T.REFS.B0); bad.face.normal = [0, 1, 0]; bad.scope.activeFace = '0,1,0'; bad.scope.observedFaces = ['0,1,0'];
  const r = O.checkConverterFace(bad); assert.strictEqual(r.exit, 1); assert.ok(show(r).includes('CV1.viewUpNotFace:fail'));
});
test('CV 모든 실제 T0 변환 결과(15)가 viewUp 복사 아님', () => {
  const C = require('../lib/convert.js');
  for (const f of C.t0Files(T.ROOT)) { const o = C.convertT0File(f.path); assert.strictEqual(O.checkConverterFace(o).exit, 0, f.path); }
});
test('CV scope.activeFace 와 face.normal 이 서로 다르면 미검증 2', () => {
  const o = T.clone(T.REFS.B0); o.scope.activeFace = '0,0,1'; o.scope.observedFaces = ['0,0,1'];
  assert.strictEqual(O.checkConverterFace(o).exit, 2);
});

// ---- 가시성 7개념(A2-7) ----
const vis = (b, c, opts) => VIS.compareVisibility(b, c, opts);
const one = (mut) => { const o = T.clone(T.REFS.B0); o.samples = o.samples.filter((r) => r.id === 'cave-2_-2'); o.chunks = o.chunks.slice(0, 3); if (mut) mut(o); return o; };
const st = (r, id) => r.checks.find((c) => c.id === id).status;
test('A2-7 동일 관찰: 개념 1~6 pass, 7 은 픽셀 비교 요청 없으면 미실행', () => {
  const r = vis(one(), one()); assert.strictEqual(r.exit, 0);
  for (const id of ['VIS1.presence', 'VIS2.chunkMesh', 'VIS3.meshDist', 'VIS4.frustum', 'VIS5.occluders', 'VIS6.renderer']) assert.strictEqual(st(r, id), 'pass', id);
  assert.strictEqual(st(r, 'VIS7.screenId'), 'notrun');
});
test('A2-7 개념별 독립: meshDist 만 바뀌면 VIS3 만 fail', () => {
  const r = vis(one(), one((o) => { o.samples[0].vis.meshDist += 1; }));
  assert.strictEqual(r.exit, 1); assert.deepStrictEqual(r.checks.filter((c) => c.status === 'fail').map((c) => c.id), ['VIS3.meshDist']);
});
test('A2-7 inFrustum 변경(viewport 와 함께) → VIS4 fail 만', () => {
  const r = vis(one(), one((o) => { o.samples[0].vis.viewport = [2, 0.5, 5]; o.samples[0].vis.inFrustum = false; }));
  assert.deepStrictEqual(r.checks.filter((c) => c.status === 'fail').map((c) => c.id), ['VIS4.frustum']);
});
test('A2-7 geomOccluders: 정수 차이 fail, notMeasured↔0 은 비교 불가 2(0 과 구분)', () => {
  const r1 = vis(one(), one((o) => { o.samples[0].vis.geomOccluders += 1; })); assert.strictEqual(st(r1, 'VIS5.occluders'), 'fail');
  const NM = { status: 'notMeasured', reason: '픽스처' };
  const r2 = vis(one((o) => { o.samples[0].vis.geomOccluders = NM; }), one((o) => { o.samples[0].vis.geomOccluders = 0; }));
  assert.strictEqual(st(r2, 'VIS5.occluders'), 'incomparable'); assert.strictEqual(r2.exit, 2);
});
test('A2-7 양쪽 모두 notMeasured 인 행만 있으면 그 개념은 비교 불가(0 건 비교를 통과로 세지 않음)', () => {
  const NM = { status: 'notMeasured', reason: '픽스처' };
  const m = (o) => { o.samples[0].vis.geomOccluders = NM; };
  assert.strictEqual(st(vis(one(m), one(m)), 'VIS5.occluders'), 'incomparable');
});
test('A2-7 렌더러 상태(청크 rendererEnabled)·청크 메시 존재 각각 독립 fail', () => {
  const r = vis(one(), one((o) => { o.chunks[0].x.rendererEnabled = !o.chunks[0].x.rendererEnabled; })); assert.deepStrictEqual(r.checks.filter((c) => c.status === 'fail').map((c) => c.id), ['VIS6.renderer']);
  const r2 = vis(one(), one((o) => { o.samples[0].vis.chunkExists = !o.samples[0].vis.chunkExists; })); assert.strictEqual(st(r2, 'VIS2.chunkMesh'), 'fail');
});
test('A2-7 표본 존재(presence) 변화 → VIS1 fail', () => {
  const r = vis(one(), one((o) => T.apply(o, [{ op: 'presence', id: 'cave-2_-2', to: 'noFloor' }]))); assert.strictEqual(st(r, 'VIS1.presence'), 'fail');
});
test('A2-7 개념 혼합 보고 금지: 두 개념이 동시에 바뀌면 각각 fail 로 따로 보고', () => {
  const r = vis(one(), one((o) => { o.samples[0].vis.meshDist += 1; o.samples[0].vis.geomOccluders += 1; }));
  assert.deepStrictEqual(r.checks.filter((c) => c.status === 'fail').map((c) => c.id).sort(), ['VIS3.meshDist', 'VIS5.occluders']);
});
test('A2-7 개념 7: 픽셀 비교 요청 + 연결 불명 → 비교 불가 2, 연결 확인되면 미실행이 아니라 pass(픽셀 일치 입력)', () => {
  const r = vis(one(), one(), { pixelCompare: true }); assert.strictEqual(st(r, 'VIS7.screenId'), 'incomparable');
  const ok = { ...T.REFS.B0.capture, renderFrame: 7, imageW: 1280, imageH: 720 };
  const b = one((o) => { o.capture = ok; }), c = one((o) => { o.capture = ok; });
  assert.strictEqual(st(vis(b, c, { pixelCompare: true, pixelDiffCount: 0 }), 'VIS7.screenId'), 'pass');
  assert.strictEqual(st(vis(b, c, { pixelCompare: true, pixelDiffCount: 3 }), 'VIS7.screenId'), 'fail');
});

// ---- A2-30 가시성 스키마 단독(센티널·비유한·재계산) ----
test('A2-30 viewport 화면 밖(x,y)·z≤0 도 유한 실수면 정상, 센티널 −1·NaN 은 거부', () => {
  const mk = (v) => ({ viewport: v.viewport, inFrustum: v.inFrustum, geomOccluders: v.geomOccluders ?? 1, meshDist: v.meshDist ?? 1 });
  assert.strictEqual(VIS.checkVisSchema(mk({ viewport: [3, -2, 5], inFrustum: false })).exit, 0);
  assert.strictEqual(VIS.checkVisSchema(mk({ viewport: [0.5, 0.5, -4], inFrustum: false })).exit, 0);
  assert.strictEqual(VIS.checkVisSchema(mk({ viewport: [0.5, 0.5, 4], inFrustum: true, geomOccluders: -1 })).exit, 2);
  assert.strictEqual(VIS.checkVisSchema(mk({ viewport: [0.5, 'NaN', 4], inFrustum: false })).exit, 1);
  assert.strictEqual(VIS.checkVisSchema(mk({ viewport: [0.5, 0.5, 4], inFrustum: false })).exit, 2); // 재계산은 true
  assert.strictEqual(VIS.checkVisSchema(mk({ viewport: [0.5, 0.5, 4], inFrustum: true, geomOccluders: { status: 'notMeasured', reason: 'x' } })).exit, 0);
});

// ---- A2-8 호출 관찰 픽스처 ----
const base = { triggerMet: true, required: ['MeshApi.BuildChunk'], observed: ['MeshApi.BuildChunk', 'Other'], forbidden: ['ScreenApi.Build'] };
test('A2-8 정상 발동 + 필수 호출 관찰 → 0', () => { assert.strictEqual(CALL.judgeCallObservation(base).exit, 0); });
test('A2-8 정상 발동 후 필수 호출 없음 → 1', () => { assert.strictEqual(CALL.judgeCallObservation({ ...base, observed: ['Other'] }).exit, 1); });
test('A2-8 충돌 분기가 화면 API 호출(금지 호출 관찰) → 1', () => { assert.strictEqual(CALL.judgeCallObservation({ ...base, observed: ['MeshApi.BuildChunk', 'ScreenApi.Build'] }).exit, 1); });
test('A2-8 발동 입력 미확보 → 미발동 2(호출 없음을 1 로 단정하지 않음)', () => {
  const r = CALL.judgeCallObservation({ ...base, triggerMet: false, observed: [] }); assert.strictEqual(r.exit, 2); assert.ok(show(r).includes('CALL1.triggered:untriggered'));
});
test('A2-8 기준선 자체 결함(중복·NaN) → 비교 불가 2', () => { assert.strictEqual(CALL.judgeCallObservation({ ...base, baselineDefect: 'dup' }).exit, 2); });
test('A2-8 빌드 증가 0 단독은 어떤 판정도 내리지 않는다(호출 관찰 없음 → 미검증 2)', () => {
  const r = CALL.judgeCallObservation({ triggerMet: true, required: base.required, observed: undefined, forbidden: [], buildsDelta: 0 }); assert.strictEqual(r.exit, 2);
});
test('A2-8 미발동이어도 금지 호출이 관찰되면 독립 사실로 1', () => {
  assert.strictEqual(CALL.judgeCallObservation({ ...base, triggerMet: false, observed: ['ScreenApi.Build'] }).exit, 1);
});
