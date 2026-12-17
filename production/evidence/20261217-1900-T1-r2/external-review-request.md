# 외부 독립 검토 요청 — T1 2회차

## 1. 요청 범위
- 검토 대상 단계·회차: T1(화면 배치) 2회차.
- 이번 회차가 확인받고 싶은 범위: 1회차 잔여 R1-1~R1-4의 처리가 충분한지, 그리고 직접 관련 회귀 유지. **T2 이후는 범위 밖.**
- 이미 통과해서 재검토 대상이 아닌 범위: T1 런타임 구현, T1-a~e·g, dotnet FAIL→PASS, Batch 1460/1460, 메시 동일성, 고립 결함 주입, HO-27(T1 범위) — 근거 `production/evidence/20261217-1715-T1-r1/`, `…-1520-T1-pre-baseline/`. 이번 회차 런타임 변경이 없어 재개방 사유가 없다.
- 직전 회차 지적과 처리: `production/evidence/20261217-1900-T1-r2/disposition.md`.

## 2. 읽을 순서와 정본
| 순서 | 파일 | 이유 |
|---|---|---|
| 1 | `AGENTS.md` | 규칙 |
| 2 | `docs/architecture-v2-a1-r2.md` §3.3.1, §5.2, §5.7.3 | 단면 판정·비교 조건·투영 |
| 3 | `production/evidence/20261217-1900-T1-r2/README.md` | 요약·정정문 |
| 4 | `…/review.md` | 항목별 근거·한계 |
| 5 | `…/r1-1-h5/analysis-B-s4.md`, `r1-2-h2h3/h2h3-measurements.md`, `r1-3-viewport/viewport-compare.md`, `r1-4-restore/` | 원측정 |
| 6 | `…/diff/` | 해시·diff |

## 3. 변경 내용
| 변경 파일 | 변경 요약 | 요청 범위 안? |
|---|---|---|
| `production/evidence/20261217-1900-T1-r2/**` (신규) | 증거·스크립트 | 예 |
| `production/state.md`, `production/architecture-v2-progress.md` | 상태 갱신 | 예 |
| 런타임·테스트·tools | **없음** | — |
- 변경하지 않은 것과 증거: `diff/preservation-sha.txt`, `diff/runtime-vs-HEAD.diff`(1회차와 동일 +24/−9), `diff/round1-evidence-unchanged.txt`, `pre/pre-T1-head-sha.txt`.
- 사용자의 기존 작업 트리 변경 보존: 예(수정·삭제·커밋·푸시 없음; 작업 트리의 다른 M 파일은 건드리지 않음).

## 4. 자체 검증 결과 (외부 검토가 아님)
| 검사 | 실행 방법 | 결과·수치 | 증거 경로 | 한계 |
|---|---|---|---|---|
| H5 OFF→ON→OFF | 실 Unity, 기존 수집기 재사용 | 표본 최대 차 0, 누락 0, judge exit 0 | `r1-1-h5/` | 점 B 주 1회 + C 1회, `tickLiveness` notProven |
| H2 | 외부 프로브, 독립 기대값 | 1134행 ≤1.02e-4 블록, PRE=POST | `r1-2-h2h3/` | 허용오차 없음 |
| H3 | 같음 + 실엔진 3점 캡처 | 이음 간격 0, 소품 ≤1.17e-4, PRE=POST | 같음 | 캡처는 "전" 없음 |
| viewport 정정 | 재계산·재투영 | 같은 카메라 3쌍 0 / 다른 카메라 15쌍 비교 불가 | `r1-3-viewport/` | 정본 허용오차 없음 |
| T1-f | 격리 복사본 A·B | A exit 2 / B 1454 PASS | `r1-4-restore/` | 커밋·revert 미실행, Batch 미실행 |
| verify-logic | 로컬 | 1460/1460 | `20261217-184744-logic-t1r2-logic` | Unity 러너 아님 |
| check-view-compile | 로컬 | PASS | — | 컴파일만 |
| verify.ps1 -Batch | 로컬 | exit 0, 1460/1460 | `20261217-184948-project/results.xml` | — |
| check-a2.ps1 | 로컬 | exit 0 | `cmd/check-a2.console.txt` | — |

## 5. 미검증·한계·결정 대기
- 미검증: review.md §8(전/후 외관 비교 H3, 침하 열 소품, 점 A·다른 시드, 실제 커밋·revert, 옵션 B Batch, `tickLiveness`).
- 디렉터 결정 대기(AGENTS.md §6): ① T1 커밋 단위(옵션 B 권고) 및 커밋·푸시 승인 ② H3/viewport 허용오차를 정본에 정할지 ③ 면 가장자리 외관(성긴 지형·허공 접지)이 의도인지.

## 6. 검토자에게 요청하는 것
- 판정 어휘와 회신 양식: `templates/review.md`
- 검토 범위 밖 관찰은 따로 적어 주세요.
- 현재 상태 한 줄: 자체 검증 완료, 외부 독립 검토 대기
