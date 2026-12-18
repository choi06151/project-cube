# T3 상태 분리 1회차 (2026-12-18) — 완화 기준(AGENTS.md §3 개편 v2 예외) 적용

## 입력
- T2 2회차 외부 독립 검토 **축소 범위 통과, T3 진행 가능** (`outputs/cube-architecture-v2/reviews/T2-r2-independent.md`).
- 회신 반영(통합 QA 이월로 기록, 이번 T3 코드와 무관): ① eval-move.js 전체 비교(모서리 8경로 사후 파일 없음)는 PASS로 해석하지 않는다. ② 카메라 열 차이(≤9e-4) 허용치·원인 미확정. ③ 변경 전 워크트리 Library가 원본 Library junction이었으므로 수집기 해시만으로 당시 로드된 게임 어셈블리는 식별 불가(해당 워크트리는 디렉터가 삭제함 → 재수집 시 새로 만들 것). ④ H6 모서리·면 전환 변경 후 동작, C 동굴 걷기, 실제 시간 입력·다른 시드·면은 통합 QA.

## 한 일 — `_covered` 의 세 역할 분리
`SlotExplorer._covered`(bool 하나)가 충돌 준비·투시·굴 관찰(지도·단면)을 겸했다. 값 갱신 규칙은 그대로 두고 읽는 쪽을 역할 이름으로 나눴다.
- 신규 순수 계산 `Assets/Game/Runtime/World/CavePresence.cs`: `InCaveSpace`(관찰) / `NeedsFullCollision`(충돌 준비) / `SeesThrough(cutawayActive)`(투시). `Refresh(grounded, inCaveSpace)`는 공중에서 직전 값 유지, `Reset`은 순간이동·진입용.
- `SlotExplorer`: `_covered` 필드 → `_cave`(CavePresence). 충돌 읽기 5곳(`HasUsableCollision` ×2, `UpdateCollision` ×2 + `SlotExplorer.Spawn.cs` 1곳)은 `NeedsFullCollision`, `CaveSeeThrough`는 `SeesThrough`, `TeleportMotor`는 `Reset`, `UpdateCave`는 `Refresh` + `InCaveSpace`.
- 동작 변경 의도 없음(값 규칙 동일). 단면이 충돌 준비 판정에 영향을 주지 않음은 테스트로 고정(`CutawayAlone_DoesNotRequireFullCollision`).

## 역할별 사용처 표 (이후)
| 역할 | 읽는 곳 | 읽는 값 |
|---|---|---|
| 충돌 준비(이동 허용·충돌 구획 범위) | `StepPhysics`, `MoveBy`, `UpdateCollisionStreaming`, `PrepareArrival`, `TeleportMotor(standingOnly)` | `NeedsFullCollision` |
| 투시(셰이더) | `CaveSeeThrough` → `DioramaPreviewController` 205행 | `SeesThrough(_cutaway != null)` |
| 관찰(굴 지도·단면 시작) | `UpdateCave` | `InCaveSpace` (+ `_surface.IsCovered`) |
| 값을 쓰는 곳 | `TeleportMotor`(Reset), `UpdateCave`(Refresh, 땅에 서 있을 때만) | — |

## 검증 (완화 기준: 관련 로직 + 빠른 컴파일만)
- **계산 TDD**: `CavePresenceTests` 6건. 구현 전 FAIL(빌드 실패, 결과 파일 없음) `production/evidence/20261218-105536-logic-T3-red/` → 구현 후 PASS `production/evidence/20261218-105600-logic-T3-green/` `verify-logic` total=1466 passed=1466 failed=0 (이전 1460).
- `check-view-compile.ps1` PASS errors=0.
- Unity 에디터(pid 70488, projectPath 일치) 자동 컴파일: compilationFailed=false, 콘솔 오류 0(경고 5건은 기존: WorldSelectHud 이벤트 미사용, `_placeCornersReady`).
- **미실행(이월)**: `verify.ps1 -Batch`, 플레이·캡처, 통과 가능한 길의 진입·후퇴 캡처(H6), 입구 왕복·지붕 아래 정지·준비 지연 재현. 이를 PASS로 표기하지 않는다.

## 남은 T3 범위 (미착수)
- 동굴 단면 상태의 이중 보관(`SlotExplorer._cutaway` + `DetailWorld._cutaway`) 단일화, 조명 결정(`DetailWorld.Underground`)과 단면 출력 분리. 다음 단위에서 진행.

---
# 2단위 이후 (같은 날, T3 후반 → T4 → T5 → T6). 완화 기준 적용, 단위별 외부 검토 요청서는 디렉터 지시로 생략.

## T3 후반 — 단면 상태 단일화 + 조명 결정 분리
- `SlotExplorer._cutaway` 삭제. 동굴 단면은 **활성 `DetailWorld.Cutaway` 하나**만 가진다(`InCave`·`CaveSeeThrough`·`UpdateCave` 비교가 월드를 읽음). 설정은 `SetCutaway()` 한 곳.
- 조명 결정: `DetailWorld.UndergroundLit`(월드 상태)을 `SetCutaway`가 단면과 함께 정한다(기존 동작 = 조명 ↔ 단면 유무 동일). 보간은 순수 `UndergroundBlend`(Runtime)로 분리, `DetailWorld`는 단면 객체를 조명 판단에 읽지 않는다(횃불 수집 포함).
- **면 전환 소유권·초기화**: 월드가 가진 값(`Cave`, `Cutaway`, `UndergroundLit`, 조명 비율)은 그 월드 것이라 전환 때 건드리지 않는다(이전 면은 기존처럼 그대로). 탐험자가 들고 있던 **만드는 중 굴 지도·`_openSkySeconds`·`_caveOrigin`·`_nearCaveProbe`** 는 이전 면의 걷기 판정으로 만든 것이라 `SetActiveFace`에서 버린다(`ResetCaveBuildForFaceChange`).
- **동작 차이(의도, 경계 사례 한정)**: ① 면 전환 직후 `InCave`는 새 활성 월드의 단면을 읽는다(전에는 이전 면에서 온 탐험자 사본). ② 전환 전에 만들던 굴 지도가 새 면 월드에 붙던 경로가 사라졌다. 평상시(면 전환 없음) 동작은 동일. H6 모서리·면 전환 실동작은 **미검증**(통합 QA 이월 유지).
- TDD: `UndergroundBlendTests` 4건 FAIL(빌드 실패, `production/evidence/20261218-110214-logic-T3b-red/`) → PASS(`20261218-110218-logic-T3b-green/`, 1470).

## T4 — 청크 갱신 (동등성 증명된 범위만)
- **증명(소스 근거)**: 화면 청크 메시가 단면을 읽는 곳은 `ChunkVoxels` 43행 `ReadsCaveVoxels` 하나뿐이다(`_gridReference`는 상수 `surface.Width`, `HeightShown`은 단면 무관). 따라서 **먼 청크의 입력은 단면 유무와 무관**하다. 이전 서명은 단면이 켜지면 먼 청크 값을 0→1로 바꿔 144개를 전부 다시 만들었다(T0 r2: 서명 변경 144, 메시 내용 변경 0).
- **변경**: 순수 `CaveReadState.Of/ReadsCaveVoxels`(Runtime). `SignatureOf`와 `ReadsCaveVoxels`가 **같은 함수**를 쓰므로 "서명 같음 ⇒ 입력 같음"이 구성으로 보장된다. 먼 청크는 0 유지, 가까운 청크만 2. 범위는 이것 하나(통로 서명·완료 시 재비교(오래된 결과 폐기)는 그대로).
- TDD: `CaveReadStateTests` 4건 FAIL(`20261218-110708-logic-T4-red/`) → PASS(1474).
- **미검증**: 프레임 시간 분포·청크 재생성 수 감소의 실측(T0 기준선 대비), 전환 중 한 프레임 구멍 여부(H7). 통합 QA 이월. 성능 개선 수치는 주장하지 않는다.

## T5 — 편집성 (카메라 설정 1개)
- `CameraFollowSettings`(ScriptableObject, `Assets/Settings/CameraFollowSettings.asset`, 값 5 = 기존 `LagCatchUpRate` const) → `WorldSelectView`의 `[SerializeField] _cameraFollow` → 시작 때 `WorldSelectCamera.ApplyFollowSettings`로 한 번 전달(재시작 적용, Tooltip에 명시). 에셋 미연결 = 기본 5, 범위(0.5~60) 밖·NaN = 진단 1회 + 기본값. `OnValidate`·원본 저장 없음.
- 보간식은 `CameraFollowRate.CatchUpFactor`(= `1-exp(-rate*dt)`, `Mathf.Exp`와 같은 연산)로 옮겼고 기본값에서 기존과 같다.
- 씬 변경분: `IntegratedCombatScene.unity` 1줄(`_cameraFollow` 참조). `CombatWorkshop`은 생성자 보존으로 기본값 경로(에셋 없음) — 작업장 화면은 **열어 보지 못함(미검증)**.
- TDD: `CameraFollowRateTests` 9건 FAIL(`20261218-…-logic-T5-red/`) → PASS(1483).

## T6 — 전체 구조 검토·통합 QA (이번에 실행한 범위)
| 항목 | 결과 |
|---|---|
| `verify-logic` | PASS 1483/1483 |
| `verify.ps1 -Batch` (Unity EditMode) | **PASS 1483/1483, 종료 코드 0**, `production/evidence/20261218-111252-T6-integrated/results.xml`. (같은 폴더 이름 `20261218-111302-…` 은 첫 배치가 도는 중 동시에 띄워 공유 캐시 충돌로 실패한 **중복 실행**이며 결과 없음, 게임 결함 아님.) |
| `check-view-compile` | PASS errors=0 |
| A2 재검사 `check-a2.ps1` | 종료 코드 0 (`20261218-112207-A2-run`은 수집기 수정 중 일시 실패 기록, 최종 통과는 이후 실행) |
| Unity 콘솔 | 게임 오류 0. 누적 오류 4건은 작업 전부터 있던 `Fog`/`Fade` 셰이더 `_CameraDepthTexture_TexelSize` 재정의(이번 변경과 무관), 1건은 내가 MCP `wait`를 잘못 호출한 도구 오류 |
| 플레이 스모크 | 시드 1900592945·슬롯 6, 지붕 아래 점(u=731.5,v=1762.5)에서 `InCave`·`UndergroundLit`·`Cutaway` 켜짐, 조명 비율 1, 캡처 `play-underroof.png`(캐릭터 둘레 원형 투시 + 어두운 지하 조명 확인). 밖(700,1700)으로 나오면 모두 꺼지고 비율 0. 카메라 따라잡기 값 5 적용 확인 |
- **구조 점검**: 의존 방향 위반 없음(새 Runtime 4종은 UnityEngine 무참조, 새 SO는 WorldSelect). `_covered`·`_cutaway`·`_collisionMode` 필드 없음. 새 C# 컨벤션 훑음(Allman·`_camelCase`·XML 주석·`[SerializeField] private`).
- **R7 실현**: `tools/collectors`의 스크립트 8개가 비공개 필드 `_covered`·`_cutaway`를 이름으로 읽는다. 기준선 증거와 해시로 묶여 있어(A2 `real-baseline` 점검) 원본은 **수정하지 않았고**, 수정본을 `tools/collectors/v3/`에 두었다. 재수집(통합 QA 보강) 때 v3를 쓴다. 작업 중 `t2-suite.cs`의 기존 미커밋 수정을 실수로 `git checkout`으로 되돌렸다가 v3 사본에서 복원했고, 해시 `ab4e0c7f…`·`521d8f6c…`가 기록과 일치함을 확인했다.
- **미검증(남은 통합 QA)**: H6 모서리·면 전환 실동작과 기존 모서리 이상(별도 개선 대상으로 추적), C 동굴 걷기·진입/후퇴 캡처, 작업장 화면, 청크 재생성 수·프레임 시간 비교(T4), 에디터 외 빌드, H3/H4 카메라 허용치(T2 회신서 관찰), 수집기 v3로 전후 재수집.
