// T0 r2 보조 측정점 탐색: 굴 지도에서 횃불에 가장 가깝게 설 수 있는 바닥 칸을 찾는다(읽기 전용). 치환: __MIN__ 횃불과의 최소 표시 거리
using System; using System.Collections.Generic; using System.Linq; using System.Reflection; using CUBE.World; using CUBE.WorldSelect; using UnityEngine;
var fl = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
var view = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>(); var e = view.ActiveExplorer;
var world = (DetailWorld)e.GetType().GetField("_world", fl).GetValue(e);
object GW(string n) => world.GetType().GetField(n, fl).GetValue(world);
var torches = (Dictionary<Vector2Int, List<Vector3>>)GW("_torches"); var cave = (CaveMap)GW("_cave");
float u0 = (float)e.GetType().GetField("_u", fl).GetValue(e), v0 = (float)e.GetType().GetField("_v", fl).GetValue(e);
float min = float.Parse("__MIN__", System.Globalization.CultureInfo.InvariantCulture);
var all = torches.SelectMany(kv => kv.Value.Select(p => (key: kv.Key, p))).ToList();
var results = new List<object>(); (float d, float u, float v, int h, Vector3 t, string key)? best = null; int cells = 0;
for (int du = -120; du <= 120; du++) for (int dv = -120; dv <= 120; dv++)
{
    int u = Mathf.FloorToInt(u0) + du, v = Mathf.FloorToInt(v0) + dv; int? f = cave?.FloorAt(u, v);
    if (!f.HasValue) continue; cells++;
    Vector3 disp = world.ToPosition(u + 0.5f, f.Value, v + 0.5f);
    foreach (var t in all)
    {
        float d = Vector3.Distance(disp, t.p);
        if (d < min) continue;
        if (!best.HasValue || d < best.Value.d) best = (d, u + 0.5f, v + 0.5f, f.Value, t.p, t.key.ToString());
    }
}
return new { heroU = u0, heroV = v0, torches = all.Count, caveCells = cells, best = best.HasValue ? new { dist = best.Value.d, u = best.Value.u, v = best.Value.v, feet = best.Value.h, torch = best.Value.t.ToString("F2"), key = best.Value.key } : null };
