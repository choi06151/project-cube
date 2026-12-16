# CUBE T0 r1 검토 자료 (기준선)

## 1. 식별
| 항목 | 값 |
|---|---|
| 단계 / 회차 | T0 기준선 / r1 (선행 검토 없음) |
| 작업 트리 | `C:\Users\choi0\orca\workspaces\project-cube\클린-아키텍쳐-리펙토링` (브랜치 `choi06151/클린-아키텍쳐-리펙토링`) |
| 기준 HEAD | `c65e3333` (= `origin/main`). 문서 기준 `c3e69875` 이후 병합 이력은 §2 참고 |
| 시작 ~ 종료 | 2026-12-16 20:00 ~ 20:15 (로컬 시각, 증거 폴더 이름 기준) |
| 증거 폴더 | `production/evidence/20261216-200454-T0-r1/` (본 문서 위치), 배치 `production/evidence/20261216-200802-T0-baseline/` |
| 코드 변경 | **T0에서 게임 코드 변경 없음.** 증거 폴더 2개만 추가 |

## 2. 변경 범위
- 시작 전 `git status --short`: 깨끗함(출력 없음). 종료 후: `?? production/evidence/20261216-200454-T0-r1/`, `?? production/evidence/20261216-200802-T0-baseline/`.
- **T0 이전의 정리 작업(T0 증거와 구분)**: 사용자 지시로 다른 워크스페이스의 미반영 변경을 `main`에 병합·푸시했다.
  - `f0c647d3`: `지형구현`(결정문, 기준선 1,454건 XML, 씬 재직렬화), `기획`(개편안) 병합.
  - `3e1c4849` + `c65e3333`: `구현` 브랜치 병합. 충돌 9곳은 사용자 지시("충돌은 지형구현을 따른다")대로 `main` 쪽을 채택(`-X ours`).
    그 결과 `Assets/03.Art/Runtime/HeroDepthOcclusion.cs`에서 마우스 조준 오프셋 코드 22줄을 제거했고(받는 셰이더 변수가 없어져 `wideCaveView` 미정의 컴파일 오류가 났음), `GraytailAtmosphere.hlsl`에 `float4 _GtOccAim;` 선언을 복원했다(`GraytailRoofGhost.shader`가 읽음; 값은 항상 0).
  - 주의: `구현`의 "넓은 지붕 시야(마우스 조준)" 기능은 의도적으로 비활성이며 **런타임 모습은 검증하지 않았다**(§5).
- 대상 파일 시작 해시(SHA256 앞 16자): `file-hashes-start.txt`. 종료 시점에 같은 파일의 변경 없음(`git status` 깨끗, 증거 외 변경 없음).
- 비밀값·개인 경로: 증거에 로컬 절대 경로(워크스페이스)가 포함됨. 계정·토큰 없음.

## 3. 증거 표
| ID | 검사 | 명령 / 방법 | 종료 | 기대 | 관측 | 증거 | 판정 |
|---|---|---|---|---|---|---|---|
| H1 | 조건 고정 | `run.json`, `sample-*.json` | - | 가림 외 조건 동일 | 시드 1900592945, 슬롯 6, u=731.5 v=1762.5 feet=2326, 카메라 위치 차 ≤ 1e-4, 해상도 1280x720 | `run.json`, `compare.json` | 통과(§4 한계) |
| H5 | 단면 OFF→ON→OFF | `probe.cs`(Play 모드, `script_eval`) | - | 공통 표본 위치 불변 | 25표본 × (화면, 화면 h+1, 정규) 최대 차이 A↔B=0, A↔C=0, B↔C=0 | `compare.json`, `sample-{a,b,c}-*.json`, `a-off.png` `b-on.png` `c-off-again.png` | 위치 통과 / 시각 한계(§4) |
| H7 | 청크 서명 | `_signatures` 덤프 | - | (기준선 수집) | OFF→ON, ON→OFF마다 **144개 청크 서명 전부 변경**(OFF: 127개 0, ON: 126개 1·근접 1개 2). 서명 A=C(0건 차이) | `compare.json` | 기준선 수집됨. 비용(ms)은 **미측정** |
| H9a | 뷰 컴파일 | `tools\check-view-compile.ps1` | 0 | PASS | PASS errors=0 (Art·Workshop 미포함) | 실행 출력 | 통과 |
| H9b | 로직 dotnet | `tools\verify-logic.ps1 -Label merge-impl` | 0 | 필수 포함 전부 PASS | total=1454 passed=1454 failed=0 | `D:\project-cube\production\evidence\20261216-200017-logic-merge-impl` (메인 트리, 미추적) | 통과 |
| H9c | Unity 배치 | `tools\verify.ps1 -Batch -Label T0-baseline` | 0 | 전부 PASS | total=1454 passed=1454 failed=0 skipped=0 inconclusive=0 unityExit=0 | `production/evidence/20261216-200802-T0-baseline/results.xml` | 통과 |
| H9d | Unity 컴파일/콘솔 | MCP `script_recompile`, `console_status` | - | 오류 0 | 수정 후 `compilationFailed=false`, groundTruth consoleErrors=0. 콘솔 누적 error 1건은 **제가 잘못 호출한 `asset_import` 오류**(게임 무관) | MCP 응답 | 통과 |

핵심 좌표(`compare.json`): 발 `feetScreen=(-228.25, 287.25, -550)`, `feetCanonical=(-228.25, 287.25, -569)`(화면·정규 좌표가 같은 논리 위치에서 19 월드 단위 다름 = 의도된 두 공간), `gridReference=2376`(=`surface.Width`), 샘플 한 열의 h→h+1 화면 간격 0.5(BlockSize).

## 4. 재현 방법과 한계 (질문: 다른 사람이 같은 입구·같은 높이를 재현할 수 있는가)
1. Unity 6000.3.22f1로 이 트리를 열고 `Assets/01.Scenes/IntegratedCombatScene` 재생.
2. `production/evidence/20261216-mouth-always-open/restore.cs`(시드 1900592945, `EnterSlot(6, (0,0,-1))`) → `probe.cs`의 `MODE="setup"`(u=731.5, v=1762.5, feet=2326, 반높이 6.4).
3. OFF = `world.Cutaway = null`(explorer 쪽 `_cutaway`는 유지해 되살아나지 않게 함), ON = explorer `_cutaway` 복원. 단계마다 6초 대기 후 캡처·`probe.cs`.
- **과거 캡처와 구분**: `production/evidence/20261216-cave-entry-pop/*.png`는 수정 전(동일 입구가 아님, 모드 분기 있음) 증거이며 이번 비교에 쓰지 않았다. 이번 3장은 HEAD `c65e3333` 기준 신규 캡처다.
- **한계 1**: 문서의 입구 좌표(732.63, 1762.52)는 하늘이 열린 구덩이라 단면이 자동으로 꺼져 OFF를 "강제"로 유지할 수 없다. 그래서 옆 칸(731, 2326, 1762, 지붕 아래)을 기준점으로 썼다. 즉 **입구 좌표와 동일 지점이 아님**(약 1.1칸 차이).
- **한계 2**: 이 지점에서 세 캡처는 지붕·지형 모양이 육안으로 같고 물결 반짝임(애니메이션)만 다르다. "단면 때문에 의도적으로 가려지는 지붕"이 이 화면에서는 드러나지 않아, **H5의 시각 비교로는 약하다**(위치 수치가 핵심 증거).
- **한계 3**: 최초의 자연 ON 표본(`sample-read.json`)은 다음 덤프에 덮어써져 보존되지 않았다. 설정 직후 `sample-a-off-switch.json`에서 시작한다.
- **한계 4**: 현재 코드는 `ToPosition`이 `_cutaway`를 읽지 않으므로 위치 불변은 예상된 결과다. 이전 분기 회귀를 막는 검사는 A2/T1 이후의 일이다.
- 프레임 순서(H9 관찰, 코드): `SlotExplorer.Tick` = 입력 → `UpdateCave` → `UpdateUnderground` → `StreamNearbyFaces` → `UpdateCollisionStreaming` → `StepPhysics` → `UpdateCameraLift` → `Place`.

## 5. 회귀·범위
- 가장 위험한 변경: **`구현` 병합**(코드 T0 범위 밖). `-X ours`로 섞은 파일이 컴파일되도록 고쳤으나 `Art` 셰이더·`GraytailRoofGhost`의 실행 모습은 미검증.
- 확인한 반례: 단면 토글에서 위치 불변(25표본), 카메라 고정(≤1e-4), 서명은 전 청크 변경.
- **미검증과 이유**: ① 청크 재생성 비용(ms)·프레임 시간 분포: 측정하지 않음 → T4에서 Profiler. ② 4.99칸 초점 점프(과거 관측, f6246): 재현 시도 안 함 → T3/H6. ③ 6면·12모서리·8꼭짓점 경계(H3): T1 범위. ④ `구현` 병합 후 지붕 반투명·마우스 조준 기능의 화면. ⑤ MCP 모드 NOT_RUN 표기는 verify의 `unity-mcp` 항목(도구는 에이전트가 직접 호출함).
- 복구: 모든 변경은 커밋이므로 `git revert 3e1c4849 c65e3333`로 `구현` 병합을 되돌릴 수 있다(푸시된 상태).

## 6. 검토 요청문
CUBE T0 r1 검토 요청. `C:\Users\choi0\orca\workspaces\project-cube\클린-아키텍쳐-리펙토링\production\evidence\20261216-200454-T0-r1\review.md`와 실제 변경분(HEAD `c65e3333`)을 대조해 주세요. 코드 수정 없이 결함을 중요도순으로 적고, 누락 증거와 다음 단계(A1) 진행 가능 여부를 판정해 주세요.

판정 선택지: 통과 / 수정 후 재검토 / 증거 부족 / 디렉터 결정 필요.

## 7. 진행 기록
| 단계 | 회차 | 실행 상태 | 검토 상태 | 증거 폴더 | 다음 명령 |
|---|---|---|---|---|---|
| T0 | r1 | 자체 검사 완료 | **검토 대기** | `production/evidence/20261216-200454-T0-r1/` | 회신 후 A1(읽기 조사만 선행 가능) |
