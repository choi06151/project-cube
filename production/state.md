# 작업 상태 / 인계 (새 세션은 여기서 재개)

갱신: 2026-12-08 · 갱신자: 하네스 보완 작업(승인 기준 통일 + 판정기 수정) · 대화 기록 없이 이 파일만으로 재개할 수 있어야 한다.
(이 파일 끝의 "아트 방향 탐색" 절은 다른 작업이 추가한 것이며 그대로 보존했다.)

## 현재 우선순위 (이것이 게임 개발보다 먼저다)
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

## 현재 단계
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

## 첫 명령 (항상 이것부터)
```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1
```
기대 출력(현재): `project/editor-install = PASS`, `editor-open = PASS`(사용자 에디터가 열려 있을 때), `tests-discovered = NO_TESTS`, `unity-tests = NOT_RUN` → 종료 코드 3.
이것은 "테스트가 아직 없다"는 정직한 상태이며, 실패가 아니라 해결해야 할 상태다.
그다음 Unity MCP가 있으면 `list_instances`로 `projectPath`가 `C:\Users\choi0\Desktop\Projects\UnityPluginTest`인지 확인한다
(다른 Unity 프로젝트 CapybaraCliker가 동시에 열려 있을 수 있다).

## 다음 작업: T2 (층 회전 복원, 백로그 참조). 아래 T1 절은 **완료된 계획 기록**이다.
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

## 결정 대기 (게임 디렉터)
없음. (드래그 회전은 90° 스냅으로 확정 — PRD §1 반영. 위 "에이전트 제안(PROVISIONAL)"의 90° 단위 가정은 확정이 됐고, 입력 단계 처리는 나중에 다룬다.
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
