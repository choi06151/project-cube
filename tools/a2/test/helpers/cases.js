// 테스트 보조: 실제 T0 관찰(변환기 출력)에 선언형 변이를 적용한다. 판정 로직이 없다(기대값은 픽스처·테스트에 있다).
'use strict';
const path = require('node:path');
const C = require('../../lib/convert.js');
const H = require('../../lib/hash.js');

const ROOT = path.resolve(__dirname, '../../../..');
const clone = (o) => JSON.parse(JSON.stringify(o));
const MARK = (reason) => ({ status: 'notCollected', reason });
const FA = '0,0,-1', FB = '0,0,1';
const byState = Object.fromEntries(C.t0Files(ROOT).filter((f) => f.kind === 't0-r2').map((f) => [f.state, f.path]));
const load = (s) => C.convertT0File(byState[s]);
const REFS = { B0: load('B0-natural-on'), C0: load('C0-natural-on'), A: load('A-entrance-natural') };

function rowsOf(o, t) { return o[t || 'samples']; }
function find(o, op) { return rowsOf(o, op.table).filter((r) => r.id === op.id && (op.face === undefined || r.faceId === op.face)); }
function apply(o, ops) {
  for (const op of ops || []) {
    const t = op.table || 'samples';
    switch (op.op) {
      case 'drop': o[t] = o[t].filter((r) => !(op.ids.includes(r.id) && (op.face === undefined || r.faceId === op.face))); break;
      case 'dropAll': o[t] = []; break;
      case 'presence': for (const r of find(o, op)) {
        if (op.to === 'noFloor') { r.presence = 'noFloor'; r.noFloorReason = op.reason || 'column'; r.f = { 'logic.u': r.f['logic.u'], 'logic.v': r.f['logic.v'] }; delete r.vis; }
        else if (op.to === 'notCollected') { r.presence = 'notCollected'; r.f = {}; delete r.vis; }
        else if (op.to === 'present') { const d = REFS.B0.samples.find((x) => x.id === 'feet'); r.presence = 'present'; delete r.noFloorReason; r.f = clone(d.f); r.vis = clone(d.vis); }
      } break;
      case 'setField': for (const r of find(o, op)) r.f[op.name] = op.value; break;
      case 'delField': for (const r of find(o, op)) delete r.f[op.name]; break;
      case 'markField': for (const r of find(o, op)) r.f[op.name] = MARK('픽스처'); break;
      case 'vis': for (const r of find(o, op)) { r.vis = r.vis || {}; r.vis[op.name] = op.value; } break;
      case 'dup': for (const r of find(o, op)) o[t].push(clone(r)); break;
      case 'add': o[t].push(clone(op.row)); break;
      case 'face': for (const r of o[t]) if (op.id === '*' || r.id === op.id) { if (op.faceId === null) delete r.faceId; else r.faceId = op.faceId; } break;
      case 'scope': o.scope = { ...o.scope, observedFaces: op.observedFaces, activeFace: op.activeFace, mode: op.observedFaces.length > 1 ? 'multi' : 'single' }; break;
      case 'fixed': o.fixed[op.key] = op.value; break;
      case 'collection': o.collection = { status: op.status, complete: op.status === 'ok', errors: op.status === 'ok' ? [] : ['픽스처'] }; break;
      case 'cloneFace': o[t] = o[t].concat(o[t].filter((r) => r.faceId === op.from).map((r) => ({ ...clone(r), faceId: op.to }))); break;
      case 'dropFace': o[t] = o[t].filter((r) => r.faceId !== op.face); break;
      case 'allFaceTo': for (const r of o[t]) r.faceId = op.faceId; break;
      case 'setFields': for (const r of find(o, op)) Object.assign(r.f, op.fields); break;
      default: throw new Error(`unknown op ${op.op}`);
    }
  }
  return o;
}
const build = (side) => apply(clone(REFS[side.ref]), side.ops);

// ---- 픽스처에 본문이 없는 합성 케이스(R2, FA10, M0~M11) ----
const ident = (tx) => [1, 0, 0, tx, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1];
const SUB1 = H.subMeshRangesHash([{ indexStart: 0, indexCount: 6, topology: 0, baseVertex: 0 }]);
const SYN = (mut) => { const x = clone(REFS.B0); x.chunks.forEach((c, i) => { c.f.localToWorld = ident(i); c.f.subMeshRangesHash = SUB1; }); if (mut) mut(x); return x; };
const toT0 = (x) => { x.chunks.forEach((c) => { c.f.localToWorld = MARK('T0'); c.f.subMeshRangesHash = MARK('T0'); }); };
const K0 = (c) => c.chunks[0];
const SYNTHETIC = {
  R2: () => { const chg = clone(REFS.B0); chg.samples.forEach((r) => { r.id = `x${r.id}`; }); return { base: clone(REFS.B0), chg }; },
  FA10: () => { const chg = clone(REFS.B0); chg.scope.activeFace = MARK('수집 실패'); return { base: clone(REFS.B0), chg }; },
  M0: () => ({ base: SYN(), chg: SYN() }),
  M1: () => ({ base: SYN(), chg: SYN((x) => { K0(x).f.fullHash = 'AAAAAAAAAAAAAAAA'; K0(x).f.vhash += 1; }) }),
  M2: () => ({ base: SYN(), chg: SYN((x) => { K0(x).f.fullHash = 'BBBBBBBBBBBBBBBB'; }) }),
  M3: () => ({ base: SYN(), chg: SYN((x) => { K0(x).f.localToWorld = ident(99); K0(x).f.vhash += 5; }) }),
  M4: () => ({ base: SYN(), chg: SYN((x) => { K0(x).f.subMeshRangesHash = H.subMeshRangesHash([{ indexStart: 0, indexCount: 3, topology: 0, baseVertex: 0 }]); }) }),
  M5: () => ({ base: SYN(), chg: SYN((x) => { K0(x).f.materials = [...K0(x).f.materials].reverse().concat(['extra']); }) }),
  M6: () => ({ base: SYN(), chg: SYN((x) => { x.chunks.forEach((c) => { c.faceId = FB; }); x.scope = { ...x.scope, observedFaces: [FB], activeFace: FB }; }) }),
  M7: () => ({ base: SYN(), chg: SYN((x) => { K0(x).f.vhash += 1; }) }),
  M8: () => ({ base: SYN(toT0), chg: SYN() }),
  M9: () => ({ base: SYN(toT0), chg: SYN() }),
  M10: () => ({ base: SYN(), chg: SYN((x) => { x.chunks.shift(); }) }),
  M11: () => ({ base: SYN(toT0), chg: SYN((x) => { K0(x).f.fullHash = 'CCCCCCCCCCCCCCCC'; }) }),
};
const multi = (ref) => ({ ref, ops: [{ op: 'cloneFace', from: FA, to: FB }, { op: 'scope', observedFaces: [FA, FB], activeFace: FA }] });
module.exports = { REFS, clone, apply, build, SYNTHETIC, MARK, FA, FB, ROOT, multi, SYN };
