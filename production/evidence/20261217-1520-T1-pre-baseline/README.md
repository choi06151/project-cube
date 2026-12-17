# T1 전 수집기 준비·변경 전 기준선 (2026-12-17)

상태: **자체 검증 완료, T1 진입 외부 독립 검토 대기. T1 게임 코드 변경 미착수. 커밋·푸시 없음.**

## 1. 사전 상태 (`pre/`)
- HEAD `f1db638bfdc536956ff421202e99bebb823803fe`, 브랜치 `main` (`pre/git-head.txt`, `git-status-full.txt`).
- Unity 6000.3.22f1, 에디터가 이 프로젝트를 열고 있음(`pre/unity-version.txt`). 장면 `Assets/01.Scenes/IntegratedCombatScene.unity`, 시드 1900592945, 슬롯 6, 면 `0,0,-1`.
- 게임 자산·ProjectSettings·Packages 6431개, A2 도구 47개, 기존 증거 5919개, 문서 17개의 SHA-256: `pre/hashes-*.sha256`.
- 작업 전 Unity 콘솔: error 0 / warn 2 / log 1 (`cmd/pre-unity-console-*.txt`). 작업 전 `check-a2.ps1`: `cmd/pre-check-a2.console.txt`.

## 2. 수집 지점과 재현 절차
| 점 | 위치(x, y, 발 z) | 비고 |
|---|---|---|
| A | 732.634644, 1762.51733, 2326 | 동굴 입구 |
| B | 731.5, 1762.5, 2326 | |
| C | 704.5, 1763.5, 2312 | |

재현: Unity 에디터를 이 프로젝트로 열고 `powershell -NoProfile -ExecutionPolicy Bypass -File tools\collectors\run-all.ps1 ...`(`run-baseline.ps1` 를 점마다 호출). 점마다 N1(자연·화면 3회) → K1(강제 충돌 4회+메시 덤프) → K2(강제 4회) → N2(자연·화면 3회). 각 세션은 Play 재시작 → 월드 복원 → 위치 이동 → 안정 대기 후 수집. 강제 충돌 세션은 1회용이다(HO-24). 세부는 `run-*.log`, `raw/meta-*`, `raw/ready-*`.

## 3. 수집기와 변경 기록 (`collectors-as-run/`, SHA: `SHA256SUMS.txt`)
- `collision-collector.cs` `60a92f5357dfde2dec6310988cb2dd698fb8c023dd8d1def5f7b73ed4dc4eaa6` — 공개 `ClearCollision()`·`UpdateCollision(...)` 와 읽기 전용 리플렉션만 사용. 게임 코드에 검증 API 없음.
- `screen-collector.cs` `54906d32a42b03097063eea85072dfb1baa963a9cbc15b5c432c26d9062f5eab` — T0 `10-snapshot.cs` + 인자 블록, `SubMeshRangesHash`, `schema screen-raw/2`, `collector.sha`, `explorer.faceNormal`, 청크별 `localToWorld`(행 우선)·`subMeshRangesHash`.
- 실행기 `run-baseline.ps1`·`run-all.ps1`, 평가기 `eval-baseline.js`, 변환기 `tools/a2/lib/collector-v2.js`.
- 변경 기록: 수집 중 A-K2 세션이 Google Drive 파일 잠금(`run-A-K2.log`)으로 중단됐다(`aborted/A-K2-partial/WHY.md`). `run-baseline.ps1` 의 `Log`/`Save-Json` 에 IOException 재시도만 추가하고 A-K2 를 다시 수집했다(`run-baseline.ps1.pre-log…` = 수정 전 사본). `.cs` 수집기 파일과 SHA 는 불변.
- 원본 54개 JSON 의 `collector.sha` 전부 위 두 SHA 와 일치(`real-baseline.test.js`, 평가 §6.4).

## 4. P0 B1~B8 (A·B·C × 세션 K1·K2, 모두 종료 코드 0)
| 점 | 세션 | B1 접근 | B2 인자 | B3 월드 | B4 Clear 0 | B5 반환 | B6 키·개수 | B7 객체·증거 | B8 3회 결정성 |
|---|---|---|---|---|---|---|---|---|---|
| A | K1 | PASS | PASS | PASS | PASS | PASS | PASS | PASS | PASS |
| A | K2 | PASS | PASS | PASS | PASS | PASS | PASS | PASS | PASS |
| B | K1 | PASS | PASS | PASS | PASS | PASS | PASS | PASS | PASS |
| B | K2 | PASS | PASS | PASS | PASS | PASS | PASS | PASS | PASS |
| C | K1 | PASS | PASS | PASS | PASS | PASS | PASS | PASS | PASS |
| C | K2 | PASS | PASS | PASS | PASS | PASS | PASS | PASS | PASS |
검사별 근거: `eval/eval-report.md` §1. 세션당 기준 실행 1회 + 반복 3회, 점마다 독립 세션 2개를 합치지 않고 각각 판정했다.

## 5. 결정성
점마다: K1 4회 동일, K2 4회 동일, K1↔K2 동일, 자연 상태↔강제 수집 동일(구획 9개, `covered=true`). 화면 6회(N1·N2 각 3회) 청크 144개 전 필드 동일. C#↔JS `meshLocalHash` 교차 검증 9/9 ×3점 일치. (`eval-report.md` §2·§3)

## 6. 실제 기준선 (`baseline/`)
- `collision-{A,B,C}.json`: 구획 9개의 faceId·key·count·hasCollider·vertexCount·indexCount·meshLocalHash·localToWorld·full·low·undergroundArg. low = 2288(A, B) / 2272(C), 게임 상수 `CaveCollisionBucket=16` 의 배수.
- `screen-{A,B,C}.json`(+`.observation.json`): 청크 144개 `localToWorld`·`subMeshRangesHash`. 모든 청크가 같은 루트 변환을 공유한다(U2).
- 각 파일에 원본 `sourceRaw.sha256` 기록. T0 r2 비교(청크·표본) 차이 0.

## 7. 실데이터 반례 (원본은 건드리지 않고 메모리 복사본만 변조)
충돌 CX01~25·PX01~10 ×3점, 화면 SX01~11 ×3점 전부 기대 판정과 일치(`eval-report.md` §5·§6.2, `real-baseline.test.js`). 포함: 단일 필드 변조 1, 수집기 SHA 불일치 2, 증거 누락 2 + 독립 회귀 1 보존, 중복 키·개수 불일치 2, `localToWorld`·`subMeshRangesHash` 변경 1, 청크 소실 1.

## 8. HO-22~27
| HO | 상태 | 근거 |
|---|---|---|
| 22 | 구현 완료, **외부 리뷰 대기**(부분) | §3, `external-review-request.md` |
| 23 | **완료** | §4·§5 |
| 24 | **완료** | N/K 세션 분리, 강제 세션 1회용(§2) |
| 25 | **완료** | `baseline/collision-*.json` |
| 26 | **완료** | `baseline/screen-*.json` |
| 27 | **부분** | 변경 전 SHA 기록·일치 완료. 변경 후 동일성은 T1 이후(U1) |

## 9. §3.4.3 T1 진입 조건
1. 수집기가 변경 전 HEAD 에서 준비되고 해시 기록 — **충족**(§3). 
2. A·B·C P0 합격 — **충족**(§4).
3. 격리 세션의 충돌·화면 기준선 — **충족**(§6, HO-24).
4. T0 원본 15개 `observation/1` 변환·검사 — **충족**(`check-a2.ps1` t0 스위트 통과, `cmd/check-a2.full.console.txt`, 증거 `20261217-152349-A2-run/`).
5. 부족한 것이 있으면 T1 미시작 — 해당 없음(1~4 충족). 외부 독립 검토는 대기.

## 10. 검증 결과 (`cmd/`, 종료 코드는 `cmd/exit-codes.txt`)
| 명령 | 종료 | 결과 |
|---|---|---|
| `tools\check-a2.ps1` | 0 | A2 합산 0, 테스트 519/519(기존 478 + 신규 41), selftest 14/14, arch 5 pass+1 notrun, t0 2/2, hash 1/1, BOM 통과 |
| `check-a2.ps1 -SelfTest fixtures` | 0 | 기대=실제 전부 OK |
| `verify.ps1 -SelfTest judge` | 0 | 픽스처 21/21 |
| `verify.ps1` (정적) | 2 | PASS 항목 외 `unity-mcp`·`unity-tests` NOT_RUN(설계상, -Batch 미지정) |
| `verify.ps1 -Batch` | 0 | **total=1454 passed=1454 failed=0 skipped=0**, 증거 `production/evidence/20261217-152511-project/results.xml` |
| 신규 테스트 `real-baseline.test.js` | 0 | 41/41, 필수 하한 등록(`tools/a2/rules/required-tests.json`) |
Unity PlayMode 관찰: 12개 수집 세션(콘솔 오류 0, `console-*.txt`). 캡처 이미지는 이 작업에 해당 없음(데이터 수집, 화면 렌더 변경 없음). 순수 로직·수집 도구 작업이므로 시각 확인은 "해당 없음".

Unity 콘솔(작업 후, `cmd/post-unity-console-*.txt`): error 4 / warn 34 / log 15. 오류 4건은 전부 내가 잘못 입력한 CLI 명령(`editor stop` 등 "No command named…")이 남긴 파이프라인 오류이며 게임 오류가 아니다. 경고는 `Graytail_HeroXRay`/`Graytail_HeroSprite` 2D SRP Batcher 경고(Play 시작마다 2건, 기존 게임 자산 경고)와 같은 CLI 오타 4건. 이번 작업이 만든 게임 오류 없음.

## 11. 게임·설정·기존 증거 불변 증명 (`post-compare.txt`)
- 게임 자산·ProjectSettings·Packages: 6431개 중 변경 0, 삭제 0. `git status --short Assets ProjectSettings Packages` 0줄.
- 기존 증거 5919개 변경 0, 삭제 0.
- A2 도구 47개 중 변경 1 (`tools/a2/rules/required-tests.json`, 신규 테스트 하한 추가). 신규: `tools/a2/lib/collector-v2.js`, `tools/a2/test/real-baseline.test.js`, `tools/collectors/*`.
- 문서 변경: `docs/harness/a2-checks.md`, `docs/harness/verification.md`, `docs/architecture.md`, `production/architecture-v2-progress.md`, `production/state.md`.
- `-Batch` 와 수집은 모두 원본을 바꾸지 않는다(배치는 `%LOCALAPPDATA%\cube-batch` 복사본).

## 12. 발견·수정한 결함
- 수집기 컴파일 오류(`ReferenceEquals` → `object.ReferenceEquals`): 수집 전 수정.
- Drive 잠금으로 인한 실행기 로그 쓰기 실패: 재시도 추가(§3).
- 게임 결함 의심: 없음.

## 13. 미검증·디렉터 결정·외부 검토 요청
`unverified-and-decisions.md`, `external-review-request.md` 참조. 디렉터 결정 대기 항목 없음.
