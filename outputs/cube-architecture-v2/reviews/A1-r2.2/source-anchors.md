# 소스 앵커 대조 (source-anchors.js)

| 파일:행 | 의미 | 결과 |
|---|---|---|
| `Assets/02.Scripts/WorldSelect/SlotExplorer.cs:240` | FaceUpVector = 화면 회전(_view) 적용 방향 | 일치 |
| `Assets/02.Scripts/WorldSelect/SlotExplorer.cs:393` | StandingFace = 실제 큐브 면 번호 0~5 | 일치 |
| `Assets/02.Scripts/WorldSelect/SlotExplorer.cs:575` | FaceNormal = 정수 법선(큐브 월드 축) | 일치 |
| `Assets/02.Scripts/WorldSelect/SlotExplorer.Faces.cs:163` | _view 는 활성 면의 Up 을 +Y 로 보낸다 | 일치 |
| `Assets/02.Scripts/WorldSelect/SlotExplorer.Faces.cs:146,200` | 면 컨텍스트별 월드 | 일치 |
| `Assets/02.Scripts/WorldSelect/SlotExplorer.Faces.cs:153` | SetActiveFace 가 _world/_faceFrame 을 함께 교체 | 일치 |
| `Assets/02.Scripts/WorldSelect/SlotExplorer.Faces.cs:155` | SetActiveFace 가 _world/_faceFrame 을 함께 교체 | 일치 |
| `Assets/Game/Runtime/World/FaceSlots.cs:49` | 면 번호↔법선 | 일치 |
| `Assets/02.Scripts/WorldSelect/DetailWorld.cs:1213` | SignatureOf 는 _cutaway 를 읽는다 | 일치 |
| `Assets/02.Scripts/WorldSelect/DetailWorld.cs:1216` | near ∈ {0,1,2} | 일치 |
| `Assets/02.Scripts/WorldSelect/DetailWorld.cs:511` | Cutaway setter 가 변경 플래그 | 일치 |
| `Assets/02.Scripts/WorldSelect/DetailWorld.cs:860` | BeginChunk 가 서명을 잡는다 | 일치 |
| `Assets/02.Scripts/WorldSelect/DetailWorld.cs:710` | 완료 시 서명 기록 | 일치 |
| `Assets/02.Scripts/WorldSelect/DetailWorld.cs:638` | Stream 이 낡은 구획 표시 | 일치 |
| `Assets/02.Scripts/WorldSelect/DetailWorld.cs:1288` | ReadsCaveVoxels | 일치 |
| `Assets/02.Scripts/WorldSelect/DetailWorld.cs:183` | _root 비공개 | 일치 |
| `Assets/02.Scripts/WorldSelect/DetailWorld.Collision.cs:40` | 충돌 루트 비공개 | 일치 |
| `Assets/02.Scripts/WorldSelect/DetailWorld.Collision.cs:46` | CollisionBuilds 공개 | 일치 |
| `Assets/02.Scripts/WorldSelect/DetailWorld.Collision.cs:248` | ClearCollision 공개 | 일치 |
| `Assets/02.Scripts/WorldSelect/DetailWorld.Collision.cs:169` | UpdateCollision 공개 | 일치 |
| `Assets/02.Scripts/WorldSelect/DetailWorld.Collision.cs:351` | 지연 삭제(프레임 끝) | 일치 |
| `Assets/02.Scripts/WorldSelect/DetailWorld.Collision.cs:218` | 서 있는 구획은 예산과 무관하게 빌드 | 일치 |
| `Assets/02.Scripts/WorldSelect/DetailWorld.Collision.cs:303` | 충돌 루트 회전 | 일치 |
| `Assets/02.Scripts/WorldSelect/DetailWorld.Collision.cs:319` | MeshCollider 에 메시 | 일치 |
| `Assets/02.Scripts/WorldSelect/DetailWorld.Graytail.cs:215` | SetViewRotation 이 루트 회전 갱신 | 일치 |
| `Assets/02.Scripts/WorldSelect/SlotExplorer.cs:759` | 강제 충돌 갱신 예산 64 | 일치 |
| `Assets/02.Scripts/WorldSelect/SlotExplorer.cs:650` | Tick 순서 1 | 일치 |
| `Assets/02.Scripts/WorldSelect/SlotExplorer.cs:652` | Tick 순서 3 | 일치 |
| `Assets/02.Scripts/WorldSelect/SlotExplorer.cs:653` | Tick 이 매 프레임 충돌 갱신 | 일치 |
| `Assets/02.Scripts/WorldSelect/SlotExplorer.cs:1012,1031,1041` | UpdateCave 가 지붕 없으면 단면 해제 | 일치 |
| `Assets/02.Scripts/WorldSelect/SlotExplorer.cs:1018` | explorer 사본과 비교 | 일치 |
| `tools/lib/Judge-TestResult.ps1:34` | total=0 판정(필수 검사보다 앞) | 일치 |
| `tools/lib/Judge-TestResult.ps1:42` | 필수 케이스 누락=FAIL | 일치 |
| `production/evidence/20261217-094105-T0-r2/scripts/10-snapshot.cs:205` | noFloor 행 생성 | 일치 |
| `production/evidence/20261217-094105-T0-r2/scripts/10-snapshot.cs:85` | fullHash 시작값(비표준 오프셋) | 일치 |
| `production/evidence/20261217-094105-T0-r2/scripts/10-snapshot.cs:92` | vhash = 월드 정점 가중 합 | 일치 |
| `production/evidence/20261217-094105-T0-r2/scripts/10-snapshot.cs:99` | fullHash 입력: colors32 | 일치 |
| `production/evidence/20261217-094105-T0-r2/scripts/images.ps1:66` | 오버레이 픽셀 식 | 일치 |
| `production/evidence/20261217-094105-T0-r2/scripts/images.ps1:65` | noFloor 오버레이 제외 | 일치 |
| `production/evidence/20261217-094105-T0-r2/scripts/00-restore.cs:8` | 진입 면 법선 입력 | 일치 |
| `production/evidence/20261217-094105-T0-r2/scripts/00-restore.cs:7` | startScrambled=false | 일치 |

인용 41개, 불일치 0개.