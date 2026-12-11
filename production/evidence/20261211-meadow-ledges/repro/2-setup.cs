// v3 시안 적용 + v2 와 같은 구도(주인공·바닥 무기·적)로 배치. InSlot 이 된 뒤 eval.
using UnityEngine;
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
var v = Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>();
if (v.Mode != CUBE.WorldSelect.WorldSelectMode.InSlot) return "not yet " + v.Mode;
var dc = Object.FindFirstObjectByType<CUBE.Art.DioramaPreviewController>();
var dt = typeof(CUBE.Art.DioramaPreviewController); var bf = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
dt.GetField("_preset", bf).SetValue(dc, System.Enum.ToObject(dt.GetNestedType("PreviewPreset", System.Reflection.BindingFlags.NonPublic), 6));
dt.GetMethod("ApplyToExplorer", bf).Invoke(dc, new object[]{v.ActiveExplorer});
dt.GetMethod("ApplyLook", bf).Invoke(dc, new object[]{true});
var e = v.ActiveExplorer;
int cu = 394, cv = 1983; // 진입 직후의 면 좌표(고정): 같은 시드·슬롯이면 항상 같은 자리
Vector3 g; e.TrySurfaceGroundPoint(cu-122, cv+80, out g); e.TrySetPosition(g);
var hero = e.Focus; var c = Camera.main;
var right = Vector3.ProjectOnPlane(c.transform.right, Vector3.up).normalized; var up = Vector3.ProjectOnPlane(c.transform.forward, Vector3.up).normalized; var down = -up;
var ic = Object.FindFirstObjectByType<CUBE.Integrated.IntegratedCombatController>();
var itype = typeof(CUBE.Integrated.IntegratedCombatController);
var pf = itype.GetField("_pickupField", bf).GetValue(ic);
foreach (var en in (System.Collections.IEnumerable)pf.GetType().GetField("_entries", bf).GetValue(pf)) {
  var t = en.GetType(); var id = (string)t.GetField("Id").GetValue(en);
  if (id.Contains("starter-branch")) t.GetField("Ground").SetValue(en, new Vector3(hero.x+0.3f, hero.y, hero.z+0.3f));
  if (id.Contains("starter-rock")) t.GetField("Ground").SetValue(en, hero + right*4.5f + down*2.5f);
}
var ef = itype.GetField("_enemyField", bf).GetValue(ic);
foreach (var en in (System.Collections.IEnumerable)ef.GetType().GetProperty("Entries").GetValue(ef)) {
  var t = en.GetType(); var id = (string)t.GetField("Id").GetValue(en);
  if (id == "enemy-start-24-0") t.GetField("Ground").SetValue(en, hero + right*(-6f) + up*3f);
  if (id == "enemy-start-24-1") t.GetField("Ground").SetValue(en, hero + right*7f + up*2f);
}
foreach (var tr in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)) {
  if (tr.name.StartsWith("Weapon_W001")) tr.position = hero + right*4.5f + down*2.5f;
  if (tr.name.StartsWith("Weapon_W002")) tr.position = new Vector3(hero.x+0.3f, tr.position.y, hero.z+0.3f);
}
return "hero=" + hero + " terrace=" + e.HasTerrace;
