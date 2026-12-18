# 아트 교체 백로그 (박스·큐브로 대체 구현된 것)

작성: 2026-12-11. 코드 검색(`CreatePrimitive`, 플레이스홀더) 기준이며 실행 확인은 아니다.
순서는 **플레이 중 눈에 띄는 빈도·중요도**가 높은 것부터다. 우선순위는 제안이고, 최종 순서는 게임 디렉터가 정한다.

## 진행 원칙
- 방향(2026-12-18 갱신): 초기 시안이던 "전 엔티티 반투명 젤리 도트" 방향은 폐기하고, [프로젝트 규칙 §3.3](../AGENTS.md)의 **32 PPU · 불투명 픽셀 클러스터 · 3단계 명암 · 선택적 1px 외곽선** 기준을 적용한다(해파리·수정·물방울·보호막 같은 투명 재질/VFX만 반투명 예외). 구체 팔레트와 개별 시안 채택 전까지 모든 아트는 후보로 관리한다(`AGENTS.md` §6).
- 유료 생성(PixelLab 등)은 `production/state.md`의 승인된 비용 안에서만 한다.
- 프로토타입은 기능 우선이다. 아래는 "교체 대상 목록"이지 지금 당장 만들 일정이 아니다.
- 교체할 때는 스프라이트가 없으면 박스로 돌아가는 폴백을 남긴다(기존 패턴: `WeaponPickup`, `MinibossEncounterView`).

## 우선순위

### P1. 항상 화면에 있는 것
| # | 대상 | 파일 | 현재 | 필요한 아트 |
|---|---|---|---|---|
| 1 | 슬라임(몸통·풀·눈·입, 구 프로토타입 적 — 현행 36종은 [적 도감 개편판](design/적-도감-개편.md)) | `Combat/SlimeAppearance.cs` | 큐브 조합(`Core`/`Turf`/`Blade`/눈/`Mouth`) | 32 PPU 픽셀 스프라이트 시트. 대기/이동/피격/죽음. `03.Art/Slime` 폴더 있음 |
| 2 | 플레이어 조준 표시 | `Integrated/DetailPlayer.cs` | 큐브 2개(`AimShaft`/`AimTip`) | 조준선 또는 화살표 스프라이트 |
| 3 | 플레이어 보호막·젖음 표시 | `Integrated/DetailPlayer.cs` | `PlayerShieldRing`, `PlayerWetDrop` 큐브 | 보호막 이펙트, 물방울 이펙트 |
| 4 | 적 젖음 표시 | `Integrated/BiomeEnemyField.cs` | `WetDrop` 큐브 | 3번과 같은 물방울 재사용 |

### P2. 전투 루프의 핵심
| # | 대상 | 파일 | 현재 | 필요한 아트 |
|---|---|---|---|---|
| 5 | 던지는 무기 투사체 + 슬링 줄 | `Combat/PlayerProjectileView.cs` | 무기별 색 큐브, `SlingTether` 큐브 | 무기별 투사체 스프라이트(회전), 줄 |
| 6 | 무기 바닥 픽업 | `Combat/WeaponPickup.cs` | 스프라이트 없으면 `CubeWeapon_*` 큐브 | 무기별 월드 아이콘 |
| 7 | 무기 아이콘 | `Combat/WeaponVisualCatalog.cs` | 자동 생성 임시 아이콘(`BuildPlaceholderIcon`) | 인벤토리·HUD용 아이콘(`03.Art/Weapons` 확인 후 빈 것만) |
| 8 | 번개 불꽃 등 입자 | `Integrated/GroundGimmickView.cs` | 큐브 입자(`_sparkPool`) | 불꽃·연기 입자 스프라이트 |

### P3. 탐험 중 자주 보는 환경
| # | 대상 | 파일 | 현재 | 필요한 아트 |
|---|---|---|---|---|
| 9 | 날씨(비·눈·번개) | `WorldSelect/WeatherView.cs` | 큐브 | 빗줄기, 눈송이, 번개 볼트 |
| 10 | 바닥 기믹 오브젝트 | `Integrated/GroundGimmickView.cs` | 증기구멍, 통나무 엄폐물, 크리스털 광맥, 포자 버섯·구름 | 기믹별 스프라이트(증기구멍 애니메이션 포함) |
| 11 | 지역별 대표 건물 9종 | `Integrated/SignatureBuildingView.cs` | 큐브 조합 | 풍차 마을, 수관 다리집, 이글루 숙영지, 유빙 나루, 현무암 제련소, 말뚝 어촌, 대상 우물역, 공명 종탑, 포자 건조장 |
| 12 | 동굴 방 소품 | `Integrated/CaveExplorationView.cs` | 개미굴 방(식량 창고·육아방·쓰레기장·여왕방)과 갱도 소품 큐브 | 방 종류별 소품 |

### P4. 이벤트·보스
| # | 대상 | 파일 | 현재 | 필요한 아트 |
|---|---|---|---|---|
| 13 | 미니보스 본체 | `Integrated/MinibossEncounterView.cs` | 프레임 없으면 `Miniboss_*` 큐브 | 종류별 본체 프레임 |
| 14 | 미니보스 제단 | `Integrated/MinibossEncounterView.cs` | `MinibossAltar_*` 큐브 | 제단 스프라이트 |
| 15 | 보스 장판(위험 구역) | `MinibossEncounterView.cs`, `CoreBossArenaView.cs` | `BossHazard_n`, `CoreHazard_n` 큐브 | 원·사각 경고 장판(예고/발동 구분) |
| 16 | 코어 보스 아레나 구조물 | `Integrated/CoreBossArenaView.cs` | `CreateArenaCube` 벽·바닥 | 아레나 타일·벽 |
| 17 | 코어 게이트 | `Integrated/CoreBossArenaView.cs` | 텍스처 없으면 `CoreGate_*` 큐브 | 게이트 스프라이트 |

### P5. 복셀(작은 상자 조합)로 만든 군계 소품·대형 오브젝트 — 스타일 결정 대기
큐브 지형과 같은 복셀 메시로 지형에 구워 넣은 것들이다(스프라이트·프리팹이 아니다). 큐브 세계관과 일관된 의도된 표현일 수 있어,
**대표 스타일이 "복셀 유지"인지 "스프라이트 교체"인지 디렉터가 정한 뒤**에 교체 여부를 판단한다. 위 P1~P4와 성격이 다르다.

| # | 대상 | 파일 | 현재 | 비고 |
|---|---|---|---|---|
| 18 | 군계 소품 **40종** (`BiomeProp`, 초원~수정 8군계 × 4계열(풀·꽃·버섯·바닥) = 32 + 버섯 숲 8) | `Game/Runtime/World/BiomeProp.cs`(분류), `WorldSelect/DetailWorld.BiomeProps.cs`의 `AddBiomeProp`(모양) | `builder.AddBox`로 만든 작은 박스 조합 + 단색 | 초원 4(잔디·꽃·주름버섯·디딤돌), 숲 4(고사리·산딸기·말굽버섯·낙엽), 설원 4, 빙판 4, 화산 4, 호수 4, 사막 4, 수정 4, 버섯 숲 8(소형 버섯 4종 포함). 사소한 크기라 스프라이트로 바꾸면 효과 대비 작업량이 크다 |
| 19 | 군계 대형 오브젝트 **12종** (`TreeKind`) | `DetailWorld.BiomeProps.cs`의 `BuildBiomeLarge` | 복셀 채우기(`FillVoxels`) | 둥근·소나무·키 큰·단풍·벚꽃·버드나무(일반 수목) + 사구아로, 거대 버섯, 수정 첨탑, 빙판 갈비뼈, 흑요석 기둥, 그을린 고목 |
| 20 | 큐브 개관 화면 상징물 | `WorldSelect/OverviewProps.cs`, `CubeTerrainRenderer.cs` | 복셀 도형 | 숲 수관, 수정 군집, 버섯 선반, 설원 소나무, 빙판 갈비뼈, 분화구 원뿔, 선인장, 메사 기둥 + 지역 대표 건물 9종(풍차 등). 확대 화면의 #11 건물과 **같은 건물이 두 군데(개관 복셀, 확대 큐브 조합)에 따로 있다** |

참고: 소품 어디에 무엇이 서는지는 `DetailScatter`(순수 계산)가 정하므로, 모양만 바꾸면 규칙·테스트는 건드리지 않는다.

## 이 목록에서 뺀 것
- 에디터 전용 테스트 씬 빌더(`PlayerTestSceneBuilder`, `SlimeCombatSceneBuilder`, `HD2DArtRefBuilder`)와 `DioramaTestView`.
- 그림자 캐스터용 캡슐(`SlotExplorer`, `DioramaTestView`): 화면에 보이지 않는다.
- 큐브 지형: 의도한 디자인이다.
- 임시 영웅 도트(`Shared/PlaceholderHeroSprite`): 탐험가 스프라이트(`explorer_hood`)가 있으면 쓰이지 않는다. 폴백이다.

## 미확인
- 소품 모양의 구체적인 복셀 구성은 `DetailWorld.BiomeProps.cs`(616줄) 전부를 읽지는 않았다. 종류 목록과 렌더 방식(`AddBox`/`FillVoxels`)만 확인했다.
- `BiomeProp`은 `PropSeries`·군계 분류 규칙이고, 그림은 `DetailWorld.BiomeProps.cs`에 있다.
- 위 항목 중 `03.Art/Slime`, `03.Art/Weapons`, `03.Art/Chest`, `03.Art/Flower`에 이미 있는 에셋이 코드에 연결되었는지는 확인하지 않았다.
- 상자(`03.Art/Chest`)와 꽃(`03.Art/Flower`)은 폴더가 있어 이 목록에 넣지 않았다.
