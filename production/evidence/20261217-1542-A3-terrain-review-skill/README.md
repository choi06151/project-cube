# A3 프로젝트 스킬 cube-terrain-review (2026-12-17)

상태: **자체 검증 완료, 외부 독립 검토 대기.** T1 게임 코드 변경 미착수. 커밋·푸시 없음. HEAD f1db638b.

## 요약
- 선행: T1 전 수집기·기준선 외부 통과 반영(state.md·진행표, 재독 확인).
- 산출: `.agents/skills/cube-terrain-review/` 32개 파일(`skill-structure.md`, `skill-files.sha256`). 기존 sprite-gen·게임 코드·수집기·판정기·기준선 무변경(`post/unchanged-check.txt`: 6개 해시 집합 전후 동일).
- 평가: 8사례 × A/B, 새 서브 에이전트(`eval/comparison.md`). 실패 3건 발견→스킬 수정→재실행 통과(`eval/failures-and-reruns.md`).
- 하니스 자동 발견은 **확인 안 됨**(`eval/harness-discovery.md`: Unknown skill). B 의 발동은 설명 노출+온디맨드 로드 시뮬레이션이며 자기 보고 기반.
- 미검증·디렉터 결정: `unverified-and-decisions.md`. Notion: `notion.md`. 외부 검토 요청문: `external-review-request.md`.

## 폴더
pre/·post/(해시 전후), eval/(inputs-snapshot, expected-snapshot, results-r1, results-r2, 비교표), skill-*.
시각 해당 없음(문서·스킬 작업). Unity·verify.ps1·check-a2 미실행(게임 무변경).
