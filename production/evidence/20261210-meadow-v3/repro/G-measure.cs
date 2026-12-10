// 걷는 중 발 높이 측정: 플레이어 y 와 그 자리의 지면 높이(SnapToGround) 차이(delta)가 0 이면 뜨거나 가라앉지 않은 것이다.
// 구름 햇빛 비율(1=햇빛, 0=구름 그림자)과 가장 가까운 랜턴 거리도 같이 적는다.
using UnityEngine;
var v = Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>(); var e = v.ActiveExplorer;
var ic = Object.FindFirstObjectByType<CUBE.Integrated.IntegratedCombatController>();
var bf = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var pl = typeof(CUBE.Integrated.IntegratedCombatController).GetField("_player", bf).GetValue(ic);
Vector3 p = (Vector3)pl.GetType().GetProperty("Position").GetValue(pl);
Vector3 s = e.SnapToGround(p);
var dc = Object.FindFirstObjectByType<CUBE.Art.DioramaPreviewController>();
var rig = typeof(CUBE.Art.DioramaPreviewController).GetField("_v3Rig", bf).GetValue(dc);
float cloud = -1f, lantern = -1f;
if (rig != null) {
  var m = rig.GetType().GetMethod("CloudMask", System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static);
  cloud = (float)m.Invoke(null, new object[]{ p, Time.timeSinceLevelLoad });
  var lights = (System.Collections.IEnumerable)rig.GetType().GetField("_lights", bf).GetValue(rig);
  lantern = 9999f; foreach (Light l in lights) if (l != null) lantern = Mathf.Min(lantern, Vector3.Distance(p, l.transform.position));
}
return "t=" + Time.time.ToString("F2") + " pos=" + p + " groundY=" + s.y.ToString("F3") + " delta=" + (p.y - s.y).ToString("F3") + " sun=" + cloud.ToString("F2") + " lanternDist=" + lantern.ToString("F1");
