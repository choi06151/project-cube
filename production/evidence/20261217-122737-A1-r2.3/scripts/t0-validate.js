// P1-1·P2-2·P2-4 실데이터 검증: T0 r2(9상태)·r1(6표본)을 observation/1 r2.3 으로 변환해 스키마 검사 통과 여부, 오라클 수치, 자기 비교(정상 기대 0)를 확인한다.
// 사용: node t0-validate.js <evidence 루트> <out 폴더>
'use strict';
const fs = require('fs'), path = require('path');
const { convertR2, convertR1, rd } = require('./lib/convert-t0.js');
const E = require('./lib/engine.js');
const [ev, out] = process.argv.slice(2);
const R2 = path.join(ev, '20261217-094105-T0-r2', 'raw'), R1 = path.join(ev, '20261216-200454-T0-r1');
const states = ['A-entrance-natural', 'B0-natural-on', 'B1-off', 'B2-on', 'B3-off', 'C0-natural-on', 'C1-off', 'C2-on', 'C3-off'];
const r1names = ['a-off-settled', 'a-off-switch', 'b-on-settled', 'b-on-switch', 'c-off-settled', 'c-off-switch'];
const results = { r2: [], r1: [], oracle: [], selfCompare: [], pairs: [], oldSchemaRejects: null };
fs.mkdirSync(path.join(out, 'converted'), { recursive: true });
const obsR2 = {}, obsR1 = {};
for (const s of states) { const f = `r2b-${s}-before.json`; obsR2[s] = convertR2(rd(path.join(R2, f)), null, f); fs.writeFileSync(path.join(out, 'converted', `r2-${s}.observation.json`), JSON.stringify(obsR2[s])); }
for (const n of r1names) { const f = `sample-${n}.json`; obsR1[n] = convertR1(rd(path.join(R1, f)), f); fs.writeFileSync(path.join(out, 'converted', `r1-${n}.observation.json`), JSON.stringify(obsR1[n])); }
// 1) 스키마 검사(표본 + 청크 + 파생 값 + 굴 지도 + 면)
function schemaOf(o, chunkSpec) {
  const sv = E.validateSide(E.SPEC.samples, o, 'chg'), cv = E.validateSide(chunkSpec, o, 'chg');
  const extra = [];
  const mapOk = o.caveMap && ['present', 'absent', 'notCollected'].includes(o.caveMap.state);
  if (!mapOk) extra.push('caveMap');
  for (const c of o.chunks) if (c.sig && typeof c.sig.storedSig === 'number') {
    const st = c.sig.storedSig; if (c.sig.near !== undefined && c.sig.near !== (st >= 0 ? st & 3 : -1)) extra.push(`near:${c.id}`); if (c.sig.passage !== undefined && c.sig.passage !== (st >= 0 ? st >> 2 : -1)) extra.push(`passage:${c.id}`);
    if (typeof c.sig.recomputedSig === 'number' && c.sig.recomputedSig !== st) extra.push(`stored≠recomputed:${c.id}`);
  }
  for (const c of o.chunks) { const m = c.f.materials, n = c.f.subMeshCount; if (Array.isArray(m) && typeof n === 'number' && m.length !== n) extra.push(`materials≠subMeshCount:${c.id}`); }
  const defects = { ...sv.defects }; for (const [k, v] of Object.entries(cv.defects)) defects['chunk.' + k] = v;
  return { sampleDefects: sv.defects, chunkDefects: cv.defects, extra, ok: Object.keys(sv.defects).length === 0 && Object.keys(cv.defects).length === 0 && extra.length === 0 };
}
for (const s of states) { const o = obsR2[s]; const r = schemaOf(o, E.SPEC.chunksT0); const pres = o.samples.reduce((a, x) => (a[x.presence] = (a[x.presence] || 0) + 1, a), {}); results.r2.push({ state: s, schemaOk: r.ok, defects: r.sampleDefects, chunkDefects: r.chunkDefects, extra: r.extra, ids: o.samples.length, presence: pres, chunks: o.chunks.length, caveMap: o.caveMap.state + '/' + o.caveMap.complete, noFloorReasons: [...new Set(o.samples.filter(x => x.presence === 'noFloor').map(x => x.noFloorReason))] }); }
for (const n of r1names) { const o = obsR1[n]; const r = schemaOf(o, E.SPEC.chunksT0); results.r1.push({ file: n, schemaOk: r.ok, defects: r.sampleDefects, extra: r.extra, ids: o.samples.length, chunks: o.chunks.length }); }
// 2) 오라클(3부 §5.7.4)
const exp = (id, got, want) => results.oracle.push({ id, got, want, ok: JSON.stringify(got) === JSON.stringify(want) });
for (const s of states) { const o = obsR2[s]; const c = s.startsWith('C'); exp(`${s}: ID 수`, o.samples.length, 51); exp(`${s}: present`, o.samples.filter(x => x.presence === 'present').length, c ? 46 : 51); exp(`${s}: noFloor`, o.samples.filter(x => x.presence === 'noFloor').length, c ? 5 : 0); exp(`${s}: 청크`, o.chunks.length, 144); }
exp('r2 present 좌표 합', states.reduce((a, s) => a + obsR2[s].samples.filter(x => x.presence === 'present').length, 0), 439);
exp('C0~C3 noFloor ID', obsR2['C0-natural-on'].samples.filter(x => x.presence === 'noFloor').map(x => x.id).sort(), ['cave-2_2', 'cave0_2', 'cave2_-2', 'cave2_0', 'cave2_2'].sort());
exp('C0~C3 noFloor 사유(굴 지도 존재+전개 완료 근거)', [...new Set(states.filter(s => s.startsWith('C')).flatMap(s => obsR2[s].samples.filter(x => x.presence === 'noFloor').map(x => x.noFloorReason)))], ['column']);
exp('r1 표본 수', r1names.map(n => obsR1[n].samples.length), [25, 25, 25, 25, 25, 25]);
exp('r1 청크 서명 수', r1names.map(n => obsR1[n].chunks.length), [144, 144, 144, 144, 144, 144]);
// 3) 구 계약(r2.2 G5: viewport x,y ∈ [0,1]) 으로 검사하면 정상 표본이 몇 개 거부되는가
let rej = 0, coord = 0; for (const s of states) for (const r of obsR2[s].samples) if (r.presence === 'present') { coord++; const [x, y] = r.vis.viewport; if (!(x >= 0 && x <= 1 && y >= 0 && y <= 1)) rej++; }
results.oldSchemaRejects = { coord, rejected: rej };
// 4) 자기 비교: 같은 원본끼리 비교하면 종료 0(정상 픽스처). 청크는 T0 호환 집합
for (const s of states) { const r = E.compareTable(E.SPEC.samples, obsR2[s], obsR2[s]); const c = E.compareTable(E.SPEC.chunksT0, obsR2[s], obsR2[s]); results.selfCompare.push({ state: s, samplesExit: r.exit, chunksExit: c.exit, fails: [...r.failedIds, ...c.failedIds] }); }
// 5) 실제 상태 쌍 비교(A vs B0 등): 위치가 달라 고정 조건 불일치 → 2. 같은 위치의 단면 전환 쌍은 표본 값이 같아야 한다
const pair = (a, b, want) => { const r = E.compareTable(E.SPEC.samples, obsR2[a], obsR2[b]); results.pairs.push({ pair: `${a} → ${b}`, exit: r.exit, want, ok: r.exit === want, ids: r.checks.filter(c => c.status !== 'pass').map(c => `${c.id}:${c.status}`) }); };
pair('B0-natural-on', 'B1-off', 0); pair('B1-off', 'B2-on', 0); pair('B2-on', 'B3-off', 0); pair('C0-natural-on', 'C1-off', 0); pair('C1-off', 'C2-on', 0); pair('C2-on', 'C3-off', 0);
pair('A-entrance-natural', 'B0-natural-on', 2); pair('B0-natural-on', 'C0-natural-on', 2);
// r1 vs r2: 같은 B 위치 표본의 ID 집합이 달라(r1 25 c-표본, r2 51) 존재 비교는 기준선 r1 의 25개 ID 만 기대 집합. 값 필드 다수가 r1 에 없음 → 비교 불가
{ const r = E.compareTable(E.SPEC.samples, obsR1['b-on-settled'], obsR2['B0-natural-on']); results.pairs.push({ pair: 'r1 b-on-settled → r2 B0(교차 세대)', exit: r.exit, want: 2, ok: r.exit === 2, ids: r.checks.filter(c => c.status !== 'pass').map(c => `${c.id}:${c.status}`) }); }
const allOk = results.r2.every(x => x.schemaOk) && results.r1.every(x => x.schemaOk) && results.oracle.every(x => x.ok) && results.selfCompare.every(x => x.samplesExit === 0 && x.chunksExit === 0) && results.pairs.every(x => x.ok);
fs.writeFileSync(path.join(out, 't0-validate.json'), JSON.stringify(results, null, 1));
const L = ['# T0 원본 → observation/1 r2.3 변환·스키마·오라클 검증', '', `상태: **${allOk ? '전부 통과' : '불일치 있음'}**`, '', '## 스키마 검사(정상 T0 데이터가 거부되지 않는가)', '| 원본 | 스키마 | ID | 표본 존재 상태 | 청크 | 굴 지도(derived) | noFloor 사유 |', '|---|---|---|---|---|---|---|'];
for (const x of results.r2) L.push(`| r2 ${x.state} | ${x.schemaOk ? '✅' : '❌ ' + JSON.stringify(x.defects) + x.extra.join(',')} | ${x.ids} | ${JSON.stringify(x.presence)} | ${x.chunks} | ${x.caveMap} | ${x.noFloorReasons.join(',') || '—'} |`);
for (const x of results.r1) L.push(`| r1 ${x.file} | ${x.schemaOk ? '✅' : '❌ ' + JSON.stringify(x.defects)} | ${x.ids} | 전부 present | ${x.chunks} | notCollected | — |`);
L.push('', `구 계약(r2.2 G5 "viewport x,y ∈ [0,1]")을 스키마로 쓰면 정상 좌표 표본 ${results.oldSchemaRejects.rejected}/${results.oldSchemaRejects.coord} 개가 거부된다. r2.3 은 범위 제한을 두지 않고 \`inFrustum\` 재계산 일치로 검사한다.`, '', '## 오라클', `${results.oracle.filter(x => x.ok).length}/${results.oracle.length} 일치`);
for (const x of results.oracle.filter(x => !x.ok)) L.push(`- ❌ ${x.id}: got ${JSON.stringify(x.got)} want ${JSON.stringify(x.want)}`);
L.push('', '## 자기 비교(같은 관찰끼리, 기대 종료 0)', '| 상태 | 표본 | 청크(T0 호환 필드) |', '|---|---|---|');
for (const x of results.selfCompare) L.push(`| ${x.state} | ${x.samplesExit} | ${x.chunksExit} |`);
L.push('', '## 실제 상태 쌍 비교(표본)', '| 쌍 | 종료 | 기대 | 일치 | 비정상 검사 |', '|---|---|---|---|---|');
for (const x of results.pairs) L.push(`| ${x.pair} | ${x.exit} | ${x.want} | ${x.ok ? '✅' : '❌'} | ${x.ids.join('; ')} |`);
fs.writeFileSync(path.join(out, 't0-validate.md'), L.join('\n')); console.log(L.join('\n')); process.exit(allOk ? 0 : 1);
