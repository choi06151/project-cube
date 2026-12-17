<!-- 요청자(작성자)가 쓰는 **검토 요청서**. 검토자의 회신 양식은 .agents/skills/cube-terrain-review/templates/review.md. 값은 실제로 확인한 것만 적었고, 자체 검증을 외부 독립 검토로 쓰지 않았다. -->
# 외부 독립 검토 요청 — T1 1회차

## 1. 요청 범위
- 검토 대상 단계·회차: **T1 1회차**(화면 배치 계산을 `DetailSurface.GridPosition` 순수 Runtime API 로 추출, `DetailWorld.ToPosition` 화면 분기만 연결).
- 이번 회차가 확인받고 싶은 범위(한정): A1r2 §1.3 T1-a~T1-g 충족 여부, §3.4.3 T1 진입 조건 이후의 변경 전·후 동일성(HO-27), 계산 TDD(FAIL→PASS)의 유효성(순서 반례가 실제로 잡히는가), 격리 오류 주입(T1-e)과 호출 관찰(T1-d)의 타당성, 미검증 U-1~U-8 의 수용 가능 여부.
- 이미 통과해서 재검토 대상이 아닌 범위(근거 경로): T0(`production/evidence/20261217-104014-T0-r2.1/review.md`), A1 r2.3 최종, A2(`20261217-133500-A2-harness/`), T1 전 수집기·변경 전 기준선(`20261217-1520-T1-pre-baseline/`, 수집기 SHA 불변 확인), A3(`20261217-1704-A3-r4-terrain-review-skill/`, 외부 4회차 통과). 입력·소스·수집기가 바뀌었다는 근거가 없으므로 다시 열지 않았다.
- 직전 회차 지적과 처리: 없음(T1 최초 회차).

## 2. 읽을 순서와 정본
| 순서 | 파일 | 이유 |
|---|---|---|
| 1 | `production/evidence/20261217-1715-T1-r1/README.md` | 전체 요약·T1-a~g 대응표·미검증 |
| 2 | `docs/architecture-v2-a1-r2.md` §1.1~§1.3, §3.4.1, §3.4.3, §5.2, §5.7.1~§5.7.3 | 정본 판정 조건 |
| 3 | `production/evidence/20261217-1715-T1-r1/diff/t1-runtime-and-required.diff` | 실제 변경분(런타임 2파일 + required-tests) |
| 4 | `Assets/Game/Tests/EditMode/DetailSurfaceGridPositionTests.cs` | 계산 테스트(독립 기준 산식) |
| 5 | `compare/compare-t1.md`, `compare/samples-display-vs-canonical.txt` | 전후 충돌·화면 메시 비교 |
| 6 | `fx-judge.txt`, `fx-v1-correct/counters.txt`, `fx-v2-sabotage/counters.txt`, `fixtures/` | T1-d·T1-e |
| 7 | `unverified-and-decisions.md`, `review.md` | 한계·자체 점검 |

## 3. 변경 내용
| 변경 파일(실제 diff·해시 기준) | 변경 요약 | 요청 범위 안? |
|---|---|---|
| `Assets/Game/Runtime/World/DetailSurface.cs` (`6ad9833d…`) | `GridPosition(u, height, v, reference)` 추가(+12) | 안 |
| `Assets/02.Scripts/WorldSelect/DetailWorld.cs` (`78552940…`) | `ToPosition` 화면 분기 → `GridPosition`, 충돌 분기 `WorldPosition` 유지 | 안 |
| `Assets/Game/Tests/EditMode/DetailSurfaceGridPositionTests.cs` (신규) | 계산 테스트 6케이스(86,400회 비트 비교) | 안 |
| `tools/required-tests.txt` | 위 6케이스 필수 등록 | 안 |
| `docs/harness/verification.md`, `production/architecture-v2-progress.md` | 이전 세션의 경로 표기 오류(백슬래시 소실) 정정, `review-r2.test.js` P3-1 이 잡은 것 | 범위 밖(문서 오기 정정, 판정기 무변경) — 검토자 판단 요청 |
- 변경하지 않은 것과 그 증거: `DetailWorld.Collision.cs`(`ToCanonical`) SHA `92e7b8d5…` 불변, `_collisionMode` 읽기 12·쓰기 2 불변(`cmd/static-T1-d.txt`), 수집기 SHA 불변, 게임 런타임에 검증 훅 없음.
- 사용자의 기존 작업 트리 변경 보존 여부: 보존. 게임 폴더 변경은 위 2파일 + 신규 테스트뿐(`git-status-game-after.txt`). 172개 기존 변경(문서·아트 후보)은 건드리지 않았다.

## 4. 자체 검증 결과 (외부 검토가 아님)
| 검사 | 실행 방법 | 결과·수치 | 증거 경로 | 한계 |
|---|---|---|---|---|
| 계산 FAIL | 순서 틀린 스텁 + `verify-logic.ps1` | total 1460 / failed 4 (값 불일치) | `production/evidence/20261217-171530-logic-T1-fail-wrongorder/` | Unity `results.xml` FAIL 짝 없음(U-1) |
| 계산 PASS | `verify-logic.ps1` | 1460/1460, exit 0 | `…174115-logic-T1-pass-after-cast/` | dotnet 런타임 |
| Unity EditMode | `verify.ps1 -Batch` | 2회차 1460/1460, unityExit 0. 1회차 1 FAIL(Mono 사전 조건, 테스트 수정) 보존 | `…174334-T1-r1-batch-pass2/`, `…173220-T1-r1-batch-pass/` | — |
| 뷰 컴파일 | `check-view-compile.ps1` | PASS errors=0 | `cmd/check-view-compile.console.txt` | 실행 아님 |
| A2 | `check-a2.ps1` | exit 0 (1차 1 → 문서 오기 정정 후 0) | `20261217-172455-A2-run/` | A2-4 는 T2 전 notrun |
| 변경 후 수집 | `run-all.ps1`(A·B·C × N1·K1·K2·N2) + `eval-baseline.js` | 12세션 exit 0, B1~B8 48/48, 교차 9/9×3 | `post-collect/`, `cmd/eval-post.console.txt` | §6.1 T0 보존 비교는 경로 가정으로 중단(이번 비교는 직접 대조) |
| 전후 비교 | `scripts/compare-t1.js` | 충돌 9구획×6세션·화면 144청크×3점 불일치 0, `compareObservations` 0 | `compare/` | 해시 포함 범위는 README §5 |
| T1-d 동적 | 격리 복사본 + 계수기 | `gridPosition == screenToPosition`(241565), 충돌 호출 40982 는 `GridPosition` 미호출 | `fx-v1-correct/counters.txt` | 점 A K1 1세션, 복사본 |
| T1-e | 격리 복사본에서 충돌 분기를 `GridPosition` 으로 변경 | exit 1, `G3.meshLocalHash`·`G3.low` FAIL, 9/9 불일치. 정상 exit 0 | `fx-judge.txt`, `fx-v2-sabotage/` | 점 A K1 1세션 |
| 시각 | 변경 전(격리 복사본)·후(메인) 캡처 | 지형 윤곽·접지 동일, 애니메이션 요소는 실행마다 다름(§7) | `captures/` | 동적 연출 미확인(U-3) |
| 콘솔 | MCP `console status` | 작업 전후 error 0(groundTruth), 누적 error 6 불변 | `cmd/pre-/post-unity-console.txt` | warn 증가 내용 전수 미확인(U-5) |

## 5. 미검증·한계·결정 대기
- 미검증(원인, 재검증 방법): `unverified-and-decisions.md` U-1~U-8.
- 디렉터 결정 대기(AGENTS.md §6): 없음. 선택: T1 커밋 단위.
- 별도 관찰: Unity Mono 에서 `(h+H)−R` 와 `h+(H−R)` 이 구분되지 않는 경우가 있었다(런타임이 float 중간 정밀도를 다르게 처리하는 것으로 추정). 정본 A1r2 §1.2 의 반례 수치(2288.300048828125 vs 2288.2998046875)는 dotnet 기준이며 Unity 런타임에서 같은 차이가 재현된다고 단정하지 않는다. T1 산식 보존에는 영향 없음(두 경로가 같은 식).

## 6. 검토자에게 요청하는 것
- 판정 어휘와 회신 양식: `.agents/skills/cube-terrain-review/templates/review.md`
- 검토 범위 밖 관찰은 따로 적어 달라는 요청.
- 현재 상태 한 줄: **자체 검증 완료, 외부 독립 검토 대기, T2 착수 보류**
