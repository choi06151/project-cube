// R1-2 H3 실측용: 후보 열의 HeightAt·SunkDepthAt 조회(읽기 전용). 치환 없음.
using System.Reflection;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;
var w = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>();
var e = w.ActiveExplorer;
var fl = BindingFlags.NonPublic | BindingFlags.Instance;
var world = (DetailWorld)e.GetType().GetField("_world", fl).GetValue(e);
var sf = world.GetType().GetField("_surface", fl);
var s = (DetailSurface)sf.GetValue(world);
var res = new System.Collections.Generic.List<object>();
int W = s.Width;
foreach (var (n, u, v) in new[] { ("edgeLow", 3, W / 2), ("edgeHigh", W - 4, W / 2), ("cornerLL", 3, 3), ("cornerHH", W - 4, W - 4), ("cornerLH", 3, W - 4) })
    res.Add(new { n, u, v, H = s.HeightAt(u, v), sunk = s.SunkDepthAt(u, v) });
return new { W, res };
