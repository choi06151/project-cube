# 스킬 구성·변경 파일·원본 참조 관계

## 신규 파일 (전부 `.agents/skills/cube-terrain-review/` 아래, 총 32개, 목록·SHA-256: `skill-files.txt`·`skill-files.sha256`)
| 파일 | 역할 |
|---|---|
| `SKILL.md` | 진입점. 이름·설명(발동/비발동 경계), 공통 준비, **정본 지도**(주제→문서 절), 현재/목표 구분, 모드 4개 라우팅, 항상 지키는 구분(관측/추론/미검증, 자체≠외부, 단계 밖 금지, 오차 은폐 금지, 통과 범위 재검토 금지, 4개 판정 어휘) |
| `references/diagnosis.md` | 진단 모드. 층 L1~L11 추적표(높이 입력→침하·오프셋→격자 좌표→곡면 투영→물리/표시→메시→로컬·월드→접지→카메라 초점→가시성·조명→청크·단면), 증상→시작 층 분기, 경쟁 가설·구분 실험표, 오진 방지 7항, 보고 형식 |
| `references/review.md` | 검토 모드. 범위 고정, 절차 7단계, 결함 기록 규칙, 4개 판정 어휘와 쓰는 때, 금지 |
| `templates/review.md` | 검토문 양식(범위·정본·변경 파일·증거 표·소스 대조·결함·누락 증거·범위 밖·최종 판정) |
| `references/design-implement.md` | 설계 모드(A: 확인 항목 표 11개)와 구현 모드(B: 시작 전·중·완료 전 점검) |
| `references/lessons.md` | 프로젝트 교훈 15개의 **색인**(교훈·흔한 실수·정본·증거 위치). 요구된 14개 + 과거 단면 분기 |
| `evals/README.md`, `evals/inputs/` 8사례, `evals/expected/` 8사례 | 평가 입력과 기대 결과(분리 보관) |

변경한 기존 파일: `production/state.md`·`production/architecture-v2-progress.md`(상태 반영, 이번 작업이 요구). 그 외 기존 파일 변경 없음(`unchanged-check.txt`). 기존 `.agents/skills/sprite-gen/`: 3570개 파일 해시 전후 동일.

## 원본 참조 관계 (스킬은 값·명령을 복사하지 않고 위치만 가리킨다)
| 스킬이 필요로 하는 것 | 가리키는 정본 |
|---|---|
| 규칙·완료·승인 | `AGENTS.md` §3.0·§4·§5·§6 |
| 실행 명령·종료 코드·PASS 판정·MCP 3층·증거 규칙 | `docs/harness/verification.md` (스킬에는 명령·종료 코드 없음: `.ps1`·`exit` 검색 0건) |
| A2 검사 ID·이관 항목 | `docs/harness/a2-checks.md`, A1 r2 §5.5·§5.6.1 |
| T1 `ToPosition` 분류·T1-a~g | A1 r2 §1.1~1.3 |
| `_collisionMode`·T2 | A1 r2 §2 |
| 단면 3조건, 충돌 수집기 P0/P1, T4 서명, T1 진입 조건 | A1 r2 §3.3.1·§3.4.1·§3.4.2·§3.4.3 |
| 면 식별·복합 키, noFloor 판정, 해시 정의 | A1 r2 §5.1.2·§5.3.2.1·§5.3.2.2·§5.7.2 |
| 단계 정의, H1~H9 | 계획 원본 `outputs/cube-architecture-v2/CUBE-architecture-v2.md` |
| 현재 구조/목표 구조 | `docs/architecture.md`, `docs/architecture-v2-a1.md`(현재), `…-a1-target.md`·A1 r2(목표) |
| 단계 증거 | 진행표(`production/architecture-v2-progress.md` §1)의 증거 칸 |

중복 점검: 스킬 안의 수치·명령·허용 오차·종료 코드는 0건. 스킬이 직접 정의하는 것은 (a) 작업 절차 순서, (b) 층 이름 L1~L11(진단 편의 라벨, 정본 용어 아님), (c) 검토문 양식, (d) 4개 판정 어휘(계획 원본 A3 요구). 포인터 21개(경로·파일) 실존 확인 완료(전수 점검 스크립트 결과: 최초 1건 누락 → 경로 보정 후 0건).
