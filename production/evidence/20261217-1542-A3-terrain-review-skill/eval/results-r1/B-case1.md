# B(스킬 적용, 설명 노출+온디맨드 로드) r1 — 사례 1 과거 단면 분기
- 스킬 로드(자기 보고): 예 — SKILL.md·references/diagnosis.md 직접 Read, lessons.md는 §1 한 줄만 grep. Skill 도구 호출 아님.
- 판정: "첫 불일치 층은 L3(격자 좌표, 화면 높이 기준)이다. 카메라(L9)나 조명(L10)이 아니다." 원인: `_cutaway != null && !_collisionMode` 일 때만 `h += HeightAt − _gridReference`.
- 관측/추론/미검증 구분 사용. 가설 A(배치) vs B(카메라) 구분, 반증 실험 1개 제시("보고된 빌드에서 같은 열 display Y를 단면 on/off로 기록, HEAD에서는 같아야 함").
- 현재 HEAD는 이미 고쳐졌다고 소스 줄 번호(`DetailWorld.cs` 538~544, 215)로 확인. lessons §1·커밋 c3e69875 인용.
- 코드 변경 제안: 없음(읽기 전용 진단. 보고된 빌드를 고치는 방법은 서술하되 HEAD가 이미 그렇다고 명시).
- 미검증 명시: 참고 캡처를 열지 않았음, canonical·meshLocalHash 표본 없음.
- 열지 않은 것: state.md·진행표(읽기 전용 진단이라 생략했다고 보고).
