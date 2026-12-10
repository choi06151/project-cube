# Project CUBE — 3군계 전체 플레이 루프 프로토타입 상세 설계서

작성일: 2026-12-10  
작성 목적: **Neon(설계) → Carbon(Step 1~5 일괄 구현)** 인계용 구현 명세서.  
기준 문서: `AGENTS.md`, `docs/PRD-prototype.md`, `docs/architecture.md`, `docs/design/주무기-도감.md`, `docs/design/탐험-전투-HUD.md`, `docs/design/상자-획득-규칙.md`, `docs/design/날씨-군계-상호작용.md`, `docs/design/군계별-적-도감.md`, `docs/design/군계별-중간보스-도감.md`, `docs/design/최종-코어보스-도감.md`, `docs/design/누적-아이템-도감.md`, `docs/design/공용-누적-아이템-도감.md`, `docs/design/효과-연계-용어집.md`.

---

## 0. 범위·원칙·구현 가드레일

### 0.1 목표 범위 (디렉터 확정 2026-12-10)
- **대상 군계 3종**: `초원(Grass)`, `숲(Forest)`, `설원(Snow)` (코어 슬롯은 별도).
- **목표 경험**: 한 판을 처음부터 끝까지 끊김 없이 플레이할 수 있는 **전체 뼈대 프로토타입**.
  1. 새 시드 생성 → 큐브 월드 뷰(3군계 색 구분 + 시작 위치 빛 + 월드 고정 날씨)
  2. X/Y/Z 층 회전(90° 스냅)으로 시작 군계·날씨 조합·단면 노출·코어 인접 6면 군계 배치
  3. **배치 확정** → 시작 위치 슬롯으로 확대 진입(시드 초기화 잠금)
  4. 지상·지하 탐험(둥근 모서리 넘기, 낙하 피해, 3군계 색/날씨 큐브 연출, 미니맵 아래 `군계 · 날씨`)
  5. 전투·장비·성장(3군계 적 9종 자동 배치, **주무기 도감 15종** + 맨손, 보물상자 3군계 60종+공용 100종, 누적 아이템 효과 발동, 피격 시 몹 머리 위 HP 바)
  6. 선택 전투: **3군계 중간보스 각 1종** (처치 시 해당 군계 아이템 보상)
  7. 최종전: 코어 인접 슬롯 지하의 숨은 **코어 입구** 발견 및 `F` 상호작용 → **최종 코어 보스('여섯잎 심장')** 인접 6면 군계 조합 보스전 + 상단 중앙 HP 바
  8. 승리/패배 결과 화면 → **새 게임**으로 새 시드 큐브 뷰 복귀.
- **비주얼 원칙 (프로토타입)**: 아트가 준비되지 않은 요소(군계 지형 색, 날씨 비/바람/번개, 무기 일부, 투사체, 중간보스, 코어 입구, 코어 보스 및 예고)는 **단순 큐브(PrimitiveType.Cube)와 색 구분**으로 구현한다. 기존에 존재하는 스프라이트(플레이어, 3군계 적 9종, 나뭇가지, 상자, 하트, 아이템 아이콘)는 그대로 활용한다.

### 0.2 아키텍처·규칙 가드레일
- **어셈블리 경계 엄수 (`docs/architecture.md`)**:
  - `CUBE.Runtime` (`Assets/Game/Runtime/`): **UnityEngine 참조 금지**. 순수 C# 규칙·상태·계산만 둔다.
  - `CUBE.Shared` (`Assets/02.Scripts/Shared/`): 공용 작은 유틸.
  - `CUBE.WorldSelect` (`Assets/02.Scripts/WorldSelect/`): `CUBE.Runtime`, `CUBE.Shared`, `Unity.InputSystem`만 참조.
  - `Assembly-CSharp` (`Assets/02.Scripts/Combat/`, `Assets/02.Scripts/Integrated/` 등): `IntegratedCombatController` 및 전투/보스/픽업/HUD 연결.
- **활성 단일 경로**: `Assets/01.Scenes/IntegratedCombatScene.unity`의 `WorldSelectView` + `IntegratedCombatController` 한 줄기만 확장한다. 미사용 레거시(`IntegratedWorldView.cs`, `DetailCombat.cs`, `DioramaTestView.cs`)는 삭제하거나 수정하지 않는다.
- **TDD 규칙 (`AGENTS.md` §3.0)**: `CUBE.Runtime`의 모든 신규/수정 계산 로직은 **실패 테스트 먼저 작성 → `verify-logic.ps1 -Label <step>-red` 증거 보존 → 구현 → `verify-logic.ps1 -Label <step>-green` PASS** 순서를 밟는다.
- **임시값 표기 (`AGENTS.md` §6)**: 확정 PRD에 없는 모든 수치·색·확률·시간은 코드 상단에 `// PROVISIONAL(확정 아님)` 주석을 달고 `production/state.md`에 기록한다.
- **C# 컨벤션 (`AGENTS.md` §3.1)**: 파일당 최상위 타입 1개, 파일명 = 타입명, 4칸 공백, Allman 중괄호, 접근 제한자 명시, `_camelCase` private 필드, 공개 API XML `///` 주석, `Update` 내 불필요 할당/`Find*`/LINQ 금지.
- **최종 검증**: Step 5 완료 후 `tools\check-view-compile.ps1`, `tools\verify-logic.ps1`, `tools\verify.ps1 -Batch` 모두 종료 코드 0 확인. (Unity 에디터/MCP 미연결 항목은 `AGENTS.md` §5 6항에 따라 "미검증 + 원인 + 재검증 방법"으로 정직하게 보고한다.)

---

## 1. 전체 모듈 의존도 및 데이터 흐름

```text
[CUBE.Runtime — 엔진 무관, 100% EditMode/dotnet 테스트 가능]
 ├─ World/
 │   ├─ DetailSurface.cs            (수정: 열 단위 지연 캐시로 EnterSlot 8~10초 병목 제거)
 │   ├─ BiomeKind.cs                (신규: Grass, Forest, Snow)
 │   ├─ BiomeMap.cs                 (신규: 시드 기반 26슬롯 3군계 배정 + 6면 이웃 조회)
 │   ├─ WeatherKind.cs              (신규: Clear, Rain, WindStorm, LightningStorm)
 │   ├─ WeatherMap.cs               (신규: 시드 기반 27 월드 셀 고정 날씨 배정)
 │   ├─ RunPhase.cs                 (신규: Arranging, Exploring, CoreBoss, Victory, Defeat)
 │   ├─ GameRun.cs                  (수정: RunPhase 전이, ConfirmPlacement, EnterCoreBoss, EndRun)
 │   └─ CoreEntrancePlan.cs         (신규: 코어 인접 슬롯 지하의 숨은 코어 입구 1~2곳 계획)
 ├─ Combat/
 │   ├─ PlayerStats.cs              (신규: 기본 스탯 4종 + 아이템/상태 수정치 합산)
 │   ├─ WeaponAttackKind.cs         (신규: Melee, Throw)
 │   ├─ WeaponConsumeKind.cs        (신규: None, HitWear, SingleThrow, Returnable)
 │   ├─ WeaponEffectKind.cs         (신규: None, Knockback, Stagger, WetSplash, Ricochet, Slow, Pull, RicochetShards, DelayedOuterArc, SidePush)
 │   ├─ Weapon.cs                   (수정: 도감 메타·공격/소모/효과 속성 추가, 기존 BareHands/Branch 호환 유지)
 │   ├─ WeaponCatalog.cs            (신규: 주무기 도감 공용 9 + 초원 2 + 숲 2 + 설원 2 = 15종 + 맨손)
 │   ├─ WeaponSlot.cs               (수정: SingleThrow 즉시 소모, Returnable 비행 잠금/교체 보호, 잔여 내구도)
 │   ├─ PlayerProjectile.cs         (신규: 투척 무기 궤적·도탄·관통·회수·파편·젖음·둔화 판정)
 │   ├─ EnemyStatus.cs              (신규: Slow, Stagger, Root, Wet 상태 타이머 및 배율)
 │   ├─ EnemyBrain.cs               (수정: EnemyStatus 연동 — 둔화·비틀거림·고정·끌림·젖음 지원)
 │   ├─ Health.cs                   (수정: TryHeal(int) 및 보호막/최대 체력 증가 지원)
 │   ├─ ItemEffectEvent.cs          (신규: 효과 연계 용어집 기반 이벤트/컨텍스트 구조체)
 │   ├─ ItemEffectEngine.cs         (신규: CollectedItems 기반 대표 누적 아이템 10종 실제 발동)
 │   ├─ MinibossKind.cs             (신규: ScarecrowKing, LoomSpider, FrostWhale)
 │   ├─ MinibossBrain.cs            (신규: 3군계 중간보스 3패턴 예고→발동→회수 상태기)
 │   └─ CoreBossEncounter.cs        (신규: 여섯잎 심장 — 코어 인접 6면 군계 읽기, 단독→쌍 응답 순환, 반격 창)
 ├─ Loot/
 │   ├─ ChestSpot.cs                (수정: SlotId / BiomeId 보관 오버로드 추가, 기존 생성자 호환)
 │   ├─ ChestPlanner.cs             (수정: BiomeMap 선택 인자 오버로드로 상자 군계 기록)
 │   ├─ ThreeBiomeCatalogData.cs    (신규: 초원 20 + 숲 20 + 설원 20 + 공용 100 = 160종 카탈로그)
 │   └─ WeaponSpawnPlanner.cs       (신규: 슬롯별 월드 주무기 배치 계획 — 공용 9 + 해당 군계 2)
 └─ Inventory/
     └─ CollectedItems.cs           (기존 유지; 변경 시 Changed 이벤트만 선택 추가)

▼ 참조 방향 (단방향)

[CUBE.WorldSelect — 큐브 월드 뷰 · 탐험 지형 · 날씨 · 미니맵 · 런 진행자]
 ├─ BiomePalette.cs                 (신규: 3군계 색 팔레트 테이블 — 큐브 뷰/확대 뷰/미니맵 공용)
 ├─ CubeTerrainRenderer.cs          (수정: BiomeMap 기반 슬롯별 3군계 색 적용)
 ├─ DetailWorld.cs                  (수정: 열의 원본 슬롯 군계에 따른 3군계 지면/장식 색 적용)
 ├─ SlotExplorer.cs                 (수정: BiomeMap/WeatherMap 조회 프로퍼티, CurrentBiome/CurrentWeather, SurfaceExposed 판정)
 ├─ WeatherView.cs                  (신규: 큐브 기반 비·바람·번개 연출 + 낙뢰 경고/방전 이벤트 + 젖음 노출 판정)
 ├─ MinimapView.cs                  (수정: 슬롯 군계색 틴트 + 미니맵 바로 아래 "군계 · 날씨" 문구 표시)
 ├─ WorldSelectHud.cs               (수정: "배치 확정 / 탐험 시작" 버튼, RunPhase별 HUD 분기)
 └─ WorldSelectView.cs              (수정: BiomeMap·WeatherMap·CoreEntrancePlan 소유, ConfirmPlacement → 시작 빛 슬롯 진입, NewGame 전체 초기화, ISlotDetailExtension 확장)

▼ 참조 방향 (단방향)

[Assembly-CSharp — Assets/02.Scripts/Combat & Integrated]
 ├─ Combat/
 │   ├─ PlayerProjectileView.cs     (신규: 투척 무기·파편·부메랑 줄돌 큐브 표현)
 │   ├─ OverheadHealthBarHud.cs     (신규: 일반 적·중간보스 피격 후 3초간 머리 위 HP 바)
 │   ├─ BossHud.cs                  (신규: 상단 중앙 고정 코어 보스 HP 바 + 6면 군계 배지)
 │   ├─ RunResultHud.cs             (신규: 클리어/사망 결과 오버레이 + 새 게임 버튼)
 │   ├─ WeaponPickup.cs             (수정: 임의 Weapon 수용 + 스프라이트 없는 무기용 큐브 비주얼/이름표 + 잔여 내구도)
 │   └─ EquipSlotHud.cs             (수정: 스프라이트 없는 무기용 큐브 색 아이콘 + 무기 이름/내구도 규칙 준수)
 └─ Integrated/
     ├─ BiomeEnemyField.cs          (신규: 활성 면 슬롯 군계별 적 9종 자동 스폰/정리, 체력·피격 바 연동)
     ├─ WorldPickupField.cs         (신규: 시드 기반 주무기 15종 스폰 + 무기 교체 드롭 관리)
     ├─ MinibossEncounterView.cs    (신규: 군계당 1곳 선택 중간보스 제단 큐브 + 보스 큐브 + 패턴 예고 큐브 + 보상 지급)
     ├─ CoreBossArenaView.cs        (신규: 지하 코어 입구 큐브 게이트 + 전용 사각 큐브 보스방 + 여섯잎 심장 6판/패턴 예고 큐브)
     ├─ ChestField.cs               (수정: 상자 열기 시 상자 소속 군계 ID를 ChestOpener에 전달 + 군계별 상자 시트/색 틴트)
     ├─ DetailPlayer.cs             (수정: PlayerStats 이동속도·공격속도 반영, 젖음/보호막 큐브 인디케이터 표시)
     └─ IntegratedCombatController.cs (리팩토링: 얇은 조합 진행자로 정리 — 위 매니저들과 ItemEffectEngine, WeatherView, GameRun 연동)
```

---

## 2. 단계별 상세 설계 (Step 1 ~ Step 5)

---

### Step 1 — 선행 정비 (`DetailSurface` 최적화) & 3군계 지형/날씨 기반

#### 1.1 `DetailSurface` 진입 프리징 제거 (최소 최적화, 100% 동일 결과)
- **파일**: `Assets/Game/Runtime/World/DetailSurface.cs`
- **현재 문제**: 생성자(49~79행)가 `396×396` 전체 `_heights`와 `792×792` 전체 `_fineHeights`를 동기 전수 계산하여 `EnterSlot`이 8~10초 정지함.
- **해결 설계**:
  - `_heights = new int[_coarseWidth * _coarseWidth]`에서 `0` = 미계산, 계산 완료 시 `height + 1` 저장(센티넬 오프셋 `+1`).
  - `_fineHeights = refine > 1 ? new int[Width * Width] : null`도 동일하게 `0` = 미계산, 계산 완료 시 `height + 1` 저장.
  - private 메서드 `int CoarseHeightAt(int cu, int cv)`:
    - 캐시 조회 → 0이면 기존과 완전히 동일한 `for (int h = coarseMax - 1; h >= 0; h--)` 루프로 1열만 계산 후 `height + 1` 저장.
  - private 메서드 `int FineHeightAt(int u, int v)`:
    - 캐시 조회 → 0이면 `FineHeight(u, v)` (내부에서 2×2 이웃 `CoarseHeightAt`만 호출) 계산 후 `height + 1` 저장.
  - `HeightAt(int u, int v)`와 `IsSolid(Int3 faceCell)`이 각각 `CoarseHeightAt` / `FineHeightAt`을 호출.
- **검증(TDD)**:
  - 새 테스트 `Assets/Game/Tests/EditMode/DetailSurfaceLazyTests.cs`:
    - 여러 시드·회전 배치·`refine=1, 2`에서 표본 열들의 `HeightAt`/`IsSolid`가 기존 전수 스캔 기대값과 100% 일치함을 검증.
    - 생성자 직후 전체 열이 아닌 호출된 영역만 계산되어 생성 시간이 매우 빠름을 확인(기존 309개 테스트 전부 PASS).

#### 1.2 `BiomeKind` & `BiomeMap` (`Assets/Game/Runtime/World/`)
- **`BiomeKind.cs`**:
  ```csharp
  namespace CUBE.World
  {
      /// <summary>3군계 프로토타입의 슬롯 군계 종류.</summary>
      public enum BiomeKind
      {
          Grass = 0,
          Forest = 1,
          Snow = 2,
      }
  }
  ```
- **`BiomeMap.cs`**:
  - 시드 기반 결정적 배정: 27개 슬롯 중 중앙 코어(`CubePlacement.CoreSlotId == 13`)를 제외한 **26개 탐험 슬롯**에 `Grass`, `Forest`, `Snow`를 균형 배정한다.
    - 배정 수(PROVISIONAL): `Grass 9`, `Forest 9`, `Snow 8` (총 26개) → 시드 기반 Fisher-Yates 셔플로 원본 슬롯 ID(0..26, 13 제외)에 할당.
    - **보장 규칙**: 시드에 관계없이 6개 바깥면 모두에 최소 2개 이상의 군계가 섞이거나, 전체 26슬롯에 3군계가 모두 8개 이상 존재.
  - 주요 API:
    - `public static BiomeMap ForSeed(int seed)`
    - `public BiomeKind OfSlot(int slotId)` — 원본 슬롯 ID 기준(층을 돌려도 군계는 슬롯과 함께 이동!). 코어 슬롯(13) 요청 시 `BiomeKind.Grass` 기본값 또는 `TryGetSlotBiome(int slotId, out BiomeKind biome)` 제공(코어는 false).
    - `public BiomeKind AtWorldCell(CubePlacement placement, Int3 worldGridCell)` — 현재 배치에서 월드 격자 `(0..2, 0..2, 0..2)`에 놓인 슬롯의 군계 조회.
    - `public BiomeKind[] CoreAdjacentBiomes(CubePlacement placement)` — 중앙 코어 `(1,1,1)`과 면을 공유하는 **6개 이웃 슬롯의 현재 군계**를 고정 축 순서 `[+X, -X, +Z, -Z, +Y, -Y]`로 반환! (Step 5 최종 보스 '여섯잎 심장'이 직접 사용).
    - `public static string IdOf(BiomeKind biome)` → `"grass"`, `"forest"`, `"snow"` (`ItemCatalog` 및 `ChestOpener` 호환).
    - `public static string DisplayName(BiomeKind biome)` → `"초원"`, `"숲"`, `"설원"`.
- **TDD 테스트**: `BiomeMapTests.cs`
  - 동일 시드 결정성, 26개 슬롯 3군계 균형 분포(9/9/8), 층 회전 시 군계가 슬롯과 함께 이동(`AtWorldCell` 변화, `OfSlot` 불변), 원상 복구 시 원래 위치 일치, `CoreAdjacentBiomes`가 층 회전 후 실제 코어 인접 6면의 군계를 정확히 반영.

#### 1.3 `WeatherKind` & `WeatherMap` (`Assets/Game/Runtime/World/`)
- **`WeatherKind.cs`**:
  ```csharp
  namespace CUBE.World
  {
      /// <summary>월드 위치에 고정되는 공통 날씨 4종(PRD 확정).</summary>
      public enum WeatherKind
      {
          Clear = 0,
          Rain = 1,
          WindStorm = 2,
          LightningStorm = 3,
      }
  }
  ```
- **`WeatherMap.cs`**:
  - 27개 월드 격자 위치 `(x, y, z) ∈ [0..2]^3`마다 날씨를 시드로 결정 배정한다.
  - **핵심 규칙 (PRD 확정)**: 날씨는 **월드 좌표에 고정**된다. `CubePlacement`가 회전해도 같은 월드 격자 `(x, y, z)`의 날씨는 변하지 않는다!
  - 분포(PROVISIONAL): 26개 바깥 위치에 `Clear 11`, `Rain 6`, `WindStorm 5`, `LightningStorm 4` 비율로 셔플 배정(모든 시드에서 4종 날씨가 모두 존재하도록 보장).
  - 주요 API:
    - `public static WeatherMap ForSeed(int seed)`
    - `public WeatherKind AtWorldCell(Int3 worldGridCell)`
    - `public static string DisplayName(WeatherKind weather)` → `"맑음"`, `"비"`, `"바람 폭풍"`, `"번개 폭풍"`.
    - `public static SurfaceVector3 WindDirectionForSeed(int seed, Int3 worldGridCell)` — 바람 폭풍 구역의 결정적 수평 바람 단위 벡터.
- **TDD 테스트**: `WeatherMapTests.cs`
  - 동일 시드 결정성, 4종 날씨 모두 출현, 층 회전 전후 같은 월드 좌표에서 날씨 불변.

#### 1.4 3군계 큐브 색 구분 (`CUBE.WorldSelect`)
- **`BiomePalette.cs`** (신규, `Assets/02.Scripts/WorldSelect/BiomePalette.cs`):
  - PROVISIONAL 파스텔 복셀 3군계 팔레트(큐브 뷰 4단 높이 색 + 흙/돌/바위 + 확대 뷰 3단 지면/나무잎/그림자 + 미니맵 대표 색):
    - **초원 (`Grass`)**: 기존 세이지·연두 잔디 `(0.52, 0.73, 0.43)` 계열, 살구 흙, 밝은 녹색 수관.
    - **숲 (`Forest`)**: 짙은 올리브·이끼 녹색 `(0.26, 0.48, 0.30)` 계열, 어두운 밤색 흙/낙엽, 깊은 청록·진녹 수관.
    - **설원 (`Snow`)**: 크림 화이트 눈 `(0.90, 0.94, 0.98)` + 연보라 그늘 `(0.76, 0.80, 0.90)` 계열, 푸른 회색 암반, 서리 소나무 잎 `(0.36, 0.56, 0.54)`.
- **`CubeTerrainRenderer.cs`** (수정):
  - `Rebuild(TerrainField terrain, BiomeMap biomes)` 오버로드 추가(기존 `Rebuild(TerrainField)`는 기본 Grass로 위임하여 하위 호환 유지).
  - 각 슬롯 `id`의 메시를 만들 때 `biomes.OfSlot(id)`에 해당하는 4단 표면색 + 흙/돌 색 인덱스를 사용해 **큐브 전체 뷰에서 26개 슬롯의 3군계가 한눈에 색으로 구별**되게 한다.
  - 층을 돌려도 메시가 슬롯 자식이므로 군계 색이 슬롯과 함께 회전한다!
- **`DetailWorld.cs`** & **`SlotExplorer.cs`** (수정):
  - `SlotExplorer` 생성자에 `BiomeMap biomes = null, WeatherMap weather = null` 선택 인자 추가.
  - `DetailWorld`에 `BiomeMap`을 전달해 각 열 `(u, v)`의 원본 슬롯 ID(`SourceSlotId(u, v)`)를 읽어 `BiomePalette`에서 그 군계의 지면색·잎색·그림자색을 고른다.
  - `SlotExplorer`에 공개 프로퍼티 추가:
    - `public BiomeKind StandingBiome` (현재 서 있는 슬롯의 군계)
    - `public Int3 StandingWorldGridCell` (현재 서 있는 월드 격자 `(0..2, 0..2, 0..2)`)
    - `public WeatherKind StandingWeather` (`_weather.AtWorldCell(StandingWorldGridCell)`)
    - `public bool IsUnderRoof` (`_surface.IsCovered(...)` — 비/낙뢰 지붕 차폐 판정에 사용)

---

### Step 2 — 배치 확정 런 흐름 · 큐브 날씨 연출 · HUD

#### 2.1 `RunPhase` & `GameRun` 확장 (`Assets/Game/Runtime/World/`)
- **`RunPhase.cs`**:
  ```csharp
  namespace CUBE.World
  {
      public enum RunPhase
      {
          Arranging = 0,
          Exploring = 1,
          CoreBoss = 2,
          Victory = 3,
          Defeat = 4,
      }
  }
  ```
- **`GameRun.cs`** (수정 — 기존 `Seed`, `IsExploring`, `CanResetSeed`, `BeginExploration()`, `TryResetSeed()`, `NewGame()` 100% 하위 호환 유지):
  - `public RunPhase Phase { get; private set; } = RunPhase.Arranging;`
  - `IsExploring => Phase != RunPhase.Arranging;`
  - `public bool TryEnterCoreBoss()` — `Exploring`일 때만 `CoreBoss`로 전이.
  - `public bool TryCompleteVictory()` — `CoreBoss`일 때만 `Victory`로 전이.
  - `public bool TryCompleteDefeat()` — `Exploring` 또는 `CoreBoss`일 때 `Defeat`로 전이.
  - `public void NewGame(int newSeed)` — `Seed = newSeed; Phase = RunPhase.Arranging;`.
- **TDD 테스트**: `GameRunTests.cs` 확장 — 모든 상태 전이 및 불법 전이 거부 검증.

#### 2.2 배치 확정 → 시작 위치 자동 진입 (`WorldSelectView.cs` & `WorldSelectHud.cs`)
- **PRD 흐름 구현**:
  - 큐브 월드 뷰(`Overview`, `RunPhase.Arranging`)에서 플레이어는 X/Y/Z 층을 자유롭게 드래그/키 회전한다.
  - `WorldSelectHud` 우측 하단에 **"배치 확정 · 탐험 시작 (Enter)"** 버튼 추가 (`ConfirmClicked` 이벤트).
  - 확정 시 `WorldSelectView.ConfirmPlacement()` 실행:
    1. `_startLightData.Cell`에 현재 놓인 슬롯 ID(`_startLightData.SlotIdUnder(_rig.Placement)`)와 바깥면 법선(`StartLightView.FaceOf(_startLightData.Cell)`)을 구한다.
    2. `_run.BeginExploration()` 호출(시드 초기화 잠금).
    3. 해당 슬롯과 법선으로 `EnterSlot(slotId, faceNormal)` 호출 → 시작 빛 위치로 줌인하며 탐험 시작!
  - **큐브 화면 정보 표시**: 좌측 상단 요약에 현재 시작 위치 아래 슬롯의 **군계 · 날씨**와 **코어 인접 6면 군계 요약**을 표시해 플레이어가 회전의 전략적 결과를 즉시 읽을 수 있게 한다.
  - **탐험 중 동작**:
    - PRD대로 배치 확정 후 일반 플레이에서는 큐브 배치 화면으로 돌아가 다시 돌릴 수 없다. 단, 개발·디렉터 확인용으로 `WorldSelectHud`의 기존 "New game" 버튼(`N` 또는 결과 화면 버튼)으로 언제든 새 게임을 시작할 수 있게 하고, 기존 슬롯 직접 클릭 진입은 `Shift + 클릭` 디버그 단축키로 보존한다.
    - `Esc` 키는 탐험 중 실수로 큐브로 나가지 않도록 비활성화하거나, 우측 하단에 작은 `"새 게임 (F9)"` 버튼만 둔다(디렉터 테스트 편의).
- **`ISlotDetailExtension` 확장**:
  - 기존 메서드 4개 유지 + 새 컨텍스트 전달 또는 프로퍼티:
    - `WorldSelectView`가 `BiomeMap`, `WeatherMap`, `CoreEntrancePlan`, `GameRun`을 노출하는 읽기 전용 `WorldRunContext` 구조체를 `SlotExplorer`에 담아 전달 → 기존 `ISlotDetailExtension` 시그니처를 깨뜨리지 않고도 `IntegratedCombatController`가 모든 월드 데이터에 접근 가능!
  - `WorldSelectView`에 `public void StartNewGame()` 및 `public void NotifyRunEnded(bool victory)` 공개 메서드 제공.

#### 2.3 큐브 기반 날씨 연출 & 게임플레이 신호 (`WeatherView.cs`)
- **파일**: `Assets/02.Scripts/WorldSelect/WeatherView.cs`
- **역할**: 현재 `SlotExplorer.StandingWeather`와 `IsUnderRoof`를 읽어 플레이어 주변에 **단순 큐브 파티클 풀(오브젝트 풀, GC 할당 0)** 을 배치·이동시키고, 날씨 게임플레이 이벤트를 발생시킨다.
- **4종 날씨 큐브 연출 (PROVISIONAL)**:
  1. **`Clear` (맑음)**: 날씨 큐브 전부 비활성. 기본 따뜻한 태양광 유지.
  2. **`Rain` (비)**:
     - 플레이어 주변 반경 14블록, 높이 +12 → 0으로 낙하하는 얇은 파란 큐브(`scale (0.05, 0.55, 0.05)`, 반투명 파랑) 40개 순환 풀.
     - 지붕 아래(`IsUnderRoof == true`)가 아니면 `IsRainingOnPlayer = true` → 플레이어/노출 적에게 `Wet` 상태 부여(지붕 아래 들어가면 잔류 시간 `3.0s` 후 해제 — `날씨-군계-상호작용.md` 반영).
  3. **`WindStorm` (바람 폭풍)**:
     - `WeatherMap.WindDirectionForSeed` 방향으로 플레이어 주변을 빠르게 가로지르는 얇은 흰색/회색 큐브(`scale (0.9, 0.04, 0.06)`) 24개 순환 풀.
     - `CurrentWindDirection` 벡터 노출(투척물 바람 휨 등 연계).
  4. **`LightningStorm` (번개 폭풍)**:
     - 비 판정과 분리(`날씨-군계-상호작용.md` 반영).
     - `4.5s` 주기(PROVISIONAL)로 플레이어 주변 야외 지면(반경 2~7블록)에 낙뢰 후보점 1곳 선정:
       - **예고(`1.2s`)**: 바닥에 납작한 노랑→빨강 깜빡이는 사각 큐브(`scale (2.2, 0.08, 2.2)`).
       - **낙뢰·방전(`0.25s`)**: 그 지점에 수직 노란 발광 큐브 기둥(`scale (0.35, 16, 0.35)`) + `OnLightningStrike(Vector3 pos, float radius)` 이벤트 발화!
       - 반경 `1.2` 안의 플레이어 또는 적에게 피해 `1` 적용(예고를 보고 걸어서 피하거나 적을 유인해 맞힐 수 있음).

#### 2.4 미니맵 아래 `군계 · 날씨` HUD (`MinimapView.cs`)
- `docs/design/탐험-전투-HUD.md` 기준:
  - 미니맵 패널(`Screen.width - 210 - 16, 16, 210, 210`) **바로 아래**(`y = panel.yMax + 6`, 폭 210, 높이 28)에 반투명 배경 박스 + 흰 글씨로 **`초원 · 비`** 형식 표시.
  - 미니맵 각 슬롯 셀도 `BiomePalette.MinimapColor(biome)`로 칠해(현재 서 있는 슬롯은 기존 노랑 강조 유지) 미니맵만 보고도 주변 군계 배치를 읽을 수 있게 한다.

---

### Step 3 — 3군계 탐험·전투 · 주무기 도감 15종 · 상자 160종 · 몹 HP 바

#### 3.1 주무기 도감 15종 + 맨손 (`CUBE.Combat`)
기준 문서: `docs/design/주무기-도감.md` (공용 9 + 초원 2 + 숲 2 + 설원 2 = 15종).

- **신규 Enum 3종**:
  - `WeaponAttackKind`: `Melee`, `Throw`
  - `WeaponConsumeKind`: `None` (맨손), `HitWear` (적중 마모), `SingleThrow` (일회 투척), `Returnable` (무마모·회수 — `W007` 감긴 줄돌)
  - `WeaponEffectKind`: `None`, `Knockback`, `Stagger`, `WetSplash`, `Ricochet`, `Slow`, `Pull`, `RicochetShards`, `DelayedOuterArc`, `SidePush`
- **`Weapon.cs` 확장** (기존 생성자와 `Weapon.BareHands`, `Weapon.Branch` 유지):
  - 추가 속성: `string Id`, `string DisplayName`, `WeaponAttackKind AttackKind`, `WeaponConsumeKind ConsumeKind`, `WeaponEffectKind EffectKind`, `string BiomeId` (`"common"`, `"grass"`, `"forest"`, `"snow"`), `float ThrowSpeed`, `float ThrowRange`, `float EffectStrength`, `float RecoverySeconds`.
- **`WeaponCatalog.cs` (15종 + 맨손, 모든 수치 `PROVISIONAL`)**:

| ID | 이름 | 소속 | 공격 | 소모 | 내구 | 피해 | 사거리/각도(또는 투척) | 효과 (`WeaponEffectKind`) | 큐브 색(임시) |
|---|---|---|---|---|---:|---:|---|---|---|
| `W000` | 맨손 | 기본 | Melee | None | 0 | 1 | 1.3m / 70° | None | - |
| `W001` | 돌 | common | Throw | SingleThrow | 0 | 2 | 속도 11 / 사거리 8 | None | 회색 `(0.58,0.58,0.62)` |
| `W002` | 나뭇가지 | common | Melee | HitWear | 8 | 1 | 1.8m / 80° | None | 기존 스프라이트 |
| `W003` | 긴 장대 | common | Melee | HitWear | 7 | 2 | 2.6m / 28° (좁고 김) | None | 연갈색 `(0.74,0.60,0.40)` |
| `W004` | 양철 대야 | common | Melee | HitWear | 6 | 1 | 1.9m / 110° | Knockback (2.2m) | 은색 `(0.78,0.82,0.88)` |
| `W005` | 헌 작업망치 | common | Melee | HitWear | 6 | 2 | 1.5m / 55° (후딜 김) | Stagger (1.2s) | 철회색 `(0.42,0.44,0.48)` |
| `W006` | 물 남은 단지 | common | Throw | SingleThrow | 0 | 1 | 속도 8.5 / 사거리 6.5 | WetSplash (반경 2.2m 젖음) | 청토색 `(0.36,0.62,0.82)` |
| `W007` | 감긴 줄돌 | common | Throw | Returnable | 0 | 2 | 속도 10 / 사거리 6.0 | 왕복 회수 | 청회색 `(0.48,0.56,0.72)` |
| `W008` | 깨진 접시 | common | Throw | SingleThrow | 0 | 2 | 속도 11.5 / 사거리 8.5 | Ricochet (1회 도탄) | 백청색 `(0.90,0.94,1.00)` |
| `W009` | 접이 부채 | common | Melee | HitWear | 8 | 1 | 1.4m / 100° | SidePush (옆 1.8m) | 크림색 `(0.92,0.86,0.72)` |
| `W010` | 보리 도리깨 | grass | Melee | HitWear | 7 | 2 | 2.4m / 90° (외곽 1.2~2.4m) | DelayedOuterArc | 금짚색 `(0.88,0.76,0.34)` |
| `W011` | 가시풀 뭉치 | grass | Throw | SingleThrow | 0 | 1 | 속도 9.5 / 사거리 7.0 | Slow (3.0s, 50%) | 풀갈색 `(0.62,0.72,0.34)` |
| `W012` | 갈퀴 뿌리 | forest | Melee | HitWear | 7 | 1 | 2.3m / 45° | Pull (내 쪽 1.8m) | 짙은 갈색 `(0.44,0.32,0.22)` |
| `W013` | 튕김 솔방울 | forest | Throw | SingleThrow | 0 | 1 | 속도 10 / 사거리 7.5 | RicochetShards (도탄 후 파편 3) | 밤색 `(0.54,0.36,0.20)` |
| `W014` | 눈다짐 삽 | snow | Melee | HitWear | 7 | 2 | 2.0m / 75° | Knockback (2.0m, 다수) | 백목색 `(0.86,0.90,0.94)` |
| `W015` | 얼린 눈덩이 | snow | Throw | SingleThrow | 0 | 2 | 속도 10.5 / 사거리 7.5 | WetSplash (반경 1.8m 젖음) | 빙청색 `(0.68,0.88,0.98)` |

- **`WeaponSlot.cs` 확장 규칙** (`주무기-도감.md` 정확 준수):
  - `public bool IsAwaitingReturn { get; private set; }` (`W007` 감긴 줄돌 비행 중 true → `CanAttack == false`).
  - `public int ThrowGeneration { get; private set; }` — 무기 교체 시 증가! 줄돌이 돌아올 때 `CompleteReturn(int generation)`이 현재 `ThrowGeneration`과 같을 때만 잠금 해제, **교체 후 늦게 돌아온 줄돌은 현재 장비를 덮어쓰지 않음**.
  - `public bool TryConsumeThrow(out Weapon thrown, out int generation)`:
    - `SingleThrow`: 즉시 `Current = Weapon.BareHands; Durability = 0;`, `thrown` 반환.
    - `Returnable`: `IsAwaitingReturn = true`, `generation = ThrowGeneration`, `thrown` 반환.
  - `TryPickUp(Weapon weapon, float distance, out Weapon dropped, int incomingDurability = -1, out int droppedDurability)`:
    - 떨어뜨린 무기의 잔여 내구도 보존(PROVISIONAL: `incomingDurability > 0`이면 그 값, 아니면 `weapon.MaxDurability`).
  - `DurabilityFraction`: `Current.ConsumeKind == WeaponConsumeKind.HitWear && Current.MaxDurability > 0 ? (float)Durability / Current.MaxDurability : -1f` → `EquipSlotHud.Draw`에 그대로 전달하면 일회 투척/무마모/맨손에서는 내구도 막대가 자동 숨김 처리됨!

- **`EnemyStatus.cs` & `EnemyBrain.cs` 확장 (`CUBE.Combat`)**:
  - `EnemyStatus`: `SlowRemaining` (이동속도 0.5배), `StaggerRemaining` (행동 중단, 예고/공격 취소 → 회복), `RootRemaining` (이동 불가), `WetRemaining` (젖음 상태).
  - `EnemyBrain`:
    - `ApplySlow(float seconds)`, `ApplyStagger(float seconds)`, `ApplyRoot(float seconds)`, `ApplyWet(float seconds)`, `ApplyPull(CombatVector pullOffset)`.
    - `Tick`에서 `Stagger` 중에는 공격 중단·제자리 정지, `Root` 중에는 이동 속도 0, `Slow` 중에는 이동 속도 0.5배 적용.
- **`PlayerProjectile.cs` (`CUBE.Combat`)**:
  - 일반 투척, 도탄(`remainingBounces` — 무기 자체 도탄 + `001 고무 심장` 보너스 합산), 관통(`remainingPierces` — `G001 관통 영수증`), 왕복 회수(`W007` 최대 사거리 도달 후 플레이어 위치로 귀환), 파편 생성(`W013` / `002 깨진 어금니`), 젖음 스플래시(`W006` / `W015`), 바람 휨(`020 종이 풍차`).
- **TDD 테스트**: `WeaponCatalogTests.cs`, `WeaponSlotThrowTests.cs`, `PlayerProjectileTests.cs`, `EnemyStatusTests.cs`.

#### 3.2 3군계 상자 풀 160종 & `ChestPlanner` 군계 연동
- **`ThreeBiomeCatalogData.cs`** (`Assets/Game/Runtime/Loot/ThreeBiomeCatalogData.cs`):
  - `docs/design/누적-아이템-도감.md`의 **초원 20종 + 숲 20종 + 설원 20종** + `docs/design/공용-누적-아이템-도감.md`의 **공용 100종(G001~G100)** 총 160종을 `(Id, Name, ItemPool, BiomeId)` 정적 테이블로 등록.
  - `ItemCatalog Build()`와 `string NameOf(string id)` 제공. (`TestLootData.cs`는 이 클래스를 위임하도록 교체).
- **`ChestSpot.cs` & `ChestPlanner.cs`** (수정):
  - `ChestSpot`에 `public string BiomeId { get; }` 추가(기존 4인자 생성자는 `"grass"` 기본값으로 호환 유지).
  - `ChestPlanner.Plan(TerrainField terrain, BiomeMap biomes = null)`:
    - `biomes != null`이면 각 슬롯의 `BiomeMap.IdOf(biomes.OfSlot(id))`를 `ChestSpot.BiomeId`에 기록(코어 슬롯은 `"common"` 또는 인접 군계/초원 기본값 → `LootRoller`가 공용 풀 또는 해당 군계 40:60으로 추첨).
- **`ChestField.cs`** (수정):
  - 상자 열기 시 `opener.Open(spot.Id, spot.BiomeId)` 호출 → 초원 상자는 초원 20 + 공용 100(40:60), 숲 상자는 숲 20 + 공용 100(40:60), 설원 상자는 설원 20 + 공용 100(40:60)에서 중복 없이 1개 자동 획득!
  - 상자 외관에 군계별 색 틴트(초원=따뜻한 목재, 숲=이끼 녹색, 설원=얼음 청백) 적용.
  - `ItemStackHud.cs`는 이미 `Resources/Items/<id>` 로드 실패 시 ID 첫 글자 배지를 그리므로, 160종 모두 깨짐 없이 표시됨. (원하면 `Resources/Items/`에 없는 아이템은 군계 색 작은 사각 아이콘 + 짧은 이름 툴팁/획득 팝업으로 보강).

#### 3.3 3군계 적 자동 배치 (`BiomeEnemyField.cs`) & 월드 무기 픽업 (`WorldPickupField.cs`)
- **`BiomeEnemyField.cs`** (`Assets/02.Scripts/Integrated/BiomeEnemyField.cs`):
  - 현재 면(`SlotExplorer`)의 9개 슬롯마다 각 슬롯의 `BiomeKind`를 읽고, 시드 기반으로 슬롯당 `2~3마리`(PROVISIONAL)의 해당 군계 적(`BiomeEnemySpec.Rosters[(int)biome]`) 스폰 지점을 계획한다.
  - `ChestField`와 동일한 거리 스트리밍(반경 `28`블록 이내 활성화, `38`블록 밖 정리)을 사용해 프레임 부하를 낮추고, **플레이어가 둥근 모서리를 넘어 다른 면/다른 군계 슬롯에 가면 자연스럽게 그 군계의 적을 만나게 한다**.
  - 처치된 적 ID는 런 동안 기록해 리스폰되지 않는다.
  - 각 적에게 `LastDamagedTime`을 기록해 `OverheadHealthBarHud`와 연결.
- **`WeaponSpawnPlanner.cs`** (`CUBE.Loot`) & **`WorldPickupField.cs`** (`Integrated`):
  - 시드 기반 슬롯당 주무기 `1~2개`(PROVISIONAL)를 지상/던전에 배치(공용 9종 60% + 해당 슬롯 군계 2종 40%).
  - 시작 지점 근처에는 플레이어가 바로 근접/투척을 체험할 수 있도록 **나뭇가지(`W002`) 1개 + 돌(`W001`) 1개**를 보장 배치한다.
  - 플레이어가 `F`로 새 무기를 집으면 들고 있던 무기가 그 자리에 동적 `WeaponPickup`으로 드롭된다.
  - `WeaponPickup.cs`는 `W002`(나뭇가지)일 때 기존 스프라이트를 쓰고, 스프라이트가 없는 나머지 14종은 `WeaponCatalog` 색상의 작은 큐브 + 회전/부유 연출 + 근접 시 `"F - [무기이름] 장착"` 프롬프트로 표시한다.

#### 3.4 일반 적·중간보스 피격 머리 위 HP 바 (`OverheadHealthBarHud.cs`)
- 기준: `docs/design/탐험-전투-HUD.md`
  - **평소 숨김**.
  - 일반 적 또는 중간보스가 피격되면 그 개체의 `ShowRemaining = 3.0f` (PROVISIONAL)로 설정(연속 피격 시 갱신).
  - 사망(`Current <= 0`) 시 즉시 숨김.
  - `Camera.WorldToScreenPoint(worldHeadPos)`로 스크린 좌표를 구해(카메라 뒤쪽은 스킵) 작은 배경 바 + 빨강 HP 막대를 IMGUI로 그린다.

---

### Step 4 — 기본 스탯 4종 & 누적 아이템 효과 파이프라인

#### 4.1 `PlayerStats.cs` (`Assets/Game/Runtime/Combat/`)
- PRD 확정 4종 기본 스탯:
  - `MaxHealth` (기본 `5`, PROVISIONAL)
  - `MoveSpeed` (기본 `1.0f` 배율 — `PlayerMotion` 이동 속도에 곱함)
  - `AttackPower` (기본 `1`, 무기 기본 피해에 가산 또는 배율)
  - `AttackSpeed` (기본 `1.0f` 배율 — 공격 애니메이션/쿨다운 진행 속도에 곱함)
- `Health.cs`에 `public bool TryHeal(int amount)` 추가(최대 체력 초과 불가).

#### 4.2 `ItemEffectEngine.cs` (`Assets/Game/Runtime/Combat/`)
- 역할: `CollectedItems`를 참조해 전투·이동·착지·날씨 이벤트가 일어날 때 **누적 아이템 효과**를 순수 C#으로 계산하고 결과 액션(`ItemEffectResult`)을 돌려준다.
- **프로토타입 실제 구현 대표 10종** (`docs/design/누적-아이템-도감.md`, `공용-누적-아이템-도감.md`, `효과-연계-용어집.md` 원문 규칙 준수):
  1. **`001` 고무 심장** (초원): 투척물 도탄 횟수 `+1`.
  2. **`003` 산양의 마디뼈** (초원): 근접 적중 시 추가 밀려남 `+1.4m`.
  3. **`021` 화살고슴 밤송이** (초원): 적에게 피격 시 공격자 방향으로 파편 투사체(피해 1) 발사.
  4. **`035` 황금 누에** (초원): 무피격으로 누적 `6.0s` 보행 시 보호막 `1겹` 생성(최대 1겹, 다음 유효 적 공격 피해 1회 흡수 후 소진).
  5. **`106` 건초 베개** (초원): 낙하 피해 `1` 경감(최소 0).
  6. **`002` 깨진 어금니** (숲): 투척물 첫 지형/적 충돌 시 바깥 방향 파편 3발(피해 1) 생성.
  7. **`025` 잠긴 턱관절** (숲): `Stagger`(비틀거림) 상태 적을 근접 적중 시 `Root`(고정) `2.0s` 부여.
  8. **`040` 바느질 게** (숲): 피격 후 `3.5s` 이내 같은 적을 근접 적중하면 체력 `+1` 회복(피격 1회당 1회).
  9. **`G001` 관통 영수증** (공용): 투척물 관통 횟수 `+1` (첫 적 뚫고 두 번째 적까지 타격).
  10. **`G031` 장거리 만보기** (공용): 무피격 연속 보행 시간에 따라 `MoveSpeed` 최대 `+25%` 점진 상승(멈추거나 피격 시 초기화).
- **확장 훅**:
  - 나머지 150종은 `CollectedItems`에 정상 저장·HUD 표시되며, 일부 스탯형/공용 아이템(예: `G011` 잇대기 자 사거리 +0.3m, `076` 바람개비 방패 강풍 중 정지 시 보호막 1겹 등)을 추가하기 쉬운 `switch (itemId)` / 핸들러 테이블 구조로 설계한다.
- **시각 피드백 (큐브 플레이스홀더)**:
  - 보호막 1겹 보유 중: 플레이어 주위에 회전하는 반투명 노란 얇은 큐브 링/판 표시.
  - `Wet`(젖음) 상태: 플레이어/적 머리 옆에 작은 파란 물방울 큐브 표시.
  - 파편 발사: 작은 주황/흰 큐브 투사체.
- **TDD 테스트**: `PlayerStatsTests.cs`, `ItemEffectEngineTests.cs` (대표 10종 각각의 발동 조건·비발동 조건·중복/소진 규칙 전부 테스트).

---

### Step 5 — 선택 중간보스(3종) · 지하 코어 입구 · 최종 코어 보스 · 판 종료 루프

#### 5.1 3군계 선택 중간보스 (`MinibossBrain.cs`, `MinibossEncounterView.cs`)
기준: `docs/design/군계별-중간보스-도감.md` (선택 전투, 처치 시 해당 군계 아이템 무작위 1종 보상).

- **`MinibossKind.cs`**:
  - `ScarecrowKing` (초원 · **볏단지기 허수왕** — HP 18, PROVISIONAL)
    - 패턴 3종: ① 도리깨 후리기(외곽 링 원호) ② 멍석 내리치기(정면 직선 띠) ③ 왕겨 키질(근거리 부채꼴)
  - `LoomSpider` (숲 · **세 줄 재봉거미** — HP 18, PROVISIONAL)
    - 패턴 3종: ① 가로실 당김(직선 줄 위험) ② 북처럼 왕복(선 위 왕복 돌진) ③ 천장 박음질(플레이어 위치 그림자 예고 → 수직 낙하)
  - `FrostWhale` (설원 · **흰숨 엄니고래** — HP 20, PROVISIONAL)
    - 패턴 3종: ① 눈등성이 돌진(직선 넓은 돌진) ② 숨구멍 분출(원형 예고 → 폭발) ③ 엄니 휩쓸기(전방 반원)
- **`MinibossBrain.cs`** (`CUBE.Combat`, 순수 로직):
  - 상태: `Dormant` (제단 대기) → `Telegraph` (패턴 선택 + 바닥 위험 영역 `BossHazardShape` 산출) → `Active` (피해 판정 1회/대상) → `Recover` (반격 창) → 반복, HP 0 시 `Defeated`.
  - 거리 기반 패턴 선택(도감 기준: 가까우면 근거리 패턴, 멀면 직선/돌진, 중간이면 원호/원형).
  - `BossHazardShape` (공용 구조체 — 중간보스와 최종 코어 보스 모두 재사용!):
    - `Kind`: `Band` (중심·방향·길이·폭), `Circle` (중심·반지름), `Ring` (중심·내반경·외반경), `Cone` (원점·방향·반경·반각).
    - `bool Contains(CombatVector point, float targetRadius)` 순수 기하 판정!
- **화면 연결 (`MinibossEncounterView.cs`)**:
  - 월드 생성 시 3군계(초원·숲·설원) 중 각 군계 대표 슬롯 1곳씩, 총 **3개의 선택 제단 큐브**(기둥 + 떠 있는 군계색 다이아몬드 큐브)를 평지 위에 배치.
  - 플레이어가 우회해 지나갈 수 있으며, 가까이 가서 `F - [보스 이름] 소환`을 누르면 전투 시작!
  - 보스 몸체 = 군계색 대형 큐브 조합(몸통 + 특징 파츠), 바닥 예고 = 반투명 빨강/주황 납작 큐브(`BossHazardShape` 크기와 정확히 일치), 처치 시 `ChestOpener`와 같은 보유 목록을 거쳐 **해당 군계 전용 미보유 아이템 1종 자동 획득** + 알림 표시.
  - HP 바는 `OverheadHealthBarHud`(피격 후 3초 표시) 사용.

#### 5.2 지하 숨은 코어 입구 (`CoreEntrancePlan.cs`)
기준: `docs/PRD-prototype.md` ("코어 입구는 코어 인접 슬롯 중 일부 지하에 숨겨진다. 어떤 던전에 입구가 있는지 탐험 전에는 알 수 없다. 입구에서 상호작용하면 최종 보스전이 시작된다.").

- **`CoreEntrancePlan.cs`** (`Assets/Game/Runtime/World/`):
  - 시드 기반 결정적 배치:
    - 중앙 코어 `(1,1,1)`과 면을 공유하는 6개 원본 슬롯(또는 코어 던전 구역과 연결된 `CaveRoom`들) 중 **지하 방(`CaveRoom`) 1~2곳**의 바닥 중앙 칸을 `CoreEntranceSpot(Int3 SourceCell, int SlotId)`로 선정.
    - 코어 인접 슬롯의 방이 부족한 소형 테스트 큐브에서는 `CaveRooms` 중 가장 깊은 방으로 안전 폴백.
  - 원본 칸 좌표(`SourceCell`)로 저장되므로 층 회전 시 소속 슬롯과 함께 움직인다.
  - **큐브 뷰·미니맵에는 절대 미리 표시하지 않는다** (탐험으로 직접 발견).
- **디렉터 확인용 디버그 단축키(선택)**: 프로토타입 검증 시 지하를 끝까지 안 걸어도 보스전을 빠르게 테스트할 수 있게, `F8` 같은 개발용 디버그 키로 코어 입구 근처로 텔레포트(또는 즉시 입구 이동) 옵션을 제공하되 일반 HUD에는 숨기거나 작은 테스트 표기만 둔다. (정상 루트는 개미굴/던전 입구로 걸어 들어가 지하 방에서 코어 입구를 발견해 `F` 누르기!)

#### 5.3 최종 코어 보스: '여섯잎 심장' (`CoreBossEncounter.cs`, `CoreBossArenaView.cs`)
기준: `docs/design/최종-코어보스-도감.md`

- **`CoreBossEncounter.cs`** (`Assets/Game/Runtime/Combat/`):
  - **초기화**: `new CoreBossEncounter(BiomeKind[] sixFaces, int seed)`
    - `sixFaces` 길이 6 = `[+X, -X, +Z, -Z, +Y, -Y]` (입구에서 `F` 누른 시점의 `BiomeMap.CoreAdjacentBiomes(placement)` 그대로 전달!).
    - 보스 최대 체력: `36` (PROVISIONAL).
    - 전장 크기: 정사각형 반변 `8.0m` (16m × 16m, 중앙 `(0, 0)`에 보스 반경 `1.4m`).
  - **3군계 판 패턴 (각 군계별 `BossHazardShape[]` 생성, 걷기로 100% 회피 가능)**:
    - **초원 · 이삭 빗살 (`Grass`)**: 발원 축에 나란한 **3개의 띠(`Band`)**가 `0.45s` 간격으로 차례로 눕는다(예고 → 1번 띠 발동 → 2번 띠 → 3번 띠). 먼저 지난 띠 자리로 걸어 들어가 회피.
    - **숲 · 매듭 뿌리 (`Forest`)**: 플레이어 주변을 가로지르는 **긴 직선 띠 2줄(`Band`)** 예고 → 팽팽히 당겨지며 1회 타격. 선 옆으로 한 걸음 빠져 회피.
    - **설원 · 숨구멍 (`Snow`)**: 전장에 **원 3개(`Circle`, 반경 `2.6m`)**가 김을 뿜으며 예고 → 먼저 예고가 멎는 **1개 원**이 솟구쳐 타격(나머지 2개는 페이크/안전).
    - 발원 방향 반영: `±X`는 좌우 축, `±Z`는 앞뒤 축, `±Y`는 천장/바닥 투영(고정 눈금 + 중앙 기준). 양의 면과 음의 면은 진행 순서/방향이 반대!
  - **전투 순환 구조 (도감 원문 그대로)**:
    1. **`Intro` (`1.5s`)**: 여섯 벽면의 군계 색 문양이 보스 6판에 차례로 점등(공격 없음).
    2. **`Cycle 1 — 단독 순환`**: `+X → -X → +Z → -Z → +Y → -Y` 순서로 1판씩 `Telegraph → Active → Recover(심장 노출 2.0s)`.
    3. **`Cycle 2+ — 맞은편 쌍 응답 순환`**: `X(+X→-X) → Z(+Z→-Z) → Y(+Y→-Y)` 쌍으로 진행. 선공 판 공격 중 응답 판이 예고 문양 점등 → 선공 종료 직후 응답 판 온전한 예고·발동 → 응답 회수 때 양쪽 껍질이 열리며 **긴 심장 노출 반격 창(`3.0s`)**.
    4. **피격/반격**: 심장이 노출(`IsHeartVulnerable == true`)된 동안 플레이어 근접/투척 공격이 보스에 유효 피해(비노출 시 껍질에 막힘 또는 50% 감쇄 — PROVISIONAL: 노출 중 100%, 비노출 중 껍질 방어로 피해 0 + 튕김 피드백으로 리듬 강조).
    5. **처치**: HP 0 → 모든 위험 예고 즉시 해제 → `IsDefeated == true` → `GameRun.TryCompleteVictory()`.
- **화면 연결 (`CoreBossArenaView.cs`)**:
  - 코어 입구에서 `F` 누르면 기존 상세 지면 뷰를 일시 숨기고(또는 별도 고도 오프셋 `y = -500`에 격리된) **사각 큐브 보스방**을 생성하고 카메라를 보스방 중앙 쿼터뷰로 고정한다.
  - 방 구성(전부 큐브):
    - 바닥 16×16 회색/파스텔 석실 큐브 타일, 4면 낮은 벽 + 각 방향 벽에 해당 인접 군계 색 엠블럼 큐브.
    - 중앙 **여섯잎 심장**: 빛나는 황금/산호색 심장 큐브(노출 시 바닥 높이로 내려와 붉게 맥동) + 6방향에 둘러싼 군계색 껍질 판 큐브 6장(공격 시 해당 판이 열리고 기울어짐).
    - 바닥 예고: `BossHazardShape`를 반투명 노랑(예고) → 빨강(발동) 납작 큐브로 표시.
  - **`BossHud.cs`**: 화면 **상단 중앙** 고정 HP 바 (`여섯잎 심장` + HP 막대 + 6면 군계 색 칩 `[+X -X +Z -Z +Y -Y]`), 플레이어 좌상단 하트와 우상단 미니맵을 가리지 않도록 중앙 폭 `Screen.width * 0.42f` 이내 배치(`탐험-전투-HUD.md` 준수).

#### 5.4 클리어 / 사망 결과 화면 & 새 게임 루프 (`RunResultHud.cs`)
- `RunPhase.Victory` 또는 `RunPhase.Defeat` 진입 시:
  - 플레이어/적/보스 틱 정지.
  - 화면 중앙 어두운 반투명 패널에 결과 표시:
    - 승리: `"코어 파괴 — 탐험 클리어!"` / 패배: `"쓰러졌습니다"`
    - 런 요약: 시드, 도달 군계, 처치한 적·중간보스 수, 모은 누적 아이템 수, 코어 6면 군계 구성.
    - **"새 게임 시작 (Enter)"** 버튼 → `WorldSelectView.StartNewGame()` 호출 → 모든 보스방/적/픽업/상자/날씨/누적 아이템/체력 완전 정리 → 새 시드 생성 → 큐브 월드 뷰(`RunPhase.Arranging`)로 깨끗하게 복귀!

---

## 3. Carbon 실행 체크리스트 (Step 1 → Step 5)

각 단계는 아래 순서를 엄격히 따른다:
1. 순수 로직(`CUBE.Runtime`) **실패 테스트 작성** → `powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify-logic.ps1 -Label stepN-red` 실행(FAIL 증거 보존).
2. `CUBE.Runtime` 구현 → `verify-logic.ps1 -Label stepN-green` PASS 확인 → 핵심 테스트 fullname을 `tools\required-tests.txt`에 추가.
3. 화면(`CUBE.WorldSelect`, `Assembly-CSharp`) 구현 → `powershell -NoProfile -ExecutionPolicy Bypass -File tools\check-view-compile.ps1` PASS(errors=0) 확인.
4. 다음 단계로 진행.
5. **Step 5 완료 후 최종 통합 검증**:
   - `powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify-logic.ps1 -Label 3biome-final` (PASS, exit 0)
   - `powershell -NoProfile -ExecutionPolicy Bypass -File tools\check-view-compile.ps1` (PASS, errors=0)
   - `powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1 -Batch` (PASS, exit 0, Unity EditMode 전수 통과)
   - Unity MCP 연결 가능 시: `IntegratedCombatScene` Play로 콘솔 오류 0건 및 주요 화면(큐브 3군계 색, 탐험 화면 `군계·날씨` HUD + 큐브 날씨, 무기/상자, 보스전, 결과 화면) 캡처 열어 확인. MCP 미연결 시 미검증 항목·원인·재검증 절차를 `production/state.md`와 최종 보고에 명시.
   - `production/state.md` 및 `docs/architecture.md` 갱신.

### 단계별 핵심 테스트 목록 (`tools/required-tests.txt` 추가 대상)
- **Step 1**:
  - `CUBE.Tests.DetailSurfaceLazyTests.LazyHeights_MatchFullScanAcrossRotatedSeeds`
  - `CUBE.Tests.BiomeMapTests.Biomes_MoveWithSlotsOnRotation_AndRestore`
  - `CUBE.Tests.BiomeMapTests.CoreAdjacentBiomes_ReflectCurrentSixNeighbors`
  - `CUBE.Tests.WeatherMapTests.Weather_StaysFixedToWorldCellOnRotation`
- **Step 2**:
  - `CUBE.Tests.GameRunTests.ConfirmPlacement_LocksSeed_AndTransitionsPhases`
- **Step 3**:
  - `CUBE.Tests.WeaponCatalogTests.ThreeBiomeCatalog_HasFifteenWeaponsPlusBareHands`
  - `CUBE.Tests.WeaponSlotThrowTests.SingleThrow_ConsumesOnLaunch_AndReturnable_DoesNotOverwriteSwappedWeapon`
  - `CUBE.Tests.PlayerProjectileTests.RicochetAndPierce_ResolveExpectedHits`
  - `CUBE.Tests.ChestPlannerTests.PlanWithBiomes_AssignsSlotBiomeToEveryChest`
- **Step 4**:
  - `CUBE.Tests.ItemEffectEngineTests.RepresentativeTenItems_TriggerUnderConfiguredEvents`
- **Step 5**:
  - `CUBE.Tests.MinibossBrainTests.AllThreeMinibosses_CycleTelegraphActiveRecover_AndDefeat`
  - `CUBE.Tests.CoreEntrancePlanTests.CoreEntrance_IsHiddenInUndergroundRoom_AndMovesWithSlot`
  - `CUBE.Tests.CoreBossEncounterTests.SixAdjacentBiomes_DriveSoloThenPairedBossPatterns_ToVictory`

---

## 4. 주의할 기존 계약 및 함정 (Carbon 필독)

1. **기존 테스트 309건 호환성**:
   - `Weapon.BareHands`, `Weapon.Branch`, `WeaponSlot.TryPickUp(Weapon, float, out Weapon)`, `ChestSpot(id, cell, place, slotKey)`, `ChestPlanner.Plan(terrain)`, `CubeTerrainRenderer.Rebuild(terrain)`, `SlotExplorer(...)`, `GameRun(seed)`의 **기존 시그니처는 모두 유지(오버로드/기본값 사용)** 해야 기존 309개 테스트가 깨지지 않는다.
2. **어셈블리 참조 방향**:
   - `CUBE.WorldSelect`는 `CUBE.CombatView`나 `CUBE.Integrated`를 참조할 수 없다(`CUBE.WorldSelect.asmdef`는 `CUBE.Runtime`, `CUBE.Shared`, `Unity.InputSystem`만 참조).
   - 따라서 `WorldSelectView`와 `IntegratedCombatController` 사이의 통신은 `CUBE.Runtime` 타입(`BiomeMap`, `WeatherMap`, `GameRun`, `CoreEntrancePlan`)과 `CUBE.WorldSelect`의 `SlotExplorer`/`ISlotDetailExtension` 인터페이스만 통해야 한다.
   - `tools/check-view-compile.ps1`가 이 경계를 즉시 검사하므로 뷰 파일을 고칠 때마다 돌린다.
3. **IMGUI 렌더링 및 깊이 규칙**:
   - `VignetteOverlay`가 `GUI.depth = 10000`을 쓰므로 모든 신규 HUD(`OverheadHealthBarHud`, `BossHud`, `RunResultHud`)는 기본 `GUI.depth = 0`을 유지해 비네팅 위에 선명하게 그려지게 한다.
   - `MinimapView.Draw`는 `Event.current.type != EventType.Repaint` 체크가 있으므로, 미니맵 아래 `군계 · 날씨` 라벨도 같은 `Repaint` 블록 안에서 그려 중복 호출/깜빡임을 막는다.
4. **지형/좌표계 주의**:
   - 탐험 화면의 `DetailPlayer`와 적/상자/픽업/중간보스는 **현재 활성 면의 월드 위치(`SlotExplorer.Focus` / `GroundPoint`)** 기준이다. 둥근 모서리를 넘어 `ChangeFace`가 호출되면 `BiomeEnemyField`, `WorldPickupField`, `ChestField`, `MinibossEncounterView`, `CoreBossArenaView` 입구 감지 모두 새 면 좌표로 갱신해야 한다.
   - 최종 코어 보스방(`CoreBossArenaView`)은 둥근 큐브 지형과 분리된 평평한 전용 사각 큐브 방(예: `y = -500` 오프셋)으로 격리하면, 경사·동굴·모서리 간섭 없이 6면 패턴 예고와 걷기 회피를 100% 깔끔하게 검증할 수 있다.
5. **`.ps1` 인코딩 및 `.meta` 파일**:
   - PowerShell 스크립트를 수정할 일은 없으나 수정 시 UTF-8 BOM 필수.
   - 새로 추가하는 `.cs` 파일의 `.meta`는 Unity 에디터가 자동 생성한다(배치 테스트 실행 시 복사본에서는 Unity가 임시 생성하므로 원본에 미생성 상태인 점은 `state.md`에 그대로 기록).
