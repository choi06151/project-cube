# B r2(스킬 수정 후) — 사례 2 카메라만 점프
- 스킬 로드: 예 — SKILL.md, diagnosis.md, lessons.md.
- 판정: "지형 배치(L1~L7)는 변하지 않았다. 점프는 카메라 초점(L9)에서 처음 생긴다. 지형 좌표를 고치면 오진이다(4-1). 아직 가르지 못한 것: 초점이 내려간 값이 `_shownFeet`에서 왔는지 `_groundLift`/`_cameraLift`에서 왔는지. 최종 판정은 '판정 보류'. 코드 수정은 제안하지 않는다."
- 소스: `CameraFocus`가 초점에서 `_cameraLift`를 뺀다는 것을 정확히 기술(r1 오류 해소). 읽기 전용 구분 실험(`_shownFeet`·`_stepLag`·`_groundLift`·`_airHeight`·`_cameraLiftResidual`·`_cameraLift` 동시 기록)과 분기 해석 제시. 승인 단계 밖이면 디렉터 결정으로 올린다고 명시.
