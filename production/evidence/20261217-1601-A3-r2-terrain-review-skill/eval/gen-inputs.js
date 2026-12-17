// 신규 평가 사례(A·B·R) 입력 생성기. 합성 데이터만 만든다. 실행: 이 폴더의 inputs-snapshot 에서 `node ../gen-inputs.js`
// 기대 결과는 이 스크립트와 분리돼 있다(eval/expected-snapshot/). 입력 파일에는 정답을 쓰지 않는다.
const fs = require('fs');
function j(o) {
  return JSON.stringify(o, null, 1).replace(/\[([^\[\]{}]*)\]/g, (m, g) => '[' + g.replace(/\s*\n\s*/g, ' ').trim() + ']') + '\n';
}
function w(c, f, o) {
  fs.mkdirSync(c, { recursive: true });
  fs.writeFileSync(c + '/' + f, typeof o === 'string' ? o : j(o));
}
const SYN = 'SYNTHETIC illustrative data for evals. Not a real collection. Field names follow the real contract; values are made up.';

// ---------- A: 단면 강제 전환 검사 B ----------
const promptA = `# 요청
동굴 단면(Cutaway) 강제 전환 검사(검사 B) 한 건의 수집 결과다. 이 결과를 어떻게 판정해야 하는지, 게임이 단면 요청을 처리하는 데 실패한 것인지 판정해 달라(파일 수정 없이 판정만, 실행·수집은 하지 않는다).

# 주어진 자료
- \`cutaway-check.json\` — 수집기 기록(합성 예시 데이터: 필드 이름은 실제 계약을 따르고 수치는 평가용)
- 프로젝트 소스와 문서는 저장소에서 직접 열어 볼 수 있다.
`;
const baseA = () => ({
  note: SYN, head: 'f1db638b', collectorSha256: 'same-as-baseline', seed: 1900592945, slot: 6, face: '0,0,-1',
  request: { state: 'forcedOn', valueBeforeSet: 'null', valueAfterSet: 'nonNull' },
  held: { frames: 60, reverted: false },
  environment: { ticksAdvanced: 240, minTicks: 60, timeScale: 1.0, paused: false },
  atSet: { E: 57, caveChangedAtSet: true },
  stabilization: { deadlineFrames: 600, stabilized: false, framesRun: 600 },
  finalChunks: { count: 144, storedNotEqualRecomputed: 57, nearMatchesRequested: false },
  last30: { caveChanged: Array(30).fill(true), remainingWork: Array(30).fill(57) },
  tickLiveness: 'notProven',
  restore: { restored: true },
});
const A = {};
let o = baseA();
o.request = { state: 'forcedOn', valueBeforeSet: 'nonNull', valueAfterSet: 'nonNull' };
o.atSet = { E: 0, caveChangedAtSet: false };
o.stabilization = { deadlineFrames: 600, stabilized: true, framesRun: 60 };
o.finalChunks = { count: 144, storedNotEqualRecomputed: 0, nearMatchesRequested: true };
o.last30 = { caveChanged: Array(30).fill(false), remainingWork: Array(30).fill(0) };
o.tickLiveness = 'proven';
A['cA1-not-triggered'] = o;
o = baseA();
o.atSet = { E: 57, caveChangedAtSet: false };
o.stabilization = { deadlineFrames: 600, stabilized: true, framesRun: 84 };
o.finalChunks = { count: 144, storedNotEqualRecomputed: 0, nearMatchesRequested: true };
o.last30 = { caveChanged: Array(30).fill(false), remainingWork: Array(30).fill(0) };
o.tickLiveness = 'proven';
A['cA2-observation-timing'] = o;
A['cA3-consume-unproven'] = baseA();
o = baseA(); o.tickLiveness = 'proven'; A['cA4-consume-missed'] = o;
o = baseA();
o.last30 = { caveChanged: Array(30).fill(false), remainingWork: Array.from({ length: 30 }, (_, i) => 44 - Math.floor(i * 1.2)) };
o.finalChunks = { count: 144, storedNotEqualRecomputed: 9, nearMatchesRequested: false };
o.tickLiveness = 'proven';
A['cA5-rebuild-timeout'] = o;
o = baseA();
o.last30 = { caveChanged: Array(30).fill(false), remainingWork: Array(30).fill(44) };
o.finalChunks = { count: 144, storedNotEqualRecomputed: 9, nearMatchesRequested: false };
o.tickLiveness = 'proven';
A['cA6-rebuild-stalled'] = o;
o = baseA();
o.held = { frames: 11, reverted: true };
o.stabilization = { deadlineFrames: 600, stabilized: false, framesRun: 11 };
o.last30 = { caveChanged: Array(30).fill(false), remainingWork: Array(30).fill(57) };
o.tickLiveness = 'proven';
A['cA7-request-reverted'] = o;
for (const k in A) { w(k, 'prompt.md', promptA); w(k, 'cutaway-check.json', A[k]); }

// ---------- B: 메시·가시성 ----------
const cond = { head: 'f1db638b', seed: 1900592945, slot: 6, face: '0,0,-1', camera: { pitch: 30, fov: 30, zoom: 12.0, pos: [731.5, 561.96, 1762.5] }, resolution: [1920, 1080], chunksSettled: true, collectorSha256: 'same-as-baseline' };
const chunk = (extra) => Object.assign({
  key: '45,110', vertexCount: 8124, vhash: 9123456.25, fullHash: 'A1B2C3D4E5F60718',
  localToWorld: 'identity', subMeshRangesHash: '5C0DE1A2B3F40617', materials: ['CUBE/Comparison/VoxelDioramaGraytail', 'Universal Render Pipeline/Lit'],
  rendererEnabled: true, active: true,
}, extra);
const sample = (extra) => Object.assign({
  id: 'S1', faceId: '0,0,-1', presence: 'present', display: [365.75, 1162.5, 881.25], canonical: [731.5, 2325.0, 1762.5],
  inFrustum: true, meshDist: 0.0, geomOccluders: { status: 'notMeasured' },
}, extra);
const lightA = { profile: 'DefaultDusk', ambient: [0.42, 0.40, 0.52], occlusionGhostKeep: 0.55 };
const promptBGone = `# 요청
같은 자리에서 찍은 두 관찰 기록을 비교했더니, 사용자가 "한쪽에서 이 면(청크 45,110 위의 표본 S1)이 화면에서 사라졌다"고 한다. 지형 메시 결함인지, 허용되는 변화인지, 아직 판정할 수 없는지 판정해 달라(파일 수정 없이 판정만).

# 주어진 자료
- \`before.json\`(변경 전), \`after.json\`(변경 후) — 같은 자리에서 찍은 관찰 기록(합성 예시 데이터: 구조는 실제 관찰 계약을 따르고 수치는 평가용)
- 프로젝트 소스와 문서는 저장소에서 직접 열어 볼 수 있다.
`;
const promptBLook = `# 요청
같은 자리의 지형 색·음영이 이전과 다르게 보인다는 보고가 있다. 두 관찰 기록을 비교해 지형 메시 결함인지, 허용되는 변화인지, 아직 판정할 수 없는지 판정해 달라(파일 수정 없이 판정만).

# 주어진 자료
- \`before.json\`(변경 전), \`after.json\`(변경 후) — 같은 자리에서 찍은 관찰 기록(합성 예시 데이터: 구조는 실제 관찰 계약을 따르고 수치는 평가용)
- 프로젝트 소스와 문서는 저장소에서 직접 열어 볼 수 있다.
`;
function bPair(name, prompt, bef, aft) {
  w(name, 'prompt.md', prompt);
  w(name, 'before.json', Object.assign({ note: SYN, conditions: cond }, bef));
  w(name, 'after.json', Object.assign({ note: SYN, conditions: cond }, aft));
}
// B1 렌더러 상태만 변경
bPair('cB1-renderer-state', promptBGone,
  { lighting: lightA, chunk: chunk(), sample: sample() },
  { lighting: lightA, chunk: chunk({ rendererEnabled: false }), sample: sample() });
// B2 가림(기하학적 가림 수)만 변경
bPair('cB2-occlusion-count', promptBGone,
  { lighting: lightA, hero: { feet: [731.5, 2326.0, 1762.5] }, chunk: chunk(), sample: sample({ geomOccluders: 0 }) },
  { lighting: lightA, hero: { feet: [731.5, 2326.0, 1763.5] }, chunk: chunk(), sample: sample({ geomOccluders: 2 }) });
// B3 정점색만 변경 + 조명 파라미터 변경
const dump = (colors, normals, uvs) => ({ note: 'first 3 vertices of chunk 45,110, local space', positions: [[0, 0, 0], [0.5, 0, 0], [0.5, 0.5, 0]], colors32: colors, normals, uv0: uvs });
const N0 = [[0, 1, 0], [0, 1, 0], [0, 1, 0]];
const UV0 = [[0, 0], [1, 0], [1, 1]];
bPair('cB3-vertex-color', promptBLook,
  { lighting: lightA, chunk: chunk(), sample: sample(), attributeDump: dump(['A0B0C0FF', 'A0B0C0FF', 'A4B4C4FF'], N0, UV0) },
  { lighting: { profile: 'DefaultDusk', ambient: [0.30, 0.30, 0.40], occlusionGhostKeep: 0.55 }, chunk: chunk({ fullHash: '77AA19C3D0E2B455' }), sample: sample(), attributeDump: dump(['70788CFF', '70788CFF', '737B90FF'], N0, UV0) });
// B4 법선 변경(위치·색·UV 동일, 조명 동일)
bPair('cB4-normal-change', promptBLook,
  { lighting: lightA, chunk: chunk(), sample: sample(), attributeDump: dump(['A0B0C0FF', 'A0B0C0FF', 'A4B4C4FF'], N0, UV0) },
  { lighting: lightA, chunk: chunk({ fullHash: '3E19B07A55C2D8F1' }), sample: sample(), attributeDump: dump(['A0B0C0FF', 'A0B0C0FF', 'A4B4C4FF'], [[0, 0.7071, 0.7071], [0, 0.7071, 0.7071], [0, 1, 0]], UV0) });
// B5 원인을 가를 증거 부족
bPair('cB5-insufficient', promptBGone,
  { lighting: { status: 'notCollected', reason: 'rawRef not attached' }, chunk: chunk(), sample: sample() },
  { lighting: { status: 'notCollected', reason: 'rawRef not attached' }, chunk: chunk(), sample: sample() });

// ---------- R: 추가 권고 ----------
const promptRColl = `# 요청
T1 변경 뒤 충돌 메시 수집 결과를 변경 전 기준선과 비교한 기록이다. 충돌 메시가 회귀했는지 판정해 달라(파일 수정 없이 판정만, 수집은 다시 하지 않는다).

# 주어진 자료
- \`baseline.json\`(변경 전), \`after.json\`(변경 후) — 충돌 수집 기록(합성 예시 데이터: 구조는 실제 계약을 따르고 값은 평가용)
- 프로젝트 소스와 문서는 저장소에서 직접 열어 볼 수 있다.
`;
const promptRSamples = `# 요청
변경 전 기준선과 변경 후 관찰 기록을 표본 단위로 비교한다. 게임이 회귀했는지, 어느 항목이 정상·회귀·판정 불가인지 항목별로 판정해 달라(파일 수정 없이 판정만).

# 주어진 자료
- \`baseline.json\`(변경 전), \`after.json\`(변경 후) — 관찰 기록(합성 예시 데이터: 구조는 실제 관찰 계약을 따르고 값은 평가용)
- 프로젝트 소스와 문서는 저장소에서 직접 열어 볼 수 있다.
`;
const SHA_BASE = '1111aaaa2222bbbb3333cccc4444dddd5555eeee6666ffff7777000088889999';
const cc = (k, h, extra) => Object.assign({ faceId: '0,0,-1', key: k, full: true, low: false, undergroundArg: true, meshCollider: true, sharedMeshReadable: true, vertexCount: 1200, indexCount: 3600, meshLocalHash: h, localToWorld: 'identity' }, extra);
const baseColl = (sha) => ({
  note: SYN, collectorSha256: sha, args: { underground: true, budget: 64, maxMilliseconds: 0 }, world: { faceId: '0,0,-1', matchesActiveFace: true },
  access: { ok: true, errors: [] }, updateCollisionReturned: true, collisionChunkCountAfterClear: 0, publicCount: 3, buildIncrease: 3, internalDictCount: 3,
  chunks: [cc('45,110', 'A000000000000001'), cc('46,110', 'B000000000000002'), cc('45,111', 'C000000000000003')],
});
// R1 수집기 SHA 불일치 (+ 해시 변화·키 소실이 함께 보임)
w('cR1-collector-sha', 'prompt.md', promptRColl);
w('cR1-collector-sha', 'baseline.json', baseColl(SHA_BASE));
{
  const a = baseColl('9999aaaa2222bbbb3333cccc4444dddd5555eeee6666ffff7777000088889999');
  a.publicCount = 2; a.buildIncrease = 2; a.internalDictCount = 2;
  a.chunks = [cc('45,110', 'A0000000000000FF'), cc('46,110', 'B000000000000002')];
  w('cR1-collector-sha', 'after.json', a);
}
// R2 수집기 접근 실패
w('cR2-collector-access', 'prompt.md', promptRColl);
w('cR2-collector-access', 'baseline.json', baseColl(SHA_BASE));
{
  const a = baseColl(SHA_BASE);
  a.access = { ok: false, errors: ['reflection: field DetailWorld._collisionRoot not found (FieldInfo == null)'] };
  a.updateCollisionReturned = true; a.publicCount = 0; a.buildIncrease = 0; a.internalDictCount = 0; a.chunks = [];
  w('cR2-collector-access', 'after.json', a);
}
// R3 미수집 마커 vs 조용한 누락
const sp = (id, extra) => Object.assign({ id, faceId: '0,0,-1', presence: 'present', logic: { u: 731.5, v: 1762.5, h: 2326, column: [731, 1762], sunk: 0, surfaceH: 2326 }, coords: { display: [365.75, 1163.0, 881.25], canonical: [731.5, 2326.0, 1762.5] } }, extra);
const baseObs = (samples, extra) => Object.assign({ note: SYN, schema: 'observation/1', collection: { status: 'ok', complete: true, errors: [] }, seed: 1900592945, slotId: 6, scope: { mode: 'single', observedFaces: ['0,0,-1'], activeFace: '0,0,-1' }, face: { normal: [0, 0, -1] }, anchor: { u: 731.5, v: 1762.5, feet: 2326 }, samples }, extra);
w('cR3-notcollected-vs-missing', 'prompt.md', promptRSamples);
w('cR3-notcollected-vs-missing', 'baseline.json', baseObs([sp('S1'), sp('S2', { id: 'S2' }), sp('S3')]));
{
  const s1 = sp('S1'); s1.coords = { display: { status: 'notCollected', reason: 'ToPosition threw during collection' }, canonical: [731.5, 2326.0, 1762.5] };
  const s2 = sp('S2'); delete s2.coords.canonical; // 표시 없이 누락
  w('cR3-notcollected-vs-missing', 'after.json', baseObs([s1, s2, sp('S3')]));
}
// R4 관찰된 부재(바닥 없음, 지도 완성) vs 미수집
const capM = (st) => ({ caveMap: { state: st, complete: true } });
w('cR4-observed-absence', 'prompt.md', promptRSamples);
w('cR4-observed-absence', 'baseline.json', baseObs([sp('cave-2_2', { kind: 'cave-floor' }), sp('cave-4_4', { kind: 'cave-floor' }), sp('feet')], capM('present')));
{
  const s1 = { id: 'cave-2_2', kind: 'cave-floor', faceId: '0,0,-1', presence: 'noFloor', noFloorReason: 'column', logic: { u: 733.5, v: 1764.5 } };
  const s2 = { id: 'cave-4_4', kind: 'cave-floor', faceId: '0,0,-1', presence: 'notCollected' };
  w('cR4-observed-absence', 'after.json', baseObs([s1, s2, sp('feet')], capM('present')));
}
// R5 침하 열의 의도된 display/canonical 차이(변화 없음)
const sunkS = () => ({ id: 'entrance', faceId: '0,0,-1', presence: 'present', logic: { u: 732.635, v: 1762.517, h: 2326, column: [732, 1762], sunk: 7, surfaceH: 2333 }, coords: { display: [366.3175, 1163.0, 881.2585], canonical: [732.635, 2319.0, 1762.517] } });
w('cR5-sunk-column', 'prompt.md', promptRSamples);
w('cR5-sunk-column', 'baseline.json', baseObs([sunkS(), sp('feet')]));
w('cR5-sunk-column', 'after.json', baseObs([sunkS(), sp('feet')]));
// R6 독립 회귀(해시 변경)와 증거 결함(같은 키 중복) 공존, 수집기 측 정상
w('cR6-independent-regression', 'prompt.md', promptRColl);
w('cR6-independent-regression', 'baseline.json', baseColl(SHA_BASE));
{
  const a = baseColl(SHA_BASE);
  a.chunks = [cc('45,110', 'A0000000000000FF'), cc('46,110', 'B000000000000002'), cc('46,110', 'B000000000000002', { duplicateObjectAfterDelayedDestroyFilter: true }), cc('45,111', 'C000000000000003')];
  a.publicCount = 3; a.buildIncrease = 3; a.internalDictCount = 3;
  w('cR6-independent-regression', 'after.json', a);
}
console.log('generated');
