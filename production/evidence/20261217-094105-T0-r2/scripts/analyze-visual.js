// T0 r2 시각/표본 분석(Node.js). 사용: node analyze-visual.js <태그> (예: r2b). 입력 raw\<태그>-*.json, 출력 compare-<태그>.json 과 콘솔 표.
// 독립 재계산: 스냅샷 JSON 만 읽어 계산한다(게임/유니티 코드 호출 없음).
const fs = require('fs'), path = require('path');
const TAG = process.argv[2] || 'r2b';
const RAW = path.join(__dirname, '..', 'raw');
const OUT = path.join(__dirname, '..', `compare-${TAG}.json`);
const L = n => JSON.parse(fs.readFileSync(path.join(RAW, n + '.json'), 'utf8').replace(/^﻿/, ''));
const exists = n => fs.existsSync(path.join(RAW, n + '.json'));
const maxAbs = (a, b) => a.reduce((m, v, i) => Math.max(m, Math.abs(v - b[i])), 0);
const dist = (a, b) => Math.hypot(...a.map((v, i) => v - b[i]));

const result = { tag: TAG, generatedBy: 'analyze-visual.js', points: {} };

function analyzePoint(prefix, states) {
  // states: [[이름, 라벨]] — 라벨-before / -after / -ring(, -switch)
  const P = { states: {}, camera: {}, samples: {}, chunks: {}, props: {}, lighting: {}, bracket: {} };
  const snaps = {};
  for (const [name, label] of states) {
    snaps[name] = { before: L(`${label}-before`), after: L(`${label}-after`), ring: exists(`${label}-ring`) ? L(`${label}-ring`) : null, sw: exists(`${label}-switch`) ? L(`${label}-switch`) : null };
  }
  const names = states.map(s => s[0]);
  const base = snaps[names[0]].before;

  // ---- H1: 카메라 / 렌더 행렬 ----
  for (const n of names) {
    const { before, after, ring } = snaps[n];
    const cb = before.camera, ca = after.camera;
    const natural = {
      posBeforeAfter: dist(cb.pos, ca.pos), rotBeforeAfter: maxAbs(cb.rot, ca.rot), viewBeforeAfter: maxAbs(cb.view, ca.view), projBeforeAfter: maxAbs(cb.proj, ca.proj),
    };
    const reg = ring ? ring.entries.filter(e => e.target === '1920x1080') : [];
    const special = ring ? ring.entries.filter(e => e.target !== '1920x1080') : [];
    const ringInfo = ring ? {
      windowEntries: ring.windowEntries, keptEntries: ring.entries.length, specialRenders: special.map(e => ({ frame: e.frame, target: e.target, pixel: `${e.pixelW}x${e.pixelH}`, viewVsSnapshot: maxAbs(e.view, before.camera.view), projVsSnapshot: maxAbs(e.proj, before.camera.proj), posVsSnapshot: dist(e.pos, before.camera.pos) })),
      regularFirstLast: reg.slice(0, 1).concat(reg.slice(-1)).map(e => ({ frame: e.frame, viewVsSnapshot: maxAbs(e.view, before.camera.view), projVsSnapshot: maxAbs(e.proj, before.camera.proj), posVsSnapshot: dist(e.pos, before.camera.pos), naturalPosVsPinned: dist(e.posBefore, e.pos) })),
    } : null;
    P.camera[n] = { frameBefore: before.frame, frameAfter: after.frame, pos: cb.pos, rot: cb.rot, fov: cb.fov, pixel: [cb.pixelW, cb.pixelH], pinned: cb.pinned, natural, ring: ringInfo };
    // 브래킷: 앞뒤 스냅샷의 상태 정의 값이 같은가(캡처가 그 상태를 가리킨다는 근거)
    const same = {
      chunkFullHashes: before.chunks.every((c, i) => c.fullHash === after.chunks[i].fullHash && c.storedSig === after.chunks[i].storedSig),
      cameraViewProj: natural.viewBeforeAfter === 0 && natural.projBeforeAfter === 0,
      explorer: before.explorer.u === after.explorer.u && before.explorer.v === after.explorer.v && before.explorer.feet === after.explorer.feet && before.explorer.worldCutawayNull === after.explorer.worldCutawayNull,
      ready: JSON.stringify(before.ready) === JSON.stringify(after.ready),
      timeFrozen: before.timeScale === 0 && after.timeScale === 0 && before.time === after.time,
      undergroundBlend: before.explorer.undergroundBlend === after.explorer.undergroundBlend,
    };
    P.bracket[n] = { frames: [before.frame, after.frame], same, allSame: Object.values(same).every(Boolean) };
  }
  const camStates = names.map(n => snaps[n].before.camera);
  P.camera._acrossStates = {
    maxNaturalPosDiff: Math.max(...names.flatMap(a => names.map(b => dist(snaps[a].before.camera.pos, snaps[b].before.camera.pos)))),
    maxNaturalRotDiff: Math.max(...names.flatMap(a => names.map(b => maxAbs(snaps[a].before.camera.rot, snaps[b].before.camera.rot)))),
    maxViewDiff: Math.max(...names.flatMap(a => names.map(b => maxAbs(snaps[a].before.camera.view, snaps[b].before.camera.view)))),
    maxProjDiff: Math.max(...names.flatMap(a => names.map(b => maxAbs(snaps[a].before.camera.proj, snaps[b].before.camera.proj)))),
  };

  // ---- 상태 요약 ----
  for (const n of names) {
    const e = snaps[n].before.explorer, lt = snaps[n].before.lighting;
    P.states[n] = { frame: snaps[n].before.frame, worldCutawayNull: e.worldCutawayNull, explorerCutawayNull: e.explorerCutawayNull, covered: e.covered, inCave: e.inCave, undergroundBlend: e.undergroundBlend, shaderGtCave: e.shaderGtCave, ready: snaps[n].before.ready };
    P.lighting[n] = lt;
  }

  // ---- H5: 표본(ID 단위) ----
  const ids = base.samples.map(s => s.id);
  const table = [];
  for (const id of ids) {
    const row = { id, kind: base.samples.find(s => s.id === id).kind, perState: {} };
    const ref = base.samples.find(s => s.id === id);
    for (const n of names) {
      const s = snaps[n].before.samples.find(x => x.id === id);
      if (!s) { row.perState[n] = { missing: true }; continue; }
      if (s.noFloor) { row.perState[n] = { noFloor: true }; continue; }
      row.perState[n] = {
        meshDist: s.meshDist, meshDistH1: s.meshDistH1, chunkExists: s.chunkExists, inFrustum: s.inFrustum, geomOccluders: s.geomOccluders,
        dLogic: ref.logic ? maxAbs([s.logic.u, s.logic.v, s.logic.h], [ref.logic.u, ref.logic.v, ref.logic.h]) : 0,
        dCanonical: maxAbs(s.canonical, ref.canonical), dDisplay: maxAbs(s.display, ref.display), dWorld: maxAbs(s.world, ref.world), dViewport: maxAbs(s.viewport, ref.viewport),
      };
    }
    table.push(row);
  }
  const maxOf = k => Math.max(0, ...table.flatMap(r => Object.values(r.perState).filter(v => v[k] !== undefined).map(v => v[k])));
  const missing = table.flatMap(r => Object.entries(r.perState).filter(([, v]) => v.missing).map(([n]) => `${r.id}@${n}`));
  const existDiff = table.filter(r => new Set(Object.values(r.perState).map(v => `${v.chunkExists}|${v.inFrustum}|${v.noFloor || false}`)).size > 1).map(r => r.id);
  const byKind = {};
  for (const r of table) { const k = byKind[r.kind] = byKind[r.kind] || { count: 0, noFloor: 0, onMesh: 0, inFrustum: 0, meshDistMax: 0 }; const b = r.perState[names[0]]; k.count++; if (b.noFloor) { k.noFloor++; continue; } if (b.meshDist >= 0 && b.meshDist < 0.01) k.onMesh++; if (b.inFrustum) k.inFrustum++; if (b.meshDist >= 0) k.meshDistMax = Math.max(k.meshDistMax, b.meshDist); }
  P.samples = { total: table.length, byKind, maxDiff: { logic: maxOf('dLogic'), canonical: maxOf('dCanonical'), display: maxOf('dDisplay'), world: maxOf('dWorld'), viewport: maxOf('dViewport') }, missing, existenceOrVisibilityChanged: existDiff, table };

  // ---- 캐릭터 ----
  P.hero = {};
  for (const n of names) {
    const h = snaps[n].before.hero, f = snaps[n].before.samples.find(s => s.id === 'feet');
    P.hero[n] = { playerWorld: h.playerWorld, meshDistFromPlayerOrigin: h.meshDistFromPlayerOrigin, feetLogicalWorld: f.world, feetMeshDist: f.meshDist, feetMeshDistH1: f.meshDistH1, playerVsFeetLogical: dist(h.playerWorld, f.world), renderers: h.renderers.map(r => ({ name: r.name, enabled: r.enabled, visible: r.visible })) };
  }

  // ---- 소품(빌보드) ----
  const propBase = base.props;
  P.props = { total: {}, tracked: propBase.length, perState: {} };
  for (const n of names) {
    const ps = snaps[n].before.props; P.props.total[n] = snaps[n].before.propTotal;
    const rows = propBase.map(p => { const q = ps.find(x => x.id === p.id); return q ? { id: p.id, present: true, dPos: dist(q.pos, p.pos), dViewport: maxAbs(q.viewport, p.viewport), active: q.active, visible: q.visible, goIdSame: q.goId === p.goId } : { id: p.id, present: false }; });
    P.props.perState[n] = { present: rows.filter(r => r.present).length, absent: rows.filter(r => !r.present).map(r => r.id), maxPosDiff: Math.max(0, ...rows.filter(r => r.present).map(r => r.dPos)), maxViewportDiff: Math.max(0, ...rows.filter(r => r.present).map(r => r.dViewport)), goIdChanged: rows.filter(r => r.present && !r.goIdSame).length, visibleCount: rows.filter(r => r.visible).length };
  }

  // ---- H7: 청크 서명 분해 ----
  const keys = base.chunks.map(c => c.key);
  P.chunks.keys = keys.length;
  P.chunks.perState = {};
  for (const n of names) {
    const cs = snaps[n].before.chunks;
    const dec = cs.map(c => ({ key: c.key, sig: c.storedSig, near: c.near, passage: c.passage, nearByCutaway: c.nearByCutaway, recomputed: c.recomputedSig }));
    P.chunks.perState[n] = {
      nearCount: cs.filter(c => c.near === 2).length, farCount: cs.filter(c => c.near === 1).length, noCutawayCount: cs.filter(c => c.near === 0).length, invalidCount: cs.filter(c => c.storedSig < 0).length,
      passageNonZero: cs.filter(c => c.passage > 0).length, storedEqualsRecomputed: cs.every(c => c.storedSig === c.recomputedSig),
      nearKeys: cs.filter(c => c.near === 2).map(c => c.key),
    };
    P.chunks.perState[n].table = dec;
  }
  const transitions = [];
  const order = names;
  for (let i = 1; i < order.length; i++) {
    const a = snaps[order[i - 1]].before.chunks, b = snaps[order[i]].before.chunks;
    const ak = new Map(a.map(c => [c.key, c])), bk = new Map(b.map(c => [c.key, c]));
    const kept = [...bk.keys()].filter(k => ak.has(k)), added = [...bk.keys()].filter(k => !ak.has(k)), removed = [...ak.keys()].filter(k => !bk.has(k));
    const rows = kept.map(k => {
      const x = ak.get(k), y = bk.get(k);
      const sigChanged = x.storedSig !== y.storedSig, nearChanged = x.near !== y.near, passageChanged = x.passage !== y.passage;
      const meshChanged = x.fullHash !== y.fullHash, vertsChanged = x.verts !== y.verts, goIdChanged = x.goId !== y.goId, meshIdChanged = x.meshId !== y.meshId;
      let reason = '변경 없음';
      if (sigChanged) reason = `near ${x.near}→${y.near}` + (passageChanged ? ` + passage ${x.passage}→${y.passage}` : '') + (y.near === 0 ? ' (단면 해제)' : x.near === 0 ? ' (단면 설정)' : '');
      return { key: k, sigBefore: x.storedSig, sigAfter: y.storedSig, nearBefore: x.near, nearAfter: y.near, passageBefore: x.passage, passageAfter: y.passage, sigChanged, nearChanged, passageChanged, meshChanged, vertsChanged, goIdChanged, meshIdChanged, reason, nearByCutawayAfter: y.nearByCutaway };
    });
    transitions.push({
      from: order[i - 1], to: order[i], chunks: kept.length, added, removed,
      signatureChanged: rows.filter(r => r.sigChanged).length, nearFieldChanged: rows.filter(r => r.nearChanged).length, passageFieldChanged: rows.filter(r => r.passageChanged).length,
      meshContentChanged: rows.filter(r => r.meshChanged).length, vertexCountChanged: rows.filter(r => r.vertsChanged).length, goIdChanged: rows.filter(r => r.goIdChanged).length, meshIdChanged: rows.filter(r => r.meshIdChanged).length,
      nearChunks: { count: rows.filter(r => r.nearAfter === 2 || r.nearBefore === 2).length, sigChanged: rows.filter(r => (r.nearAfter === 2 || r.nearBefore === 2) && r.sigChanged).length, meshChanged: rows.filter(r => (r.nearAfter === 2 || r.nearBefore === 2) && r.meshChanged).length },
      farChunks: { count: rows.filter(r => !(r.nearAfter === 2 || r.nearBefore === 2)).length, sigChanged: rows.filter(r => !(r.nearAfter === 2 || r.nearBefore === 2) && r.sigChanged).length, meshChanged: rows.filter(r => !(r.nearAfter === 2 || r.nearBefore === 2) && r.meshChanged).length },
      reasons: rows.reduce((m, r) => { m[r.reason] = (m[r.reason] || 0) + 1; return m; }, {}),
      rows,
    });
  }
  P.chunks.transitions = transitions;
  // 전환 직후(switch) 표본: 이월 상태
  P.switchSnapshots = {};
  for (const n of names) { const sw = snaps[n].sw; if (sw) P.switchSnapshots[n] = { frame: sw.frame, ready: sw.ready, undergroundBlend: sw.explorer.undergroundBlend, worldCutawayNull: sw.explorer.worldCutawayNull, signatureMinus1: sw.chunks.filter(c => c.storedSig === -1).length, meshHashSameAsBase: sw.chunks.filter(c => c.fullHash === base.chunks.find(b => b.key === c.key).fullHash).length }; }
  return P;
}

const have = l => exists(`${TAG}-${l}-before`);
if (have('A-entrance-natural')) result.points.A = analyzePoint('A', [['A-natural', `${TAG}-A-entrance-natural`]]);
if (have('B0-natural-on')) result.points.B = analyzePoint('B', [['B0-natural-on', `${TAG}-B0-natural-on`], ['B1-off', `${TAG}-B1-off`], ['B2-on', `${TAG}-B2-on`], ['B3-off', `${TAG}-B3-off`]]);
if (have('C0-natural-on')) result.points.C = analyzePoint('C', [['C0-natural-on', `${TAG}-C0-natural-on`], ['C1-off', `${TAG}-C1-off`], ['C2-on', `${TAG}-C2-on`], ['C3-off', `${TAG}-C3-off`]]);

// ---- camtrace(게임이 정한 자연 카메라 포즈의 시간 추이) ----
result.cameraTrace = {};
for (const seg of ['A', 'B', 'C']) {
  const nm = `${TAG}-camtrace-${seg}`; if (!exists(nm)) continue;
  const rows = L(nm).rows;
  let lastMove = 0, lastMove1e6 = 0, maxStep = 0, totalPath = 0;
  for (let i = 1; i < rows.length; i++) { const d = dist(rows[i].pos, rows[i - 1].pos) + maxAbs(rows[i].rot, rows[i - 1].rot); if (d > 0) lastMove = i; if (d > 1e-6) lastMove1e6 = i; maxStep = Math.max(maxStep, d); }
  // 이동 시작(텔레포트 직후 큰 점프) 이후 정지 시각
  const t0 = rows[0].t, f0 = rows[0].f;
  const lastRow = rows[rows.length - 1];
  const sinceStill = rows.filter(r => r.f > rows[lastMove].f);
  result.cameraTrace[seg] = { rows: rows.length, firstFrame: f0, lastFrame: lastRow.f, seconds: lastRow.t - t0, lastMovementFrame: rows[lastMove].f, lastMovementSecondsAfterStart: rows[lastMove].t - t0, lastStepOver1e6Frame: rows[lastMove1e6].f, maxStepSincePose: maxStep, posAtLastMovement: rows[lastMove].pos, posAtEnd: lastRow.pos, driftLastToEnd: dist(rows[lastMove].pos, lastRow.pos), framesStillAtEnd: lastRow.f - rows[lastMove].f };
}
fs.writeFileSync(OUT, JSON.stringify(result, null, 1));

// ---- 콘솔 요약 ----
for (const [pn, P] of Object.entries(result.points)) {
  console.log(`\n=== 기준점 ${pn} ===`);
  console.log('상태:', Object.entries(P.states).map(([n, s]) => `${n}[cutNull=${s.worldCutawayNull} blend=${s.undergroundBlend} covered=${s.covered}]`).join(' '));
  console.log('브래킷 일치:', Object.entries(P.bracket).map(([n, b]) => `${n}=${b.allSame}`).join(' '), Object.entries(P.bracket).filter(([, b]) => !b.allSame).map(([n, b]) => n + ':' + JSON.stringify(b.same)).join(' '));
  console.log('카메라(자연) 상태 간 최대 위치차 %s, 회전차 %s, view차 %s, proj차 %s', P.camera._acrossStates.maxNaturalPosDiff, P.camera._acrossStates.maxNaturalRotDiff, P.camera._acrossStates.maxViewDiff, P.camera._acrossStates.maxProjDiff);
  for (const n of Object.keys(P.states)) { const r = P.camera[n].ring; console.log(`  렌더기록 ${n}: window=${r.windowEntries} special=${JSON.stringify(r.specialRenders.map(s => ({ t: s.target, view: s.viewVsSnapshot, proj: s.projVsSnapshot, pos: s.posVsSnapshot })))} regular=${JSON.stringify(r.regularFirstLast.map(s => ({ view: s.viewVsSnapshot, naturalVsPinned: s.naturalPosVsPinned })))}`); }
  console.log('표본:', P.samples.total, JSON.stringify(P.samples.byKind), '최대차', JSON.stringify(P.samples.maxDiff), '누락', P.samples.missing.length, '존재/가시 변화', P.samples.existenceOrVisibilityChanged.join(','));
  console.log('소품(추적 %d):', P.props.tracked, JSON.stringify(Object.fromEntries(Object.entries(P.props.perState).map(([n, v]) => [n, { present: v.present, maxPos: v.maxPosDiff, goIdChanged: v.goIdChanged }]))));
  console.log('조명:', Object.entries(P.lighting).map(([n, l]) => `${n}: amb=${l.ambient.map(x => x.toFixed(2))} sun=${l.sunIntensity.toFixed(3)} lantern=${l.lanternEnabled}/${l.lanternIntensity} torch=${l.torchLightsEnabled}`).join(' | '));
  for (const t of P.chunks.transitions || []) console.log(`전환 ${t.from}→${t.to}: 청크 ${t.chunks} 서명변경 ${t.signatureChanged}(near필드 ${t.nearFieldChanged}, passage필드 ${t.passageFieldChanged}) 메시내용변경 ${t.meshContentChanged} 정점수변경 ${t.vertexCountChanged} GO변경 ${t.goIdChanged} | 근접 ${t.nearChunks.count}(서명 ${t.nearChunks.sigChanged}, 메시 ${t.nearChunks.meshChanged}) 원거리 ${t.farChunks.count}(서명 ${t.farChunks.sigChanged}, 메시 ${t.farChunks.meshChanged}) 사유 ${JSON.stringify(t.reasons)}`);
}
console.log('\n카메라 추이:', JSON.stringify(result.cameraTrace, null, 0));
console.log('저장:', OUT);
