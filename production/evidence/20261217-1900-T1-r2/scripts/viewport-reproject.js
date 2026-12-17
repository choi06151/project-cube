// R1-3 보조: viewport 전후 차이가 "표본 월드 좌표 변화"인지 "카메라 행렬 차이"인지 독립 재계산으로 가른다. 원본 읽기 전용.
// clip = proj * view * (world,1) (행 우선 16 float), viewport = (ndc.x/2+.5, ndc.y/2+.5, clip.w). 수집기 코드와 무관한 독립 구현.
'use strict';
const fs = require('node:fs'), path = require('node:path');
const [ROOT, OUT] = process.argv.slice(2).map((p) => path.resolve(p));
const PRE = path.join(ROOT, 'production/evidence/20261217-1520-T1-pre-baseline/raw'), POST = path.join(ROOT, 'production/evidence/20261217-1715-T1-r1/post-collect/raw');
const rd = (f) => JSON.parse(fs.readFileSync(f, 'utf8').replace(/^﻿/, ''));
const mul = (m, v) => [0, 1, 2, 3].map((r) => m[r * 4] * v[0] + m[r * 4 + 1] * v[1] + m[r * 4 + 2] * v[2] + m[r * 4 + 3] * v[3]);
const proj = (cam, w) => { const c = mul(cam.proj, mul(cam.view, [w[0], w[1], w[2], 1])); return [c[0] / c[3] * 0.5 + 0.5, c[1] / c[3] * 0.5 + 0.5, c[3]]; };
const md = []; const say = (s = '') => { md.push(s); console.log(s); };
say('# R1-3 보조 — viewport 차이의 원인 분리(독립 재투영)');
say('각 파일 쌍에서: (a) 같은 파일의 기록 viewport 와 재투영값의 잔차(독립 구현 검증), (b) 전후 표본 월드 좌표 최대 차, (c) 후 월드를 **전 카메라**로 투영한 값과 전 기록 viewport 의 최대 차(카메라를 고정하면 남는 차이=표본 위치 변화분).');
say(''); say('| 점 | 세션 | (a) 전 잔차 | (a) 후 잔차 | (b) 월드 최대 차 | (c) 카메라 고정 시 최대 차 | 쌍 표본 수 |'); say('|---|---|---|---|---|---|---|');
const out = []; let g = { a1: 0, a2: 0, b: 0, c: 0 };
for (const P of ['A', 'B', 'C']) for (const S of ['N1', 'N2']) {
  const fn = `${P}-${S}-screen-1.json`; const a = rd(path.join(PRE, fn)), b = rd(path.join(POST, fn));
  const B = new Map(b.samples.map((s) => [s.id, s])); let a1 = 0, a2 = 0, wb = 0, c = 0, n = 0;
  for (const sa of a.samples) { const sb = B.get(sa.id); if (!sb || !sa.viewport || !sb.viewport || !sa.world || !sb.world) continue; n++;
    const ra = proj(a.camera, sa.world), rb = proj(b.camera, sb.world), rc = proj(a.camera, sb.world);
    for (let k = 0; k < 3; k++) { a1 = Math.max(a1, Math.abs(ra[k] - sa.viewport[k])); a2 = Math.max(a2, Math.abs(rb[k] - sb.viewport[k])); c = Math.max(c, Math.abs(rc[k] - sa.viewport[k])); wb = Math.max(wb, Math.abs(sa.world[k] - sb.world[k])); } }
  g = { a1: Math.max(g.a1, a1), a2: Math.max(g.a2, a2), b: Math.max(g.b, wb), c: Math.max(g.c, c) };
  out.push({ P, S, a1, a2, worldMaxDiff: wb, cameraFixedMaxDiff: c, n });
  say(`| ${P} | ${S}-1 | ${a1.toExponential(2)} | ${a2.toExponential(2)} | ${wb.toExponential(2)} | ${c.toExponential(2)} | ${n} |`);
}
say(''); say('전체 최댓값: ' + JSON.stringify(g));
fs.writeFileSync(path.join(OUT, 'viewport-reproject.md'), md.join('\n') + '\n'); fs.writeFileSync(path.join(OUT, 'viewport-reproject.json'), JSON.stringify({ rows: out, global: g }, null, 1) + '\n');
