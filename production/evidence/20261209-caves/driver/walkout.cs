// 지금 위치에서 하늘 아래 칸까지의 경로를 찾고, 실제 이동 함수 TryMoveTo 로 한 칸씩 걷는다. 지하 지도를 만들고 구획을 갱신하는 시간도 잰다.
var view = UnityEngine.Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>();
var f = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
var ex = view.GetType().GetField("_explorer", f).GetValue(view);
var t = ex.GetType();
var surface = (CUBE.World.DetailSurface)t.GetField("_surface", f).GetValue(ex);
var walker = (CUBE.World.FaceWalker)t.GetField("_walker", f).GetValue(ex);
var world = t.GetField("_world", f).GetValue(ex);
var move = t.GetMethod("TryMoveTo", f);
var start = new CUBE.World.Int3((int)(float)t.GetField("_u", f).GetValue(ex), (int)t.GetField("_feet", f).GetValue(ex), (int)(float)t.GetField("_v", f).GetValue(ex));
var parent = new System.Collections.Generic.Dictionary<CUBE.World.Int3, CUBE.World.Int3> { { start, start } };
var q = new System.Collections.Generic.Queue<CUBE.World.Int3>(); q.Enqueue(start);
CUBE.World.Int3? goal = null;
while (q.Count > 0 && goal == null) {
  var c = q.Dequeue();
  foreach (var d in new[] { new CUBE.World.Int3(1,0,0), new CUBE.World.Int3(-1,0,0), new CUBE.World.Int3(0,0,1), new CUBE.World.Int3(0,0,-1) }) {
    var n = c + d;
    if (!walker.TryStand(n.X + 0.5f, n.Z + 0.5f, c.Y, out int nf)) continue;
    var k = new CUBE.World.Int3(n.X, nf, n.Z);
    if (parent.ContainsKey(k)) continue;
    parent[k] = c; q.Enqueue(k);
    if (!surface.IsCovered(k.X, k.Y, k.Z) && k.Y >= surface.GroundFloor) { goal = k; break; }
  }
}
if (goal == null) return "no way out";
var path = new System.Collections.Generic.List<CUBE.World.Int3>();
for (var c = goal.Value; !c.Equals(start); c = parent[c]) path.Add(c);
path.Reverse();
int walked = 0;
foreach (var c in path) { if (!(bool)move.Invoke(ex, new object[] { c.X + 0.5f, c.Z + 0.5f })) break; walked++; }
var here = new CUBE.World.Int3((int)(float)t.GetField("_u", f).GetValue(ex), (int)t.GetField("_feet", f).GetValue(ex), (int)(float)t.GetField("_v", f).GetValue(ex));
var cave = world.GetType().GetProperty("Cave");
var stream = world.GetType().GetMethod("Stream");
var sw = System.Diagnostics.Stopwatch.StartNew();
var map = new CUBE.World.CaveMap(walker, surface.IsCovered, start, 48); long mapMs = sw.ElapsedMilliseconds;
cave.SetValue(world, map);
sw.Restart(); stream.Invoke(world, new object[] { start.X + 0.5f, start.Z + 0.5f, 76f, 16 }); long first = sw.ElapsedMilliseconds;
sw.Restart(); var map2 = new CUBE.World.CaveMap(walker, surface.IsCovered, parent[path[2]].Equals(start) ? path[2] : path[2], 48); cave.SetValue(world, map2); stream.Invoke(world, new object[] { start.X + 0.5f, start.Z + 0.5f, 76f, 16 }); long step = sw.ElapsedMilliseconds;
cave.SetValue(world, null);
return $"from={start} to={goal} path={path.Count} walked={walked} here={here} map={mapMs}ms stream16={first}ms nextStep={step}ms";
