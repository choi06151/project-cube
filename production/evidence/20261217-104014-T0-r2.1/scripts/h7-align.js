// T0 r2.1 H7 분석기 코어: 프레임 단위 상태와 프로파일러·프레임 시간의 시간 귀속을 분리한다. 게임 코드와 무관한 검증 도구다.
//
// 확인된 계측 의미(근거: 40-h7-run.cs 의 호출 시점 + 원본 로그의 대응 검사 alignment-*.json + docs/r2.1 review.md §2)
//   행 f 의 ev(서명·대기열·키 변화)/job/pend/blend/stable/ph : 프레임 f 의 Update·LateUpdate 가 끝난 뒤(onBeforeRender) 상태 → "프레임 f 의 일".
//   행 f 의 ms(ProfilerRecorder 마커 표본)                  : 프레임 f-1 에서 일어난 일. 표본은 프레임이 끝날 때 만들어지므로 f 의 onBeforeRender 에서는 f-1 까지만 보인다.
//   행 f 의 dt(Time.unscaledDeltaTime)                      : 프레임 f-1 의 길이(직전 프레임 시작~이번 프레임 시작).
//   그러므로 프레임 f 의 작업 시간·길이는 행 f+1 에 있다. 이 지연(lag)은 estimateLag 가 원본 이벤트와의 대응으로 "추정·검증"하며, 검증되지 않으면 이동하지 않는다.
//   모든 값을 인덱스로 이동하지 않고 프레임 번호(f)로 찾는다. 누락·중복 프레임은 frameIssues 로 보고하고 인접 행으로 대체하지 않는다.
'use strict';
const pct = (a, p) => { if (!a.length) return null; const s = [...a].sort((x, y) => x - y); const i = (s.length - 1) * p; const lo = Math.floor(i), hi = Math.ceil(i); return s[lo] + (s[hi] - s[lo]) * (i - lo); };
const mean = a => a.length ? a.reduce((x, y) => x + y, 0) / a.length : null;
const sd = a => { if (a.length < 2) return null; const m = mean(a); return Math.sqrt(a.reduce((x, y) => x + (y - m) ** 2, 0) / (a.length - 1)); };
const sum = a => a.reduce((x, y) => x + y, 0);
const r3 = x => x === null || x === undefined ? null : Math.round(x * 1000) / 1000;
const dist = a => a.length ? ({ n: a.length, min: r3(Math.min(...a)), median: r3(pct(a, 0.5)), mean: r3(mean(a)), p95: r3(pct(a, 0.95)), p99: r3(pct(a, 0.99)), max: r3(Math.max(...a)), sd: r3(sd(a)) }) : null;
const norm = k => k.replace(/[()\s]/g, '');
const EPS = 1e-6;
// 마커 위치(40-h7-run.cs names 순서)
const M = { BUILD: 0, VOXELS: 1, COLUMNS: 2, CORNERS: 3, MESH: 4, BILL: 5, STREAM: 6, CAVE: 7 };

function parseEv(ev) {
  const out = { req: [], apply: [], added: [], removed: [], keyAdded: [], pendAdd: [], pendDel: [], sigChange: [] };
  for (const t of (ev || '').split(' ').filter(Boolean)) {
    let m;
    if ((m = /^S\+(\d+,\d+):(-?\d+)$/.exec(t))) out.added.push(m[1]);
    else if ((m = /^S(\d+,\d+):(-?\d+)>(-?\d+)$/.exec(t))) { out.sigChange.push(m[1]); if (+m[3] === -1) out.req.push(m[1]); else if (+m[2] === -1) out.apply.push(m[1]); }
    else if ((m = /^K-(\d+,\d+)$/.exec(t))) out.removed.push(m[1]);
    else if ((m = /^K\+(\d+,\d+)$/.exec(t))) out.keyAdded.push(m[1]);
    else if ((m = /^P\+(\d+,\d+)$/.exec(t))) out.pendAdd.push(m[1]);
    else if ((m = /^P-(\d+,\d+)$/.exec(t))) out.pendDel.push(m[1]);
  }
  return out;
}

/** 배분 합계 검증: 합계 대비 미배분·중복 배분을 분리한다. */
function validateAllocation(perKeyTotals, totalMs, eps = EPS) {
  const allocated = Object.values(perKeyTotals).reduce((x, y) => x + y, 0);
  const diff = totalMs - allocated;
  return { allocatedMs: allocated, totalMs, unallocatedMs: diff > eps ? diff : 0, duplicatedMs: diff < -eps ? -diff : 0, ok: Math.abs(diff) <= eps };
}

/** 프레임 번호 연속성 검사. 마커 행(phase-start)은 제외. 반환: 유효 행 목록과 이슈. */
function indexRows(data) {
  const rows = data.rows.filter(r => !r.marker);
  const issues = { gaps: [], dups: [], backward: [] };
  const count = new Map();
  for (let i = 0; i < rows.length; i++) {
    count.set(rows[i].f, (count.get(rows[i].f) || 0) + 1);
    if (i === 0) continue;
    const p = rows[i - 1].f, c = rows[i].f;
    if (c === p) issues.dups.push({ f: c, index: i });
    else if (c < p) issues.backward.push({ after: p, next: c, index: i });
    else if (c !== p + 1) issues.gaps.push({ after: p, next: c, missing: c - p - 1 });
  }
  const byFrame = new Map();
  rows.forEach((r, i) => { if (count.get(r.f) === 1) byFrame.set(r.f, i); });
  return { rows, issues, byFrame, dupFrames: new Set([...count].filter(([, n]) => n > 1).map(([f]) => f)) };
}

/**
 * 마커·dt 의 지연을 원본 이벤트와의 대응으로 추정한다. L ∈ {0,1,2} 중 불일치가 가장 적은 값. 유일한 최소가 아니거나 증거가 없으면 verified=false.
 *  work: 프레임 k 에 적용 이벤트가 있으면 행 k+L 의 MeshBuild>0 이어야 하고, 프레임 k 에서 청크 생성이 돌았으면(작업 키·적용·직전 프레임 작업 키) 행 k+L 의 BuildChunk>0 이어야 한다.
 *  dt  : 청크가 적용된 프레임은 길다. 적용 프레임 k 의 행 k+L dt 평균이 가장 큰 L(2위보다 5% 이상 클 때만 확정).
 */
function pearson(a, b) { const n = a.length; if (n < 3) return null; const ma = mean(a), mb = mean(b); let sa = 0, sb = 0, sab = 0; for (let i = 0; i < n; i++) { sa += (a[i] - ma) ** 2; sb += (b[i] - mb) ** 2; sab += (a[i] - ma) * (b[i] - mb); } return sa && sb ? r3(sab / Math.sqrt(sa * sb)) : null; }
function estimateLag(data) {
  const { rows, byFrame } = indexRows(data);
  const evs = rows.map(r => parseEv(r.ev));
  const lagIdx = [0, 1, 2];
  const mism = { 0: 0, 1: 0, 2: 0 }, used = { 0: 0, 1: 0, 2: 0 }; let evidence = 0;
  const actDt = { 0: [], 1: [], 2: [] }, idleDt = { 0: [], 1: [], 2: [] };
  rows.forEach((r, i) => {
    const prev = byFrame.has(r.f - 1) ? rows[byFrame.get(r.f - 1)] : null;
    const applies = evs[i].apply.length > 0;
    const active = !!r.job || applies || (prev && !!prev.job);
    if (applies || active) evidence++;
    for (const L of lagIdx) {
      const j = byFrame.get(r.f + L); if (j === undefined) continue; const w = rows[j];
      used[L]++;
      if (applies !== (w.ms[M.MESH] > 0)) mism[L]++;
      if (active !== (w.ms[M.BUILD] > 0)) mism[L]++;
      if (r.ph !== 'pre') (active ? actDt : idleDt)[L].push(w.dt);
    }
  });
  const best = L => { const sorted = lagIdx.filter(x => used[x] > 0).sort((a, b) => mism[a] - mism[b]); return sorted.length > 1 && mism[sorted[0]] < mism[sorted[1]] ? sorted[0] : null; };
  const wl = evidence > 0 ? best() : null;
  // dt: 청크 작업이 도는(active) 프레임은 길고 유휴 프레임은 짧다. S(L)=활동 프레임의 행 k+L dt 평균 − 유휴 프레임의 행 k+L dt 평균. 실제 길이가 있는 L 에서 최대.
  const S = L => (actDt[L].length && idleDt[L].length) ? mean(actDt[L]) - mean(idleDt[L]) : -Infinity;
  const dts = lagIdx.filter(L => isFinite(S(L))).sort((a, b) => S(b) - S(a));
  let dl = dts.length > 1 && S(dts[0]) > 0 && S(dts[0]) - S(dts[1]) >= 0.01 * S(dts[0]) ? dts[0] : null;
  // 보조 확정: 같은 행의 dt 와 작업 마커 합이 가장 잘 맞으면(행 j 의 dt 는 행 j 의 마커와 같은 프레임) dt 지연 = 마커 지연. 마커 지연이 확정일 때만 사용.
  const corrAt = d => { const a = [], b = []; rows.forEach(r => { if (r.ph === 'pre') return; const w = byFrame.get(r.f + d); if (w === undefined) return; a.push(r.dt); b.push(rows[w].ms[M.BUILD] + rows[w].ms[M.MESH] + rows[w].ms[M.BILL]); }); return pearson(a, b); };
  const cs = { '-1': corrAt(-1), 0: corrAt(0), 1: corrAt(1) };
  const corrBest = cs[0] !== null && cs[-1] !== null && cs[1] !== null && cs[0] - Math.max(cs[-1], cs[1]) >= 0.05;
  if (dl === null && wl !== null && corrBest) dl = wl;  return {
    work: wl === null ? 0 : wl, dt: dl === null ? 0 : dl, workVerified: wl !== null, dtVerified: dl !== null, verified: wl !== null && dl !== null,
    detail: { mismatchByLag: mism, comparedFramesByLag: used, evidenceFrames: evidence, dtMarkerCorrByRowOffset: cs, dtActiveMinusIdleByLag: { 0: r3(S(0)), 1: r3(S(1)), 2: r3(S(2)) } },
  };
}

/**
 * 한 세션 분석. opts: { nearSet:Set<string>, lags?:{work,dt} }
 * 반환: { lag, phases[], pre, frameIssues, orphanGenMs, orphanApplyMs, conservation }
 */
function analyzeSession(data, opts = {}) {
  const nearSet = opts.nearSet || new Set();
  const est = estimateLag(data);
  const lag = Object.assign({ work: est.work, dt: est.dt }, opts.lags || {});
  lag.workVerified = opts.lags && opts.lags.work !== undefined ? 'provided' : est.workVerified;
  lag.dtVerified = opts.lags && opts.lags.dt !== undefined ? 'provided' : est.dtVerified;
  lag.detail = est.detail;
  const { rows, issues, byFrame, dupFrames } = indexRows(data);
  const evs = rows.map(r => parseEv(r.ev));
  // 상태 프레임: 중복 프레임 번호는 모호하므로 제외
  const entries = [];
  rows.forEach((r, i) => { if (!dupFrames.has(r.f)) entries.push({ i, f: r.f, r, ev: evs[i] }); });
  const entryByFrame = new Map(entries.map(e => [e.f, e]));
  const consumed = new Set();
  const rowAt = f => { const j = byFrame.get(f); return j === undefined ? null : rows[j]; };
  for (const e of entries) {
    const w = rowAt(e.f + lag.work), d = rowAt(e.f + lag.dt);
    e.work = w && !dupFrames.has(w.f) ? w : null; e.dur = d ? d.dt : null;
    if (e.work) consumed.add(byFrame.get(e.work.f));
  }
  // 위상별 묶음(처음 나타난 순서)
  const groups = new Map();
  for (const e of entries) { if (!groups.has(e.r.ph)) groups.set(e.r.ph, []); groups.get(e.r.ph).push(e); }
  const phaseResults = new Map();
  for (const [name, fs] of groups) phaseResults.set(name, analyzePhase(name, fs, entryByFrame, lag, nearSet, data, rows, byFrame));
  // 보존 검사: 전 행의 마커 합 = 프레임에 귀속된 합 + 고아(귀속 프레임이 없는 행)
  const orphan = [0, 0, 0, 0, 0, 0, 0, 0], total = [0, 0, 0, 0, 0, 0, 0, 0], attributed = [0, 0, 0, 0, 0, 0, 0, 0];
  rows.forEach((r, i) => { for (let m = 0; m < 8; m++) { total[m] += r.ms[m]; if (!consumed.has(i)) orphan[m] += r.ms[m]; else attributed[m] += r.ms[m]; } });
  const conservation = { totalByMarker: total.map(r3), attributedByMarker: attributed.map(r3), orphanByMarker: orphan.map(r3), ok: total.every((t, m) => Math.abs(t - attributed[m] - orphan[m]) < EPS) };
  const all = [...phaseResults.values()];
  const phases = all.filter(p => p.phase !== 'pre');
  conservation.phaseSumGenMs = r3(sum(all.map(p => p.generationMs))); conservation.phaseSumApplyMs = r3(sum(all.map(p => p.applyMs)));
  const tol = 1e-3 * all.length; // 위상별 3자리 반올림 누적 허용
  conservation.phaseSumEqualsAttributed = Math.abs(sum(all.map(p => p.generationMs)) - attributed[M.BUILD]) < tol && Math.abs(sum(all.map(p => p.applyMs)) - attributed[M.MESH] - attributed[M.BILL]) < tol;
  return { lag, phases, pre: phaseResults.get('pre') || null, frameIssues: issues, orphanGenMs: r3(orphan[M.BUILD]), orphanApplyMs: r3(orphan[M.MESH] + orphan[M.BILL]), orphanByMarker: orphan.map(r3), conservation };
}

function analyzePhase(name, fs, entryByFrame, lag, nearSet, data, rows, byFrame) {
  const evs = fs.map(e => e.ev);
  const reqs = evs.flatMap(e => e.req), apps = evs.flatMap(e => e.apply), rem = evs.flatMap(e => e.removed), keyAdd = evs.flatMap(e => e.keyAdded), add = evs.flatMap(e => e.added);
  const lastUnstable = fs.map(e => e.r.stable).lastIndexOf(0);
  const lastApplyIdx = evs.map(e => e.apply.length > 0).lastIndexOf(true);
  const durOf = e => (e.dur === null || e.dur === undefined) ? null : e.dur;
  const durSum = list => { let s = 0, missing = 0; for (const e of list) { const d = durOf(e); if (d === null) missing++; else s += d; } return { s, missing }; };
  const workOf = (e, m) => e.work ? e.work.ms[m] : 0;
  const colSum = m => sum(fs.map(e => workOf(e, m)));
  const act = lastUnstable >= 0 ? fs.slice(0, lastUnstable + 1) : [];
  // 청크별 배분
  const perKey = new Map(); let unGen = 0, unApply = 0, hiddenFinishFrames = 0, multiKeyFrames = 0, multiApplyFrames = 0, workMissingFrames = 0, startUnknownFrames = 0;
  let totalGen = 0, totalApply = 0;
  const addKey = (k, gen, apply, exact) => { const v = perKey.get(k) || { genMs: 0, applyMs: 0, exact: true, frames: 0 }; v.genMs += gen; v.applyMs += apply; v.exact = v.exact && exact; v.frames++; perKey.set(k, v); };
  const jobSpans = new Map(); let prevJobKey = null;
  fs.forEach((e, idx) => {
    const jobKey = e.r.job ? norm(e.r.job) : '';
    if (jobKey && jobKey !== prevJobKey) jobSpans.set(jobKey, (jobSpans.get(jobKey) || 0) + 1);
    prevJobKey = jobKey;
    if (!e.work) { workMissingFrames++; return; }
    const prev = entryByFrame.get(e.f - 1);
    if (!prev) startUnknownFrames++;
    const gen = e.work.ms[M.BUILD], apply = e.work.ms[M.MESH] + e.work.ms[M.BILL];
    totalGen += gen; totalApply += apply;
    const applies = [...new Set(e.ev.apply)];
    const touched = new Set(applies);
    if (prev && prev.r.job) touched.add(norm(prev.r.job));
    if (jobKey) touched.add(jobKey);
    if ((touched.size > 1 || applies.length > 1) && (gen > 0 || apply > 0)) multiKeyFrames++;
    if (applies.length > 1) multiApplyFrames++;
    if (gen > 0) { if (!touched.size) unGen += gen; else for (const k of touched) addKey(k, gen / touched.size, 0, touched.size === 1); }
    if (apply > 0) { if (!applies.length) { unApply += apply; hiddenFinishFrames++; } else for (const k of applies) addKey(k, 0, apply / applies.length, applies.length === 1); }
  });
  const perKeyObj = {}; const perKeyTotals = {};
  for (const [k, v] of perKey) { perKeyObj[k] = { genMs: r3(v.genMs), applyMs: r3(v.applyMs), totalMs: v.genMs + v.applyMs, exact: v.exact, frames: v.frames }; perKeyTotals[k] = v.genMs + v.applyMs; }
  const unallocatedMs = unGen + unApply, allocatedSum = sum(Object.values(perKeyTotals));
  const duplicateMs = Math.max(0, allocatedSum + unallocatedMs - (totalGen + totalApply) - EPS);
  const nearTimes = [], farTimes = [], nearExact = [], farExact = [];
  for (const [k, v] of Object.entries(perKeyObj)) { (nearSet.has(k) ? nearTimes : farTimes).push(v.totalMs); if (v.exact) (nearSet.has(k) ? nearExact : farExact).push(v.totalMs); }
  const actDt = act.map(durOf).filter(x => x !== null), actWork = act.filter(e => e.work).map(e => e.work.ms[M.BUILD] + e.work.ms[M.MESH] + e.work.ms[M.BILL]);
  // 이월: 첫 행의 마커는 직전 위상 마지막 프레임의 일이다(지연 1 일 때)
  let boundaryCarryInMs = 0;
  if (lag.work > 0) { const first = fs[0]; const prevState = first && entryByFrame.get(first.f - lag.work); if (first && prevState && prevState.r.ph !== name) boundaryCarryInMs = first.r.ms[M.BUILD] + first.r.ms[M.MESH] + first.r.ms[M.BILL]; }
  const settle = durSum(act), lastApply = lastApplyIdx >= 0 ? durSum(fs.slice(0, lastApplyIdx + 1)) : null, whole = durSum(fs);
  const restartedKeys = [...jobSpans].filter(([, n]) => n > 1).map(([k]) => k);
  const res = {
    phase: name, frames: fs.length, durationMs: r3(whole.s), durationMissingFrames: whole.missing,
    requested: reqs.length, applied: apps.length, appliedUnique: new Set(apps).size, removedChunks: rem.length, keyAdded: keyAdd.length, newChunks: add.length,
    requestedNear: reqs.filter(k => nearSet.has(k)).length, requestedFar: reqs.filter(k => !nearSet.has(k)).length,
    appliedNear: apps.filter(k => nearSet.has(k)).length, appliedFar: apps.filter(k => !nearSet.has(k)).length, requestedMinusApplied: reqs.length - apps.length,
    activityFrames: act.length, settleMs: r3(settle.s), settleMissingFrames: settle.missing, lastApplyMs: lastApply ? r3(lastApply.s) : null,
    generationMs: r3(colSum(M.BUILD)), voxelsMs: r3(colSum(M.VOXELS)), columnsMs: r3(colSum(M.COLUMNS)), cornersMs: r3(colSum(M.CORNERS)), meshBuildMs: r3(colSum(M.MESH)), billboardsMs: r3(colSum(M.BILL)), streamMs: r3(colSum(M.STREAM)), updateCaveMs: r3(colSum(M.CAVE)),
    applyMs: r3(colSum(M.MESH) + colSum(M.BILL)),
    boundaryCarryInMs: r3(boundaryCarryInMs),
    perKey: perKeyObj, unallocatedGenMs: r3(unGen), unallocatedApplyMs: r3(unApply), unallocatedMs: unallocatedMs < EPS ? 0 : unallocatedMs, duplicateMs: duplicateMs < EPS ? 0 : duplicateMs, totalWorkMs: totalGen + totalApply,
    multiKeyFrames, multiApplyFrames, hiddenFinishFrames, workMissingFrames, startUnknownFrames, restartedKeys,
    perChunkAttributedMs: { near: nearTimes.length ? dist(nearTimes) : null, far: farTimes.length ? dist(farTimes) : null, attributedChunks: perKey.size, exactNear: nearExact.length ? dist(nearExact) : null, exactFar: farExact.length ? dist(farExact) : null },
    frameMsAll: dist(fs.map(durOf).filter(x => x !== null)), streamMsPerFrame: dist(fs.filter(e => e.work).map(e => e.work.ms[M.STREAM])),
    frameMsActivity: dist(actDt), worstFrameMs: fs.length ? r3(Math.max(...fs.map(durOf).filter(x => x !== null))) : null,
    chunkWorkPerFrameMsActivity: dist(actWork),
  };
  Object.defineProperty(res, '_actDt', { value: actDt, enumerable: false }); Object.defineProperty(res, '_actWork', { value: actWork, enumerable: false });
  return res;
}

/** 전환 방향별 통계(측정 사이클만). 보정 전(legacy)·후 phase 객체 모두 처리한다. */
function directionStats(phases, dir) {
  const ps = phases.filter(p => /^m\d+-/.test(p.phase) && p.phase.endsWith('-' + dir)); if (!ps.length) return null;
  const f = k => ps.map(p => p[k]);
  const med = f2 => r3(pct(ps.map(f2).filter(x => x !== null && x !== undefined), 0.5));
  const p95 = f2 => r3(pct(ps.map(f2).filter(x => x !== null && x !== undefined), 0.95));
  const near = p => p.perChunkAttributedMs.near, far = p => p.perChunkAttributedMs.far;
  return {
    transitions: ps.length, requested: dist(f('requested')), applied: dist(f('applied')), appliedNear: dist(f('appliedNear')), appliedFar: dist(f('appliedFar')), removedChunks: dist(f('removedChunks')), requestedMinusApplied: dist(f('requestedMinusApplied')),
    settleMs: dist(f('settleMs')), lastApplyMs: dist(f('lastApplyMs').filter(x => x !== null)), generationMsPerTransition: dist(f('generationMs')), applyMsPerTransition: dist(f('applyMs')), meshBuildMsPerTransition: dist(f('meshBuildMs')), billboardsMsPerTransition: dist(f('billboardsMs')),
    frameMsDuringActivity_allFramesPooled: dist(ps.flatMap(p => p._actDt)), chunkWorkMsPerFrame_activityPooled: dist(ps.flatMap(p => p._actWork)),
    perChunkMs_medianOfMedians: { near: med(p => near(p) && near(p).median), far: med(p => far(p) && far(p).median) },
    perChunkMs_p95OfP95: { near: p95(p => near(p) && near(p).p95), far: p95(p => far(p) && far(p).p95) },
    totalAvgMsPerAppliedChunk: r3(sum(f('generationMs')) / sum(f('applied'))), applyAvgMsPerAppliedChunk: r3(sum(f('applyMs')) / sum(f('applied'))),
    unallocatedMsPerTransition: dist(f('unallocatedMs')), duplicateMsPerTransition: dist(f('duplicateMs')),
  };
}

/**
 * 마커별 시간 귀속 검증 보고(원본 전체). 각 마커·dt 에 대해 지연 L∈{-1,0,1,2} 별 불일치 건수를 센다.
 * 한 마커의 결과를 다른 마커에 적용하지 않는다(각각 독립 판정).
 */
function alignmentReport(data) {
  const { rows, issues, byFrame } = indexRows(data);
  const evs = rows.map(r => parseEv(r.ev));
  const Ls = [-1, 0, 1, 2];
  const out = { rows: rows.length, frameIssues: { gaps: issues.gaps.length, dups: issues.dups.length, backward: issues.backward.length }, byMarker: {}, dt: {}, nesting: {}, events: {} };
  const rowAt = f => { const j = byFrame.get(f); return j === undefined ? null : rows[j]; };
  const tab = (name, pred, get) => {
    const t = {};
    for (const L of Ls) {
      let n = 0, mis = 0, tp = 0, fp = 0, fn = 0;
      rows.forEach((r, i) => { const w = rowAt(r.f + L); if (!w) return; const expect = pred(r, i), got = get(w); n++; if (expect !== got) { mis++; if (got) fp++; else fn++; } else if (got) tp++; });
      t[L] = { compared: n, mismatch: mis, bothTrue: tp, markerWithoutEvent: fp, eventWithoutMarker: fn };
    }
    out.byMarker[name] = t; return t;
  };
  const activeOf = (r, i) => !!r.job || evs[i].apply.length > 0 || (byFrame.has(r.f - 1) && !!rows[byFrame.get(r.f - 1)].job);
  tab('MeshBuild(>0) vs 적용 이벤트', (r, i) => evs[i].apply.length > 0, w => w.ms[M.MESH] > 0);
  tab('Billboards(>0) vs 적용 이벤트', (r, i) => evs[i].apply.length > 0, w => w.ms[M.BILL] > 0);
  tab('BuildChunk(>0) vs 생성 진행(작업 키·적용·직전 프레임 작업 키)', activeOf, w => w.ms[M.BUILD] > 0);
  // 적용 이벤트 없는 프레임의 MeshBuild(숨은 종료)와 반대: 위 표의 markerWithoutEvent
  // dt: 적용(생성) 프레임은 길다 → L 별 평균 dt
  const dtBy = {};
  for (const L of Ls) { const withA = [], without = []; rows.forEach((r, i) => { const w = rowAt(r.f + L); if (!w || r.ph === 'pre') return; (activeOf(r, i) ? withA : without).push(w.dt); }); dtBy[L] = { activeMean: r3(mean(withA)), inactiveMean: r3(mean(without)), n: [withA.length, without.length] }; }
  out.dt.meanDtByLag_activeVsInactive = dtBy;
  // dt-마커 상관: 같은 행(dt[j] vs BuildChunk[j+d])
  const corr = (a, b) => { const n = a.length; if (n < 3) return null; const ma = mean(a), mb = mean(b); let sa = 0, sb = 0, sab = 0; for (let i = 0; i < n; i++) { sa += (a[i] - ma) ** 2; sb += (b[i] - mb) ** 2; sab += (a[i] - ma) * (b[i] - mb); } return sa && sb ? sab / Math.sqrt(sa * sb) : null; };
  const corrBy = {};
  for (const d of [-1, 0, 1]) { const a = [], b = []; rows.forEach(r => { const w = rowAt(r.f + d); if (!w || r.ph === 'pre') return; a.push(r.dt); b.push(w.ms[M.BUILD] + w.ms[M.MESH] + w.ms[M.BILL]); }); corrBy[d] = r3(corr(a, b)); }
  out.dt.corr_dtRow_vs_markerRowPlusD = corrBy;
  // 중첩 관계(같은 행에서): Voxels/Columns/Corners ⊂ BuildChunk, BuildChunk+MeshBuild+Billboards ⊂ Stream
  let nestSub = 0, nestSubViol = 0, nestStream = 0, nestStreamViol = 0, subWithoutBuild = 0;
  for (const r of rows) {
    const subs = r.ms[M.VOXELS] + r.ms[M.COLUMNS] + r.ms[M.CORNERS];
    nestSub++; if (subs > r.ms[M.BUILD] + 1e-3) nestSubViol++; if (subs > 0 && r.ms[M.BUILD] <= 0) subWithoutBuild++;
    nestStream++; if (r.ms[M.BUILD] + r.ms[M.MESH] + r.ms[M.BILL] > r.ms[M.STREAM] + 1e-3) nestStreamViol++;
  }
  out.nesting = { 'Voxels+Columns+Corners ≤ BuildChunk(같은 행)': { rows: nestSub, violations: nestSubViol, subMarkerWithoutBuildChunk: subWithoutBuild }, 'BuildChunk+MeshBuild+Billboards ≤ StreamNearbyFaces(같은 행)': { rows: nestStream, violations: nestStreamViol } };
  // 측정 사이클(m*)만의 대응(외부 검토의 집계 범위와 비교용): 행 f 의 적용 이벤트 유무 vs 같은 행(f)·다음 행(f+1)의 MeshBuild>0
  const mRows = rows.filter(r => /^m\d+-/.test(r.ph)); let same = 0, next = 0, nSame = 0, nNext = 0;
  for (const r of mRows) { const i = byFrame.get(r.f), ap = evs[i].apply.length > 0; nSame++; if (ap !== (r.ms[M.MESH] > 0)) same++; const w = rowAt(r.f + 1); if (w) { nNext++; if (ap !== (w.ms[M.MESH] > 0)) next++; } }
  out.measuredWindowOnly = { rows: mRows.length, applyEventVsMeshBuild_sameRowMismatch: same, comparedSame: nSame, applyEventVsMeshBuild_nextRowMismatch: next, comparedNext: nNext };
  // dt 와 상태의 독립 검사: 활동 시작(직전 프레임 유휴·이번 프레임 활동) / 끝(직전 활동·이번 유휴) 프레임에서 행 k+L 의 dt 평균
  const edge = { rising: { 0: [], 1: [], 2: [] }, falling: { 0: [], 1: [], 2: [] } };
  rows.forEach((r, i) => { const pi = byFrame.get(r.f - 1); if (pi === undefined || r.ph === 'pre') return; const a = activeOf(r, i), pa = activeOf(rows[pi], pi); const kind = a && !pa ? 'rising' : (!a && pa ? 'falling' : null); if (!kind) return; for (const L of [0, 1, 2]) { const w = rowAt(r.f + L); if (w) edge[kind][L].push(w.dt); } });
  out.dt.edgeTest = {}; for (const kind of ['rising', 'falling']) { out.dt.edgeTest[kind] = { n: edge[kind][0].length }; for (const L of [0, 1, 2]) out.dt.edgeTest[kind]['meanDtAtRowPlus' + L] = r3(mean(edge[kind][L])); }
  return out;
}

module.exports = { analyzeSession, estimateLag, validateAllocation, directionStats, alignmentReport, indexRows, parseEv, dist, pct, mean, sum, r3, norm, M };
