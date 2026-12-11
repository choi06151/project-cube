// 같은 정지 프레임에서 턱 구간만 끈다(전 = 현재 식생·재질 그대로). 1~2초 뒤 촬영한다.
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
UnityEngine.Object.FindFirstObjectByType<CUBE.Art.DioramaPreviewController>().SetMeadowLedges(false); return "ledges=off";
