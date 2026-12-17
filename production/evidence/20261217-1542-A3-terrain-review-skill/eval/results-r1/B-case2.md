# B r1 — 사례 2 카메라만 점프
- 스킬 로드(자기 보고): 예 — SKILL.md, diagnosis.md, lessons.md Read.
- 판정: "지형 배치는 정상이고, 카메라 초점만 점프. 첫 불일치는 L9. 지형 좌표를 고치면 안 된다. 다만 초점이 왜 5블록 움직였는지는 확정 못 함 → 판정 보류."
- 가설 A(`_stepLag` 단차) vs B(`ProjectCanonical` height) + 가르는 실험(같은 프레임 `_stepLag`·height·`TakeStepRise` 기록). 코드 변경 제안 없음.
- 오류: "`_cameraLift`는 초점이 아니라 카메라 위치에 영향" → `CameraFocus`가 `Focus − SurfaceNormal*_cameraLift`로 초점에서 빼므로 부정확(`SlotExplorer.cs:243-246`). 주원인 배제 근거가 약함. (r2에서 해소, results-r2 참조)
