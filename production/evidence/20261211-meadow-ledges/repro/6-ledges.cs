// 같은 정지 프레임에서 턱 구간만 켠다. 1~2초 뒤 촬영한다.
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
UnityEngine.Object.FindFirstObjectByType<CUBE.Art.DioramaPreviewController>().SetMeadowLedges(true); return "ledges=on";
