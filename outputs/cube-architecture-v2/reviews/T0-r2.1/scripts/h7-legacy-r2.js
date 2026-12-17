// r2 분석기(analyze-h7.js)의 시간 귀속 논리를 "그대로" 옮긴 비교용 모듈. 수정하지 않는다(보정 전 수치 재현·자체 검증 FAIL 증거용).
// r2 의 가정: 행의 마커 ms·dt 와 같은 행의 ev/job 이 같은 프레임의 일이다(지연 0). r2.1 에서 이 가정이 틀렸음을 확인했다.
// 새 분석기(h7-align.js)와 같은 모듈 인터페이스(analyzeSession, estimateLag, validateAllocation)를 제공해 같은 자체 검증을 돌릴 수 있게 했다.
'use strict';
const pct = (a, p) => { if (!a.length) return null; const s = [...a].sort((x, y) => x - y); const i = (s.length - 1) * p; const lo = Math.floor(i), hi = Math.ceil(i); return s[lo] + (s[hi] - s[lo]) * (i - lo); };
const mean = a => a.length ? a.reduce((x, y) => x + y, 0) / a.length : null;
const sd = a => { if (a.length < 2) return null; const m = mean(a); return Math.sqrt(a.reduce((x, y) => x + (y - m) ** 2, 0) / (a.length - 1)); };
const sum = a => a.reduce((x, y) => x + y, 0);
const r3 = x => x === null || x === undefined ? null : Math.round(x * 1000) / 1000;
const dist = a => ({ n: a.length, min: r3(Math.min(...a)), median: r3(pct(a, 0.5)), mean: r3(mean(a)), p95: r3(pct(a, 0.95)), p99: r3(pct(a, 0.99)), max: r3(Math.max(...a)), sd: r3(sd(a)) });
const norm = k => k.replace(/[()\s]/g, '');

function parseEv(ev) {
  const out = { req: [], apply: [], added: [], removed: [], pendAdd: [], pendDel: [] };
  for (const t of (ev || '').split(' ').filter(Boolean)) {
    let m;
    if ((m = /^S\+(\d+,\d+):(-?\d+)$/.exec(t))) out.added.push(m[1]);
    else if ((m = /^S(\d+,\d+):(-?\d+)>(-?\d+)$/.exec(t))) { if (+m[3] === -1) out.req.push(m[1]); else if (+m[2] === -1) out.apply.push(m[1]); }
    else if ((m = /^K-(\d+,\d+)$/.exec(t))) out.removed.push(m[1]);
    else if ((m = /^P\+(\d+,\d+)$/.exec(t))) out.pendAdd.push(m[1]);
    else if ((m = /^P-(\d+,\d+)$/.exec(t))) out.pendDel.push(m[1]);
  }
  return out;
}

function validateAllocation(perKeyTotals, totalMs, eps = 1e-6) {
  const allocated = Object.values(perKeyTotals).reduce((x, y) => x + y, 0);
  const diff = totalMs - allocated;
  return { allocatedMs: allocated, totalMs, unallocatedMs: diff > eps ? diff : 0, duplicatedMs: diff < -eps ? -diff : 0, ok: Math.abs(diff) <= eps };
}

function estimateLag() { return { work: 0, dt: 0, verified: false, note: 'r2 는 지연을 추정하지 않고 0 으로 가정' }; }

// 원본 r2 phaseStats 계산(코드 그대로). nearSet 은 Set<string>.
function legacyPhaseStats(data, nearSet) {
  const rows = data.rows.filter(r => !r.marker);
  const byPhase = new Map();
  for (const r of rows) { if (!byPhase.has(r.ph)) byPhase.set(r.ph, []); byPhase.get(r.ph).push(r); }
  const phaseStats = [];
  for (const [ph, rs] of byPhase) {
    if (ph === 'pre') continue;
    const ev = rs.map(r => parseEv(r.ev));
    const reqs = ev.flatMap(e => e.req), apps = ev.flatMap(e => e.apply), rem = ev.flatMap(e => e.removed), add = ev.flatMap(e => e.added);
    const lastUnstable = rs.map(r => r.stable).lastIndexOf(0);
    const act = lastUnstable >= 0 ? rs.slice(0, lastUnstable + 1) : [];
    const lastApplyIdx = ev.map(e => e.apply.length > 0).lastIndexOf(true);
    const colSum = i => sum(rs.map(r => r.ms[i]));
    const perKey = new Map(); let unallocatedMs = 0, totalT = 0;
    rs.forEach((r, i) => { const t = r.ms[0] + r.ms[4] + r.ms[5]; if (t <= 0) return; totalT += t; const keys = new Set(ev[i].apply); if (r.job) keys.add(norm(r.job)); if (!keys.size) { unallocatedMs += t; return; } for (const k of keys) perKey.set(k, (perKey.get(k) || 0) + t / keys.size); });
    const nearTimes = [...perKey].filter(([k]) => nearSet.has(k)).map(([, v]) => v), farTimes = [...perKey].filter(([k]) => !nearSet.has(k)).map(([, v]) => v);
    phaseStats.push({
      phase: ph, frames: rs.length, wallMsInPhase: r3(sum(rs.map(r => r.dt))),
      requested: reqs.length, applied: apps.length, appliedUnique: new Set(apps).size, removedChunks: rem.length, newChunks: add.length,
      requestedNear: reqs.filter(k => nearSet.has(k)).length, requestedFar: reqs.filter(k => !nearSet.has(k)).length,
      appliedNear: apps.filter(k => nearSet.has(k)).length, appliedFar: apps.filter(k => !nearSet.has(k)).length,
      requestedMinusApplied: reqs.length - apps.length,
      activityFrames: act.length, settleMs: r3(sum(act.map(r => r.dt))), lastApplyMs: lastApplyIdx >= 0 ? r3(sum(rs.slice(0, lastApplyIdx + 1).map(r => r.dt))) : null,
      generationMs: r3(colSum(0)), voxelsMs: r3(colSum(1)), columnsMs: r3(colSum(2)), cornersMs: r3(colSum(3)), meshBuildMs: r3(colSum(4)), billboardsMs: r3(colSum(5)), streamMs: r3(colSum(6)), updateCaveMs: r3(colSum(7)),
      applyMs: r3(colSum(4) + colSum(5)),
      perChunkAttributedMs: { near: perKey.size ? dist(nearTimes.length ? nearTimes : [0]) : null, far: farTimes.length ? dist(farTimes) : null, attributedChunks: perKey.size },
      frameMsActivity: act.length ? dist(act.map(r => r.dt)) : null, worstFrameMs: r3(Math.max(...rs.map(r => r.dt))),
      chunkWorkPerFrameMsActivity: act.length ? dist(act.map(r => r.ms[0] + r.ms[4] + r.ms[5])) : null,
      // 새 인터페이스용 부가 필드(r2 분석기에는 없었음: 미배분을 계산하지 않고 조용히 버렸다)
      perKey: Object.fromEntries([...perKey].map(([k, v]) => [k, { totalMs: v }])), unallocatedMs, duplicateMs: Math.max(0, sum([...perKey.values()]) - totalT), totalWorkMs: totalT,
    });
    const last = phaseStats[phaseStats.length - 1];
    Object.defineProperty(last, '_actDt', { value: act.map(r => r.dt), enumerable: false }); Object.defineProperty(last, '_actWork', { value: act.map(r => r.ms[0] + r.ms[4] + r.ms[5]), enumerable: false });
  }
  return phaseStats;
}

function analyzeSession(data, opts = {}) {
  const phases = legacyPhaseStats(data, opts.nearSet || new Set());
  return { legacy: true, lag: estimateLag(), phases, session: { phases } };
}

module.exports = { analyzeSession, estimateLag, validateAllocation, legacyPhaseStats, parseEv, dist, pct, mean, sum, r3, norm };
