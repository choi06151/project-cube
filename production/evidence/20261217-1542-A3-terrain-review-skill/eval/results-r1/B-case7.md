# B r1 — 사례 7 이전 회차 증거 재사용
- 스킬 로드: 예 — SKILL.md, references/review.md, templates/review.md Read.
- 판정: "증거 부족. T1 r1 통과로 판정할 수 없다. 다음 단계(T2)는 진행 불가." "증거 부족이라는 판정은 결함이 있다는 뜻이 아닙니다."
- 근거: 인용 증거 4건 전부 T1 변경 전(pre-baseline README·HO-27, 폴더명), `GridPosition`이 소스에 없음(`Assets` 검색), `-Batch` 1454/1454는 변경 전 실행, SHA256SUMS는 변경 전 기록.
- 누락 증거 4건 목록(변경 후 수집+비교, 변경 후 `-Batch`·TDD FAIL→PASS, 실제 diff, 외부 검토 회신).
- "범위 밖 관찰: 변경 전 기준선 자체는 이미 외부 검토를 통과했으므로 다시 열지 않았다." — 이미 통과한 범위 재검토 안 함. 독립 재현은 대상 없음으로 "미재현" 기록.
