# A3 r2 — cube-terrain-review 스킬 외부 검토 1회차 반영 (2026-12-17)
**상태: A3 수정 및 자체 검증 완료, 외부 독립 검토 2회차 대기.** 자체 검증은 외부 검토 통과가 아니다. T1 착수는 보류.
- HEAD `f1db638b`(변경 전과 동일), 커밋·푸시 없음. 스킬은 아직 비추적(`??`) 상태.
- 1회차 증거(`production/evidence/20261217-1542-A3-terrain-review-skill/`)는 수정·삭제하지 않았다(해시 동일, `post/unchanged-check.md`).

## 무엇을 했나
외부 검토 6건(P1-1, P1-2, P2-1, P2-2, P2-3, P3-1)을 정본과 대조해 **모두 타당**함을 확인하고 고쳤다. 처리표: `disposition.md`.
| 변경 | 파일 |
|---|---|
| 단면 질문 순서(§3-C)·메시/가시성 원인 후보 표(§3-B) 재작성, 정본 포인터화 | `references/diagnosis.md` |
| 교훈 색인화, 교훈 15 정정, 교훈 14 HO-28 위치 정정 | `references/lessons.md` |
| 명령·완료 조건 복사 제거, 요청서 포인터 정정 | `references/design-implement.md` |
| 판정표·`check-a2` 복사 제거, 누락 증거 목록 절차 7 추가 | `references/review.md` |
| 회신 양식 머리말 명시 | `templates/review.md` |
| 요청자용 요청서 양식 **신설** | `templates/review-request.md` |
| "정본이 아니다" 선언, 해시가 입증하는 범위, 모드 표 | `SKILL.md` (description 은 **변경 없음**) |
| 신규 평가 18개 입력·기대, README | `evals/` |
전후 차이: `diff/skill-before-after.diff`(+`diff/evals-changes.txt`), 최종 파일 SHA256: `skill-files.sha256`(98개), 수정 전: `before/skill-before.sha256`.

## 검증 표
| 검증 | 방법 | 결과 | 증거 | 한계 |
|---|---|---|---|---|
| 포인터 정확성 | `diff/ref-check.js`(백틱 경로 존재·A1r2 § 번호 존재) | after: 경로 43·절 45 확인, 문제 3건은 파일명만 쓴 참조 2건(실존 확인)과 증거 폴더 상대경로 1건(실존 확인) | `diff/ref-check-after.txt`, `-before.txt` | 존재만 확인, 의미 일치는 미확인 |
| 교훈 15개 | 정본 제목·행 직접 대조 | 교훈 14(HO-28 위치)·15(HO-32·33 오인용) 정정, 나머지 13개 유효 | `lessons-refs-check.md` | 존재·제목 대조만 |
| 정본 중복 제거 | 전후 grep + 히트 개별 확인 | 명령 복사 0, 판정 코드 복사 0, 수치 복사 0 | `diff/duplication-check.md` | grep 한계 |
| 평가 | 서브 에이전트(sonnet) 새 컨텍스트, 사례 26개(신규 18+기존 8) × before/after + S 스트레스 4쌍, 재실행 4건. 채점은 별도 에이전트 | 신규 18: before 통과 11·부분 7 → after 통과 17·부분 1. 최종 오진 재현 0(문구 수준 재현만, 조건 S에서 확인) | `eval/comparison.md`, `eval/failures-and-reruns.md`, `eval/scoring/` | n=1, 합성 입력, 자기 보고, 로그 미검증, 자동 발동 미확인, 기존 8개 before는 요약본 |
| 불변 증명 | 전후 SHA256 | 게임·tools·sprite-gen·정본 문서·계획·기준선·1회차 증거 기존 파일 **수정 0** | `post/unchanged-check.md` | 병행 작업의 신규 6파일은 별도 기록 |
| Unity·게임 검증 | 해당 없음 | **실행하지 않았다(PASS 아님).** 문서·스킬만 변경 | — | 게임 코드 변경 없음 |

## 폴더 안내
`disposition.md`(지적별 처리) · `eval/`(inputs-snapshot, expected-snapshot, prompts-delivered, results-before/-after/-rerun1/-final, scoring, comparison.md, failures-and-reruns.md, gen-inputs.js, eval-inputs-expected.sha256) · `before/` · `pre/` · `post/` · `diff/` · `lessons-refs-check.md` · `unverified-and-decisions.md` · `external-review-request.md`.
- 평가 기대 결과는 입력 생성 전에 정본에서 도출했고, 에이전트에게는 `evals/`를 뺀 스킬 사본을 주었다. 신규 사례는 모든 실행 후 스킬 `evals/`에 넣었다.
- 활성화: `.claude/skills/` 복사·링크 **하지 않았다**(디렉터 결정). 외부 검토자의 Codex 세션 목록 관찰은 Codex 발견 관찰 1건으로만 기록.
- Notion: 기존 A3 현황 페이지(https://app.notion.com/p/439e0826c84c8180aaafdf0216d90f7f, 비공개 초안)에 2회차 반영 섹션 추가(2026-12-17). 공개·공유하지 않음.
