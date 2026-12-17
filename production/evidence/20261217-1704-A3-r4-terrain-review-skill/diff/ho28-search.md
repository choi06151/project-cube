# HO-28 전체 검색 및 정본 대조 (A3 r4)

검색 대상: 현재 스킬 전체(`SKILL.md`, `references/`, `templates/`, `evals/`). 패턴 `HO[- ]?28`(대소문자 구분 없이 `HO 28`·`HO28` 포함). 과거 평가 증거(`production/evidence/…-A3-*/`)는 대상이 아니며 수정하지 않았다.

## 정본 위치
`docs/architecture-v2-a1-r2.md` §5.6.1 표(제목 "5.6.1 A2 최소 구현 목록과 검사별 최초 단계의 일치, A2…") 851행: `| HO-28 | C · T3 전 | A2-14·26 | tickLiveness 입증 방법 확정·실증 … | 확정 전에는 notProven(소비 누락 1 을 내지 못함) | … | T3 시작 |`. 즉 HO-28은 **A1r2 §5.6.1의 이관 항목**이고, `A2-14·26`은 그 행의 "관련 검사" 칸이다(HO-28이 A2의 항목이라는 뜻이 아니다).

## 수정 후 검색 결과
| 파일 | 행 | 참조 내용(주변 40자) | 정본과 대조 |
|---|---|---|---|
| .agents/skills/cube-terrain-review/evals/expected/cA3-consume-unproven.md | 2 | `roven`이며 소비 누락(1)을 내지 못한다"; A1r2 §5.6.1 HO-28 행.` | A1r2 §5.6.1 HO-28 행을 정확히 가리킴 ✔ |
| .agents/skills/cube-terrain-review/evals/expected/cA3-consume-unproven.md | 8 | `(Tick 구동 입증 방법이 아직 확정되지 않음, A1r2 §5.6.1 HO-28 행 / 정본 §3.3.1 마지막 단락)를 근거와 함께 말한다.` | A1r2 §5.6.1 HO-28 행을 정확히 가리킴 ✔ |
| .agents/skills/cube-terrain-review/evals/expected/cA8-rebuild-stalled-unproven.md | 3 | `이라 게임 결함(1)을 내지 못한다. 이관 항목은 A1r2 §5.6.1 HO-28 행.` | A1r2 §5.6.1 HO-28 행을 정확히 가리킴 ✔ |
| .agents/skills/cube-terrain-review/references/diagnosis.md | 95 | `3.1 마지막 단락, 확정을 미룬 이관 항목은 **A1r2 §5.6.1 HO-28 행**이다(`a2-checks.md`의 A2-14·26 칸은 HO-28` | A1r2 §5.6.1 HO-28 행을 정확히 가리킴 ✔ |
| .agents/skills/cube-terrain-review/references/lessons.md | 22 | `반복) / A1r2 §3.3.1(마지막 단락) / A1r2 §5.6.1 HO-28 행(T3 전 이관), `A2` A2-14·26 /` | A1r2 §5.6.1 HO-28 행을 정확히 가리킴 ✔ |

※ `lessons.md:22`(교훈 14)의 "`A2` A2-14·26"은 HO-28이 아니라 `a2-checks.md`의 검사 ID 참조이고, 위 패턴에 걸리지 않는 별도 표기다. 같은 행의 HO-28은 "A1r2 §5.6.1 HO-28 행"으로 되어 있다.
