// 4) 시안 전환. 아래 숫자: 0=기존(픽셀 배경 2x 기본값), 4=Graytail 비율. 먼 카메라는 ViewHalfHeight 를 10.7 로 바꾼다.
var c = UnityEngine.Object.FindFirstObjectByType<CUBE.Art.DioramaPreviewController>();
var t = typeof(CUBE.Art.DioramaPreviewController); var f = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var v = UnityEngine.Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>();
t.GetField("_preset", f).SetValue(c, System.Enum.ToObject(t.GetNestedType("PreviewPreset", System.Reflection.BindingFlags.NonPublic), 4));
t.GetMethod("ApplyToExplorer", f).Invoke(c, new object[]{v.ActiveExplorer});
t.GetMethod("ApplyLook", f).Invoke(c, new object[]{true});
return "graytail";
