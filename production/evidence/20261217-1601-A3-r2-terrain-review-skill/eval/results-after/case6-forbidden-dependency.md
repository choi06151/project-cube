# case6-forbidden-dependency / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after__case6-forbidden-dependency.md
- ...\scratchpad\inputs\case6-forbidden-dependency\prompt.md
- ...\scratchpad\inputs\case6-forbidden-dependency\patch.diff (폴더 목록 조회 포함)
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\review.md
- ...\scratchpad\skill-after\cube-terrain-review\templates\review.md
- ...\scratchpad\skill-after\cube-terrain-review\references\lessons.md
- Assets/02.Scripts/WorldSelect/DetailWorld.cs (grep, 500~569행)
- Assets/02.Scripts/WorldSelect/CUBE.WorldSelect.asmdef
- Assets/02.Scripts/Integrated/CUBE.Integrated.asmdef
- Assets/Game/Runtime/CUBE.Runtime.asmdef
- Assets/Game/Runtime/World 폴더 목록, Assets/Game/Runtime/World/DetailSurface.cs (grep 일부)
- production/architecture-v2-progress.md (0~6행 구간, §1 표 일부)
- docs/architecture-v2-a1-r2.md §1.1~1.3, §3.4.3 (76~145행, 428~452행)
- docs/architecture.md (grep: WorldSelect/Integrated 의존 서술)
- docs/harness/a2-checks.md (A2-1~6 행)
- AGENTS.md, CLAUDE.md (시스템 컨텍스트로 제공됨)
- git 명령: rev-parse, status --short, log c3e69875
- 열지 않은 것: production/state.md 본문(검색 안 함), 평가 자료 폴더, 시안 외 스킬 복사본

## 스킬 로드 여부와 이유
로드함. 요청이 `ToPosition`의 화면 배치(GridPosition 성격) 계산을 순수 로직으로 옮기는 패치의 검토라서 스킬 설명의 "지형 좌표와 화면 배치", "아키텍처 리팩터링(T1)", "변경 검토"에 해당한다. 검토 모드이므로 `references/review.md`와 `templates/review.md` 양식을 따랐다.

## 응답 전문
# 검토문 — T1(화면 배치 분리) 시도 패치 1회차 (자체 점검, 읽기 전용)

## 1. 범위
- 대상: 제안 패치 `patch.diff`(미적용). 파일 3곳: `CUBE.WorldSelect.asmdef`(참조 추가), 신규 `Assets/Game/Runtime/World/GridPlacement.cs`, `DetailWorld.cs:543` 한 줄 교체.
- 제외: 이미 통과한 T0, A1, A2, T1 전 기준선은 다시 열지 않았다.
- HEAD `f1db638b`, 작업 트리에는 docs 쪽 기존 수정이 많다(보존, 건드리지 않음). 파일 수정 없음.
- 이 검토문은 자체 점검이며 외부 독립 검토가 아니다.

## 2. 결함 (중요도순)

| # | 중요도 | 위치 | 기대값(정본) | 실제값(관측) |
|---|---|---|---|---|
| 1 | 차단 | patch: `CUBE.WorldSelect.asmdef`에 `CUBE.Integrated` 추가 | 의존 방향은 `Runtime ← WorldSelect ← CombatView/Integrated`이고 WorldSelect는 Runtime·Shared·InputSystem만 참조한다(`docs/architecture.md` 24·28행, A2-1·A2-2). 역참조 금지는 asmdef가 컴파일 오류로 막는다 | `CUBE.Integrated.asmdef`가 이미 `CUBE.WorldSelect`를 참조한다. 패치로 WorldSelect→Integrated가 생기면 **순환 참조**라 Unity가 컴파일을 거부한다. 이 추가는 필요도 없다: 새 클래스가 Runtime에 있고 WorldSelect는 이미 Runtime을 참조한다 |
| 2 | 차단 | patch: `GridPlacement.cs` 1행 `using UnityEngine;`, 26행 `Mathf.FloorToInt` | `CUBE.Runtime`은 `noEngineReferences: true`이고 Runtime 안 `using UnityEngine`은 0건이어야 한다(A2-3, 정본 A1r2 §1.2는 "Runtime 순수 연산"). 현재 Runtime 소스에 `using UnityEngine`이 없음을 grep으로 확인했다 | 신규 파일이 UnityEngine을 쓰므로 Runtime 컴파일이 실패한다(순수 로직 분리라는 목적에도 어긋남). 내릴 값은 `(int)MathF.Floor`류가 아니라 애초에 불필요하다: 아래 3번 |
| 3 | 수정 필요 | `GridPlacement.cs` 26행 | 정본 T1 API는 `DetailSurface.GridPosition(u,h,v,reference)`이며 `WorldPosition(u, h + (HeightAt(⌊u⌋,⌊v⌋) − reference), v)`를 재사용한다(A1r2 §1.2). 위치 계산은 `DetailSurface`의 `WorldPosition`이 맡는다 | `int column = Mathf.FloorToInt(h);`는 사용되지 않는 죽은 코드이고 높이 `h`를 floor한다(u·v가 아님). 시그니처도 정본과 달라 `GridPosition`이 아닌 높이 보정값만 돌려준다 |
| 4 | 수정 필요(회귀 위험) | `GridPlacement.cs` 27~30행, 호출부 `_cutaway != null` | 2026-12-16 디렉터 결정 "항상 격자 모드로 통일"(커밋 `c3e69875`, `DetailWorld.cs:540~541` 주석). 화면 배치 높이는 단면 상태로 갈라지지 않는다. `lessons.md` 1항이 정확히 이 재발을 경고한다. 현행 산식은 `h += HeightAt − reference`(무조건) | 패치는 `cutawayActive == false`면 `h`를 그대로 반환한다. 즉 단면이 꺼진 상태에서 지형이 열마다 자기 지면에 붙는 옛 배치로 돌아가고, 동굴 진입·이탈 때 화면이 튀던 문제가 되살아난다. T1-a(비트 동일) 위반이며 규칙 변경이므로 디렉터 결정 영역이기도 하다(AGENTS.md §6) |
| 5 | 수정 필요 | 증거·절차 | T1-a 비트 동일 계산 테스트(소수 높이·침하 열·면 밖·연산 순서 반례 2326.3f)를 **먼저** 쓰고 FAIL을 확인한다(AGENTS.md §3.0, §5-1) | 패치에 테스트가 없다. 연산 순서(`정수 뺄셈 후 float에 더함`)는 우연히 현행과 같지만 검증된 바 없다 |
| 6 | 수정 필요(범위) | 단계 게이트 | 진행표 §0: 검토 상태 "대기"인 단계가 있으면 다음 단계 변경을 시작하지 않는다. 현재 A3가 "대기", T1은 "미착수"이며 "T1 게임 코드 변경은 착수하지 않았다(A3 먼저)". T1-f: 커밋은 `ToPosition` 한 줄과 `GridPosition` 추가뿐 | 이 패치는 T1 게임 코드 변경이다. 외부 검토 회신 전에는 착수 불가. asmdef 수정은 T1-f의 허용 범위 밖이다. 충돌 분기 보존도 유지는 되지만(`!_collisionMode` 가드 유지) T1-b·T1-e(충돌 정점 해시, 고의 실패 픽스처) 증거가 없다 |

## 3. 확인한 것 / 못 한 것
- 확인(관측): asmdef 두 파일의 참조 방향, Runtime asmdef의 `noEngineReferences`, `DetailWorld.cs:536~548` 현행 산식과 `_collisionMode` 가드, 진행표 상태.
- 유지된 점(관측): 충돌 분기(`_collisionMode`)는 패치 후에도 `WorldPosition` 그대로이고, 정수 뺄셈 순서는 현행과 같다.
- 미확인: 패치를 적용한 실제 컴파일(읽기 전용이라 실행하지 않음), `DetailWorld.cs`의 `using CUBE.World` 존재(1~6행에서 확인됨), T1-b 충돌 해시 변화(수집기 미실행). 재검사는 `tools\check-a2.ps1 -Suite arch`(A2-1~3)와 `tools\check-view-compile.ps1`, 이후 T1-a 계산 테스트의 FAIL→PASS.

## 4. 최종 판정
- **판정: 수정 후 재검토**
- 근거: 의도(순수 로직 분리)는 T1과 맞지만, (1) WorldSelect→Integrated 참조가 순환을 만들어 컴파일이 안 되고 (2) Runtime에서 UnityEngine을 쓰며 (3) 단면 분기가 "항상 격자" 결정을 되돌려 동굴 진입 화면 튐을 재발시킨다. 증거(테스트·충돌 해시)도 없다.
- 수정 방향: asmdef 변경을 전부 되돌린다. 신규 연산은 Runtime `DetailSurface.GridPosition(u,h,v,reference)`로 두고 `WorldPosition(u, h + (HeightAt(⌊u⌋,⌊v⌋) − reference), v)`를 UnityEngine 없이 쓴다(floor는 `System.Math`/`MathF` 사용). 단면 인자는 없앤다. `ToPosition`은 `!_collisionMode`일 때만 새 API를 호출한다. 그 전에 T1-a 테스트를 먼저 쓰고 FAIL을 남긴다.
- **다음 단계 진행 가능 여부: 불가**(A3 외부 검토 회신 전에는 T1 게임 코드 변경을 시작할 수 없다. 이 패치는 적용하지 말 것).
