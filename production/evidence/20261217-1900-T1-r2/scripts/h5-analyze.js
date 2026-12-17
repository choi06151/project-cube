// T1 r2 R1-1: H5 단면 전환 원본(raw-<점>-<태그>/) 분석. 원본은 읽기만 한다.
// 사용: node h5-analyze.js <repoRoot> <h5 폴더> <raw 폴더 이름> <출력 이름>
// 판정은 기존 A2 판정기(tools/a2/lib/cutaway.js judgeCutaway)에 정본 §3.3.1 입력 형식으로 넣고, 표본·소품·접지는 독립 계산으로 따로 적는다.
'use strict';
const fs = require('node:fs'), path = require('node:path');
const [ROOT, H5, RAWNAME, OUTNAME] = process.argv.slice(2);
const L = path.join(path.resolve(ROOT), 'tools', 'a2', 'lib');
const { judgeCutaway } = require(path.join(L, 'cutaway.js'));
const CV = require(path.join(L, 'collector-v2.js')), CMP = require(path.join(L, 'compare.js')), SCH = require(path.join(L, 'schema.js'));
const dir = path.join(path.resolve(H5), RAWNAME);
const rd = (f) => JSON.parse(fs.readFileSync(path.join(dir, f), 'utf8').replace(/^﻿/, ''));
const f32 = Math.fround;
const STEPS = ['S0', 'OFF1', 'ON', 'OFF2', 'R'];
const REQ = { S0: 'natural', OFF1: 'off', ON: 'on', OFF2: 'off', R: 'on' };
const md = []; const say = (s = '') => { md.push(s); console.log(s); };
const out = { dir: RAWNAME, steps: {}, judge: {}, notes: [] };

const D = {}; for (const s of STEPS) {
  const rawBuf = fs.readFileSync(path.join(dir, `${s}-screen.json`));
  D[s] = { screen: JSON.parse(rawBuf.toString('utf8').replace(/^﻿/, '')), rawBuf, rows: rd(`${s}-rows.json`), sw: s === 'S0' ? null : rd(`${s}-switch.json`), ready: rd(`${s}-ready.json`), info: rd(`${s}-info.json`) };
}
const meta = rd('meta.json');
say(`# H5 단면 전환 분석 — ${RAWNAME}`);
say(`HEAD ${meta.head}, 점 ${meta.point}(u=${meta.position.u}, v=${meta.position.v}, feet=${meta.position.feet}), 화면 수집기 SHA ${meta.screenCollectorSha.slice(0, 20)}…, 훅 ${meta.hookSha.slice(0, 12)}, 전환 ${meta.switchSha.slice(0, 12)}`);
say(`게임 소스 SHA: DetailSurface ${meta.detailSurfaceSha.slice(0, 12)}, DetailWorld ${meta.detailWorldSha.slice(0, 12)}, SlotExplorer ${meta.slotExplorerSha.slice(0, 12)}`);

// ---------- 1. 비교 조건(정본 §5.2, H5 화면 판독 = 시드·슬롯·면·회전 이력·기준 위치 + 카메라 행렬·해상도·청크 안정화) ----------
say('\n## 1. 비교 조건 일치(§5.2 고정 비교 조건)');
const cond = {};
const S0s = D.S0.screen;
const same16 = (a, b) => a.length === b.length && a.every((x, i) => f32(x) === f32(b[i]));
say('| 단계 | 요청 상태 | 시드·슬롯·면 | 기준 위치 u,v,feet | 수집기 SHA | view | proj | 해상도 | camera.pinned | 표본 수 | 청크 수 | ready.caveChanged/job/pending/sig-1/stream |');
say('|---|---|---|---|---|---|---|---|---|---|---|---|');
let allCond = true;
for (const s of STEPS) {
  const d = D[s].screen, x = d.explorer, c = d.camera, r = d.ready;
  const idTuple = `${x.seed}|${x.slot}|${x.faceNormal}`, pos = `${x.u},${x.v},${x.feet}`;
  const sameId = idTuple === `${S0s.explorer.seed}|${S0s.explorer.slot}|${S0s.explorer.faceNormal}`;
  const samePos = pos === `${S0s.explorer.u},${S0s.explorer.v},${S0s.explorer.feet}`;
  const sv = same16(c.view, S0s.camera.view), sp = same16(c.proj, S0s.camera.proj), sr = c.pixelW === S0s.camera.pixelW && c.pixelH === S0s.camera.pixelH;
  const sha = d.collector && (d.collector.sha || d.collector);
  const ok = sameId && samePos && sv && sp && sr && r.caveChanged === false && !r.jobActive && r.pendingList === 0 && r.signatureMinus1 === 0 && r.streamRemaining === 0;
  allCond = allCond && ok;
  cond[s] = { sameId, samePos, viewSame: sv, projSame: sp, resSame: sr, ready: r };
  say(`| ${s} | ${REQ[s]} | ${sameId ? '일치' : '**불일치**'} (${idTuple}) | ${samePos ? '일치' : '**불일치**'} (${pos}) | ${d.collector && d.collector.sha ? 'ok' : ''} | ${sv ? '일치' : '**불일치**'} | ${sp ? '일치' : '**불일치**'} | ${sr ? '일치' : '**불일치**'} ${c.pixelW}x${c.pixelH} | ${c.pinned} | ${d.samples.length} | ${d.chunks.length} | ${r.caveChanged}/${r.jobActive}/${r.pendingList}/${r.signatureMinus1}/${r.streamRemaining} |`);
}
out.conditions = cond; out.conditionsAllMatch = allCond;
const camDiffs = STEPS.map((s) => ({ s, view: Math.max(...D[s].screen.camera.view.map((v, i) => Math.abs(f32(v) - f32(S0s.camera.view[i])))), pos: D[s].screen.camera.pos.map((v, i) => f32(v) - f32(S0s.camera.pos[i])) }));
say('\n카메라 view 행렬 최대 성분 차(S0 대비): ' + camDiffs.map((c) => `${c.s}=${c.view.toExponential(2)}`).join(', ') + ` → ${allCond ? '모든 조건 일치' : '**조건 불일치 있음(해당 비교는 비교 불가로 분류)**'}`);

// ---------- 2. 판정(A2 judgeCutaway, 정본 §3.3.1) ----------
const diffSamples = (A, B) => { // 공통 present 표본의 display·canonical 최대 성분 차와 존재 상태 비교
  const MA = new Map(A.samples.map((s) => [s.id, s])), MB = new Map(B.samples.map((s) => [s.id, s]));
  let maxD = 0, maxC = 0, n = 0, worst = '', presenceChanges = [], onlyA = [], onlyB = [];
  for (const [id, a] of MA) {
    const b = MB.get(id); if (!b) { onlyA.push(id); continue; }
    const pa = a.noFloor ? 'noFloor' : 'present', pb = b.noFloor ? 'noFloor' : 'present';
    if (pa !== pb) { presenceChanges.push(`${id}:${pa}→${pb}`); continue; }
    if (pa === 'noFloor') continue;
    n++;
    for (const k of ['display', 'canonical']) a[k].forEach((v, i) => { const d = Math.abs(f32(v) - f32(b[k][i])); if (k === 'display') { if (d > maxD) { maxD = d; if (d > 0) worst = `${id}.display[${i}]`; } } else if (d > maxC) { maxC = d; if (d > 0) worst = `${id}.canonical[${i}]`; } });
  }
  for (const id of MB.keys()) if (!MA.has(id)) onlyB.push(id);
  return { common: n, maxDisplay: maxD, maxCanonical: maxC, max: Math.max(maxD, maxC), worst, presenceChanges, onlyA, onlyB };
};
const chunkFinal = (d, req) => {
  const eq = d.chunks.every((c) => c.storedSig >= 0 && c.storedSig === c.recomputedSig);
  let near;
  if (req === 'off') near = d.chunks.every((c) => c.near === 0);
  else { const two = d.chunks.filter((c) => c.near === 2).map((c) => c.key).sort().join('|'), byC = d.chunks.filter((c) => c.nearByCutaway).map((c) => c.key).sort().join('|'); near = d.chunks.every((c) => c.near === 1 || c.near === 2) && two === byC && two.length > 0; }
  const dist = {}; for (const c of d.chunks) dist[c.near] = (dist[c.near] || 0) + 1;
  return { allStoredEqRecomputed: eq, nearMatchesRequested: near, nearDistribution: dist };
};
say('\n## 2. 단계별 판정(A2 judgeCutaway 입력 = §3.3.1 관찰값)');
say('| 전환 | 설정 직후 E / caveChangedAtSet / 값 변경 | 설정 프레임 | 안정화(연속 60) 프레임 오프셋 | 관찰 프레임 수 | StreamNearbyFaces 실행 수(ticksAdvanced) | reverted | 최종 서명 stored==recomputed | near=요청 | 표본 최대 차(직전 단계 / S0) | 판정(종료코드) | 검사 항목 |');
say('|---|---|---|---|---|---|---|---|---|---|---|---|');
const prevOf = { OFF1: 'S0', ON: 'OFF1', OFF2: 'ON', R: 'OFF2' };
let pairMax = 0;
const pairs = {};
for (const a of STEPS) for (const b of STEPS) if (a < b) { pairs[`${a}~${b}`] = diffSamples(D[a].screen, D[b].screen); pairMax = Math.max(pairMax, pairs[`${a}~${b}`].max); }
const natural = D.S0.screen.explorer.worldCutawayNull === false;   // 자연 상태에서 world.Cutaway 비null(지붕 아래 ON)
for (const s of ['OFF1', 'ON', 'OFF2', 'R']) {
  const d = D[s], sw = d.sw, rows = d.rows, req = REQ[s];
  const wantNull = req === 'off';
  const setFrame = sw.frame;
  const reverted = rows.some((r) => r.f >= setFrame && r.cutNull !== wantNull);
  // 안정화 행: 연속 60프레임 stable 이 처음 완성된 행(run>=60)
  const idx = rows.findIndex((r) => r.f >= setFrame && r.run >= 60);
  const settled = idx >= 0 ? rows[idx].f - setFrame : null;
  const window = idx >= 0 ? rows.slice(0, idx + 1) : rows;
  // 관찰 창(설정 이후 모든 행)
  const after = rows.filter((r) => r.f >= setFrame);
  const ticks = after.slice(0, idx >= 0 ? idx + 1 : undefined).reduce((a, r) => a + r.cn[0], 0);
  const frames = after.length;
  const tsMin = Math.min(...after.map((r) => r.ts));
  const fin = chunkFinal(d.screen, req);
  const dp = diffSamples(D[prevOf[s]].screen, d.screen), d0 = diffSamples(D.S0.screen, d.screen);
  const run = {
    trigger: { E: sw.E, caveChangedAtSet: sw.caveChangedAtSet, valueChangedBySet: sw.valueChangedBySet },
    env: { ticksAdvanced: ticks, minTicks: 60, timeScale: tsMin, paused: false, tickLiveness: 'notProven' },
    hold: { reverted, frames },
    restore: { ok: s === 'R' ? (d.screen.explorer.worldCutawayNull === !natural) : true },
    deadlineFrames: 1200, settledFrame: settled,
    final: { allStoredEqRecomputed: fin.allStoredEqRecomputed, nearMatchesRequested: fin.nearMatchesRequested },
    trace: after.slice(Math.max(0, after.length - 30)).map((r) => ({ caveChanged: r.cc, jobActive: r.job, pending: r.pend, sigMinus1: r.m1, streamRemaining: r.stream })),
    preserved: { maxDiff: Math.max(dp.max, d0.max) },
  };
  const verdict = judgeCutaway(run);
  out.judge[s] = { run: { ...run, trace: `(${run.trace.length} rows)` }, verdict };
  out.steps[s] = { settledFrame: settled, frames, ticks, tsMin, reverted, fin, vsPrev: dp, vsS0: d0, setFrame };
  say(`| ${s} (${req}) | ${sw.E}/${sw.chunkCount} · ${sw.caveChangedAtSet} · ${sw.valueChangedBySet} | ${setFrame} | ${settled} | ${frames} | ${ticks} | ${reverted} | ${fin.allStoredEqRecomputed} | ${fin.nearMatchesRequested} (${JSON.stringify(fin.nearDistribution)}) | ${dp.max} / ${d0.max} | exit ${verdict.exit} | ${verdict.checks.map((c) => `${c.id}:${c.status}`).join(' ')} |`);
}
out.pairMaxAllStates = pairMax;
say(`\n표본(공통 present) 최대 차, 5상태 모든 쌍: **${pairMax}** (display·canonical 합산 최대 성분 차)`);

// ---------- 3. 표본 대조(ID별) ----------
say('\n## 3. 동일 ID 표본 비교(5상태, S0 기준과 직전 단계 기준)');
const kindOf = (id) => id === 'feet' ? 'feet(발 위치)' : id.startsWith('cave') ? 'cave-floor(굴 바닥)' : id.startsWith('far') ? 'far-terrain(먼 능선)' : 'ground(항상 보이는 바닥 c±)';
const ids = S0s.samples.map((s) => s.id);
const grp = {};
for (const id of ids) { const k = kindOf(id); (grp[k] = grp[k] || []).push(id); }
say('| 분류 | ID 수 | 상태별 존재 상태(present/noFloor) | S0 대비 최대 차(OFF1·ON·OFF2·R, display / canonical) | 존재 상태 변화 | 누락·추가 |');
say('|---|---|---|---|---|---|');
out.groups = {};
for (const [k, list] of Object.entries(grp)) {
  const pres = STEPS.map((s) => { const m = new Map(D[s].screen.samples.map((x) => [x.id, x])); const p = list.filter((id) => m.get(id) && !m.get(id).noFloor).length, nf = list.filter((id) => m.get(id) && m.get(id).noFloor).length, ms = list.filter((id) => !m.get(id)).length; return `${s}:${p}/${nf}${ms ? `(누락${ms})` : ''}`; });
  let md0 = 0, mc0 = 0, chg = [], miss = [];
  for (const s of ['OFF1', 'ON', 'OFF2', 'R']) {
    const A = new Map(S0s.samples.map((x) => [x.id, x])), B = new Map(D[s].screen.samples.map((x) => [x.id, x]));
    for (const id of list) {
      const a = A.get(id), b = B.get(id); if (!b) { miss.push(`${s}:${id}`); continue; }
      const pa = a.noFloor ? 'noFloor' : 'present', pb = b.noFloor ? 'noFloor' : 'present'; if (pa !== pb) { chg.push(`${s}:${id}`); continue; } if (pa === 'noFloor') continue;
      a.display.forEach((v, i) => { md0 = Math.max(md0, Math.abs(f32(v) - f32(b.display[i]))); mc0 = Math.max(mc0, Math.abs(f32(a.canonical[i]) - f32(b.canonical[i]))); });
    }
  }
  out.groups[k] = { count: list.length, maxDisplay: md0, maxCanonical: mc0, presenceChanges: chg, missing: miss };
  say(`| ${k} | ${list.length} | ${pres.join(' ')} | ${md0} / ${mc0} | ${chg.length} ${chg.slice(0, 3).join(',')} | ${miss.length} |`);
}
const sampleFileRows = [];
for (const id of ids) { const row = { id }; for (const s of STEPS) { const x = D[s].screen.samples.find((q) => q.id === id); row[s] = !x ? 'MISSING' : x.noFloor ? 'noFloor' : { display: x.display, canonical: x.canonical, viewport: x.viewport }; } sampleFileRows.push(row); }
fs.writeFileSync(path.join(path.resolve(H5), `${OUTNAME}-samples.json`), JSON.stringify(sampleFileRows));
// 기존 A2 비교기로도(표본 spec): S0 ↔ 각 단계
say('\n기존 비교기 compareObservations(spec=samples) 종료 코드(S0 ↔ 단계, viewport 필드는 이 비교의 대상이 아니다 — R1-3 정정):');
const obs = {}; for (const s of STEPS) obs[s] = CV.screenObservationFromRaw(D[s].screen, `${s}-screen.json`, D[s].rawBuf);
const cmpOut = {}; for (const s of ['OFF1', 'ON', 'OFF2', 'R']) { const r = CMP.compareObservations(obs.S0, obs[s], { spec: 'samples' }); cmpOut[s] = { exit: r.exit, notPass: r.checks.filter((c) => c.status !== 'pass').map((c) => `${c.id}:${c.status}`) }; }
say('- ' + Object.entries(cmpOut).map(([s, r]) => `${s}: exit ${r.exit}${r.notPass.length ? ' (' + r.notPass.join(',') + ')' : ''}`).join('; ')); out.compareObservations = cmpOut;
say('- 관찰 검증 observation/1: ' + STEPS.map((s) => `${s}=${SCH.validateObservation(obs[s], { chunkSpec: 'NEW' }).ok}`).join(' '));

// ---------- 4. 소품(billboard) ----------
say('\n## 4. 소품(가장 가까운 24개 billboard, ID=이름) — 같은 ID 위치');
say('| 단계 | 소품 총수(propTotal) | 수집 24개 중 S0와 공통 ID | S0에만 | 단계에만 | 공통 ID 위치 최대 차 |'); say('|---|---|---|---|---|---|');
out.props = {};
for (const s of STEPS) {
  const A = new Map(S0s.props.map((p) => [p.id, p])), B = new Map(D[s].screen.props.map((p) => [p.id, p]));
  let m = 0, c = 0; for (const [id, a] of A) { const b = B.get(id); if (b) { c++; a.pos.forEach((v, i) => { m = Math.max(m, Math.abs(f32(v) - f32(b.pos[i]))); }); } }
  const onlyA = [...A.keys()].filter((i) => !B.has(i)).length, onlyB = [...B.keys()].filter((i) => !A.has(i)).length;
  out.props[s] = { total: D[s].screen.propTotal, common: c, onlyS0: onlyA, onlyStep: onlyB, maxPosDiff: m };
  say(`| ${s} | ${D[s].screen.propTotal} | ${c} | ${onlyA} | ${onlyB} | ${m} |`);
}

// ---------- 5. 캐릭터 발·접지, 가시 렌더 ----------
say('\n## 5. 캐릭터 발 위치·접지(안정 상태 수집기 값과 전환 중 매 프레임 기록)');
say('| 단계 | player 월드 | feet 표본 display / canonical | grounded(ready) | groundLift | shownFeet | focus | 전환 중 최대 프레임당 이동(hero / cam / focus) | 전환 중 grounded=false 프레임 | shownFeet 변화 폭 |');
say('|---|---|---|---|---|---|---|---|---|---|');
out.hero = {};
for (const s of STEPS) {
  const d = D[s].screen, rows = D[s].rows, feet = d.samples.find((x) => x.id === 'feet');
  const dl = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1], a[2] - b[2]);
  let mh = 0, mc = 0, mf = 0, ungr = 0, sfMin = Infinity, sfMax = -Infinity;
  for (let i = 1; i < rows.length; i++) { mh = Math.max(mh, dl(rows[i].hero, rows[i - 1].hero)); mc = Math.max(mc, dl(rows[i].cam, rows[i - 1].cam)); mf = Math.max(mf, dl(rows[i].focus, rows[i - 1].focus)); }
  for (const r of rows) { if (!r.gr) ungr++; sfMin = Math.min(sfMin, r.sf); sfMax = Math.max(sfMax, r.sf); }
  out.hero[s] = { player: d.hero.playerWorld, grounded: D[s].ready.grounded, maxHeroStep: mh, maxCamStep: mc, maxFocusStep: mf, ungroundedFrames: ungr, rows: rows.length, shownFeetRange: [sfMin, sfMax] };
  say(`| ${s} | ${d.hero.playerWorld.map((v) => v.toFixed(5)).join(', ')} | ${feet ? feet.display.map((v) => v.toFixed(4)).join(',') : '-'} / ${feet ? feet.canonical.map((v) => v.toFixed(4)).join(',') : '-'} | ${D[s].ready.grounded} | ${d.explorer.groundLift} | ${d.explorer.shownFeet} | ${d.explorer.focus.map((v) => v.toFixed(4)).join(',')} | ${mh.toExponential(2)} / ${mc.toExponential(2)} / ${mf.toExponential(2)} | ${ungr}/${rows.length} | ${(sfMax - sfMin).toExponential(2)} |`);
}
const pw = STEPS.map((s) => D[s].screen.hero.playerWorld); let pmax = 0; for (const a of pw) for (const b of pw) pmax = Math.max(pmax, Math.hypot(a[0] - b[0], a[1] - b[1], a[2] - b[2]));
out.playerWorldMaxPairDiff = pmax; say(`\nplayerWorld 5상태 최대 쌍 거리: ${pmax}`);

// ---------- 6. 단면이 바꾸는 것(의도된 변화): 지붕·마감·조명 ----------
say('\n## 6. 의도된 단면 변화(허용 변화이며 좌표 변화의 근거가 아님)');
say('| 단계 | world.Cutaway null | near 분포 | undergroundBlend | _GtCave | roofTint | 청크 fullHash S0 대비 변경 수 | vhash 변경 수 | localToWorld 변경 수 | 재질·서브메시 변경 수 | renderer 비활성 청크 |');
say('|---|---|---|---|---|---|---|---|---|---|---|');
out.roof = {};
for (const s of STEPS) {
  const d = D[s].screen, A = new Map(S0s.chunks.map((c) => [c.key, c])); let fh = 0, vh = 0, l2w = 0, mat = 0, dis = 0;
  for (const c of d.chunks) { const a = A.get(c.key); if (!a) continue; if (a.fullHash !== c.fullHash) fh++; if (a.vhash !== c.vhash) vh++; if (JSON.stringify(a.localToWorld.map(f32)) !== JSON.stringify(c.localToWorld.map(f32))) l2w++; if (JSON.stringify([a.materials, a.subMeshes, a.subMeshRangesHash]) !== JSON.stringify([c.materials, c.subMeshes, c.subMeshRangesHash])) mat++; if (!c.rendererEnabled) dis++; }
  const fin = chunkFinal(d, s === 'S0' ? 'on' : REQ[s]);
  out.roof[s] = { cutawayNull: d.explorer.worldCutawayNull, near: fin.nearDistribution, blend: d.explorer.undergroundBlend, gtCave: d.explorer.shaderGtCave, roofTint: d.explorer.roofTint, fullHashChanged: fh, vhashChanged: vh, l2wChanged: l2w, matChanged: mat, disabled: dis };
  say(`| ${s} | ${d.explorer.worldCutawayNull} | ${JSON.stringify(fin.nearDistribution)} | ${d.explorer.undergroundBlend} | ${d.explorer.shaderGtCave} | ${d.explorer.roofTint.map((v) => v.toFixed(3)).join(',')} | ${fh} | ${vh} | ${l2w} | ${mat} | ${dis} |`);
}

// ---------- 7. viewport(참고, 판정 아님) ----------
say('\n## 7. viewport 변화(참고: 정본에 허용 오차 없음, 이 분석의 판정 대상 아님)');
for (const s of ['OFF1', 'ON', 'OFF2', 'R']) { const A = new Map(S0s.samples.map((x) => [x.id, x])); let m = 0, n = 0; for (const x of D[s].screen.samples) { const a = A.get(x.id); if (!a || !a.viewport || !x.viewport) continue; n++; a.viewport.forEach((v, i) => { m = Math.max(m, Math.abs(f32(v) - f32(x.viewport[i]))); }); } say(`- ${s}: 비교 ${n}개, S0 대비 viewport 최대 성분 차 ${m} (카메라 view 최대 차 ${camDiffs.find((c) => c.s === s).view})`); }

fs.writeFileSync(path.join(path.resolve(H5), `${OUTNAME}.md`), md.join('\n') + '\n', 'utf8');
fs.writeFileSync(path.join(path.resolve(H5), `${OUTNAME}.json`), JSON.stringify(out, null, 1) + '\n', 'utf8');
