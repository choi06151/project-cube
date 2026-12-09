# 작업 상태 / 인계 (새 세션은 여기서 재개)

갱신: 2026-12-08 · 이 파일은 **현재 상태만** 적는다(한 화면 분량 유지). 과거 기록은 `production/archive/state-history-20261208.md`.
코드 구조는 `docs/architecture.md`, 규칙은 `AGENTS.md`·`docs/PRD-prototype.md`, 디렉터 결정은 `docs/harness/director-notes.md`.

## 1. 지금 되는 것
- 큐브 화면: 시드 지형 27슬롯(`TerrainField`: 상자 겉 3칸은 항상 빈 공간, 지면 깊이 3~25칸(슬롯 88 기준), 슬롯별 지형 성격 험함 13·완만 13, 지붕 있는 동굴), 층 드래그·키 회전, 시작 빛 월드 좌표 고정, 탐험 시작 뒤 시드 잠금.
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
| `TerrainField` | 슬롯 88칸(월드 264, 뷰 설정; 테스트는 16), `MinRelief` 3, `MaxRelief` 3+max(7, 슬롯의 25%), 완만 주기 60%·20%, 험함 주기 35%·비탈 30%, 3단 단구, 경계 섞임 폭 ±25%, 동굴 굵기 7000·지붕 2칸·입구 주기 12/기준 41000 |
| `DetailSurface` | 칸당 1블록(보간 없음). 모서리 띠 12칸 밖에서 한 칸 넘는 단차 10% 미만·두 칸 넘는 단차 2% 미만(테스트 기준) |
| `SlotExplorer` | 캐릭터 배율 1, 걷기 슬롯폭/30초(≈2.9블록/초), 화면 반높이 기본 10(최소 6, 최대 60, 도착 22, 카메라 거리 150·far 450, 줌 12/초) |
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

## 12. 슬롯별 지형 성격 (디렉터 결정 2026-12-09)
- **결정**: 험한 지형과 완만한 지형을 슬롯마다 섞는다(PRD 반영). 지금은 군계 없이 지형만.
- 구현: `SlotTerrainStyle`, `TerrainField.StyleOfSlot`(바깥 26슬롯 중 험함 13, 면마다 둘 다 있음). 지면 깊이는 큐브 중심에서 표면에 비춘 점으로 읽는다. 바위색은 두 화면 모두 산에만, 확대 화면 절벽 옆면(낙차 3칸 이상)은 돌 색.
- 검증: 실패 증거 `production/evidence/20261209-093439-logic-slotstyle-red` → logic 111/111 `20261209-093617-logic-slotstyle` → Unity `verify.ps1 -Batch` 종료 0, total=111 passed=111 `20261209-093629-project`(그 뒤 바뀐 것은 `DetailWorld` 색 한 줄, 에디터 컴파일·콘솔 오류 0). 캡처 `production/evidence/20261209-slotstyle/`(cube, ingame-rugged, ingame-gentle).
- 옛 테스트 변경: 이웃 단차 1 이하 검사는 성격별 검사로 대체, `DetailSurfaceTests` 단차 상한 10%·5% → 1/7·1/12.
- 눈으로 본 한계: 큐브 윗면에서는 험한 슬롯이 잘 구별되지 않음(절벽 옆면 색이 두 화면에서 다름: 큐브는 흙·돌, 확대는 바위). 확대 화면 면 끝에 큰 낭떠러지 벽(모서리 넘기 미구현). 캡처에서 캐릭터가 안 보임(원인 미확인).
- 미검증: 직접 걸어 보기(절벽 길찾기·카메라 가림), 층 회전 뒤 모습, 로딩 시간.
- Notion(비공개 초안): https://app.notion.com/p/431e0826c84c8124883adbcd2067339a

## 13. 월드 뷰 지형 색·명암 (디렉터 요청 2026-12-09)
- 풀밭의 1~2칸 단차는 윗면과 같은 색·법선(등고선 제거), 가까운 녹색 3단. 낙차 3칸 이상은 턱 선(윗면 가장자리 2칸 포함)+바위 벽. 지면보다 3칸 이상 깊은 빈칸만 동굴 그림자. 실시간 그림자 받기 끔. 적용 파일 `CubeTerrainRenderer` 만(확대 화면 미적용).
- 증거: `production/evidence/20261209-worldview-calm/cube2.png`(콘솔 오류 0), 전: `20261209-slotstyle/cube.png`.
- 임시값(PROVISIONAL): `CliffDrop` 3, `LipDepth` 2, `CaveShadowDepth` 3, 팔레트.
- 남은 것: 산 비탈의 줄무늬, 확대 화면에 같은 원칙 적용 여부(디렉터 결정), 층 회전 뒤 눈 확인.

## 14. 시작 빛 이펙트 (디렉터 요청 2026-12-09)
- 노란 구 → pixelfx 로 만든 **큰 정사각형 1개** 테두리 + 네 변의 빛 커튼(처음 3×3 → 디렉터 지시로 1×1). 지면 높이에 맞춘 평평한 사각형, 점광원은 약하게 유지.
- 파일: `StartLightView.cs`, `WorldSelectView.cs`(호출 한 줄), `Assets/03.Art/Resources/StartLight/`(시트 2장 + `StartLightGlow.shader`), 이펙트 원본 `tools/pixelfx/`(`../pixelfx/src/fx/cube/` 에 두고 `render.mjs --sheet`).
- 검증: `verify.ps1 -Batch` 종료 0, total=111 passed=111 `production/evidence/20261209-102119-project`, 콘솔 오류 0. 캡처 `production/evidence/20261209-startlight-grid/flat-seed12345.png`(옆면), `flat-topface.png`(윗면; 실행 중 빛 칸만 바꿔 찍음, HUD 시드 표시는 12345).
- 임시값(PROVISIONAL): `Segments` 24, `Lift` 0.025, `CurtainHeight` 0.34, 높이 = 면 표본의 75% 지점(상자 겉 이하), 팔레트·2초 맥동 12fps.
- 남은 것: 큐브 모서리가 깎인 슬롯(시드 12345)에서는 사각형이 일부 허공에 뜨고 산이 가운데를 뚫는다. 층 회전·벌려 보기·클릭 진입은 직접 조작 미확인. 빌드에서의 셰이더 포함 미확인.
- Notion(비공개 초안): https://app.notion.com/p/431e0826c84c81e681a7ece7d52f407d
- 수정(2026-12-09, 디렉터 요청 "허공에 뜨지 않게, 땅에 박고 오라로 알아보게"): 사각형은 슬롯의 0.86 크기, 바닥판은 지면 표본 10% 높이에 묻고, 커튼 밑동은 실제 지면을 따라 올라온다(높이 0.55, Lift 0.015). 위 임시값의 CurtainHeight·75% 높이를 대체. 에디터 컴파일·콘솔 오류 0, 캡처 `production/evidence/20261209-startlight-grid/aura-seed12345.png`, `aura-topface.png`. 이 수정 뒤 `-Batch` 미실행(다른 세션이 지형·테스트를 수정 중; 끝난 뒤 `verify.ps1 -Batch`).
- 수정 2 (2026-12-09, 디렉터 요청 "굴곡이 있어도 반듯하게, 격자 크기에 맞게"): 지형을 따라가지 않는 평평한 정사각형, 한 변 = 슬롯 1칸, 면 표본 25% 높이에 묻고 네 벽이 상자 겉 위 0.3 까지 올라온다(직전 항목의 0.86·지면 추종 대체). `verify.ps1 -Batch` 종료 0, total=112 passed=112 `production/evidence/20261209-103436-project`, 콘솔 오류 0. 캡처 `production/evidence/20261209-startlight-grid/straight-seed12345.png`, `straight-topface.png`. 남은 것: 모서리가 깎인 옆면 슬롯은 사각형 한쪽이 지형 밖에 보인다.
- 수정 3 (2026-12-09, 디렉터 질문 "대지 모양만 따올 수 없나"): 바닥·빛 벽을 남은 대지 모양(`Cells` 44, 테두리에서 이어진 빈칸 = 깎인 곳)으로 만든다. `check-view-compile` PASS. **Unity 화면 캡처·콘솔·`-Batch` 미확인**(에디터 7800 연결 끊김, 다른 세션과 사용 조율 중). 재검증: 에디터에서 Play → 캡처, `verify.ps1 -Batch`.
- 수정 3 확인: 바닥 높이보다 0.06(`CarvedDrop`) 넘게 낮은 칸도 깎인 곳으로 본다. Unity 캡처 `production/evidence/20261209-startlight-grid/mask2-seed12345.png`, `mask2-topface.png`, `verify.ps1 -Batch` 종료 0 total=112 passed=112 `production/evidence/20261209-104228-project`. 콘솔 오류 2건은 CLI 명령 이름 오타(게임 코드 아님). 원본 에디터는 10:35 크래시(D3D12, 다른 세션 확인) 뒤 다시 열었다.
- 수정 4 (2026-12-09, 디렉터 요청 "격자선도 이펙트 선 색으로"): `CubeTerrainRenderer` 이음매 색을 (1.00, 0.76, 0.20) + Unlit 으로(§4 의 "어두운 갈색" 대체, PROVISIONAL). 오라는 선택된 땅에만. 콘솔 오류 0, `verify.ps1 -Batch` 종료 0 total=112 passed=112 `production/evidence/20261209-104547-project`, 캡처 `production/evidence/20261209-startlight-grid/gridcolor-seed12345.png`, `gridcolor-topface.png`.

## 15. 능선·골짜기 지형과 블록 재질 (디렉터 요청 2026-12-09, 13절 색 변경은 원복함)
- 지형: 슬롯 중심 원뿔 산을 없애고, 시드의 노이즈 등고선이 긴 능선과 그 옆 골짜기가 된다(`TerrainField`). 에베레스트는 능선 위 최고봉 1개. "슬롯 면 1/4 산" 규칙은 폐기. 험함/완만 성격은 유지.
- 색: 확대 화면은 풀 윗면(높이 단계별 명암)·흙 옆면·돌. 전체 큐브는 높이별 녹색, 1칸 옆면은 풀색, 2칸 이상 드러난 곳만 흙.
- 검증: 실패 `production/evidence/20261209-102426-logic-ridges-red` → logic 112/112 → Unity `-Batch` 112/112 `20261209-103904-project`. 캡처 `production/evidence/20261209-ridges/` (before-cube → after2-cube, before/after-detail-88-132). 콘솔 오류 0.
- 임시값(PROVISIONAL, 비교용): 능선 주기 슬롯x2, 능선 높이 30%, 완만 배율 0.4, 골짜기 깊이 11%, 능선/골짜기 폭 4500/5500(간격 8500), 단 9%, 바위선 18%, 흙 깊이 3, 팔레트(`CubeTerrainRenderer`, `DetailWorld`).
- 에디터 크래시 1회(10:35, D3D12 GfxTaskExecutor, Play 진입 직후, `Crash_2026-12-09_013512500`): 원인 미확정. 이후 복사본 에디터에서 1회 Play 정상.
- 화면 확인용 복사본 `..\UnityPluginTest-terrain`(별도 에디터). 원본이 기준이다.
- 미검증: 층 회전 뒤 눈 확인, 직접 걷기, 로딩 시간.

## 16. 큐브 틈과 흰 빛 장막 (디렉터 요청 2026-12-09, 14항의 노란색·격자선 색 대체)
- 요청: 격자는 선이 아니라 실제로 파인 틈, 장막이 틈 깊숙이 박힌 느낌, 흰색. 시작 위치 표시는 다른 느낌이어도 됨.
- 구현: `SeamVeilView`(새 파일, 슬롯 자식 → 층 회전을 따라감), `CubeRig.AssembledSpacing` 1.05→1.12, 틈 안쪽 벽 어두운 남색(Unlit), 시작 빛은 흰색 바닥 빛 + 더 높은 빛줄기(`AuraTop` 0.45). 시트 `seam-veil.png`, 원본 `tools/pixelfx/seam-veil.js`.
- 임시값(PROVISIONAL): 간격 1.12, 장막 깊이 0.2·높이 0.13·표본 2칸, 벽 색 (0.16, 0.18, 0.27).
- 검증: `verify.ps1 -Batch` 종료 0 total=112 passed=112 `production/evidence/20261209-105114-project`, 콘솔 오류 0. 캡처 `production/evidence/20261209-startlight-grid/veil-seed12345.png`, `veil-topface.png`, `veil-rotated.png`, `veil-exploded.png`.
- 남은 것: 층을 돌려 높이가 어긋난 경계는 흰 띠가 넓게 보임. 벌려 보기에서는 장막이 조각 테두리처럼 보임. 마우스 드래그 회전·슬롯 클릭 진입은 직접 조작 미확인.
- 16 수정 (2026-12-09, 디렉터 요청 "검은 선 삭제, 틈 좁히기, 지형 따라 선이 그려지는 느낌 없애기"): 틈 벽의 어두운 색 삭제(풀색), 간격 1.08, `SeamVeilView` 는 지형을 읽지 않는 곧은 판(깊이 0.3, 높이 0.14), 시작 빛의 밑선·바닥 테두리 제거. 시트 색이 회색이던 버그 수정(임포트 sRGB 끔 + 셰이더에서 색 복원 후 Linear 변환). `verify.ps1 -Batch` 종료 0 total=112 passed=112 `production/evidence/20261209-105656-project`, 콘솔 오류 0, 캡처 `production/evidence/20261209-startlight-grid/pillar3-seed12345.png`, `pillar3-topface.png`. 미확인: 층 회전·벌려 보기(이 변경 뒤).

## 주무기 아트: 나뭇가지 (디렉터 채택 2026-12-09, A안, "제작만")
- 에셋: `Assets/03.Art/Weapons/weapon_branch.png`(32×32, Point·무압축, PPU 28, pivot=쥐는 점 (9,23) 좌상단 기준). 원본·생성기·비교: `production/art-candidates/weapon/branch/`.
- 게임에는 연결하지 않았다(코드·씬 변경 없음). 4방향 쥔 모습·휘두르기 동작은 만들지 않았다.

## 17. 확대 화면 카메라 가까이 (디렉터 요청 2026-12-09)
- `SlotExplorer`: 반높이 60→10, 최소 6·최대 60·도착 22, 캐릭터 배율 0.6→1 (PROVISIONAL, 4절 표 갱신).
- 검증: `verify.ps1 -Batch` 종료 0 total=112 passed=112 `production/evidence/20261209-105951-project`, 콘솔 오류 0. 캡처 `production/evidence/20261209-detail-camera/` (before-60 → after-10-slot6).
- 남은 것: 시작 지점이 높은 지형 뒤면 흐린 실루엣만 보인다(시드 12345 윗면 가운데 슬롯, 11~13칸 앞 지형이 가림). 직접 걷기·Q/E 줌 체감은 미확인(Play 에서 확인). 작은 조정이라 Notion 페이지는 만들지 않음.
- 16 수정 2 (2026-12-09, 디렉터 요청 "격자 빛 줄이기, 시작 위치 빛기둥 없애고 땅 글로우만"): `SeamVeilView` 높이 0.06·세기 0.55. `StartLightView` 는 지면을 따라 씌운 테두리 없는 글로우만(세기 1.05, 점광원 0.2±0.1). `start-grid-curtain` 시트·원본 삭제. `verify.ps1 -Batch` 종료 0 total=112 passed=112 `production/evidence/20261209-110112-project`, 콘솔 오류 0, 캡처 `production/evidence/20261209-startlight-grid/calm3-seed12345.png`, `calm3-topface.png`.

## 18. 지형 큐브를 작게: 나무·장식·캐릭터 2배 (디렉터 요청 2026-12-09)
- 요청: 지형 한 칸에 비해 나무가 작다. 나무 느낌은 유지하고 지형 큐브를 작게.
- 구현: 지형 데이터·슬롯 88칸은 그대로, `DetailWorld.PropScale` 2(나무·장식·줄기 충돌), 캐릭터 2블록, 화면 반높이 20(최소 12, 최대 60, 도착 44, 줌 24/초). 17절·4절의 카메라 수치를 대체(PROVISIONAL).
- 검증: `verify.ps1 -Batch` 종료 0 total=112 passed=112 `production/evidence/20261209-110556-project`, 콘솔 오류 0. 캡처 `production/evidence/20261209-detail-camera/propscale2-walk.png`.
- 남은 것: 걷기 속도는 블록 기준 그대로라 화면·캐릭터 대비 절반으로 느림(디렉터 확인). 슬롯이 캐릭터 대비 절반 크기로 느껴짐. 시작 지점이 나무·지형 뒤일 수 있음. 직접 걷기 미확인.
- 후속(2026-12-09, 디렉터 지시 "걷기 2배"): `SlotCrossSeconds` 30→15(≈5.9블록/초). 4절·18절의 걷기 속도 항목을 대체.
- 걷기 2배 검증: `verify.ps1 -Batch` 종료 0 total=112 passed=112 `production/evidence/20261209-110930-project`(그 전 1회는 다른 세션의 배치와 겹쳐 복사 단계 robocopy 11 로 실패, 테스트 실패 아님). 체감은 직접 걷기로 확인 필요.

### §16 추가: 시작 위치 표시 다시 붙임 (2026-12-09)
- 디렉터: 땅 글로우·점광원을 "일단 다 끄고 처음부터" → 이어서 "시작위치 땅이 은은하게 빛나게하는거만".
- 구현: 지형 메시를 한 번 더 그리고 `StartGroundGlow.shader` 가 빛 칸(월드 좌표) 안의 지면만 밝힌다. 점광원·시트·덧댄 메시 없음.
- 변경: `StartLightView.cs`(재작성), `WorldSelectView.cs`, `CubeTerrainRenderer.cs`(`MeshOf`), `Assets/03.Art/Resources/StartLight/StartGroundGlow.shader`(+meta).
- 임시값(PROVISIONAL): 밝기 0.42 ± 0.12, 주기 2.4초, 깊이 0.3, 가장자리 페이드 0.3~0.5.
- 검증: view-compile PASS, 콘솔 오류 0, `verify.ps1 -Batch` exit 0 total=112 passed=112 (`production/evidence/20261209-111113-project`).
- 캡처: `production/evidence/20261209-startlight-grid/ground1-seed12345.png`, `ground1-topface.png`.
- 미검증: 층 회전·벌리기 중 모습, 슬롯 진입 후 복귀, 플레이어 빌드의 셰이더 포함(Resources). Play 로 눈으로 확인.
- 이제 안 쓰는 파일(삭제는 디렉터 결정): `Resources/StartLight/start-grid-floor.png`, `tools/pixelfx/start-grid-floor.js`.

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

## 19. `slime-combat` → `main` 병합 (2026-12-09, 디렉터 요청)
- 위 "슬라임 전투" 절의 "커밋 안 함"·"병합 주의"는 이 병합으로 해소됐다. 충돌은 `state.md`·`required-tests.txt` 두 곳이며 양쪽 내용을 남겼다.
- 병합 결과 검증: logic 168/168 `production/evidence/20261209-111424-logic-merge-slime`, view-compile PASS, `verify.ps1 -Batch` 종료 0 total=168 passed=168 failed=0 `production/evidence/20261209-111436-project`.
- 미검증: 병합 뒤 Play 화면·콘솔(원본 에디터가 닫혀 있음). 재검증: `WorldSelectScene`, `SlimeCombatTestScene` 을 Play.
- 원격 푸시는 하지 않았다.
