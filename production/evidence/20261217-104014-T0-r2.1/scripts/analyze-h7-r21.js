// T0 r2.1 H7 재분석 CLI. 사용: node analyze-h7-r21.js <태그: r2p1|r2p2>
// 입력은 r2 원본(복사하지 않고 상대 경로로 참조). 출력은 이 증거 폴더의 out/.
'use strict';
const fs = require('fs'), path = require('path'), crypto = require('crypto');
const A = require('./h7-align.js'), L = require('./h7-legacy-r2.js');
const TAG = process.argv[2] || 'r2p1';
const EV = path.join(__dirname, '..');
const R2 = path.join(EV, '..', '20261217-094105-T0-r2');
const OUT = path.join(EV, 'out'); fs.mkdirSync(OUT, { recursive: true });
const rawPath = path.join(R2, 'raw', `${TAG}-h7.json`);
const rawBuf = fs.readFileSync(rawPath);
const data = JSON.parse(rawBuf.toString('utf8').replace(/^﻿/, ''));
const nearPath = path.join(R2, 'raw', 'r2b-B0-natural-on-before.json');
const nearSet = new Set(JSON.parse(fs.readFileSync(nearPath, 'utf8').replace(/^﻿/, '')).chunks.filter(c => c.near === 2).map(c => c.key));
const r3 = A.r3;
const published = JSON.parse(fs.readFileSync(path.join(R2, `h7-stats-${TAG}.json`), 'utf8').replace(/^﻿/, ''));

// 1) r2 수치 재현(보정 전): 원본에서 r2 논리를 그대로 돌려 게시된 통계와 대조
const legacyPhases = L.legacyPhaseStats(data, nearSet);
const reproFields = ['requested', 'applied', 'appliedNear', 'appliedFar', 'removedChunks', 'activityFrames', 'settleMs', 'lastApplyMs', 'generationMs', 'meshBuildMs', 'billboardsMs', 'applyMs'];
let reproMismatch = [];
for (const p of published.phases) { const q = legacyPhases.find(x => x.phase === p.phase); if (!q) { reproMismatch.push({ phase: p.phase, missing: true }); continue; } for (const k of reproFields) if (JSON.stringify(p[k]) !== JSON.stringify(q[k])) reproMismatch.push({ phase: p.phase, field: k, published: p[k], recomputed: q[k] }); if (JSON.stringify(p.perChunkAttributedMs) !== JSON.stringify(q.perChunkAttributedMs)) reproMismatch.push({ phase: p.phase, field: 'perChunkAttributedMs' }); if (JSON.stringify(p.frameMsActivity) !== JSON.stringify(q.frameMsActivity)) reproMismatch.push({ phase: p.phase, field: 'frameMsActivity' }); }
const legacyMeasured = legacyPhases.filter(p => p.phase !== 'pre');
const legacyDir = { OFF_to_ON: A.directionStats(legacyMeasured, 'ON'), ON_to_OFF: A.directionStats(legacyMeasured, 'OFF') };
const dirRepro = ['OFF_to_ON', 'ON_to_OFF'].map(k => ({ dir: k, settleMedian: [published[k].settleMs.median, legacyDir[k].settleMs.median], lastApplyMedian: [published[k].lastApplyMs.median, legacyDir[k].lastApplyMs.median], genMedian: [published[k].generationMsPerTransition.median, legacyDir[k].generationMsPerTransition.median], perChunkNear: [published[k].perChunkAttributedMs_medianOfMedians.near, legacyDir[k].perChunkMs_medianOfMedians.near], perChunkFar: [published[k].perChunkAttributedMs_medianOfMedians.far, legacyDir[k].perChunkMs_medianOfMedians.far], frameP95: [published[k].frameMsDuringActivity_allFramesPooled.p95, legacyDir[k].frameMsDuringActivity_allFramesPooled.p95] }));
fs.writeFileSync(path.join(OUT, `legacy-repro-${TAG}.json`), JSON.stringify({ tag: TAG, phasesCompared: published.phases.length, mismatches: reproMismatch, dirRepro, note: '원본에서 r2 논리를 다시 돌린 값과 r2 가 게시한 h7-stats-*.json 의 비교. mismatches 가 비어 있으면 보정 전 수치를 정확히 재현한 것.' }, null, 1));

// 2) 마커별 시간 귀속 검증과 지연 추정
const align = A.alignmentReport(data);
const lag = A.estimateLag(data);
fs.writeFileSync(path.join(OUT, `alignment-${TAG}.json`), JSON.stringify({ tag: TAG, estimatedLag: lag, report: align }, null, 1));

// 3) 보정 분석
const res = A.analyzeSession(data, { nearSet });
const measured = res.phases.filter(p => p.phase !== 'pre');
const dirNew = { OFF_to_ON: A.directionStats(measured, 'ON'), ON_to_OFF: A.directionStats(measured, 'OFF') };
// 위상 경계 이월(전환 시작 첫 행의 마커 = 직전 위상 마지막 프레임 작업)
const carry = measured.map(p => ({ phase: p.phase, boundaryCarryInMs: p.boundaryCarryInMs }));
// 위상 이벤트 일관성: 단계 시작 직전 행(전 위상 마지막)에는 요청 이벤트가 없고 첫 행에서 요청이 시작되는가
const rowsOnly = data.rows.filter(r => !r.marker); const startMarkers = data.rows.filter(r => r.marker);
let startCheck = { toggles: 0, requestsInFirstRowOfPhase: 0, requestsInLastRowOfPrevPhase: 0 };
for (const m of startMarkers) { if (!/-(OFF|ON)$/.test(m.ph)) continue; startCheck.toggles++; const idx = rowsOnly.findIndex(r => r.f === m.f); const prev = rowsOnly[idx], first = rowsOnly[idx + 1]; if (A.parseEv(prev.ev).req.length) startCheck.requestsInLastRowOfPrevPhase++; if (first && first.ph === m.ph && A.parseEv(first.ev).req.length) startCheck.requestsInFirstRowOfPhase++; }
// 이벤트 분류(폐기 개념 분리용)
const evTotals = { requests: 0, applies: 0, keyRemoved_Kminus: 0, keyAdded_Kplus: 0, sigAdded_Splus: 0, hiddenFinishFrames: 0, restartedKeys: 0, multiApplyFrames: 0, multiKeyFrames: 0 };
for (const p of measured) { evTotals.requests += p.requested; evTotals.applies += p.applied; evTotals.keyRemoved_Kminus += p.removedChunks; evTotals.keyAdded_Kplus += p.keyAdded; evTotals.sigAdded_Splus += p.newChunks; evTotals.hiddenFinishFrames += p.hiddenFinishFrames; evTotals.restartedKeys += p.restartedKeys.length; evTotals.multiApplyFrames += p.multiApplyFrames; evTotals.multiKeyFrames += p.multiKeyFrames; }
// 청크당 적용 키 중복(한 전환에서 같은 키가 2회 이상 적용?)
let dupApplyKeys = 0; for (const p of measured) if (p.applied !== p.appliedUnique) dupApplyKeys += p.applied - p.appliedUnique;
evTotals.duplicateAppliesWithinTransition = dupApplyKeys;

// 4) 측정 횟수·유효 표본 검증
const mPhases = measured.filter(p => /^m\d+-/.test(p.phase)), wPhases = measured.filter(p => /^w\d+-/.test(p.phase));
const sampleCheck = { warmupPhases: wPhases.length, warmupCycles: wPhases.length / 2, measuredPhases: mPhases.length, measuredCyclesPerDirection: { OFF: mPhases.filter(p => p.phase.endsWith('OFF')).length, ON: mPhases.filter(p => p.phase.endsWith('ON')).length }, expected: { warmupCycles: data.params.warmup, measuredCycles: data.params.cycles }, finishReason: data.finishReason, hitMax: data.phases.filter(p => p.hitMax).length, frameIssues: { gaps: res.frameIssues.gaps.length, dups: res.frameIssues.dups.length, backward: res.frameIssues.backward.length }, phasesWithAllExpected: mPhases.every(p => p.requested === 144 && p.applied === 144), phasesWithWorkMissingFrames: mPhases.filter(p => p.workMissingFrames > 0).map(p => p.phase), phasesWithDurationMissing: mPhases.filter(p => p.durationMissingFrames > 0).map(p => p.phase) };

// 5) 보정 전·후 비교표
const D = d => d ? { median: d.median, p95: d.p95, max: d.max, n: d.n } : null;
const pick = (dirObj, name) => ({
  requested: D(dirObj.requested), applied: D(dirObj.applied), appliedNear: D(dirObj.appliedNear), appliedFar: D(dirObj.appliedFar),
  generationMsPerTransition: D(dirObj.generationMsPerTransition), applyMsPerTransition: D(dirObj.applyMsPerTransition),
  frameMsActivityPooled: D(dirObj.frameMsDuringActivity_allFramesPooled), chunkWorkMsPerFramePooled: D(dirObj.chunkWorkMsPerFrame_activityPooled),
  perChunkMs_medianOfMedians: dirObj.perChunkMs_medianOfMedians, perChunkMs_p95OfP95: dirObj.perChunkMs_p95OfP95,
  lastApplyMs: D(dirObj.lastApplyMs), settleMs: D(dirObj.settleMs), unallocatedMsPerTransition: D(dirObj.unallocatedMsPerTransition), duplicateMsPerTransition: D(dirObj.duplicateMsPerTransition),
});
const compare = { tag: TAG, units: { time: 'ms(실시간, Time.unscaledDeltaTime·ProfilerRecorder Scripts 마커)', stats: 'n=전환 횟수(전환별 합계의 분포) 또는 풀링한 프레임 수. median=중앙값, p95=선형 보간 95백분위' }, legacy: {}, r21: {} };
for (const k of ['OFF_to_ON', 'ON_to_OFF']) { compare.legacy[k] = pick(legacyDir[k], k); compare.r21[k] = pick(dirNew[k], k); }
// 6) 전환별 총 시간 보존(합계)
const preserve = mPhases.map(p => { const q = legacyPhases.find(x => x.phase === p.phase); return { phase: p.phase, legacyGenMs: q.generationMs, r21GenMs: p.generationMs, legacyApplyMs: q.applyMs, r21ApplyMs: p.applyMs, carryInMs: p.boundaryCarryInMs, genDiff: r3(p.generationMs - q.generationMs), applyDiff: r3(p.applyMs - q.applyMs), r21UnallocatedMs: p.unallocatedMs, legacyUnallocatedMs: q.unallocatedMs, r21DuplicateMs: p.duplicateMs, legacyDuplicateMs: q.duplicateMs, legacyTotalWorkMs: r3(q.totalWorkMs), r21TotalWorkMs: r3(p.totalWorkMs) }; });
const sumOf = (arr, k) => r3(arr.reduce((x, y) => x + (y[k] || 0), 0)); // 반올림 없는 원값을 합산
const preserveSummary = { transitions: preserve.length, legacy: { unallocatedMsTotal: sumOf(preserve, 'legacyUnallocatedMs'), perTransitionMedian: r3(A.pct(preserve.map(x => x.legacyUnallocatedMs), 0.5)), duplicateMsTotal: sumOf(preserve, 'legacyDuplicateMs'), totalWorkMs: sumOf(preserve, 'legacyTotalWorkMs') }, r21: { unallocatedMsTotal: sumOf(preserve, 'r21UnallocatedMs'), duplicateMsTotal: sumOf(preserve, 'r21DuplicateMs'), totalWorkMs: sumOf(preserve, 'r21TotalWorkMs') }, maxAbsGenDiffPerTransition: r3(Math.max(...preserve.map(x => Math.abs(x.genDiff)))), maxAbsApplyDiffPerTransition: r3(Math.max(...preserve.map(x => Math.abs(x.applyDiff)))), maxCarryInMs: r3(Math.max(...preserve.map(x => x.carryInMs))) };
// 7) 오귀속: r2 가 시간을 배정한 키가 실제 그 프레임의 작업 키 집합에 없던 양(근사 지표)
(function misattribution() {
  const { rows, byFrame } = A.indexRows(data); const evs = rows.map(r => A.parseEv(r.ev)); let total = 0, wrong = 0;
  rows.forEach((r, i) => { const t = r.ms[0] + r.ms[4] + r.ms[5]; if (t <= 0 || r.ph === 'pre') return; total += t; const legacyKeys = new Set(evs[i].apply); if (r.job) legacyKeys.add(A.norm(r.job)); if (!legacyKeys.size) { wrong += t; return; } const pi = byFrame.get(r.f - 1); if (pi === undefined) return; const pr = rows[pi]; const ppi = byFrame.get(r.f - 2); const truth = new Set(evs[pi].apply); if (pr.job) truth.add(A.norm(pr.job)); if (ppi !== undefined && rows[ppi].job) truth.add(A.norm(rows[ppi].job)); // 프레임 f-1 에서 만졌을 수 있는 키: 그 프레임 적용·끝 작업·직전 프레임 끝 작업
    let hit = 0; for (const k of legacyKeys) if (truth.has(k)) hit++; wrong += t * (1 - hit / legacyKeys.size); });
  preserveSummary.legacyMisattributedMsApprox = r3(wrong); preserveSummary.legacyAllocatableMs = r3(total);
})();
const rowHashes = { rawFile: path.relative(EV, rawPath), sha256: crypto.createHash('sha256').update(rawBuf).digest('hex') };

const report = { tag: TAG, source: rowHashes, env: data.env, params: data.params, finishReason: data.finishReason, nearChunks: [...nearSet], lag, sampleCheck, frameIssues: res.frameIssues, startCheck, evTotals, conservation: res.conservation, orphanGenMs: res.orphanGenMs, orphanApplyMs: res.orphanApplyMs, preserveSummary, carry,
  idle: (() => { const idle = res.phases.find(p => p.phase === 'idle'); return idle ? { frames: idle.frames, frameMs: idle.frameMsAll, streamNearbyFacesMs: idle.streamMsPerFrame } : null; })(),
  OFF_to_ON: dirNew.OFF_to_ON, ON_to_OFF: dirNew.ON_to_OFF, phases: res.phases };
fs.writeFileSync(path.join(OUT, `h7-r21-${TAG}.json`), JSON.stringify(report, null, 1));
fs.writeFileSync(path.join(OUT, `compare-stats-${TAG}.json`), JSON.stringify({ compare, preserve, preserveSummary }, null, 1));

// 요약 출력
const f = x => x === null || x === undefined ? '-' : x;
const row = (label, a, b) => `| ${label} | ${f(a && a.median)} / ${f(a && a.p95)} / ${f(a && a.max)} | ${f(b && b.median)} / ${f(b && b.p95)} / ${f(b && b.max)} |`;
const md = [`# ${TAG} 보정 전(r2)·후(r2.1) 비교`, '', `- 표기: 중앙값 / P95 / 최대 (ms, 전환 ${mPhases.length / 2}회씩; 프레임 풀링 항목은 프레임 수 n)`, `- 지연 추정: work=${lag.work}(확정 ${lag.workVerified}), dt=${lag.dt}(확정 ${lag.dtVerified})`, ''];
for (const k of ['OFF_to_ON', 'ON_to_OFF']) {
  const a = compare.legacy[k], b = compare.r21[k];
  md.push(`## ${k}`, '| 항목 | r2(보정 전) | r2.1(보정 후) |', '|---|---|---|', row('생성 요청', a.requested, b.requested), row('적용', a.applied, b.applied), row('적용 근접', a.appliedNear, b.appliedNear), row('적용 원거리', a.appliedFar, b.appliedFar), row('생성 합계 ms/전환', a.generationMsPerTransition, b.generationMsPerTransition), row('적용 합계 ms/전환', a.applyMsPerTransition, b.applyMsPerTransition),
    row('안정화까지 ms', a.settleMs, b.settleMs), row('마지막 적용까지 ms', a.lastApplyMs, b.lastApplyMs), row('프레임 시간 ms(작업 구간 풀링)', a.frameMsActivityPooled, b.frameMsActivityPooled), row('프레임당 청크 작업 ms(풀링)', a.chunkWorkMsPerFramePooled, b.chunkWorkMsPerFramePooled),
    `| 청크당 근사 ms(전환별 중앙값의 중앙값) 근접/원거리 | ${f(a.perChunkMs_medianOfMedians.near)} / ${f(a.perChunkMs_medianOfMedians.far)} | ${f(b.perChunkMs_medianOfMedians.near)} / ${f(b.perChunkMs_medianOfMedians.far)} |`,
    `| 청크당 근사 ms(전환별 P95의 P95) 근접/원거리 | ${f(a.perChunkMs_p95OfP95.near)} / ${f(a.perChunkMs_p95OfP95.far)} | ${f(b.perChunkMs_p95OfP95.near)} / ${f(b.perChunkMs_p95OfP95.far)} |`,
    row('미배분 ms/전환', a.unallocatedMsPerTransition, b.unallocatedMsPerTransition), row('중복 배분 ms/전환', a.duplicateMsPerTransition, b.duplicateMsPerTransition), '');
}
md.push('## 보존·미배분', '```json', JSON.stringify(preserveSummary, null, 1), '```', '', '## 표본 점검', '```json', JSON.stringify(sampleCheck, null, 1), '```', '', '## 이벤트 합계(측정 전환 전체)', '```json', JSON.stringify(evTotals, null, 1), '```');
fs.writeFileSync(path.join(OUT, `compare-stats-${TAG}.md`), md.join('\n'));
console.log(md.join('\n'));
console.log('\nrepro mismatches:', reproMismatch.length, JSON.stringify(dirRepro));
console.log('startCheck', JSON.stringify(startCheck), 'conservation', JSON.stringify(res.conservation));
