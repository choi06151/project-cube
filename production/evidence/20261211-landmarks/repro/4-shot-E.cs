// 구도 후보. 0=A 현재(피치 30, 반높이 6.4), 1=B 넓게(피치 30, 10.7), 2=C 열린(피치 42, 9.0). 숫자만 바꿔 eval.
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
var c = UnityEngine.Object.FindFirstObjectByType<CUBE.Art.DioramaPreviewController>();
var t = typeof(CUBE.Art.DioramaPreviewController); var f = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var v = UnityEngine.Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>();
t.GetMethod("ApplyCameraShot", f).Invoke(c, new object[]{ (CUBE.Art.MeadowCandidateSpec.CameraShot)4, v.ActiveExplorer });
return "shot applied";
