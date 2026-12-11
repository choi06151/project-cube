// 같은 정지 프레임에서 대표 모델만 켜고 끈다. ON 을 false 로 바꾸면 이전 모양. 1~2초 뒤 촬영.
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
bool ON = false;
UnityEngine.Object.FindFirstObjectByType<CUBE.Art.DioramaPreviewController>().SetShapedLandmarks(ON); return "landmarks=" + ON;
