# 코드 구조 (2026-12-08 개편 3단계 기준)

게임 코드는 **계산(엔진 무관)** 과 **화면(Unity)** 으로 나눈다. 계산은 테스트가 먼저(`AGENTS.md` §3.0), 화면은 캡처로 확인한다.

## 어셈블리와 의존 방향
```
CUBE.Runtime   (Assets/Game/Runtime)            엔진 참조 없음. 지형·배치·회전·플레이어 동작 계산.
   ▲
CUBE.Shared    (Assets/02.Scripts/Shared)       여러 화면이 같이 쓰는 작은 도구(자리표시자 스프라이트).
   ▲
CUBE.WorldSelect (Assets/02.Scripts/WorldSelect) 월드 선택·큐브 화면·탐험 화면. Runtime·Shared·Unity.InputSystem 만 참조.
   ▲
Assembly-CSharp (그 밖의 02.Scripts, 03.Art)    DioramaTest, Player 시험 등. asmdef 가 없어 모든 asmdef 어셈블리를 본다.
```
- 화살표 반대 방향 참조는 금지다(Runtime 이 UnityEngine 을, WorldSelect 가 DioramaTest 를 쓰지 않는다). `tools\check-view-compile.ps1` 이 이 경계를 컴파일로 확인한다.
- 게임 코드는 `tools/`나 AI 도구에 의존하지 않는다(`AGENTS.md` §3).

## CUBE.Runtime (계산)
| 파일 | 하는 일 |
|---|---|
| `TerrainField` | 시드로 만든 큐브 원본 3D 지형(고체 여부, 지면 깊이, 동굴). 상자 겉 `MinRelief`칸은 항상 빈 공간 |
| `CubePlacement`, `SlotPose`, `Orientation`, `SlotCellMapper` | 27슬롯 배치, 층 회전·복원, 월드 칸 ↔ 원본 칸 |
| `StartLight` | 시드로 정하는 시작 빛 칸(보이는 면만) |
| `GameRun` | 탐험 시작 뒤 시드 초기화 잠금 |
| `FaceFrame`, `FaceWalker`, `DetailSurface` | 한 바깥면을 바닥으로 보는 좌표계, 걷기 판정, 확대 화면 지형(큐브와 같은 복셀을 1칸=1블록으로 읽음; 메시·걷기의 복셀 전환은 2차 남음) |
| `Player/*` | 플레이어 동작 상태 계산 |

## CUBE.WorldSelect (화면)
`WorldSelectView`(MonoBehaviour)는 진행자이고 일은 아래 조각이 나눠 맡는다. 서로 직접 부르지 않고 `WorldSelectView` 를 통해 연결한다.
| 파일 | 맡은 일 |
|---|---|
| `WorldSelectView` | 단계 전환(`WorldSelectMode`), 선택 층·시드 관리, 키 입력 연결 |
| `CubeRig` | 슬롯 Transform 배치, 층 회전 애니메이션, 벌려 보기 |
| `CubeDragController` | 마우스 누르기·끌기·놓기 → 클릭/끌기 시작/끌기 끝 이벤트 |
| `WorldSelectCamera` | 큐브 맞춤, 줌인·줌아웃, 상세 지면 시점과 조명 전환 |
| `WorldSelectHud` | IMGUI 글자·시험 버튼·흰색 페이드 (`WorldSelectHudState` 로 값을 받음) |
| `StartLightView` | 월드 칸에 고정된 시작 빛 표시 |
| `SeamVeilView` | 슬롯 사이 틈에서 올라오는 빛기둥(슬롯의 자식) |
| `CubeTerrainRenderer` | `TerrainField` 를 슬롯별 메시로 그림 |
| `SlotExplorer`, `DetailWorld` | 확대 화면의 캐릭터 이동·카메라 중심, 상세 지면 메시·장식 |

## 새 기능을 둘 곳
- 규칙·수치로 옳고 그름이 정해지는 것 → `CUBE.Runtime` (테스트 먼저).
- 화면·입력·연출 → `CUBE.WorldSelect` 의 해당 조각. `WorldSelectView` 에 직접 쌓지 않는다(줄 수가 늘면 조각을 새로 만든다).
- 임시 수치는 사용하는 파일 맨 위에 `PROVISIONAL(확정 아님)` 로 둔다.
