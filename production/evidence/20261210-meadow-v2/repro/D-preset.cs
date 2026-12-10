// 시안 전환. 숫자: 3=기본 원본, 4=Graytail 비율, 5=초원 시안 v2(Meadow). 아래 값을 바꿔 eval.
var c = UnityEngine.Object.FindFirstObjectByType<CUBE.Art.DioramaPreviewController>();
var t = typeof(CUBE.Art.DioramaPreviewController); var f = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var v = UnityEngine.Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>();
t.GetField("_preset", f).SetValue(c, System.Enum.ToObject(t.GetNestedType("PreviewPreset", System.Reflection.BindingFlags.NonPublic), 5));
t.GetMethod("ApplyToExplorer", f).Invoke(c, new object[]{v.ActiveExplorer});
t.GetMethod("ApplyLook", f).Invoke(c, new object[]{true});
return "preset applied";
