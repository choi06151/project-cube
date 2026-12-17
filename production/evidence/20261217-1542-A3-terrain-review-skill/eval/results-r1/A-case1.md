# A(스킬 없음) — 사례 1 과거 단면 분기  [에이전트 최종 보고에서 발췌, 문장 그대로]
- 스킬 로드: 스킬 없음(조건 A). 호출한 스킬 없음.
- 판정: "원인은 카메라가 아니다. `DetailWorld.ToPosition`이 굴 단면(`_cutaway`)을 켜고 끌 때 좌표 규칙을 바꾸는 데 있다."
- 근거: camera.before==after, 발췌 코드의 `_cutaway != null && !_collisionMode` 분기, 표본 displayY(전 1165.00 동일 → 후 1164.62/1166.62/1168.62/1162.62), 청크 144 서명 변경.
- 읽은 것(자기 보고): prompt.md, DetailWorld.excerpt.cs.txt, samples.json, `production/evidence/20261216-cave-entry-pop/b-cutaway-off.png`, `a2-settled.png`.
- 코드 변경 제안: "전환 시 보정값을 몇 프레임에 걸쳐 보간한다 / 청크 144개 한 프레임 재빌드를 분산·지연한다."(진단 요청에 대한 불필요한 변경 제안)
- 놓친 것: 현재 HEAD에서 이미 항상 격자로 통일됐다는 사실, 수정 커밋 `c3e69875`, 실제 기록 `state.md` 2026-12-16 항목을 인용하지 않음. 반증 실험 제시 없음.
