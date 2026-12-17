// P1-1 독립 재현: T0 r2 9상태 before.json 의 viewport / geomOccluders / meshDist / inFrustum 실측. 읽기 전용.
const fs = require('fs'), path = require('path');
const root = process.argv[2], out = process.argv[3];
const files = fs.readdirSync(root).filter(f => /^r2b-.*-before\.json$/.test(f)).sort();
const R = { states: [], total: { ids: 0, coord: 0, noFloor: 0, vpOut: 0, vpZLe0: 0, vpXYout: 0, occM1: 0, occM1ByKind: {}, occM1Reason: {}, meshDistM1: 0, meshDistM1ByKind: {}, frustumMismatch: 0, frustumTrue: 0, frustumFalse: 0, vpMin: [1e9,1e9,1e9], vpMax: [-1e9,-1e9,-1e9], occRange: [1e9,-1e9] } };
const T = R.total;
for (const f of files) {
  const j = JSON.parse(fs.readFileSync(path.join(root, f), 'utf8'));
  const st = { file: f, ids: j.samples.length, coord: 0, noFloor: 0, vpOut: 0, occM1: 0, occM1_far: 0, occM1_noChunk: 0, occM1_other: 0, occGe0: 0, meshDistM1: 0 };
  for (const s of j.samples) {
    T.ids++; if (s.noFloor) { st.noFloor++; T.noFloor++; continue; }
    st.coord++; T.coord++;
    const [x, y, z] = s.viewport;
    const xyOut = !(x >= 0 && x <= 1 && y >= 0 && y <= 1), zLe0 = !(z > 0);
    if (xyOut || zLe0) { st.vpOut++; T.vpOut++; }
    if (xyOut) T.vpXYout++; if (zLe0) T.vpZLe0++;
    [x, y, z].forEach((v, i) => { T.vpMin[i] = Math.min(T.vpMin[i], v); T.vpMax[i] = Math.max(T.vpMax[i], v); });
    const fr = z > 0 && x >= 0 && x <= 1 && y >= 0 && y <= 1; if (fr !== s.inFrustum) T.frustumMismatch++;
    s.inFrustum ? T.frustumTrue++ : T.frustumFalse++;
    if (s.geomOccluders === -1) {
      st.occM1++; T.occM1++; T.occM1ByKind[s.kind] = (T.occM1ByKind[s.kind] || 0) + 1;
      const reason = s.kind === 'far-terrain' ? 'kind=far-terrain(수집기가 withOcc=false)' : (!s.chunkExists ? 'chunkExists=false' : 'other');
      T.occM1Reason[reason] = (T.occM1Reason[reason] || 0) + 1;
      if (s.kind === 'far-terrain') st.occM1_far++; else if (!s.chunkExists) st.occM1_noChunk++; else st.occM1_other++;
    } else { st.occGe0++; T.occRange[0] = Math.min(T.occRange[0], s.geomOccluders); T.occRange[1] = Math.max(T.occRange[1], s.geomOccluders); }
    if (s.meshDist === -1) { st.meshDistM1++; T.meshDistM1++; T.meshDistM1ByKind[s.kind] = (T.meshDistM1ByKind[s.kind] || 0) + 1; }
  }
  R.states.push(st);
}
// 외부 검토 수치 대조: 좌표 표본 439, viewport 범위 밖 251, geomOccluders=-1 144
R.compare = { externalClaim: { coord: 439, vpOut: 251, occM1: 144, frustumMismatch: 0 }, got: { coord: T.coord, vpOut: T.vpOut, occM1: T.occM1, frustumMismatch: T.frustumMismatch } };
// 계약(r2.2 G5) 가정 "x,y∈[0,1]"을 스키마로 쓰면 거부되는 정상 표본 수
R.schemaR22_rejects = T.vpOut;
fs.mkdirSync(path.dirname(out), { recursive: true });
fs.writeFileSync(out, JSON.stringify(R, null, 2));
const L = ['state|좌표|viewport 범위 밖|geomOcc=-1(far / chunk없음 / 기타)|meshDist=-1'];
for (const s of R.states) L.push(`${s.file.replace('-before.json','')}|${s.coord}|${s.vpOut}|${s.occM1}(${s.occM1_far}/${s.occM1_noChunk}/${s.occM1_other})|${s.meshDistM1}`);
console.log(L.join('\n')); console.log(JSON.stringify(R.total)); console.log(JSON.stringify(R.compare));
