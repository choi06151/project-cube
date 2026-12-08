> **과거 기록 보관본 (2026-12-08 정리 시점의 `production/state.md` 전체).** 재개 지점이 아니다. 현재 상태는 `production/state.md` 를 본다.
> 작업 항목(T1~T9)별 FAIL→PASS 증거 경로·Notion 링크·미검증 목록이 여기에 있다.

# 작업 상태 / 인계 (새 세션은 여기서 재개)

갱신: 2026-12-08 · 대화 기록 없이 이 파일만으로 재개할 수 있어야 한다.
**아래 "지금 상태"만 현재 기준이다. 그 뒤 절들은 작업 순서가 섞인 과거 기록이다.**

## 지금 상태 (2026-12-08 저녁, 새 컴퓨터면 `docs/harness/setup-new-machine.md` 먼저)
**된 것**
- 큐브 화면: 시드 지형 27슬롯, 드래그 층 회전, 시작 빛, 탐험 시작 뒤 시드 잠금(T1~T3, T6~T8).
- 슬롯 클릭 → 확대 → 상세 지면 걷기(T9, 슬롯 약 1분 크기). 절 "T9" 참조.
- 플레이어 조작 시험 씬 `PlayerTestScene`(아직 지형에 미연결), 아트 후보 `Assets/03.Art/`(아직 미연결).
- 마지막 통과 검사: `verify.ps1 -Batch` total=92 passed=92 (`production/evidence/20261208-180708-t9-green`).

**구조 점검·개편 1단계 (2026-12-08, 디렉터: "전체 점검하고 개편")**
- 점검 결과(요약): ① 데이터가 두 층(복셀 `TerrainField` + 한 면 높이 지도 `DetailSurface`)이라 동굴 속·지하·모서리 넘기를 못 하고 보정값이 연쇄로 깨짐 ② 길이 단위 3종 혼재 ③ `WorldSelectView` 936줄 단일 클래스, 뷰 코드(`02.Scripts`) asmdef 없음, 코드 루트 둘, 죽은 코드(`TerrainGenerator`·`HeightField`·`SlotLayout`은 테스트에서만 사용, `DioramaTestView` 903줄은 스프라이트 하나만 사용), `Assets/Assets/` 중첩 ④ Unity 없는 컴퓨터에서 검증·시각 확인 수단 없음, 이 파일이 길어 재개 지점이 흐림.
- **디렉터 결정**: 지형 구조를 **하나의 3D 복셀 데이터로 통일**(PRD §1·`docs/harness/director-notes.md` 갱신). 이번 범위는 1단계(확인 수단)까지.
- 1단계 산출물(신규, 모두 `tools/`): `verify-logic.ps1` + `logic-tests/LogicTests.csproj`(Unity 없이 순수 로직 테스트 94개를 dotnet NUnit 으로, 필수 케이스 규칙·종료 코드는 verify.ps1 과 같음), `preview-terrain.ps1` + `terrain-preview/`(TerrainField 를 아이소메트릭 PNG 로, `-Cut` 동굴 단면, `-Rotate` 층 회전 뒤). `.gitignore` 에 `tools/**/*.csproj` 예외 추가, `AGENTS.md` §4.1 추가.
  검증: `verify-logic.ps1` → PASS total=94 passed=94(필수 케이스 전부 확인). 가짜 필수 케이스를 넣으면 종료 1(FAIL)로 잡힘을 확인하고 원복. 증거: 미리보기 `production/evidence/20261208-terrain-preview/{iso,cut}-12345.png`(열어서 확인). 로직 검증 증거 폴더는 임시 확인용이라 지움.
- **미리보기가 드러낸 현재 지형 문제(미수정)**: 노이즈가 한 옥타브·주기 22뿐이라 큰 면이 평평한 고원이고 중간 규모 기복(언덕·능선)이 없으며, 모서리 쪽 두 면에서 동시에 파여 큐브 아래 모서리가 뾰족한 다리처럼 남는다.
- **3단계 완료(코드 분리, 디렉터: "3번부터 하자")**: `WorldSelectView` 936→443줄 진행자로 줄이고 조각으로 분리 — `CubeRig`(슬롯 배치·회전 애니메이션·벌려 보기), `CubeDragController`(마우스 끌기 → 이벤트), `WorldSelectCamera`(줌·카메라·조명), `WorldSelectHud`(+`WorldSelectHudState`), `StartLightView`, `WorldSelectMode`(public enum). 동작을 바꾸지 않는 이동이다(수식·순서·직렬화 필드 이름 그대로, 씬 `WorldSelectScene` 저장 값 보존).
  `CreateHeroSprite` 도안을 `Assets/02.Scripts/Shared/PlaceholderHeroSprite.cs` 로 옮겨 확대 화면이 `DioramaTestView` 에 의존하지 않게 했다(`DioramaTestView.CreateHeroSprite` 는 얇은 위임으로 남김). asmdef 신설: `CUBE.Shared`, `CUBE.WorldSelect`(참조: CUBE.Runtime, CUBE.Shared, Unity.InputSystem). 구조 문서 `docs/architecture.md` 신설, `AGENTS.md` §2·§4.1 갱신.
  검증: 신규 `tools\check-view-compile.ps1`(UnityEngine.Modules 2021.3 + Input System 스텁으로 어셈블리별 컴파일, `tools/view-compile/`) → 분리 전·후 PASS errors=0. 오류를 일부러 넣으면 FAIL(1), WorldSelect 에서 DioramaTest 를 참조해도 FAIL(1)임을 확인하고 원복. `verify-logic.ps1` PASS 94/94.
  **미검증(Unity 없음)**: Unity 에서 컴파일·Play 동작(회전·드래그·확대·복귀·HUD 버튼), asmdef 가 Unity 에서 의도대로 잡히는지, 새 파일의 `.meta`(Unity 가 열 때 생성 — 커밋 전에 함께 추가), Unity 6 API 차이.
  **삭제 후보(디렉터 확인 전에는 지우지 않음)**: `TerrainGenerator`·`HeightField`·`SlotLayout`(T1, `TerrainTests` 만 사용 — 지우면 `TerrainTests` 와 `tools/required-tests.txt` 의 `TerrainTests.*` 필수 2건도 정리), `DioramaTestView` 나머지 약 840줄·`DioramaTestScene`(시험 장면), `Assets/Assets/` 중첩 폴더(경로 이상, 별도 확인), `DetailSurface`·`FaceWalker`(2단계 복셀 통일 때 대체).
- **다음(디렉터 확인 필요)**: 2단계 데이터 모델 통일(확대 화면을 복셀 읽기로 — 계산 작업 TDD + Unity 화면), 3단계 `WorldSelectView` 분리·asmdef, 4단계 `state.md` 정리. 지형 모양(다중 옥타브·모서리 처리)은 미리보기로 보며 먼저 손볼 수 있다.

**지형 균형·동굴 수정 (2026-12-08, 사용자: "움푹 패이기만 하고 봉우리 없음, 밸런스, 동굴 안 생김")**
- 원인: 겉면이 큐브 윗높이에서 최대 4칸 아래로만 파였고(`MaxRelief=4`, 기복 기준점이 낮은 쪽), 동굴은 지붕 없이 겉면까지 뚫려 둥근 구덩이로만 보였다.
- **인게임 카메라 더 멀리 (디렉터: "좀더 멀리서 보게")**: `SlotExplorer` 화면 반높이 기본 6→10, 최소 4→6, 최대 12→18, 진입 연출 시작 14→20(블록, PROVISIONAL). 시각 작업이라 테스트 없음, 화면 미확인(Unity 없음). 스트리밍 반경은 반높이에 비례해 자동으로 넓어진다. 맵이 48블록 슬롯이라 반높이 10이면 화면이 슬롯 한 변의 약 40%를 덮는다.
- **인게임 맵 최소화 (디렉터: "최소한으로 줄여봐")**: `BlocksPerCell` 5→3, `RampMargin` 1→0. 슬롯 한 변 80→48블록(약 10초), 면 전체 144블록. 테스트 `SlotWidth_TakesAboutTenSecondsToCross`(8~11초). 빨강: 이 값에서 단차 테스트 3개 FAIL(원인은 경사가 아니라 평지 둔덕 +1 — 가장자리 평지가 0이라 둔덕 옆 비탈과 단차 2; `BlocksPerLevel` 3→2로도 안 풀려 원복) → `BumpMinMargin`=1 추가(가장자리 평지 1 미만이면 둔덕 생략) → dotnet 72개 PASS. 효과: 이 크기에서는 평지 둔덕이 없다. 이 구조의 하한(칸당 3블록 이하는 불가: 비탈 구간이 한 단계 높이를 못 받침). 화면 미확인: 나무 격자 9·바위 분포가 48블록 슬롯에 맞는지, 카메라(반높이 7칸) 대비 맵 크기.
- **인게임 맵 더 축소 (디렉터: "더 줄이자")**: `BlocksPerCell` 7→5, `RampMargin` 2→1. 슬롯 한 변 112→80블록(약 16초), 면 전체 240블록. 테스트 `SlotWidth_TakesAboutSixteenSecondsToCross`(14~18초). dotnet 72개 PASS(테스트 범위 변경과 코드 변경을 한 번에 실행해 이번에는 단독 빨강 실행을 남기지 않았다). 이 구조의 하한: 칸당 5블록이면 비탈 한 단계(3블록)가 4블록에 걸쳐 오른다. 화면 미확인.
- **인게임 맵 과감히 축소 (디렉터: "더 축소하자 과감하게")**: `BlocksPerCell` 11→7, `RampMargin` 5→2(칸이 작아 비탈 구간이 짧아지면 인접 열 단차가 1을 넘어서, 평평한 가장자리를 줄여 비탈을 넓힘). 슬롯 한 변 176→112블록(약 22초), 면 전체 336블록. 테스트 `SlotWidth_TakesAboutTwentyTwoSecondsToCross`(19~26초). 빨강: 이름·범위 변경 후 단차 테스트 FAIL(마진 5) → 마진 2로 PASS. dotnet 72개 PASS. 화면 미확인. 한 슬롯이 카메라 화면(반높이 약 7칸) 몇 개 분량인지 눈으로 봐야 한다.
- **인게임 맵 추가 축소 (디렉터: "좀더 축소하자")**: `BlocksPerCell` 15→11. 슬롯 한 변 240→176블록(약 48초→35초), 면 전체 528블록. 테스트 `SlotWidth_TakesAboutThirtyFiveSecondsToCross`(31~39초, 빨강 48초 → 초록), dotnet 72개 PASS. 화면 미확인. 아래 바로 앞 항목(19→15)은 과거 기록.
- **인게임 맵 축소 (디렉터: "조금만 더 축소")**: `DetailSurface.BlocksPerCell` 19→15. 슬롯 한 변 304→240블록(초당 5블록 약 61초→48초), 면 전체 912→720블록. 테스트 `SlotWidth_TakesAboutHalfAMinuteToCross`(44~52초, 이름·`required-tests.txt` 갱신), dotnet 72개 PASS(빨강: 60.8초에서 FAIL). PRD "슬롯 약 1분"과 달라졌다(PRD 미수정, 디렉터 확인 필요). PROVISIONAL. 화면 미확인.
- **3차 수정 — 구조 변경 A안(디렉터 결정: "큐브 윗높이가 최고 높이라 파인 느낌 → 여유 공간 구조"; 사용자 승인)**: 상자 겉 `MinRelief`=3칸은 항상 빈 공간, 지면 깊이는 3~10칸(`MaxRelief`=10). 어떤 땅도 상자 면에 닿지 않아 윤곽이 상자가 아니라 지형이 된다(봉우리는 위로, 골짜기는 아래로).
  기복 변환은 균형형(주기 22, 배율 1.7, 기준점 중앙)으로 되돌렸다(제곱 눌림 제거). `CubeTerrainRenderer.ColorIndex`는 "지면 아래 몇 칸"(0 / ≤3 / ≤6 / 그 아래)으로 색을 나눈다.
  테스트: 새 `Terrain_IsASolidBodyFloatingInAnAirMargin_WithCaves`(여유 공간 `MinRelief>=3`, 상자 겉 땅 0, 윗면 높이 6종 이상, 고체 0.2~0.8) — 빨강: MinRelief 0에서 FAIL → 초록. dotnet 72개 PASS, 인접 기복 차 ≤1, 시드 8개 안쪽 동굴 0.08~0.28.
  **미검증(Unity 없음)**: 큐브 화면 모양, 슬롯 클릭·확대·걷기 시작 위치(바깥 슬롯은 겉 3~10칸이 비어 있음), 큐브 카메라 맞춤. 층을 돌려도 겉 여유 공간은 슬롯과 함께 바깥을 향한다(회전이 슬롯 종류를 보존)는 건 추론이며 테스트는 기존 슬롯 이동 테스트뿐.
  PROVISIONAL: MinRelief 3, MaxRelief 10.
- **2차 수정(사용자: "솟은 느낌이 아니라 큐브가 파인 느낌")**: 기복을 제곱으로 눌러 낮은 땅이 넓게 깔리고 높은 곳은 좁은 봉우리로만 솟게 했다(평균 기복 ≈ 0.55~0.8×최대, 봉우리 5~18%). 주기 24, 배율 1.2, 기준점 36000, 동굴 굵기 7000. 고체 비율 하한 0.35. dotnet 72개 PASS, 인접 기복 차 ≤1.
  한계: 큐브 윗높이가 상한이라 봉우리는 큐브 바깥으로 못 나간다(겉면이 낮게 파이고 봉우리만 원래 면까지 닿는 구조).
- 1차 수정(`TerrainField`): `MaxRelief` 4→8, 주기 22, 기준점 중앙(평균 기복 ≈ 0.45×최대) → 봉우리(기복 ≤1)·골짜기(≥7)가 모두 10% 이상. 동굴은 지붕 2칸을 남기고 겉면 밑에만 뚫고, 입구 구역(`MouthZone`)에서만 지붕을 뚫는다.
  `IsGroundInWorld`(동굴 무시·면 기준 깊이) 추가, `DetailSurface`가 이것으로 지면 높이를 읽는다(동굴 입구 구덩이·모서리 칸 때문에 단차가 생기는 것 방지).
- 테스트: `TerrainFieldTests`에 `SurfaceRelief_HasBalancedPeaksAndValleys`, `Caves_AreRoofedChambersBelowTheSurface_NotJustPits` 추가, 고체 비율 하한 0.6→0.45·바깥 칸 하한 0.1→0.03(깊은 골짜기 때문).
- 검증: 이 컴퓨터에 Unity 6000.3.22f1 이 없어 `verify.ps1 -Batch` 는 못 돌렸다(editor-install FAIL). 대신 순수 C# 테스트를 `dotnet test`(NUnit)로 실행:
  수정 전 18개 중 새 테스트 2개 FAIL(MaxRelief 4, 지붕 있는 동굴 비율 0.77) → 수정 후 `PlayerMotionTests` 제외 전체 72개 PASS. 시드 8개 측정: 인접 기복 차 ≤1, 안쪽 동굴 비율 0.15~0.35.
- PROVISIONAL(확정 아님): 기복 최대 8, 주기 22, 배율 1.7, 기준점 28500, 동굴 굵기 8000, 지붕 2칸, 입구 노이즈 주기 12·기준 41000.
- **미검증**: Unity 화면(큐브 겉면 봉우리·동굴 입구가 보기 좋은지, 확대 지면 높이 최대 32블록이 카메라에 맞는지)·`verify.ps1 -Batch` 전체. Unity 가 있는 컴퓨터에서 `-Batch` 와 `WorldSelectScene` Play 캡처로 확인.
- 한계: 상세 지면은 여전히 동굴 속이 없다(동굴 무시). 큐브 화면에서는 입구와 지붕 밑 방이 `IsSolid`로 그려진다.

**다음에 할 일**
1. T9 확대 화면을 **아직 눈으로 확인하지 않았다.** `WorldSelectScene` Play → 슬롯 클릭 → 캡처 확인·크기 비율 조정.
2. 확인 뒤 T9 Notion 페이지 작성(미작성).
3. 이후 후보: 플레이어를 상세 지면에 연결, 아트 스킨을 새 지형에 다시 맞추기(옛 투입 지점 `EnterDiorama()`는 없어짐),
   상세 지면의 동굴·컷어웨이, 모서리 넘기.

**디렉터 확인 대기**
- 플레이어 후보 v4 외형·모션, 아트 후보(작은 큐브 소품) 채택 여부.
- 상세 군계·통로 알고리즘(T4)은 규칙을 정해야 시작할 수 있다.

**알려진 문제**: Play 중 스크립트가 재컴파일되면 `OnGUI` NullReferenceException 반복(Play 재시작). `Assets/Assets/` 중첩 폴더 미정리.
**승인된 비용**: 없음. **디렉터 지시·아트 결정 요약**: `docs/harness/director-notes.md`.
**첫 명령**: `powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1`

---

## (과거) 하네스 인수 검증 우선순위 — 이미 통과함
**하네스 인수 검증이 게임 개발(T1 등)보다 우선한다.** 새 작업자가 "하네스 인수 검증을 수행하라"를 받으면 아래 절차를 수행하고,
끝나면 이 파일 맨 아래 "인수 검증 기록"에 결과를 **추가**한다. 인수 검증이 끝나기 전에 게임 기능(T1)을 시작하지 않는다.

### 인수 검증 절차 (프로젝트 문서만으로 수행 가능해야 한다)
1. `AGENTS.md` §4·§6, `docs/harness/verification.md`를 읽는다. **열린 사용자 에디터를 닫지 않는다.** 원본 `Assets`·`ProjectSettings`를 수정하지 않는다(주입은 복사본에만 일어난다).
2. 프로젝트 식별: `powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1` (기대: project/editor-install PASS, 테스트 0개라 종료 3).
3. 판정 로직: `... tools\verify.ps1 -SelfTest judge` → 기대 종료 0, `cases=21 ok=21 mismatch=0` (Unity 불필요).
4. **실제 Unity 실패 재현**: `... tools\verify.ps1 -Batch -SelfTest fail` → 기대 종료 **1**, `total=1 passed=0 failed=1`, `[selftest] ... HARNESS_OK`. (`Calc.Add = a-b` 결함을 **복사본**에 주입)
5. **수정 후 통과**: `... tools\verify.ps1 -Batch -SelfTest pass` → 기대 종료 **0**, `total=1 passed=1`, `HARNESS_OK`. (`Calc.Add = a+b`, 한 줄만 다름)
6. 4와 5는 **직렬**로 실행한다(공유 배치 캐시 `%LOCALAPPDATA%\cube-batch\`). 각 실행의 `production\evidence\<타임스탬프>-selftest-*\results.xml`을 열어 수치를 확인한다.
7. 결과(실제 종료 코드, 수치, 증거 경로, 다음 실행 명령)를 "인수 검증 기록"에 **추가**한다. 기존 증거 폴더는 지우지 않는다.
- 두 모드의 의미: `fail` = 결함이 있는 코드를 실제 Unity 테스트가 잡아 FAIL(1)로 보고되는지. `pass` = 최소 수정 후 같은 테스트가 PASS(0)로 보고되는지.

## 이번 보완 작업의 결과 (2026-12-08, 이번 세션에서 실제 실행; 아래 "과거 기록"과 구분)
| 항목 | 상태 |
|---|---|
| 1. 승인 기준 통일 | 완료(문서 검토). `AGENTS.md` §6이 원본, PRD·art-pipeline·verification·state를 맞춤. 대표 사례 대조: `production/evidence/20261208-approval-consistency.md` |
| 2. 검증기 판정 수정 | 완료. 실패→수정→통과 증거 있음(아래 표) |
| 3. 독립 인수 검증 | 맨 아래 "인수 검증 기록" 참조 |

| 단계 | 명령 | 종료 코드 | 결과 | 증거 |
|---|---|---|---|---|
| 수정 전(legacy 로직) | `verify.ps1 -SelfTest judge -Label judge-before-legacy` | **1** | cases=21 ok=11 **mismatch=10** (전부 skipped→PASS, 부분 통과→PASS, 깨진 XML→예외, 필수 케이스 누락→PASS, 에디터 없음+배치 PASS→종료 2 등) | `production/evidence/20261208-152000-judge-before-legacy/judge-report.txt`, 원본 스크립트 `production/evidence/20261208-judge-before/verify.ps1.orig` |
| 수정 후 | `verify.ps1 -SelfTest judge -Label judge-after-fix` | **0** | cases=21 ok=21 mismatch=0 | `production/evidence/20261208-152017-judge-after-fix/judge-report.txt` |
| 에디터 미연결 격리 재현 | `-ProjectRoot tools\fixtures\noeditor [-Batch -JudgeXml ...]` 5건 | 0 / 3 / 1 / 3 / 3 | 배치 PASS+에디터 없음=0, 배치 FAIL+에디터 없음=1. 대화형 케이스는 테스트 0개라 NO_TESTS(3)가 우선(NOT_CONNECTED는 표에 별도 표시). 대화형 NOT_CONNECTED=2 는 judge 픽스처가 검증 | `production/evidence/20261208-isolated-no-editor.txt` |
| 실제 Unity 실패 | `verify.ps1 -Batch -SelfTest fail` | **1** | total=1 passed=0 failed=1 skipped=0 inconclusive=0, unityExit=2, HARNESS_OK | `production/evidence/20261208-152041-selftest-fail/{results.xml,unity.log}` |
| 실제 Unity 통과 | `verify.ps1 -Batch -SelfTest pass` | **0** | total=1 passed=1 failed=0 skipped=0 inconclusive=0, unityExit=0, HARNESS_OK | `production/evidence/20261208-152241-selftest-pass/{results.xml,unity.log}` |

- 미재현: 실제 Unity 컴파일 오류·크래시(비정상 종료)는 XML 픽스처/종료 코드 가정으로만 검증했다.
- MCP(이번 세션, 대화형): ① 도구 노출 = unity-editor-mcp 도구가 지연 로드로 보임(`test run` 전용 도구 없음). ② `list_instances` → `Main Editor` pid 38668, `projectPath` 일치. ③ 콘솔 `console status` groundTruth error 4, `compilationFailed=false` —
  오류는 `Animmal/Vertical Fog`·`Fade` 셰이더의 `_CameraDepthTexture_TexelSize` 재정의(사용자가 가져온 `KUBIKOS - World` 에셋 계열), 이번 작업과 무관(조회 시점에 이미 존재).
- 변경 파일: 수정 `AGENTS.md`(§4·§6), `CLAUDE.md`(MCP 절), `docs/PRD-prototype.md`, `docs/harness/art-pipeline.md`, `docs/harness/verification.md`, `tools/verify.ps1`, `production/state.md`.
  신규 `tools/lib/Judge-TestResult.ps1`, `tools/required-tests.txt`, `tools/fixtures/results/*`(XML 9 + expectations.csv), `tools/fixtures/noeditor/`, `production/evidence/20261208-*`.
  기존 설정(`.claude/settings.json` 등)과 사용자 작업(Assets·`production/art`)은 수정하지 않았다.

## (과거) T2 직후 단계
하네스 인수 검증 통과. **T1, T2 완료(2026-12-08)**. 다음: 확인용 시각 장면(시각 작업), T2b(3D 지형 표본 추출, 계산 작업), T3(시작 빛 좌표 고정). 승인된 비용: 없음(유료 생성 작업 미승인).

## T1 결과 (2026-12-08, 이번 세션에서 실제 실행)
| 단계 | 명령 | 종료 코드 | 결과 | 증거 |
|---|---|---|---|---|
| 실패(스텁: 시드 없는 백색 잡음) | `verify.ps1 -Batch -Label t1-red` | **1** | total=3 passed=1 failed=2 (결정성·경계 연속성 FAIL, 컴파일 오류 아님) | `production/evidence/20261208-153938-t1-red/results.xml` |
| 통과(값 노이즈 구현) | `verify.ps1 -Batch -Label t1-green` | **0** | total=3 passed=3 failed=0 skipped=0 inconclusive=0 | `production/evidence/20261208-154154-t1-green/results.xml` |
- 콘솔(MCP, 작업 후): `compilationFailed=false`, 오류 5개 = 기존 셰이더 오류 4개(KUBIKOS 계열) + Unity 조직 정보 네트워크 오류 1개. 이번 작업과 무관. 작업 전 수치는 이 세션에서 측정하지 못했다(이전 세션 기록은 4개).
- 시각 해당 없음(순수 로직).
- 변경 파일(신규): `Assets/Game/Runtime/CUBE.Runtime.asmdef`, `Assets/Game/Runtime/World/{HeightField,SlotLayout,TerrainGenerator}.cs`,
  `Assets/Game/Tests/EditMode/{CUBE.Tests.EditMode.asmdef,TerrainTests.cs}`. 수정: `tools/required-tests.txt`(핵심 케이스 2개), `AGENTS.md`(§3.1 C# 컨벤션, §3.2 Notion).
- PROVISIONAL(확정 아님): 슬롯 크기 16셀, 시험 시드 12345, 단일 옥타브 값 노이즈(최대 높이 8, 격자 주기 16), 인접 셀 높이 차 상한 1.0. PRD에 올리지 않았다.
- 미구현·범위 밖: 3×3×3 중 **수직(Y) 층 분할**은 모델링하지 않았다(3×3 수평 슬롯 높이장만). 재질 연속성(PRD 기준 2의 "재질")도 미구현.
- Notion 현황 페이지(비공개 초안): https://app.notion.com/p/430e0826c84c815a8b92dc485c24b2a3 — 위치 미지정이라 워크스페이스 비공개 초안이다.
- 새 C# 코드는 AGENTS.md §3.1 기준으로 점검함(PascalCase/`_camelCase`, Allman, `///` 문서 주석, 파일당 타입 하나).

## T2 결과 — 층 회전·배치 계산 (2026-12-08, 이번 세션에서 실제 실행, 계산 작업이라 TDD)
| 단계 | 명령 | 종료 코드 | 결과 | 증거 |
|---|---|---|---|---|
| 실패(스텁: 회전이 아무것도 안 함) | `verify.ps1 -Batch -Label t2-red` | **1** | total=28 passed=20 failed=8 (컴파일 오류 아님). 실패 8개 = 90° 회전 3축, 슬롯 이동 2, 층 단위 변화, 섞은 뒤 되돌리기, 칸 대응 | `production/evidence/20261208-161143-t2-red/results.xml` |
| 통과(구현) | `verify.ps1 -Batch -Label t2-green` | **0** | total=28 passed=28 failed=0 skipped=0 inconclusive=0 (T1 3개 + T2 25개) | `production/evidence/20261208-161351-t2-green/results.xml` |
- 스텁에서 우연히 통과한 테스트가 일부 있었다(코어 방향, 섞은 뒤 칸 대응 등: 스텁이 회전을 안 하면 참이 되는 검사). 구현 뒤에는 의미 있는 검사다.
- 콘솔(MCP, 작업 후): `compilationFailed=false`, `groundTruth` 오류 0. 세션 누적 오류 카운터는 8 → 33으로 올랐지만 항목별 내용은 조회하지 못했다(필터가 안 먹음).
  에디터 로그에서 `error CS` 0건, `Assets/Game` 관련 오류 0건(가져오기 로그뿐)을 확인했다. 늘어난 항목의 정체는 미확인(기존 셰이더 오류 재보고로 추정, 추정일 뿐).
- 시각 해당 없음(순수 계산). 확인용 장면은 아직 없다.
- 새 코드(`Assets/Game/Runtime/World/`): `Axis`, `Int3`, `Orientation`(90° 방향 24가지 행렬), `SlotPose`, `CubePlacement`(27슬롯 배치, 코어 구분, `RotateLayer`), `SlotCellMapper`(월드 칸 → 원본 칸).
  테스트(`Assets/Game/Tests/EditMode/`): `OrientationTests`, `CubePlacementTests`, `SlotCellMapperTests`, 보조 `ScrambleHelper`. `tools/required-tests.txt`에 핵심 6개 추가.
- PROVISIONAL(확정 아님): 매핑 테스트의 슬롯 한 변 4칸(작게 잡은 전수 검사용).
- 달성한 PRD 기준: 3(회전 후 복원, 여러 번·무작위 섞은 뒤 되돌림), 7(지형이 슬롯과 함께 이동: 월드 칸이 항상 그 슬롯 안의 원본 칸으로 대응, 1:1, 이웃 유지). 코어 슬롯 구분(26+1)과 Y축 층 분할 구조도 반영.
- **아직 안 한 것**: ① T1의 높이장을 3D(Y 포함)로 읽는 지형 표본 추출과 세계 높이 범위 조정(슬롯 3층 채우기) — T2b ② 확인용 시각 장면(색 큐브 27개, 키보드 회전) ③ 드래그 입력·애니메이션 ④ 경계면에서 군계 영역 섞이기.
- Notion T2 현황 페이지(비공개 초안, 위치 미지정): https://app.notion.com/p/430e0826c84c813da144f9f413e76fcb

## WorldSelectScene — T2 확인용 시각 장면 (2026-12-08, 시각 작업이라 테스트 없이 캡처로 확인)
- 씬: `Assets/01.Scenes/WorldSelectScene.unity`. 스크립트: `Assets/02.Scripts/WorldSelect/WorldSelectView.cs`(런타임), `Assets/02.Scripts/Editor/WorldSelectSceneBuilder.cs`(메뉴 `CUBE/Build WorldSelectScene`, 씬 재생성; 열린 씬은 건드리지 않음).
- 하는 일: 27개 슬롯을 색 큐브로 그리고 키보드로 층을 돌려 본다. 계산은 T2의 `CubePlacement`가 하고 화면은 결과만 그린다(회전은 층을 한 덩어리로 0.3초 애니메이션).
  키: X/Y/Z 축, 1/2/3 층, Q/E 회전 -/+, R 초기화, Space 분해 보기. HUD에 축·층·이동 횟수·"same as initial/changed" 표시. 아이소메트릭 직교 카메라, 화면 비율에 맞춰 자동 맞춤.
  슬롯마다 윗면(어두운 표식)·오른쪽(흰 표식)을 붙여 방향이 보이게 했다. 선택한 층은 밝게 강조.
- 증거(캡처를 열어 확인함): `production/evidence/20261208-worldselect-check/` — 01(비율 오류 첫 시도, 참고용), 02 초기, 03 위층 Y 회전, 04 X 층 회전, 05 되돌림(02와 동일, Moves 4, same as initial), 06 분해 보기.
- 렌더러: 프로젝트 기본(2D)이 3D를 못 그려서 기존 `Renderer3D_HD2D`(UniversalRP 렌더러 목록 1번)를 카메라에 지정했다. 설정은 수정하지 않았다.
- 시험 방법: 이 씬을 열고 Play. 입력은 새 Input System(`activeInputHandler: 1`) 키보드 폴링. 캡처 시에는 같은 메서드를 eval 리플렉션으로 호출했다(실제 키 입력은 시험하지 못함).
- **미검증**: ① 실제 키보드 입력(X/Y/Z, 1/2/3, Q/E, R, Space)을 눌러 보지 않았다. ② 분해 보기에서도 아이소메트릭 겹침 때문에 금색 코어 슬롯이 화면에 안 보였다(코어 위치·방향은 테스트로만 검증). ③ 모바일 터치 없음. ④ 이 장면은 확인용 도구이고 아트 시안이 아니다.
- **마우스 드래그 회전 추가(2026-12-08)**: 큐브 면을 누르고 끌면 끈 방향에 맞는 축·층이 자동으로 정해지고(루빅스 큐브 방식), 끄는 동안 층이 손을 따라 돌고, 놓으면 가까운 90°로 맞춰진다(PRD 확정 사항). 짧게 끌고 놓으면 원래대로 돌아가며 이동 횟수에 안 잡힌다.
  구현: `WorldSelectView`의 `HandleMouse`/`BeginPress`/`BeginDrag`/`UpdateDrag`/`EndDrag`(본체 충돌체로 누른 면을 찾음). 회전 계산은 그대로 `CubePlacement.RotateLayer`.
  증거: `production/evidence/20261208-worldselect-check/07-mouse-dragging.png`(끄는 도중 -54°), `08-mouse-released-snapped.png`(놓은 뒤 90°로 맞춤, Moves 1).
  확인 결과(Input System에 합성 마우스 이벤트를 넣어 시험): 앞쪽 층을 끌어 -86°에서 놓음 → 정확히 -90°로 맞춰졌고 배치가 `RotateLayer(Z, 0, -1)` 계산 결과와 완전히 같음. 약 15°만 끌고 놓음 → 원위치, 이동 횟수·배치 변화 없음.
  시험을 위해 `InputSystem.settings`의 `backgroundBehavior`·`editorInputBehaviorInPlayMode`를 임시로 바꿨고 **원래 값으로 되돌렸다**(메모리 상 값만, 별도 설정 파일 없음).
  **미검증**: 사람이 실제 마우스로 끄는 느낌(조작감·민감도 `_dragSlotsPerQuarterTurn` 1.8은 PROVISIONAL), 안 보이는 면(+X·+Z·아랫면)을 직접 끌기, 분해 보기 상태에서의 드래그, 터치 입력.
- **민감도 낮춤 + 가로형 결정(2026-12-08, 게임 디렉터 "너무 예민해서 좀만 줄이자 / 가로형 게임으로 만들거야")**:
  - 드래그 민감도: `_dragSlotsPerQuarterTurn` 1.2 → **1.8**(PROVISIONAL, 값이 클수록 둔함). 코드 기본값과 **씬에 저장된 값(1.8)** 모두 바꿨다(씬 값이 남아 있으면 코드 기본값만 바꿔도 적용 안 됨). 같은 합성 드래그가 약 -86° → 약 -57°가 될 것으로 계산했으나 **합성 입력 재시험은 하지 않음(미검증)**; 사람이 직접 끌어 확인 필요.
  - 가로형: PRD 개요에 반영(디렉터 결정). `PlayerSettings` 자동 회전을 가로(Left/Right)만 허용하도록 변경(세로·거꾸로 해제). 컴파일 오류 없음.
  - 증거: `production/evidence/20261208-worldselect-check/09-landscape-1920x1080.png` — 1920×1080 렌더텍스처로 캡처, 큐브 전체가 화면에 들어옴(직접 열어 확인).
  - 참고: 에디터 Game 뷰가 세로(1080×2400)로 설정돼 있었다. 가로 해상도(예: Full HD 1920×1080)로 바꿔야 에디터에서 가로로 보인다.
- 설정 파일 주의: 기준선 해시 대비 `ProjectSettings/ProjectSettings.asset`, `ProjectSettings/EditorBuildSettings.asset`, `Assets/Settings/UniversalRP.asset`이 달라져 있다. `UniversalRP.asset`은 기존 HD2D 작업의 3D 렌더러 추가 때문이고,
  나머지 둘은 이 작업에서 의도적으로 수정하지 않았으나 누가 바꿨는지는 확인하지 못했다(버전관리 없음).
- 콘솔: `compilationFailed=false`, 이 작업이 만든 오류 0. 누적 오류 카운터 상승(8→34)의 원인은 확인됨: 원래 열려 있던 `Demo8`(KUBIKOS 데모)을 다시 열 때마다 기존 `Animmal/Vertical Fog` 셰이더 오류와 조명 데이터 경고 2개가 재보고된다.
- 작업 뒤 열린 씬을 원래의 `Demo8`로 복원함(저장 안 된 변경 없음 확인 후).
- **경로 이상(사용자 확인 필요)**: 에셋 폴더가 `Assets/Assets/{ArtRef,KUBIKOS - World,PixelPipeline}`로 옮겨져 있다(중첩 `Assets/Assets`는 실수로 보인다). 코드는 옛 경로를 하드코딩한다 —
  `PixelPipelineImporter.Root = "Assets/PixelPipeline/Generated"`, `HD2DArtRefBuilder`의 `Assets/KUBIKOS - World/...`·`Assets/ArtRef/` — 그대로 두면 HD2D 시안 재생성이 실패하고 PixelPipeline 가져오기는 새 `Assets/PixelPipeline/` 폴더를 따로 만든다.
  문서의 옛 경로(`AGENTS.md` §8, PRD, art-pipeline, 이 파일)도 어긋난다. 수정하지 않고 보고만 했다.

## T3 결과 — 시작 빛 월드 좌표 고정 (2026-12-08, 계산 작업이라 TDD) + 우측 하단 테스트 버튼
| 단계 | 명령 | 종료 코드 | 결과 | 증거 |
|---|---|---|---|---|
| 실패(스텁: 빛이 슬롯을 따라감) | `verify.ps1 -Batch -Label t3-red` | **1** | total=34 passed=32 failed=2 (컴파일 오류 아님) | `production/evidence/20261208-165112-t3-red/results.xml` |
| 통과(빛 칸에 현재 놓인 슬롯 조회) | `verify.ps1 -Batch -Label t3-green` | **0** | total=34 passed=34 failed=0 skipped=0 inconclusive=0 | 최신 `production/evidence/*-t3-green/results.xml` |
- 코드: `Assets/Game/Runtime/World/StartLight.cs`(빛 칸 `Cell`, `SlotIdUnderLight`), 테스트 `Assets/Game/Tests/EditMode/StartLightTests.cs`(6개), `tools/required-tests.txt`에 핵심 2개 추가. PRD 기준 6 달성(계산 부분).
- PROVISIONAL(확정 아님): 시작 빛 칸 (2,2,1), 시험 시드 12345(`WorldSelectView`).
- 버튼(시각 작업): `WorldSelectView.OnGUI` 우측 하단 "Reset world seed (test)". 누르면 시드를 시험 시드로 되돌리고 배치를 최초 상태로 초기화(R 키와 같은 `ResetWorldSeed`). HUD에 World seed와 "Start light cell / Slot under light" 추가.
  증거(캡처를 열어 확인): `production/evidence/20261208-t3-check/02-play-button.png`(버튼·HUD 표시).
- **T3b (2026-12-08, 사용자: "시드 초기화해도 광원 위치가 안 바뀐다, 광원도 랜덤으로")**: 빛 칸을 시드에서 정한다. `StartLight.ForSeed(seed).Cell`(자체 정수 해시, 코어 제외 26칸), `SlotIdUnder(placement)`. 버튼/R 키 = **새 무작위 시드를 뽑고** 빛 칸을 다시 정하고 배치를 최초로 되돌림(이전 "시험 시드로 되돌림" 해석을 바꿨다).
  | 실패(스텁: 시드 무시) | `verify.ps1 -Batch -Label t3b-red` | **1** | total=37 passed=35 failed=2 | `production/evidence/*-t3b-red/results.xml` |
  | 통과 | `verify.ps1 -Batch -Label t3b-green` | **0** | total=37 passed=37 failed=0 | `production/evidence/*-t3b-green/results.xml` |
  화면: `20261208-t3-check/09-seed-reset-b.png`(eval로 `ResetWorldSeed` 호출: 시드 932534533, 빛 칸 (1,0,1)→(1,2,2)로 이동, 열어 확인). 빛 구는 칸에서 큐브 바깥 방향으로 띄운다.
  **한계**: 카메라에서 안 보이는 면(뒷면·아랫면) 칸이 걸리면 구가 큐브에 가려진다(HUD 칸 좌표는 항상 표시). 버튼 실제 클릭은 여전히 미검증(MCP 합성 입력 불가). `required-tests.txt`의 옛 케이스명 1개를 새 이름으로 바꾸고 다양성 케이스 1개 추가.
- **T3c (2026-12-08, 사용자: "광원은 항상 카메라에 보이는 위치에서만, 큐브의 위·앞·옆만")**: 빛 칸 후보를 카메라에 보이는 면(+Y 윗층, -X, -Z 면)에 닿는 코어 아닌 19칸으로 제한. `StartLight.IsOnVisibleFace`. 카메라(35.26°, 45°)에 맞춘 PROVISIONAL이라 카메라가 바뀌면 같이 바꾼다. 구는 보이는 면 쪽으로만 띄움.
  | 실패(스텁: 전 칸 허용) | `verify.ps1 -Batch -Label t3c-red` | **1** | total=39 passed=37 failed=2 | `production/evidence/*-t3c-red/results.xml` |
  | 통과 | `verify.ps1 -Batch -Label t3c-green` | **0** | total=39 passed=39 failed=0 | `production/evidence/*-t3c-green/results.xml` |
  화면: `20261208-t3-check/10-visible-only-a.png`(칸 (0,2,1)), `11-visible-only-b.png`(칸 (1,1,0)) — 둘 다 구가 보임(열어 확인). 6회 초기화 칸 전부 보이는 면. `required-tests.txt` 갱신(보이는 면 케이스 3개).
- **슬롯 선택 → 줌인 → 확대(인게임) 진입 (2026-12-08, 시각·기능 작업, 지형 알고리즘 앞 단계)**: `WorldSelectView`에 `ViewMode`(Overview/ZoomingIn/InSlot/ZoomingOut) 추가.
  큐브를 **끌지 않고 클릭**하면 그 슬롯으로 카메라가 이동·확대(0.6초, 위치·직교 크기 보간)하고 이웃 슬롯·빛 구는 도착 시 숨긴다. 확대 화면은 **지형 없는 자리표시자**: 슬롯 월드 윗면 위에 빨간 캡슐, WASD로 카메라 기준 이동(슬롯 윗면 안으로 제한), Esc 또는 우측 하단 "Back to cube (Esc)" 버튼으로 줌아웃. 확대 중엔 회전·시드 버튼 비활성.
  PROVISIONAL(확정 아님): 줌 0.6초, 확대 직교 크기 1.1, 캡슐 크기·이동 속도 0.35, 바닥은 "월드 위쪽을 향한 면"(슬롯이 눕혀져도 그 면). 확대 화면의 실제 규모(슬롯 약 300칸)와 지형은 지형 작업에서 정한다.
  PRD §1 5항("배치를 확정하면 카메라가 시작 좌표로 확대")과의 관계: 지금은 **아무 슬롯이나 클릭하면 진입**한다. 배치 확정 단계와 시작 빛 슬롯으로의 자동 확대는 아직 없다(디렉터 결정 필요).
  증거(열어 확인): `production/evidence/20261208-slot-zoom/` — 02 도착(슬롯 26), 03·04 줌 중간(8초로 늘려 캡처), 05 도착(슬롯 4). 줌아웃 뒤 개요 복귀는 eval 로 모드·카메라 크기 확인(Overview, 2.96).
  `verify.ps1 -Batch -Label slot-zoom`: 종료 0, total=39 passed=39 failed=0(새 FAIL 없음).
  **미검증**: ① 실제 마우스 클릭으로 진입, WASD 걷기(합성 입력이 안 먹어 `EnterSlot`/`ExitSlot`를 eval 로 호출함), 버튼 클릭 ② 확대 중 이동 제한 경계 ③ 모서리 넘기·중력 전환(PRD 8)은 이후 작업.
- **T6 — 큐브 원본 3D 지형 `TerrainField` (2026-12-08, 계산 작업이라 TDD, 디렉터가 아래 3가지 가정을 확인함)**
  가정(확정): ① 큐브 = 속이 찬 덩어리 + 바깥 6면 겉면 기복 + 내부 동굴 ② 층을 돌려도 지형은 다시 만들지 않고 슬롯과 함께 이동하므로 돌린 뒤 경계가 어긋나는 건 정상(경계 군계 혼합은 나중) ③ 확대 화면 상세 지형(T5)은 이 개요 데이터를 윤곽으로 따로 만든다.
  구현: `Assets/Game/Runtime/World/TerrainField.cs` — `IsSolid(원본 월드 칸)`, `IsSolidInWorld(배치, 월드 칸)`(기존 `SlotCellMapper` 사용), `ReliefAt`, `DepthOf`. 정수 고정소수점 3D 값 노이즈(플랫폼 무관 결정적). 겉면 기복 0~4칸, 동굴 = 두 노이즈 등고면 교차. 테스트 `Assets/Game/Tests/EditMode/TerrainFieldTests.cs`(9개).
  | 단계 | 종료 | 결과 | 증거 |
  |---|---|---|---|
  | 실패(스텁: 항상 빈 공간) | 1 | total=48 failed=4 (다른 시드·고체 비율·섞은 뒤 지형 변화·동굴 연결) | `production/evidence/20261208-172823-t6-red2/results.xml` (첫 실행 `-172642-t6-red`는 동굴 검사가 헐거워 3개 실패라 보강 후 재실행) |
  | 구현 첫 시도 | 1 | failed=1: 기복 늘림 2.2배로 이웃 사이 기복 차 2(인공 단차) — 테스트가 실제 결함을 잡음 | `production/evidence/20261208-173036-t6-green/results.xml` |
  | 수정 후 통과 | **0** | total=48 passed=48 failed=0 skipped=0 inconclusive=0 | `production/evidence/20261208-173245-t6-green2/results.xml` |
  수정: 격자 주기 12→14, 늘림 배율 2.2→1.5, 기복 기준점 26000(평지 더 많게). 에디터 eval 통계(슬롯 16, 시드 4개): 고체 비율 0.68~0.72, 바깥 칸 고체 0.19~0.28, 이웃 기복 차 최대 1.
  PROVISIONAL(확정 아님): 슬롯 16칸(월드 48), 최대 기복 4, 노이즈 주기(기복 14, 동굴 10·14), 동굴 굵기 7000/65535, 기복 배율·기준점. PRD에 올리지 않음.
  `required-tests.txt`에 핵심 5개 추가. 시각 해당 없음(순수 계산, 화면 표시는 다음 단계). 기존 T1 `TerrainGenerator`/`HeightField`와 테스트는 지우지 않고 그대로 둠(정리 여부는 화면 연결 뒤 결정).
  **미검증/한계**: 동굴이 겉면 어디에 입구를 내는지·모양은 눈으로 안 봤다(통계와 연결성 테스트만). 시나리오 A/B(능선 횡단, 동굴 단면 노출)는 아직 아니다(T4, 규칙 결정 필요). 군계 없음. 곡면 없음.
  다음: 2단계 — 큐브 화면에 실제 지형 겉면 표시(시각 작업), 그다음 슬롯 클릭 → 확대 지형 연결(T5 상세 층).
- **T9 — 탐험 크기 비율 맞추기 + 디오라마 느낌 복원 (2026-12-08, 사용자: "우선 크기 비율부터 맞추자", 상태: 계산 완료 · 화면 미확인)**
  슬롯 한 변 304블록(초당 5블록 약 61초), 면 전체 912블록. 큐브를 확대한 뒤 흰 페이드로 상세 지면(블록 1개 = 1단위)으로 바뀐다. 비율·조명은 `DioramaTestScene`과 같고(캐릭터 약 1블록, 화면 반높이 6), 나무·꽃·작은 바위·그림자를 되살렸다. 상세 지면은 큐브 지형의 겉면 높이를 윤곽으로 만든다.
  코드: `Assets/Game/Runtime/World/DetailSurface.cs`(계산, TDD), `Assets/02.Scripts/WorldSelect/DetailWorld.cs`(구획 스트리밍·장식), `SlotExplorer.cs`·`WorldSelectView.cs` 수정, `TerrainField.Seed` 추가.
  FAIL→PASS: `production/evidence/20261208-180337-t9-red2/results.xml`(total=92 failed=7) → `20261208-180708-t9-green`(종료 0, total=92 passed=92; 다른 세션의 플레이어 테스트 포함).
  PROVISIONAL(확정 아님): 칸당 19블록, 깊이 한 단계 3블록, 최저 높이 8, 나무 격자 9·45%, 꽃·바위 비율, 확대 전환 수치.
  **미검증**: Play 화면 전부(에디터에서 사용자가 `PlayerTestScene`을 Play 중이어서 중단하지 않았다). 재검증: Play 종료 후 `WorldSelectScene`에서 슬롯 클릭 → 캡처.
  **한계**: 상세 지면에는 동굴 속이 없다(입구는 낮은 땅으로만 보임). 컷어웨이·모서리 넘기 없음. 층을 돌려 어긋난 경계는 완만한 비탈이 된다.
- **T8 — 실제 지형 연결: 큐브 전체 = 하나의 이어진 지형 (2026-12-08, 사용자: "큐브를 진짜 확대한 것처럼 모든 슬롯이 연결돼 있어야")**
  큐브 화면이 `TerrainField`의 지형을 슬롯별 메시로 그린다(틈 없음, 층 회전 때 지형이 함께 이동, 새 시드면 다시 생성). 슬롯 바깥면을 클릭하면 장면을 바꾸지 않고 같은 큐브로 카메라가 다가가며 그 면이 바닥이 된다. 캐릭터는 그 면 전체를 걸어 다른 슬롯으로 넘어간다. Esc 로 줌아웃.
  **`DioramaTestView` 교체 화면은 제거**(파일·`DioramaTestScene`은 남음, 도트 캐릭터 스프라이트만 재사용). 이전 T-항목의 "확대 화면 = 디오라마", 흰색 페이드, 색 큐브 설명은 과거 기록이다.
  코드: `Assets/Game/Runtime/World/FaceFrame.cs`·`FaceWalker.cs`(계산, TDD), `Assets/02.Scripts/WorldSelect/CubeTerrainRenderer.cs`·`SlotExplorer.cs`(시각), `WorldSelectView.cs`.
  FAIL→PASS: `production/evidence/20261208-174535-t8-red/results.xml`(total=63 failed=8) → `20261208-175402-t8-final`(종료 0, total=63 passed=63). `required-tests.txt`에 3개 추가.
  Play 확인(eval 호출): 회전 뒤 메시 위치와 `SlotCellMapper` 불일치 0/1728, 앞면 진입 후 걸어서 슬롯 4→5, 26 방문, 복귀 후 카메라 원복. 캡처(열어 확인) `20261208-t8-check/` (02~04는 조명 조정 전).
  PROVISIONAL(확정 아님): 슬롯 16칸, 확대 시점 반높이 7칸(5~30), 걷기 5칸/초, 오르기 1·내려가기 3·머리 위 2칸, 깊이별 색, 조명 값, 실시간 그림자 끔.
  **PRD 와의 차이(디렉터 확인 필요)**: PRD §1 "확대 화면 지형은 같은 데이터가 아니라 외관이 비슷하게, 슬롯 하나 약 1분". 지금은 같은 데이터라 슬롯 하나가 약 3초다. 상세 층(T5)은 미구현. PRD 는 바꾸지 않았다.
  **미검증**: 실제 클릭·WASD·Q/E·Esc, 줌 움직임의 부드러움. 다른 시드에서 시작 위치 품질.
  **한계**: 모서리 넘기 없음, 동굴·지붕 밑에서는 캐릭터가 흐린 실루엣으로만 보임(컷어웨이 없음), 나무·꽃 없음, 구름 가림 없음, 어디서 시작할지는 클릭한 슬롯(시작 빛과 무관).
  **아트 세션과의 충돌**: "아트 스킨 준비" 절의 투입 지점 `EnterDiorama()`는 이제 없다. `DioramaSkin`은 새 지형에 그대로 붙지 않는다(두 세션에 메시지 전달).
  Notion 현황(비공개 초안): https://app.notion.com/p/430e0826c84c81d0b8cec06e452db93a
- **T7 — 탐험 시작 뒤 시드 초기화 잠금 (2026-12-08, 디렉터 결정, PRD 흐름 7번 반영)**
  규칙: 슬롯에 한 번이라도 들어가면 시드 초기화 불가. 새 게임에서만 초기화. 큐브 화면으로 돌아와도 잠금 유지.
  구현: `Assets/Game/Runtime/World/GameRun.cs` + `GameRunTests.cs`(5개). `WorldSelectView`는 `EnterSlot`에서 `BeginExploration`, Reset 버튼·R 키는 잠기면 거부, "New game (test)" 버튼·N 키 추가(정식 새 게임 흐름이 생기기 전 시험용 대역).
  FAIL→PASS: `production/evidence/20261208-173629-t7-red/results.xml`(total=53 failed=2) → `20261208-173943-t7-green/results.xml`(종료 0, total=53 passed=53). `required-tests.txt`에 3개 추가.
  Play 확인(eval 로 메서드 호출): 진입 전 초기화 가능 → 슬롯 6 진입 후 잠김 → 복귀 후 초기화해도 시드 불변 → 새 게임 후 해제. 캡처(열어 확인): `20261208-t7-check/01-locked-after-exploring.png`, `02-after-new-game.png`. 콘솔 새 오류 0.
  **미검증**: 실제 버튼 클릭·R/N 키(합성 입력 불가). 사람이 Play 에서 확인.
  **한계**: 저장 기능이 없어 잠금은 메모리에만 있다. Play 를 다시 시작하면 새 판이 된다.
  **알려진 문제**: Play 중에 스크립트가 다시 컴파일되면 `OnGUI`에서 NullReferenceException 이 반복된다(콘솔에 17:34 기록). Play 를 껐다 켜면 사라진다. 미수정.
  Notion 현황(비공개 초안): https://app.notion.com/p/430e0826c84c81ee862afccf8e0e82de
- **확대 화면을 DioramaTestScene 으로 교체 (2026-12-08, 디렉터: "이런 느낌으로 확대를 원해, 이미 구현된 걸 활용")**: 슬롯 확대가 끝나면 기존 `DioramaTestView`(큐브 초원·산·동굴·나무·도트 캐릭터, 아이소메트릭)를 같은 카메라로 코드 생성해 보여 준다.
  앞의 자리표시자 캡슐은 제거. `DioramaTestView`에는 `Initialize(Camera, Light)`(코드 생성용)와 `OnDestroy`에서 카메라 targetTexture 해제만 추가(기존 `DioramaTestScene` 동작은 그대로).
  `WorldSelectView`: 확대 도착 시 큐브 27개·시작 빛·큐브 장면 태양을 끄고 시험 장면과 같은 태양·하늘색으로 전환(`EnterDiorama`), Esc/버튼으로 나가면 제거하고 카메라 회전·배경·앰비언트·조명 복원 후 줌아웃(`LeaveDiorama`). 전환 때 컷이 튀지 않게 흰색 페이드(도착 직전 덮고 이후 걷힘).
  **한계**: 지금은 어느 슬롯이든 **같은 시험 지형**이다(슬롯·시드와 무관). 슬롯별 실제 지형은 지형 알고리즘 작업에서 연결한다. 확대 화면의 조작(WASD·Q/E 줌·Tab A/B)은 DioramaTestView 의 것.
  증거(열어 확인): `20261208-slot-zoom/06-diorama-entered.png`(슬롯 26 진입), `07-back-to-cube.png`(복귀 중 큐브), `08-diorama-second-entry.png`(슬롯 4 재진입). eval: 복귀 후 Overview·카메라 크기 2.96·위치 원복·하늘색 원복, 재진입 후 `DioramaTestView` 1개.
  `verify.ps1 -Batch -Label slot-zoom-diorama`: 종료 0, total=39 passed=39(새 FAIL 없음).
  **미검증**: 실제 클릭·Esc·WASD(합성 입력 불가, `EnterSlot`/`ExitSlot` 를 eval 호출), 흰색 페이드의 실제 모습(캡처로는 중간 프레임을 못 잡음), 확대 화면에서 Tab(B 모드)가 큐브 장면 카메라와 충돌 없는지.
- **슬롯 선택 → 줌인 → 확대(인게임) 진입 (2026-12-08, 시각·기능 작업, 지형 알고리즘 앞 단계)**의 앞 단계 기록은 아래 항목과 같다.
- **빛 표시 추가(사용자 지적: 화면에 빛이 없었다)**: `WorldSelectView`에 월드 칸 (2,2,1) 위에 떠 있는 노란 발광 구 + 점광원(슬롯의 자식이 아님, 은은히 깜빡임).
  증거(열어 확인): `20261208-t3-check/04-light-visible.png`(초기), `06-rotated-light-fixed.png`(윗층 회전 뒤: HUD Slot under light 17→25, 빛 위치는 그대로, Moves 1).
  회전은 키 입력이 아니라 eval 리플렉션으로 `RotateSelectedLayer`를 호출해 확인했다. `07-after-button.png`: MCP `simulate_pointer`로 버튼 위치를 눌렀지만 화면이 안 바뀜(IMGUI에 합성 입력이 안 먹는 것으로 보임, 버튼 오작동 증거는 아님).
- **미검증**: ① 버튼을 실제로 클릭해 초기화되는 것(MCP `simulate_key`·pointer는 이 세션에서 입력이 반영되지 않았다: E 키 후 화면 불변). 사람이 Play에서 눌러 확인 필요. ② 이 장면은 아직 지형·빛을 그리지 않으므로 시드는 표시 값일 뿐 실제 지형 재생성은 없다. ③ "월드 시드 초기화"를 "시험 시드로 되돌림+배치 초기화"로 해석했다(새 무작위 시드 뽑기가 아님).
- 콘솔: 이번 작업 후 `compilationFailed=false`. Notion T3 페이지는 아직 만들지 않았다.

## (과거) 테스트가 없던 때의 첫 명령·기대값
```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1
```
기대 출력(현재): `project/editor-install = PASS`, `editor-open = PASS`(사용자 에디터가 열려 있을 때), `tests-discovered = NO_TESTS`, `unity-tests = NOT_RUN` → 종료 코드 3.
이것은 "테스트가 아직 없다"는 정직한 상태이며, 실패가 아니라 해결해야 할 상태다.
그다음 Unity MCP가 있으면 `list_instances`로 `projectPath`가 `C:\Users\choi0\Desktop\Projects\UnityPluginTest`인지 확인한다
(다른 Unity 프로젝트 CapybaraCliker가 동시에 열려 있을 수 있다).

## (과거) T1·T2 계획 기록 — 둘 다 완료
### (완료) T1 결정적 시드 원본 지형 + 슬롯 경계 연속성 테스트
PRD §4의 검증 기준 1, 2를 첫 테스트로 만든다. 게임 규칙 변경이 아니므로 사용자 승인 없이 진행한다(`AGENTS.md` §6). 핵심 케이스는 `tools\required-tests.txt`에 올린다.
1. `Assets/Game/Tests/EditMode/`에 테스트 asmdef(`UNITY_INCLUDE_TESTS`, `UnityEngine.TestRunner`) + 테스트를 **먼저** 작성한다.
   - 같은 시드로 두 번 생성한 높이장이 같다.
   - 3×3×3 슬롯으로 나눈 최초 배치에서 인접 슬롯 경계 높이 차가 연속 지형의 이웃 샘플 차 이내다(인공 단차 0).
2. `tools\verify.ps1 -Batch`로 **먼저 실패**(컴파일 실패가 아니라 테스트 FAIL)하는지 확인한 뒤 최소 구현(`Assets/Game/Runtime/`, 런타임 asmdef)한다.
3. 슬롯 크기·해상도·노이즈 종류는 미정이다. 임시 상수로 두고 `PROVISIONAL(확정 아님)`을 코드 주석과 이 파일에 남긴다. 수치를 PRD에 올리지 않는다.
4. 통과 후 이 파일의 "마지막으로 통과한 검사"와 증거 경로를 갱신한다.
주의: 새 asmdef를 `Assets`에 만들면 열려 있는 에디터가 재컴파일한다. 다른 작업과 겹치지 않을 때 만든다.

## 이후 백로그 (순서 제안, 착수 전 승인 불필요한 것만 · 각 항목은 PRD §4 번호)
- T2: 층 회전 후 원위치 복원 시 지형이 원래대로 맞물림 (기준 3). 회전은 순수 데이터 연산으로 테스트.
- T3: 시작 위치 빛이 회전 전후로 월드 좌표 고정 (기준 6).
- T4: 시나리오 A/B 고정 시드 픽스처 — 능선 횡단 / 동굴 단면 노출 (기준 4, 5). 상세 군계·통로 알고리즘이 필요하면 **게임 디렉터에게 올린다**(규칙 성격).
- 아트: 대표 스타일이 승인되기 전에는 후보 생성만 하고 **스타일 채택은 올린다.** 승인 뒤 그 안의 소품 변형은 에이전트가 채택·기록 (`AGENTS.md` §6, `docs/harness/art-pipeline.md`).

## 과거 기록 — 최초 하네스 구축 때(2026-12-08 이른 시각), 이번 보완 실행 결과가 아님
(자체 점검 두 줄은 수정 전 판정으로 얻은 결과다.)
| 검사 | 결과 | 증거 |
|---|---|---|
| `verify.ps1` 식별(프로젝트·Unity 6000.3.22f1·에디터 pid) | PASS | 위 명령 출력 |
| `verify.ps1` 테스트 탐색 | **NO_TESTS** (성공 아님) | 어셈블리 0, 케이스 0 |
| 자체 점검 `-Batch -SelfTest fail` | 기대대로 **FAIL**, 종료코드 1 (`Expected: 5`, total=1 failed=1) | `production/evidence/20261208-145320-selftest-fail/` |
| 자체 점검 `-Batch -SelfTest pass` | **PASS**, 종료코드 0 (total=1 passed=1) | `production/evidence/20261208-145831-selftest-pass/` |
| Unity MCP: 인스턴스·경로 대조 | PASS (`projectPath` 일치, pid 38668) | 세션 기록 |
| Unity MCP: 콘솔 조회(`batch`→`console get/status`) | PASS | `production/baseline-2026-12-08.md` |
| Unity MCP: 카메라 캡처(`game_view`) | PASS, 파일을 열어 확인(forest Parallax 장면) | `production/evidence/20261208-mcp-smoke/game_view_camera.png` |
| PixelPipeline 임포트(복사본 `harness_fx_copy`) | PASS: 프리팹 생성, 60프레임/30fps/루프, 재생 불일치 0(래핑 포함), 새 콘솔 오류 0 | 세션 기록(산출물은 정리함) |
| 기존 파일 보존 | 당시 PASS: 기준선 361개 해시 동일, `Assets` 파일 수 72. **그 뒤 사용자가 `Assets/KUBIKOS - World` 등을 추가했으므로 현재 72가 아니다(사용자 작업, 보존)** | `production/evidence/baseline-2026-12-08-hashes.txt` |

## 미검증 항목 (원인과 재검증)
| 항목 | 원인 | 재검증 방법 |
|---|---|---|
| MCP로 Unity 테스트 실행·결과 회수 | `test run`/`test list`는 `batch`에서 제외되고 전용 도구가 노출되지 않음(관찰). HTTP(7800)는 401 | 대체로 `verify.ps1 -Batch`. 도구가 노출되면 재시도하되 ③ 증거는 종료 코드·XML |
| 실제 Unity 컴파일 오류·크래시 비정상 종료 | 픽스처로만 시험 | 필요 시 복사본에 컴파일 오류 픽스처를 주입하는 모드 추가 |
| 열린 에디터 안에서의 PlayMode 테스트 | 사용자 에디터 상태를 바꾸지 않으려고 실행하지 않음 | 첫 PlayMode 테스트가 생기면 `verify.ps1 -Batch -PlayMode` |
| Meshy MCP 연결·도구 목록·잔액 | 이 세션에 연결 없음(사용자 인증 필요) | `docs/harness/art-pipeline.md` "현재 연결 상태" |
| `.claude/settings.json` 권한 항목의 실제 효과 | 설정을 로드해 보는 새 세션이 필요 | 새 세션에서 `verify.ps1` 호출 시 권한 프롬프트 여부 |
| 기존 FX 원본 JSON | 인박스 입력은 소비·삭제되어 없음 → 입력 JSON을 PNG와 슬라이스 정보로 재구성해 검증 | 새 FX는 pixelfx 출력물로 같은 절차 수행 |

## 변경 파일 — 최초 구축 때(과거 기록)
`AGENTS.md`, `CLAUDE.md`, `.claude/settings.json`, `docs/PRD-prototype.md`, `docs/harness/{ccgs-adoption,art-pipeline,verification}.md`,
`tools/verify.ps1`, `tools/meshy-ledger.ps1`, `tools/fixtures/selftest/*`, `production/{state.md,baseline-2026-12-08.md}`,
`production/evidence/*`, `production/meshy/ledger.jsonl`(비어 있음).
프로젝트 밖 부산물: `%LOCALAPPDATA%\cube-batch\UnityPluginTest`(배치 검증용 복사본·캐시, 약 2GB, 삭제해도 다음 `-Batch`가 재생성),
조사용 CCGS shallow clone(세션 scratchpad, 휘발성).

## 디렉터 결정 기록 (2026-12-08)
- 확대 플레이 지형은 큐브 전체 지형과 외관만 비슷(같은 데이터 아님). 슬롯 하나 끝까지 걸어서 약 1분. → PRD §1에 반영.
- 설계 방침(에이전트 제안, 디렉터 동의 대기 아님·되돌릴 수 있음): 데이터를 **개요 층**(T1의 거친 높이장, 슬롯 배치·회전 담당)과
  **상세 층**(개요 높이를 큰 윤곽으로 쓰고 세부 노이즈를 얹은 확대용 지형)으로 나눈다. 상세 층도 월드 좌표 기준 연속 함수로 만들어 슬롯 경계 단차를 막는다.
  상세 층은 아직 구현하지 않았다. 시험용 가정 슬롯 하나 약 300칸(초당 5m × 60초, 블록 1m)은 PROVISIONAL이다.
- 백로그 추가: T5 상세 층 높이장(개요 높이 + 세부 노이즈, 같은 시드 결정성, 슬롯 경계 연속성 테스트). T2 다음 또는 화면 표시 작업 앞에서 진행.

- 회전 규칙(2026-12-08): X·Y·Z 모든 축, 층을 드래그해 회전. → PRD §1에 반영.
  **영향**: 슬롯이 옆으로 눕거나 뒤집히므로 슬롯 내용을 높이장(2.5D)으로는 표현할 수 없다. T2 전에 슬롯 데이터를 **3D 고체 격자**
  (원본 높이장에서 `y < 높이`인 칸을 채움)로 확장해야 한다. 원본 지형 생성(T1)은 그대로 쓰고, 슬롯 추출·합성·회전만 3D로 바꾼다.
  그리고 T1의 3×3 수평만 다루던 한계(수직 층 분할 없음)를 이때 해소한다. 세계 높이 범위(현재 최대 8)가 슬롯 3층을 채우도록 PROVISIONAL 조정이 필요하다.
- 에이전트 제안(PROVISIONAL, 확정 아님): T2의 회전 연산은 데이터 연산을 90° 단위로 만들고, 드래그→90° 스냅은 나중에 입력 단계에서 다룬다.

- 에셋 활용(2026-12-08, 사용자): `Assets/KUBIKOS - World`(3D 큐브 지형·나무·바위·크리스탈 프리팹 약 1000개, `URP Support/Prefabs URP` 사용)을 큐브 화면 외관에 **활용해도 된다**고 허용. 레퍼런스: `production/art/reference/kubikos-world-cube-ref.png`.
  제약: URP 버전 프리팹만 쓴다. 기존 셰이더 오류(`Animmal/Vertical Fog`, `Fade`)가 있는 것은 쓰지 않는다. 라이선스·재배포 조건은 확인하지 않았다.
- **대표 아트 방향 확정(2026-12-08, 게임 디렉터)**: 파스텔 복셀 디오라마(HD-2D) — 3D 복셀 지형 + 2D 도트 캐릭터 + 아이소메트릭 쿼터뷰. → PRD §1, `docs/harness/art-pipeline.md` 반영.
  이에 따라 앞의 "2D/3D 채택" 질문은 해소됐다. 순수 2D 시안 A는 이 방향과 달라 폐기 후보다.
  세부 수치(캐릭터 픽셀 밀도·구체 팔레트 값·곡면 표현 방법)는 미정이다.

- 아트 정정(2026-12-08, 디렉터): 완전 정사각 블록(마크식) 지양. KUBIKOS 큐브 형태 = 최초 월드 선택(큐브 화면) 참고. 인게임 지형 = 에셋 활용 또는 자체 제작이 목표. → PRD §1 반영.
  **데이터 설계 정정(에이전트, 되돌릴 수 있음)**: 앞의 "슬롯을 3D 고체 격자로 굽는다" 계획을 바꾼다. 인게임 지형이 블록이 아니므로 격자를 굽지 않고,
  슬롯마다 **자세(위치 + 24가지 90° 방향 중 하나)**만 저장한다. 지형은 원본 연속 함수(밀도: `y < 높이`)를 슬롯 자세의 역변환 좌표로 **샘플링**한다.
  회전은 자세만 합성하는 정확한 정수 연산이라 무손실이고, 큐브 화면(개요 층)의 블록 표현과 인게임(상세 층)의 부드러운 표현이 같은 데이터를 공유한다.
  인게임 표면 추출 방식(곡면·동굴 단면 처리)은 미정이며 별도 결정 사항으로 올린다.

- 용어 정리 완료(2026-12-08, 디렉터 확인): `docs/glossary.md` 신설. 확인된 규칙(26+1 코어 슬롯, 층=3×3 한 장, 슬롯당 군계 하나·경계면에서 영역 혼합, 블록 정의, 겉면에서 슬롯 안쪽 진입 가능)을 PRD §1에 반영.
  **코드와 어긋나는 점(T2에서 반영)**: 현재 코드는 27칸을 동일한 슬롯으로 보고, 3×3 수평만 다룬다. 중앙 코어 슬롯 구분과 Y축 층 분할을 추가해야 한다.
- v0.2 기획 전문은 사용자가 대화로 제공했고, **별도 파일 없이 `docs/PRD-prototype.md`를 최신화**해 합쳤다(사용자 지시). PRD 섹션이 바뀌었다:
  §1 확정, §2 방향·선호(신설), §3 미정·보류, §4 검증 기준(기존 §3). 검증 기준 번호 1~6은 유지, 7(슬롯과 함께 이동)·8(모서리 중력·카메라 전환)을 추가했다.
  v0.2와 오늘 결정이 다른 곳: 아트 방향(v0.2는 미정, 오늘 HD-2D 확정) — 오늘 결정을 유지. 이 파일의 "PRD §3 번호" 언급은 모두 "PRD §4"로 고쳤다(과거 증거 파일의 옛 표기는 당시 기록이라 두었다).

- 아트 제작 착수 결정(2026-12-08, 디렉터):
  ① 기존 HD-2D 시안(`hd2d-ref-A.png`)은 품질이 낮아 **참고하지 않는다**(방향은 PRD §1 그대로, 시안만 폐기).
  ② 큐브 외관은 KUBIKOS 프리팹을 **그대로 쓰지 않고 다듬어서** 쓴다.
  ③ 캐릭터 도트 크기는 **맵 크기에 따라 정한다**(고정 32px 아님) → 픽셀 밀도(px/m)로 정의하는 쪽으로 진행.
  ④ 캐릭터는 3D 안에서 탑다운 시점, **4방향**으로 시작하고 필요하면 늘린다.
  카메라는 **아이소메트릭 쿼터뷰**로 확인됨(디렉터, PRD §1과 동일, 수정 불필요). ④의 "탑다운"은 3D 안에서 위에서 내려다보는 뜻.
  ⑤ 구성 확정: 맵(지형·산·동굴·자연물)=3D 렌더, 캐릭터·적·아이템·전투 이펙트·UI=2D 도트(빌보드). 지하는 컷어웨이로 표현.
  ⑥ 레퍼런스 "A Short Hike"는 **분위기만** 참고(저해상도 렌더, 포근한 색감). 도트 캐릭터·쿼터뷰는 그대로 유지(그 게임의 3D 캐릭터·3인칭은 따르지 않음).
  **시험 장면 제작 완료(2026-12-08, 시각 작업, 디렉터 요청: 에셋 없이 큐브·캡슐로 느낌만)**: `Assets/01.Scenes/DioramaTestScene.unity`
  (메뉴 `CUBE/Build DioramaTestScene`, 코드 `Assets/02.Scripts/DioramaTest/DioramaTestView.cs`, `Assets/02.Scripts/Editor/DioramaTestSceneBuilder.cs`). 월드는 Play 때 코드로 생성(씬 파일에는 카메라·조명·컴포넌트만).
  내용: 파스텔 큐브 초원 + 큐브 산(높이 12) + 산을 관통하는 동굴 터널(폭 3·높이 3) + 큐브 나무 7그루 + 캡슐 캐릭터, 아이소메트릭 쿼터뷰.
  조작: WASD/방향키 이동(화면 기준), Tab = A(일반 해상도)/B(저해상도 270px 높이 확대) 전환, Q/E 줌. HUD에 렌더 높이·px/m·캐릭터 예상 픽셀 높이 표시.
  컷어웨이: 캐릭터에서 카메라 쪽 통로에 걸리는 큐브를 그림자만 남기고 숨김(발보다 낮은 큐브는 제외). 동굴 안에서는 태양·환경광이 어두워지고 캐릭터 횃불이 켜짐.
  증거(캡처를 열어 확인함): `production/evidence/20261208-diorama-test/` — 01/02 시작 A·B, 03/03b 광각 A·B, 04 동굴 입구, 05/06 동굴 안 A·B, 07 산 정상.
  확인된 것: A/B 모두 렌더됨, 이동·산 오르기(한 칸 오르기 규칙)·동굴 진입, 컷어웨이로 동굴 안이 보임, 동굴 안 어두워짐.
  **발견한 문제(시각 판단용)**: ① 산이 단색 라벤더라 동굴 입구가 어둡게 안 읽힘(입구 안쪽 색을 어둡게/아치 강조 필요). ② 동굴 안에서 월드 전체가 어두워짐(전역 광원 조절) — 바깥은 그대로 두는 방식 필요. ③ 횃불 색이 연두빛으로 번져 이상함. ④ 컷어웨이가 좁은 창 하나로 보여 어수선함. ⑤ 큐브만이라 곡면 없음(곡면 표현법은 미결). ⑥ 나무가 입구 앞을 가림.
  미검증: 실제 키보드 입력(캡처는 같은 메서드를 eval로 호출), B 모드의 화면 표시(OnGUI 텍스처 그리기, 캡처는 별도 경로), 팔레트 제한·외곽선은 미적용(저해상도 확대만 구현).
  PROVISIONAL: 렌더 높이 270px, 줌 6(=22.5px/m 가정), 이동 5m/s, 캐릭터 1.8m, 모든 색·크기 수치. PRD에 올리지 않음.
  작업 중 사용자 씬: `WorldSelectScene`은 미저장 변경(dirty)이 있는 채로 두었고 건드리지 않음(시험은 Play 모드 안에서만 추가 로드, 종료 시 폐기).
  **완성 예상 이미지 시도(2026-12-08, 디렉터 요청 "예상 완성 씬 이미지")**: 같은 시험 씬을 다듬어 렌더링(이미지 생성 AI·유료 도구 미사용, 비용 0).
  추가: 도트 캐릭터 임시 도안(16x21, 빌보드, 1px=0.05m, 코드로 생성 — 채택된 캐릭터 아트가 아님), 꽃·작은 바위, 섬 아랫부분 테이퍼, 동굴 수정 광원, 구름, 저해상도 240px(=20px/m, 줌 6).
  증거: `production/evidence/20261208-diorama-mockup/` — 05/06 입구 A·B(최신), 07/08 섬 전경 A·B. 01~04는 중간 단계(01/02는 코드 반영 전 예전 모습).
  확인된 것: 도트 캐릭터가 B(저해상도)에서 지형과 같은 픽셀 격자로 어울림. 꽃·바위로 아기자기함 증가. A는 도트가 선명하고 지형이 매끈해 질감 차이가 큼.
  남은 문제: ① 동굴 입구가 여전히 어두운 구멍으로 안 읽힘(입구 쪽 산이 낮아 터널이 땅속 통로처럼 보임) ② 구름이 납작한 흰 판으로 보임(뭉게구름 아님) ③ 섬 아랫부분 테이퍼가 광각에서도 잘 안 보임 ④ 컷어웨이 때 동굴 안 모습은 이번에 다시 안 찍음(앞 단계 캡처만 있음).
  다음: 디렉터가 A/B 중 방향을 고르면(저해상도 B의 해상도 포함) 그에 맞춰 위 문제 ①~④ 개선 → 캐릭터 px/m 확정 → 캐릭터 도트 제작.

## (과거) 결정 대기 — 현재 목록은 맨 위 "지금 상태"
당시에는 없음. (드래그 회전은 90° 스냅으로 확정 — PRD §1 반영. 위 "에이전트 제안(PROVISIONAL)"의 90° 단위 가정은 확정이 됐고, 입력 단계 처리는 나중에 다룬다.
상세 군계·통로 알고리즘, 아트 세부 수치는 해당 작업 시점에 올린다.)

## 2026-12-08 · 아트 방향 탐색: 2D 메인 시안 A (게임 규칙 변경 없음, 비용 0)
- 에셋 `Assets/KUBIKOS - World`(3D 큐브 지형) 임포트됨. URP는 `URP Support/Prefabs URP`·`Materials URP`만 쓴다(원본은 Built-in 셰이더). 증거: `production/evidence/2026-12-08-kubikos-urp-check/scene_view.png`.
- 2D 메인 시안: `production/evidence/2026-12-08-2d-main-ref/2d-main-ref-A.png` (브리프 `brief.json`, 소스 `production/art/cube-2d-ref/`). 도구: pixelcore(무료·로컬).
- pixelcore 실행 환경: 이 PC는 하드웨어 WebGL이 셰이더 링크에 실패한다 → `PX_GPU=swiftshader`, `CHROME="C:/Program Files/Google/Chrome/Application/chrome.exe"`.
- 미검증: pixelcore look round/`round.mjs --handover`는 돌리지 않음(첫 시안 단계). 콘솔 오류 4개의 원인 미확인.
- 대표 아트 방향은 **미정**(2D/3D 선택은 게임 디렉터 결정). 다음: 3D 메인 동일 구도 비교 장면.

## 인수 검증 기록 (독립 작업자가 여기에 추가)
(이 섹션에 독립 작업자의 기록이 없으면 "독립 인수 미검증"이다. 이 파일을 쓴 세션의 재독은 독립 검증이 아니다.)

### 2026-12-08 인수 검증 (별도 서브에이전트가 절차 1~7을 실제 실행)
| 단계 | 명령 | 실제 종료 코드 | 결과 | 증거 |
|---|---|---|---|---|
| 식별 | `verify.ps1` | 3 (기대 3) | project/editor-install/editor-open(pid 38668) PASS, tests-discovered NO_TESTS, unity-tests NOT_RUN | 콘솔 출력 |
| 판정 로직 | `verify.ps1 -SelfTest judge` | 0 (기대 0) | cases=21 ok=21 mismatch=0 | `production/evidence/20261208-152712-judge/` |
| 실제 Unity 실패 | `verify.ps1 -Batch -SelfTest fail` | 1 (기대 1) | total=1 passed=0 failed=1 skipped=0 inconclusive=0 unityExit=2, HARNESS_OK. `HarnessSelfTest.CalcTests.Add_ReturnsSum` Failed | `production/evidence/20261208-152716-selftest-fail/results.xml` |
| 수정 후 통과 | `verify.ps1 -Batch -SelfTest pass` | 0 (기대 0) | total=1 passed=1 failed=0 skipped=0 inconclusive=0 unityExit=0, HARNESS_OK. 같은 케이스 Passed | `production/evidence/20261208-152843-selftest-pass/results.xml` |
- 4와 5는 직렬 실행. results.xml 두 개를 직접 열어 수치 확인. 원본 `Assets`에 `_HarnessSelfTest` 잔존 0(주입은 복사본에만). 열린 에디터는 닫지 않음.
- 미실행: MCP 층(①②③)은 이 인수 검증에서 조회하지 않음(절차 범위 밖). 실제 컴파일 오류·크래시 재현은 여전히 미검증.
- 판정: 하네스 인수 검증 통과. 게임 기능 T1을 시작할 수 있다. 다음 명령: `verify.ps1` 후 T1 테스트 작성.
- 독립성 한계(작성 세션 기록): 작업자는 과거 대화 없이 "프로젝트 루트 + 하네스 인수 검증을 수행하라"만 받은 서브에이전트(같은 호스트·같은 모델 계열)이며, 사람이 별도로 연 새 세션은 아니다. 문서만으로 절차가 수행됨은 확인됐다.
  작성 세션이 작업자의 results.xml 두 개와 judge 보고서를 직접 열어 수치를 재확인했다. 사용자의 별도 새 세션 인수는 미실시 → 원하면 "하네스 인수 검증을 수행하라"로 새 세션에서 재실행.

## 2026-12-08 · 아트 방향: "Pastel Voxel Diorama" (HD-2D) 시안 — 게임 디렉터 제시, **확정·PRD 반영 완료(2026-12-08)**
- 디렉터 제시 방향: 파스텔 복셀 3D 환경 + 귀여운 2D 픽셀 캐릭터, 따뜻한 조명, 복셀 계단형 지형 + 곡면, 평화로운 환경 vs 화려한 전투 대비. (앞의 순수 2D 시안 `2d-main-ref-A.png`은 이 방향과 달라 폐기 후보.)
- 시안: `production/evidence/2026-12-08-hd2d-ref/hd2d-ref-A.png` (1920x1080). 씬 `Assets/ArtRef/ArtRef_HD2D.unity`, 재생성 `메뉴 CUBE/Build HD2D Art Ref` (`Assets/ArtRef/Editor/HD2DArtRefBuilder.cs`, 아트 참고 전용·게임 런타임 아님).
- 여우 스프라이트: `Assets/ArtRef/Fox/fox.png` (34x28, `production/art/hd2d/make_fox.mjs`로 생성, 무료·결정적). 빌보드(Y축만 회전), 블롭 그림자.
- 변경한 기존 파일: `Assets/Settings/UniversalRP.asset` — 렌더러 목록 끝에 `Renderer3D_HD2D.asset`(Forward) 추가(기존 2D 렌더러는 index 0 그대로). 이유: 프로젝트가 2D 렌더러만 써서 3D 큐브에 조명이 안 먹음. 시안 카메라만 index 1 사용.
- KUBIKOS 사용법: URP 프리팹만 쓴다. 단 `Animmal (URP)/Cloud` 셰이더는 이 환경에서 검게 나옴 → 시안은 복셀 큐브 구름으로 대체. 데모 씬 일부는 Missing Prefab 오류(에셋 자체 문제, 이번 작업과 무관).
- 캡처 주의: MCP `game_view source=camera`는 불투명 메시를 못 그림 → `eval`로 RenderTexture에 `Camera.Render()` 후 PNG 저장. 빌드 직후 첫 렌더는 셰이더 컴파일 전이라 일부 오브젝트가 빠짐(2회 예열 후 캡처).
- 미검증/한계: 테스트 없음(시각 시안). 큐브 회전·모서리 넘기·카메라 전환은 이 시안에 없음. 지형은 직각 계단뿐(곡면 표현 미구현). 다음: 시나리오 A(높은 이웃+능선 횡단) 장면, 곡면 표현 방법 결정.

## Git (2026-12-08)
- 첫 커밋 8ce3c0d 후 비공개 저장소 https://github.com/choi06151/project-cube (main)로 푸시. .gitignore(Unity 표준 + .claude/settings.local.json, csproj/sln), .gitattributes(텍스트 정규화, UnityYAMLMerge). 비밀값 스캔 결과 없음, 20MB 초과 파일 없음(LFS 불필요).

## 플레이어 몸체 후보 v1 (2026-12-08, 후보 — 채택 아님)
- 레퍼런스: `production/art-candidates/player/reference.png`(디렉터 제공 캐릭터 시트). 무료 경로(Aseprite CLI Lua 생성 → Aseprite로 다듬기), PixelLab 미사용(쿼터 0 소모).
- 산출물(`Assets/` 밖): `player_v1.aseprite`(64x64, 88프레임, 태그 `S|E|N|W_idle(4)/walk(6)/attack(5)/dashStart(3)/dashEnd(3)` + `cloud_loop(4)`), `sheet_v1.png/json`, `overview.png`, 생성기 `gen/player_gen.lua`.
- 의미: 좌클릭=맨손 휘두르기(attack), 우클릭=빠른 이동(dashStart 분해 → cloud_loop 입자 군집 이동 → dashEnd 재구성). VFX는 추후 별도.
- PROVISIONAL: 프레임 64x64, 캐릭터 약 34px 높이(=맵 px/m 미정), 팔레트 7색은 레퍼런스에서 추출. 서쪽은 동쪽 반전.
- 미검증: Unity 임포트·게임 뷰 확인 안 함. 디렉터의 외형 확인 전. 다음: 외형 승인 → Aseprite 다듬기 → Unity 임포트(Point 필터, PPU).

## 플레이어 후보 v2 (2026-12-08, 후보 — 채택 아님)
- PixelLab `pro`로 레퍼런스 기반 8방향 생성(character ed3ed974-0282-4fc5-9833-7b984ead1295, 체험 쿼터 10회 소모, 현금 지출 0, 사전 승인 없이 실행함). 원본 `production/art-candidates/player/pl/`.
- Aseprite 눈 교정(바이저 → 세로 두 눈): `pl_fixed/`, `player_pl_fixed.aseprite`, 미리보기 `pl_fixed_overview.png`, 스크립트 `gen/fix_eyes.lua`. 애니메이션·Unity 임포트는 아직 없음(미검증).
- Chickxel(`%LOCALAPPDATA%\Programs\Chickxel\Chickxel.exe --mcp`) 확인: 앱 실행 + "외부 AI 연결 허용" 필요. 아직 MCP 미등록.
- 유료/쿼터 생성은 디렉터 승인 전까지 추가 실행하지 않는다.

- **보류(2026-12-08): 플레이어 에셋** — 병합 후 할 일은 `production/todo-player-art-after-merge.md` 참조(Codex 사용량 소진).

## 아트 스킨 준비 (2026-12-08, 시각 작업, 기능 개발과 병렬)
- 디렉터 결정: KUBIKOS 적극 활용, "깔끔한 복셀"(A Short Hike 참고). 바로 투입할 수 있게 준비만. **아직 어떤 장면에도 연결하지 않았다.**
- 추가 파일: `Assets/03.Art/` (`DioramaSkin`, `VoxelSkinProfile`, `SkinKind`, 프로필 빌더, 생성 머티리얼·텍스처). 기존 파일 수정 없음.
- 투입: `WorldSelectView.EnterDiorama()` 에서 `DioramaTestView` 를 AddComponent 한 바로 다음 줄에 `_diorama.AddComponent<CUBE.Art.DioramaSkin>();` (`DioramaTestScene` 은 DioramaTest 오브젝트에 컴포넌트 추가).
- PROVISIONAL(확정 아님): 프리팹 선택, 텍스처 완화값, 큐브 겹침 1.04, 소품 크기·밀도, 색 보정값, 저해상도 기본 ON, 색으로 칸 종류를 되짚는 방식.
- 색 보정: `Assets/Settings/Renderer3D_HD2D.asset` 의 Post Process Data 가 비어 있어 현재 적용되지 않는다. 채우는 것은 미결(설정 에셋).
- 증거: `production/evidence/20261208-art-skin/` (편집 모드 프리뷰 장면 렌더. 04·05 는 Post Process Data 를 메모리에서만 채운 상태).
- 검증: `verify.ps1 -Batch` exit 1 — `WorldSelectView.cs(730,740)` CS0103 `_layerSlots`(기능 작업 중인 파일, 아트와 무관). 증거 `20261208-174734-project`.
- 미검증: Play 모드(장면 전환·복귀 시 원복·이동·성능), 빌드. 재검증: 컴파일 오류 해소 후 위 한 줄을 넣고 Play.
- 콘솔: 프리뷰 렌더가 `DioramaTestView` 의 `Destroy` 를 편집 모드에서 호출해 "Destroy may not be called from edit mode" 오류를 남겼다(게임 동작과 무관).
- Notion: 미반영(연결 전 단계라 기능 완료로 치지 않음).

## 플레이어 조작 (2026-12-08, 후보 v4)
- 장면 `Assets/01.Scenes/PlayerTestScene.unity`: WASD / 좌클릭 휘두르기 / 우클릭 분해 대시. 코드 `Assets/Game/Runtime/Player/`, `Assets/02.Scripts/Player/`.
- 증거: FAIL `evidence/20261208-player-red` → PASS `evidence/20261208-player-green`(22/22), 캡처 `evidence/20261208-player-test`.
- 원본 `verify.ps1 -Batch`: `evidence/20261208-180503-project` total 92 / passed 85 / failed 7(모두 병행 작업 중인 DetailSurfaceTests), 플레이어 22/22 PASS.
- 미검증: 실제 키·마우스 플레이, 지형 연결. PROVISIONAL: 속도 5, 대시 4m/0.24s/재사용 0.6s, PPU 20, 커서 조준.
- Notion(비공개 초안): https://app.notion.com/p/430e0826c84c811a874ef2a682667ebc

### 아트 방향 갱신 (2026-12-08, 위 "아트 스킨 준비" 이후)
- 디렉터 피드백: KUBIKOS 큐브 지형(칸마다 테두리)과 둥근 나무는 "별로". 둥근 형태를 없애고, 둥근 느낌은 작은 큐브 여러 개로 낸다.
- 새 후보: 단색 지형 + `Assets/03.Art/Runtime/VoxelPropMesh.cs`(나무·돌·꽃). 증거 `20261208-art-skin/06~09`. **미리보기만이며 `DioramaSkin` 은 아직 KUBIKOS 방식 그대로**(디렉터 확인 대기).
- 남은 흠: 나무 밑동 아래 네모 구멍, 그림자 속 밝은 선, 산이 단색.
