# T1 1회차 — 화면 배치 계산을 `DetailSurface.GridPosition` 으로 추출 (2026-12-17)

상태: **T1 1회차 구현 및 자체 검증 완료, 외부 독립 검토 대기, T2 착수 보류.** 커밋·푸시 없음. 외부 독립 검토 통과를 선언하지 않는다.
사용한 스킬: `.agents/skills/cube-terrain-review` 구현 모드(+ 필요 시 진단 모드 절차). `evals/` 는 열지 않았다.

## 1. 사전 상태 (`pre/`)
- HEAD `f1db638bfdc536956ff421202e99bebb823803fe`, 브랜치 `main`. 작업 트리 변경 172항목(문서·아트 후보 등 사용자·이전 단계 변경, `pre/git-status-full.txt`). 게임 코드(`Assets/Game`, `Assets/02.Scripts`) 변경 0 (`pre/git-status-game.txt`: 미추적 아트 후보뿐).
- 변경 전 SHA-256(`pre/sha256-sources-before.txt`, 원본 사본 `pre/*.orig`): `DetailSurface.cs` `57157282…`, `DetailWorld.cs` `f6ee6460…`, `DetailWorld.Collision.cs` `92e7b8d5…`.
- 기존 기준선의 수집기 해시가 그대로임을 확인: `collision-collector.cs` `60a92f5357dfde2dec63…`, `screen-collector.cs` `54906d32a42b03097063…` (= `20261217-1520-T1-pre-baseline/collectors-as-run/SHA256SUMS.txt`). 변경 후 수집 원본 54개의 `collector.sha` 도 같은 값(충돌 판정기 C1 통과).
- 작업 전 Unity 콘솔: groundTruth error 0 / warn 2 (`cmd/pre-unity-console.txt`). Unity MCP `list_instances` projectPath 가 이 프로젝트 루트와 같음 확인.

## 2. 실제로 바꾼 것 (`diff/game-runtime.diff`, `diff/t1-runtime-and-required.diff`)
| 파일 | 변경 | SHA-256(변경 후, `sha256-sources-after.txt`) |
|---|---|---|
| `Assets/Game/Runtime/World/DetailSurface.cs` | `GridPosition(float u, float height, float v, int reference)` 추가: `height += HeightAt((int)Math.Floor(u), (int)Math.Floor(v)) - reference; return WorldPosition(u, height, v);` (+12행) | `6ad9833d…` |
| `Assets/02.Scripts/WorldSelect/DetailWorld.cs` | `ToPosition` 본문: `_collisionMode ? _surface.WorldPosition(u,h,v) : _surface.GridPosition(u,h,v,_gridReference)` (A1r2 §1.2 의사코드) | `78552940…` |
| `Assets/Game/Tests/EditMode/DetailSurfaceGridPositionTests.cs` | 신규 테스트 6케이스(3+1+1+1) | `a3df8351…` |
| `tools/required-tests.txt` | 신규 6케이스를 필수 목록에 추가 | `21cd520d…` |
| `docs/harness/verification.md`, `production/architecture-v2-progress.md` | 경로 표기 오류(백슬래시 소실) 정정만 — A2 `review-r2.test.js` P3-1 이 잡은 이전 세션의 문서 결함. 판정기 무변경 | — |
- 변경하지 않은 것: `DetailWorld.Collision.cs`(`ToCanonical` 포함) SHA 동일, `_collisionMode` 읽기 12·쓰기 2 그대로(`cmd/static-T1-d.txt`), `_gridReference` 의미·침하·`WorldPosition`·충돌 생성 경로·카메라·단면·서명·캐시.
- 게임 런타임에 검증 전용 훅·카운터 없음(`grep GridPositionCalls|ToPositionCalls` 0건). 호출 관찰용 계수기는 **격리 복사본에서만** 넣었다(§6).

## 3. 계산 TDD (AGENTS.md §3.0, §5-1)
| 단계 | 내용 | 결과 | 증거 |
|---|---|---|---|
| 테스트 먼저 | 기대값은 **새 API 를 쓰지 않는 독립 사본**(`Baseline`: 이전 `ToPosition` 산식 그대로, `WorldPosition`·`HeightAt` 만 사용) | — | `Assets/Game/Tests/EditMode/DetailSurfaceGridPositionTests.cs` |
| FAIL | `GridPosition` 을 **연산 순서가 틀린 스텁**(`(h+H)-R`)으로 두고 실행. 컴파일 실패가 아니라 값 불일치 | **FAIL 4건**(total 1460, passed 1456, failed 4; exit 1). 예: `ref=2376 center h=2326.3: 기대 (0,1123.8,0) 실제 (0,1123.7998,0)` | `production/evidence/20261217-171530-logic-T1-fail-wrongorder/` (`results.trx`), `cmd/logic-fail.console.txt` |
| PASS | 정본 순서로 구현 | **PASS 1460/1460**(exit 0), 필수 케이스 누락 0 | `20261217-171744-logic-T1-pass/`, `…171957-logic-T1-pass-required/`, `…174115-logic-T1-pass-after-cast/` |
- 순서 반례: `2326.3f + (2338 − 2376) = 2288.300048828125`(이전 순서) vs `(2326.3f + 2338) − 2376 = 2288.2998046875`(바뀐 순서)를 상수로 고정하고, 실제 지면 열에서 `h = 4000.3f/4090.3f/2326.3f`로 **바뀐 순서가 실제로 다른 값을 내는 입력이 존재함**(`differing > 0`)을 사전 조건으로 단언한다. 이 사전 조건이 없으면 반례가 무효다.
- **발견(관찰)**: 위 사전 조건이 **Unity Mono 에서는 처음엔 성립하지 않았다**(`-Batch` 1회차: 1460 중 1 FAIL, `differing=0`; `20261217-173220-T1-r1-batch-pass/results.xml` 보존, `cmd/verify-batch-1-FAIL-mono-precondition.console.txt`). dotnet 은 float32 중간 반올림을 하지만 Unity Mono 는 중간값을 더 넓은 정밀도로 계산해 `(h+H)−R` 과 `h+(H−R)` 이 같아질 수 있다(추론). **게임 회귀가 아니다**: 이전·신규 산식이 같은 식이라 어느 런타임에서도 비트 동일(PASS 한 모든 비교). 오구현 헬퍼에 `(float)` 명시 캐스트를 넣어 반례를 런타임과 무관하게 고정했다(테스트 수정, 판정 완화 아님: 허용 오차 0 유지). 이로써 Unity Mono 에서 `h + HeightAt − reference` 식의 중간 정밀도가 런타임 의존이라는 사실이 확인되었으므로, **같은 식을 한 곳(`GridPosition`)에 둔 것이 이 단계의 안전 장치**다.
- Unity `results.xml` 의 FAIL 짝은 없다(미검증 U-1): 스텁 상태의 Unity `-Batch` 는 돌리지 않았다. FAIL→PASS 짝은 로직 dotnet 로 확보(AGENTS.md §4.1 이 허용하되 `-Batch` 대체는 아님).

## 4. 검증 결과 요약
| 검사 | 결과 | 증거 |
|---|---|---|
| `verify-logic.ps1` | PASS 1460/1460, exit 0 | `…174115-logic-T1-pass-after-cast/` |
| `check-view-compile.ps1` | PASS errors=0, exit 0 | `cmd/check-view-compile.console.txt` |
| `check-a2.ps1` | 합산 exit 0 (selftest 14/14, arch 5 pass + 1 notrun(A2-4 `_collisionMode`, T2 전 정상), t0 2/2, hash 1/1). 1차는 exit 1(문서 경로 오기 1건, §2 정정 후 재실행 0) | `20261217-172336-A2-run/`(1차), `20261217-172455-A2-run/`(재실행) |
| `verify.ps1 -Batch` (Unity EditMode) | **total=1460 passed=1460 failed=0 skipped=0, unityExit=0, exit 0** | `production/evidence/20261217-174334-T1-r1-batch-pass2/results.xml` (1회차 1 FAIL 은 위 §3, 보존) |
| 변경 후 수집(A·B·C × N1·K1·K2·N2) | 12세션 모두 exit 0, P0 B1~B8 **48/48 PASS**, C#↔JS `meshLocalHash` 교차 9/9×3점 | `post-collect/`, `cmd/eval-post.console.txt` |
| 변경 전↔후 비교 | 충돌·화면 모두 **불일치 0**(§5) | `compare/compare-t1.md` |
| Unity 콘솔 | 작업 후 groundTruth error 0, 누적 error 6 = 작업 전 6(전부 06:08~07:02Z 기존 항목), `compilationFailed=false`. warn 39→77 은 Play 시작마다 나는 기존 2D SRP Batcher 경고(내용 전수 확인은 하지 않음) | `cmd/pre-unity-console.txt`, `cmd/post-unity-console.txt` |
- `eval-baseline.js` 의 §6.1(T0 보존 비교)은 증거 폴더가 T0 폴더의 형제여야 하는 경로 가정 때문에 이 폴더에서 ENOENT 로 중단됐다(§1~5 출력은 완료). T0 보존은 이미 기준선 단계에서 통과했고 이번 비교는 `compare-t1.js` 가 기준선 원본과 직접 비교한다.

## 5. 변경 전 ↔ 변경 후 비교 (`compare/`, 스크립트 `scripts/compare-t1.js`, 원본 raw 는 읽기만)
- **충돌 메시(변경 전 `20261217-1520-T1-pre-baseline/raw` ↔ 변경 후 `post-collect/raw`)**: A·B·C × K1·K2 6세션 모두 `judgeCollisionChanged` exit 0(실행 검사 11), 구획 9개마다 faceId·count·hasCollider·정점수·인덱스수·`meshLocalHash`·`localToWorld`·full·low·undergroundArg 불일치 **0**.
- **화면 메시**: A·B·C 청크 144개 각각 key·서명·near·passage·정점/삼각형·`vhash`·`fullHash`·`localToWorld`·`subMeshRangesHash`·재질·서브메시 불일치 **0**, `compareObservations` chunksNew·samples exit 0, 변경 후 6회 모두 동일, `observation/1` 검증 통과.
- **표본 좌표(T1-c)**: `compare/samples-display-vs-canonical.txt` — 점 A 표본 51개의 `logic·canonical·display·displayH1` 이 전후 51/51 동일하고 `display≠canonical` 51개. 입구 A `feet` 표본: u=732.63…, v=1762.52…, **sunk=7**, canonical z=−569, display z=−544. B·C 는 좌표 필드 51/51 동일하고 달라진 필드는 투영값 `viewport` 뿐(카메라 정착 의존, 정본 §5.7.3 투영 허용 비교가 exit 0).
- **해시가 포함하는 범위**(§5.7.2): 충돌 `meshLocalHash` = 로컬 정점·인덱스 내용, `localToWorld` 는 별도 필드로 함께 비교. 화면 `fullHash` = 로컬 메시 내용, `vhash` = 월드 정점 가중 합, `localToWorld`·`subMeshRangesHash` 별도. 소품·빌보드·그림자·UI·카메라·조명·재질 셰이더 출력은 이 해시에 포함되지 않는다.
- 구분: ① 해시 값 일치(관찰 사실) = 충족. ② 정본이 요구하는 비교 기준(같은 수집기 SHA·인자, P0 통과, 구획·청크 전수) = 충족. ③ 원본 속성 동일의 직접 입증 = 메시 **내용**은 정점·인덱스 해시와 C#/JS 교차 검증으로, 좌표 **산식**은 순수 테스트(비트 동일)로 별도 입증. 해시 일치만으로 ③을 단정하지 않는다.

## 6. T1-a ~ T1-g 대응표 (A1r2 §1.3)
| # | 조건 | 판정 | 근거(관찰) | 한계 |
|---|---|---|---|---|
| T1-a | 화면 좌표 비트 동일, 순서 반례 | **충족(순수 계산)** | 3개 (seed,refine) × 6면 × 기준 5종 × 점 64종(총 비교 86,400회) × 높이 15종(정수·소수·`_shownFeet` 류 12.35·24.5·소품 `h+0.7f`=3.7·17.7·음수 −0.5/−1.5/−12.25·반례 2326.3/4000.3/4090.3), 면 밖·경계·6면 중앙·12모서리(면 변 위 9점 ×4)·8꼭짓점(면마다 4) 전부 `SingleToInt32Bits` 동일(허용 오차 0). 잘못된 순서 스텁에서 **FAIL 4건** 실측(§3) | 실제 소품 높이는 `h+0.7f` 형태의 대표 입력으로 대신함. 12모서리·8꼭짓점은 면 단위 좌표로 열거(큐브 모서리는 두 면이 공유) |
| T1-b | 물리 좌표 불변 | **충족(관찰)** | `DetailWorld.Collision.cs` SHA 불변(`ToCanonical` 불변). 충돌 구획 9×6세션 `meshLocalHash`·`localToWorld` 등 전부 불변(§5). 충돌 모드 `ToPosition` 분기는 코드상 `WorldPosition` 그대로(`diff`) | 충돌 해시는 A·B·C 3점의 K1·K2 구획 9개 범위. 다른 위치·면의 충돌 메시는 미수집 |
| T1-c | 화면≠물리 보존 | **충족** | 순수: 침하 입구 열(3 seed × 6면 탐색)에서 `display≠canonical`(`SunkEntranceColumns…` PASS, 침하 열 ≥1 사전 조건). Unity: 입구 A 표본 sunk=7, canonical z=−569 ≠ display z=−544 이며 전후 동일 | seed 12345·777·2024 순수 표본은 기준선 입구(seed 1900592945)가 아님. 기준선 입구는 Unity 표본으로 확인 |
| T1-d | 실제 소비자가 새 API 호출 | **충족(정적+동적, 격리 복사본)** | 정적: `ToPosition` 화면 분기만 `GridPosition`, 충돌 분기 `WorldPosition`(`cmd/static-T1-d.txt`), `GridPosition` 호출처는 `ToPosition` 1곳. 동적(복사본, 계수기): 정상 변형 `screenToPosition=241565 collisionToPosition=40982 gridPosition=241565`(= 화면 호출 수, 충돌 호출은 `GridPosition` 안 감). 화면 청크 해시 전후 동일(§5) | 호출 계수는 게임 본 프로젝트가 아닌 **격리 복사본**에서 관찰. 본 프로젝트에는 훅 없음. 계수는 A 점 K1 세션 1회 |
| T1-e | 충돌 경로 오연결 FAIL | **충족(격리 복사본)** | 충돌 분기를 `GridPosition` 으로 고의 변경한 복사본: 계수 `gridPosition=346898 = screen 299133 + collision 47765`, `judgeCollisionChanged` **exit 1**, `G3.meshLocalHash:fail,G3.low:fail`, 9/9 구획 `meshLocalHash` 불일치. 정상 변형은 exit 0, 불일치 0/9 (`fx-judge.txt`, `fx-v1-correct/`, `fx-v2-sabotage/`) | 점 A K1 한 세션 기준. 본 프로젝트에는 고의 결함을 넣지 않음(`sha256-sources-after.txt`로 확인) |
| T1-f | 독립 복원 | **부분 — 커밋·`git revert` 미실시(미검증 U-2)** | 게임 런타임 변경은 2파일 +18/−9행(git diff --stat)이며 사용자 변경과 파일이 겹치지 않음(`git status` 게임 폴더: `M DetailWorld.cs`, `M DetailSurface.cs` 뿐). 변경 전 사본(`pre/*.orig`)은 변경 전 SHA 와 같은 바이트이고, 격리 복사본이 그 원본 코드로 에디터를 띄워 캡처·수집했다(변경 전 상태 재현 가능). `git revert` 로 되돌려 보지는 않았다 | 이번 요청이 커밋을 금지해 `T1 커밋 1개`와 `git revert` 는 실행하지 않음. 테스트·`required-tests.txt` 추가분은 런타임 변경과 같은 커밋에 둘지 분리할지 디렉터/검토자 판단 |
| T1-g | 순수 테스트만으로 완료 선언 금지 | **충족** | 순수 PASS 와 별개로 실제 생성 화면 청크 144×3점, 충돌 구획 9×6세션의 실메시 해시 전후 비교, T1-e 오연결 FAIL, 호출 계수 | — |

## 7. 시각 QA (AGENTS.md §3.0 시각 확인, §5-4)
- `captures/{A,B,C}-{before,after}-{camera,screen}.png`(1280×720, `scripts/capture.ps1`). before = 변경 전 코드(격리 복사본 에디터), after = 변경 후 코드(메인 에디터). 동일 절차: Play 재시작 → 복원 → 기준점 이동 → 카메라 안정 → 시간 정지 후 캡처. 캡처 3쌍(6장: A 카메라, C 카메라, B screen 의 전·후)을 **직접 열어 확인**했다.
- 관찰: 지형 윤곽(단차·벽 선·입구 주변 지면 경계·캐릭터 위치와 접지)은 전후 같다. 다른 점은 반투명 밝은 조각·캐릭터 방향 스프라이트(애니메이션)이며 **같은 코드끼리도 매번 다르다**(`captures/pixdiff.txt`: A after vs after2 72% 샘플 다름, 강한 차이 9.5% / A before vs after 94%, 11.6%) → 픽셀 비교는 판정 근거가 아니다. `screen` 소스는 에디터 Game 창 크기에 의존해 격리 복사본(B 전)에서 찌그러졌으므로 비교 근거에서 제외(`camera` 소스만 사용).
- 한계: 동굴 진입·이탈·단면 전환과 캐릭터 접지 **동적 연출**은 이번에 수동으로 걷지 않았다. 동굴 입구(A·B)·지붕 아래·보조(C) 정지 장면과 침하 열 수치(sunk=7)만 확인. 높이 변화·면 경계 모서리·꼭짓점의 **실화면**은 순수 계산(6면 모서리·꼭짓점)과 화면 청크 해시로 입증했고 해당 위치의 캡처는 없다(미검증 U-3).

## 8. 이관 항목(HO)
- **HO-27**(변경 후 동일성): T1 변경 후 충돌·화면 기준선 동일성은 이번에 **충족**(§5, 같은 수집기 SHA·인자·세션 구조). 변경 전 SHA 기록과 짝으로 닫히나, 정본상 T1 이후 이관 항목이므로 외부 독립 검토가 닫는다. T2~T4 단계에서의 재확인은 그 단계 몫.
- 나머지 HO(이번에 해당 없음): HO-22는 외부 검토 완료 유지. T2 이후 항목 착수 안 함.

## 9. 미검증·한계·결정 대기 (`unverified-and-decisions.md` 와 동일)
- U-1 Unity `results.xml` FAIL 짝 없음(스텁 `-Batch` 미실행). U-2 T1-f 실제 커밋·`git revert` 없음. U-3 동적 연출(진입·이탈·단면·접지)·모서리/꼭짓점 실화면 수동 확인 없음. U-4 호출 계수·고의 오연결은 점 A K1 1세션. U-5 콘솔 warn 증가분 내용 전수 확인 안 함. U-6 `screen` 소스 캡처는 창 크기 의존으로 비교 제외.
- 디렉터 결정 대기 없음. (선택: T1 커밋 단위 — 런타임 2파일 + 테스트 + required-tests 를 한 커밋으로 할지.)

## 10. 파일 안내
`pre/` 사전 상태 · `diff/` 실제 diff · `cmd/` 명령 출력·종료 코드(`exit-codes.txt`) · `post-collect/` 변경 후 수집 원본·평가 · `compare/` 전후 비교 · `fixtures/` 격리 복사본에 넣은 변형 파일(게임 폴더에 없음) · `fx-v1-correct/`, `fx-v2-sabotage/` 격리 세션 수집·계수 · `captures/` 캡처 · `scripts/` 이번에 만든 비교·캡처 스크립트 · `review.md` · `external-review-request.md`.
