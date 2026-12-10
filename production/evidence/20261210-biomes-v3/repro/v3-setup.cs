// InSlot 이 된 뒤: 시안 v3 적용(+ 큰 블록은 BIG 를 true 로), 적 치우고 체력 채움.
using UnityEngine;
bool BIG = false;
var v = Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>();
if (v.Mode != CUBE.WorldSelect.WorldSelectMode.InSlot) return "not yet " + v.Mode;
var dc = Object.FindFirstObjectByType<CUBE.Art.DioramaPreviewController>();
var dt = typeof(CUBE.Art.DioramaPreviewController); var bf = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
dt.GetField("_preset", bf).SetValue(dc, System.Enum.ToObject(dt.GetNestedType("PreviewPreset", System.Reflection.BindingFlags.NonPublic), 6));
dt.GetMethod("ApplyToExplorer", bf).Invoke(dc, new object[]{v.ActiveExplorer});
dt.GetMethod("ApplyLook", bf).Invoke(dc, new object[]{true});
dt.GetField("_bigBlock", bf).SetValue(dc, BIG);
var e = v.ActiveExplorer;
foreach (var a in Object.FindObjectsByType<CUBE.CombatView.EnemyActor>(FindObjectsSortMode.None)) a.Relocate(a.transform.position + new Vector3(300f, 0f, 300f));
var ic = Object.FindFirstObjectByType<CUBE.Integrated.IntegratedCombatController>();
var h = typeof(CUBE.Integrated.IntegratedCombatController).GetField("_playerHealth", bf).GetValue(ic);
h.GetType().GetMethod("TryHeal").Invoke(h, new object[]{99});
return "biome=" + e.StandingBiome + " slot=" + e.StandingSlotId + " face=" + e.FaceNormal.X + "," + e.FaceNormal.Y + "," + e.FaceNormal.Z;
