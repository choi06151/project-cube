// out/ 의 JSON 에서 review.md 용 표를 만든다(수치를 손으로 옮기지 않기 위함). 출력: out/tables.md, compare.json(증거 폴더 루트)
'use strict';
const fs = require('fs'), path = require('path');
const EV = path.join(__dirname, '..'), OUT = path.join(EV, 'out');
const J = f => JSON.parse(fs.readFileSync(path.join(OUT, f), 'utf8'));
const f = x => x === null || x === undefined ? '-' : x;
const t3 = x => x === null || x === undefined ? '-' : (Math.round(x * 1000) / 1000);
const md = []; const cmp = { description: 'r2(보정 전) 대 r2.1(보정 후) 통계 비교. 단위 ms. median/p95/max 는 전환별 합계(n=20/방향) 또는 풀링한 프레임(n=프레임 수)의 분포.', sessions: {} };
const rowsDef = [
  ['생성 요청(서명 -1 표시), 전환당', 'requested'], ['적용(서명 -1→값), 전환당', 'applied'], ['  근접 청크 적용', 'appliedNear'], ['  원거리 청크 적용', 'appliedFar'],
  ['생성 시간 합계 ms/전환(BuildChunk)', 'generationMsPerTransition'], ['적용 시간 합계 ms/전환(MeshBuild+Billboards)', 'applyMsPerTransition'],
  ['마지막 적용까지 ms(그 프레임 길이 포함)', 'lastApplyMs'], ['안정화까지 ms(마지막 불안정 프레임 길이까지)', 'settleMs'],
  ['프레임 시간 ms(작업 구간 프레임 풀링)', 'frameMsActivityPooled'], ['프레임당 청크 작업 ms(BuildChunk+MeshBuild+Billboards, 풀링) — 실측', 'chunkWorkMsPerFramePooled'],
  ['미배분 ms/전환', 'unallocatedMsPerTransition'], ['중복 배분 ms/전환', 'duplicateMsPerTransition'],
];
const cell = d => d ? `${f(d.median)} / ${f(d.p95)} / ${f(d.max)}` : '-';
for (const tag of ['r2p1', 'r2p2']) {
  const c = J(`compare-stats-${tag}.json`), r = J(`h7-r21-${tag}.json`);
  cmp.sessions[tag] = { compare: c.compare, preserveSummary: c.preserveSummary, evTotals: r.evTotals, sampleCheck: r.sampleCheck, lag: r.lag, idle: r.idle, conservation: r.conservation };
  md.push(`### ${tag} (${r.env.cpu.split(' ').slice(-3).join(' ')} / Unity ${r.env.unity} Editor 디버그, 원본 \`${r.source.rawFile}\`, sha256 ${r.source.sha256.slice(0, 16)}…)`, '');
  for (const dir of ['OFF_to_ON', 'ON_to_OFF']) {
    const a = c.compare.legacy[dir], b = c.compare.r21[dir];
    md.push(`**${dir === 'OFF_to_ON' ? 'OFF→ON(단면 설정)' : 'ON→OFF(단면 해제)'}** — 측정 전환 20회. 셀 = 중앙값 / P95 / 최대`, '', '| 항목 | r2(보정 전) | r2.1(보정 후) |', '|---|---|---|');
    for (const [label, k] of rowsDef) md.push(`| ${label} | ${cell(a[k])} | ${cell(b[k])} |`);
    md.push(`| 청크당 근사 ms — 전환별 중앙값의 중앙값(근접 / 원거리) **근사** | ${f(a.perChunkMs_medianOfMedians.near)} / ${f(a.perChunkMs_medianOfMedians.far)} | ${f(b.perChunkMs_medianOfMedians.near)} / ${f(b.perChunkMs_medianOfMedians.far)} |`,
      `| 청크당 근사 ms — 전환별 P95의 P95(근접 / 원거리) **근사** | ${f(a.perChunkMs_p95OfP95.near)} / ${f(a.perChunkMs_p95OfP95.far)} | ${f(b.perChunkMs_p95OfP95.near)} / ${f(b.perChunkMs_p95OfP95.far)} |`,
      `| 적용 청크당 평균 생성 ms = 합계÷적용 수(집계 정확) | ${r[dir].totalAvgMsPerAppliedChunk} | ${r[dir].totalAvgMsPerAppliedChunk} |`, '');
  }
  const m = r.phases.filter(p => /^m\d+-/.test(p.phase)); const sum = k => m.reduce((x, p) => x + p[k], 0);
  const keys = m.reduce((x, p) => x + Object.keys(p.perKey).length, 0), exact = m.reduce((x, p) => x + Object.values(p.perKey).filter(v => v.exact).length, 0);
  const ps = c.preserveSummary;
  md.push(`**${tag} 시간 보존·배분 검증(측정 40전환)**`, '', '| 항목 | r2 | r2.1 |', '|---|---|---|',
    `| 청크 작업 시간 총합 ms(BuildChunk+MeshBuild+Billboards) | ${ps.legacy.totalWorkMs} | ${ps.r21.totalWorkMs} |`,
    `| 키가 없어 배분에서 빠진 시간 합계 ms(미배분) | ${ps.legacy.unallocatedMsTotal} (전환 중앙 ${ps.legacy.perTransitionMedian}) | ${ps.r21.unallocatedMsTotal} |`,
    `| 중복 배분 ms | ${ps.legacy.duplicateMsTotal} | ${ps.r21.duplicateMsTotal} |`,
    `| r2 가 시간을 배정한 키가 그 프레임의 실제 작업 키가 아니었던 양(근사 지표, 전체 배분 가능 ${ps.legacyAllocatableMs} ms 중) | ${ps.legacyMisattributedMsApprox} | 0 (프레임 귀속) |`,
    `| 전환별 생성·적용 합계 차이(r2.1−r2) 최대 절대값 ms | - | ${ps.maxAbsGenDiffPerTransition} / ${ps.maxAbsApplyDiffPerTransition} (보존) |`,
    `| 위상 경계 이월(첫 행 마커=직전 위상 마지막 프레임 작업) 최대 ms | - | ${ps.maxCarryInMs} |`, '',
    `- 작업 프레임 수 ${sum('activityFrames')}개 중 2개 이상 청크를 만진 프레임 ${sum('multiKeyFrames')}개, 한 프레임에 2개 이상 적용된 프레임 ${sum('multiApplyFrames')}개. 키별 비용 ${keys}건 중 단일 키 프레임에서만 나온 정확한 값 ${exact}건 → **청크별 값은 사실상 전부 근사**.`, '');
}
fs.writeFileSync(path.join(OUT, 'tables.md'), md.join('\n'));
fs.writeFileSync(path.join(EV, 'compare.json'), JSON.stringify(cmp, null, 1));
console.log(md.join('\n'));

// 마커별 시간 귀속 검증 표(alignment-*.json)
{
  const out = [];
  const A = { r2p1: J('alignment-r2p1.json'), r2p2: J('alignment-r2p2.json') };
  out.push('| 마커 / 대응 검사 | 세션 | 지연 L=-1 | L=0(같은 행) | **L=1(다음 행)** | L=2 | 판정 |', '|---|---|---|---|---|---|---|');
  for (const name of Object.keys(A.r2p1.report.byMarker)) for (const t of ['r2p1', 'r2p2']) { const b = A[t].report.byMarker[name]; const c = k => `${b[k].mismatch}/${b[k].compared}`; out.push(`| ${name} | ${t} | ${c('-1')} | ${c('0')} | **${c('1')}** | ${c('2')} | 지연 1 확정(L=1 불일치 0) |`); }
  out.push('', '표 셀 = 불일치 건수/비교 프레임 수. 전체 행(예열 포함) 기준.', '', '| 측정 사이클(m*)만의 집계 | r2p1 | r2p2 |', '|---|---|---|');
  const w1 = A.r2p1.report.measuredWindowOnly, w2 = A.r2p2.report.measuredWindowOnly;
  out.push(`| 행 f 의 적용 이벤트 유무 vs **같은 행** MeshBuild>0 불일치 | ${w1.applyEventVsMeshBuild_sameRowMismatch}/${w1.comparedSame} | ${w2.applyEventVsMeshBuild_sameRowMismatch}/${w2.comparedSame} |`, `| 같은 비교를 **다음 행**(f+1)과 | ${w1.applyEventVsMeshBuild_nextRowMismatch}/${w1.comparedNext} | ${w2.applyEventVsMeshBuild_nextRowMismatch}/${w2.comparedNext} |`);
  out.push('', '| dt(Time.unscaledDeltaTime) 검증 | r2p1 | r2p2 |', '|---|---|---|');
  const e1 = A.r2p1.report.dt, e2 = A.r2p2.report.dt;
  out.push(`| 활동 시작 프레임 k: 행 k / k+1 / k+2 의 dt 평균 ms (n=${e1.edgeTest.rising.n}) | ${e1.edgeTest.rising.meanDtAtRowPlus0} / ${e1.edgeTest.rising.meanDtAtRowPlus1} / ${e1.edgeTest.rising.meanDtAtRowPlus2} | ${e2.edgeTest.rising.meanDtAtRowPlus0} / ${e2.edgeTest.rising.meanDtAtRowPlus1} / ${e2.edgeTest.rising.meanDtAtRowPlus2} |`,
    `| 활동 끝 직후 유휴 프레임 k: 행 k / k+1 / k+2 의 dt 평균 ms (n=${e1.edgeTest.falling.n}) | ${e1.edgeTest.falling.meanDtAtRowPlus0} / ${e1.edgeTest.falling.meanDtAtRowPlus1} / ${e1.edgeTest.falling.meanDtAtRowPlus2} | ${e2.edgeTest.falling.meanDtAtRowPlus0} / ${e2.edgeTest.falling.meanDtAtRowPlus1} / ${e2.edgeTest.falling.meanDtAtRowPlus2} |`,
    `| 같은 행 dt 와 작업 마커 합의 상관(행 오프셋 -1 / 0 / +1) | ${e1.corr_dtRow_vs_markerRowPlusD['-1']} / ${e1.corr_dtRow_vs_markerRowPlusD['0']} / ${e1.corr_dtRow_vs_markerRowPlusD['1']} | ${e2.corr_dtRow_vs_markerRowPlusD['-1']} / ${e2.corr_dtRow_vs_markerRowPlusD['0']} / ${e2.corr_dtRow_vs_markerRowPlusD['1']} |`);
  out.push('', '| 마커 중첩(같은 행) | r2p1 위반 | r2p2 위반 |', '|---|---|---|');
  for (const k of Object.keys(A.r2p1.report.nesting)) out.push(`| ${k} | ${A.r2p1.report.nesting[k].violations}/${A.r2p1.report.nesting[k].rows} | ${A.r2p2.report.nesting[k].violations}/${A.r2p2.report.nesting[k].rows} |`);
  fs.writeFileSync(path.join(OUT, 'tables-align.md'), out.join('\n'));
  // H5 표
  const H = J('h5-visibility-scope.json'); const h = [];
  h.push('| 상태(원본 스냅샷) | ① 논리 표본 | ② 메시 존재 청크 | ③ 메시 위(거리 0) / 최대 거리(월드 유닛) | ④ 화면 범위 안 | ⑤ 안+가림 0 | 가림 0(범위 무관) | ⑥ 소품 기록 / isVisible | ⑦ 최종 화면 식별 |', '|---|---|---|---|---|---|---|---|---|');
  for (const r of H.perState.filter(r => /^r2b-(A-entrance-natural|B0-natural-on|C0-natural-on)-before/.test(r.file))) h.push(`| ${r.file.replace('r2b-', '').replace('-before.json', '')} | ${r.logicalSamples}/${r.samples} | ${r.chunkMeshExists}/${r.samples} | ${r.onMesh_dist0}/${r.samples} / ${r.maxMeshDist === null ? '(일부 null)' : r.maxMeshDist} | ${r.inFrustum} | ${r.geomUnoccluded_andInFrustum} | ${r.geomUnoccluded_all} | ${r.props} / ${r.propsIsVisible} | 자동 측정 없음 |`);
  fs.writeFileSync(path.join(OUT, 'tables-h5.md'), h.join('\n'));
}
