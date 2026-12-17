// T0 r2 H7 비용 통계(Node.js). 사용: node analyze-h7.js <태그> [--near-from=<스냅샷 json 경로>]
// 입력 raw\<태그>-h7.json(40-h7-run.cs 의 프레임 행). 출력 h7-stats-<태그>.json / .md. 성능 예산·목표 FPS 는 판정하지 않는다(현재 값만 기록).
const fs = require('fs'), path = require('path');
const TAG = process.argv[2] || 'r2p1';
const nearArg = (process.argv.find(a => a.startsWith('--near-from=')) || '').split('=')[1];
const EV = path.join(__dirname, '..');
const data = JSON.parse(fs.readFileSync(path.join(EV, 'raw', `${TAG}-h7.json`), 'utf8').replace(/^﻿/, ''));
const nearPath = nearArg || path.join(EV, 'raw', 'r2b-B0-natural-on-before.json');
const nearSet = new Set(JSON.parse(fs.readFileSync(nearPath, 'utf8').replace(/^﻿/, '')).chunks.filter(c => c.near === 2).map(c => c.key));
const norm = k => k.replace(/[()\s]/g, '');
const pct = (a, p) => { if (!a.length) return null; const s = [...a].sort((x, y) => x - y); const i = (s.length - 1) * p; const lo = Math.floor(i), hi = Math.ceil(i); return s[lo] + (s[hi] - s[lo]) * (i - lo); };
const mean = a => a.length ? a.reduce((x, y) => x + y, 0) / a.length : null;
const sd = a => { if (a.length < 2) return null; const m = mean(a); return Math.sqrt(a.reduce((x, y) => x + (y - m) ** 2, 0) / (a.length - 1)); };
const sum = a => a.reduce((x, y) => x + y, 0);
const r3 = x => x === null || x === undefined ? null : Math.round(x * 1000) / 1000;
const dist = a => ({ n: a.length, min: r3(Math.min(...a)), median: r3(pct(a, 0.5)), mean: r3(mean(a)), p95: r3(pct(a, 0.95)), p99: r3(pct(a, 0.99)), max: r3(Math.max(...a)), sd: r3(sd(a)) });

const MARK = data.markers; // [BuildChunk, Voxels, Columns, Corners, MeshBuild, Billboards, StreamNearbyFaces, UpdateCave]
const rows = data.rows.filter(r => !r.marker);
const byPhase = new Map();
for (const r of rows) { if (!byPhase.has(r.ph)) byPhase.set(r.ph, []); byPhase.get(r.ph).push(r); }
const STABLE = data.params.stableFrames;

function parseEv(ev) { const out = { req: [], apply: [], added: [], removed: [], pendAdd: [], pendDel: [] }; for (const t of (ev || '').split(' ').filter(Boolean)) { let m;
  if ((m = /^S\+(\d+,\d+):(-?\d+)$/.exec(t))) out.added.push(m[1]);
  else if ((m = /^S(\d+,\d+):(-?\d+)>(-?\d+)$/.exec(t))) { if (+m[3] === -1) out.req.push(m[1]); else if (+m[2] === -1) out.apply.push(m[1]); }
  else if ((m = /^K-(\d+,\d+)$/.exec(t))) out.removed.push(m[1]);
  else if ((m = /^P\+(\d+,\d+)$/.exec(t))) out.pendAdd.push(m[1]);
  else if ((m = /^P-(\d+,\d+)$/.exec(t))) out.pendDel.push(m[1]); }
  return out; }

const phaseStats = [];
for (const [ph, rs] of byPhase) {
  if (ph === 'pre') continue;
  const ev = rs.map(r => parseEv(r.ev));
  const reqs = ev.flatMap(e => e.req), apps = ev.flatMap(e => e.apply), rem = ev.flatMap(e => e.removed), add = ev.flatMap(e => e.added);
  const lastUnstable = rs.map(r => r.stable).lastIndexOf(0);
  const act = lastUnstable >= 0 ? rs.slice(0, lastUnstable + 1) : [];
  const lastApplyIdx = ev.map(e => e.apply.length > 0).lastIndexOf(true);
  const colSum = i => sum(rs.map(r => r.ms[i]));
  // 청크별 시간 귀속(근사): 프레임의 BuildChunk 시간을 그 프레임에 적용된 키들과 프레임 끝에 진행 중인 작업 키에 균등 분배
  const perKey = new Map();
  rs.forEach((r, i) => { const t = r.ms[0] + r.ms[4] + r.ms[5]; if (t <= 0) return; const keys = new Set(ev[i].apply); if (r.job) keys.add(norm(r.job)); if (!keys.size) return; for (const k of keys) perKey.set(k, (perKey.get(k) || 0) + t / keys.size); });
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
  });
}
const idle = (byPhase.get('idle') || []);
const idleStats = { frames: idle.length, frameMs: idle.length ? dist(idle.map(r => r.dt)) : null, streamMs: idle.length ? dist(idle.map(r => r.ms[6])) : null };
const measured = phaseStats.filter(p => /^m\d+-/.test(p.phase)), warm = phaseStats.filter(p => /^w\d+-/.test(p.phase));
const dirStats = dir => {
  const ps = measured.filter(p => p.phase.endsWith('-' + dir)); if (!ps.length) return null;
  const f = k => ps.map(p => p[k]);
  const allFrames = ps.flatMap(p => (byPhase.get(p.phase) || []).slice(0, p.activityFrames).map(r => r.dt));
  const chunkFrames = ps.flatMap(p => (byPhase.get(p.phase) || []).slice(0, p.activityFrames).map(r => r.ms[0] + r.ms[4] + r.ms[5]));
  const perChunkNear = ps.flatMap(p => []), allNear = [], allFar = [];
  return { transitions: ps.length, requested: dist(f('requested')), applied: dist(f('applied')), appliedNear: dist(f('appliedNear')), appliedFar: dist(f('appliedFar')), removedChunks: dist(f('removedChunks')), requestedMinusApplied: dist(f('requestedMinusApplied')),
    settleMs: dist(f('settleMs')), lastApplyMs: dist(f('lastApplyMs')), generationMsPerTransition: dist(f('generationMs')), applyMsPerTransition: dist(f('applyMs')), meshBuildMsPerTransition: dist(f('meshBuildMs')), billboardsMsPerTransition: dist(f('billboardsMs')),
    voxelsMsPerTransition: dist(f('voxelsMs')), columnsMsPerTransition: dist(f('columnsMs')),
    frameMsDuringActivity_allFramesPooled: dist(allFrames), chunkWorkMsPerFrame_activityPooled: dist(chunkFrames),
    perChunkAttributedMs_medianOfMedians: { near: r3(pct(ps.map(p => p.perChunkAttributedMs.near && p.perChunkAttributedMs.near.median).filter(x => x !== null && x !== undefined), 0.5)), far: r3(pct(ps.map(p => p.perChunkAttributedMs.far && p.perChunkAttributedMs.far.median).filter(x => x !== null && x !== undefined), 0.5)) },
    perChunkAttributedMs_p95OfP95: { near: r3(pct(ps.map(p => p.perChunkAttributedMs.near && p.perChunkAttributedMs.near.p95).filter(x => x !== null && x !== undefined), 0.95)), far: r3(pct(ps.map(p => p.perChunkAttributedMs.far && p.perChunkAttributedMs.far.p95).filter(x => x !== null && x !== undefined), 0.95)) },
    totalAvgMsPerAppliedChunk: r3(sum(f('generationMs')) / sum(f('applied')) ), applyAvgMsPerAppliedChunk: r3(sum(f('applyMs')) / sum(f('applied'))) };
};
const unique = a => [...new Set(a)];
const report = {
  tag: TAG, source: `raw/${TAG}-h7.json`, finishReason: data.finishReason, params: data.params, env: data.env, wallSeconds: r3(data.wallSeconds), startFrame: data.startFrame, endFrame: data.endFrame,
  nearChunksUsed: [...nearSet], nearSource: path.relative(EV, nearPath),
  method: { sampling: '프레임당 1회(Application.onBeforeRender). 시간은 ProfilerRecorder(Scripts 마커 합, 프레임 단위)와 Time.unscaledDeltaTime. 구획 이벤트는 프레임 단위 서명/대기열/키 변화', stable: `연속 ${STABLE} 프레임 동안 작업 없음·signature -1 없음·대기 0·스트림 남은 것 0·지하 조명 혼합 도달`, attribution: '구획별 시간은 프레임 합을 그 프레임에 적용된 키와 진행 중 작업 키에 균등 분배한 근사값', generation: 'BuildChunk 마커(RunChunk, 메인 스레드)', apply: 'MeshBuild+Billboards 마커(FinishChunk 안). FinishChunk 의 나머지(재질 배열 등)는 별도 마커가 없어 미분리' },
  idle: idleStats, cold: phaseStats.filter(p => p.phase === 'w00-OFF').map(p => ({ phase: p.phase, settleMs: p.settleMs, generationMs: p.generationMs, applied: p.applied })),
  warmupPhases: warm.map(p => ({ phase: p.phase, requested: p.requested, applied: p.applied, settleMs: p.settleMs, generationMs: p.generationMs })),
  OFF_to_ON: dirStats('ON'), ON_to_OFF: dirStats('OFF'),
  phases: phaseStats,
};
fs.writeFileSync(path.join(EV, `h7-stats-${TAG}.json`), JSON.stringify(report, null, 1));
const D = d => d ? `중앙 ${d.median} / P95 ${d.p95} / 최대 ${d.max} (n=${d.n})` : '-';
const md = [];
md.push(`# H7 비용 통계 (${TAG})`, '', `- 환경: ${data.env.cpu} / ${data.env.gpu} / RAM ${data.env.ramMB}MB / ${data.env.os} / Unity ${data.env.unity} ${data.env.editor ? 'Editor' : 'Player'} / ${data.env.gfxApi} / ${data.env.screen.join('x')} / vSync ${data.env.vSync} / debugBuild ${data.env.debugBuild}`,
  `- 반복: 예열 ${data.params.warmup} + 측정 ${data.params.cycles} 사이클(각 OFF·ON), 기준 구간 ${data.params.idle} 프레임, 안정 판정 ${STABLE} 프레임, 종료: ${data.finishReason}`, `- 근접 청크(${nearSet.size}): ${[...nearSet].join(' ')}`, '',
  '## 기준(토글 없음) 프레임 시간', `- 프레임 ms: ${D(idleStats.frameMs)}`, `- StreamNearbyFaces ms: ${D(idleStats.streamMs)}`, '');
for (const [name, d] of [['OFF→ON(단면 설정)', report.OFF_to_ON], ['ON→OFF(단면 해제)', report.ON_to_OFF]]) {
  if (!d) continue;
  md.push(`## ${name} — 측정 ${d.transitions}회`, `| 항목 | 값 |`, `|---|---|`,
    `| 생성 요청(서명 -1 표시) | ${D(d.requested)} |`, `| 적용(서명 -1→값) | ${D(d.applied)} (근접 ${D(d.appliedNear)}; 원거리 ${D(d.appliedFar)}) |`, `| 폐기(청크 제거) | ${D(d.removedChunks)} |`, `| 요청−적용 | ${D(d.requestedMinusApplied)} |`,
    `| 안정화까지(ms, 실시간) | ${D(d.settleMs)} |`, `| 마지막 적용까지(ms) | ${D(d.lastApplyMs)} |`,
    `| 생성 합계 ms/전환(BuildChunk) | ${D(d.generationMsPerTransition)} |`, `| 적용 합계 ms/전환(MeshBuild+Billboards) | ${D(d.applyMsPerTransition)} |`,
    `| 적용 청크당 평균 생성 ms | ${d.totalAvgMsPerAppliedChunk} |`, `| 적용 청크당 평균 적용 ms | ${d.applyAvgMsPerAppliedChunk} |`,
    `| 구획별 근사 시간 ms(청크당, 전환별 중앙값의 중앙값) | 근접 ${d.perChunkAttributedMs_medianOfMedians.near} / 원거리 ${d.perChunkAttributedMs_medianOfMedians.far} |`,
    `| 구획별 근사 시간 ms(전환별 P95의 P95) | 근접 ${d.perChunkAttributedMs_p95OfP95.near} / 원거리 ${d.perChunkAttributedMs_p95OfP95.far} |`,
    `| 프레임 시간 ms(작업 구간 프레임 합산) | ${D(d.frameMsDuringActivity_allFramesPooled)} |`, `| 프레임당 구획 작업 ms(작업 구간) | ${D(d.chunkWorkMsPerFrame_activityPooled)} |`, '');
}
md.push('## 콜드(재생 후 첫 전환)와 예열', ...report.warmupPhases.map(p => `- ${p.phase}: 요청 ${p.requested} 적용 ${p.applied} 안정화 ${p.settleMs}ms 생성합 ${p.generationMs}ms`), '');
fs.writeFileSync(path.join(EV, `h7-stats-${TAG}.md`), md.join('\n'));
console.log(md.join('\n'));
