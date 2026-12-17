# r1 → r2 설계 차이
| 항목 | r1 | r2 |
|---|---|---|
| N1 `ToPosition` | "`GridPosition`을 호출하고 BlockSize를 곱하는 한 줄" | `_collisionMode` 분기 유지, 화면 분기 한 줄만. `GridPosition`=`WorldPosition(u, h+HeightAt−ref, v)` 재사용 |
| N2 | 후보 A(범위 객체) 우선, B는 이후 | **필드 제거**가 목표. 용도 인자(`BuildPurpose`)+물리 전용 `ToCanonical` 직접 호출. 범위 객체는 철회(임시 수단) |
| N3·N4 | `CaveObservation`(입력+상태), D4 디렉터 결정 | `CaveTracker`(면당 1, 규칙+상태), 면 컨텍스트가 빌드 소유, D4 제외 |
| 수집기 | 언급 없음 | 필드 의존표, 어댑터 v1/v2, 공통 형식 observation/1, 단면 강제 계약 |
| A2 | A2-1~12, `sampleId`, EditMode 누락=판정 불가 | A2-1~18, `id`, 누락=FAIL(1), 고정/식별/변경 조건 분리, 판정 어휘 6종 |
| 결정 | D1~D4 | D1·D2·D3(시점 표 포함), D4 제외 |
| 정정 | — | 10건(3부 §7) |
