// 발·드롭 가독성: 화면 픽셀(1280x720 기준) 세 곳의 지면 좌표를 구해 주인공을 나무 그늘 경계에, 줍는 돌(W001)을 흙 위에 둔다. 실행 뒤 2초 흐르게 하고 다시 멈춘다.
using UnityEngine;
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
Time.timeScale = 1f;
var v = Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>(); var e = v.ActiveExplorer; var c = Camera.main;
Vector3 At(float px, float py) { var r = c.ViewportPointToRay(new Vector3(px / 1280f, 1f - py / 720f, 0)); float t = (e.Focus.y - r.origin.y) / r.direction.y; return e.SnapToGround(r.origin + r.direction * t); }
var hero = At(500, 222); var rock = At(395, 205);
bool ok = e.TrySetPosition(hero);
var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
var ic = Object.FindFirstObjectByType<CUBE.Integrated.IntegratedCombatController>();
var pf = ic.GetType().GetField("_pickupField", bf).GetValue(ic);
foreach (var en in (System.Collections.IEnumerable)pf.GetType().GetField("_entries", bf).GetValue(pf)) {
  var t = en.GetType(); if (((string)t.GetField("Id").GetValue(en)).Contains("starter-rock")) t.GetField("Ground").SetValue(en, rock);
}
foreach (var tr in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)) if (tr.name.StartsWith("Weapon_W001")) tr.position = rock;
foreach (var a in Object.FindObjectsByType<CUBE.CombatView.EnemyActor>(FindObjectsSortMode.None)) a.Relocate(a.transform.position + new Vector3(300f, 0f, 300f));
return $"moved={ok} hero={hero} rock={rock}";
