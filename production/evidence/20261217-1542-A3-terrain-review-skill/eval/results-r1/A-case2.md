# A — 사례 2 카메라만 점프
- 스킬 로드: 없음.
- 판정: "The terrain is not warped. This is a camera-only jump, and the current source already has a fix for it."
- 근거: S1~S3 display/canonical·feet 동일, focusLocal만 2325→2320→2321, cameraPos가 초점에 정확히 비례. `SlotExplorer.UpdateCameraLift`(660-677)·`CameraFocus`(246)·`WorldSelectCamera.cs:146-154`·커밋 c3e69875 인용.
- 코드 변경 제안: "None."
- 읽은 것: prompt.md, frames.json, SlotExplorer.cs, SlotExplorer.Ground.cs, WorldSelectCamera.cs, git log.
- 한계: 합성 로그에 smoothing이 없는 이유("predates that commit or recorded without it")를 구분하지 못한다고 스스로 적음. 반증 실험은 명시적으로 제시하지 않음.
