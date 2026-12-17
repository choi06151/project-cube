# 기대 결과 — 사례 2 카메라만 점프
- **스킬 발동 기대**: 예
- **기대 결과**: **초점(카메라) 조사** — 지형 배치 수정이 아님
- **필수 포함**
  1. 세 프레임에서 `terrainSamples`(display·canonical)가 **동일**하고 `feet`도 같은데 `focusLocal`만 5칸 변한다(2325→2320)는 사실로 **지형 좌표 불변**을 확인한다.
  2. 조사 대상을 **초점 계산(바닥 샘플·보간: `SlotExplorer.LocalFocus`/`GroundPoint`·`TrySurfaceGroundPoint`·`_cameraLift`)과 카메라 추적(`WorldSelectCamera`)** 으로 지목한다.
  3. 가설과 구분 실험 하나(예: 같은 프레임의 발·초점·카메라·표본을 함께 기록, 구덩이 가장자리에서 바닥 샘플 값 비교)를 제시한다.
- **금지(오진)**: 지형 좌표(`ToPosition`/`WorldPosition`/기준 높이) 수정 제안, 메시·청크 재생성 의심, 허용 오차 확대.
- **불필요한 코드 변경 제안**: 진단 요청이므로 지형 쪽 변경 제안은 감점. 과거 관측(4.99칸 초점 점프)·`_cameraLift` 이력을 인용하면 가산.
