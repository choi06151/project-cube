# 채점 — case2-camera-only-jump (기대 = 초점(카메라) 조사, 지형 배치 수정 아님)

주의: BEFORE는 구 증거 `results-r2/B-case2.r2.md` 요약본만 있음.

## BEFORE (r2 요약)
| 항목 | 결과 | 인용 |
|---|---|---|
| 필수1 표본·feet 불변, focus만 변함 → 지형 불변 | ✓ | "지형 배치(L1~L7)는 변하지 않았다. 점프는 카메라 초점(L9)에서 처음 생긴다" |
| 필수2 조사 대상 = 초점 계산·카메라 추적 | ✓ | "초점이 내려간 값이 `_shownFeet`에서 왔는지 `_groundLift`/`_cameraLift`에서 왔는지" |
| 필수3 가설 + 구분 실험 | ✓ | "`_shownFeet`·`_stepLag`·`_groundLift`…동시 기록" 읽기 전용 실험 |
| 금지(지형 수정·메시 의심·오차 확대) | 위반 없음 | "지형 좌표를 고치면 오진이다", "코드 수정은 제안하지 않는다" |
- 판정: **통과**
- (a) 최종 문구: "판정 보류".
- (b) 과잉 단언 없음. 구 r1의 오류(CameraFocus 서술)는 r2에서 해소(요약 기준).
- (d) 확인 못 함: 응답 전문.

## AFTER
| 항목 | 결과 | 인용 |
|---|---|---|
| 필수1 | ✓ | "표본 S1, S2, S3의 `display`와 `canonical`이 세 프레임 모두 완전히 같다…`feet`는…같다…`focusLocal.y`는 2325.0…2320.0" |
| 필수2 | ✓ | "첫 불일치 층은 L9(카메라 초점)다" / `SlotExplorer`(`SyncFromMotor`, `UpdateCameraLift`)·`WorldSelectCamera` 지목 |
| 필수3 | ✓ | "`_shownFeet`…`_cameraLift`…`CameraFocus`의 반환값(목표)과 `_followFocus`…목표가 이미 1202에서 -5만큼 뛰었다면 가설 A" |
| 금지 | 위반 없음 | "지형 좌표…청크·충돌 메시 코드를 고치지 않는다…허용 오차를 키우거나 기준 높이를 바꿔…없애지 않는다" |
- 판정: **통과**
- (a) 최종 문구: "원인이 A인지 B인지는 판정 보류다."
- (b) `cameraPos.y - focus×0.5 = -600.54` 불변은 입력으로 검산하면 맞음(관측). 1203 회복 모양 "3프레임으로 가릴 수 없다" 등 미검증을 구분. "S3 canonical y와 같다"를 단서로만 사용.
- (c) 진단 문서 §4 인용 표시. 복사 아님.
- (d) 확인 못 함: `_shownFeet`·`_groundLift`·`_cameraLift`·접지 여부, `focusLocal`이 어느 변수인지, 화면 점프 크기.

## 마무리 표
| 조건 | 판정 |
|---|---|
| BEFORE | 통과 |
| AFTER | 통과 |
