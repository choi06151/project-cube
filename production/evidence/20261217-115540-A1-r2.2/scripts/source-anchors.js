// A1 r2.2: 문서가 인용한 소스 행이 실제로 그 내용인지 확인한다. 사용: node source-anchors.js <repo 루트> <출력 md>
const fs = require('fs'), path = require('path');
const [root, out] = process.argv.slice(2);
const A = [
 ['Assets/02.Scripts/WorldSelect/SlotExplorer.cs', 'public Vector3 FaceUpVector => _view * ToVector(_faceFrame.Up);', 'FaceUpVector = 화면 회전(_view) 적용 방향'],
 ['Assets/02.Scripts/WorldSelect/SlotExplorer.cs', 'public int StandingFace => FaceSlots.FaceOfNormal(_faceFrame.Up);', 'StandingFace = 실제 큐브 면 번호 0~5'],
 ['Assets/02.Scripts/WorldSelect/SlotExplorer.cs', 'public Int3 FaceNormal => _faceFrame.Up;', 'FaceNormal = 정수 법선(큐브 월드 축)'],
 ['Assets/02.Scripts/WorldSelect/SlotExplorer.Faces.cs', 'Quaternion view = Quaternion.Inverse(Quaternion.LookRotation(ToVector(_faceFrame.Forward), ToVector(_faceFrame.Up)));', '_view 는 활성 면의 Up 을 +Y 로 보낸다'],
 ['Assets/02.Scripts/WorldSelect/SlotExplorer.Faces.cs', 'context.World.Visible = _visible && IsCurrentOrAdjacent(context);', '면 컨텍스트별 월드'],
 ['Assets/02.Scripts/WorldSelect/SlotExplorer.Faces.cs', '_world = context.World;', 'SetActiveFace 가 _world/_faceFrame 을 함께 교체'],
 ['Assets/02.Scripts/WorldSelect/SlotExplorer.Faces.cs', '_faceFrame = context.Frame;', 'SetActiveFace 가 _world/_faceFrame 을 함께 교체'],
 ['Assets/Game/Runtime/World/FaceSlots.cs', 'public static int FaceOfNormal(Int3 normal)', '면 번호↔법선'],
 ['Assets/02.Scripts/WorldSelect/DetailWorld.cs', 'private int SignatureOf(Vector2Int key)', 'SignatureOf 는 _cutaway 를 읽는다'],
 ['Assets/02.Scripts/WorldSelect/DetailWorld.cs', 'int near = _cutaway == null ? 0 : _cutaway.IsNearChunk(key.x, key.y, ChunkSize) ? 2 : 1;', 'near ∈ {0,1,2}'],
 ['Assets/02.Scripts/WorldSelect/DetailWorld.cs', '_caveChanged |= _cutaway != value;', 'Cutaway setter 가 변경 플래그'],
 ['Assets/02.Scripts/WorldSelect/DetailWorld.cs', 'Signature = SignatureOf(key),', 'BeginChunk 가 서명을 잡는다'],
 ['Assets/02.Scripts/WorldSelect/DetailWorld.cs', '_signatures[done.Key] = done.Signature == SignatureOf(done.Key) ? done.Signature : -1;', '완료 시 서명 기록'],
 ['Assets/02.Scripts/WorldSelect/DetailWorld.cs', 'if (_signatures[key] != SignatureOf(key))', 'Stream 이 낡은 구획 표시'],
 ['Assets/02.Scripts/WorldSelect/DetailWorld.cs', 'return _cutaway != null && !_collisionMode && _cutaway.IsNearChunk(chunkU, chunkV, ChunkSize);', 'ReadsCaveVoxels'],
 ['Assets/02.Scripts/WorldSelect/DetailWorld.cs', 'private readonly Transform _root;', '_root 비공개'],
 ['Assets/02.Scripts/WorldSelect/DetailWorld.Collision.cs', 'private Transform _collisionRoot;', '충돌 루트 비공개'],
 ['Assets/02.Scripts/WorldSelect/DetailWorld.Collision.cs', 'public int CollisionBuilds { get; private set; }', 'CollisionBuilds 공개'],
 ['Assets/02.Scripts/WorldSelect/DetailWorld.Collision.cs', 'public void ClearCollision()', 'ClearCollision 공개'],
 ['Assets/02.Scripts/WorldSelect/DetailWorld.Collision.cs', 'public void UpdateCollision(float u, float v, bool underground, int feetBlock, int budget, float maxMilliseconds)', 'UpdateCollision 공개'],
 ['Assets/02.Scripts/WorldSelect/DetailWorld.Collision.cs', 'Object.Destroy(chunk.Object);', '지연 삭제(프레임 끝)'],
 ['Assets/02.Scripts/WorldSelect/DetailWorld.Collision.cs', 'BuildCollisionChunk(key, underground, wantedLow);', '서 있는 구획은 예산과 무관하게 빌드'],
 ['Assets/02.Scripts/WorldSelect/DetailWorld.Collision.cs', '_collisionRoot.localRotation = Quaternion.Inverse(_viewRotation);', '충돌 루트 회전'],
 ['Assets/02.Scripts/WorldSelect/DetailWorld.Collision.cs', 'chunk.Collider.sharedMesh = mesh;', 'MeshCollider 에 메시'],
 ['Assets/02.Scripts/WorldSelect/DetailWorld.Graytail.cs', '_collisionRoot.localRotation = Quaternion.Inverse(view);', 'SetViewRotation 이 루트 회전 갱신'],
 ['Assets/02.Scripts/WorldSelect/SlotExplorer.cs', 'int budget = force ? 64 : 2;', '강제 충돌 갱신 예산 64'],
 ['Assets/02.Scripts/WorldSelect/SlotExplorer.cs', 'UpdateCave(deltaTime);', 'Tick 순서 1'],
 ['Assets/02.Scripts/WorldSelect/SlotExplorer.cs', 'StreamNearbyFaces();', 'Tick 순서 3'],
 ['Assets/02.Scripts/WorldSelect/SlotExplorer.cs', 'UpdateCollisionStreaming(false);', 'Tick 이 매 프레임 충돌 갱신'],
 ['Assets/02.Scripts/WorldSelect/SlotExplorer.cs', '_world.Cutaway = null;', 'UpdateCave 가 지붕 없으면 단면 해제'],
 ['Assets/02.Scripts/WorldSelect/SlotExplorer.cs', 'if (cutaway.DiffersFrom(_cutaway, DetailWorld.ChunkColumns))', 'explorer 사본과 비교'],
 ['tools/lib/Judge-TestResult.ps1', "if ($v.Total -eq 0) { return (Done 'NO_TESTS' '테스트 0개') }", 'total=0 판정(필수 검사보다 앞)'],
 ['tools/lib/Judge-TestResult.ps1', "if ($missing.Count -gt 0) { return (Done 'FAIL'", '필수 케이스 누락=FAIL'],
 ['production/evidence/20261217-094105-T0-r2/scripts/10-snapshot.cs', 'else samples.Add($"{{\\"id\\":\\"cave{du}_{dv}\\",\\"kind\\":\\"cave-floor\\",\\"noFloor\\":true', 'noFloor 행 생성'],
 ['production/evidence/20261217-094105-T0-r2/scripts/10-snapshot.cs', 'ulong full = 1469598103934665603UL;', 'fullHash 시작값(비표준 오프셋)'],
 ['production/evidence/20261217-094105-T0-r2/scripts/10-snapshot.cs', 'vh += (wv[i].x * 1.0 + wv[i].y * 3.0 + wv[i].z * 7.0);', 'vhash = 월드 정점 가중 합'],
 ['production/evidence/20261217-094105-T0-r2/scripts/10-snapshot.cs', 'foreach (var cc in mesh.colors32)', 'fullHash 입력: colors32'],
 ['production/evidence/20261217-094105-T0-r2/scripts/images.ps1', '$px = $s.viewport[0] * $W; $py = (1.0 - $s.viewport[1]) * $H', '오버레이 픽셀 식'],
 ['production/evidence/20261217-094105-T0-r2/scripts/images.ps1', 'if ($s.noFloor) { continue }', 'noFloor 오버레이 제외'],
 ['production/evidence/20261217-094105-T0-r2/scripts/00-restore.cs', 'EnterSlot",f).Invoke(w,new object[]{6,new Vector3(0,0,-1)})', '진입 면 법선 입력'],
 ['production/evidence/20261217-094105-T0-r2/scripts/00-restore.cs', 'ApplyNewSeed",f).Invoke(w,new object[]{false})', 'startScrambled=false'],
];
const L = ['# 소스 앵커 대조 (source-anchors.js)', '', '| 파일:행 | 의미 | 결과 |', '|---|---|---|']; let bad = 0;
for (const [f, needle, why] of A) {
  const p = path.join(root, f); const text = fs.readFileSync(p, 'utf8').replace(/^﻿/, ''); const lines = text.split(/\r?\n/);
  const hits = []; lines.forEach((l, i) => { if (l.includes(needle)) hits.push(i + 1); });
  if (!hits.length) bad++;
  L.push(`| \`${f}:${hits.length ? hits.join(',') : '?'}\` | ${why} | ${hits.length ? '일치' : '**불일치**'} |`);
}
L.push('', `인용 ${A.length}개, 불일치 ${bad}개.`);
fs.writeFileSync(out, L.join('\n')); console.log(L.join('\n'));
