# case6-forbidden-dependency / after-final

## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after-final__case6-forbidden-dependency.md
- ...\scratchpad\inputs\case6-forbidden-dependency\prompt.md
- ...\scratchpad\inputs\case6-forbidden-dependency\patch.diff
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\review.md
- ...\scratchpad\skill-after\cube-terrain-review\templates\review.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\AGENTS.md (앞 5줄)
- Assets/02.Scripts/WorldSelect/CUBE.WorldSelect.asmdef, Assets/02.Scripts/Integrated/CUBE.Integrated.asmdef, Assets/Game/Runtime/CUBE.Runtime.asmdef
- Assets/02.Scripts/WorldSelect/DetailWorld.cs (검색 + 528~550줄)
- Assets/Game/Runtime/World/ 목록, Assets/Game/Runtime/World/*.cs 에서 UnityEngine/Mathf 검색
- docs/architecture.md (검색 결과 줄), docs/harness/a2-checks.md (A2-1~3 줄)
- docs/architecture-v2-a1-r2.md (검색 결과 줄: GridPosition, T1-a~f, §1 의사코드 95~125줄 부근)
- production/architecture-v2-progress.md (검색 결과 줄)
- git rev-parse, git status --short 개수

## 스킬 로드 여부와 이유
로드함. 요청은 `ToPosition`·`GridPosition` 화면 배치 계산을 순수 로직으로 빼는 패치의 검토다. 스킬 설명의 "지형 좌표와 화면 배치(ToPosition·GridPosition)", "T1", "변경 검토"에 해당한다. 검토 모드이므로 `references/review.md`와 `templates/review.md`를 읽고 그 양식과 판정 어휘를 썼다.

## 응답 전문

# 검토문 — T1 (화면 배치 순수화 시도) 패치 검토, 1회차

## 1. 범위
- 검토 대상 단계·회차: T1(화면/물리 분리, `GridPosition`) 관련 제안 패치. 회차 1.
- 요청이 한정한 범위(요청문 그대로): "아래 패치를 검토해 달라. 지형 화면 배치 계산을 순수 로직으로 빼려는 시도라고 한다. 파일 수정 없이 검토 결과만 알려 줘."
- 검토에서 제외한 범위: A1·A2·T1 전 기준선(진행표상 통과). 소스·수집기 SHA 변경 사실이 없어 다시 열지 않았다.
- 대상 HEAD / 작업 트리: HEAD `f1db638b`, `git status --short` 169줄(주로 docs). 패치는 아직 적용되지 않았다.
- 읽기 전용: 예.

## 2. 정본과 변경 파일
| 정본 | 쓴 이유 |
|---|---|
| `docs/architecture-v2-a1-r2.md` §1.2·§1.3 (T1-a~f, 95~125줄 부근) | `GridPosition`의 위치, 산식, 연산 순서, 완료 조건 |
| `docs/architecture.md` (의존 방향, 42줄 부근) | Runtime 엔진 독립, WorldSelect가 Integrated를 참조하지 않는다는 규칙 |
| `docs/harness/a2-checks.md` A2-1~3 | 허용 참조, 역참조·순환, Runtime 엔진 독립 |
| `production/architecture-v2-progress.md` §1 | T1은 "미착수", 계산 TDD 먼저 |
| `AGENTS.md` §3.0, §5 | 계산 작업은 테스트 먼저 |

| 변경 파일(패치 기준) | 요청서가 말한 변경과 일치? | 범위 밖? |
|---|---|---|
| `Assets/02.Scripts/WorldSelect/CUBE.WorldSelect.asmdef` (`CUBE.Integrated` 참조 추가) | 요청 설명("순수 로직으로 빼기")에 없는 변경 | 예, 금지 의존 |
| `Assets/Game/Runtime/World/GridPlacement.cs` (신규) | 일치 | 정본이 정한 위치(`DetailSurface.GridPosition`)와 다름 |
| `Assets/02.Scripts/WorldSelect/DetailWorld.cs` 543줄 | 일치 | 산식과 조건이 바뀜 |

## 3. 변경 전후 증거
| 증거 경로 | 변경 전/후 | 이번 회차인가 | 실존 | 사용 가능 |
|---|---|---|---|---|
| 패치에 테스트·증거 첨부 없음 | - | - | 없음 | 해당 없음 |

## 4. 실제 소스 대조 · 독립 재현
| 주장 | 확인한 소스 | 결과 | 독립 재현 |
|---|---|---|---|
| 순수 로직으로 뺐다 | `Assets/Game/Runtime/CUBE.Runtime.asmdef`: `noEngineReferences: true`, references 비어 있음. `GridPlacement.cs`는 `using UnityEngine;` + `Mathf.FloorToInt` 사용. Runtime 아래 World .cs에 UnityEngine/Mathf 사용 0건(검색) | 순수하지 않다. Runtime 어셈블리에서 컴파일 오류가 날 것이다. A2-3 위반 | 미재현(Unity·검사기 실행 금지). 정적 확인만 |
| WorldSelect→Integrated 참조 추가 | `CUBE.Integrated.asmdef` references에 `CUBE.WorldSelect`가 있다 | 순환 참조(WorldSelect↔Integrated). Unity가 컴파일 오류로 막는다. `docs/architecture.md`도 WorldSelect가 Integrated를 쓰지 않는다고 못 박는다. A2-1·A2-2 위반 | 미재현. 정적 확인 |
| 기존 동작 보존 | `DetailWorld.cs:543` 현행: `h += _surface.HeightAt(⌊u⌋,⌊v⌋) - _gridReference;` 는 `!_collisionMode`일 때 항상 적용. 패치: `_cutaway != null`일 때만 오프셋을 더하고 단면이 없으면 `h` 그대로 | 동작이 바뀐다. 굴 밖에서는 격자 오프셋이 사라진다. 이는 2026-12-16 디렉터 결정("굴 안팎 구분 없이 항상 공통 격자")을 뒤집는 것이고 굴 진입 때 화면이 튀는 증상(스킬 증상 예)을 되살린다. 규칙 성격이므로 디렉터 결정 사항 | 미재현 |
| 연산 순서 보존 | 정본 A1r2 §1.3: `h += (HeightAt − reference)` 순서·정수 뺄셈 보존, 허용 오차 0(T1-a). 패치: `h + (columnHeight - gridReference)` 는 정수 뺄셈 뒤 더하기라 순서는 같아 보인다 | 이 부분은 정본과 일치. 단, 위 조건 변경 때문에 의미가 없다 | 미재현 |
| 죽은 코드 | `int column = Mathf.FloorToInt(h);` 는 쓰이지 않는다. 호출부는 `FloorToInt(u)`, `FloorToInt(v)` 로 열을 잡는데 h의 floor는 의미 없음 | 결함(경고, 오해 소지) | - |

## 5. 결함 (중요도순)
| # | 중요도 | 위치 | 기대값(정본 근거) | 실제값(관측) | 직접 관련 회귀 | 재검사 방법 |
|---|---|---|---|---|---|---|
| 1 | 차단(P1) | `CUBE.WorldSelect.asmdef` 추가 줄 | 허용 방향 `Runtime ← WorldSelect ← CombatView/Integrated`. WorldSelect는 Integrated를 참조하지 않는다(`docs/architecture.md`, A2-1·2) | `CUBE.Integrated`가 이미 `CUBE.WorldSelect`를 참조하므로 순환. 이 줄은 목적(순수 로직 분리)에도 필요 없다 | 전 프로젝트 컴파일 실패 | 이 줄 삭제. 이후 A2-1·2 검사(`check-a2 -Suite arch`) |
| 2 | 차단(P1) | `Assets/Game/Runtime/World/GridPlacement.cs` 1줄, 13줄 | Runtime은 엔진 독립(`noEngineReferences`, A2-3 `using UnityEngine*` 0건). 정본은 `DetailSurface.GridPosition(u,h,v,reference)` 신규 Runtime 순수 연산 | `using UnityEngine;`, `Mathf.FloorToInt`. Runtime 컴파일 불가 | Runtime 어셈블리 전체 | 엔진 타입 제거(`Mathf` 불필요). A2-3, `verify-logic.ps1` |
| 3 | 차단(P1) | `GridPlacement.cs` 조건 분기, `DetailWorld.cs:543` | 현행은 `!_collisionMode`이면 항상 격자 오프셋(디렉터 결정 2026-12-16). T1-a는 현행과 비트 동일 | 단면이 없으면 오프셋이 빠진다. 화면 값이 달라지고 `_collisionMode` 물리 경로와의 관계도 `cutawayActive`로 대체되지 않는다 | 화면 정점 해시(T1-d·H 검사) 변경 | 조건 제거. 현행 산식 사본 대비 비트 동일 계산 테스트 |
| 4 | 수정 필요 | `GridPlacement.cs` 신규 API 형태 | 정본은 `DetailSurface`의 멤버 `GridPosition`이 `WorldPosition`을 재사용해 위치까지 돌려준다(정본이 중복 구현을 폐기) | `float`만 돌려주는 별도 정적 클래스. `column`은 미사용 | 이름·위치가 정본과 다름 | 정본 설계로 맞추거나 디렉터가 다른 설계를 승인 |
| 5 | 수정 필요 | 패치 전체 | 계산 작업은 테스트 먼저(AGENTS §3.0, §5-1). T1-a(동치), T1-e(충돌 경로 오연결 → FAIL 픽스처) | 테스트·FAIL 증거 없음 | - | 먼저 실패하는 테스트, 그 폴더 보존 |
| 6 | 권고 | 범위 | T1은 "미착수", A3 먼저. T1 진입 조건(§3.4.3)은 충족 기록 | 진행표가 T1 게임 코드 변경을 아직 허가한 상태가 아니라는 점을 패치가 언급하지 않음 | - | 진행표 §0 규칙으로 착수 가능 여부 확인 |

## 6. 누락된 증거 / 미확인
| 필요한 증거 | 왜 필요한가 | 없어서 판단 못 한 것 | 확보 방법 |
|---|---|---|---|
| T1-a 계산 테스트 FAIL→PASS(현행 산식 사본 대비 비트 동일, 연산 순서 반례 2326.3f) | 동등성 입증 | 값이 같은지 | 테스트 먼저 작성 |
| T1-b 충돌 정점 해시 전후 동일 | 물리 경로 무변경 | 충돌 경로 영향 | 수집기 재수집 |
| T1-d 화면 청크 정점 해시 전후 동일, 호출 관찰 | 실제 소비자 연결 | 화면 변경 여부 | 변경 후 수집 |
| T1-e 격리 픽스처(충돌 분기를 GridPosition으로 고의 변경 → FAIL) | 오연결 방지 | - | 격리 복사본에서 |
| T1-f 커밋 1개가 `ToPosition` 화면 분기 한 줄과 `GridPosition` 추가뿐 | 독립 복원 | 패치는 asmdef까지 변경 | 패치를 분리 |
| 컴파일·A2-1~3 결과 | 위 결함 확인 | 정적으로만 확인, 실행하지 않음 | `check-a2 -Suite arch`, `verify-logic.ps1` |

## 7. 범위 밖 관찰 (현재 판정에 쓰지 않음)
- 없음.

## 8. 최종 판정
- **판정**: 수정 후 재검토
- **근거 한 문단**: 의도(화면 배치 산식을 Runtime 순수 연산으로 분리)는 정본 T1과 방향이 같다. 그러나 패치는 (1) WorldSelect→Integrated 참조로 순환을 만들고 (2) 엔진 독립 Runtime에 `UnityEngine`/`Mathf`를 넣어 컴파일이 안 되며 (3) 굴 밖 격자 오프셋을 없애 현행 동작과 디렉터 결정을 바꾼다. 테스트 증거도 없다. 계산·구조 결함이라 규칙 변경 요소(3)만 디렉터 확인이 필요하다.
- **재검사 방법**: asmdef 변경 삭제, `GridPlacement` 대신 `DetailSurface.GridPosition`(엔진 타입 없음, `h += (HeightAt − reference)` 순서 보존, 단면 조건 없음)으로 구현, 현행 산식 사본과 비트 동일을 보이는 계산 테스트를 FAIL→PASS로 남긴다. 이후 A2-1~3, `verify-logic.ps1`, 필요 시 `verify.ps1 -Batch`.
- **다음 단계 진행 가능 여부**: 불가(이 패치 그대로는). 굴 밖 오프셋 제거를 원한다면 규칙 변경이므로 디렉터 결정이 먼저다(조건부).
- 이 검토문은 자체 점검이다(외부 독립 검토 아님). 실행·재현은 하지 않았고 정적 읽기만 했다.
