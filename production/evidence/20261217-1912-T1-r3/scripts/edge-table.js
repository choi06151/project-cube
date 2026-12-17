// T1 r3 R2-2/R2-3: 가장자리 3개 위치의 지형·표시·충돌·접지 대응표(전/후) 생성. 읽기 전용.
'use strict';
const fs = require('fs'), path = require('path'); const D = process.argv[2];
const rd = (f) => JSON.parse(fs.readFileSync(path.join(D, f), 'utf8').replace(/^﻿/, ''));
const n = (x, k = 4) => (x === null || x === undefined ? '없음(히트 없음)' : Number(x).toFixed(k));
const rows = []; const md = ['# 가장자리 3개 위치 — 지형·표시·충돌·접지 대응표(전/후)', '', '값은 `scripts/edge-probe.cs`(읽기 전용)가 실제 표시 구획·충돌 구획 메시에 수직 광선을 쏴서 읽은 것이다. "발 기준 상대 높이"는 발에서 표면까지 up 방향 블록 수(음수 = 표면이 발 아래).', ''];
md.push('| 위치 | 상태 | 열(u,v)·H·침하 | 3×3 이웃 H(최소~최대) | 표시 구획 존재·정점 | 표시 표면(발 기준) | 충돌 구획 수 | 물리 표면(발 기준) | grounded | 표시−물리 발 좌표 차(월드) |', '|---|---|---|---|---|---|---|---|---|---|');
for (const P of ['edgeHigh', 'edgeLow', 'cornerLL']) for (const t of ['before', 'after']) {
  const e = rd(`${P}-${t}-edgeprobe.json`); const hs = e.neighbors3x3.map((x) => x.H);
  md.push(`| ${P} | ${t === 'before' ? '변경 전' : '변경 후'} | (${e.column[0]},${e.column[1]}) H=${e.H} sunk=${e.sunk} 띠=${e.inEdgeBand} | ${Math.min(...hs)}~${Math.max(...hs)} | ${e.hasDispChunk ? '예' : '아니오'}·${e.dispChunkVerts}·렌더러 ${e.dispRendererEnabled ? 'on' : 'off'} | ${n(e.displaySurfaceHitFeetRelBlocks)} | ${e.collisionChunkCount}(테스트 ${e.collMeshesTested}) | ${n(e.physicalSurfaceHitFeetRelBlocks)} | ${e.grounded} | ${e.displayMinusCanonicalFeet} |`);
}
md.push('', '발 좌표·접지점:', '', '| 위치 | 상태 | shownFeet | 표시 발 | 정규 발 | explorer.GroundPoint | TrySurfaceGroundPoint |', '|---|---|---|---|---|---|---|');
for (const P of ['edgeHigh', 'edgeLow', 'cornerLL']) for (const t of ['before', 'after']) { const e = rd(`${P}-${t}-edgeprobe.json`); md.push(`| ${P} | ${t} | ${e.shownFeet} | ${e.displayFeet} | ${e.canonicalFeet} | ${e.explorerGroundPoint} | ${e.trySurfaceGroundPoint} |`); }
fs.writeFileSync(path.join(D, 'compare', 'edge-correspondence.md'), md.join('\n') + '\n'); console.log(md.slice(0, 12).join('\n'));
