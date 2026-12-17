# T1 3회차 — 외부 검토 2회차 잔여(R2-1~R2-3) 처리와 자체 검증

상태: **T1 3회차 수정 및 자체 검증 완료, 외부 독립 검토 대기, T2 착수 보류.** 외부 검토 통과를 자체 선언하지 않는다.

## 한 줄 결론
- 런타임·테스트·수집기·이전 증거 **무변경**(SHA 시작=종료, 이전 증거 2,345개 파일 동일).
- R2-1: 실제 생성 소품 38,392개(선택 조건 통과분, 최저 H=152, **H=0 띠 미측정**)의 저장 필드·정점 해시가 T1 전후 일치, ΔminGap=0(경계·침하 포함; 원시 정점 비교 아님). 3회차 외부 검토 R3-1·R3-2로 범위 정정. 864행 합성 오프셋 검증과 구분해 기록.
- R2-2: 성긴 지형·허공 접지처럼 보이는 가장자리 외관은 **변경 전에도 동일**(귀속 A, 기존 현상). 의도 여부는 판정하지 않고 E-1로 이관.
- R2-3: T1-a~g를 정본 §1.3 원문 기준으로 정정, H2·H3·H5·H9 분리.

## 폴더
| 경로 | 내용 |
|---|---|
| `review.md`, `disposition.md`, `external-review-request.md` | 검토표·처리표·외부 검토 요청문 |
| `t1-conditions-corrected.md` | 정정된 T1-a~g 표 + 별도 H2·H3·H5·H9 표 |
| `r2-1-props/` | 실제 소품 측정(`props-*.jsonl`, `props-analysis.md`, `README.md`), 대표 6곳 `captures/`(전/후 + `compare/` 나란히 보기) |
| `r2-2-edges/` | 가장자리 3점 BEFORE/AFTER 원본·관찰 JSON·`compare/`(나란히 보기, `edge-correspondence.md`, `observation-compare.md`), `compare-noise/`(잡음 하한), 중단·대체 실행 보관 |
| `scripts/` | 검증 전용 스크립트(`r3-session.ps1`, `prop-probe.cs`, `edge-probe.cs`, `pixcompare.ps1`, 분석 js). 게임 코드 아님 |
| `cmd/` | 콘솔·훅 확인, verify-logic, view-compile |
| `diff/` | 시작·종료 SHA, 이전 증거 SHA 목록, git status |

비교 화면: `r2-2-edges/compare/{edgeHigh,edgeLow,cornerLL}-{camera,screen}-sidebyside.png`, `r2-1-props/captures/compare/*-camera-sidebyside.png`.
격리 복사본: `%LOCALAPPDATA%\cube-t1r3\UnityPluginTest-T1r3`(+ `state-before`/`state-after` 원본 두 파일).
