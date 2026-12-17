'use strict';
const path = require('node:path'); const L = path.resolve(__dirname, '..', '..', '..', '..', 'tools', 'a2', 'lib');
const Col = require(path.join(L, 'collision.js')), CV = require(path.join(L, 'collector-v2.js'));
const PRE = path.resolve(__dirname, '..', '..', '20261217-1520-T1-pre-baseline');
const get = (root, n) => CV.readJson(path.join(root, 'raw', `A-K1-${n}.json`));
const base = CV.collisionRunFromRaw(get(PRE, 'cycle1'));
for (const v of ['fx-v1-correct', 'fx-v2-sabotage']) {
  const root = path.resolve(__dirname, '..', v);
  const cyc = [1, 2, 3, 4].map((i) => get(root, `cycle${i}`));
  const r = Col.judgeCollisionChanged(base, CV.collisionRunFromRaw(cyc[0]), { repeats: cyc.slice(1).map(CV.collisionRunFromRaw) });
  const pre = get(PRE, 'cycle1').rows, post = cyc[0].rows; const m = new Map(pre.map((x) => [x.key, x])); let diffKeys = 0; const hs = [];
  for (const p of post) { const a = m.get(p.key); if (!a || a.meshLocalHash !== p.meshLocalHash) { diffKeys++; hs.push(`${p.key}:${a && a.meshLocalHash}→${p.meshLocalHash}`); } }
  console.log(`${v}: judge exit=${r.exit} rows ${pre.length}→${post.length} meshLocalHash differing=${diffKeys}/${post.length} notPass=${r.checks.filter((c) => c.status !== 'pass').map((c) => `${c.id}:${c.status}`).join(',') || '-'}`);
  if (hs.length) console.log('  e.g. ' + hs.slice(0, 3).join(' | '));
}
