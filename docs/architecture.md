# 코드 구조 (2026-12-08 개편 3단계, 2026-12-13 asmdef 분리 반영, 2026-12-17 A1 r1·r2 의존 설계 절 추가)

게임 코드는 **계산(엔진 무관)** 과 **화면(Unity)** 으로 나눈다. 계산은 테스트가 먼저(`AGENTS.md` §3.0), 화면은 캡처로 확인한다.

## 어셈블리와 의존 방향
```
CUBE.Runtime   (Assets/Game/Runtime)            엔진 참조 없음. 지형·배치·회전·플레이어 동작 계산.
   ▲
CUBE.Shared    (Assets/02.Scripts/Shared)       여러 화면이 같이 쓰는 작은 도구(자리표시자 스프라이트, URP 기본 셰이더 PipelineShaders, 공통 재질 ID ShaderIds).
   ▲
CUBE.WorldSelect (Assets/02.Scripts/WorldSelect) 월드 선택·큐브 화면·탐험 화면. Runtime·Shared·Unity.InputSystem 만 참조.
   ▲
CUBE.PlayerView (Assets/02.Scripts/Player)       시험 장면 플레이어 조작. Runtime·Unity.InputSystem.
   ▲
CUBE.CombatView (Assets/02.Scripts/Combat)       전투 화면(적·무기·발사체·HUD). Runtime·Shared·WorldSelect·PlayerView.
   ▲
CUBE.Integrated (Assets/02.Scripts/Integrated)   탐험+전투 통합(CombatSession 등). 위 전부.
   ▲
CUBE.Art      (Assets/03.Art/Runtime)            시안 v3 연출(픽셀 패스·조명·가림). 위 전부 + URP(Core/Universal Runtime).
   ▲
CUBE.Workshop (Assets/02.Scripts/Workshop)       전투 작업장(개발 도구). 위 전부.
Assembly-CSharp-Editor (02.Scripts/Editor 등)    에디터 도구. 모든 asmdef 어셈블리를 본다(자동 참조).
```
- 화살표 반대 방향 참조는 금지다(Runtime 이 UnityEngine 을, WorldSelect 가 Integrated·03.Art 를, Integrated 가 Art·Workshop 을 쓰지 않는다). asmdef 가 이를 컴파일 오류로 막는다.
- `tools\check-view-compile.ps1` 은 Runtime~Integrated 를 Unity 없이 컴파일한다. Art·Workshop 은 URP API 를 써서 스텁으로 빌드하지 못하므로 Unity 재컴파일로만 확인된다.
- 작업장은 실제 게임과 같은 전투 본체를 안에서 조립하므로 `Integrated`·`Art` 의 `AssemblyInfo.cs` 가 `InternalsVisibleTo("CUBE.Workshop")` 로 내부 타입을 보여 준다. 다른 어셈블리에 내부 타입이 필요하면 공개로 올리고 XML 문서 주석을 단다.
- 게임 코드는 `tools/`나 AI 도구에 의존하지 않는다(`AGENTS.md` §3).
- **위 도식은 계층 순서이며 asmdef 직접 참조 목록과 다르다**(A1 r1 정정, 2026-12-17). 실제 직접 참조: `Shared` 는 어떤 어셈블리도 참조하지 않는다(Runtime 도 참조하지 않는다). `PlayerView` 는 Runtime·InputSystem 만, `WorldSelect` 는 Runtime·Shared·InputSystem 만 참조한다. 어셈블리별 직접 참조·금지 참조·근거·검증 방법은 [`architecture-v2-a1.md` §2.1](architecture-v2-a1.md)이 정본이다.
- `WorldSelect` 의 `AssemblyInfo.cs` 는 `InternalsVisibleTo("CUBE.CombatView")` 로 내부 타입을 보여 준다(`Integrated`·`Art` 의 Workshop 공개와 별개).

## 지형·탐험 아키텍처 개편 v2 — 현재(AS-IS)와 목표(TO-BE) 구분 (A1 r1→r2→r2.1→r2.2→r2.3→r2.3 최종 정정, 2026-12-17)
> 이 절은 **요약과 길잡이**다. 상세 근거는 아래 두 문서와 `production/evidence/20261217-110528-A1-r1/`에 있다. **목표(TO-BE)는 외부 검토 전의 설계 후보이며 구현된 구조가 아니다.** 계획 원본: `outputs/cube-architecture-v2/CUBE-architecture-v2.md`.

| 문서 | 내용 |
|---|---|
| [`architecture-v2-a1.md`](architecture-v2-a1.md) (1부, **현재 구조**) | 어셈블리 참조표(11개 asmdef, 이름 기반 참조 전부 확인), 주요 타입 책임, 호출·프레임 순서·데이터 흐름 다이어그램, 발견한 결합 C1~C9, 상태 읽기·쓰기표, 객체 수명·자원 소유권, 좌표계 8종과 데이터 계약 |
| [`architecture-v2-a1-r2.md`](architecture-v2-a1-r2.md) (3부, **r1·r2·r2.1 외부 검토 대응·정정(현재 r2.3 최종 정정), 같은 주제는 3부가 정본**) | T1 화면/물리 경계의 중간 상태와 회귀 방어, `_collisionMode` 전수 표(쓰기 2·읽기 12)와 제거 후보 비교, T0 수집기 의존성·전환·단면 강제 계약, 동굴 지도 빌드의 면별 소유권·수명, `observation/1` 완전 계약(필드 12속성, 해시·직렬화), 면 식별(`faceId`≠`faceUp`), `noFloor` 존재·지도 상태(판정 순서 §5.3.2.2), 독립 검사 S1~S8, 검사 목록 A2-1~33(최소 구현 목록·이관 항목 §5.6.1), 상태 관찰 의미 구분, 충돌 수집기 접근·결정성 12항목, 단면 3조건(요청 유지·소비·보존), 결정 항목 재분류, 문서 정정 18건 |
| [`architecture-v2-a1-target.md`](architecture-v2-a1-target.md) (2부, **목표 후보**) | 목표 구조, SOLID 대조, 신규 추상화 검토표(채택 5·조사 2·보류 5), 이동하지 않을 코드, 확장 사례 영향, T1~T5 전환·추적표, A2 자동 검사 요구사항, 미결정·위험 |
| [`harness/a2-checks.md`](harness/a2-checks.md) (**A2 검증 하네스 현황**) | `tools\check-a2.ps1`·`tools\a2`(게임 런타임과 분리, Assets 밖) 의 A2-1~33 검사별 구현·적용 단계 표와 HO-01~33 이관 추적. T1 전 실제 수집기(`tools\collectors`, 검증 전용)와 변경 전 기준선(HO-22~27)은 a2-checks.md §6. 정적 아키텍처 규칙은 `tools\a2\rules\architecture-rules.json`(어셈블리 허용 참조가 바뀌면 같이 고친다) |

**현재 구조에서 확인된 핵심(요약)**
- 의존 방향은 이미 올바르다: `Runtime`(`noEngineReferences`, UnityEngine 0건) ← `WorldSelect` ← `CombatView`/`Integrated` ← `Art` ← `Workshop`. 역참조·순환 없음. WorldSelect→Integrated/Art/Workshop 참조 0건. 전투 연결은 `ISlotDetailExtension`(WorldSelect 정의, Integrated 구현, 씬 직렬화 연결).
- 화면 좌표와 물리(정규) 좌표는 같은 `DetailSurface.WorldPosition` 산식에 **다른 높이 입력**을 넣은 다른 연산이다. **T2(2026-12-17, 1회차 자체 검증, 외부 검토 대기)부터** `DetailWorld.ToPosition` 은 화면 좌표(`DetailSurface.GridPosition`)만 돌려주고, 물리 좌표는 `ToCanonical` 을 직접 부른다. 충돌/화면 용도는 `BuildPurpose`(Screen/Collision) 인자로 공통 경로(`ChunkVoxels`·`AddColumn`·`AddBandColumn`·`AddMissingWalls`·`AddCausewayStone`·`BuildSetPiece`·`EmitVoxels`)에 전달한다. `_collisionMode` 필드는 없다. 예전 서술(플래그 하나가 두 계약을 겸함, 읽기 12곳·6파일)은 A1 문서의 현황 기록이다.
- **(T3, 2026-12-18 해소)** 예전 `SlotExplorer._covered` 하나가 맡던 충돌 준비·투시·관찰은 `CavePresence`(Runtime)의 `NeedsFullCollision`/`SeesThrough`/`InCaveSpace` 로 나뉘었고, 동굴 단면 객체는 활성 `DetailWorld.Cutaway` 하나만 가진다(`SlotExplorer._cutaway` 삭제). 지하 조명 결정은 `DetailWorld.UndergroundLit`, 보간은 `UndergroundBlend`(Runtime)가 맡는다. 면 전환 때 월드가 가진 값(Cave·Cutaway·UndergroundLit)은 그대로 두고, 탐험자가 들고 있던 만드는 중 굴 지도·진행 값만 버린다(`ResetCaveBuildForFaceChange`).
- 청크 서명은 가림 상태(cutaway 유무)를 입력에 포함한다(T0 실측: 전환마다 서명 144개 변경, 메시 내용 변경 0).

**목표 후보(요약, 외부 검토 대기)**: 새 asmdef·계층 없음. T1 화면 배치 산식을 `DetailSurface` 메서드로, T1 화면 산식은 `h + (HeightAt − reference)` 연산 순서 보존 + 충돌 수집기·기준선 선행, T2 `_collisionMode` **필드 제거**(용도를 호출 경로에서 명시; 범위 객체는 임시 수단일 뿐 완료 아님), T3 `_covered` 3분리·동굴 상태 한 곳 소유·판정 순수 로직 후보, T4 서명 입력 분리, T5 카메라 설정 1개.

## CUBE.Runtime (계산)
| 파일 | 하는 일 |
|---|---|
| `TerrainField` | 시드로 만든 큐브 원본 3D 지형(고체 여부, 지면 깊이, 동굴: `CaveNetwork` 가 판 항상 이어진 망 + 던전 방 `CaveRooms`). 상자 겉 `MinRelief`칸은 항상 빈 공간 |
| `TerrainField.Faces.cs`, `TerrainField.Zones.cs` | 군계 적용 지형. 큰 면 하나를 면 좌표의 노이즈로 한 풍경으로 만들고(슬롯 번호를 읽지 않음), 지표 구역도 같은 함수에서 읽는다 |
| `CubePlacement`, `SlotPose`, `Orientation`, `SlotCellMapper` | 작은 큐브(셀) 27개 배치(코드의 기존 "슬롯 번호" 0~26), 층 회전·복원, 월드 칸 ↔ 원본 칸 |
| `FaceSlots`, `FaceSlotPose`, `LayerMove`, `RunLayout` | **슬롯 = 노출 면 54개**(번호 0~53), 회전 뒤 위치·방향(`CubePlacement.GetFaceSlotPose`), 한 판의 군계 6종 배정 + 섞인 시작 배치(`RunLayout.ForSeed`) |
| `StartMarker` | 시작 위치 표시: 처음엔 없고 마우스가 올라온 슬롯의 바깥면에 할당(월드 칸+면). 구 `StartLight`(시드 고정)는 코드만 남아 있고 화면은 쓰지 않는다 |
| `GameRun` | 탐험 시작 뒤 시드 초기화 잠금 |
| `FaceFrame`, `FaceWalker`, `DetailSurface` | 한 바깥면을 바닥으로 보는 좌표계, 걷기 판정, 확대 화면 지형(열 단위 지연 캐시) |
| `BiomeKind`, `BiomeMap`, `WeatherKind`, `WeatherMap`, `RunPhase`, `CoreEntrancePlan`, `SignatureBuildingPlan`, `CaveRoomThemePlan` | 군계 배정(후보 9종 중 6종을 면 슬롯 54개에 배정, 슬롯 고유), 월드 고정 날씨 4종, 런 단계, 지하 코어 입구·시그니처 건물 9종·지하 던전 6종 테마 계획 |
| `GroundTone`, `DetailScatter.GroundToneAt` | 넓은 한 색 바닥(매끈한 얼음·깊은 물·깊은 눈·흘러내린 모래·현무암·모암·초원 풀밭·숲 바닥·균사 바닥)의 무늬. 색만 나누고 구역·기믹은 바꾸지 않는다 |
| `CoverPlace`, `TerrainField.Cover`, `DetailScatter.Cover` | 아홉 군계 식생이 읽는 지형 자리(물가·연못가·둑·턱 발치·물틈 가장자리·용암 곁·광맥·버섯 갓)와 자리별 배치. 이웃을 원본 지형에서 읽으므로 층을 돌려도 식생이 슬롯과 함께 움직인다. 모양은 뷰의 `DetailWorld.Cover` |
| `TerrainField.Ponds` | 초원·숲 면에 가끔 생기는 작은 얕은 연못(깊이 1~2, 얕은 물 규칙 그대로). 면 격자 칸마다 하나 이하로, 평평하고 수레길·면 경계에서 먼 곳에만 판다. 물높이는 둑의 가장 낮은 땅과 같아 넘치지 않는다 |
| `MeadowPlaces`, `MeadowBlend`, `MeadowPlace`, `MeadowCover`, `DetailScatter.Meadow` | 초원을 빈터·나무 그늘·턱 아래로 나누는 비중과 장소별 작은 식생. 나무 거리와 **보이는 지면 높이**(`DetailSurface.GroundElevationAt`)만 읽는다. 열 높이(`HeightAt`)는 화면의 턱 위치와 몇 칸 어긋나므로 쓰지 않는다 |
| `CavePresence`, `UndergroundBlend`, `CaveReadState`, `CameraFollowRate` | (개편 v2 T3~T5) 동굴 안 여부의 세 역할 분리, 지하 조명 보간 비율, 청크가 굴 속 복셀을 읽는지(서명과 메시 입력 공용), 카메라 따라잡기 속도 설정값 검증 |
| `Player/*` | 플레이어 동작 상태 계산 |
| `Combat/Weapon*`, `PlayerProjectile`, `EnemyStatus`, `PlayerStats`, `ItemEffectEngine`, `MinibossBrain`, `CoreBossEncounter`, `BossHazardShape` | 주무기 도감 54종, 투척·도탄·관통·회수, 적 상태이상, 스탯 4종·누적 아이템 효과 10종, 9군계 중간보스, 최종 코어 보스 9군계 판 합성('여섯잎 심장') |
| `Combat/WeaponRosterData`(생성), `WeaponRosterEntry`, `WeaponEvolution`, `WeaponStage`, `WeaponBookKind` | 주무기 개편 도감 54종의 이름·유형·계열·공격 문장·진화·각성(열쇠 3종). `WeaponRosterData.cs` 는 `tools/gen-weapon-roster.py` 가 도감 표에서 만든다(열쇠 이름이 아이템 도감과 다르면 멈춘다). 진화·각성 조건은 `WeaponEvolution.StageOf`. 처치 계열 시련(젖음·동결·화상·중독·날씨)은 `KillTrials` 가 맞기 직전 상태로 고른다(`KillTrialsTests`). 판정 수치(사거리·피해·효과 종류. 내구도는 폐기)는 `WeaponCatalog` 에 손으로 적는다 |
| `WeaponArts`(`.Melee`, `.Shots`, `.Stages`·`.StageShots` 진화·각성 공격, `.Grass` 초원 5종, `.Forest` 숲 5종, `.Snow` 설원 5종·동결, `.Ice` 빙판 5종, `.Volcano` 화산 5종, `.Lake` 호수 5종, `.Desert` 사막 5종, `.Crystal` 수정 지대 5종·광선, `.Mushroom` 버섯 숲 5종·환각·내리꽂기), `EnemyInfighting`(환각 적의 표적), `AttackCharge`(좌클릭 차징), `WeaponZone`, `WeaponZoneKind`, `WeaponTarget`, `IWeaponField` | **주무기 고유 공격의 규칙 전부**: 휘두름·투척물·남는 구역(꽂은 깃발·미끼·실·표식). 엔진 없이 돌고 `WeaponArtsTests`·`WeaponStageArtsTests`·`WeaponStageThrowTests`·`WeaponGrassArtsTests`·`WeaponForestArtsTests`·`WeaponSnowArtsTests`·`WeaponIceArtsTests`·`WeaponVolcanoArtsTests`·`WeaponLakeArtsTests`·`WeaponDesertArtsTests`·`WeaponCrystalArtsTests`·`WeaponMushroomArtsTests`·`AttackChargeTests` 가 검사한다. 적·땅 높이·피해는 `IWeaponField` 로만 주고받는다 |
| `FieldArts` | `WeaponArts` 와 `ItemArts` 의 공통 바탕: 남는 구역, 예약된 타격, 미끼, 범위 찾기, 벽까지 밀기 |
| `ItemArts`(`.Melee`, `.Shots`, `.Body`), `IItemField`, `TargetState` | **누적 아이템의 전투 반응**: 휘두름·적중·헛침·투척·처치·피격·회복·착지에 반응해 땅이나 적에게 하는 일. 새 아이템은 여기에 효과를, `ItemArtsTests` 에 상황 하나를, `ItemEffectCatalog`·`ThreeBiomeCatalogData` 에 조건과 설명을 적는다. 전투 본체와는 `CombatSession.Items.cs` 가 잇는다. 늘 켜져 있는 값(관통 수·이동 속도·보호막 겹)은 `ItemEffectEngine` 에 둔다 |
| `Loot/ThreeBiomeCatalogData`, `ItemRosterData`(생성), `ItemRosterEntry`, `ItemFamily`, `WeaponSpawnPlanner`, `ChestPlanner` | 개편 도감 280종(9군계 180 + 공용 100) 카탈로그: 이름·도감 번호·등급·계열·효과 문장. `ItemRosterData.cs` 는 `tools/gen-item-roster.py` 가 개편 도감 표에서 만든다(손으로 고치지 않는다). ID는 `grass-01`·`common-001`. 군계별 상자·주무기 배치 계획 |
| `Loot/ItemStatLine`, `ItemStat`, `ItemStatBonus` | 모든 아이템의 스탯 한 줄(첫 계열 → 스탯, 등급 → 비율, 합산). `ItemEffectEngine.StatLines` 로 노출 |
| `Loot/ItemGrade`, `ItemGradeCatalog`(누적 아이템 등급은 카탈로그 표), `WeaponGradeStatus`, `GradeOutlineMask` | 아이템·주무기 ID별 5등급(도감 표에서 옮김, 주무기는 번호 순서로 54종 모두), 등급선 1도트가 들어갈 칸 계산(바깥과 이어진 투명 칸만, 사방 1칸 여백) |
| `Loot/WeaponSpawnWeights` | 주무기 등급별 출현 가중치(PROVISIONAL) |
| `Relics/RelicCatalog`, `RelicEntry`, `RelicShotRules`, `RelicArts`, `RelicEffect`, `RelicEffectKind`, `IRelicField` | 공용 유물 12종(도감 v2 의 C 번호). `RelicShotRules` 는 무기 탄·크기를 바꾸는 유물, `RelicArts` 는 명중·처치·시간으로 터지는 유물(유성·달·천벌·칼자국·폭탄병·그림자). 유물 피해는 다시 유물을 부르지 않는다. 화면 쪽은 `CombatSession.Relics`·`ComboWeaponMotion.Echo`·`RelicFxView`·`RelicTestHud`(시험판) |
| `Resonance/CoreResonance`, `ResonanceKind`, `ResonanceCatalog`, `ResonanceArts`(+`.Biomes`), `ResonanceEffect`, `ResonanceEffectKind`, `IResonanceField`, `IdTimers` | 삼면 코어 공명(순수 9종·부분 9종·혼돈). `CoreResonance.Of` 가 끼운 파츠로 종류를 정하고 `ResonanceArts` 가 공격·적중·대시·처치·시간을 듣고 효과를 낸다. 공명 피해는 공명을 다시 부르지 않는다. 화면 쪽은 `CombatSession.Resonance`·`RelicFxView`(폴더 `Resonance`), 그림은 `production/art/resonance/bake.py` |
| `Inventory/CollectedItems`, `ItemStackLayout`, `ItemChainTerms`, `ItemChainGroups` | 모은 누적 아이템 목록, 옛 좌측 세로줄 배치(`ItemStackLayout`, 2026-12-12 하단 핫바로 바뀐 뒤 HUD 는 쓰지 않음), 도감 "효과 연계" 칸(작동하는 아이템만)(호버 설명의 "연계" 줄)과 이어지는 아이템을 묶는 규칙(`ItemChainGroups`, 2026-12-12 디렉터가 HUD 에서 묶지 않기로 해 지금은 테스트만 쓴다). 새 아이템이 작동하게 되면 `ItemChainTerms` 에도 연계를 적는다 |
| `Audio/FootstepSurface`, `FootstepMaterial`, `FootstepCadence`, `FootstepVariant`, `AmbienceMix`, `AmbienceBase` | 소리 고르기 계산(2026-12-15): 군계·지표 구역 → 발소리 재질 10종, 걸은 거리 → 발 디딤 순간, 변형 클립(직전 것 제외), 시간대·날씨·동굴 → 바탕 환경음과 층 음량. 대응표·음량은 PROVISIONAL. 재생은 `Integrated/ExplorationAudio` |

## CUBE.WorldSelect (화면)
`WorldSelectView`(MonoBehaviour)는 진행자이고 일은 아래 조각이 나눠 맡는다. 서로 직접 부르지 않고 `WorldSelectView` 를 통해 연결한다.
| 파일 | 맡은 일 |
|---|---|
| `WorldSelectView` | 단계 전환(`WorldSelectMode`), 선택 층·시드 관리, 키 입력 연결 |
| `CubeRig` | 슬롯 Transform 배치, 층 회전 애니메이션, 벌려 보기 |
| `CubeDragController` | 마우스 누르기·끌기·놓기 → 클릭/끌기 시작/끌기 끝 이벤트 |
| `WorldSelectCamera`, `CameraFollowSettings` | 큐브 맞춤, 줌인·줌아웃, 상세 지면 시점과 조명 전환. 추적 따라잡기 속도는 설정 에셋(`Assets/Settings/CameraFollowSettings.asset`, 시작 때 한 번 적용, 비우거나 범위 밖이면 기본 5) |
| `WorldSelectHud` | IMGUI 글자·시험 버튼·흰색 페이드 (`WorldSelectHudState` 로 값을 받음) |
| `StartLightView` | 월드 칸에 고정된 시작 빛 표시 |
| `SeamVeilView` | 슬롯 사이 틈에서 올라오는 빛기둥(슬롯의 자식) |
| `CloudShellView` | 큐브를 감싸는 이어진 구름, 시작 칸만 뚫림(월드 고정, 셰이더 `Resources/Clouds/CloudShell`) |
| `CubeTerrainRenderer`, `BiomePalette` | `TerrainField`·`BiomeMap` 을 작은 큐브별 메시로 그리되 칸마다 `TerrainField.BiomeAt`(그 칸의 노출 면 슬롯 군계)로 색칠 |
| `WeatherView` | 4종 날씨 연출(비·바람 폭풍·번개 폭풍) 및 노출·낙뢰 이벤트. 빗줄기와 군계별 떠다니는 입자는 `AmbientParticleField`(셰이더 `AmbientParticles`, 모양 `AmbientParticleLook`)로 그리고, 젖음·비 내림을 전역 `_GtWetness`·`_GtRainFall` 로 넘긴다 |
| `SlotExplorer`, `DetailWorld`, `MinimapView` | 확대 화면의 캐릭터 이동·카메라 중심, 3군계 복셀 메시·굴, 미니맵 군계색 및 `군계 · 날씨` 표기 |
| `SlotExplorer` 확대 공간(`DetailSpace`, `ViewRotation`) | 서 있는 면을 화면 +Y 로 돌리는 루트. 지형·캐릭터·물리는 그 아래 큐브 좌표, 공개 위치·방향은 화면 좌표. 충돌 루트는 회전을 상쇄한다. 면을 넘으면 회전이 바뀌고 카메라가 따라 돌린다(2026-12-14, `production/state.md` 100.) |
| `DetailWorld.MeadowPlaces` | 초원 장소 비중을 블록 꼭짓점(uv2)으로 셰이더 `VoxelDioramaGraytail` 에 넘기고 장소별 풀·돌을 세운다. 시안 v3 의 초원 군계 열에만 적용 |
| `DetailWorld.MeadowLedges` | 초원 턱 벽·디딤면에 잔디·흙·돌 구간(uv3, 계산은 Runtime `MeadowLedges`). 높이·충돌 불변 |
| `DetailWorld.PropGrain`, `PropSurfaceMaterial` | 단색 상자(지형 소품·기믹·건물·동굴·보스 큐브)를 `VoxelDioramaGraytail` 의 소품 모드(`_PlainProp`)로 그린다. 바닥과 같은 도트 잔무늬(전역 `_GtPropGrain`)·면별 명암·기본 큐브 모서리선. `Integrated` 뷰의 불투명 상자는 이 팩토리로 재질을 만든다 |
| `GroundRelief`, `GroundLitter`(Runtime/World) + `DetailWorld.Litter` | 탐험 화면 평지의 1블록 둔덕·움푹(읽는 높이 필터로 합성)과 블록 단위 작은 바닥 장식. 배치 규칙은 순수 계산(EditMode 테스트), 모양·색은 화면 쪽 |
| `GroundFeatures`(Runtime/World) + `DetailWorld.Features` | 화면 규모 지형물(돌출 암반·바위 능선·분지·도랑)의 자리·높이 오프셋. 64칸 셀마다 군계 가중치로 계획하고 건물 자리·물·미끄럼 구역·고르지 않은 바닥을 피해 받아들이며, 모든 칸이 1블록 경사로 이어지도록 만든다(BFS 테스트). 읽는 높이 필터가 오르내림 뒤에 더한다. `DetailWorld.PlacedFeatures()` 가 지도 표시용 목록을 준다 |
| `DetailWorld.Map`, `ExplorationMap` | 큰 지도(M)용 지형 그림(군계 색 + 물·용암·눈 + 높이 음영, 256² 화소, 면마다 한 번 생성)과 가 본 칸 안의 지형물 표시. 표시 전용 |
| `DetailWorld.GroundLook`, `ContactShadow` | 바닥 색 얼룩(셰이더 `_Macro*`, 군계별 색)과 상자 밑 접지 그림자 판. 비에 젖은 바닥은 `WeatherView` 가 전역 `_GtWetness` 로 넘긴다 |
| `MeadowBillboardField`(돌풍), 03.Art `LanternMoths`·`MeadowV3Rig`(그늘 조명 `_GtShadeLift`) | 시안 v3 환경 연출: 풀 무리 돌풍 흔들림, 켜진 랜턴 날벌레, 그늘 가독성 조명. 날씨 효과(`WeatherView`)와 별개 |
| `DetailWorld.Landmarks` | 대표 환경 모델: 초원 나무 밑동·뿌리·수관 덩어리(시안 v3 나무 경로, `TreeFadeGroup` 그대로), 화산 현무암 기둥(`ObsidianPillar`). 충돌은 기존 줄기 상자 |
| `DetailWorld.FineVoxels` | 잘게 쪼갠 복셀(§86): 블록 나무·군계 대형 오브젝트의 2블록 복셀을 1블록 여덟 칸으로 나누고 겉을 다듬는다(잎·버섯 갓은 듬성듬성 깎고 내밀기, 단단한 것은 모서리만). `VoxelCrowns` 토글을 같이 쓴다 |
| `DetailWorld.VoxelCrown` | 3D 수관(§86): 새 모양 나무의 수관을 잎 빌보드 대신 블록 격자 복셀 잎 덩어리로(드러난 면만). `DetailLookProfile.VoxelCrowns` 로 켜고 끈다. 나무 반투명(`TreeFadeGroup`)·그림자 그대로 |
| `TreeFadeGroup`, `TreeFadeMaterials`, `MeadowBillboardField` | 모든 군계의 나무·대형 오브젝트 한 그루(전용 메시, 초원·숲은 잎 빌보드 포함)를 플레이어를 가릴 때 통째로 반투명화(깊이 선기록 + 알파 블렌딩 복제). 03.Art 의 `HeroDepthOcclusion` 이 플레이어 위치를 탐험 화면의 `BillboardFocus`(`SlotExplorer.BillboardFocus`, 정적 전역 아님)로 넘기고, 같은 클래스가 플레이어 스프라이트를 메인 패스(깊이 기록, 알파 0 표식)로 그리게 하며 지형 셰이더의 원형 Bayer 컷아웃 전역 값(`_GtOcc*`)을 넣는다. 원형 컷아웃은 동굴 안(`SlotExplorer.InCave`)과 아레나에서만 쓰고, 지상에서는 플레이어 복제 스프라이트(`GraytailHeroXRay` 셰이더, `_GtHeroXRay`)가 가려진 부분만 반투명하게 덧그린다 |

### 복셀 월드와 군계 연출 (2026-12-21 정리)

**지형 메시는 복셀 월드가 기본이다.** 월드 칸 고체 판정을 16칸 구획으로 읽어 노출면만 메시로 만들고 플레이어 둘레를 스트리밍한다. 기존 열 단위 메시는 렌더러만 끄고, 복셀 구획이 덮는 곳은 충돌도 복셀 메시가 대신한다.
| 파일 | 하는 일 |
|---|---|
| `VoxelWorldController` | 플레이 시작 때 스스로 생겨 전체 월드 프리셋을 적용한다. 에디터·개발 빌드에서 F4 로 비교 프리셋을 순환한다 |
| `VoxelWorldSettings`, `VoxelWorldNotes` | 켜짐 상태·적용 영역·스트리밍 초점(정적), 개발용 진단 메모 |
| `DetailWorld.VoxelWorld` | 상태 필드, 프레임 갱신, 설정 적용과 초기화 |
| `DetailWorld.VoxelStream` | 구획 창·생성 대기열·고체 판정 캐시·단면 갱신 |
| `DetailWorld.VoxelMesh` | 화면 메시: 면 추출, 병합 키, 군계·지표에 따른 면 색 |
| `DetailWorld.VoxelCollision` | 충돌 메시와 걷기 좌표계 판정 |

**군계별 화면 연출을 더하는 자리**
| 연출 | 고치는 곳 |
|---|---|
| 바닥 소품 | `DetailWorld.<군계>Floor.cs` 에 확률표(`FloorLayer`)와 모양, `DetailWorld.BiomeFloor.cs` 의 분기에 한 줄. 자리 검사·굴림은 `BiomeFloor` 가 맡는다(숲만 자체 굴림). `Salt` 는 군계마다 달라야 한다 |
| 바닥 색 지대(셰이더) | `GraytailAtmosphereDriver._grounds` 에 한 줄 + `GraytailAtmosphere.hlsl` 값 선언 + `GraytailBiomeGround.hlsl` 에 함수를 더하고 `GtApplyBiomeGround` 에 한 줄. 구역 바닥 재질은 소품 모드(`plain`)라 `!plain` 조건이 있으면 그려지지 않는다 |
| 먼 원경 실루엣 | `DistantBackdropView._silhouettes` 에 한 줄 + `DistantBackdrop.shader` 모양 |
| 조명·색 보정·입자 | `GraytailBiomeLook`, `GraytailBiomeGrade`, `AmbientParticleLook` |

## 전투 (CUBE.Combat 계산 + CUBE.CombatView 화면)
| 위치 | 하는 일 |
|---|---|
| `Assets/Game/Runtime/Combat/EnemyBrain` | 일반 적 공통 사이클(배회→접근/후퇴→예고→공격→회복), 방향 고정, 피격·사망, 공격당 대상별 1회 타격 |
| `IEnemyMovement`, `IEnemyAttack`, `EnemyStats` | 몬스터별로 바꿔 끼우는 접근 움직임 / 공격 궤적·범위 / 수치. 슬라임은 `HopMovement`, `LeapAttack`, 씨앗꽃은 `GlideMovement`, `SeedShot` |
| `EnemyCatalog`, `EnemyKind`, `EnemyRole`, `EnemyMoveStyle`, `RootedMovement` | **일반 적 36종 명단**(9군계 × 떼·돌격·사수·중장, `docs/design/적-도감-개편.md`). 종마다 수치·이동·공격을 만들어 준다. 새 적이나 수치 변경은 여기서 하고 `EnemyCatalogTests` 가 역할별 관계(떼가 가장 약하고 빠름, 중장이 가장 단단함 등)를 지킨다 |
| `EnemyPackPlan`, `EnemyPackMember`, `EnemySeparation` | 슬롯 하나의 순찰 조우 구성(떼 6~12 + 돌격·사수 한둘 + 가끔 중장)과, 겹친 적을 서로 밀어내는 계산. 화면 쪽은 `BiomeEnemyField.PlanPatrol`(지형에 올림)과 `CombatSession.Crowd`(매 프레임 밀어냄) |
| `IVolleyAttack`, `VolleyShot`, `VolleyToken` | 한 번에 여러 발(연발·부채꼴·사방). `EnemyBrain.TryTakeShot` 을 false 가 나올 때까지 불러 비운다. 한 번의 연발은 대상을 한 번만 다치게 한다 |
| `EnemyMutation`, `EnemyMutationSet`, `EnemyMutationPlan`, `EnemyMutations` | 변이: 안정도로 굴리고(`Roll`), 수치에 덧씌운다(`Apply`). 새 변이는 효과를 만든 뒤 `EnemyMutationPlan` 의 `Working` 에 넣어야 나온다 |
| `MinibossRewardPlan`, `MinibossReward`, `MinibossRewardKind` (`Runtime/Loot`) | 중간보스 보상: 그 군계 전용 주무기 또는 누적 아이템을 반반으로, 영웅 이상에서 하나. 후보 목록과 등급 조회는 호출하는 쪽(`IntegratedCombatController.GrantMinibossReward`)이 넘긴다 |
| `IProjectileAttack`, `Projectile` | 발사체 공격. 한 번 나간 발사체는 쏜 적의 상태와 무관하게 날아간다 |
| `Assets/02.Scripts/Combat/EnemyActor`, `EnemyAppearance` | 장면 연결과 외형의 공통 부모. `SlimeActor`, `FlowerActor` |
| `SpriteSheetAppearance`, `ScreenFacing`, `GroundSorting` | 2D 도트 외형 공용(4방향 + 예고 바닥 화살표), 화면 방향 계산, 스프라이트 앞뒤 정렬. 슬라임만 `SwitchableAppearance` 로 3D 복셀 외형(`SlimeAppearance`)과 V 키 비교 |
| `ProjectileView` | 날아가는 발사체 표시 |
| `GradePalette`, `GradeOutlineSprites` | 등급 → 색(한 곳), 등급선을 입힌 표시 스프라이트 캐시(원본 프레임·등급·색마다 한 번 생성, 캐시가 소유). `WeaponPickup.Place`·`ChestActor.BeginOpen` 이 쓴다 |
| `Weapon`, `WeaponSlot` (Runtime) · `PlayerWeaponView`, `WeaponPickup` | 주무기 수치와 줍기 규칙 · 손에 쥔 모습과 바닥의 무기(화면을 보고 서며, 놓는 쪽이 오브젝트 위쪽을 땅 법선에 맞춘다. `SpriteFootprint` 로 발밑을 잰다) |
| `WeaponHoldCatalog`(`WeaponHold`, `WeaponHoldStyle`), `RotatedWeaponSprites`, `WeaponStageArt`, `WeaponZoneView`, `PlayerProjectileView`, `PixelShapes` | 무기마다 쥐는 자리·자세, 15° 단위로 돌려 구운 원화, 진화(파란 테두리)·각성(금 테두리·반짝이) 원화 덧칠, 고유 공격 구역과 날아가는 무기의 화면 표시(판정 없음), 코드로 만든 도트 도형 |
| `HeartHud`, `ItemStackHud`, `EquipSlotHud`, `HudTooltip` | 전투 HUD. 하단 핫바식: 주무기(테두리 없음)를 왼쪽 아래에, 누적 아이템을 그 오른쪽에 가로로 붙이고 넘치면 위로 쌓는다. 아이콘만 그리고, 이름·설명·스탯은 마우스를 올렸을 때 `HudTooltip` 이 커서 옆에 띄운다(`CombatSession.DrawStatus` 끝에서 한 번 그린다) |
| `CombatArena` | 시험 장면 진행자(플레이어 타격 → 발사체 → 적 진행·타격, 발사체 목록 관리). `CUBE.CombatView`, `PlayerController`(`CUBE.PlayerView`) 재사용 |

### 공용 전투 본체와 전투 작업장 (2026-12-11)
| 위치 | 하는 일 |
|---|---|
| `Integrated/CombatSession`(`.Arts`, `.Hud`, `.Log`) | **탐험과 작업장이 같이 쓰는 전투 본체**: 무기·투척·누적 아이템 효과·적 진행과 타격·피격·줍기·상자·전투 HUD·이벤트(`Logged`). 무기·아이템·적 동작을 고칠 때는 여기를 고친다 |
| `Integrated/ICombatSurroundings` | 장소가 더하는 대상(중간보스·코어 심장)과 엄폐물. 탐험의 `IntegratedCombatController` 만 구현한다 |
| `Integrated/ExplorationAudio` | 탐험 화면 소리: 바탕·군계 환경음 두 층(층마다 소스 두 개로 교차 페이드), 발소리·점프·착지음. `IntegratedCombatController.TickExplorationMode` 가 매 프레임 부른다. 클립은 `Assets/04.Audio/Resources/Audio/`(목록 `production/audio-manifest.md`). 장면에 `AudioListener` 가 없으면 카메라에 단다 |
| `Workshop/CombatWorkshop` | 평지 작업장 진행자. 시작 조건·소환·재시작만 다루고 전투 규칙은 갖지 않는다 |
| `Workshop/WorkshopPanel`, `WorkshopMarker`, `CatalogIdAttribute` | 접이식 패널(IMGUI) · Scene 뷰 지점 · Inspector 카탈로그 선택 |
| `03.Art/Runtime/GraytailAtmosphereDriver`, WorldSelect `GraytailBiomeGrade` | 탐험 화면(시안 v3)의 거리 안개 전역 값(`_GtFog*`, `GraytailAtmosphere.hlsl`)과 화면 후처리의 군계별 색 보정. `DioramaPreviewController` 가 매 프레임 넣고, F5 로 후처리를 켜고 끈다 |
| `03.Art/Runtime/TimeOfDayLook` | 하루 시각(탐험 `DayClock`)별 해 색·세기·높이, 하늘·안개 색, 노출·채도, 국소 광원 배율. `DioramaPreviewController` 가 군계 룩에 곱한다. 켜진 모닥불은 `GraytailMoodLights.AddLight` 로 국소 광원이 된다(2026-12-14) |
| `03.Art/Runtime/GraytailMoodLights` | 무드 조명(F12, Graytail 비교 시안): 플레이어 둘레 발광 구역(용암 홈·수정 광맥·균사 바닥·숲 공터)을 격자 칸으로 묶어 국소 광원을 고르고, 머리 위 약한 빛을 더한다. `MeadowV3Rig` 가 랜턴 뒤 칸에 넣어 `_GtLightPos12`/`_GtLightCol12`(12칸)로 넘긴다. 전역 `_GtMood` 는 `GraytailAtmosphereDriver` 가 넣는다 |
| `03.Art/Runtime/GraytailLightShadows` | 무드 조명 광원 그림자(§86): 주인공 광원을 뺀 가까운 무드 광원 4개 자리에 그림자만 맡는 URP 점광원을 둔다. 셰이더(`GtLightShadow`)가 위치가 같은 URP 광원의 그림자 감쇠를 가상 광원 빛에 곱한다. `UniversalRP.asset` 추가 광원 그림자 켬 |
| `03.Art/Runtime/FlatArenaLook` | 평지를 시안 v3 재질·햇빛·후처리로 표시. 픽셀 패스는 탐험 화면과 같은 `GraytailPixelPass` 를 쓴다(대상 카메라 지정) |
| `ItemEffectCatalog`, `WeaponEffectSupport` (Runtime) | 효과 작동 상태(작동/연결 미확인/효과 미구현)와 발동 조건. 아이템 쪽은 엔진과 어긋나면 `ItemEffectCatalogTests` 가 실패한다 |
| `WorldSelect/IDetailCameraTarget` | 확대 화면 카메라가 따라가는 대상(탐험 지형·작업장 평지가 같은 카메라를 쓴다) |

작업장 씬은 `Assets/01.Scenes/CombatWorkshop.unity`, 메뉴 `CUBE/Open Combat Workshop`.

작업장의 벽·기둥·턱: 씬 `Blocks` 아래 상자 → `Combat/ArenaBlocks`(순수 로직, 0.5 칸 높이 지도·미끄러짐·탄 차단) → `03.Art/Runtime/ArenaBlockMesh`(탐험 지형 셰이더용 메시).
적이 걷다가 벽에 멈추는 것은 `ICombatSurroundings.StopAtWalls` 로 묻는다(탐험은 아직 막지 않는다). 근접·몸 공격이 벽에 막히는지는 `FieldArts.IsWalledOff` 하나로 정하며 탐험과 작업장이 같다.

새 일반 적 = `EnemyCatalog` 에 한 줄 + `Resources/Enemies/<slug>.png` 도트 시트(한 줄 6칸, 칸 크기 = 시트 높이라 큰 적은 칸을 키운다. `BiomeEnemyAppearance`). 이동·공격 구현은 새 방식이 필요할 때만 더한다. 새로운 종류의 행동(후퇴·발사체처럼)이 필요할 때만 `EnemyBrain` 을 테스트 먼저 넓히고, 안 쓰는 적은 영향이 없게 한다(`RetreatDistance` 0).

### 낮과 밤·성장·시너지 (2026-12-14, PRD 2026-12-14 추가분)
| 위치 | 하는 일 |
|---|---|
| `Runtime/World/DayClock`, `DayPeriod`, `Darkness`, `PlaceCover` | 하루 순환 시계(시각 0 = 아침, 쉬면 다음 날 아침)와 장소별 밝기·어둠 판정(지상·듬성한/울창한 수관·동굴) |
| `Runtime/World/MixingDegree`, `Combat/MixingDifficulty`, `CombatStatScale`, `EnemyTier` | 최종 배치의 군계 혼합도(0~1)와 대상군(일반·중간보스·코어)별 체력·공격력 배율. 보스는 생성자에 배율을 받는다 |
| `Runtime/Combat/NaturalSpawner`, `SpawnCandidate`, `SpawnVerdict`, `Campfire`, `EnemyBrain.RunToward` | 자연 생성 판정(간격·거리·상한·어둠·안전 구역), 모닥불(연속 체류 점화·생성 차단·경계 밀어내기·도주 목표·휴식), 점화 때 달아나기 |
| `Runtime/Combat/KillReward`, `ExperiencePurse`, `WeaponMastery`, `WeaponMasteryBook`, `MasteryBonus`, `WeaponEnhancements`, `WeaponPart` | 처치 경험치·주무기 숙련(단계·접두어·보너스, 진화하면 처음부터), 경험치로 붙이는 강화 파츠 |
| `Runtime/Inventory/SynergyChains`, `Synergy`, `Combat/WeaponSynergyTerms` | 시너지 HUD 근거: 장비가 일으킨 효과에 다른 아이템이 반응하는 조합(`ItemChainTerms` 의 낱말) |
| `Integrated/ExplorationNightField` | 탐험 화면 쪽: 시계 진행, 지형에서 생성 후보 읽기, 모닥불·강화 시설 배치와 표시, 밤 어둠 덮개 |
| `Integrated/SignatureBuildingView.Models` | 시그니처 건물 9종 복셀 모형(기초·벽·지붕·창·소품). 재질은 색마다 한 번만 만든다 |
| `Integrated/CombatSession.Growth`, `CombatView/ItemActivityHud` | 처치 보상·숙련·강화를 전투 본체에 잇고, 왼쪽 세로 발동 아이템 칸을 그린다(`Runtime/Inventory/ItemActivity` 가 발동 시각·밝기, `CombatSession.LogItem` 이 기록). `SynergyHud`·`SynergyChains` 는 더 이상 HUD 에 쓰이지 않는다(2026-12-16) |
- 이 기능들의 좌표는 기존 전투와 같이 월드 x·z 를 지면으로 본다. 확대 화면은 `SlotExplorer` 의 확대 공간 루트가 서 있는 면을 +Y 로 돌려 모든 면에서 이 가정이 맞는다(`production/state.md` 100.).

## 슬롯 용어 (2026-12-11)
- **슬롯(확정 기획)** = 작은 큐브의 노출 면, 54개: `FaceSlots` / `faceSlotId`. 군계는 여기에 붙는다(`BiomeMap.OfFaceSlot`).
- **작은 큐브(셀)** 27개: `CubePlacement` / `SlotPose` / 코드의 `slotId`(0~26). 지형 원본 분할·지형 성격·상자/무기 개수 계획이 이 단위를 쓴다. 이름만 같다고 일괄 치환하지 않는다.
- 지형·색칠·탐험 화면은 `TerrainField.BiomeAt(원본 칸)` 으로 슬롯 군계를 읽고, 현재 서 있는 슬롯은 `SlotExplorer.StandingFaceSlotId`.

### 부유 무기 동작 (2026-12-21)

| 위치 | 책임 |
|---|---|
| `Integrated/IWeaponMotion`, `IWeaponMotionHost`, `CombatSession.WeaponMotion` | 무기의 동작 방식 하나와 본체 사이의 창구. 방식이 다른 무기(활·마법)는 `IWeaponMotion` 구현을 더한다 |
| `Integrated/ComboWeaponMotion`(`.Hits` 판정, `.Feel` 손맛), `WeaponMotionAudio` | 근접 콤보 방식: 입력·판정 시점·파고들기·밀어내기·카메라/코어 반응·효과음 |
| `CombatView/FloatingWeaponView`(그리기), `WeaponFloat`(대기·복귀·장착 자리), `WeaponAuraView`, `WeaponPower`, `WeaponMotionData` | `Resources/Weapons/<키>/atlas`·`motion` 을 읽어 그린다. 무기별 값은 생성기의 `weapon.py` 가 `motion.json` 에 넣는다 |
| `Runtime/Combat/SwingRules`·`WeaponFollowMath` | 끊을 수 있는 프레임, 따라오기 스프링·복귀 곡선(화면 없이 테스트) |
| `Runtime/Combat/MeleeReach`, `EasedPush` | 띠 판정·파고들기 거리·밀어내기 감속 계산 |

## 새 기능을 둘 곳
- 규칙·수치로 옳고 그름이 정해지는 것 → `CUBE.Runtime` (테스트 먼저).
- 화면·입력·연출 → `CUBE.WorldSelect` 의 해당 조각. `WorldSelectView` 에 직접 쌓지 않는다(줄 수가 늘면 조각을 새로 만든다).
- 임시 수치는 사용하는 파일 맨 위에 `PROVISIONAL(확정 아님)` 로 둔다.
