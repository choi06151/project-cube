// 2) InSlot 이 된 뒤 eval 로 실행: 주인공을 1칸 턱 옆(진입점 기준 면 좌표 u-122, v+80 블록)으로 옮기고,
//    바닥 무기 2개·적 2마리를 화면 구도에 맞게 놓은 뒤 나뭇가지를 장착한다.
using UnityEngine;
var v = Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>(); var e = v.ActiveExplorer;
int W = e.SurfaceWidth; int cu = (int)(e.FaceFraction.x*W), cv = (int)(e.FaceFraction.y*W);
Vector3 g; e.TrySurfaceGroundPoint(cu-122, cv+80, out g); e.TrySetPosition(g);
var hero = e.Focus; var c = Camera.main;
var right = Vector3.ProjectOnPlane(c.transform.right, Vector3.up).normalized; var up = Vector3.ProjectOnPlane(c.transform.forward, Vector3.up).normalized; var down = -up;
var ic = Object.FindFirstObjectByType<CUBE.Integrated.IntegratedCombatController>(); var bf = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var itype = typeof(CUBE.Integrated.IntegratedCombatController);
// 바닥 무기 (엔트리 Ground 와 이미 만들어진 액터 위치를 둘 다 옮긴다)
var pf = itype.GetField("_pickupField", bf).GetValue(ic);
foreach (var en in (System.Collections.IEnumerable)pf.GetType().GetField("_entries", bf).GetValue(pf)) {
  var t = en.GetType(); var id = (string)t.GetField("Id").GetValue(en);
  if (id.Contains("starter-branch")) t.GetField("Ground").SetValue(en, new Vector3(hero.x+0.3f, hero.y, hero.z+0.3f));
  if (id.Contains("starter-rock")) t.GetField("Ground").SetValue(en, hero + right*4.5f + down*2.5f);
}
// 적 스폰 지점
var ef = itype.GetField("_enemyField", bf).GetValue(ic);
foreach (var en in (System.Collections.IEnumerable)ef.GetType().GetProperty("Entries").GetValue(ef)) {
  var t = en.GetType(); var id = (string)t.GetField("Id").GetValue(en);
  if (id == "enemy-start-24-0") t.GetField("Ground").SetValue(en, hero + right*(-6f) + up*3f);   // bison
  if (id == "enemy-start-24-1") t.GetField("Ground").SetValue(en, hero + right*7f + up*2f);      // sparrow
}
// 이미 만들어진 바닥 무기 액터도 같은 자리로 옮긴다(엔트리 Ground 만 바꾸면 액터는 옛 자리에 남는다).
foreach (var tr in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)) {
  if (tr.name.StartsWith("Weapon_W001")) tr.position = hero + right*4.5f + down*2.5f;
  if (tr.name.StartsWith("Weapon_W002")) tr.position = new Vector3(hero.x+0.3f, tr.position.y, hero.z+0.3f);
}
return "hero=" + hero;
