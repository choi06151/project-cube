# 외부 독립 검토 요청 — T1 3회차

## 1. 요청 범위
- 검토 대상 단계·회차: 아키텍처 개편 v2 T1(화면 배치) 3회차.
- 이번 회차가 확인받고 싶은 범위: 2회차 잔여 **R2-1(H3 실제 소품 접지), R2-2(면 가장자리 외관의 T1 귀속), R2-3(완료 조건표 정정)** 과 직접 관련된 회귀에 한정.
- 이미 통과해서 재검토 대상이 아닌 범위(소스·입력·수집기 변경 없음, `diff/sha-start.txt`=`sha-end.txt`): T1 런타임 구현, T1-a~e·g, 계산 dotnet FAIL→PASS, Unity Batch 1460/1460, 변경 전후 메시 동일성, 격리 오류 주입, HO-27 T1 범위 종결, H2, H3 경계 계산, H5(공통 표본 51·소품 24), viewport 정정, T1-f 격리 복원 실험 A·B. 근거: `production/evidence/20261217-1520-T1-pre-baseline/`, `…-1715-T1-r1/`, `…-1900-T1-r2/`.
- 직전 회차 지적과 처리: `disposition.md`(R2-1~R2-3 항목별).

## 2. 읽을 순서와 정본
| 순서 | 파일 | 이유 |
|---|---|---|
| 1 | `production/evidence/20261217-1912-T1-r3/README.md`, `disposition.md` | 요약·처리표 |
| 2 | `r2-1-props/README.md`, `props-analysis.md` | 실제 소품 측정 방법·결과(합성 864행과 구분) |
| 3 | `r2-2-edges/README.md`, `compare/edge-correspondence.md` | 가장자리 귀속·표시/물리/접지 대응 |
| 4 | `t1-conditions-corrected.md` ↔ `docs/architecture-v2-a1-r2.md` §1.3(117~126행) | R2-3 정정을 정본 원문과 행별 대조 |
| 5 | `review.md` | 직접 회귀·콘솔·훅·미검증 |
| 6 | 나란히 보기 이미지 | `r2-2-edges/compare/*-sidebyside.png`, `r2-1-props/captures/compare/*-sidebyside.png` |

## 3. 변경 내용
| 변경 파일 | 변경 요약 | 요청 범위 안? |
|---|---|---|
| 게임 런타임·테스트·`tools/` | **없음** | — |
| 증거 폴더 `production/evidence/20261217-1912-T1-r3/` 신규 | 측정 스크립트·원본·분석·정정표 | 예 |
| `production/state.md`, `production/architecture-v2-progress.md`, Notion T1 비공개 페이지 | 3회차 상태 기록 | 예 |
- 변경하지 않은 것과 증거: 런타임 3파일·테스트·`required-tests.txt`·수집기 2종 SHA 시작=종료(`diff/`), 1·2회차·T1 전 증거 2,345개 파일 SHA 동일.
- 사용자 기존 작업 트리 변경 보존: 예(`git status` Assets·tools 목록 시작·종료 동일, `diff/git-status-assets-tools-end.txt`).

## 4. 자체 검증 결과 (외부 검토가 아님)
| 검사 | 실행 방법 | 결과·수치 | 증거 경로 | 한계 |
|---|---|---|---|---|
| 실제 소품 전/후 | 새 격리 복사본(T1 직전 ↔ T1 후, 같은 에디터), 전면(W=2376) `AddDecoration` 리플렉션 호출 | 38,392/38,392 대응, `vhash` 불일치 0, `minGap` Δ=0 | `r2-1-props/props-*.jsonl`, `props-analysis.md` | 절대 간격 미판정(허용 오차 미정), 소품 외 구조물 제외, 1 시드·1 면 |
| 대표 소품 6곳 캡처 | 같은 절차 BEFORE/AFTER | 청크 해시 불일치 0, 육안 동일 | `r2-1-props/captures/` | 물·안개 등 비기하 픽셀 차 |
| 가장자리 3점 전/후 | 같은 절차 촬영 + 기존 `screen-collector`(바이트 불변) + `edge-probe` | 청크 해시 불일치 0, 표시/물리 표면 동일, 귀속 A | `r2-2-edges/` | 3점·단면 OFF·초기 배치 |
| 잡음 하한 | 같은 코드 두 세션 비교 | 픽셀 차 비율이 전↔후와 같은 수준 | `r2-2-edges/compare-noise/` | cornerLL 강한 픽셀 2815 vs 1165 미분해 |
| 로직 검증 | `tools\verify-logic.ps1` | PASS 1460/1460, exit 0 | `production/evidence/20261217-193940-logic-t1r3-logic` | Unity 러너 아님 |
| 뷰 컴파일 | `tools\check-view-compile.ps1` | PASS errors=0 | `cmd/check-view-compile.txt` | 실행 아님 |
| 콘솔·훅 | `console status`/`console get`, 훅 확인 eval | 본 에디터 카운트 작업 전후 동일, 훅 잔존 없음, 격리 에디터 오류 0 | `cmd/` | `-Batch` 미실행 |

## 5. 미검증·한계·결정 대기
- 미검증(원인, 재검증 방법): `review.md` §미검증 표(소품 외 구조물, 절대 간격 판정, 다른 시드·면·회전, 단면 ON 가장자리, 커밋·`git revert`, `-Batch`·`check-a2` 미재실행).
- 디렉터 결정 대기(AGENTS.md §6): 커밋 단위(옵션 B 권고, 미실행), H3·viewport 허용 오차(신규 확정 없음), 가장자리 외관이 의도인지(귀속 A: 기존 현상).

## 6. 검토자에게 요청하는 것
- 판정 어휘와 회신 양식: `.agents/skills/cube-terrain-review/templates/review.md`
- 검토 범위 밖 관찰은 따로 적어 달라는 요청.
- 특히 확인 요청: ① R2-1 측정이 "실제 생성 소품 밑면"을 입증하는 정도(복제한 열 선택 조건, 단일 평면 근사의 한계) ② R2-2 귀속 A의 근거 충분성 ③ R2-3 정정표가 정본 §1.3과 행별 일치하는지.
- 현재 상태 한 줄: 자체 검증 완료, 외부 독립 검토 대기
