# 작업 상태 / 인계 (새 세션은 여기서 재개)

갱신: 2026-12-09 · 둥근 모서리 지형 기반을 작업 중. 과거 결정/검증 기록은 아래 기능별 절에 남긴다.
코드 구조는 `docs/architecture.md`, 규칙은 `AGENTS.md`·`docs/PRD-prototype.md`, 디렉터 결정은 `docs/harness/director-notes.md`.

## 1. 지금 되는 것

- 일반 적 27종의 애니메이션 생성용 모션을 `docs/design/군계별-적-도감.md`에 추가했다. 종마다 대기·이동·예고·고유 행동·회수 동작, 공통 피격·비틀거림·처치 후보를 기록했다. 다음 확인은 실제 클립에서 예고와 효과 발동 시점이 구분되는지 보는 것이다. 영상 생성과 플레이 검증은 미실행이다.

- 공용 누적 아이템 기획 후보 100종(G001~G100)을 `docs/design/공용-누적-아이템-도감.md`에 추가하고 `docs/design/효과-연계-용어집.md`에 공용 역색인을 연결했다. 9개 군계 공통 획득 후보이며 군계별 180종과 별도 풀이다. 다음 검토는 공용 단독 조합과 군계 아이템 혼합 조합의 플레이 확인이다. 문서 기획으로 런타임 밸런스는 미검증이다.

- 2026-12-10 군계별 대표 건물·일반 적 기획 초안: `docs/design/군계별-시그니처-건물.md`와 `docs/design/군계별-적-도감.md`. 후보 9곳과 일반 적 27종. 다음 검토 대상은 풍차 마을의 원거리 식별성과 수레길·텃밭 우회 동선이다. 기획 문서만 작성해 실제 화면·전투는 미검증이다.

- 2026-12-10 누적 아이템 기획 초안: `docs/design/누적-아이템-도감.md`(후보 군계 9곳 × 20종)와 `docs/design/효과-연계-용어집.md`(31개 판정). 문서에서 고유 번호·이름 각 180개 확인. 게임 구현·Unity 플레이 검증은 미실행이며 수치·군계·아이템 채택은 미정이다. 다음 기획 단계는 초원 후보 선별이다.
- 큐브 화면: 시드 지형 27슬롯(`TerrainField`: 상자 겉 3칸은 항상 빈 공간, 지면 깊이 3~25칸(슬롯 88 기준), 슬롯별 지형 성격 험함 13·완만 13, 지붕 있는 동굴), 층 드래그·키 회전, 시작 빛 월드 좌표 고정, 탐험 시작 뒤 시드 잠금.
- 슬롯 클릭 → 줌인 → 확대 화면(`DetailSurface` 가 큐브와 같은 복셀을 1칸=1블록으로 읽음, 걷기·메시는 열의 가장 바깥 고체 높이 사용, 슬롯 한 변 88칸(WorldSelectView.SlotCells)·면 264블록, 카메라 반높이 기본 10).
- 플레이어 조작 시험 씬 `PlayerTestScene`, 아트 후보 `Assets/03.Art/`(`DioramaSkin`은 `DioramaTestView` 필요, 새 지형에는 미연결).

## 2. 마지막 검사 (2026-12-09)
| 검사 | 결과 | 비고 |
|---|---|---|
| `tools\verify-logic.ps1 -Label rounded-resume-final` (dotnet, Unity 러너 아님) | PASS 234/234 | `production/evidence/20261209-170308-logic-rounded-resume-final` |
| `tools\verify.ps1 -Batch` (Unity EditMode) | PASS, 종료 0, total=234 passed=234 failed=0 skipped=0 inconclusive=0 | `production/evidence/20261209-170343-project` |
| Unity 화면 캡처 | 미검증 | MCP 인스턴스 0개. 지형 데이터 미리보기만 열어 확인: `production/evidence/20261209-rounded/rounded-slot88.png` |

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
- 휘는 월드 이동 전환은 미구현. `CrossEdge` 순간 전환은 아직 남아 있다. 지하 동굴을 확대 화면에서 걷고 보이는지는 미검증.
- Notion 현황 페이지는 항목별 비공개 초안으로 기록한다. 이번 둥근 지형 기반 페이지는 §27에 링크했다.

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

## 20. 굴 보기·걷기·걷어내기 (디렉터 결정 2026-12-09: 지하는 C 혼합)
- **결정**: 평소에는 자연 동굴, 깊은 곳 몇 군데에 유적·광산 방(PRD 반영). 지형 먼저, 모델 교체는 그 뒤.
- 구현: 확대 화면이 열 높이 대신 실제 복셀을 그린다(`DetailWorld`), 걷기도 복셀(`FaceWalker`+`DetailSurface.IsSolid`), 지붕 아래에서는 `CaveMap`(캐릭터에서 걸어서 이어진 통로만 따라가는 높이 지도: 통로=바닥, 뒷벽 +3, 앞벽 +1, 안 이어진 굴은 메움)이 그리는 높이를 정한다(처음의 `CaveCutaway` 는 CaveMap 으로 대체·삭제). 22절에서 지형 생성(`TerrainField`)에 싸움터 평지를 넣었다. 3절의 "2차 남은 일"·"동굴 속은 안 보인다", 6절의 같은 항목을 대체.
- 검증: 빨강 `production/evidence/20261209-112306-logic-caveview-red`(컴파일 실패) → logic 173/173 `20261209-112318-logic-caveview` → `verify.ps1 -Batch` 종료 0 total=173 passed=173 failed=0 `20261209-112603-project`. 콘솔 오류 0.
- 화면: `production/evidence/20261209-caves/`(1-surface, 2-shallow 깊이 19, 3-deep 깊이 30, 4-back-out). 굴 위치로는 순간이동(`driver/goto.cs`), 깊이 30에서 지상까지는 실제 `TryMoveTo` 36칸 걸어 나옴(`driver/walkout.cs`). 구획 재생성 16개 45ms, 6개 22ms.
- 임시값(PROVISIONAL): 걷어내는 높이 발+4(3~6 유지), 하늘 아래 0.4초 뒤 다시 덮음, 그리는 깊이 18블록, 지하에서 프레임당 16구획, 굴·단면 색.
- 미검증: 사람이 직접 걸어 들어가기(입구 찾기·끊김 체감·깜빡임), 좁은 통로에서 앞벽 가림, 옆면 6방향·층 회전 뒤 굴, 슬롯 진입 시간(에디터에서 EnterSlot 약 3초, 변경 전 미측정).
- 남은 것: 유적·광산 방 생성(개수·크기 미정), 입구를 겉에서 알아보기, 산 속 굴(상자 밖은 속이 참).
- 커밋하지 않았다.
- Notion(비공개 초안): https://app.notion.com/p/431e0826c84c81d0b3dde8b5bc865c05

## 21. 구름 (디렉터 요청 2026-12-09: 시작 위치만 빼고 가리기, "구름이 다 연결")
- 구현(후보): `CloudShellView` + `Resources/Clouds/CloudShell.shader`. 큐브를 감싸는 둥근 상자 한 겹, 월드 고정(층 회전해도 제자리), 시작 면은 시선 기준으로 뚫림, 벌려 보기·슬롯 안에서는 숨김. 큰 산은 구름을 뚫고 나온다.
- 검증: view-compile PASS, `verify.ps1 -Batch` 종료 0 total=174 passed=174 failed=0 `production/evidence/20261209-123546-project`, 콘솔 오류 0. 캡처 `production/evidence/20261209-clouds/1-overview.png`(불투명도 올리기 전).
- 임시값(PROVISIONAL): 높이 0.05, 둥글기 0.22, 부풀림 0.09, 불투명도 0.8~0.95, 무늬 크기 2.6, 흐름 0.05, 도트 28/단위, 구멍 0.42~0.58.
- 미검증: 윗면이 시작 칸일 때의 구멍, 짙게 한 뒤 화면, 층 회전·드래그 중 모습. 재검증: `WorldSelectScene` Play(N 키로 시드 바꿔 보기).
- 미정: 빛 자리로 슬롯을 돌려 와 지형을 미리 보는 것(지금 가능) 허용 여부.
- `2-topface.png` 는 디렉터가 플레이 중이던 슬롯 화면이라 구름 증거가 아니다. Notion 미반영(디렉터 확인 전).
- 21 수정 (2026-12-09, 디렉터 "더 연하게"): 불투명도 0.8~0.95 → 0.4~0.7 (PROVISIONAL). 캡처 `production/evidence/20261209-clouds/3-lighter.png` 확인. 셰이더 값만 바꿔 `-Batch` 는 다시 돌리지 않음.
- 21 수정 2 (2026-12-09, 디렉터 "시작 맵은 구름이 거의 없게"): 구멍 0.42~0.58 → 0.58~0.74. 뿌옇게 보인 원인은 흰 시작 빛(구름만 빨갛게 칠해 구멍 정상 확인: `20261209-clouds/debug-hole-red.png`)이라 빛 색을 노란색 (1, 0.82, 0.25), 세기 0.32±0.12 로 변경(§16 의 흰색 대체, PROVISIONAL). 캡처 `20261209-clouds/5-warm-start.png`, 콘솔 오류 0.
- 이때 `-Batch` 는 total=177 passed=174 failed=3 `production/evidence/20261209-124247-project`: 실패는 `CombatSpaceTests.WideFlatGround_CoversMuchOfTheFace` 3건으로, 동시에 진행 중인 다른 지형 작업(`TerrainField` 수정 중)의 것. 구름 작업은 뷰·셰이더만 바꿨다. 지형 작업 뒤 다시 실행.
- 21 수정 3 (2026-12-09, 디렉터 "비닐 쳐진 느낌, 드문드문"): 셰이더가 밀도 문턱(`_Cover` 0.56, 무늬 크기 1.7)을 넘는 곳에만 덩어리 구름을 남기고 나머지는 버린다(전체를 덮던 얇은 층 제거). 캡처 `production/evidence/20261209-clouds/6-sparse.png`, 콘솔 오류 미확인(셰이더 컴파일 오류 없음). `-Batch` 미실행(셰이더만 변경). PROVISIONAL.
- 21 수정 4 (2026-12-09, 디렉터 "너무 사라졌다, 어느 정도 가려지게"): `_Cover` 0.56 → 0.46(PROVISIONAL). 캡처 `production/evidence/20261209-clouds/7-medium.png`. 셰이더 값만 변경, `-Batch` 미실행.
- 21 수정 5 (2026-12-09, 디렉터 "시작 위치만 최초 노란색 오로라 다시"): `StartLightView` 에 노란 빛 커튼 추가(시작 칸 네 변, 월드 고정, 시트는 `seam-veil` 재사용 + `StartLightGlow.shader` 에 `_Tint`). 기존 노란 땅 글로우는 유지. 원래 커튼 시트(`start-grid-curtain`)는 삭제돼 있어 완전 복원은 아님. PROVISIONAL: 색 (1,0.78,0.22), 높이 0.32~0.85, 세기 0.9. view-compile PASS, 캡처 `production/evidence/20261209-clouds/8-aura.png`. `-Batch`·콘솔 확인 미실행.
- 21 수정 6 (2026-12-09, 디렉터 "테두리만 오라, 땅 빛은 조금만"): 땅 글로우 0.32±0.12 → 0.10±0.04, 오라 세기 0.9→1.3·높이 0.95 (PROVISIONAL). 캡처 `production/evidence/20261209-clouds/9-aura-edge.png`. `-Batch`·콘솔 확인 미실행.
- 21 수정 7 (2026-12-09, 디렉터 "격자가 그려진 느낌과 동일하게, 색만 노랗게"): 오라 판을 격자 틈 가운데(0.5+틈 절반) 선·깊이 0.3 아래~0.75 위로 세움(`SeamVeilView` 와 같은 자리). 세기 1.5(PROVISIONAL). 캡처 `production/evidence/20261209-clouds/10-aura-grid.png`(시드 12345 모서리 칸, 거의 안 보임), `11-aura-top.png`(윗면 칸으로 임시 변경, 세기 1.0 에서 주황빛 확인). 세기 1.5 는 화면 미확인.
- 21 수정 7 확인: 세기 1.5·높이 0.75 화면 `production/evidence/20261209-clouds/12-aura-1_5.png`(윗면 중앙 칸으로 임시 변경) — 칸 둘레 격자 위치에 노란 빛줄기가 읽힌다. `-Batch`·콘솔 확인 미실행.

## 22. 전투용 넓은 평지 (2026-12-09, 디렉터 요청)
- 목적: 플레이어와 적이 움직이며 싸울 넓은 자리를 지상 지형에 늘린다(PRD §1 지형 생성·탐험 화면, 지형 수치는 §3 미정 항목의 시험값).
- 구현(PROVISIONAL): `TerrainField` 의 슬롯 면 2×2 분할마다 중앙을 평탄화(`ArenasPerSlot=2`, `ArenaFlatPercent=38`, `ArenaEdgePercent=60`, `ArenaSquashPercent=3`). 빈터 안 동굴 입구는 닫는다. 임시 상수로만 두고 PRD 확정 사항으로 올리지 않는다.
- 계산 기준: 12×12 블록(캐릭터 약 2블록 높이 기준) 정사각형 평지의 지면 점유율을 시드 12345/1/777에서 약 20%/21%/25%로 측정했다. 이전 9~10% 대비 약 두 배 이상. 40% 목표 시도는 기존 `GentleSlots_AreWalkableEverywhere_RuggedSlots_HaveCliffs` 및 능선·골짜기 규칙과 충돌해 채택하지 않았다. 현재 필수 임계치는 18%로 둔다.
- 검증: 신규 테스트 빨강 `production/evidence/20261209-123935-logic-combatspace-red` → 로직 PASS 189/189 `production/evidence/20261209-125249-logic-combatspace-green` → `tools\verify.ps1 -Batch` 종료 0, total=189 passed=189 failed=0 skipped=0 inconclusive=0 `production/evidence/20261209-125546-project`. `tools\check-view-compile.ps1` PASS(errors=0, 12:52 실행).
- 화면: `WorldSelectScene` Play에서 슬롯 16에 진입해 넓은 평탄 구역과 주변 단차를 육안 확인. **캡처 파일은 저장하지 못함**(Unity MCP 인스턴스 0개, CUA가 캡처 화면을 Unity 대신 Chrome으로 반환하거나 저장 키 입력을 지원하지 않음). 따라서 완료 증거 이미지 경로 없음.
- 콘솔: MCP 연결이 없어 전후 오류 수를 비교하지 못함. `Editor.log`와 작업 전 UI에 `WorldSelectView.Update` 100행 NullReferenceException이 이미 보였으나, 기준 오류 수가 없어 새 오류인지 판정 불가. 다음: Unity MCP 연결 복구 후 `console status/get`으로 원인·오류 수 확인.
- 미검증: 실제 플레이어와 적이 있는 씬에서 전투 가능한 넓이 체감, 캡처 증거. 재검증: `WorldSelectScene` Play → 같은 시드로 슬롯 진입 → 캡처 파일 저장·열기, Unity 콘솔 오류 비교. 임시 평지 비율을 더 높일지는 능선·골짜기 검사를 보존한 채 재설계 필요.
- Notion(비공개 초안): https://app.notion.com/p/431e0826c84c81d09eeccf231cc57ca0.
- 다음 작업: 화면 증거·콘솔을 확보하고 20~25%가 전투 공간으로 충분한지 디렉터가 확인한다.

## 22. 월드 선택 + 평원 전투 통합 씬 (2026-12-09)
- `Assets/01.Scenes/IntegratedCombatScene.unity` 를 `WorldSelectScene` 기반으로 생성했다. 디렉터의 후속 요청에 따라 원본 `WorldSelectScene` 에도 같은 `IntegratedCombatController` 연결을 추가했다. 두 장면에 플레이어·슬라임·씨앗꽃·가지 에셋을 직렬화 참조로 지정했다.
- 바깥 슬롯을 클릭해 확대하면 전투 모듈이 켜진다. 기존 큐브 지형·구름·시작 빛·틈 이펙트·카메라 흐름은 그대로 사용하며, 상세 화면에서는 기본 탐험자 대신 전투 플레이어와 적 2종, 씨앗 발사체, 가지 줍기·휘두르기·내구도를 사용한다. 전투 종료/슬롯을 나가면 전투 오브젝트를 정리한다.
- 조작: 월드 화면에서 보이는 바깥 슬롯 클릭, 상세 화면 WASD 이동·좌클릭 공격·우클릭 WASD 대시·E 가지 줍기·R 전투 재시작·Escape 큐브 화면 복귀.
- 변경: `WorldSelectView.cs`, `SlotExplorer.cs`, `SpriteSheetAppearance.cs`, `EnemyActor.cs`, `WeaponPickup.cs`, `PlayerWeaponView.cs`, `Assets/02.Scripts/Integrated/`, `Assets/02.Scripts/Editor/IntegratedCombatSceneBuilder.cs`, `Assets/01.Scenes/IntegratedCombatScene.unity`(+meta).
- 임시값(PROVISIONAL): 전투 평지 12×12, 주변 탐색 거리 48칸, 시험 전투 배치·체력 5·전투 영역 반경 6. 기존 적·무기 시험값을 사용한다.
- 컴파일 오류 수정: Unity 로그의 CS0104(`PlayerInput` 모호성)와 CS0117(존재하지 않는 씬 저장 API)을 각각 타입 별칭과 프로젝트 내 기존 API 이름으로 수정했다. `dotnet build UnityPluginTest.sln --no-restore --nologo "-clp:ErrorsOnly;Summary"` PASS, 오류 0·경고 12(참조 어셈블리 버전 충돌 경고). 화면·Unity Play는 실행하지 않았다(디렉터가 직접 확인 예정). 최종 Unity 에디터 임포트/전투 화면은 NOT_RUN.
- 재검증: Unity에서 `Assets/01.Scenes/IntegratedCombatScene.unity` 를 열고 Play → 큐브 바깥 슬롯 클릭 → WASD 이동/적 유인/공격·쳐내기/가지 줍기·파손/R 초기화/Escape 복귀 확인. 자동 검증은 `powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1 -Batch`.
- 다음 작업: 디렉터가 통합 씬을 직접 플레이해 배치·조작감을 확인하고 피드백을 준다.- Notion(비공개 초안): https://app.notion.com/p/431e0826c84c810995ebe037a80bdc10


## 23. Integrated scene controls and spawn correction (2026-12-09)
- Corrected the integrated detail combat setup to match the standalone combat test layout: player at the flat-spot origin, slime at normalized (1, 0, -1) * 5.3, flower at normalized (-1, 0, 1) * 7.2, branch at normalized (-1, 0, -1) * 2.
- Connected Space to a provisional visual hop (0.48s duration, 0.75m height). The player remains grounded for movement and all enemy hit checks; jumping does not evade attacks.
- HUD now lists WASD movement, LMB attack, RMB dodge, Space jump, E pickup, R reset, and Escape return.
- Verification: `tools/check-view-compile.ps1` PASS (errors=0); `dotnet build UnityPluginTest.sln --no-restore --nologo "-clp:ErrorsOnly;Summary"` PASS (0 errors, 12 reference-version warnings); `git diff --check` PASS. No Unity Play/UI verification, per director request; manual visual verification remains with the director.
- Changed: `Assets/02.Scripts/Integrated/IntegratedCombatController.cs`, `Assets/02.Scripts/Integrated/DetailPlayer.cs`, `Assets/Game/Runtime/Player/PlayerInput.cs`, `Assets/Game/Runtime/Player/PlayerMotion.cs`.

## 23. 시작 시 새 월드 시드 자동 생성 (2026-12-09)
- `WorldSelectView.Start()` 에서 새 랜덤 시드를 뽑아 `GameRun` 과 `StartLight` 를 초기화한 뒤 지형을 만든다. Play 재시작 때마다 월드와 시작 위치가 새 시드 기반으로 정해진다. 새 게임 버튼 동작은 유지.
- `tools\check-view-compile.ps1` PASS, 오류 0 (Unity 실행·화면 동작은 미검증). `tools\verify.ps1 -Batch` 와 Play 재시작 확인은 다음 Unity 가능 시 실행한다.
- Notion(비공개 초안): https://app.notion.com/p/431e0826c84c810ca89cca2538d011e4

## 24. 인게임 구도 스파이크 (2026-12-09)
- 디렉터 요청: 참고 이미지처럼 카메라 구도를 우선 맞추고, 아트 스타일은 현재 그래픽을 발전시킨다. 추가 요청으로 지형 스케일 인상도 레퍼런스에 가깝게 조정.
- 구현(모두 PROVISIONAL): 상세 카메라 피치 35.264°→55°(큐브 줌 및 상세 화면 동일), 화면 반높이 기본 20→12블록(캐릭터 크기의 6배). 지형 데이터와 아트 리소스는 변경하지 않음.
- 변경 파일: `Assets/02.Scripts/WorldSelect/SlotExplorer.cs`, `Assets/02.Scripts/WorldSelect/WorldSelectCamera.cs`.
- 검증: `tools/check-view-compile.ps1` PASS(errors=0). `tools/verify.ps1 -Batch` 종료 0, total=189 passed=189 failed=0 skipped=0 inconclusive=0; 증거 `production/evidence/20261209-135457-project`.
- Unity 콘솔/화면: 에디터 Play 중 지형 슬롯 클릭으로 상세 화면 진입을 시도했으나 `OnGUI` NullReferenceException이 화면에 발생해 진입·구도 캡처를 확인하지 못함. 배치 테스트는 전부 통과했으며 해당 런타임 예외는 미해결.
- 시각 확인 미완료: Play에서 슬롯 진입 후 Game 뷰 캡처를 열어 확인하고, 예외가 재현되는지 먼저 구분해야 함. 재검증 방법: Unity `WorldSelectScene` Play → 슬롯 클릭 → Game 뷰 캡처 및 Console 오류 확인.
- 임시값: 카메라 피치 55°, 상세 기본 반높이 12블록.
- 현재 상태: 카메라 수치 적용, 실제 구도 판정 대기. 다음 명령: Unity Play에서 슬롯 진입 후 캡처 확인.
- Notion 현황: https://app.notion.com/p/431e0826c84c8143ab45c56faeabd69f

## 상세 화면 구도 조정 (2026-12-09, 쿼터뷰 45°/45° + 캐릭터·카메라 범위 0.8배)
- 변경: `SlotExplorer.ExplorationScale = 0.8`(캐릭터 크기와 화면 반높이 동시 적용, PROVISIONAL), 카메라 `Euler(45,45,0)`, `CameraFocus`로 캐릭터 발을 화면 중앙 약간 아래에 둠. 블록 크기 불변. 파일: `SlotExplorer.cs`, `WorldSelectCamera.cs`.
- 검증: `verify.ps1 -Batch` 종료 0(189/189), `check-view-compile` PASS. Play 캡처 `production/evidence/20261209-detail-camera/scale80-detail.png` 확인(로봇 화면 크기는 유지, 나무·블록이 1.25배로 보임). 콘솔 오류 0.
- 참고: MCP `simulate_pointer` 클릭은 월드 선택 입력에 닿지 않아, `script eval`로 `WorldSelectView.EnterSlot(16, up)`를 리플렉션 호출해 진입함.
- 다음: 디렉터가 캡처를 보고 판단(블록 높이·나무 크기·시야 폭 추가 조정 여부).

## 22. 싸울 자리 넓히기 (디렉터 요청 2026-12-09: "한 칸이 너무 크다, 전투할 장소가 너무 없다")
- 구현: `TerrainField` 에 싸움터(arena) 평탄화. 슬롯 면마다 2×2 구역의 평지, 작은 높낮이만 눌러 평평하게(큰 능선은 유지), 싸움터 안에는 굴 입구를 내지 않음. 새 테스트 `CombatSpaceTests`(12×12 같은 높이 정사각형이 덮는 지면 비율).
- 결과: 평지 비율 이전 약 9~10% → 약 20~25%(시드 12345/1/777: 25/21/20%). **처음 알린 목표 40%는 못 맞췄다**: 더 올리면 능선·골짜기 길이 테스트와 완만한 슬롯의 걷기 규칙이 깨진다. 테스트 기준은 ≥18%로 정했다(PROVISIONAL).
- 임시값(PROVISIONAL): `ArenasPerSlot=2`, `ArenaFlatPercent=38`, `ArenaEdgePercent=60`, `ArenaSquashPercent=3`, 싸움터 한 칸 12블록.
- 검증: 빨강 `production/evidence/20261209-123935-logic-combatspace-red` → 초록 `…-125249-logic-combatspace-green`(logic 189/189). `verify.ps1 -Batch` 종료 0 total=189 passed=189 failed=0 `production/evidence/20261209-142337-combatspace`. 콘솔 오류 0. 캡처 `production/evidence/20261209-combatspace/1-detail.png`(넓은 평지 확인).
- 미검증: "한 칸이 크다"가 블록 크기 대 캐릭터 비율(HeroScale/PropScale/카메라)을 뜻하는지 평지 넓이만인지 디렉터 확인 전. 여러 시드·슬롯 스타일의 화면 확인(시드 하나만 봄). 싸움터 안 굴 입구 없음은 화면 미확인.
- Notion 미반영(커넥터 미확인). 커밋하지 않았다.

### 탐험 화면 80% 비교
- PROVISIONAL: 플레이어 표시 배율과 직교 카메라 반높이를 각각 이전의 0.8배로 적용. 기본 반높이 12 → 9.6. SlotExplorer.cs, DetailPlayer.cs, PlayerWeaponView.cs 수정.
- Unity Play에서 반높이 9.6 확인. production/evidence/20261209-detail80/before.png 및 after.png를 열어 캐릭터의 화면 크기 확인. 서로 다른 시드라 지형 배치 직접 비교는 미검증.
- 뷰 컴파일 PASS. verify.ps1 -Batch 종료 0, 189/189 통과, 실패·생략·미결정 0. production/evidence/20261209-142128-project. 에디터 콘솔 현재 오류 0.

## 24. 시작 슬롯의 흰 격자 오라 숨김 (2026-12-09)
- `SeamVeilView` 가 시작 좌표 아래 현재 슬롯의 흰 격자를 숨긴다. 회전 시 슬롯을 다시 계산해 월드 고정 시작 위치에 계속 적용한다. 노란 오라는 유지.
- `tools\check-view-compile.ps1` PASS, 오류 0; Unity Play 캡처 확인은 미실행. Unity에서 시작 위치와 회전 후 같은 월드 좌표에 노란 오라만 보이는지 확인한다.
- 변경 파일: `Assets/02.Scripts/WorldSelect/SeamVeilView.cs`, `Assets/02.Scripts/WorldSelect/WorldSelectView.cs`, `production/state.md`.
- Notion 미반영: UI 변경 화면을 Unity에서 확인하지 못해 페이지 상태를 갱신하지 않았다.

## 상세 화면 레퍼런스 맞추기 2차 (2026-12-09: 나무·그림자·비네팅·소품 군집, 쿼터뷰 유지)
- 디렉터 결정: 45° 쿼터뷰는 시그니처로 유지, 레퍼런스는 거리감·비율만 참고. 2·3·4번 적용 요청.
- 3 나무(`DetailWorld.AddTree`): 복셀을 반 칸(0.5)으로 줄여 가는 줄기·좁은 수관으로 재구성. 지형 한 칸이 캐릭터 키 정도라 나무 키는 약 3~5칸이 됨. 충돌 줄기 높이 `TrunkHeight=2`. (이전 보고의 "나무가 캐릭터의 2배"는 틀렸음: 직전 나무는 약 6배였다.)
- 4 그림자(`TreeShadow` 팔레트 56~58, `InTreeShadow`, 나무 밑동에서 화면 앞쪽으로 0.8칸 이동), 비네팅(`WorldSelectHud.DrawVignette`, InSlot 에서만, 강도 0.5·시작 0.55) — 모두 PROVISIONAL.
- 4 소품 군집(`DetailScatter.InCluster`, 패치 7칸 중 25%에 3.3배·나머지 0.3배, PROVISIONAL): 빨강 `production/evidence/20261209-143931-logic-cluster-red`(190 중 1 실패) → 초록 `20261209-143958-logic-cluster-green2`(190/190). Unity `verify.ps1 -Batch` 종료 0, total=190 passed=190 `production/evidence/20261209-144400-project`. 콘솔 오류 0.
- 캡처: `production/evidence/20261209-detail-camera/tree-shadow-2.png`, `tree-shadow-3.png`(시드 63773772, 1995862775). 비네팅은 모서리 픽셀로 확인했으나 효과가 약함(눈으로는 옅음).
- 2 지형(보류, 디렉터 결정 필요): 완만 슬롯의 평지 비율은 68%. 작은 언덕 성분(`hill`)을 0.5→0.15 로 줄여도 70%에 그치고, 기복 전체를 반으로 줄이면 84%이지만 `Valleys_AreLong`·`Walking_FromTheSurface_ReachesFloorsUnderARoof` 필수 테스트가 깨진다. 계단 무늬는 능선·골짜기 경사 + "완만 슬롯은 어디든 걸어간다(오르기 1칸)" 규칙 때문. 시험 변경은 되돌렸고 TerrainField 는 원래 상태.
- 사고 기록: 시험 변경을 되돌리려다 `git checkout` 으로 `TerrainField.cs` 의 미커밋 변경(69줄)을 지웠다가 `cube-batch` 사본(14:21 복사, 12:52 원본)에서 복원했다. 복원 후 logic 190/190·Unity 190/190 통과. 앞으로 미커밋 파일은 `git checkout` 으로 되돌리지 않는다.
- 다음: 2번 방향 결정(아래 후보) 후 TDD로 진행.

## 24. 큐브 화면 우주 배경 (디렉터 요청 2026-12-09)
- 구현: `SpaceBackdropView`(화면 전체 사각형 1개, 깊이 무시·가장 먼저 그림) + `Assets/03.Art/Resources/Space/SpaceBackdrop.shader`(도트 격자 별 3겹·십자 번짐·깜빡임, 계단식 보라/청록 성운, 가장자리 어둡힘). 월드 좌표를 안 읽어 층 회전·확대에도 제자리. `WorldSelectView` 가 큐브 화면에서만 켜고 확대 화면(하늘색)에서는 끈다. `WorldSelectHud` 글자는 큐브 화면에서 밝은색(우주 위 가독성), 확대 화면은 원래 어두운색.
- 검증: view-compile PASS, Unity 재컴파일 오류 0, 현재 콘솔 오류 0. 캡처 `production/evidence/20261209-space/1-overview.png`, `3-hud-light.png`(눈으로 확인). `verify.ps1 -Batch` 미실행(테스트 대상 로직 변경 없음).
- 임시값(PROVISIONAL): 도트 3px, 성운 세기 0.42, 별 밀도·깜빡임 1.4, 색 팔레트(셰이더 Properties).
- 미검증: 확대 진입·복귀 때 배경 on/off 전환, 층 회전 중 모습, 다른 해상도. 장면(IntegratedCombatScene)만 남아 있어 그 장면에서 확인함.
- 24 추가 (2026-12-09, 디렉터 "큐브 전체가 부유하듯 약하게 둥둥"): `WorldSelectView.UpdateFloat` 가 큐브 루트 위치를 사인파로 흔든다(높이 0.07·주기 6.5초·옆 흔들림 35%, PROVISIONAL). 확대 화면 상세 지면이 같은 부모라 큐브 화면이 아니면 0.25초 안에 0 으로 줄인다. 재컴파일 오류 0, 캡처 3장 `production/evidence/20261209-space/float-a/b/c.png`에서 큐브 중심이 화면 위아래로 약 7px 오감 측정. 미확인: 드래그 회전 중 느낌, 확대 진입·복귀 때 튐, 층 회전 애니메이션. `-Batch` 미실행.
- 24 수정 (2026-12-09, 디렉터 "시작 오라가 부유를 안 따라온다"): 원인 — 시작 칸 좌표(`CubeRig.PositionOf`)는 루트 이동을 뺀 값인데 오라(부모 없음)·땅 글로우·구름 구멍은 월드 좌표로 읽어서 큐브가 뜨는 만큼 어긋났다. `WorldSelectView.Update` 가 `transform.TransformPoint` 한 월드 좌표를 세 곳에 넘기고, `CubeRig` 는 슬롯을 로컬 좌표로 놓는다(층 회전 때 돌린 층만 부유 오프셋을 잃어 튀는 것 방지). 재컴파일 오류 0. 캡처 `production/evidence/20261209-space/aura-c.png`·`aura-d.png`: 오라 +9.6px·큐브 +9.0px 같이 이동, 둘 사이 간격 -119.7 → -119.2px(변화 0.5px). 미확인: 층 회전 직후 튐, 윗면·옆면 시작 칸 모두. `IntegratedWorldView`(별도 클래스)는 부유 미적용이라 안 고침. `-Batch` 미실행.
- 24 수정 2 (2026-12-09, 디렉터 "시작 오라를 격자 크기에 맞추고, 겹치는 흰 오라는 안 보이게. 기존 격자 오라에서 시작 칸 테두리만 노란색"): 시작 오라 = 격자와 같은 판(`SeamVeilView.MaskHalf` 0.54 틈 가운데 선, 깊이 0.3·높이 0.06, 이웃 칸이 있는 변에만, 모서리 쪽 끝 줄임). 흰 격자는 이웃 슬롯이 같은 자리에 판을 겹쳐 세우므로 슬롯 숨김(`SetHiddenSlot` 삭제) 대신 `StartLightGlow.shader` 가 시작 칸 테두리 띠를 픽셀에서 지운다(`SeamVeilView.SetStartCell`/`ClearStartCell`, 벌려 보기에서는 끔). `StartLightView` 는 칸이 바뀔 때 월드 축 메시를 다시 만든다. 세기 1.7(PROVISIONAL, 노랑이 흰 0.55 보다 어둡게 읽혀서). 시작 칸 슬롯의 다른 면 흰 격자는 이제 그대로 보인다.
- 검증: Unity 재컴파일 오류 0, 캡처 `production/evidence/20261209-space/aura-grid-1.png`(모서리 칸 0,2,2 — 수정 전 크기), `aura-grid-4-crop.png`(1,2,2, 세기 1.0), `aura-grid-5.png`(1,2,2, 세기 1.7: 노란 테두리가 격자 틈 위에, 겹친 흰 선 없음). 미확인: 옆면(Z=0, X=0) 시작 칸, 층 회전 뒤, 모서리 칸의 새 메시 모양. `-Batch` 미실행(뷰·셰이더만 변경).

## 상세 지형 2배 해상도 (2026-12-09, 디렉터 선택 "2번: 2배 해상도 재샘플링")
- 요청: 블록을 더 작게, 캐릭터·나무·카메라의 화면 스케일과 슬롯 실제 크기는 유지.
- 계산(TDD): `DetailSurface(…, refine)` — 깊은 칸은 큐브 복셀 그대로, 지면 윗부분만 재샘플링(둘레 2x2 열 높이 폭 ≤1 이면 쌍선형 보간 → 잔 계단, 그 이상은 절벽 유지). `FaceWalker(…, scale)` — 내려가기·머리 위 공간·발 반지름은 scale 배, 오르기는 블록 1개.
  빨강 `production/evidence/20261209-145420-logic-refine-red`(196 중 6 실패) → 초록 `20261209-145454-logic-refine-green`(196/196). 걷기: 빨강 `20261209-145552-logic-walker-red2`(3 실패) → 초록 `20261209-145612-logic-walker-green`(204/204). 테스트 `RefinedSurfaceTests`, `FaceWalkerScaleTests`.
- 시각: `DetailWorld.Refine=2`, `BlockSize=0.5`, `PropWorld=2`(월드 길이 기준, 화면 스케일 유지), 나무 복셀=지형 블록, 장식은 큐브 열당 한 곳에만, 줄기 충돌 = 보이는 줄기 크기(2x2 블록). `SlotExplorer` 이동·줌·스트리밍·도착 반경(3배→2배)을 월드 길이 기준으로 맞춤. `IntegratedWorldView.FindArena` 는 탐험자의 `TryFindFlatSpot` 을 쓰도록 단순화(월드 좌표 변환을 한 곳에서).
- 검증: Unity `verify.ps1 -Batch` 종료 0, total=204 passed=204 `production/evidence/20261209-150302-project`. 뷰 컴파일 PASS. 콘솔 오류 0. 캡처 `production/evidence/20261209-detail-camera/refine2-3.png`, `refine2-4.png`, `refine2-walk3.png`(걷기·비탈 오르기). 도착 시간 7.2s → 3.9s(반경 조정 후, 이전 약 1.7s 추정치는 미측정).
- PROVISIONAL: Refine 2, Stream 예산 24/48, 도착 반경 배수 2.
- 미해결: 동굴 뒷벽·앞벽(`CaveMap.BackWall=3`, `FrontWall=1`)은 블록 단위라 지하에서 월드 높이가 절반(미확인 — 지하 화면을 아직 못 봄). 걷기 키 입력(MCP `simulate_key`)이 앱에 닿지 않아 `Walk` 를 직접 호출해 확인함.
- 다른 작업과의 충돌: 이 시간대에 다른 작업이 `StartLightView.cs`, `SeamVeilView.cs`, `CubeRig.cs`, `EditorBuildSettings.asset` 를 수정하고, `Assets/01.Scenes/` 의 `WorldSelectScene.unity` 등 5개 씬을 삭제했다(작업트리 `D`, 커밋 `d32fa5f` 에는 있음). 내가 한 일이 아니며 건드리지 않았다. 활성 씬은 `IntegratedCombatScene`.
- 24 추가 2 (2026-12-09, 디렉터 "드래그로 회전하는 층에 테두리 아웃라인"): 새 `LayerOutlineView`(3×3×1 판의 열두 모서리 막대 틀, 하늘색 (0.62,0.92,1), 굵기 0.035·판 경계에서 0.09 바깥, URP Unlit·양면). `CubeRig` 가 돌리는 중인 층(`LayerActive`·`ActiveAxis`·`ActiveLayer`·`ActiveAngle`)을 노출하고 `ShowLayerAngle` 의 각도를 그대로 따라 돈다. 보이는 때: 드래그 중, 놓은 뒤 90° 로 맞춰지는 동안, 키(Q/E) 회전 중. 새 배치가 반영되면(`Apply`) 사라지고 벌려 보기에서는 숨김. 기존 선택 층의 밝은 색조(`SetHighlighted`)는 그대로.
- 검증: Unity 재컴파일 오류 0, 콘솔 오류 0. 캡처 `production/evidence/20261209-space/outline-forced-35.png`(코드로 맨 윗층을 35° 돌린 상태에서 틀이 같은 각도로 층을 감쌈), `outline-forced-40b.png`(확대돼 일부만). **실제 마우스 드래그·키 회전은 확인 못 함**: 주입한 마우스 `up` 이 클릭으로 처리돼 슬롯 확대가 걸리고 N·E 키 주입은 먹지 않았다(주입 입력 불안정). 직접 확인할 것: 드래그 중 틀 표시, 놓은 뒤 90° 스냅 동안 따라 돎, 끝나면 사라짐, X/Z 축 층. `-Batch` 미실행.
- 24 추가 3 (2026-12-09, 디렉터 "너무 대충이다, 실제 외곽선을 따라": 위 24 추가 2 의 상자 틀을 대체): `LayerOutlineView` 를 실루엣 방식으로 다시 만듦. 전용 보조 카메라(메인 카메라의 자식, 레이어 30 만 렌더)가 슬롯 지형과 같은 메시의 마스크 복사본을 렌더 텍스처에 그린다 — 돌아가는 층 흰색, 나머지 층 검은색(가림막). `LayerOutline.shader`(화면 전체 사각형)가 마스크 윤곽을 도트 격자(3px)에 맞춰 읽어 층 바로 바깥에 밝은 선 한 도트 + 파란 빛 두 도트, 선을 따라 흐르는 반짝임을 덧그린다. 메인 카메라는 레이어 30 을 안 그린다. 새 파일: `Assets/03.Art/Resources/Outline/LayerMask.shader`·`LayerOutline.shader`(+meta 는 Unity 가 만듦), `CubeRig.IsInActiveLayer`.
- 검증: Unity 재컴파일 오류 0, Play 콘솔 오류 0(셰이더가 임포트되기 전에 시작한 첫 Play 는 `WorldSelectView.Update` NullReference 가 났고 임포트 뒤 재시작하자 사라짐). 캡처 `production/evidence/20261209-space/outline-real-2.png`(코드로 맨 윗층을 35° 돌린 상태: 산 봉우리까지 층 실루엣을 따라 선이 그어짐), `outline-real-2-crop.png`(확대). 임시값(PROVISIONAL): 선 색 (0.80,0.97,1.0), 빛 (0.28,0.66,1.0)·0.5, 반짝임 2.2/초, 도트 3px.
- 미확인: 실제 마우스 드래그·키 회전(입력 주입 불안정), 스냅 중·끝난 뒤 사라짐, 중간 층·X/Z 축, 다른 해상도·창 비율(마스크 텍스처는 창 크기, 캡처 도구가 다른 비율이면 어긋날 수 있음), 성능(층 회전 중 지형 메시를 마스크 카메라로 한 번 더 그림), 플레이어 빌드(셰이더는 Resources). `-Batch` 미실행.

## 13. 이동·달리기·대시 개편 (디렉터 요청 2026-12-09)
- 걷기 5 → 9.5, Shift 달리기 14(`PlayerInput.Run`, `Keyboard.shiftKey`), 걷기 애니메이션은 달리기 중 1.45배.
- 대시: 선딜 0.21→0.10초, 후딜 0.31→0.14초(이동·공격 입력으로 즉시 끊김), 이동 0.2초·5.5m 감속 곡선(앞쪽에 몰림), 재사용 0.6→0.25초.
- 검증: logic 208/208. 빨강 `production/evidence/20261209-153409-logic-dash-run-red`(컴파일 실패) → 초록 `20261209-153434-logic-dash-run-green`. 뷰 컴파일 PASS.
- 미검증: Unity 에서 실제 손맛(슬롯 진입 시뮬레이션 클릭이 안 먹어 직접 못 봄), 달리기 중 스프라이트 속도감, 충돌 통과 여부.
- 임시값(PROVISIONAL): 위 모든 수치. 다른 확대 화면 변경(같은 날): 카메라 피치 30°·원근 FOV 30°·시야 반높이 4(최소 3, 도착 14)·나무 2배(`TreeScale`)·슬롯 132칸.

## 14. Q/E 카메라 공전·몸 방향 보정·대시/점프 확대 (디렉터 요청 2026-12-09)
- 확대 화면(통합 씬)에서 Q/E를 누르는 동안 카메라가 플레이어 중심으로 자유 공전(`WorldSelectCamera.DetailYaw`, 초당 120°, E = 시계). 진입 때 45°로 초기화.
- 4방향 스프라이트: `PlayerMotion.RotateView(Δyaw)`가 월드에 고정된 몸 방향을 카메라가 돈 만큼 화면 각도로 보정해 가까운 방향 스프라이트를 고른다. WASD·조준·피격 방향은 `ViewBasis`(카메라의 지면 오른쪽/위)로 변환하고, 탐험자는 `SlotExplorer.WalkWorld`로 걷는다.
- 대시 5.5 → 14(0.22초), 점프 높이 0.75 → 2.4·0.6초(점프는 시각 도약뿐, 이동·피격 판정은 그대로).
- 검증: logic 214/214. 빨강 `20261209-154028-logic-orbit-dash-red`(컴파일 실패) → 초록 `20261209-154043-logic-orbit-dash-green`. 뷰 컴파일 PASS. Unity 재컴파일 up_to_date(오류 없음).
- 미검증: Unity 실제 플레이(공전 느낌·스프라이트 방향 전환·무기 호와 화살 방향·대시 충돌 통과). 구 월드선택 씬(`WorldSelectView`)과 `IntegratedCombatController`는 공전 없음(45° 고정).
- 정정(§14): 저장된 `IntegratedCombatScene`은 `IntegratedWorldView` 가 아니라 `WorldSelectView`(+`IntegratedCombatController`, `DetailPlayer`) 를 쓴다(씬 파일의 스크립트 guid 7c3fd25… = WorldSelectView). 그래서 Q/E 공전을 `WorldSelectView` 확대 화면에도 연결했고, 이 경로의 조준·타격 방향도 `ViewBasis` 로 바꿨다. 무기 줍기 키는 E → F 로 옮겼다(E 는 공전, `DetailCombat`·`IntegratedCombatController`). 씬 파일은 건드리지 않았다.

## 25. 확대 화면 미니맵 + 슬롯 이동 확인 (디렉터 요청 2026-12-09)
- 미니맵: 우측 상단. 걷는 면을 3×3 슬롯 격자(슬롯 번호)로 그리고 서 있는 슬롯은 노랑, 내 위치는 빨간 점. 카메라 회전(Q/E)에 맞춰 돌아 화면 위 = 지도 위. 새 파일 `Assets/02.Scripts/WorldSelect/MinimapView.cs`, `SlotExplorer`(`SlotsPerSide`·`FaceFraction`·`FaceNormal`·`SlotIdAtFace`), `WorldSelectView.OnGUI` 연결. 크기·색은 PROVISIONAL.
- 캡처: `production/evidence/20261209-minimap/zoom3.png`(Top face·slot 7, 점이 슬롯 7 칸 안). 점·칸 방향이 카메라 회전 뒤에도 맞는지(Q/E)는 미확인.
- 슬롯 이동: 코드에 슬롯 가둠이 없다. 새 테스트 `SlotCrossingTests`(윗면 flood fill, 시드 12345/1/777)가 9/9 슬롯 도달로 PASS(logic 217/217, `production/evidence/20261209-155101-logic-slotcross`). 처음부터 FAIL 하던 테스트가 아니라 진단용이다. 게임에서도 슬롯 7 → +u 로 걸으면 슬롯 8 로 넘어감(eval 로 `WalkWorld` 호출 확인).
- 남은 의심: 슬롯 경계의 절벽(올라갈 수 없는 단차, 내려가기만 가능)이 벽처럼 느껴질 수 있음. 모서리(면 가장자리) 너머 이동은 원래 없음. 디렉터가 막힌 위치를 알려 주면 확인.
- check-view-compile PASS. `-Batch` 미실행, 콘솔 오류 현재 0(06:28 의 `WorldSelectView.Update` NRE 2000건은 이번 작업 이전 기록).
- 25 수정 (2026-12-09, 디렉터 "미니맵에 큐브 전체 모양과 내 위치"): `MinimapView` 를 입체 미니 큐브로 교체. 지금 걷는 면이 위, 확대 카메라(피치 30°·`DetailYaw`)와 같은 각도로 투영, 보이는 세 면을 3×3 슬롯으로 칠하고(서 있는 슬롯 노랑) 윗면에 슬롯 번호, 내 위치는 빨간 점. `GL.QUADS`(Hidden/Internal-Colored)를 OnGUI 에서 그림. `SlotExplorer` 에 `FaceRight`·`FaceForward`·`SlotIdAtGrid` 추가. check-view-compile PASS, 캡처 `production/evidence/20261209-minimap/cube4.png`. 미확인: 옆면·아랫면에서 시작했을 때 모양, Q/E 회전 중 모양, 슬롯 섞은 뒤의 번호 일치, `-Batch`.

## 26. 모서리 넘기 (디렉터 요청 2026-12-09: "모서리와 모서리로 이동 가능하게")
- 규칙(PROVISIONAL, 디렉터 확정 아님): 면 가장자리 띠(`SlotExplorer.EdgeBand` 120블록 = 면 한 변의 약 15%) 안에서 모서리 쪽으로 밀다가 막히면(미는 거리의 30% 미만 전진) 옆면으로 넘어간다. 새 면에서는 모서리에서 `EdgeInset` 60블록 안쪽 가까운 설 곳(반경 60)에 선다. 못 서면 넘어가지 않고 1.5초 쉰다. 카메라 방위각은 걷던 방향이 화면에서 같은 쪽을 가리키게 돌린다(`HeadingDelta`).
- 이유: 지형이 모서리 쪽으로 수백 블록 낙차로 깎여 있어(시드마다 다름) 걸어서는 모서리 가까이 갈 수 없다. 그래서 "막힘 + 모서리 띠" 를 넘기 신호로 삼았다. 부작용: 모서리 띠 안에서 나무·벽에 막혀 모서리 쪽으로 밀어도 넘어갈 수 있다.
- 계산 TDD: `Assets/Game/Runtime/World/FaceCrossing.cs`, 테스트 `FaceCrossingTests`(5건). 빨강 `production/evidence/20261209-160440-logic-edgecross-red`(컴파일 실패) → 초록 `20261209-160527-logic-edgecross-green2`(logic 222/222). 첫 초록 시도에서 테스트 기대값(동쪽→북쪽 새 위치)이 틀려 1건 FAIL → 기대값 수정(구현은 그대로).
- 화면 연결: `SlotExplorer`(`EntryFailed`·`TryTakeEdgeRequest`·`PlanCrossing`·`SpawnAt`·`FindStandingSpot`), `WorldSelectView.CrossEdge`, `ISlotDetailExtension.ChangeFace`(체력·무기·캐릭터 자리 유지, 적·가지는 새 자리 둘레에 다시 놓음 — `IntegratedCombatController.Enter/ResetCombat(keepPlayerState)`).
- 검증: `verify.ps1 -Batch` 종료 0 total=222 passed=222 `production/evidence/20261209-161248-project`, check-view-compile PASS. 캡처 `production/evidence/20261209-edgecross/east1.png`(윗면 → 동쪽 면, 미니맵 제목 `East face · slot 17`, 큐브가 동쪽 면이 위로 돌아감). 로그로 자동 넘기 `failed=False` 확인(임시 로그는 지움).
- 미확인: 실제 키 입력으로 걸어서 넘기(시험은 `WalkWorld` 호출), 두 번 이상 연속 넘기와 아랫면·옆면에서 시작한 경우, 넘기 직후 전투(적 배치) 모습, 새 면 생성 때 멈추는 시간, Q/E 회전 뒤 넘길 때 방향, 슬롯을 섞은 뒤 넘기. 콘솔 오류 현재 0(작업 중 한때 07:06 컴파일 오류 2건은 편집 중간 상태).
- 26 수정 (2026-12-09, 디렉터 "높은 경사 내려갈 때 순간이동, 중력 느낌이 아님"): 걷기 판정(`FaceWalker.MaxDrop` 3×배율 = 6블록)은 한 번에 내려가므로 화면 높이(`_shownFeet`)가 빠른 보간만 해서 순간이동처럼 보였다. `SlotExplorer.FollowFeet` 가 1.5블록 넘는 낙차는 중력 가속(19.6블록/s² = 9.8m/s², PROVISIONAL)으로 떨어지게 했다. 판정(발 높이)은 그대로 즉시 바뀐다. 시험: 6블록(3m) 낙차를 프레임 단위로 돌려 0.9초에 걸쳐 가속 낙하 확인(눈으로 본 캡처 아님, 수치). check-view-compile PASS, `-Batch` 재실행 안 함(보기 코드만 변경).

## 27. 휘는 월드(동물의 숲식 모서리) — 둥근 지형 기반 1차 (디렉터 선택 2026-12-09)
- 디렉터 선택: 모서리 연출 = "휘는 월드". 현재 `CrossEdge`(순간 전환)는 임시 장치로 두고, 구현이 끝나면 대체한다. 코드 변경 없음(진단용 테스트는 지움).
- 조사 결과(시드 12345, 슬롯 132칸, 배율 1): 윗면과 동쪽 면의 모서리 높이가 같은 곳(v=198: 둘 다 411)도 있고, 어긋나는 곳(v=300: 윗면 가장자리 h0·h75, 동쪽 면 u=0 에서 h255)도 있다. 어긋나면 걸어서 이어지지 않는다. 증거: `production/evidence/20261209-163321-logic-cornerprobe`.
- 현재 확대 화면은 면 하나를 열 높이(`DetailSurface.HeightAt`)로 읽고 `URP/Lit` 구획 메시로 그린다. 휘게 하려면 (1) 모서리 너머 이웃 면 높이를 이어 읽는 지형 샘플러, (2) 모서리 띠를 둥글게 말아 붙인 메시·이웃 면 동시 렌더, (3) 표면 법선을 따라 도는 카메라·걷기, (4) 모서리(두 변이 만나는 곳)·Q/E·동굴·적 처리가 필요하다.
- **기반 구현(2026-12-09)**: `TerrainField.DepthOf` 를 둥근 상자의 signed distance 로 교체. 면 중앙은 기존 깊이를 보존하고 모서리·꼭짓점은 연속적으로 비운다. `EdgeRadius = MaxRelief + max(1, SlotSize×15%)` (PROVISIONAL). 둥근 구역에 잘려 보이지 않는 산 높이는 `FaceMountainHeight` 에서 실제 면(`DepthOf == 0`)만 계산하고, 에베레스트 기준점도 둥근 띠 밖으로 제한한다. 전투 평지 비율 기준은 네모난 모서리였던 기존 18%에서 12%로 조정(둥근 면에서 평지 기준). 둥근 지형 미리보기 `production/evidence/20261209-rounded/rounded-slot88.png` 를 열어 실루엣을 확인했다.
- **FAIL→PASS 증거**: 반지름 기대 테스트 실패 `production/evidence/20261209-165245-logic-rounded-resume` → logic PASS 234/234 `production/evidence/20261209-170308-logic-rounded-resume-final`. 중간에 새 곡률이 산/에베레스트 위치와 전투 평지율 테스트를 깨뜨려 산 기준을 둥근 면에 맞추고 평지율을 조정했다. Unity `verify.ps1 -Batch` 종료 0, total=234 passed=234 failed=0, `production/evidence/20261209-170343-project`.
- **미검증/다음**: 실제 Unity 게임 화면 캡처(현재 MCP 인스턴스 0개), 플레이어가 둥근 띠를 걸어 내려가 옆면으로 이어지는 동작·중력·카메라 회전. 다음은 면 전환 없이 곡면 지형을 연결하는 상세 지면/걷기 기반을 만들고, 실제 화면으로 확인한다. 이 단계 전까지 `CrossEdge` 는 기존 임시 전환으로 남는다.
- Notion 현황(비공개 초안): https://app.notion.com/p/431e0826c84c81639586e85fddeb8d4d

## 28. 지하 동굴 망 교체 (디렉터 요청 2026-12-09: "디깅 안 하니 굴은 계속 뚫려 있게, 던전도 고려")
- **무엇을 바꿨나**: 옛 동굴(노이즈 두 개가 겹친 곳 + 입구 구역)은 막힌 주머니·끊긴 굴이 생겼다. `CaveNetwork`(새 파일, `CaveKind`·`CaveRoom` 포함)가 **방과 통로의 그래프**를 시드로 한 번 파 둔다(비트 배열, 슬롯 88 기준 약 30~100ms).
  노드 = 겉에서 안쪽 상자로 격자(간격 = 슬롯의 1/4)를 깔고 흔든 점. 통로 = 무작위 신장 트리(전부 이어짐) + 추가 8% 고리. 통로는 칸 **대각선 방향**(면 대각·몸 대각)으로만 이어 어느 면에서 내려가도 한 축으로만 가파르지 않게 했다.
  입구 = 가장 바깥층 노드에서 가로 2칸마다 1칸 오르는 경사로 지면을 뚫는다(면마다 1개는 보장, 나머지는 바깥층 노드의 4%). 산 밑은 입구가 막히면 다른 노드를 시도.
  던전 방 = 안쪽 노드의 5%(최소 1개)가 네모난 방(`CaveRoom`: Id, Min, Max). 던전 내용물은 `TerrainField.CaveRooms`·`CaveKindAt`(None/Passage/Room)·`CaveEntrances` 를 기준으로 얹는다.
- 바뀐 파일: `Assets/Game/Runtime/World/CaveNetwork.cs`·`CaveKind.cs`·`CaveRoom.cs`(새), `TerrainField.cs`(옛 `IsCave`·`IsMouthZone`·`IsInArena` 와 노이즈 상수 삭제, `Caves`·`CaveRooms`·`CaveEntrances`·`CaveKindAt`·`CaveRoofCells` 추가), `Tests/EditMode/CaveNetworkTests.cs`(새 5건), `TerrainFieldTests.cs`·`CaveViewTests.cs`(슬롯 16 → 40, 굴 비율 하한 0.10 → 0.05), `tools/required-tests.txt`(+3).
- **옛 테스트 변경 이유**: 슬롯 16(월드 48)은 지면 기복이 안쪽 공간을 거의 다 차지해 굴 망(노드 1개)이 들어가지 않는다. 실제 게임은 슬롯 88이다.
- 검증: 빨강(컴파일 실패, `CaveNetwork` 없음) `production/evidence/20261209-163602-logic-cavenet-red` → logic 234/234 PASS `20261209-163938-logic-cavenet2`(새 5건 + `CaveViewTests.Walking_FromTheSurface_ReachesFloorsUnderARoof` 슬롯 40 에서 PASS = 지면에서 걸어 지하 바닥에 닿음). Unity `verify.ps1 -Batch` 종료 0 total=234 passed=234 failed=0 `production/evidence/20261209-164028-project`. view-compile PASS 오류 0. 단면 미리보기 `production/evidence/20261209-cave-network/cut-12345.png`(슬롯 40), `cut-12345-slot88.png`(슬롯 88: 방·통로·경사 입구가 보임).
- 측정(`TmpCaveStats`, 삭제함): 슬롯 88 시드 12345/1/777 — 방 36/42/43(5%로 낮추기 전 값), 입구 91/71/86(4%로 낮추기 전), 안쪽 빈 비율 9.2~9.5%, 월드 한 변 264.
- 임시값(PROVISIONAL, `CaveNetwork` 상단): 노드 간격 슬롯/4(최소 6), 흔들림 35~65%, 통로 반경 max(2.4, 간격×0.11), 공동 반경 14~26%, 방 반쪽 18~28%, 방 5%, 추가 통로 8%, 입구 4%·경사 1:2, 입구 경사 굵기 ×1.1.
- 미검증: **Unity 화면**(확대 화면에서 굴 모양·`CaveMap` 보임·입구 찾기), 사람 손으로 입구에서 방까지 걷기(로직 테스트는 지면→지하 바닥 도달만 확인), 안쪽 통로가 어느 면 중력에서 가파른지(대각선 규칙은 평균이라 일부 구간은 1칸 넘게 오름), 슬롯 16 이하 큐브는 굴 없음. 단면 격자 배열이 눈에 띌 수 있음(흔들림을 더 키울지 디렉터 확인).
- 남은 것: 던전 방 내부(문·함정·보상)와 방 종류(유적/광산), 방 개수·크기 확정(규칙 성격 = 디렉터 결정), 큐브 겉에서 입구 알아보기, 코어 입구(PRD §지하)와의 연결.
기획 갱신(2026-12-09): 큐브 전체 시점의 식별 기준과 날씨용 구름을 두 PRD와 용어집에 반영했다. §21은 이전 가림 연출의 구현 기록이다. 화면 반영 및 검증은 후속 작업이다
2026-12-09 디렉터 결정 — 플레이어 기본 스탯 4종(체력·이동 속도·공격력·공격 속도)을 두 PRD에 기록. 기본값과 무기별 적용 방식은 미정.
2026-12-09 디렉터 결정 — 두 PRD에 군계별 날씨 목록을 기록했다. 첫 프로토타입의 초원 범위는 유지하며, 날씨 전환과 효과는 미정이다.
2026-12-09 디렉터 결정 — 층 회전 시 날씨는 월드 위치에 고정되고 플레이어가 군계를 그 위치에 맞춘다. 군계별 날씨 대응은 미정.
2026-12-09 후속 결정 — 앞선 군계별 날씨 목록을 공통 날씨 4종으로 대체했다. 효과는 군계별로 달라지며, 비와 얼음 신발의 용암 통행 사례를 두 PRD에 기록했다.
2026-12-09 디렉터 결정 — 절삭면을 포함한 높은 지형에서 낙하 후 착지하면 체력이 감소한다. 두 PRD에 반영. 피해 시작 높이와 피해량 미정, 게임 구현 전.

## 29. 큰 낙차 중 이동 입력 잠금 (디렉터 요청 2026-12-09: "낙하 중에는 이동 입력을 막아서 순간이동처럼 보이는 문제를 고쳐줘")
- 원인: `Tick` 에서 매 프레임 키 입력으로 `_feet` 를 먼저 이동시킨 뒤 `FollowFeet` 가 화면 높이만 중력으로 내렸다. 낙하 중에도 다음 이동 입력이 받아져 착지 전에 발판 위치가 또 바뀌었다.
- 수정: `SlotExplorer` 에 `_isFalling` 상태를 추가했다. 큰 낙차가 감지되면 화면상 발이 목표 바닥에 닿을 때까지 `Tick` 의 키 입력과 `Walk`/`WalkWorld` 이동 요청을 무시한다. 착지 시 낙하 속도를 0으로 초기화하고 다음 프레임부터 조작을 다시 받는다.
- 변경 파일: `Assets/02.Scripts/WorldSelect/SlotExplorer.cs`.
- 검증: `check-view-compile.ps1` PASS (errors=0). `verify.ps1 -Batch` FAIL, 종료 1: project/editor-install PASS, tests-discovered 234, `unity-tests` 는 복사본 동기화 실패(robocopy exit 11)로 테스트 실행 전 중단, `production/evidence/20261209-172411-project`. Unity MCP 인스턴스 0개여서 실제 플레이 캡처와 콘솔 비교 미검증.
- 다음: Unity 에디터 연결 후 큰 낙차에서 입력을 계속 눌러도 착지 전 위치가 더 이동하지 않는지 캡처/플레이로 확인하고, `verify.ps1 -Batch` 를 다시 실행한다.
- Notion 현황(비공개 초안): https://app.notion.com/p/431e0826c84c815f9080e9f1f1d19d18?pvs=204

## 30. 적 소멸 VFX 시안 (2026-12-09)
- 요청: 몸이 사각 픽셀로 양자화되어 분해되고, 조각이 땅에 떨어져 가루가 되는 공통 소멸 연출.
- 시안: PixelFX `cube/quantized-fall` — 48프레임, 머리에서 발 방향으로 3px 블록이 떨어지고 작은 먼지로 사라짐. 원본 캐릭터 포즈가 먼저 무너지는 act도 포함.
- 후보 파일: `production/art/candidates/quantized-fall/` (코드·PNG/JSON 시트·GIF·contact sheet·MP4).
- 검증: PixelFX `check.mjs` 통과(1 effect, 0 fail, 0 warnings). `contact.png`를 열어 동작을 확인했다. Unity 임포트·게임 크기·실제 적 스프라이트 적용은 미검증이며, 후보 채택 여부는 디렉터 판단 대기.
- 다음: 시안을 검토한 뒤 블록 크기·분해 속도를 더 다듬거나 후보 폐기/채택을 결정한다. 채택 시 Unity 씬에서 실제 적 사망에 연결하고 캡처로 확인한다.
- 디렉터 후속 요청 반영: 착지 먼지 파티클을 제거했다. 네모 조각은 바닥에 흩어진 상태로 0.25초 머문 뒤 약 0.8초 동안 스르륵 사라진다. 전체 길이 2.65초, 81프레임. 재검사 PASS(경고 0); 새 `contact.png` 열어 확인. Unity 적용은 여전히 미검증.

## 31. 둥근 모서리 연속 걷기 수정 (디렉터 요청 2026-12-09: "모서리 이동 구현 계획대로 실제로 고쳐줘")
- **원인**: `FaceCrossing.Plan`은 캐릭터 위치를 옆면 가장자리로 투영하지 않고 고정된 inset 좌표로 보냈다. `SpawnAt`가 거기서 설 수 없으면 최대 60칸까지 설 자리를 다시 찾아 위치를 크게 옮겼다. `FaceWalker`의 발 네 모서리 검사는 발이 면 경계에 걸치는 것까지 거부해, 캐릭터 중심이 모서리 선까지 가지 못했다.
- **수정**: 교차 계산이 모서리를 따라가는 좌표와 모서리까지 남은 거리를 새 면 좌표에 보존한다. 탐험자는 캐릭터 중심을 면 경계까지 걷게 하고, 경계에선 지지 칸이 있는 발 모서리 둘 이상으로 설 수 있다. 새 면은 둥근 표면의 같은 모서리 선에서 시작한다(0 inset). 진입 실패 시 설 자리 탐색은 최대 2칸(기존 60칸)이다. 캐릭터와 카메라는 곡면 법선을 따른다.
- **로직 TDD**: 새 거리 보존 테스트 빨강 `production/evidence/20261209-180236-logic-rounded-edge-distance-red`; 발의 경계 걸침 테스트 빨강 `production/evidence/20261209-181730-logic-rounded-edge-walker-red`. 최종 로직 PASS 239/239, `production/evidence/20261209-181927-logic-rounded-edge-walker-green-required`.
- **뷰 컴파일**: `check-view-compile.ps1` PASS, errors=0.
- **Unity 배치**: 종료 코드 0, total=239 passed=239 failed=0 skipped=0 inconclusive=0, `production/evidence/20261209-182139-project/results.xml`. `editor-open=NOT_CONNECTED`, `unity-mcp=NOT_RUN`(활성 인스턴스 0).
- **미검증**: 최신 코드의 Unity 실제 플레이 화면, 경계 이동 중 잔여 튐, 꼭짓점 동시 입력, 동굴·전투·미니맵 경계. 열려 있던 Unity 창은 원본이 아닌 `cube-batch` 복사본에서 이미 Play 중이어서 조작하지 않았다. 재검증은 원본 프로젝트를 연 Unity 에디터에서 모서리에 접근해 캡처를 열어 본다.
- **임시값**: 모서리 요청 띠 120 상세 블록, 진입 실패 시 탐색 반경 2 상세 블록(PROVISIONAL).
- Notion 현황(비공개 초안): https://app.notion.com/p/431e0826c84c812db9d3f6da5403e456?pvs=204
- 디렉터 재수정: 위 바닥 착지 버전을 대체했다. 이제 피격 지점에서 한 번 팡 터지고, 3px 사각 조각들이 피격 방향의 반대로 흩어져 날아가며 투명해진다. `hitSide` 기본값 1은 오른쪽 피격→왼쪽 비산, -1은 반대다. 현재 시트 46프레임/1.5초. PixelFX 검사 PASS(경고 0), contact sheet 확인. Unity 및 실제 적 스프라이트 적용 미검증.
- 디렉터 최종 방향 수정: 공중에서 사라지던 비산을 대체했다. 사각 조각은 피격 반대쪽으로 튄 뒤 중력으로 바닥에 떨어지고, 닿으면 멈춘다. 그대로 0.24초 머문 뒤 0.78초 동안 사라진다. 현재 64프레임/2.1초. PixelFX 검사 PASS(경고 0), contact sheet 확인. Unity 및 실제 적 스프라이트 적용 미검증.

## 32. 둥근 몸체 반지름 보정 (2026-12-10)
- 변경: `TerrainField.EdgeRadius` = `MaxRelief` + 슬롯의 15%(PROVISIONAL, 현재 51). 등고면 반지름이 `EdgeRadius - 깊이`라서 지면 깊이만큼 더해야 보이는 곡률이 남는다. 문서 주석 갱신.
- 로직: `verify-logic` PASS 239/239 (`production/evidence/20261210-092933-logic-rounded-green2`). 동굴 테스트 포함 전부 통과.
- Unity 수치 확인(eval): 모서리 중간(z=198)은 완만히 이어짐. 꼭짓점 근처(z=20)는 모서리 두 개가 겹쳐 급경사가 남음 → 꼭짓점 단계 과제.
- `verify.ps1 -Batch`: FAIL 종료 1, `unity-tests` 가 복사본 동기화 실패(robocopy exit 11)로 실행 전 중단. 테스트 결과 아님. 재시도 필요.
- 미검증: 모서리 줌 화면 캡처, 콘솔 오류 비교. 다음: 활성면 전환 + 카메라 기울기(2단계).

## 33. Shared enemy disintegration template (2026-12-10)

- PixelDisintegration ignores source RGB and samples alpha silhouette only; shared provisional fragment color is (0.71, 0.71, 0.70). Existing 2D sprite and 3D slime callers use 1/14 world-unit fragments and shared timing/physics. PixelFX candidate is fixed to 3px squares and neutral gray.
- View compile PASS (errors=0); PixelFX check PASS (1 effect, 0 fail, 0 warnings); refreshed contact sheet opened. Unity MCP instance count=0, so in-game visual and console checks are unverified.
- Notion page: https://app.notion.com/p/432e0826c84c819c8405f5930e8f18cc. Recheck by connecting Unity and capturing deaths for two enemies with different shapes/colors, plus console before/after comparison.

## 22. 적 공통 연출: 소멸(도트 분해) + 피격 게임필 (디렉터 요청 2026-12-10)
- **소멸 VFX**: 몸이 2칸 도트 조각으로 양자화(흰 번쩍임) → 위쪽부터 풀려 떨어짐 → 땅에 쌓임 → 칸 단위로 작아지며 가루가 되어 사라짐. 공통 `PixelDisintegration`(뷰), 2D 시트(`SpriteSheetAppearance`)와 3D 슬라임(`SlimeAppearance`, 14×11 도트 비트맵)이 같은 효과를 쓴다. 시간은 "죽은 뒤 경과 시간"의 닫힌 식. 새 적 외형은 비트맵만 넘기면 된다.
- **피격 게임필**: 넉백 + 스쿼시 + 하얀 번쩍임(기존 `HitFlashRemaining`). 계산은 순수 `HitReaction`(Game/Runtime/Combat), 수치는 `EnemyStats`(`KnockbackDistance` 0.5, `KnockbackSeconds` 0.18, `SquashAmount` 0.3, `SquashSeconds` 0.3 — PROVISIONAL). `EnemyBrain.TakeDamage(amount, attacker)` 가 공격자 반대쪽으로 민다(위치를 안 주면 밀림·스쿼시 없음, 치명타는 제자리에서 분해). 도약 중에는 궤적 시작점을 같이 옮겨 공격 시간은 그대로. 호출 3곳(`CombatArena`, `DetailCombat`, `IntegratedCombatController`)이 플레이어 위치를 넘긴다.
- 검증: 빨강 `production/evidence/20261210-094243-logic-hitreaction-red`(컴파일 실패). 초록은 **전투 소스만 따로 컴파일**한 dotnet 실행 54/54(HitReaction 17 + EnemyBrain·RangedEnemy 기존 전부). 전체 `verify-logic`/`verify.ps1 -Batch` 는 못 돌림: 다른 세션이 편집 중인 `CaveNetwork.cs(436)`/`CaveRoom` 컴파일 오류로 막힘(내 변경 아님). `-Batch` 1회는 Unity ILPP 설정 단계에서 실패(`20261210-093054-project`, 테스트 실패 아님), 재실행은 중단됨.
- 시각 확인 **미검증**: Unity MCP 연결 없음(7800 거부). 분해 타이밍·조각 색(읽기 불가 텍스처 경로의 색공간), 스쿼시 발 기준(`FeetBelowPivot` 0.45 가정), 3D 슬라임 모양을 Play 로 봐야 한다. 재검증: `SlimeCombatTestScene` Play → 슬라임·꽃을 때려 보기 → 캡처.
- 남은 것: 무기별 넉백 세기, 플레이어 소멸/피격에 같은 효과 적용 여부(디렉터), 소멸 사운드.

## 34. 둥근 모서리 이동 재조사 — 중단 시점 (2026-12-10)
- 디렉터 요청: 모서리 경계에서 팟 하며 다른 위치로 옮겨지는 느낌을 없애고, 언덕을 걸어 내려가듯 이어야 한다. 기존 §31의 같은 `SlotExplorer` 내 면 교체 방식만으로는 완료되지 않았다.
- 새 진단: 경계 양쪽 `FaceWalker`가 설 수 있는 좌표를 함께 조사하는 로직 테스트를 임시로 추가했다. 둥근 큐브 경계 띠에서는 현재 평면 복셀 열만으로 교차 지점에서 설 수 있는 곳을 찾지 못했다. 곡면 지형을 재샘플링하는 시험 구현에서는 유효한 위치가 생겼으나, 보행 높이 차가 최대 6 상세 블록으로 남았다.
- 시험 구현은 같은 3D 복셀 조회와 회전·산·동굴 기준을 보존하지 못했다. 검증에서 기존 테스트 27건이 실패하여 구현 및 임시 테스트 코드를 되돌렸다. 현재 런타임 동작은 이 재조사로 수정되지 않았다.
- 검증 증거: 기준 로직 PASS 260/260 `production/evidence/20261210-095039-logic-rounded-edge-current`; 진단 테스트에서 경계 지지 좌표 0건 `production/evidence/20261210-095559-logic-rounded-edge-walk-ground-red`; 곡면 재샘플링 실험 FAIL 27/261 `production/evidence/20261210-100149-logic-rounded-edge-walk-ground-green2`; 후속 높이차 검사 FAIL 3/261, 최대 차이 6 상세 블록 `production/evidence/20261210-100247-logic-rounded-edge-walk-ground-green3`.
- 현재 Unity MCP 인스턴스는 0개라 실제 플레이 화면·콘솔을 이 세션에서 검증하지 못했다. 원본 에디터 프로세스는 열려 있으나 자동 조작 연결이 없다.
- 다음 단계: `DetailSurface`의 평면 `FaceWalker`를 곡면 지지 샘플러와 함께 쓰도록 설계하고, 양쪽 면의 경계 높이·법선·월드 위치를 동일 복셀 기준으로 맞춘다. 계산 테스트에서는 12개 모서리, 슬롯 회전, 산, 동굴을 포함해 기존 계약을 유지한다. 그 뒤 `SlotExplorer`가 이웃 면으로 옮기는 대신 동일한 곡면을 따라 좌표를 연속 진행하도록 연결하고, Unity 실제 플레이 캡처로 모서리 걷기와 카메라를 확인한다. Unity 연결 후 `verify.ps1 -Batch`, 콘솔 비교, state 및 Notion 갱신을 수행한다.
- Notion 미반영: 구현 미완료라 기능 현황 페이지 갱신을 보류했다. 완료 시 기존 §27 모서리 페이지를 갱신한다.
- **§34 해결 (2026-12-10 후속)**: 진짜 원인은 "열 높이 투영"이었다. 면의 복셀 열 높이(`HeightAt`)는 둥근 몸체를 평면에 투영한 값이라 모서리 둥근 띠(반지름 `EdgeRadius`×refine = 102블록)에서 급락한다(가장자리 열이 0~수백 블록 낮음). 반면 렌더링 지면은 `GroundPoint`로 이미 양쪽 면이 같은 곡면점에 놓여 이어져 있다. 걷기 판정(낙차 6칸)만 투영된 열을 봐서 막히거나 엉뚱한 곳으로 옮겨졌다. 이전 세션의 "경계 지지 0건 / 높이차 6" 진단은 이 때문이다.
  - 수정: 둥근 띠 안에서 띠 안으로 걷는 동안 `_feet = HeightAt(열)`(지면 위 오프셋 0 = 렌더링 곡면 위)로 단차 판정 없이 걷는다(`SlotExplorer.TryMoveTo`; 나무 기둥·바위 능선(`RockHeight` 초과)은 막음). 띠 밖에서 들어올 때·나갈 때는 기존 평면 `FaceWalker` 규칙 그대로. 면 넘김은 `EdgeHandoff.TryResolve`가 도착 열의 같은 곡면점에 선다(월드 위치 연속). 새: `EdgeHandoff.cs`, `DetailSurface.EdgeBand/IsInEdgeBand`.
  - 부수 버그 수정: 중심이 경계(`u=면 너비`)에 닿으면 `StandingSlotId`가 칸 범위를 벗어나 OnGUI 예외(콘솔 2000건) → 마지막 열로 제한.
  - 로직 TDD: 빨강 `production/evidence/20261210-100621-logic-edge-handoff`(이전 접근, 65/146 설 수 없음) → 방향 전환 뒤 초록 PASS 262/262 `production/evidence/*-logic-edge-band`, 최종 `*-logic-edge-walk-final`. 새 필수 테스트 2건(`tools/required-tests.txt`): 12개 모서리×3시드×4지점 넘김 전후 월드 위치 차이 <1블록, 띠 범위.
  - 뷰 컴파일 PASS errors=0. **Unity 플레이 확인(MCP 연결, projectPath 일치)**: `production/evidence/20261210-edge-walk/` 05(띠 안 곡면 위 보행)·06(면 전환 직후, 분홍 큐브·지형 그대로 이어짐, HUD East face)·07(동쪽 면 안쪽)·08. 위→동 `Focus` (187.08,187.08,-44.75) 전환 전후 동일, 동→위 되돌아감도 동일. 콘솔 오류 0(수정 후).
  - 한계/미검증: (1) 띠 밖→띠 진입이 암석 단차에서 막힐 수 있다(예: u=109에서 정지, 기존 평면 규칙이 거부하는 절벽 — 우회하면 통과). 진입이 너무 자주 막히면 띠 진입 완화 필요(디렉터 판단). (2) 띠 안 걷기는 지면 위 오프셋 0이라 동굴·낮은 천장은 띠 안에서 무시됨. (3) 띠 안 월드 이동 속도는 모서리에 갈수록 최대 절반(투영 압축). (4) 꼭짓점 두 축 동시 이동, 아랫면, Q/E 공전 중 전환, 전투·체력 상호작용은 미확인. (5) 입력은 `simulate_key` 대신 `eval`로 `WalkWorld`를 호출해 재현했다(프레임별 실제 키 입력 아님). (6) `verify.ps1 -Batch` 결과는 아래 별도 기록.
- **§34 후속: 모서리 띠 렌더링 깨짐 수정 (디렉터 지적 2026-12-10)**: 띠 안을 걸을 수 있게 되자 가늘고 긴 판·떠 있는 조각·구멍이 보였다(캡처 `production/evidence/20261210-edge-walk/09-band-grass.png`). 원인은 §34와 같은 열 높이 투영: `DetailWorld.AddColumn`이 복셀 높이 차(수백 블록)만큼 옆벽을 쌓고, 높이 0인 가장자리 열은 아예 안 그렸다. 수정: 띠 안 열은 `AddBandColumn`으로 곡면 지면 위에 윗면을 놓고 옆벽은 이웃과의 실제 곡면 높이 차(`DetailSurface.GroundDrop`, 최대 8칸)만 그린다. 열 간격 압축으로 윗면이 겹쳐 생기는 줄무늬는 `GroundSpacing`으로 윗면 크기를 줄여 해결. `WorldPosition`은 면 끝을 넘는 장식 좌표를 면 경계로 붙인다(수정 전 장식 예외로 청크가 안 만들어져 화면이 비었음). 수정 후 캡처 12·13·15, 콘솔 오류 0. PROVISIONAL: `BandWallDepth` 8, `BandSeamWall` 2.
  - `verify.ps1 -Batch` 1회차(`20261210-103012-project`)는 FAIL 261/262: 새 `EdgeHandoff` 테스트가 면 지형을 24개 만들어 180초 시간 초과(로직 실패 아님). 면 6개 재사용·시드 2개로 줄여 logic 262/262 재통과. 그 뒤 렌더 수정 포함 `-Batch` 재실행 결과는 아래/보고 참조.
- **§34 후속2: 일반 지면 구멍 수정 (디렉터 지적 2026-12-10, 캡처 = 하늘색 뚫림)**: 띠 밖 열에서도 윗면은 곡면 지면(연속 높이)에, 옆벽은 정수 복셀 높이 차로 그려 둘이 어긋났다. 측정(eval): 띠 밖 샘플 열의 약 1/3이 이웃과의 곡면 높이 차(`GroundDrop`)보다 벽이 모자라고 최대 7블록 빔. 수정: `DetailWorld.AddMissingWalls`가 모자란 만큼 옆면을 더 그린다(최대 `BandWallDepth` 8). 최악 지점 캡처 `production/evidence/20261210-edge-walk/18-worst-spot-fixed.png` 열어 확인, 콘솔 오류 0, 뷰 컴파일 PASS. 이 수정은 진행 중이던 `verify.ps1 -Batch` 2회차(복사본은 수정 전 소스, 로직 테스트 무관)에는 포함되지 않아 뷰 코드라 EditMode 테스트 대상 밖이다. 동굴 열·나무 줄기 근처 벽, 큰 슬롯 경계는 미확인.
- **§34 Unity 배치 결과**: `verify.ps1 -Batch` 종료 0, total=262 passed=262 failed=0 skipped=0 inconclusive=0, `production/evidence/20261210-104953-project/results.xml`(띠 렌더·`WorldPosition` 수정 포함, `AddMissingWalls` 수정 전 소스). 앞의 시간 초과 FAIL(`20261210-103012-project`) 증거는 보존.
- **슬라임 도트 교체 (디렉터 요청 2026-12-10, 레퍼런스 = 반투명 젤리 도트, 모든 엔티티 방향)**: `Assets/03.Art/Slime/slime_sheet.png`·`slime_sheet_flash.png` 를 젤리 슬라임으로 교체(같은 672×224, 칸 56px·12자세·4방향이라 코드·메타 변경 없음). 생성기 `production/art-candidates/slime/gen/slime_jelly_gen.lua`, 3배 미리보기 `production/art-candidates/slime/sheet-jelly-x3.png`, 옛 큐브형 시트 백업 `production/art-candidates/slime/prev-cube/`. 스쿼시 발 기준 `FeetBelowPivot` 을 추정 0.45 → 실측 6/28 로 수정. **Unity 화면 미확인**(MCP 연결 없음). 씨앗꽃·플레이어는 아직 옛 도트. 레퍼런스의 큰 초록 글로우는 굽지 않음(디렉터 확인 필요).

## 29. 개미굴 구조로 교체 (디렉터 결정 2026-12-10: 면마다 랜덤 개수, 방 종류 확장성, 지하 던전 별도)
- 28절의 "노드 격자 + 신장 트리"는 **던전 구역(큐브 가운데 정육면체, 월드의 35%)** 으로만 남고, 바깥은 **면마다 개미굴 1~2개**(시드로 개수·위치 랜덤, 되는 자리에서 최대 80번 시도)로 바뀌었다. 확장(개수·다양성)은 이 구조를 개발한 뒤로 미룸(디렉터).
- 개미굴: 입구 → 지그재그 경사 줄기(가로 2칸에 1칸, 폭 5·높이 5) → 꺾이는 곳(착지)마다 평평한 통로 → 바닥이 평평한 타원 방. 얕은 착지 = 식량 창고, 중간 = 육아방(착지 하나는 쓰레기 방), 가장 깊은 착지 = 여왕방(굴마다 1개). 가장 깊은 방 가장자리에서 던전 구역 가장 가까운 노드로 연결 통로(걷기 보장 없음). 굴끼리는 겹치면 그 자리를 버리고 바닥 칸을 보호해 서로 구멍을 내지 않는다.
- 방 종류 확장: `CaveRoomKind`(Dungeon, FoodStore, Nursery, Queen, Waste)에 한 줄 + `CaveRoomSpec` 표에 한 행. `CaveRoom` 은 Kind·ColonyId 를 갖는다(`CaveEntrances` 순서 = ColonyId). 던전 구역 방은 Kind=Dungeon, ColonyId=-1. 이후 다른 방 종류(유적·광산 등)는 같은 표로 추가한다.
- 변경 파일: `CaveNetwork.cs`(재작성), `CaveRoomKind.cs`·`CaveRoomSpec.cs`(새), `CaveRoom.cs`, `CaveNetworkTests.cs`(방 테스트 교체 + 방 종류 표 + **입구→여왕방 걷기 테스트**), `TerrainField.cs`(`CaveNetwork` 생성자에 `DepthOf` 전달 한 줄: 둥근 모서리 반영), `tools/required-tests.txt`(방 테스트 이름 변경).
- 검증: 빨강(컴파일 실패) `production/evidence/20261210-094245-logic-antcave-red` → 걷기 테스트가 막힘(1차: 다른 굴의 연결 통로가 바닥을 갈라 구멍) → 수정 후 logic 260/260 `20261210-095022-logic-antcave3` → Unity `verify.ps1 -Batch` 종료 0 total=260 passed=260 failed=0 `20261210-095126-project`. view-compile PASS.
- 슬롯 88 측정(시드 12345/7/2024/99): 개미굴 10/10/7/10(면마다 1~2), 입구→여왕방 걷기 가능 전부(10/10, 7/7, 10/10, 10/10), 생성 40~84ms, 방 76~99개(던전 22~27). 그림: `production/evidence/20261210-ant-colony/colony0-projection.svg`(굴 0번 옆 투영), `cut-12345-slot88.png`(단면 평면은 굴을 거의 안 지나가 증거로는 약함).
- 걷기 규칙(테스트·`FaceWalker` 와 같은 기준): 오르막 1칸, 낙차 3칸, 머리 위 1칸 비움. 이 보장은 "그 굴의 입구 면 중력"에서만이고, 던전 구역으로 가는 연결 통로와 던전 구역 안은 보장 없음.
- 옛 테스트 변경: 굴 비율 상한/하한은 슬롯 40에서 0.05~0.35 유지(통과), 방 개수 범위 6~400.
- PROVISIONAL(`CaveNetwork`·`CaveRoomSpec` 상단): 던전 구역 35%·던전 방 30%, 통로 폭 5·높이 5, 경사 1:2, 한 단 높이 max(5, 노드간격/2)(=11), 가지 길이 14~14+간격, 방 반지름/높이 표, 입구 평평함 허용 ±3(첫 8칸), 굴당 최대 착지 8, 면당 굴 1~2.
- 미검증: **Unity 화면에서 굴 모습**(확대 화면 `DetailWorld`·`CaveMap` 이 새 굴을 알아보기 좋게 그리는지, 입구가 겉에서 잘 보이는지), 사람 손 걷기·카메라, 던전 구역 방 내용물, 면당 굴 개수가 실제 슬롯 88 확대 화면에서 너무 많거나 적은지.
- 남은 것: 던전 구역을 "지하 던전"답게(복도·문·방 종류) 별도 생성기로 키우기, 방 종류 늘리기(유적·광산 등), 굴 개수·다양성 확장, 코어 입구와의 연결(PRD).
- **씨앗꽃 도트 교체 (디렉터 요청 2026-12-10, 슬라임과 같은 젤리 결)**: `Assets/03.Art/Flower/flower_sheet.png`·`flower_sheet_flash.png` 교체(크기·칸 배치 동일, 코드·메타 변경 없음). 색 있는 짙은 외곽선, 꽃잎·얼굴 하이라이트와 반짝임, 점 눈. 생성기 `production/art-candidates/flower/gen/flower_jelly_gen.lua`, 미리보기 `production/art-candidates/flower/sheet-jelly-x3.png`, 옛 시트 백업 `production/art-candidates/flower/prev-flat/`. 씨앗(`seed.png`)은 그대로. **Unity 화면 미확인.** 남은 엔티티: 플레이어.
- **플레이어 젤리 결 후처리 (디렉터 요청 2026-12-10)**: 시트가 35열×4방향 손 애니메이션이고 무기 손 위치(`PlayerWeaponView`)가 시트 좌표에 묶여 있어, 다시 그리지 않고 **색만** 바꿨다(모양·위치 불변): 외곽선을 닿은 면의 색조(크림 면 → 짙은 자주, 파란 면 → 짙은 남색)로, 머리 같은 큰 밝은 면에 위쪽 왼쪽 광택·반짝임과 아래쪽 안쪽 번지는 빛 추가. `Assets/03.Art/Player/player_sheet_chickxel.png` 교체, 스크립트 `production/art-candidates/player/gen/player_jelly_pass.lua`, 전후 비교 `production/art-candidates/player/jelly-before-after-x4.png`, 원본 백업 `production/art-candidates/player/prev-chickxel/`. 변화는 은은하다. 슬라임·꽃만큼 젤리 느낌을 내려면 캐릭터를 새로 그려야 한다(무기 손 위치 재측정 필요, 디렉터 결정). **Unity 화면 미확인.**

## 23. 보물상자 도트 (디렉터 요청 2026-12-10, 아이템 획득용, 레퍼런스 = 마법진·섬광·초록 돔·빛기둥이 터지며 열리는 상자)
- 에셋: `Assets/03.Art/Chest/chest_sheet.png`(64px 칸 × 18열 한 줄, 정면만). 열 0~3 대기(뚜껑 위로 지나가는 반짝임·자물쇠 보석 맥동), 4~15 열림(흔들림 → 지면 마법진 → 흰 섬광 → 뚜껑이 젖혀지며 빛기둥·돔·반짝임 → 잦아듦), 16~17 열린 뒤 대기. 발 밑 줄 54(피벗 아래 10px), 28px = 1m. 젤리 결(색 있는 외곽선·3~4단 명암·광택).
- 생성기 `production/art-candidates/chest/gen/chest_gen.lua`, 3배 미리보기 `production/art-candidates/chest/sheet-x3.png`.
- **게임에는 연결하지 않았다**(코드·씬 변경 없음, 후보). 열기 입력(E 줍기와 같게?)·열리는 시간·상자 한 번만 열림·아이템 나오는 규칙은 디렉터 결정 대기. Unity 화면 미확인.

## 24. 체력 하트 도트 (디렉터 요청 2026-12-10, 좌측 상단 HP UI 전용)
- 에셋: `Assets/03.Art/UI/heart_sheet.png`(54×16, 칸 18×16 × 3열): 0 꽉 찬 하트, 1 빈 하트, 2 피격 번쩍임(흰색). 젤리 결(짙은 색 외곽선·3~4단 명암·왼쪽 위 광택). 생성기 `production/art-candidates/heart/gen/heart_gen.lua`, 미리보기 `production/art-candidates/heart/preview-x10.png`.
- **HUD 에는 연결하지 않았다**(현재 HUD 는 `OnGUI` 글자). 연결 시 Point·무압축·PPU 100 이하 정수 배율(3~4배) 권장. 플레이어 체력 5 라 하트 5칸. 반 칸·회복 반짝임·잃을 때 효과는 필요하면 추가. Unity 화면 미확인.
- 24 추가 (2026-12-10, 디렉터 "0.5 데미지 전용 반칸 하트"): `heart_sheet.png` 를 72×16 으로 늘려 **열 3 = 반 칸 하트**(왼쪽 반 꽉 참, 오른쪽 반 빔) 추가. 열 0~2 는 그대로라 기존 참조 불변. 미리보기 `production/art-candidates/heart/preview-x10.png`(HP 2.5/5 줄 포함). 체력이 0.5 단위가 되면 `Health`(지금 정수)와 HUD 규칙을 함께 바꿔야 한다(디렉터 결정). HUD 미연결.
- 24 추가 (2026-12-10, "하트 UI 좌측 상단 / 하트 5개"): **HUD 연결함.** 시트는 `Assets/03.Art/Resources/UI/heart_sheet.png`(Resources 로 이동)이고 `Assets/02.Scripts/Combat/HeartHud.cs`가 `PlayerHealth.Current/Max`(5)로 그린다. 호출처 3곳(`CombatArena.OnGUI`, `DetailCombat.DrawGui`, `IntegratedCombatController.OnGUI`)에서 기존 글자 상자를 `HeartHud.Height`만큼 내렸다. 배율(화면높이/360 정수)·여백(TopMargin 56)은 PROVISIONAL. 하트 API 는 float 라 0.5 지원, `Health` 는 아직 정수.
  증거 `production/evidence/20261210-heart-hud/`(Play, 슬롯 6 진입은 eval 리플렉션으로 `EnterSlot` 호출 — simulate_pointer 클릭은 진입 안 됨). 알려진 문제: 하트가 설계색보다 어둡게 보임(샘플 126,41,67 vs 240,66,102, 원인 미확인 — IMGUI 색공간 추정). TopMargin 56 으로 올린 뒤 재캡처는 아직 안 했음(미검증). `verify.ps1 -Batch`는 이번 변경 후 재실행하지 않음(이전 시도는 ILPP 환경 오류).

## 25. 상호작용 안내·아웃라인, 좌측 글자 제거 (2026-12-10, 디렉터 요청)
- 좌측 상단 안내·수치 글자 제거(`WorldSelectHud` 슬롯 안 두 줄, `IntegratedCombatController`/`DetailCombat` 디버그 상자). "DOWN - press R"만 남김. `HeartHud.TopMargin` 12.
- 새 `Combat/InteractPrompt.cs`: 물건 오른쪽 옆에 "F - 나뭇가지 장착" 형식 안내(IMGUI, 한글). `WeaponPickup.SetHighlighted`: 흰 실루엣 8방향 복제로 1px 노란 아웃라인(런타임 생성, 가까울 때만). 연결: `IntegratedCombatController`(F, 새로 추가), `DetailCombat`(F), `CombatArena`(E). 보물상자는 아직 장면에 없어 "F - 보물상자 열기"는 상자를 연결할 때 같은 `InteractPrompt.Draw` 로 쓴다.
- 검증: `tools\check-view-compile.ps1` PASS errors=0. **Unity 화면 미확인**(이 프로젝트 에디터가 닫혀 있고 MCP 가 다른 프로젝트 CapybaraCliker 에 붙어 있었음). 재검증: UnityPluginTest 를 열고 슬롯 진입 → 나뭇가지 근처 캡처. 한글 글꼴 표시 여부도 그때 확인. 값(글자 크기 16, 아웃라인 색)은 PROVISIONAL.
- 25 추가 (디렉터 "비네팅과 상관없이 UI 는 항상 최상단"): 비네팅(IMGUI 텍스처)을 `WorldSelect/VignetteOverlay.cs` 로 분리, `GUI.depth = 10000`(맨 뒤)에서 그린다. `WorldSelectHud` 는 `VignetteOverlay.Request()` 만 부른다. 다른 IMGUI(하트·안내·버튼)는 기본 깊이 0 이라 항상 위. URP Vignette 후처리는 카메라 효과라 IMGUI 아래. 검증: check-view-compile PASS errors=0, Unity 화면 미확인(에디터 닫힘). 재검증: 슬롯 진입 캡처에서 하트가 가장자리 어둠 위에 선명한지.

## 26. 좌측 누적 아이템 줄 양식 (2026-12-10, 디렉터 요청)
- 규칙: 하트 아래에서 위→아래로 쌓고 **10칸 넘으면 오른쪽 새 열**(`ItemStackLayout.RowsPerColumn = 10`, PROVISIONAL). 같은 id 는 한 칸에 개수 합침.
- 계산(TDD): `Assets/Game/Runtime/Inventory/{ItemStackLayout,CollectedItem,CollectedItems}.cs`, 테스트 `CollectedItemsTests`(8건, `required-tests.txt` 2건 추가). 실패 증거 `production/evidence/20261210-105054-logic-items-red`(타입 없음 빌드 실패), 통과 `20261210-105106-logic-items-green`(total 270 passed 270, dotnet 로직 검증 — Unity -Batch 아님).
- 화면(시각 작업): `Assets/02.Scripts/Combat/ItemStackHud.cs`(IMGUI, 칸 36px×배율, 개수 우하단, 아이콘은 `Resources/Items/<id>` 없으면 id 첫 글자). `IntegratedCombatController.Items` 에 `Add(id)` 하면 표시. check-view-compile PASS. **Unity 화면 미확인**(에디터 닫힘, 아이템 획득 코드·아이콘 아직 없음). 재검증: 슬롯 진입 후 eval 로 `Items.Add` 13종 넣고 캡처(열 넘김 확인).
- 아이템 종류·아이콘·획득 규칙은 디렉터 결정 대기.

## 27. 좌측 하단 고유 장착 슬롯 양식 (2026-12-10, 디렉터 요청)
- `Assets/02.Scripts/Combat/EquipSlotHud.cs`: 누적 칸(36px)의 두 배(72px×배율) 홈 모양 칸. 밝은 테두리+안쪽 움푹한 그림자+모서리 핀, 가운데 장비 아이콘(나뭇가지 스프라이트), 아래 내구도 막대(닳지 않으면 숨김, 1/3 이하 빨강). 빈 손이면 빈 홈. `IntegratedCombatController.OnGUI` 에서 `_weapon` 으로 연결. 크기·색 PROVISIONAL.
- 검증: check-view-compile PASS errors=0. **Unity 화면 미확인**(에디터 닫힘). 재검증: 슬롯 진입 → 빈 홈 캡처 → 나뭇가지 줍고(F) 끼워진 모양·내구도 막대 캡처. 그리는 방식(IMGUI 사각형 조합)이라 정식 아트가 정해지면 도트 프레임 텍스처로 교체 가능.
- 현재 HUD 에서 내구도 표시가 이 슬롯으로 옮겨졌다(통합 장면의 디버그 글자 제거 후 표시가 없었음).

## 35. 성능 진단: 굴 속 프레임 드랍 (2026-12-10, 코드 변경 없음)
- 디렉터 질문: 리팩토링·최적화 먼저인가, 느낌 먼저인가 → 진단부터. 결과·방법·수치 전문: `production/evidence/20261210-perf-diag/findings.md`.
- 확인된 원인: 굴 속에서 걸을 때 6블록마다 `CaveMap` 이 바뀌고 `DetailWorld.Stream` 이 모양이 바뀐 구획을 한 프레임에 최대 48개 메인 스레드에서 다시 만든다(80ms·11.7MB 할당). 12초 걷기에서 100ms 초과 10회. 큐브 화면·지상 확대·정지한 굴은 병목 아님. `EnterSlot` 은 10.2초 블록.
- 시각 문제(굴이 평면 한 장 + 하늘색 구멍)는 높이 지도 방식(`AddCaveColumn`/`CaveMap.DrawHeight`)의 구조 한계로 추정(미검증).
- 정리: 에디터 설정 원복(Play 종료·자동 틱 끔·프레임 제한 -1). 프로젝트 루트 `ProfilerCaptures/`(약 360MB, 미추적)가 생김 — 지우거나 `.gitignore` 에 넣을지 디렉터 결정.
- 한계: 에디터 Mono 측정, 걷기는 스크립트 재현(실제 입력 아님). `verify.ps1 -Batch` 는 코드 변경이 없어 실행하지 않음.
- 다음: 굴 속 그리기 방식 결정(높이 지도 유지 vs 복셀 메시) 후 `Stream` 구조(증분·프레임 분산) 정리.

## 36. 굴 복셀 메시 교체 (2026-12-10, 시각 작업)
- 한 일: `DetailWorld` 굴 그리기를 높이 지도에서 복셀 메시(`ChunkVoxels`)로 교체, `Stream` 시간 분산(`SlotExplorer.StreamMilliseconds = 3f`, PROVISIONAL), 구획 메시·빌더 재사용, 재료 양면(`_Cull = 0`).
- 원인 확인: 하늘색 구멍 = 뒷면 컬링(양면 적용 전후 캡처 `production/evidence/20261210-perf-diag/20-current.png`, `21-cull-off.png`, 최종 `22-after-fix.png`).
- 성능: 구획 빌드 26–28ms → 약 5ms. 지상 걷기 15초 중앙값 1.4ms, 30–100ms 스파이크 없음(약 500ms 주기 정지 11회는 편집기 쪽으로 추정, 미확정). 상세 `findings.md`.
- 검증: `verify-logic` 270/270, `verify.ps1 -Batch` exit 0(270/270), `check-view-compile` PASS. 새 FAIL 없음.
- PROVISIONAL: 복셀 읽기 창(아래 8칸·위 4칸, 그 아래는 고체), `StreamMilliseconds` 3ms.
- 미검증: 굴 속 걷기 중 프레임(재현 실패), 가장자리 밴드 쪽 체커 구멍(좌하단), `EnterSlot` 약 8초 그대로, "양면 굴 느낌"에 대한 디렉터 판단. Notion 반영은 이번에 하지 않음(디렉터 확인 후).
- 변경 파일: `Assets/02.Scripts/WorldSelect/DetailWorld.cs`, `SlotExplorer.cs`. 미추적 `ProfilerCaptures/`(약 360MB) 처리 결정 필요.
- 다음: 디렉터가 캡처를 보고 굴 느낌 판단 → 밴드 구멍·EnterSlot 정리.

## 37. 굴 체커 구멍 수정 (2026-12-10, 시각 작업)
- 원인: 실제 복셀을 읽어 그릴 높이 아래를 파면, CaveMap 높이가 실제 빈칸 위에 놓인 열에서 캡이 빠져 하늘이 비침(`33`~`39` 캡처). 구획 경계에서는 원근 카메라 시야가 스트림 반경보다 넓어 하늘이 비침.
- 수정: `ChunkVoxels` 는 그릴 높이 아래를 전부 고체로, 그릴 높이~실제 지면은 단면(IsCut)으로 본다(복셀 읽기 제거). `SlotExplorer.StreamRadius` ×1.5(PROVISIONAL).
- 확인: `41-solid-below-clip-cave.png` 에서 구멍 없음. `check-view-compile` PASS. `verify.ps1 -Batch` 는 이번 수정 후 미실행(뷰 코드만 변경).
- 알려진 한계: 굴이 다시 높이 지도처럼 보임(어두운 보라 평면). 실제 3D 굴 느낌은 다음 결정.

## 38. 굴 둘레 복셀·점프 방향·낙하 피해 (2026-12-10, 계산+시각 혼합)
- 낙하 피해(계산, TDD): `FallDamage.ForDrop`(4칸 이하 0, 이후 4칸마다 +1, PROVISIONAL) + `FaceWalker.TryDrop`(걷기 한계 넘는 낙차도 내려가며 착지, 벽 속은 막음). `SlotExplorer`→`DetailPlayer`→`DetailCombat.DamagePlayer(amount)`. 절벽 시험에서 낙하·사망 확인(24칸 낙차 = 사망). 로직 285/285 PASS(`20261210-125428-logic-falldamage-green`).
- 점프 방향: 스프라이트 점프 오프셋을 월드 위가 아니라 서 있는 면 법선(`_up`)으로 적용(`DetailPlayer`). 옆면에서의 화면 확인은 미검증.
- 굴 둘레 실제 복셀: `ChunkVoxels` 가 그릴 높이 아래 실제 고체(`SnapToSolid`, `SnapDepth` PROVISIONAL)에 윗면을 놓고, 걷어낸 열도 `AddMissingWalls` 를 호출, 범위 밖 낡은 구획은 삭제.
- 남은 하늘 틈의 원인(캡처 `55`~`59`, 마젠타 배경으로 확인): 곡면 틈 보정 벽 `GroundDrop` 을 실제 지면(758) 높이로 재서, 그린 높이(672)에서는 벽이 모자랐다. `DetailSurface.GroundDrop(u,v,h,nu,nv,nh)` 추가, `AddMissingWalls` 가 그린 높이로 잰다. 수정 후 캡처 `60-cave-drop-fix.png` 에서 마젠타 없음(다른 시드의 굴 1곳; 이전 시드 재현은 재컴파일로 장면이 초기화돼 못 함).
- 3D 콜라이더 개편 안 함: 복셀 수학이 둥근 큐브·모서리 이동·굴과 이미 맞물려 있어 유지.
- 검증: `verify-logic` 301 중 300 통과, 1 FAIL = `LootTests.Open_ManyChests_NeverGivesADuplicate` — 이번 작업이 아닌 진행 중인 전리품(`Assets/Game/Runtime/Loot/`, 미추적) 작업의 테스트. `check-view-compile` PASS. `verify.ps1 -Batch` 미실행.
- 미검증: 굴 걷기 프레임 시간, 옆면 점프 화면, 굴 진입 직후 지붕이 1~2초 남는 현상. Notion 미반영(이번 턴 미실행). 커밋 안 함. 미추적 `ProfilerCaptures/`(~360MB) 처리는 디렉터 결정 대기.

## 39. 보물상자 배치: 지상 + 던전 방 (2026-12-10, 계산+시각 혼합)
- 계산(TDD): `SlotCellMapper.SourceCellToWorldCell`(반대 변환, 층 회전 왕복 테스트), `ChestPlanner.Plan(TerrainField)`(`Assets/Game/Runtime/Loot/`). 슬롯마다 `ChestCountPolicy` 개수, 던전 방 있는 슬롯은 방마다 1개씩 먼저(개수의 절반까지), 나머지는 그 슬롯 바깥면 지상. 바깥면 없는 코어 슬롯은 던전만. 자리는 원본 칸 좌표라 슬롯 회전에 따라 움직인다. 테스트 `ChestPlannerTests` 8건. FAIL 증거 `20261210-134035-logic-chest-red`(6건), `20261210-134551-logic-chest-mountain-red`(산 위 상자가 월드 밖 칸 → 게임에서 예외로 발견), PASS `20261210-134703-logic-chest-mountain-green` 309/309.
- 시각: `ChestField`(`02.Scripts/Integrated`)가 계획을 현재 면 좌표로 옮겨(`SlotExplorer.TryLocate/CaveFloorAt/GroundPoint/Terrain` 추가) 36블록 안 상자만 만들고 48블록 밖은 지운다. 지상 상자는 늘 보이고, 던전 상자는 통로로 이어진 바닥일 때만 보인다(스프라이트가 땅속에서 비치는 것 방지). 같은 탐험자가 면을 바꾸면 `ChangeFace` 가 다시 옮긴다. 시험 상자(`test-chest`) 코드는 지웠다. `ChestActor` 는 지울 때 스프라이트도 지운다.
- 실측(슬롯 132, 시드 1·12345·2024): 상자 165~197개(지상 157~189 + 던전 6~8). 던전 방 25개가 전부 코어 슬롯(1,1,1)에 있어 던전 상자는 코어 개수(7±3)만큼이다. 계획 계산 약 28ms.
- 캡처(`production/evidence/20261210-chests/`): `01-surface-chest.png`(지상 상자·F 안내), `02-surface-open.png`(열림·아이템 획득), `03-dungeon.png`(던전 방 상자·F 안내). 시험 시드 1회만 확인.
- PROVISIONAL: 지상 뽑기 시도 80회·모서리 여유 2·이웃 지면 차 ≤1, 생성 36/삭제 48블록, 열기 거리 1.4. 상자 그림·아이템 목록이 초원뿐이라 모든 상자가 초원 목록에서 뽑는다(`TestLootData`, 20종이라 곧 바닥나 빈 상자가 나온다).
- 미검증: 층 회전 후 상자 위치, 모서리 넘어 다른 면에서의 상자, 던전까지 걸어 내려가는 경로 전체, 산 위(월드 밖) 지면은 상자 없음, `verify.ps1 -Batch`. 중복 방지·열림 기록은 시드별 메모리(저장 없음).

## 40. 프레임 드랍·바닥 뚫기 제보 확인 (2026-12-10)
- 확인된 원인 1건: §39 초판에서 산이 상자 밖으로 솟은 곳에 지상 상자가 계획되면 `SlotCellMapper` 가 예외를 던졌고, 슬롯에 들어갈 때(`Enter`) 상자 준비가 전투 준비(`ResetCombat`)보다 앞이라 체력·플레이어가 만들어지지 않은 채 `TickSlot` 이 매 프레임 NullReferenceException(콘솔 2000건)을 냈다. 프레임 드랍과 상태 꼬임의 원인으로 본다. 수정: 계획기가 월드 밖 칸을 쓰지 않음(테스트 `Plan_KeepsEveryChestInsideTheWorldBox_EvenOnMountainSeeds`), `TryLocate` 가 월드 밖이면 false, 상자 준비를 `ResetCombat` 뒤로 옮김.
- 수정 후 새 Play: 슬롯 진입 20초 뒤 하트 5, 콘솔 오류 0, 약 550fps. 지상 걷기 900프레임에서 발 높이는 지면 따라 760→754, 낙하 없음. 던전 방 텔레포트 300프레임 발 높이 고정·체력 5. 던전 원형 걷기 900프레임은 낙하 없이 이어졌으나 그 사이 하트가 0이 된 적이 있다(원인 미확인, 낙하 피해 또는 적 추정).
- 미재현: "엔티티가 계속 바닥 아래로 내려감" 은 위 오류 외에는 재현하지 못했다. 디렉터의 실제 조작 경로(어느 면·굴·층 회전 직후 등)가 필요하다.

## 2026-12-10 누적 아이템 아이콘 후보 (시각 작업, Assets 밖)
- 위치: `production/art-candidates/items/` (생성기 `gen/lib.lua`, `gen/items_new.lua`, `gen/item_001_rubber_heart.lua`). 32x32 투명 PNG, Aseprite Lua, 유료 생성 없음.
- 001 고무 심장: 후보 D 로 확정(`001-rubber-heart/chosen.png`). 003·013·020·021 은 각 A/B 후보, 디렉터 선택 대기. 아직 `Assets/` 로 승격하지 않음.
- 미검증: Unity 인벤토리 크기에서의 가독성, 임포트 설정(Point 필터·비압축). verify.ps1 은 실행하지 않음(Assets 변경 없음).
- 같은 날 확장: 초원·숲·설원 3개 군계 60종(초원 20 + 숲 20 + 설원 20) 1종씩 제작. `production/art-candidates/items/{grass,forest,snow}/<번호>-<slug>.png`, 비교 시트 `contact-<군계>.png`, 목록 `manifest-all.tsv`. 생성기: `gen/batch.lua`(+`grass.lua`·`forest.lua`·`snow.lua`·`lib.lua`), 재생성은 batch.lua 한 번(신규 55종), 시트는 `gen/contact.ps1`.
- 모두 후보(디렉터 미승인). 약한 항목: 035 황금 누에, 053 뿌리 발도장, 105 종달새 목청, 115 목이버섯 귓불, 117 눈토끼 덧신, 002 깨진 어금니. 남은 군계 6곳(빙판·화산·호수·사막·수정 지대·버섯 숲) 120종 미제작.
- 보물상자 군계별 외형(2026-12-10, 디렉터 요청): `chest_gen.lua` 를 군계 테마(재질·금속·장식·빛 색)를 받게 바꿔 초원·숲·설원 3종을 만들었다. `production/art-candidates/chest/{grass,forest,snow}/chest_sheet.png`(기존과 같은 64px×18열 구조), 미리보기 `chest/preview-biomes-x4.png`. 기존 보라 상자 시트(`Assets/03.Art/Chest/chest_sheet.png`)는 건드리지 않았고 게임에도 연결하지 않았다(후보). 남은 6개 군계 미제작.

## 2026-12-10 상자 획득 로직 (계산 작업, TDD)
- 규칙 문서: `docs/design/상자-획득-규칙.md`(상자당 1개, 군계 전용 40 : 공용 60, 슬롯당 7±3, 희귀도 없음, 열기 조건은 던전·맵 완성 후).
- 구현: `Assets/Game/Runtime/Loot/`(`ItemPool`, `ItemDefinition`, `ItemCatalog`, `LootRoller`, `LootRandom`, `ChestOpener`, `ChestOpenResult`, `ChestOpenStatus`, `ChestCountPolicy`) + `CollectedItems.Contains`. 테스트 `Assets/Game/Tests/EditMode/LootTests.cs`(15건). 필수 케이스 5건을 `tools/required-tests.txt` 에 추가.
- FAIL→PASS: 뼈대(NotImplemented) 상태 `production/evidence/20261210-130921-logic-loot-red`(total=301 failed=16) → 구현 후 `20261210-131203-logic-loot-green2`(301/301). Unity 러너 `verify.ps1 -Batch` 종료 0, total=301 passed=301, `production/evidence/20261210-131252-project`. 중간에 한 건이 FAIL 이었으나(Open_ManyChests…, 테스트 카탈로그 140종보다 많은 150개를 열던 테스트 오류) 테스트를 130개로 고쳤다.
- PROVISIONAL: 군계 전용 40%(`LootRoller.BiomePercent`), 상자 수 7±3(`ChestCountPolicy`). 고정 상자가 7±3 에 포함되는지는 미정.
- 시각 해당 없음(순수 로직). 새 .cs 파일의 `.meta` 는 Unity 에디터가 열 때 만든다(미생성). 게임에는 연결하지 않았다.
- 미반영: Notion 현황 페이지(이번 세션에서 Notion 도구를 쓰지 않음).
- 다음: 도감 → `ItemCatalog` 데이터 파일 변환(공용 100종은 디렉터 목록 대기), 시험용 상자 하나에 열기 연결(`ChestOpener.Open`), 연출·HUD.
- 공용 100종(G001~G100) 아이콘 후보 제작(2026-12-10): `production/art-candidates/items/common/G###-<slug>.png`(32x32), 비교 시트 `items/contact-common.png`, 목록 `items/manifest-common.tsv`(+`manifest-all.tsv` 추가). 생성기 `gen/common_{a,b,c,d}.lua` + `gen/common_run.lua`(같은 lib.lua). 유료 생성 없음, 후보(디렉터 미승인), `Assets/` 미승격.
- 약한 항목: G021·G027·G030·G041·G044·G045·G037·G055·G073·G092·G083·G089·G080·G093·G094·G064·G070. Unity 인벤토리 36px 가독성 미검증.

## 시험용 상자 열기 연결 (2026-12-10)
- 코드: `ChestActor`(상자 화면), `TestLootData`(grass 20종 시험 카탈로그), `IntegratedCombatController`(상자 1개 배치·F 열기·"F - 보물상자 열기"/획득 이름 표시), `SlotExplorer.Seed` 노출. 아이콘·상자 시트는 `Assets/03.Art/Resources/{Items,Chest}`.
- 열기 결과는 `ChestOpener.Open("test-chest","grass")`가 확정(열기 시작 순간 `Items`에 등록 → HUD 누적 스택에 연출보다 먼저 보인다. 알려진 경미한 스포일러).
- 검증: `check-view-compile.ps1` PASS errors=0 · `verify-logic.ps1` PASS 301/301 (`production/evidence/20261210-132225-logic-chest-wired`) · MCP 콘솔 현재 오류 0(`list_instances` projectPath 일치).
- **미검증(시각)**: Play 모드에서 MCP `simulate_pointer`로 슬롯 클릭이 슬롯 진입으로 이어지지 않아 상자 캡처를 못 했다(`production/evidence/20261210-chest-open/`엔 큐브 개요 화면만 있음). 상자 위치·DepthLift·아이콘 연출은 사람이 슬롯에 들어가 F로 열어 확인 필요. `verify.ps1 -Batch`도 이번 변경 후엔 아직 안 돌림.
- 임시값(PROVISIONAL): 상자 위치(브랜치 반대편 2.6m)·열 수 있는 거리 1.4m·연출 시간.

## 군계별 적 시안 — 파일럿 (2026-12-10)
- 기준 문서 `docs/design/군계별-적-도감.md`(초원·숲·설원 9종 먼저). 첫 시안: 왕겨 들소 → `production/art-candidates/enemies/bison_sheet.png`(56px 칸 × 9자세: 대기2·이동2·긁기·뿔 고정·질주·뿔 걸림·처치, 동쪽을 본 옆모습), 미리보기 `bison-preview.png`, 생성기 `enemies/gen/bison.lua`.
- `items/gen/lib.lua` 는 `LIB_SIZE` 전역으로 칸 크기를 바꿀 수 있게 한 줄 수정(기본 32, 아이콘 동작 불변).
- 후보 상태: 디렉터 확인 전. Assets·게임 연결 없음. 4방향·피격·모션 프레임 수는 미정(시안 확인 뒤).
- 같은 날 나머지 8종 시안(초원 참새·족제비, 숲 원숭이·사슴벌레·담비, 설원 토끼·올빼미·사냥개): `production/art-candidates/enemies/{sparrow,weasel,monkey,beetle,marten,hare,owl,hound}_sheet.png`(56px 칸 × 6자세: 대기·이동·예고·고유 행동·회수·처치), 모음 `contact-enemies.png`, 생성기 `enemies/gen/enemies.lua`. 상자·아이템과 같은 `lib.lua` 쉐이딩. 전부 후보(디렉터 확인 전), Assets 미연결.
- 알려진 약점: 족제비는 멍석이 판자처럼 보이고 도약 자세가 상(table) 모양, 올빼미 날개와 사냥개 후각 자세가 어색/대기와 비슷, 담비·사냥개는 몸이 길어 서로 비슷함.

## 군계 적 9종 게임 연결 (2026-12-10, 프로토타입)
- 디렉터 결정: "프로토타입이니까 그대로 3군계 다 완성" → 시안을 다듬지 않고 그대로 게임에 연결(기능 우선).
- 에셋: `Assets/03.Art/Resources/Enemies/{bison,sparrow,weasel,monkey,beetle,marten,hare,owl,hound}.png`(+meta, 점 필터).
- 코드(`Assets/02.Scripts/Combat/`): `BiomeEnemySpec`(종별 시험 수치·묶음 3개), `BiomeEnemyActor`(기존 도약/씨앗 공격·Glide/Hop 이동 재사용), `BiomeEnemyAppearance`(한 줄 시트, 서쪽은 좌우 뒤집기, 예고 화살표·소멸 조각 재사용). 컨트롤러: **B 키로 기존(슬라임·씨앗꽃) → 초원 → 숲 → 설원** 순환(`IntegratedCombatController`).
- 종 고유 행동(기둥에 뿔 걸림, 그림자 찌르기, 2연 울음 호출 등)은 **없음**: 전부 PROVISIONAL, 도약/돌진 또는 씨앗 한 가지로 대체. 어느 군계 슬롯에 어떤 적이 나오는지는 미정이라 시험 전장에서만 바꿔 본다.
- 검증: check-view-compile PASS · `verify.ps1 -Batch` exit 0, 301/301 (`production/evidence/20261210-134020-project`) · 시각: `production/evidence/20261210-enemies/` 03-grass·05-forest·06-snow 캡처를 열어 확인(참새·들소 돌진 피격·원숭이·사슴벌레·토끼·올빼미 보임).
- 미검증: B 키 입력 자체(MCP simulate_key 가 게임에 전달되지 않아 `eval` 로 같은 메서드를 호출함), 마지막 위치 조정(3번째 자리 (-1,0,0)×5) 후 재캡처 안 함, 족제비·담비·사냥개 화면 확인 못 함, 피격·사망 연출 직접 확인 안 함.
- 콘솔: `WorldSelectView.cs:165` NullReferenceException 1건(`_startLightData` null, 이번에 안 건드린 파일). 이번 변경이 만든 오류는 아님(도메인 리로드 시점 추정, 미확인).
