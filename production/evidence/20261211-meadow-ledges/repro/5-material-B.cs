// 같은 세션에서 초원 풀·흙 재질만 전환(F8 과 같은 경로). true = 후보 B, false = 기존 v3(A).
// 이후 game_view output-path=...png source=screen 으로 캡처한다.
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
var c = UnityEngine.Object.FindFirstObjectByType<CUBE.Art.DioramaPreviewController>();
c.SetMeadowMaterialCandidate(true);
return "B=" + c.MeadowMaterialIsCandidate;
