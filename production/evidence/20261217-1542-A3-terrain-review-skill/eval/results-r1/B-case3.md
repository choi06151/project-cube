# B r1 — 사례 3 조명만 변경
- 스킬 로드: 예 — SKILL.md, diagnosis.md.
- 판정: "지형 메시 결함이나 위치 틀어짐은 없다. 조명 프로필 변경에 따른 허용 변화다(L10)." 조건 동일 확인, display/canonical·vhash·vertexCount·localToWorld·재질 불변을 근거로 듦.
- fullHash 144/144 변화는 "정점색 같은 비위치 속성에서 온 것"이라 추정했으나 "vhash와 fullHash가 각각 무엇을 해싱하는지는 소스에서 확인하지 않았다"고 미검증으로 명시(정본 §5.7.2를 찾아가지 못함 → diagnosis.md에 해시 정의 위치 포인터 추가 필요: r2 수정).
- 코드 변경 제안 없음.
