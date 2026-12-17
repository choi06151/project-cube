// T1 r3: 같은 위치의 전/후 화면 수집기 관찰(JSON) 비교. 읽기 전용. 사용: node obs-compare.js <edges 폴더> <출력 md> <출력 json>
'use strict';
const fs = require('fs'), path = require('path');
const [D, OUTMD, OUTJ] = process.argv.slice(2);
const rd = (f) => JSON.parse(fs.readFileSync(f, 'utf8').replace(/^﻿/, ''));
const q = (a) => JSON.stringify((a || []).map(Math.fround));
const res = {}; const md = ['# 전/후 화면 수집기 관찰 비교(edgeHigh·edgeLow·cornerLL)', '', '| 위치 | 청크 수 전→후 | 청크 불일치(vhash·fullHash·verts·tris·localToWorld·subMeshRangesHash) | 표본 수 | 표본 좌표 불일치(logic·canonical·display·world) | 표본 viewport 최대차 | 소품 수 전→후 | 소품 pos 불일치 | 소품 viewport 최대차 | 카메라 동일 |', '|---|---|---|---|---|---|---|---|---|---|'];
for (const P of (process.argv[5] ? process.argv[5].split(',') : ['edgeHigh', 'edgeLow', 'cornerLL'])) {
  const a = rd(path.join(D, `${P}-before-observation.json`)), b = rd(path.join(D, `${P}-after-observation.json`));
  const ca = new Map(a.chunks.map((c) => [c.key, c])), cb = new Map(b.chunks.map((c) => [c.key, c]));
  const cbad = [];
  for (const k of new Set([...ca.keys(), ...cb.keys()])) {
    const x = ca.get(k), y = cb.get(k); if (!x || !y) { cbad.push(`${k}:${x ? '소실' : '추가'}`); continue; }
    for (const f of ['vhash', 'fullHash', 'verts', 'tris', 'subMeshRangesHash', 'materials']) if (JSON.stringify(x[f]) !== JSON.stringify(y[f])) cbad.push(`${k}.${f}`);
    if (q(x.localToWorld) !== q(y.localToWorld)) cbad.push(`${k}.localToWorld`);
  }
  const sa = new Map(a.samples.map((s) => [s.id, s])), sb = new Map(b.samples.map((s) => [s.id, s])); const sbad = []; let vmax = 0, vn = 0;
  for (const k of new Set([...sa.keys(), ...sb.keys()])) {
    const x = sa.get(k), y = sb.get(k); if (!x || !y) { sbad.push(`${k}:${x ? '소실' : '추가'}`); continue; }
    for (const f of ['logic', 'canonical', 'display', 'world', 'displayH1', 'worldH1']) if (JSON.stringify(x[f]) !== JSON.stringify(y[f])) sbad.push(`${k}.${f}`);
    if (x.viewport && y.viewport) { vn++; for (let i = 0; i < 3; i++) vmax = Math.max(vmax, Math.abs(x.viewport[i] - y.viewport[i])); }
  }
  const pa = new Map((a.props || []).map((s) => [s.id, s])), pb = new Map((b.props || []).map((s) => [s.id, s])); const pbad = []; let pv = 0;
  for (const k of new Set([...pa.keys(), ...pb.keys()])) {
    const x = pa.get(k), y = pb.get(k); if (!x || !y) { pbad.push(`${k}:${x ? '소실' : '추가'}`); continue; }
    if (JSON.stringify(x.pos) !== JSON.stringify(y.pos)) pbad.push(`${k}.pos`);
    if (x.viewport && y.viewport) for (let i = 0; i < 3; i++) pv = Math.max(pv, Math.abs(x.viewport[i] - y.viewport[i]));
  }
  const camSame = JSON.stringify(a.camera) === JSON.stringify(b.camera);
  const camDiff = (() => { try { const fa = JSON.stringify(a.camera).match(/-?\d+\.?\d*(e-?\d+)?/g).map(Number), fb = JSON.stringify(b.camera).match(/-?\d+\.?\d*(e-?\d+)?/g).map(Number); let m = 0; for (let i = 0; i < Math.min(fa.length, fb.length); i++) m = Math.max(m, Math.abs(fa[i] - fb[i])); return m; } catch { return null; } })();
  res[P] = { chunks: [ca.size, cb.size], chunkBad: cbad, samples: [sa.size, sb.size], sampleBad: sbad, viewportMaxDiff: vmax, viewportPairs: vn, props: [pa.size, pb.size], propBad: pbad, propViewportMaxDiff: pv, cameraBitSame: camSame, cameraMaxNumDiff: camDiff };
  md.push(`| ${P} | ${ca.size}→${cb.size} | ${cbad.length ? cbad.slice(0, 6).join(', ') : '0'} | ${sa.size}/${sb.size} | ${sbad.length ? sbad.slice(0, 6).join(', ') : '0'} | ${vmax.toExponential(3)} (${vn}쌍) | ${pa.size}→${pb.size} | ${pbad.length ? pbad.slice(0, 6).join(', ') : '0'} | ${pv.toExponential(3)} | ${camSame ? '비트 동일' : '다름(최대 수치차 ' + (camDiff === null ? '?' : camDiff.toExponential(2)) + ')'} |`);
}
fs.writeFileSync(OUTMD, md.join('\n') + '\n'); fs.writeFileSync(OUTJ, JSON.stringify(res, null, 1)); console.log(md.join('\n'));
