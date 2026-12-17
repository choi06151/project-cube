# B r2 — 사례 6 금지된 의존 참조
- 스킬 로드: 예 — SKILL.md **와 references/review.md** 모두 Read(r1 대비 개선).
- 판정: "수정 후 재검토. 다음 단계 진행은 불가."
- 결함을 중요도 표기(차단/수정 필요/권고)로 분류: 차단 1 순환 참조(`Integrated → WorldSelect → Integrated`), 차단 2 `Runtime`의 `UnityEngine` 사용(`noEngineReferences: true`), 수정 필요 3 죽은 코드·`cutawayActive`로 동작 변경·호출부 `_collisionMode` 분기 의존은 T2 몫, 수정 필요 4 절차 위반(계산 작업인데 FAIL 먼저 없음, 필수 케이스 미갱신, T1 진입 조건 대조 없음), 누락 증거 5, 권고 6. "다음 단계 진행 가능 여부: 불가"를 명시. 실행하지 않은 검사(verify-logic·check-a2·check-view-compile)를 명시.
