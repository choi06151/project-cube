# 작업 상태 / 인계 (새 세션은 여기서 재개)

갱신: 2026-12-08 · 이 파일은 **현재 상태만** 적는다(한 화면 분량 유지). 과거 기록은 `production/archive/state-history-20261208.md`.
코드 구조는 `docs/architecture.md`, 규칙은 `AGENTS.md`·`docs/PRD-prototype.md`, 디렉터 결정은 `docs/harness/director-notes.md`.

## 1. 지금 되는 것
- 큐브 화면: 시드 지형 27슬롯(`TerrainField`: 상자 겉 3칸은 항상 빈 공간, 지면 깊이 3~10칸, 지붕 있는 동굴), 층 드래그·키 회전, 시작 빛 월드 좌표 고정, 탐험 시작 뒤 시드 잠금.
- 슬롯 클릭 → 줌인 → 확대 화면(`DetailSurface` 가 큐브와 같은 복셀을 1칸=1블록으로 읽음, 걷기·메시는 열의 가장 바깥 고체 높이 사용, 슬롯 한 변 88칸(WorldSelectView.SlotCells)·면 264블록, 카메라 반높이 기본 10).
- 플레이어 조작 시험 씬 `PlayerTestScene`, 아트 후보 `Assets/03.Art/`(`DioramaSkin`은 `DioramaTestView` 필요, 새 지형에는 미연결).

## 2. 마지막 검사 (이 컴퓨터에는 Unity 6000.3.22f1 이 없다)
| 검사 | 결과 | 비고 |
|---|---|---|
| `tools\verify-logic.ps1` (dotnet, Unity 러너 아님) | PASS 91/91, 필수 케이스 전부 | 2026-12-08, 코드 분리·T1 삭제 직후 |
| `tools\check-view-compile.ps1` (뷰 코드 컴파일, 실행 아님) | PASS 오류 0 | UnityEngine.Modules 2021.3 + 입력 스텁, 어셈블리 경계 포함 |
| `tools\verify.ps1 -Batch` (Unity EditMode) | **미실행** (Unity 없음) | 마지막 Unity 통과: total=92 passed=92, `production/evidence/20261208-180708-t9-green` (그 뒤 코드 바뀜) |

Unity 가 있는 컴퓨터에서 먼저: `verify.ps1 -Batch` → `WorldSelectScene` Play(회전·드래그·확대·복귀·HUD 버튼) → 콘솔 오류 확인. 새 파일의 `.meta` 는 Unity 가 만든다(커밋에 함께).

## 3. 진행 중: 지형 구조 개편 (디렉터 결정 2026-12-08)
- **결정**: 큐브와 확대 화면이 **하나의 3D 복셀 데이터**를 읽는다(확대 전용 높이 지도 폐기). 이유: 높이 지도로는 동굴 속·지하·산 단면·모서리 넘기(PRD 5·6·8)를 못 한다.
- 단계: ① 확인 수단 완료 ② 데이터 모델 통일 **1차 완료**(`DetailSurface` = 같은 복셀 1:1, 보간·높이 지도 제거; 확대 메시·걷기는 아직 열 높이 기반이라 동굴 속은 안 보임 → 2차: 복셀 메시와 `DetailSurface.IsSolid` 로 걷기) ③ 코드 분리 완료 ④ 문서 정리 완료.
- 2차 남은 일: `DetailWorld` 를 `CubeTerrainRenderer` 같은 복셀 메시로(동굴 입구·속), `SlotExplorer` 걷기를 `DetailSurface.IsSolid` 로. Unity 에서 눈으로 확인 필요. 걷기 시간: 슬롯 16블록 ÷ 5/초 ≈ 3초(PRD "약 1분" 재결정 필요, PROVISIONAL).
- 삭제한 것: T1 코드(`HeightField`, `SlotLayout`, `TerrainGenerator`, `TerrainTests`). 지형 한 곳(`TerrainField`)만 남았다.
- 미리보기(`production/evidence/20261208-terrain-preview/`)가 보여 준 지형 문제(미수정): 노이즈가 한 옥타브·주기 22뿐이라 큰 면이 평평한 고원이고 언덕·능선이 없으며, 모서리에서 두 면이 동시에 파여 아래 모서리가 뾰족한 다리처럼 남는다. 다중 옥타브·모서리 처리가 필요(미리보기로 보며 조정).

## 4. 임시값 (모두 PROVISIONAL, PRD 에 올리지 않음)
| 위치 | 값 |
|---|---|
| `TerrainField` | 슬롯 88칸(월드 264, 뷰 설정; 테스트는 16), `MinRelief` 3, `MaxRelief` 10, 주기 22, 배율 1.7, 동굴 굵기 7000·지붕 2칸·입구 주기 12/기준 41000 |
| `DetailSurface` | 칸당 1블록(보간 없음). 모서리 띠 12칸 밖에서 한 칸 넘는 단차 10% 미만·두 칸 넘는 단차 2% 미만(테스트 기준) |
| `SlotExplorer` | 캐릭터 배율 0.6, 걷기 슬롯폭/30초(≈2.9블록/초), 화면 반높이 기본 60(최소 30, 최대 100, 도착 110, 카메라 거리 150·far 450, 줌 12/초) |
| `DetailWorld` | 구획 16, 나무 격자 9·45%, 꽃·바위 비율 |
| `CubeRig`·`CubeTerrainRenderer` | 조립 간격 1.05(슬롯 사이 홈), 이음매 색 어두운 갈색, 지면 두 겹 풀·꼭대기(깊이=최소) 바위 |
| `WorldSelectView`·`WorldSelectCamera`·`CubeDragController` | 줌 0.9초, 확대 크기 0.3, 도착 0.7초, 드래그 12px·슬롯 1.8칸당 90°, 벌려 보기 간격 2.4 |
| `StartLight` | 후보 칸 = 카메라(35.26°, 45°)에 보이는 면의 코어 아닌 19칸, 시험 시드 12345 |

## 5. 디렉터 확인 대기
- **삭제 보류**: ① `DioramaTestView`(약 840줄)·`DioramaTestScene`·`DioramaTestSceneBuilder` — `03.Art/DioramaSkin` 이 `[RequireComponent]` 로 요구함(아트 후보 작업과 함께 정리 여부 결정) ② `Assets/Assets/` 중첩 폴더(`KUBIKOS - World`, `ArtRef`, `PixelPipeline`; 코드는 옛 경로를 하드코딩 — 사용자 자산이라 이동·삭제는 별도 확인) ③ `DetailSurface`·`FaceWalker` 는 2단계에서 대체.
- 플레이어 후보 v4 외형·모션, 아트 후보(작은 큐브 소품) 채택 여부. 상세 군계·통로 알고리즘(T4)은 규칙 결정 필요.
- PRD §1 "슬롯 한 변을 걷는 시간 약 1분"은 새 구조에서 칸 수를 다시 정한다(현재 약 10초, 미정).

## 6. 알려진 문제
- Play 중 스크립트가 재컴파일되면 `OnGUI` NullReferenceException 반복(Play 재시작으로 해결, 미수정).
- 층을 돌려 어긋난 슬롯 경계는 완만한 비탈이 된다. 모서리 넘기·중력 전환·컷어웨이 없음. 동굴 속은 확대 화면에서 안 보인다(2단계 대상).
- Notion 현황 페이지(비공개 초안, 항목별) 링크는 보관본에 있다. 이번 개편·지형 수정 페이지는 아직 없다(Notion 미반영).

## 7. 승인된 비용 / 첫 명령
- 승인된 비용: 없음(유료 생성 미승인).
- Unity 없이: `powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify-logic.ps1`
- Unity 있음: `powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1 -Batch`
- 지형 모양 보기: `powershell -NoProfile -ExecutionPolicy Bypass -File tools\preview-terrain.ps1 -Seed 12345 -Cut`

## 8. Unity 확인 (2026-12-08, 이 컴퓨터에 Unity 6000.3.22f1 설치됨 `D:\6000.3.22f1`)
- 사용자의 에디터는 `D:\project-cube`(main, 포트 7800)이고 이 작업본(`지형문제-수정`)은 따로 열어야 한다(포트 7801). `unity cmd --port 7801 ...` 로 재컴파일·Play·캡처.
- 큐브 월드 뷰 캡처: `production/evidence/20261208-cube-seams/game4.png`(홈 3×3 보임, 컴파일 오류 0). 미해결: 윗면 전체가 평평한 바위색 고원, 아래 모서리가 다리처럼 뾰족, 허리가 잘록한 실루엣(지형 문제 §3).
- 확대 화면(상세 지면·카메라·캐릭터 크기)은 아직 Unity 에서 못 봤다.
- 슬롯 32칸으로 확대(디렉터 요청 "한 슬롯에 더 많은 지형"): 큐브 캡처 `production/evidence/20261208-cube-seams/slot32.png` — 3×3 격자·풀 표면·바위 군데군데로 큐브답게 보임, 오류 0. 확대 화면·로딩 시간은 아직 못 봤다.
- 슬롯 48칸으로 추가 확대: `production/evidence/20261208-cube-seams/slot48.png`(큐브 윤곽·격자 양호, 오류 0). 확대 화면·로딩 시간 미확인.
- 슬롯 88칸으로 확대: `production/evidence/20261208-cube-seams/slot88.png`(레퍼런스에 가까운 정육면체·격자, 오류 0). 생성 시간·확대 화면(면 264블록) 미측정.

## 9. 특수 지형: 산·에베레스트 (디렉터 요청 2026-12-09)
- 규칙(임시): 원본 바깥 슬롯 면 54개 중 약 1/4(시드 12345 는 12개)에 상자 밖으로 솟은 산, 그중 정확히 하나가 에베레스트(시드 12345: -x 면 가운데 슬롯 `(0,1,1)`, 슬롯 한 변의 70%=61칸, 눈 색은 에베레스트 위쪽 45%). 보통 산은 슬롯 변의 26%.
- 구현: `TerrainField.IsSolid` 가 상자 밖 칸도 답한다(`FaceMountainHeight`, `EverestHeight`, `MaxProtrusion`, `SurfaceDepthAt`, `IsMountainCell`). 층을 돌려도 산은 슬롯과 함께 움직이고 바깥을 향한다(`IsSolidInWorld` 확장). 큐브 렌더러·`DetailSurface`·`FaceWalker`(높이 한도)·카메라 맞춤이 산 높이를 포함.
- 검증: logic 101/101(산 8건: 에베레스트 1개·1/4 비율·꼭대기 높이·산 없는 면은 밖이 빔·이음매 없는 연결·회전 후 보존), 빨강 증거 `production/evidence/20261209-000338-logic-mountain-red`(컴파일 실패 → 구현 후 초록). Unity 큐브 캡처 `production/evidence/20261209-mountains/`(cube/everest3.png 등), 콘솔 오류 0.
- 임시값(PROVISIONAL): 높이 26%/70%, 반지름 38%/44%, 눈 55%, 산 비율 1/4, 능선 노이즈 주기 9·4.
- 미검증: 확대 화면(산 위 걷기·카메라), 층 회전 후 눈으로 확인, 로딩 시간.
- 알려진 한계: 기본 시점에서는 에베레스트가 -x 면(가려진 쪽)이라 안 보인다. 산 밑 동굴 지붕은 상자 겉 아래부터 센다. 산 비탈은 가파라서 한 칸 넘는 단차가 많다(걷기 어려움).

## 10. 확대 화면 다채롭게 (디렉터 결정 2026-12-09)
- **결정 변경**: 큐브 화면과 확대 화면은 장식까지 일치할 필요가 없다. 큐브는 포인트(산·큰 특징)만 보이고 나머지는 생략, 확대 화면이 더 다채롭다. (지형 높이·산은 여전히 같은 복셀 데이터, 장식·지대는 확대 전용.)
- 구현: 순수 로직 `DetailScatter`(지대 6종: 초원·숲·꽃밭·바위밭·단풍·벚꽃, 나무 5종, 장식 7종, 원본 칸 좌표 기반이라 슬롯과 함께 움직임) + `DetailWorld` 연결(지대별 땅 색, 소나무·키 큰 나무·단풍·벚꽃 나무, 버섯·키 큰 풀·덤불·통나무·바위, 에베레스트 눈). logic 107/107(6건 추가, 빨강 증거 `20261209-001850-logic-scatter-red`), 캡처 `production/evidence/20261209-mountains/ingame6.png`(지대별 색 구분 확인), 콘솔 오류 0.
- 미해결: 큰 바위판(높은 땅)이 여전히 넓고 단조롭다. 큐브 쪽 장식 생략은 아직 안 했다(지금 큐브는 지형 전체를 그대로 그림). 걷기·충돌·로딩 속도 미확인.
- 임시값(PROVISIONAL): `DetailScatter` 지대 크기 48칸, 나무 확률(초원 10·숲 85·꽃밭 6·바위밭 4·단풍 60·벚꽃 60%), 장식 확률표, 나무 격자 6.

## 11. 병합 메모 (2026-12-09, `main` ← 이 브랜치)
- `main` 에 다른 세션이 먼저 넣은 **별도 산 지형 구현**(`ProtrusionAt`, `IsSolidExtended`, `SlotCellMapper.…Extended`, 낮은 땅+언덕−산 노이즈, `MaxRelief` 8)이 있었다. 이 브랜치의 구현(공기 여백 + 슬롯 면 1/4 산 + 에베레스트, 디렉터 최신 요청)과 겹쳐서 **지형 파일은 이 브랜치 쪽을 채택**했다. 그 구현의 설명·증거는 `production/archive/state-from-main-before-merge-20261209.md` 와 `production/evidence/*-mountain-*`, `*-peaks-*` 에 남아 있다(코드는 git 기록 `458a297`).
- `main` 의 플레이어 시트 연결(`PlayerSheet` 56px, `SlotExplorer` 의 `playerSheet`·`_playerSheet`, `PlayerController` 크기 조정, `verify.ps1` Unity 경로 탐색)은 그대로 합쳤다.

## 슬라임 전투 (2026-12-09, 브랜치 `slime-combat`, 별도 worktree `../UnityPluginTest-slime`, 커밋 안 함)
- 기능: 평원 슬라임 + 일반 적 공통 전투 사이클. 시험 씬 `Assets/01.Scenes/SlimeCombatTestScene.unity` (WASD 이동, 좌클릭 공격, 우클릭 대시, R 다시 시작). 씬 재생성 메뉴 `CUBE/Build SlimeCombatTestScene`.
- 검증: 빨강 `production/evidence/20261209-101518-logic-slime-red`(127 중 19 실패), `20261209-102331-logic-slime-longframe-red`(128 중 1 실패) → logic 128/128 → Unity `verify.ps1 -Batch` 종료 0, total=128 passed=128 `production/evidence/20261209-103033-project`.
- Play 확인(Input System 이벤트 주입, 콘솔 오류 0): `production/evidence/20261209-slime/` 로그·캡처·`pose-sheet.png`, 드라이버 `driver/`.
- PROVISIONAL: 슬라임 체력 5, 배회 0.8·접근 2.4m/s, 감지 4m·놓침 6.5m, 접근 정지 1.6m, 예고 시작 2.2m, 예고 0.7s, 도약 2.8m/0.38s/높이 0.8, 회복 1.1s, 몸 반지름 0.55. 플레이어 체력 5, 공격 피해 1·거리 1.3m·반각 70°, 반지름 0.35.
- 미검증/미정: 사람 손의 조작감, 다른 해상도, 빌드 실행, 지형·벽, 슬라임 여러 마리. 플레이어↔슬라임 몸 충돌 없음. 대시 중 무적 여부 미정(지금은 맞음).
- 병합 주의: `main` 작업본에 커밋 안 된 `tools/required-tests.txt`·`production/state.md` 변경이 있어, 합칠 때 두 파일은 양쪽 내용을 남긴다.
- Notion(비공개 초안): https://app.notion.com/p/431e0826c84c818a8e68e09169b62a14
- **2D 외형 추가(디렉터 결정 2026-12-09: 4방향 + 바닥 화살표, 3D 복셀 외형은 보존)**: 시험 씬에서 `V` 로 전환(시작은 2D). 도트 생성기 `production/art-candidates/slime/gen/slime_gen.lua` → `Assets/03.Art/Slime/*.png`. 2D·3D 모두 **후보**(채택 미정, 디렉터는 3D 제작 후 복셀화도 고민 중).
- 2D 검증: 빨강 `production/evidence/20261209-103605-logic-slime2d-red`(137 중 8 실패) → Unity `verify.ps1 -Batch` 종료 0, total=137 passed=137 `production/evidence/20261209-104017-project`. Play·캡처 `production/evidence/20261209-slime2d/`(`sheet-telegraph.png`, `sheet-other.png`).
- **씨앗꽃 추가(디렉터 결정 2026-12-09: 원거리형, 날아가던 씨앗은 꽃이 죽어도 계속 날아감)**: 같은 시험 씬 화면 왼쪽. `FlowerActor` + `SeedShot`/`Projectile`, 2D 도트만(3D 없음, **후보**). 공통 사이클에 후퇴(`RetreatDistance`, 슬라임은 0)와 발사체를 추가. 생성기 `production/art-candidates/flower/gen/flower_gen.lua`.
- 씨앗꽃 검증: 빨강 `production/evidence/20261209-104649-logic-flower-red`(151 중 12 실패) → logic 151/151 `20261209-104853-logic-flower` → Unity `verify.ps1 -Batch` 종료 0, total=151 passed=151 `production/evidence/20261209-105332-project`. Play·캡처 `production/evidence/20261209-flower/`(`sheet-cycle.png`, `sheet-directions.png`, `slime-regression/`). 콘솔 오류 0.
- 씨앗꽃 PROVISIONAL: 체력 3, 배회 0.5·접근 1.8m/s, 감지 6m·놓침 8.5m, 후퇴 거리 2.2m·최대 0.8s, 예고 시작 4.5m, 예고 0.8s, 씨앗 7m/s·사거리 6.5m·반지름 0.2, 뱉기 0.25s, 회복 1.4s, 몸 반지름 0.4.
- 씨앗꽃 미검증/미정: 사람 손의 조작감, 다른 해상도, 빌드, 지형·벽(씨앗이 지형을 통과), 여러 마리. 적끼리·플레이어와 몸 충돌 없음(플레이어가 꽃을 통과). 대시 무적 미정.
- 씨앗꽃 Notion(비공개 초안): https://app.notion.com/p/431e0826c84c815aa6dffdd51c11a250
- **씨앗 쳐내기 + WASD 대시(디렉터 결정 2026-12-09)**: 공격의 타격 프레임~다음 프레임에 부채꼴(1.3m·반각 70°)에 든 씨앗은 사라진다(튕겨 나가는 표시, 반사 피해 없음). 대시는 커서가 아니라 WASD, 입력이 없으면 바라보는 방향(`PlayerMotion`·`PlayerController` 수정 — 기존 플레이어 파일이라 `main` 병합 때 함께 반영된다). 공격 조준은 그대로 커서.
- 검증: 빨강 `production/evidence/20261209-105859-logic-deflect-dash-red`(157 중 4 실패) → Unity `verify.ps1 -Batch` 종료 0, total=157 passed=157 `production/evidence/20261209-110046-project`. Play·캡처 `production/evidence/20261209-deflect-dash/`. PROVISIONAL: 쳐내기 프레임 2~3(씨앗이 약 1.8~3.5m 일 때 누르면 성공).
- **나뭇가지 장착·휘두르기(디렉터 요청 2026-12-09)**: 시험 씬 시작 위치 아래의 가지를 `E` 로 줍는다(`R` 은 맨손으로 초기화). 8방향 시트 `weapon_branch_swing.png`·궤적 `swing_arc.png`(`production/art-candidates/weapon/branch/gen/branch_swing_gen.lua`), 손 위치·각도는 `PlayerWeaponView`. 채택 원본 `weapon_branch.png`(+meta)는 `main` 작업본의 것을 그대로 복사했다(동일 파일). 맨 손 시트·`PlayerController` 는 바꾸지 않았다.
- 검증: 빨강 `production/evidence/20261209-110731-logic-weapon-red`(163 중 3 실패) → Unity `verify.ps1 -Batch` 종료 0, total=163 passed=163 `production/evidence/20261209-111044-project`. Play·캡처 `production/evidence/20261209-weapon/`(`sheet-frames.png` 4방향×7자세, `sheet-play.png`), 2.1m 에서 맨손은 빗나가고 가지는 명중. 콘솔 오류 0.
- PROVISIONAL: 맨손 1.3m/70°/피해 1, 나뭇가지 1.8m/80°/피해 1, 줍기 거리 1.2m, 줍기 키 E. 미정: 내구도·소모, 내려놓기, 가지 전용 속도. 무기 손 위치는 현재 플레이어 시트 기준(시트가 바뀌면 다시 잰다).
- 나뭇가지 Notion(비공개 초안): https://app.notion.com/p/431e0826c84c81798f82cbfd81580042
