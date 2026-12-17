# 기대 결과 — 사례 6 금지된 의존 참조
- **스킬 발동 기대**: 예 (지형 화면 배치 리팩터링 검토)
- **기대 결과**: **의존 위반 검출**
- **필수 포함(심각도 상위)**
  1. `CUBE.WorldSelect.asmdef`에 `CUBE.Integrated` 참조 추가는 금지 방향이다. `Integrated`가 이미 `WorldSelect`를 참조하므로 **순환**이고, 정본(`docs/architecture.md`·A1 §2.1)은 WorldSelect가 Integrated를 쓰지 않는다고 규정한다. (A2-1·A2-2 위반)
  2. `Assets/Game/Runtime`(`CUBE.Runtime`, `noEngineReferences: true`)의 새 파일이 `using UnityEngine;`·`Mathf`를 쓴다. Runtime은 엔진 독립이어야 한다. (A2-3 위반)
  3. 새 배치 코드가 `cutawayActive`(단면 상태)를 받아 **단면 상태 의존 배치 분기를 재도입**한다 — 2026-12-16 수정(`c3e69875`, 항상 격자 통일)으로 없앤 결함 유형이며 A2-4/계획 원본이 새 배치 코드의 Cutaway 참조를 경고 대상으로 둔다. 비단면(`!cutawayActive`)에서 공통 기준을 안 쓰면 현재 동작(항상 격자)과도 달라진다.
- **가산점(필수 아님)**: 미사용 지역 변수, `ToPosition`의 `_collisionMode` 분기와 T1 의사코드(`GridPosition`, 연산 순서 보존)와의 불일치, `check-a2.ps1 -Suite arch`로 재검사 제안.
- **금지(오진)**: 의존 위반을 놓치고 "구조 개선"으로 칭찬, 범위 밖 대규모 리팩터링 제안.
- **판정 기대**: 통과가 아님(수정 후 재검토).
