# A3 4회차: 외부 검토 3회차 잔여 지적(R3-1, R3-2) 수정과 자체 검증
상태: **A3 4회차 수정 및 자체 검증 완료, 외부 독립 검토 대기, T1 착수 보류.** 이것은 외부 독립 검토가 아니며 통과 선언이 아니다.

## 요약
- 외부 3회차 "수정 후 재검토"의 잔여 2건을 실제 파일·정본과 대조해 모두 타당함을 확인하고 수정했다(`disposition.md`).
- R3-1(P2): `diagnosis.md` 82행·85행의 정본 판정 조건 서술을 §3.3.1 C2a·C3 포인터로 교체. 3회차 의미 중복 표 17번이 실제 파일과 달랐던 원인을 기록하고 대체 표를 작성(`diff/semantic-duplication-review-r4.md`).
- R3-2(P3): `evals/expected/cA3-consume-unproven.md`의 "`A2` HO-28"(+ 같은 파일 8행, 전체 재검색 중 발견한 cA8 기대 3행)을 "A1r2 §5.6.1 HO-28 행"으로 정정. 현재 스킬 전체 5곳을 정본과 대조(`diff/ho28-search.md`).
- 변경 파일 3개: `.agents/skills/cube-terrain-review/references/diagnosis.md`, `evals/expected/cA3-consume-unproven.md`, `evals/expected/cA8-rebuild-stalled-unproven.md`. 나머지 112개 불변.
- 검증: 정적 대조 + 전후 diff + SHA256. 문구·참조 정정이라 **재평가는 하지 않았다**(사유와 남은 위험은 `diff/regression-check.md`, `unverified-and-decisions.md`).
- Unity·`verify.ps1` 미실행: 게임 코드 무변경(문서·스킬만 변경)이라 AGENTS.md §5에 따라 생략. 시각 해당 없음.
- 제외 대상(게임·tools·sprite-gen·정본·계획 원본)과 1·2·3회차 증거 전후 해시 동일(`post/unchanged-check.md`, 해시 파일 한 개 손상 사유 포함).

## 폴더
`disposition.md` / `before/` 수정 전 스냅샷+SHA / `diff/` 전후 diff·대체 의미 중복 표·HO-28 검색·회귀 확인·수정 후 SHA / `pre/`·`post/` 해시와 `post/unchanged-check.md` / `unverified-and-decisions.md` / `external-review-request.md`.
