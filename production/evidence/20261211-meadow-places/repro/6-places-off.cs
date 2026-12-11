// 같은 정지 프레임에서 새 장소 배치만 켜고 끈다(true = 새 배치, false = 이전 배치). 지형을 다시 그리므로 1~2초 뒤 촬영한다.
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
var c = UnityEngine.Object.FindFirstObjectByType<CUBE.Art.DioramaPreviewController>();
c.SetMeadowPlaces(false);
return "places=off";
