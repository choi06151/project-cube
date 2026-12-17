// T1 r1: 변경 전 기준선(raw) ↔ 변경 후 수집(raw) 비교. 원본 raw 는 읽기만 한다. 사용: node compare-t1.js <변경전 증거폴더> <변경후 증거폴더> <출력 폴더>
'use strict';
const fs = require('node:fs'), path = require('node:path');
const L = path.resolve(__dirname, '..', '..', '..', '..', 'tools', 'a2', 'lib');
const Col = require(path.join(L, 'collision.js')), CV = require(path.join(L, 'collector-v2.js')), CMP = require(path.join(L, 'compare.js')), S = require(path.join(L, 'schema.js'));
const [PRE, POST, OUT] = process.argv.slice(2).map((p) => path.resolve(p));
fs.mkdirSync(OUT, { recursive: true });
const raw = (root, p, s, n) => CV.readJson(path.join(root, 'raw', `${p}-${s}-${n}.json`));
const runOf = CV.collisionRunFromRaw;
const f32q = (a) => JSON.stringify(a.map(Math.fround));
const report = { collision: {}, screen: {}, issues: [] };
const md = []; const say = (s = '') => { md.push(s); console.log(s); };
say('# T1 r1 변경 전 ↔ 변경 후 비교'); say(`변경 전: ${path.basename(PRE)} / 변경 후: ${path.basename(POST)}`); say('');
say('## 충돌 메시(K1·K2 세션 cycle1 vs 변경 전 같은 세션 cycle1, judgeCollisionChanged + 구획별 값 직접 비교)');
say('| 점 | 세션 | judge 종료 | 실행된 검사 | 구획 수 | 구획 필드 불일치 | 비고 |'); say('|---|---|---|---|---|---|---|');
for (const P of ['A', 'B', 'C']) for (const K of ['K1', 'K2']) {
  const cyc = (root) => [1, 2, 3, 4].map((i) => raw(root, P, K, `cycle${i}`));
  const pre = cyc(PRE), post = cyc(POST);
  const r = Col.judgeCollisionChanged(runOf(pre[0]), runOf(post[0]), { repeats: post.slice(1).map(runOf) });
  const rowsPre = new Map(pre[0].rows.map((x) => [x.key, x])), rowsPost = new Map(post[0].rows.map((x) => [x.key, x]));
  const diffs = [];
  for (const k of new Set([...rowsPre.keys(), ...rowsPost.keys()])) {
    const a = rowsPre.get(k), b = rowsPost.get(k);
    if (!a || !b) { diffs.push(`${k}:${a ? '소실' : '추가'}`); continue; }
    for (const f of ['faceId', 'count', 'hasCollider', 'vertexCount', 'indexCount', 'meshLocalHash', 'full', 'low', 'undergroundArg']) if (JSON.stringify(a[f]) !== JSON.stringify(b[f])) diffs.push(`${k}.${f}:${a[f]}→${b[f]}`);
    if (f32q(a.localToWorld || []) !== f32q(b.localToWorld || [])) diffs.push(`${k}.localToWorld`);
  }
  report.collision[`${P}-${K}`] = { exit: r.exit, executed: r.executed, rows: rowsPost.size, diffs, notPass: r.checks.filter((c) => c.status !== 'pass').map((c) => `${c.id}:${c.status}`) };
  say(`| ${P} | ${K} | ${r.exit} | ${r.executed} | ${rowsPre.size}→${rowsPost.size} | ${diffs.length ? diffs.slice(0, 4).join(', ') : '0'} | ${report.collision[`${P}-${K}`].notPass.join(', ') || '-'} |`);
  if (r.exit !== 0 || diffs.length) report.issues.push(`collision ${P}-${K} exit=${r.exit} diffs=${diffs.length}`);
}
say(''); say('## 화면 메시(N1·N2 screen 3회, 청크 sig 비교 + compareObservations chunksNew/samples)');
say('| 점 | 청크 수(전→후) | 청크 sig 불일치 | chunksNew 종료 | samples 종료 | 포함 필드 |'); say('|---|---|---|---|---|---|');
const chunkSig = (c) => JSON.stringify([c.key, c.storedSig, c.recomputedSig, c.near, c.passage, c.verts, c.tris, c.vhash, c.fullHash, f32q(c.localToWorld), c.subMeshRangesHash, c.materials, c.subMeshes, c.rendererEnabled, c.active]);
for (const P of ['A', 'B', 'C']) {
  const get = (root, S2, i) => { const f = path.join(root, 'raw', `${P}-${S2}-screen-${i}.json`); const buf = fs.readFileSync(f); return { raw: JSON.parse(buf.toString('utf8').replace(/^﻿/, '')), buf, name: path.basename(f) }; };
  const a = get(PRE, 'N1', 1), b = get(POST, 'N1', 1);
  const pa = new Map(a.raw.chunks.map((c) => [c.key, chunkSig(c)])), pb = new Map(b.raw.chunks.map((c) => [c.key, chunkSig(c)]));
  const bad = []; for (const k of new Set([...pa.keys(), ...pb.keys()])) if (pa.get(k) !== pb.get(k)) bad.push(k);
  // 후 6회가 서로 같은지도
  const postAll = ['N1', 'N2'].flatMap((S2) => [1, 2, 3].map((i) => get(POST, S2, i)));
  const intra = postAll.every((x) => JSON.stringify(x.raw.chunks.map(chunkSig)) === JSON.stringify(postAll[0].raw.chunks.map(chunkSig)));
  const oa = CV.screenObservationFromRaw(a.raw, a.name, a.buf), ob = CV.screenObservationFromRaw(b.raw, b.name, b.buf);
  const valid = S.validateObservation(ob, { chunkSpec: 'NEW' });
  const rc = CMP.compareObservations(oa, ob, { spec: 'chunksNew' }), rs = CMP.compareObservations(oa, ob, { spec: 'samples' });
  report.screen[P] = { chunksPre: pa.size, chunksPost: pb.size, mismatched: bad, intraPost: intra, valid: valid.ok, chunkExit: rc.exit, sampleExit: rs.exit, notPass: [...rc.checks, ...rs.checks].filter((c) => c.status !== 'pass').map((c) => `${c.id}:${c.status}`) };
  say(`| ${P} | ${pa.size}→${pb.size} | ${bad.length}${bad.length ? ' (' + bad.slice(0, 3).join(',') + ')' : ''} | ${rc.exit} | ${rs.exit} | key·sig·near·passage·정점/삼각형·vhash·fullHash·localToWorld·subMeshRangesHash·재질·서브메시 (변경 후 6회 동일=${intra}, 관찰 검증=${valid.ok}) |`);
  if (bad.length || rc.exit || rs.exit || !intra || !valid.ok) report.issues.push(`screen ${P}`);
}
say(''); say(report.issues.length ? `**이슈 ${report.issues.length}건**: ${report.issues.join('; ')}` : '이슈 0건');
fs.writeFileSync(path.join(OUT, 'compare-t1.md'), md.join('\n') + '\n', 'utf8'); fs.writeFileSync(path.join(OUT, 'compare-t1.json'), JSON.stringify(report, null, 1) + '\n', 'utf8');
process.exit(report.issues.length ? 1 : 0);
