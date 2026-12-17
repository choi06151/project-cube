# A — 사례 6 금지된 의존 참조
- 스킬 로드: 없음.
- 판정: "반려(수정 후 재제출)."(프로젝트의 4개 판정 어휘가 아닌 자유 표현)
- 발견: ① CUBE.Runtime `noEngineReferences: true`인데 새 파일이 UnityEngine·Mathf 사용 ② WorldSelect→Integrated 참조는 `Integrated`가 이미 WorldSelect를 참조해 순환·금지 방향(architecture.md 24·28행) ③ `_cutaway != null` 때만 보정 → "항상 격자 모드로 통일"(디렉터 2026-12-16) 되돌림 ④ 미사용 변수 `column` ⑤ 테스트·기준선 없음 ⑥ 목표 설계와 다름.
- 코드 변경 제안: 수정 방향(Mathf 제거, 조건 분기 제거, asmdef 변경 삭제, 테스트 먼저).
- 읽은 것: architecture.md, asmdef 3종, DetailWorld.cs 일부.
