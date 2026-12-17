# 지형·탐험 화면 의존 설계 A1 r2.3 — 1부: 현재 구조(AS-IS)와 상태·좌표 조사

> **상태: A1 r2.3 최종 정정 완료, 한정 외부 검토 대기(범위: A1-F1 noFloor 판정 순서·A1-F2 충돌 빌드 증가 0 판정·A1-F3 A2 최소 목록 및 관련 회귀).** (이력: r2.2 "수정 후 재검토"(11건) → r2.3 → r2.3 외부 검토 "방향 승인·판정 계약 2건 한정 수정") A2 이후는 이 설계의 외부 검토 통과 전에 시작하지 않는다.
> 짝 문서: [2부 목표 구조·SOLID·전환 계획](architecture-v2-a1-target.md), [3부 r2.3 보완](architecture-v2-a1-r2.md)(r1·r2·r2.1 지적 대응·정정, 같은 주제는 3부가 정본). 공통 진입점: [architecture.md](architecture.md).
> 계획 원본: `outputs/cube-architecture-v2/CUBE-architecture-v2.md`. 증거: `production/evidence/20261217-110528-A1-r1/`(r1), `20261217-115540-A1-r2.2/`(r2.2), `20261217-122737-A1-r2.3/`(r2.3), `20261217-130406-A1-r2.3-final/`(r2.3 최종 정정).

## 0. 이 문서를 읽는 법
- **기준 코드**: HEAD `f1db638b`. `Assets/` 트리 해시는 T0 기준 코드 `c65e3333` 이후 변하지 않았다(A1 시작·종료 모두 `git rev-parse HEAD:Assets` = `0bf71fa4…`, `evidence/…/game-tree-hash-*.txt`). 행 번호는 이 HEAD의 것이다.
- **표기**: `[확인]` = 이 HEAD의 실제 소스를 열어 대조함. `[추정]` = 코드 읽기로 세운 가설이며 실행으로 증명하지 않음. `[미확인]` = 조사하지 않았거나 조사 범위 밖.
- **현재와 목표의 구분**: 이 1부는 **현재(AS-IS)** 만 적는다. 2부의 목표 구조는 설계 후보이며 구현된 것처럼 읽지 않는다. 확정된 프로젝트 규칙은 `AGENTS.md`와 계획 원본의 "확정" 항목뿐이다.
- **계획과 실제 코드의 차이**: 계획 원본 "근거 기록"은 지형구현 트리 기준 행 번호(예: `DetailWorld.cs` 213행, `SlotExplorer.cs` 69·222·535·760행)를 적었다. 이 HEAD에서는 같은 대상이 215·69·222·535·760행이다(`_gridReference` 대입이 215행). 행 번호만 달랐고 책임은 같았다.

## 1. 설계 목적과 적용 범위
- 목적: 지형·탐험·동굴·화면 배치 경로의 **현재 의존과 상태 소유 관계를 코드로 확인**하고, T1~T5가 한 번에 한 경로씩 안전하게 교체될 수 있게 변경 경계와 유지할 계약을 정한다.
- 범위: `CUBE.Runtime` 지형 계산, `CUBE.WorldSelect`의 `DetailWorld`·`SlotExplorer`·`WorldSelectView`·`WorldSelectCamera`, 동굴 단면·조명·충돌·청크 스트리밍, 그리고 이들과 맞닿은 `Integrated`·`Art`·`Workshop` 연결부.
- 범위 밖: 전투·아이템·오디오·날씨 규칙, 군계 규칙, 게임 규칙 변경, 성능 최적화 구현. 이번 A1은 문서와 증거만 만든다.
- 클린 아키텍처와 SOLID는 **결합을 실제로 줄일 때만** 적용한다. 계층·인터페이스 개수는 성과가 아니다.

## 2. 현재 어셈블리 구조 (AS-IS)

### 2.1 asmdef 조사 방법과 결과
`Assets` 아래 asmdef 11개를 모두 열었다(`evidence/…/asmdef-refs.txt`). **모든 참조가 이름 기반이다**(`GUID:` 접두 참조 0건) — GUID 해석이 필요한 참조가 없으므로 이름 = 실제 어셈블리다. `Packages/`의 asmdef는 읽지 않았다(프로젝트 소유 어셈블리가 아님). asmdef 참조는 선언만으로 의존을 확정하지 않으므로 소스 `using`·타입 사용도 대조했다(§2.3).

| 어셈블리 | 현재 직접 참조 [확인] | 목표 허용 참조(설계 후보) | 금지 참조 | 근거 | 검증 방법 |
|---|---|---|---|---|---|
| `CUBE.Runtime` (`Assets/Game/Runtime`, 255개 .cs) | 없음. `noEngineReferences: true` | 없음(현행 유지) | UnityEngine·UnityEditor·모든 `CUBE.*` 뷰 어셈블리·InputSystem | asmdef 자체. `Game/Runtime` 아래 `UnityEngine` 문자열 0건 [확인] | 컴파일(`noEngineReferences`), A2의 asmdef 참조 검사 |
| `CUBE.Shared` (5개) | 없음 | 없음 | Runtime 포함 모든 `CUBE.*` | asmdef가 `references: []`. `architecture.md`의 "Runtime ◀ Shared" 도식은 **순서 표시일 뿐 실제 참조가 아니다** [확인] | A2 asmdef 검사 |
| `CUBE.WorldSelect` (76개, 약 22.3천 행) | Runtime, Shared, `Unity.InputSystem` | 현행 유지 | Integrated, Art, Workshop, CombatView, PlayerView | `using CUBE.*`: World 49, Shared 10, Player 3, Combat 1(Runtime의 네임스페이스) — 상위 어셈블리 `using` 0건 [확인] | asmdef + `using` 검사(A2) |
| `CUBE.PlayerView` (1개) | Runtime, InputSystem | 현행 유지 | WorldSelect 이상 | asmdef | A2 |
| `CUBE.CombatView` (49개) | Runtime, Shared, WorldSelect, PlayerView, InputSystem | 현행 유지 | Integrated, Art, Workshop | `using CUBE.WorldSelect` 4건. WorldSelect의 `AssemblyInfo.cs`가 `InternalsVisibleTo("CUBE.CombatView")` [확인] | A2 |
| `CUBE.Integrated` (33개) | Runtime, Shared, WorldSelect, PlayerView, CombatView, InputSystem | 현행 유지 | Art, Workshop | `ISlotDetailExtension` 구현(§2.3). `AssemblyInfo.cs`가 Workshop에 내부 공개 [확인] | A2 |
| `CUBE.Art` (18개) | Runtime, Shared, WorldSelect, PlayerView, CombatView, Integrated, InputSystem, URP Core·Universal Runtime | 현행 유지 | Workshop | `using CUBE.Integrated` 1건. Workshop에 내부 공개 [확인] | A2 |
| `CUBE.Workshop` (10개) | 위 전부(Runtime~Art)+InputSystem | 현행 유지 | (없음, 최상위) | asmdef | A2 |
| `CUBE.Tests.EditMode` (129개) | Runtime, 테스트러너, nunit(`overrideReferences`) | Runtime만 | WorldSelect 이상(뷰 코드는 EditMode로 못 돌린다) | asmdef. 지형 계산 테스트(`DetailSurface*Tests` 등)는 Runtime만 본다 [확인] | `verify.ps1 -Batch` |
| 기본 어셈블리 `Assembly-CSharp`(1개: `KUBIKOS - World/Scripts`), `Assembly-CSharp-Editor`(9개: `02.Scripts/Editor` 7, `ArtRef/Editor` 1 외) | 자동 참조 대상 전부 | 변경 없음 | 게임 어셈블리가 이들을 참조 | asmdef 없는 폴더를 직접 센 결과 [확인] | — |
| `PixelPipeline.Runtime/Editor` (경로 `Assets/Assets/PixelPipeline`) | `PixelPipeline.Editor`→`PixelPipeline.Runtime` 단방향(Runtime은 참조 없음) | 변경 없음 | CUBE.* 참조 | `AGENTS.md` §8: 기존 자동화, 수정 전 이유 기록 | — |

- **직접 vs 간접(도달 경로)**: 직접 참조는 위 표. 도달 가능한 전체(전이 폐포)는 Workshop→(Art→Integrated→CombatView→WorldSelect→Runtime)이며 순환은 없다(DAG, 손으로 위상 정렬해 확인 [확인]). 모든 asmdef가 필요한 어셈블리를 **직접 나열**하는 관례를 쓰고 있어 전이만으로 보이는 타입은 없다. Unity가 전이 참조를 컴파일에 허용하는지는 이 조사에서 시험하지 않았다 [미확인] — 직접 나열 관례 덕에 현재는 문제가 되지 않는다.
- `noEngineReferences`는 Runtime만 켜져 있다. 플랫폼·Editor 제한은 테스트·Editor 어셈블리에만 있다.
- 역참조: **없음**. 현재 의존 방향은 계획의 목표 방향과 일치한다 [확인].
- `tools/check-view-compile.ps1`은 Runtime~Integrated를 Unity 없이 컴파일하며 Art·Workshop은 제외한다(`architecture.md`·스크립트 머리말).

```mermaid
flowchart BT
  Runtime["CUBE.Runtime<br/>noEngineReferences"]
  Shared["CUBE.Shared"]
  WS["CUBE.WorldSelect"]
  PV["CUBE.PlayerView"]
  CV["CUBE.CombatView"]
  INT["CUBE.Integrated"]
  ART["CUBE.Art"]
  WK["CUBE.Workshop"]
  TEST["CUBE.Tests.EditMode"]
  WS --> Runtime
  WS --> Shared
  PV --> Runtime
  CV --> Runtime
  CV --> Shared
  CV --> WS
  CV --> PV
  INT --> Runtime
  INT --> Shared
  INT --> WS
  INT --> PV
  INT --> CV
  ART --> Runtime
  ART --> Shared
  ART --> WS
  ART --> PV
  ART --> CV
  ART --> INT
  WK --> ART
  WK --> INT
  WK --> CV
  WK --> WS
  WK --> PV
  WK --> Shared
  WK --> Runtime
  TEST --> Runtime
```
범례: 화살표 = **컴파일 참조(asmdef `references`)**, 화살표가 가리키는 쪽이 하위(참조당하는 쪽). 런타임 호출 방향과 다를 수 있다(§2.3: Integrated는 WorldSelect가 정의한 인터페이스를 구현하므로 런타임 호출은 WorldSelect→Integrated, 컴파일 참조는 Integrated→WorldSelect). InputSystem·URP 참조는 생략했다.

### 2.2 주요 타입과 책임 (SRP 입력 자료)
partial 파일 수가 책임 수가 아니다. 아래는 **메서드 단위로 본 변경 이유**다.

| 타입 (위치) | 규모 | 실제 책임(변경 이유) | 메모 |
|---|---|---|---|
| `DetailSurface` (Runtime/World) | 638행 | 면 좌표→높이·고체·표면·구역 조회, 열 단위 지연 캐시, 높이 필터, 둥근 표면 투영 연결(`WorldPosition` 292, `ColumnPosition` 279, `GroundElevationAt` 307) | 순수. `HeightFilter`(65)는 후주입 함수 |
| `FaceFrame`, `SlotScale`, `RoundedSurface`, `FaceWalker`, `FaceCrossing` (Runtime/World) | 92·108행 외 | 면 좌표계 변환, 상수(`DetailRefine=2`, `BlockSize=0.5`), 둥근 표면 점, 걷기 판정, 모서리 전환 계획 | 순수, UnityEngine 0건 |
| `CaveMap`, `CaveCutaway` (Runtime/World) | — | 통로 지도(걸어서 닿는 열의 바닥 높이, `FloorAt` 115), 플레이어 가까운 구획 판정(`IsNearChunk` 35, `DiffersFrom` 43) | 순수 상태값. 이미 Runtime에 있다(`CaveCutaway` 생성자 23) |
| `DetailWorld` (WorldSelect) | **27개 partial 파일, 합 9,265행** | ① 재질·룩(ctor 212, `SetLookProfile` 330) ② 좌표 변환(`ToPosition` 536, `ToColumnPosition` 530, `BasisAt` 550) ③ 청크 스트리밍·서명(`Stream` 624, `SignatureOf` 1213, `Begin/Run/FinishChunk` 841·870·950) ④ 열·소품 메시 생성(`AddColumn` 1373 외 약 20개 partial) ⑤ 충돌 청크와 정규 좌표(`UpdateCollision` 169, `BuildCollisionChunk` 258, `ToCanonical` 55, `ProjectCanonical` 108) ⑥ 지하 조명·횃불(`UpdateUnderground` Underground.cs 14) ⑦ 동굴 상태 보관(`Cave` 495, `Cutaway` 506, `_caveChanged`) ⑧ 빌보드·나무 반투명·지도 텍스처·그림자 | 변경 이유가 **8가지 이상**인 한 클래스. partial 분할은 파일 크기만 나눈다 |
| `SlotExplorer` (WorldSelect) | **4개 파일, 합 1,873행**, public 멤버 약 60개 | ① 입력 읽기(`ReadInput` 1125) ② 보행·물리 동기(`Walk` 815, `MoveBy` 843, `StepPhysics` 680, `SyncFromMotor` 716) ③ 동굴 판정·지도 빌드(`UpdateCave` 982, `BeginCaveBuild` 1047, `TryShowNearbyCave` 1085) ④ 면 전환·이웃 면 스트리밍(Faces.cs) ⑤ 카메라 초점 값(`CameraFocus` 243, `_cameraLift` 130) ⑥ 충돌 스트리밍(`UpdateCollisionStreaming` 756) ⑦ 스폰·도착(Spawn.cs) ⑧ 외부 질의(Ground.cs, 날씨·군계·지도) ⑨ 스프라이트 표시(`Place` 1154) | `IDetailCameraTarget`도 구현 |
| `WorldSelectView` (MonoBehaviour) | 1,075행 | 단계 전환, 조립(`Start` 179), 슬롯 진입(`EnterSlot` 554), 탐험 틱(`UpdateZoomMode` 623), 면 전환 호출(`ChangeFaceAtBoundary` 756) | 진행자. 조립 책임 포함 |
| `WorldSelectCamera` | 289행 | 카메라·조명 값 쓰기, 초점 추적(`AdvanceDetail` 114) | 상수 `LagCatchUpRate`(24) 하드코딩. **explorer 상태를 쓰지 않는다**(읽기 전용) [확인] |
| `ISlotDetailExtension` (WorldSelectView.cs 9행 정의) | — | 탐험 위에 올라가는 플레이 모듈 계약(진입·틱·면 전환·종료) | WorldSelect가 정의, Integrated가 구현 = 올바른 의존 역전 |
| `IntegratedCombatController` (Integrated) | — | 계약 구현, 전투·적·상자 조립 | `explorer`의 **구체 타입** `SlotExplorer`를 받는다 |
| `CapsuleMotor` (WorldSelect) | 323행 | 캡슐 물리(정규 좌표에서 움직임) | 유지 |

### 2.3 의존·호출 관계 (소스 대조)
**컴파일 의존과 런타임 호출은 방향이 다르다.**

```mermaid
flowchart LR
  subgraph WorldSelect
    WSV["WorldSelectView<br/>(조립·틱)"]
    SE["SlotExplorer<br/>(탐험 상태)"]
    DW["DetailWorld<br/>(메시·충돌·청크)"]
    CAM["WorldSelectCamera"]
    IEXT(("ISlotDetailExtension"))
    ICAM(("IDetailCameraTarget"))
  end
  subgraph Runtime
    DS["DetailSurface"]
    RS["RoundedSurface"]
    CM["CaveMap / CaveCutaway"]
    FW["FaceWalker / FaceFrame"]
  end
  INTC["IntegratedCombatController"]
  ART["Art: DioramaPreviewController 외"]
  WSV -- "new (Start 179)" --> CAM
  WSV -- "new SlotExplorer (EnterSlot 554)" --> SE
  SE -- "new DetailSurface/DetailWorld/FaceWalker<br/>(Faces.cs 128-142)" --> DS
  SE -- "new" --> DW
  SE -- "new CaveMap / CaveCutaway" --> CM
  DW --> DS
  DS --> RS
  WSV -. "호출(TickSlot)" .-> IEXT
  INTC -. "구현" .-> IEXT
  SE -. "구현" .-> ICAM
  CAM -. "읽기" .-> ICAM
  INTC -- "SlotExplorer 질의 약 60종" --> SE
  ART -- "InCave / CaveSeeThrough / ViewRotation 읽기" --> SE
```
범례: 실선 = 생성(`new`)·직접 호출, 점선 = 인터페이스 경유, 둥근 노드 = 인터페이스.

확인한 사실:
1. **조립 위치**: `WorldSelectView.Start`(179)가 `WorldSelectCamera`·`CubeRig`·렌더러들을 `new`로 만든다. `SlotExplorer`는 `EnterSlot`(554)에서 만들어지고, **면마다 `DetailSurface`·`DetailScatter`·`DetailWorld`·`FaceWalker`는 `SlotExplorer.CreateFaceContext`(Faces.cs 128~142)가 직접 `new`** 한다. 룩 프로필은 만든 뒤 `SetLookProfile`로 주입된다. 계획 원본의 "조립 위치: WorldSelectView.Start와 SlotExplorer.Faces.cs"가 정확하다 [확인].
2. **전투 연결 계약**: `ISlotDetailExtension`(WorldSelectView.cs 9)을 `IntegratedCombatController`(Integrated, 클래스 선언 21행)가 구현한다. 연결은 코드가 아니라 **씬 직렬화**다: `IntegratedCombatSceneBuilder.cs:74`가 `view.SetDetailExtension(controller)`를 부른다(에디터 전용 빌더). `WorldSelectView.Start`는 `_detailExtensionBehaviour as ISlotDetailExtension`으로 캐스트한다(186). WorldSelect가 Integrated 구체 타입을 알지 못한다 — 의존 역전이 이미 올바르다 [확인].
3. **카메라 계약**: `IDetailCameraTarget`(`ViewHalfHeight`, `DetailCameraRotation`, `CameraFocus`)을 `SlotExplorer`와 Workshop의 `FlatCameraTarget`이 구현한다. `WorldSelectCamera.FollowViewRotation`은 `target is not SlotExplorer`(WorldSelectCamera.cs 165행)로 구체 타입을 확인한다 — 이 한 곳만 계약을 우회한다 [확인].
4. **Art→WorldSelect 읽기**: `DioramaPreviewController`가 `explorer.InCave`(182), `explorer.CaveSeeThrough`(205), `FaceUpVector`, `BillboardFocus`를 매 프레임 읽고, `GraytailMoodLights`·`MeadowV3Rig`·`HeroDepthOcclusion`도 같은 방향이다. 허용된 방향(Art→WorldSelect)이며 Art는 explorer 상태를 **쓰지 않는다** [확인: 쓰기 호출 grep 0건]. `evidence/…/callsites.txt` "Art/Integrated가 읽는 explorer 상태".
5. **`ToPosition` 호출**: 정의 외 호출 37곳(주석 제외) — `DetailWorld` 파샬 33곳(`DetailWorld.cs` 12, `Graytail` 6, `Collision` 3, `BiomeProps`·`CaveDecor`·`VoxelCrown` 각 2 …), `SlotExplorer` 4곳(`LocalFocus` 222, `Ground.cs` 3곳). `evidence/…/toposition-callers.txt`.

### 2.4 한 프레임의 실행 순서 (탐험 중, `_detailExtension` 연결 상태)
```mermaid
sequenceDiagram
  participant U as Unity Update
  participant V as WorldSelectView.Update (263)
  participant E as SlotExplorer.Tick (642)
  participant W as DetailWorld
  participant X as IntegratedCombatController.TickSlot
  participant C as WorldSelectCamera
  participant A as Art.DioramaPreviewController.Update
  U->>V: UpdateZoomMode (623)
  V->>E: Tick(dt, keyboard=null) ※확장 연결 시 입력은 Integrated가 WalkWorld로 주입
  E->>E: UpdateCave (982): AdvanceCaveBuild → _covered 갱신 → _world.Cutaway/Cave 쓰기
  E->>W: UpdateUnderground (조명 블렌드, _cutaway 읽기)
  E->>W: StreamNearbyFaces → Stream (청크 서명 비교·생성·적용)
  E->>W: UpdateCollisionStreaming → UpdateCollision (_covered 읽기)
  E->>E: StepPhysics → SyncFromMotor → ProjectCanonical (물리→면 좌표)
  E->>E: UpdateCameraLift, Place (ToPosition 로 화면 초점)
  V->>X: TickSlot (적·전투·WalkWorld 입력 주입, explorer 질의)
  V->>V: TryTakeEdgeRequest → ChangeFaceAtBoundary
  V->>C: AdvanceDetail → ShowDetail → CameraPlaced
  Note over A: 같은 프레임의 Update 순서는 미지정<br/>(DefaultExecutionOrder 0건, meta executionOrder 없음)
  U->>A: Update: InCave·CaveSeeThrough 읽기 → 대기 중 상태 블렌드
```
- Art의 `Update`가 `WorldSelectView.Update`보다 먼저 도는지 나중인지는 **정의되지 않았다** [확인: `DefaultExecutionOrder` 0건, `.meta`에 `executionOrder` 0건]. 영향은 렌더 전용이며 최대 1프레임 지연으로 추정한다 [추정].
- 확장(`Integrated`)이 연결되면 키보드 입력은 `Tick`에 넘어가지 않고(`_detailExtension == null ? keyboard : null`, WorldSelectView.cs 약 651행) 통합 쪽이 `WalkWorld`·`RequestJump`로 주입한다.

### 2.5 데이터 흐름: 지형 데이터 → 화면·물리
```mermaid
flowchart LR
  TF["TerrainField<br/>원본 큐브 지형(시드)"] --> DS["DetailSurface<br/>HeightAt, IsSolid, SunkDepthAt"]
  DS --> WP["WorldPosition(u,h,v)<br/>offset = h − 열높이 − 침하×refine"]
  WP --> CAN["정규(물리) 좌표 = ToCanonical<br/>(= 충돌 모드의 ToPosition)"]
  DS --> GRID["ToPosition(화면)<br/>h += 열높이 − gridReference(=Width) 후 WorldPosition"]
  GRID --> MESH["화면 청크 메시 (DetailWorld.Stream)"]
  CAN --> COLL["충돌 청크 MeshCollider (UpdateCollision)"]
  COLL --> MOTOR["CapsuleMotor (정규 좌표)"]
  MOTOR --> PROJ["ProjectCanonical → (u, v, h)"]
  PROJ --> FOCUS["SlotExplorer: _u,_v,_feet,_shownFeet"]
  FOCUS --> GRID
  GRID --> FOC["LocalFocus → Focus(view 회전) → 카메라·Integrated"]
```
- 화면 좌표와 물리 좌표는 **같은 `WorldPosition` 공식에 서로 다른 `h`를 넣어** 얻는다. 차이는 `HeightAt(열) − gridReference`만큼의 법선 오프셋이다(§5).

## 3. 발견한 주요 결합 (중요도순)
각 항목은 `현재 결함이 있다`가 아니라 `변경하면 깨질 수 있는 결합`이다. 실행으로 증명한 결함은 없다.

| # | 중요도 | 결합 | 근거 | 영향 단계 |
|---|---|---|---|---|
| C1 | 높음 | **`_collisionMode` 하나가 같은 클래스의 좌표 의미와 생성 내용을 바꾼다.** `ToPosition`(536)은 이 플래그가 켜져 있으면 공통 격자 보정을 건너뛰어 정규 좌표를 돌려준다(538). 읽기 12곳이 6개 파일에 흩어져 있다(`DetailWorld.cs` 6, `SetPieces` 2, `CaveDecor`·`Clumps`·`Litter`·`PropShadow` 각 1). 쓰기는 `BuildCollisionChunk`(Collision.cs 261, `finally`로 331에서 **이전 값이 아니라 `false`** 로 복원) | `evidence/…/callsites.txt` `_collisionMode` | T2 |
| C2 | 높음 | **`_covered` 한 필드가 세 역할**(관찰 의미 구분표는 3부 §3.1.1: `InCave`=`_cutaway != null`, `CaveSeeThrough`=`_covered ∨ _cutaway != null`, 쓰기 두 곳이 서로 다른 식 — 값이 서로 동치가 아니다): ① 충돌 준비 수준(`HasUsableCollision`·`UpdateCollision`의 `underground` — SlotExplorer.cs 690·760·846, Spawn.cs 121) ② Art 투시 힌트(`CaveSeeThrough` 535) ③ 로딩 완료 판정(`IsArrivalReady` 69). 게다가 **쓰는 곳이 두 정의를 쓴다**: `UpdateCave`(996)는 `InCaveSpace`(지붕 **또는** 입구 구덩이), `TeleportMotor`(789)는 `IsCovered`(지붕만). 공중에서는 갱신되지 않는다(990) | SlotExplorer.cs | T3 |
| C3 | 중간 | **동굴 상태가 두 객체에 이중 보관·세 곳에서 변경**: `SlotExplorer._cutaway`(154)와 `DetailWorld._cutaway`(325), `DetailWorld._cave`(324)·`_caveChanged`(326)·`_undergroundBlend`(210)·Art `_caveBlend`. 쓰기 호출은 `UpdateCave`·`AdvanceCaveBuild`·`NotifyCaveGrown`. `SetActiveFace`는 `_buildingCave`·`_caveOrigin`·`_nearCaveProbe`·`_openSkySeconds`·`_cutaway`·`_covered`를 초기화하지 않는다. 진행 중 `CaveMap`은 시작 시 활성 면의 `_walker`와 활성 `_surface`를 읽는 콜백 `InCaveSpace`를 보관해, 면이 바뀐 뒤 다른 면 표면으로 판정하고 완료 시 **현재 활성 면 월드**에 쓴다(SlotExplorer.cs 1047~1080) → 면 혼선의 **구조적 위험** [소스 확인, 실제 발생·재현은 미확인; 3부 §4.1 a~f] | SlotExplorer.cs 982~1044, Faces.cs 150 | T3 |
| C4 | 중간 | **청크 서명이 가림 상태(cutaway 유무)를 입력으로 포함**: `SignatureOf`(1213)가 `near`(cutaway 없음 0 / 있음·멀다 1 / 있음·가깝다 2)를 섞는다. T0 실측: 단면 전환마다 서명 144개 변경, 메시 내용(`fullHash`)·GameObject·Mesh 인스턴스 변경 0/144(근접 9·원거리 135; 3부 §3.3.1 — 메시·ID 변화는 소비 증거가 아니다) → 중복 재생성 | T0 r2/r2.1 review, DetailWorld.cs 1213~1217 | T4 |
| C5 | 중간 | **정규 좌표 입력을 가정하는 역변환에 화면 좌표가 들어간다**: `ProjectCanonical`(Collision.cs 108)은 정규 좌표를 받는 것이 계약인데 `TrySetPosition`(SlotExplorer.cs 589)과 `SnapToGround`(Ground.cs 203)는 **공개(화면) 위치**를 `Quaternion.Inverse(_view)`만 적용해 넣는다. 두 호출 모두 `h` 출력은 버리고 `(u, v)`만 쓰므로 평지에서는 영향이 없을 수 있다. 법선 오프셋이 달라지는 모서리 둥근 띠에서 `(u, v)` 해가 달라지는지는 [미확인] | SlotExplorer.cs 584~604, Ground.cs 199~206 | T2 |
| C6 | 중간 | **`SlotExplorer` 하나가 입력·물리 동기·동굴·면 전환·카메라 값·질의 약 60종**을 가진다. 소비자(Integrated 12개 파일, Art 5개 파일, Workshop 1개 파일)가 전체 타입을 받는다 | `SlotExplorer` 참조 파일 목록(callsites) | T3 |
| C7 | 낮음~중간 | **Art 읽기 시점이 정의되지 않음**: 실행 순서 미지정(§2.4). 화면 전용 | DioramaPreviewController.cs 132 | T3 검증 시 기록 |
| C8 | 낮음 | **조립이 흩어져 있고 카메라 상수가 하드코딩**: `WorldSelectCamera`는 `new WorldSelectCamera(camera)`(WorldSelectView.cs 188)와 Workshop에서 각각 만들며 `LagCatchUpRate = 5f`(24)가 `const`다 | WorldSelectCamera.cs 24, 156 | T5 |
| C9 | 낮음 | **주석이 옛 동작을 설명한다**(계획 원본이 지적한 항목과 일치): `DetailWorld.cs` 516~518("걷어내기가 켜진 동안 모든 열이 이 기준을 함께 쓴다"는 현재 동작과 다르다 — 현재는 **항상** 이 기준을 쓴다), 322("지붕 걷어내기·지하 기준 높이를 무시하고…"), 525~526(`ToPosition`용 `<summary>`가 `ToColumnPosition`의 요약 위에 중복), `DetailWorld.Collision.cs` 9~11 | 각 행 | T1 문서 정정 |

**좋은 점(유지)**: Runtime 순수성(UnityEngine 0건), `DetailSurface`·`FaceFrame`·`CaveMap`·`CaveCutaway`가 이미 엔진 독립 값/계산이라는 점, `ISlotDetailExtension`·`IDetailCameraTarget` 계약, 정규 좌표 정/역변환 쌍(`ToCanonical`↔`ProjectCanonical`)이 한 파일에 있다는 점, WorldSelect의 역참조 0건.

## 4. 상태 소유권 (읽기·쓰기 관계표)

필드명은 실제 소스 이름이다. `쓰는 곳`·`읽는 곳`은 `evidence/…/callsites.txt`의 grep 결과를 열어 대조했다(전체 목록은 증거 파일).

| 상태 | 선언 위치 | 현재 소유자 | 쓰는 곳 | 읽는 곳 | 변경 시점 | 수명 | 목표 소유자(후보) | 위험 |
|---|---|---|---|---|---|---|---|---|
| `_covered` | SlotExplorer.cs 138 | SlotExplorer | `UpdateCave` 996(땅에 서 있을 때만), `TeleportMotor` 789 | 69, 535, 690, 760, 792, 846, Spawn.cs 121 | 프레임(Tick)·텔레포트 | 탐험자 | 값 구조체로 3역할 분리(T3) | C2: 세 의미·두 정의 |
| `_collisionMode` | DetailWorld.cs 323 | DetailWorld | `BuildCollisionChunk` 261(true)·331(false) | 12곳(§3 C1) | 충돌 청크 빌드 동안만 | 면 월드 | 빌드 컨텍스트 값(T2) | C1 |
| `_cutaway` | DetailWorld.cs 325 / SlotExplorer.cs 154 | **둘 다** | SlotExplorer `UpdateCave` 1012·1021·1031·1042 → `_world.Cutaway` setter 506 | DetailWorld 1216·1288·Underground 17·121, SlotExplorer 529·535·1018, Faces.cs 78 | 구획 경계·층 변화·굴 이탈 | 면 월드(복제본이 explorer에도 있음) | 한 곳(CaveView 후보, T3) | C3 이중 보관 |
| `_cave` | DetailWorld.cs 324 | DetailWorld | `Cave` setter(SlotExplorer `BeginCaveBuild` 1051, `AdvanceCaveBuild` 1076, `UpdateCave` 1039) | 1228, 1262, SlotExplorer.Ground.cs 177 | 굴 지도 빌드 완료·이탈 0.4초 후 | 면 월드 | 동일(T3) | 면 전환 시 이전 면 잔류 [추정] |
| `_caveChanged` | DetailWorld.cs 326 | DetailWorld | 500·511(setter), 1282(`NotifyCaveGrown`)·634(소비) | 632(`Stream`) | 굴/단면 변경 시 | 면 월드 | 청크 스트리머(T4) | 읽고 즉시 false로 소비 |
| `_gridReference` | DetailWorld.cs 518 | DetailWorld | ctor 215 한 번(`surface.Width`) | 543(`ToPosition`) | 불변 | 면 월드 | 상수 값으로 `DetailSurface` 메서드에 인자(T1) | 주석 C9 |
| `_u`, `_v` | SlotExplorer.cs 144~145 | SlotExplorer | `SyncFromMotor` 723~724, `TryChangeFace`, 스폰·`TrySetPosition` | 거의 전부 | 프레임 | 탐험자 | 유지 | 물리 결과(ProjectCanonical)와 화면 동일 값을 겸용 |
| `_feet` / `_shownFeet` | 146 / 147 | SlotExplorer | `SyncFromMotor` 729·726, `TeleportMotor`, 면 전환 | `_feet`: 판정·굴 조건, `_shownFeet`: `LocalFocus`(222)·카메라 | 프레임 | 탐험자 | 유지 | `_shownFeet = height + _stepLag`(화면 보간 포함)이 `LocalFocus`로 흘러 카메라가 읽는다 — 화면 보간 값이 초점의 입력 |
| `Focus` / `LocalFocus` | SlotExplorer.cs 219 / 222 | 파생값 | — | 카메라(`CameraFocus` 243)·Integrated·Art | 요청 시 계산 | — | 유지 | 화면 좌표 계약 |
| `_cameraLift`, `_cameraLiftResidual`, `_groundLift`, `_prevGroundLift` | 125~134 | SlotExplorer | `StepPhysics` 687, `SyncFromMotor`, `UpdateCameraLift` 660 | `CameraFocus` 246, `GroundFocus` 636 | 프레임 | 탐험자 | 유지(카메라 값이지만 explorer 안에 있음) | 카메라 보정이 탐험 상태 안에 있다(C6) |
| 카메라 추적 `_followFocus`·`_followVelocity`·`_yaw`·`_detailRotation` | WorldSelectCamera.cs | WorldSelectCamera | `AdvanceDetail` 114 | 같은 클래스 | 프레임 | 카메라 | 유지 | explorer 쓰기 없음 [확인] |
| `_undergroundBlend` | DetailWorld.cs 210 | DetailWorld | `UpdateUnderground` Underground.cs 18 | 같은 파일(조명 적용) | 프레임, `UndergroundFadeSeconds` | 면 월드(`_cutaway != null`이 목표) | 조명 출력(T3) | 목표값이 동굴 판정에 종속 |
| Art `_caveBlend` | DioramaPreviewController.cs | Art | Update 182 | 같은 클래스 | 프레임 | Art | 유지 | `explorer.InCave` 읽기 시점 미지정(C7) |
| `_chunks`, `_signatures`, `_pending`, `_job` | DetailWorld.cs 187·188·189·197 | DetailWorld | `Stream` 624~751, `Dispose` 757 | 같은 메서드, `CountUnbuiltChunks` 593 | 프레임 | 면 월드 | 청크 스트리머(T4) | 서명이 가림 상태 포함(C4) |
| `_collision`(충돌 청크) | Collision.cs 36 | DetailWorld | `UpdateCollision` 169, `ClearCollision` 248 | `HasUsableCollision` 156 | 프레임·`ClearCollision` | 면 월드 | 유지(T2에서 읽기만 분리) | 면 전환 시 `ClearCollision`이 이웃 면에서 호출됨(SlotExplorer.cs 770, 777) |
| `_caveOrigin`, `_buildingCave`, `_nearCaveProbe`, `_openSkySeconds` | SlotExplorer.cs 148~153 | SlotExplorer | `UpdateCave`·`BeginCaveBuild`·`AdvanceCaveBuild`·`TryShowNearbyCave` | 같은 메서드들 | 프레임 | 탐험자 | 동굴 판정 순수 로직(T3) | 시간·이동거리 규칙이 프레임에 묶임 |

### 4.1 문제 식별 요약 (요청서 §5.1 질문)
- **하나의 상태가 여러 의미**: `_covered`(C2), `_shownFeet`(화면 보간 + 카메라 초점 입력).
- **같은 상태를 서로 다른 객체가 변경**: `_cutaway`(SlotExplorer와 DetailWorld 복제), 동굴 지도(`SlotExplorer`가 만들고 `DetailWorld`가 소유).
- **임시 모드 변경이 다른 계산에 영향**: `_collisionMode`가 `ToPosition`·`PassageSignatureOf`·`ReadsCaveVoxels`·소품 생성에 영향. 충돌 빌드는 화면 청크 `_job`이 프레임에 걸쳐 진행되는 사이에 끼어들 수 있어 `_billboardBuffer` 외 3개 버퍼를 스냅샷 후 복원한다(Collision.cs 263~266, 332~335) — 현재는 메인 스레드·원자적이라 안전하나 새 버퍼가 늘면 복원 누락 위험.
- **화면 상태가 물리 계산에 유입**: `_cutaway` → `SignatureOf` → 어떤 청크가 어떤 입력으로 다시 만들어지는지(화면 메시). 충돌 메시는 `ReadsCaveVoxels`·`PassageSignatureOf`에서 `_collisionMode`로 가림 상태를 **의도적으로 무시**한다(1229·1288) — 좋은 격리다. 반면 `_covered`는 물리 준비 수준을 정하는 데 쓰이고 같은 필드가 렌더 힌트로도 쓰인다.
- **한 프레임에 다른 시점의 상태**: `Tick`은 `UpdateCave`(이번 프레임 `_covered`) → `Stream`(이번 프레임 cutaway) → `StepPhysics`(`_covered` 그대로) 순이다. `UpdateCave`는 공중에서 일찍 반환해 직전 상태를 유지한다(990). Art는 정의되지 않은 순서로 읽는다(C7).
- **초기화·복원이 호출 순서에 의존**: `_collisionMode`의 `finally` 복원이 이전 값이 아니라 `false`라 **중첩 호출이 생기면 틀린다**(현재는 중첩 호출 경로 없음 [확인: BuildCollisionChunk 내부에서 BuildCollisionChunk 호출 0건]).

## 5. 좌표계와 데이터 계약

한 칸/블록과 월드 유닛: `SlotScale.DetailRefine = 2`, `BlockSize = 1/2`(SlotScale.cs). **원본 지형 1칸 = 1 월드 유닛 = 상세 블록 2×2**, 상세 블록 한 변 = 0.5 월드 유닛. T0 r2.1이 표본 878개(h/h+1)로 교차 검증했다.

| 좌표계 | 의미 | 단위 | 기준점 | 축 방향 | 높이 기준 | 입력 | 출력 | 사용처 |
|---|---|---|---|---|---|---|---|---|
| ① 논리 지형(원본 칸) | `TerrainField`가 정의하는 원본 큐브 칸 `Int3` | 원본 1칸 | 큐브 원점 | 월드 x,y,z | 칸 y | 시드 | 고체·군계·지표 | `TerrainField`, `SlotCellMapper` |
| ② 면 로컬(상세 블록) | 한 바깥면을 바닥으로 본 `(u, h, v)` | 상세 블록(정수 열 + 연속 값) | 면 한 모서리(0) | u = `FaceFrame.Right`, h = 면 법선, v = `FaceFrame.Forward` | `h` = 법선 방향 절대 블록 수, 열 높이 `HeightAt` | 지형 | `HeightAt(u,v)`, `IsSolid` | `DetailSurface`, `FaceWalker`, SlotExplorer `_u,_v,_feet` |
| ③ 정규(= 물리) | `WorldPosition(u,h,v)·BlockSize`. 충돌 메시·캡슐 위치 | 월드 유닛 | 큐브 중심 | 큐브 월드 축 | 법선 오프셋 = **h − HeightAt(열) − SunkDepth×refine** | (u,h,v) | `Vector3`(큐브 좌표) | `ToCanonical`, 충돌 청크, `CapsuleMotor`, `ProjectCanonical` 입력 |
| ④ 화면 배치용 표시(공통 격자) | `ToPosition`(충돌 모드가 아닐 때) | 월드 유닛 | 큐브 중심 | 큐브 월드 축 | 법선 오프셋 = **h − gridReference(=면 너비) − SunkDepth×refine** (코드: `h += HeightAt − gridReference` 후 `WorldPosition`, DetailWorld.cs 543) | (u,h,v) | `Vector3`(큐브 좌표) | 화면 청크 메시, `LocalFocus`, `Ground.cs` 질의 |
| ⑤ 공개 화면 좌표 | ④ 또는 ③에 `_view`(면을 +Y로 돌리는 회전) 적용 | 월드 유닛 | 큐브 중심 | "지면 = x·z, 위 = +Y" | ④ 기준 | ④·③ | `Focus`, `GroundPoint`, `SnapToGround` 반환 | Integrated(적·상자), Art, 카메라 |
| ⑥ Unity 월드 | `_space`가 부모 아래에서 ⑤를 받는 최종 변환 | 월드 유닛 | 씬 원점 | Unity | — | — | `Transform` | 렌더링, 물리 질의 |
| ⑦ 카메라 뷰포트 | `Camera.WorldToViewportPoint` 결과 | 0~1 | 화면 좌하단 | — | — | ⑥ | 뷰포트 | 가림·표본 가시성(T0 H5 51표본, 실제 행렬 사용) |
| ⑧ 화면 픽셀 | 픽셀 패스 해상도 격자 | 픽셀 | — | — | — | ⑦ | 픽셀 | Art 픽셀 패스(`GraytailPixelPass`) [미확인: 이번 조사 범위 밖] |

핵심 계약:
- **③과 ④는 같은 `WorldPosition` 공식에 다른 `h`를 넣은 서로 다른 연산이다**. 차이는 `HeightAt(열) − gridReference`만큼의 법선 이동이다. "충돌 모드"일 때만 `ToPosition`이 ③을 돌려준다(DetailWorld.cs 538~544). 따라서 `ToPosition`은 **호출 시점의 플래그에 의존하는 한 함수 이름이 두 계약을 겸한다**(C1).
- **순방향/역방향**: 정규 → 면 좌표는 `ProjectCanonical`(뉴턴 4회 반복, `|du|+|dv|<0.002`면 종료, `u,v`를 `[-width, 2·width]`로 제한. Collision.cs 108~146). 반대 방향 정확 역함수는 없다. 높이는 `h = HeightAt(열) + dot(position − GroundExtended, 법선)/BlockSize`(145)로 **정규 좌표의 오프셋 규약**을 복원한다. 즉 역변환은 ③에 대한 것이며 ④에는 정의되어 있지 않다.
- **침하량 적용 위치**: `DetailSurface.WorldPosition`(Runtime, 292~300)의 `SunkDepthAt(...)×_refine`로 ③·④ 둘 다에 같이 들어간다. 침하는 입구 구덩이 열에서만 0이 아니다(`SunkDepthAt` 338, `MouthDistanceSquared` 반경 15).
- **반올림/바닥**: `WorldPosition`·`ToPosition`은 `Mathf.FloorToInt(u,v)`로 열을 정한다(543). 면 밖(`Clamp`) 좌표는 가장자리 열로 붙는다(`Clamp`, `WorldPosition`의 `edgeU/edgeV`). `ProjectCanonical`은 `u,v`를 `[−w, 2w]`로 두어 모서리 넘기 판정이 가능하다. `_feet`는 착지 시 `RoundToInt(height)`(SlotExplorer.cs 729)이다. 정수·실수 변환 위치가 이 세 곳이다 [확인].
- **gridReference와 높이 기준**: `gridReference`는 면 너비(`surface.Width`)로 **모든 면이 같은 값**이라 모서리에서 어긋나지 않는다(DetailWorld.cs 541 주석). 계획 원본의 "공통 기준 R" 후보와 같은 값이다. 값 자체는 `PROVISIONAL(확정 아님)`이다.
- **오차 허용 기준**: 순수 계산끼리는 동일값을 기대한다. 실제 장면 비교의 허용 오차는 T0가 측정한 반복 편차를 근거로 한다(r1이 기록한 카메라 Y 차 1.41e-4/1.22e-4/2.63e-4는 **잘못 통과로 기록된 값**이라 근거로 쓰지 않는다. r2의 핀+동결 렌더 행렬 차는 0, 자연 정착 후 변동 0이다). 합격 기준 수치는 **디렉터 결정 전까지 확정하지 않는다**(A2 입력으로 §2부 12절).
- **의도된 차이인지 결함인지**: ③과 ④가 다르다는 사실은 디렉터 결정(2026-12-16 "항상 격자 모드로 통일")에 따라 **의도된 동작**이다. 이 문서는 그 결정을 바꾸지 않는다. 다만 ④로 놓은 소품·적(Integrated)이 ③의 충돌과 어긋나는지는 T2에서 `H3/H4`로 확인할 항목이며, 현재 결함으로 판정하지 않는다.
- **수평 근사 좌표**: 전투·Integrated는 ⑤에서 x·z를 지면으로 본다(`architecture.md` 140행). `SlotExplorer.Walk`는 화면 방향 `(x, y)`를 `(y+x, y−x)`의 면 방향으로 바꾼다(815~828). 이 변환은 화면(대각선) → `(u,v)`이며 물리가 아니다.

## 6. 객체 수명과 자원 소유권

| 객체 | 생성자/생성 위치 | 소유자 | 사용 기간 | 교체 조건 | 해제 책임 | 위험 |
|---|---|---|---|---|---|---|
| `SlotExplorer` | `WorldSelectView.EnterSlot` 578 | `WorldSelectView._explorer` | 슬롯 탐험 한 번 | 슬롯 재진입·새 시드(`_explorer = null` 747·961) | `WorldSelectView`가 `Dispose()` 호출(`OnDestroy` 230, 줌아웃 끝 746, 시드 교체 960) | 줌아웃과 면 이동 중 이전 값 잔류는 아래 참조 |
| 면 `FaceContext`(= `DetailSurface`+`DetailWorld`+`FaceWalker`) | `SlotExplorer.CreateFaceContext` Faces.cs 128 (ctor, `PreloadFace`, `TryChangeFace`) | `SlotExplorer._faceContexts` | 탐험자 수명(면마다 한 번, 재사용) | 면 재진입 시 `FindFaceContext` 재사용. 룩 변경 시 `SetLookProfile` | `SlotExplorer.Dispose` → `FaceContext.Dispose` → `DetailWorld.Dispose` 757 | 이웃 면이 보이지 않을 때 `Visible=false`일 뿐 해제되지 않음(탐험 종료 때까지 유지) [확인: `FaceContext` 제거 호출 0건] |
| `DetailSurface` | `CreateFaceContext` 131 | `FaceContext` | 면 수명 | 룩 프로필로 `HeightFilter` 교체 | GC(관리 객체, 열 캐시 `int[]`) | `HeightFilter` 교체 시 `_filteredHeights` 재할당 |
| 지형 `TerrainField` | `WorldSelectView`의 시드 빌드(`SeedBuild`) | `WorldSelectView._terrain` | 시드 수명 | `ResetWorldSeed`/`NewGame` | GC | 탐험자가 참조 유지 중 시드가 바뀌면 `SlotExplorer`도 폐기됨(`_explorer = null`) |
| 동굴 지도 `CaveMap` | `SlotExplorer.BeginCaveBuild` 1049 | 완료 전 `_buildingCave`, 사용 중 `DetailWorld._cave` | 굴 안 동안·이탈 0.4초 후(`UncoverHoldSeconds` 45) | 24칸 이동마다 재생성(`CaveMapStep`), 바닥 불일치 시 | `Cave = null`(1039). 명시적 폐기 없음(GC) | 면 전환 시 이전 면 DetailWorld에 남음 [추정] |
| `CaveCutaway` | `UpdateCave` 1017 | `SlotExplorer._cutaway` + `DetailWorld._cutaway` | 굴 안 동안 | 구획 경계·층이 바뀔 때만 새로 만듦(`DiffersFrom`) | null 대입(1013, 1032, 1042) | 이중 보관 |
| 화면 청크 `GameObject`+`Mesh` | `DetailWorld.FinishChunk` 950 | `_chunks`(키→`GameObject`) | 반경 `radius + 2청크` 안 | `Stream`에서 서명이 달라졌을 때 재생성 | `DestroyChunk` 793(메시·오브젝트), `Dispose` 757 | 만들던 키가 지워지면 `_job = null`(742) |
| 청크 작업 `ChunkJob` | `BeginChunk` 841 | `DetailWorld._job` | 여러 프레임 | 완료 시 `_job = null`, 같은 키 재요청은 `resumed`로 건너뜀(678) | `Dispose` 759 | 서명 불일치 결과는 `-1`로 남겨 다시 만든다(710). 생성 결과 폐기 횟수는 **직접 측정 불가**(T0 r2.1) |
| 충돌 청크 `CollisionChunk`(`GameObject`+`Mesh`+`MeshCollider`) | `BuildCollisionChunk` 258 | `DetailWorld._collision` | 서 있는 구획 둘레 | `underground`/`Full`/`Low` 불일치 시 재생성 | `DestroyCollisionChunk` 342, `ClearCollision` 248 | 이웃 면은 경계 가까이일 때만 유지, 아니면 `ClearCollision` |
| 소품·나무·빌보드 | 청크 빌드 중 버퍼(`_billboardBuffer` 등) → `FinishChunk` | `DetailWorld` | 청크 수명 | 청크 재생성 | `DestroyBillboards`, `ClearAllBillboards` | 충돌 빌드가 4개 버퍼를 스냅샷·복원(Collision.cs 263~266) |
| 횃불·지하 조명 `Light` | `UpdateUnderground` Underground.cs | `DetailWorld._torchLights` 등 | 굴 안 동안 | — | `SetUndergroundLighting(false)`(`Dispose` 763) | 전역 `RenderSettings` 일부(`_savedAmbient`)를 복원 |
| 카메라 `WorldSelectCamera` | `WorldSelectView.Start` 188, Workshop | 생성한 쪽 | 장면 수명 | — | GC(`Camera`는 씬 소유) | `FindObjectsByType<Light>`로 태양을 찾는 생성자(WorldSelectCamera.cs 61) — 조립 시점 의존 |
| 이벤트 구독 | `_drag.Clicked += …`(Start 204) 등 | `WorldSelectView` | 장면 수명 | — | 장면 파괴로 함께 소멸. `-=` 없음 | 탐험 경로(`DetailWorld`·`SlotExplorer`)에는 C# 이벤트 구독이 없다 [확인] |
| `IntegratedCombatController` | 씬 직렬화 | 씬 | 장면 수명 | `ExitSlot` 259, 재진입 `Enter` | `ExitSlot`(WorldSelectView.OnDestroy 229, 슬롯 종료 시 `LeaveDetail`) | 확장 객체가 explorer를 참조 유지 가능(재진입 시 `_explorer != explorer` 확인, 177~185) |

면 이동·슬롯 이탈·재시작·동굴 진입/이탈 시 **이전 상태나 늦은 결과가 남을 수 있는 경로**:
1. 면 이동: 이전 면의 `Cutaway`/`Cave`/`_undergroundBlend`/충돌 청크 [추정, T3·T2 확인]. 충돌은 `UpdateCollisionStreaming`이 이웃 면에서 경계 밖이면 `ClearCollision`(SlotExplorer.cs 770, 776)을 호출해 정리한다 [확인].
2. 슬롯 이탈: `ExitSlot` → `LeaveDetail` → `ZoomingOut` 끝에서 `_explorer.Dispose()` + `_explorer = null`(WorldSelectView.cs 746~747). `DetailWorld.Dispose`가 `_job = null`을 먼저 둔다(759) [확인] → 이탈 후 늦게 적용되는 결과 경로 없음.
3. 새 게임/시드 변경: `_explorer.Dispose()`(960~961). 같은 패턴 [확인].
4. 동굴 이탈 지연: `UncoverHoldSeconds`(0.4초) 후에야 `Cave`/`Cutaway`를 null로 만든다 → 그 사이 청크 서명이 한 번 더 바뀌지 않는지는 T0가 측정한 전환 구간 밖 [미확인].
