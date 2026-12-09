// 시작점에서 걸어서 닿는 지붕 아래 칸 중, DEPTH 이상 내려가고 주변 7x7 에 설 수 있는 칸이 가장 넓은 곳으로 옮긴다.
var view = UnityEngine.Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>();
var f = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
var ex = view.GetType().GetField("_explorer", f).GetValue(view);
var t = ex.GetType();
var surface = (CUBE.World.DetailSurface)t.GetField("_surface", f).GetValue(ex);
var walker = (CUBE.World.FaceWalker)t.GetField("_walker", f).GetValue(ex);
var start = new CUBE.World.Int3((int)(float)t.GetField("_u", f).GetValue(ex), (int)t.GetField("_feet", f).GetValue(ex), (int)(float)t.GetField("_v", f).GetValue(ex));
var seen = new System.Collections.Generic.HashSet<CUBE.World.Int3> { start };
var q = new System.Collections.Generic.Queue<CUBE.World.Int3>(); q.Enqueue(start);
var best = start; int bestScore = -1;
while (q.Count > 0 && seen.Count < 30000) {
  var c = q.Dequeue();
  if (surface.IsCovered(c.X, c.Y, c.Z) && surface.HeightAt(c.X, c.Z) - c.Y >= DEPTH) {
    int score = 0;
    for (int du = -3; du <= 3; du++) for (int dv = -3; dv <= 3; dv++) if (walker.TryStand(c.X + du + 0.5f, c.Z + dv + 0.5f, c.Y, out int _)) score++;
    if (score > bestScore) { bestScore = score; best = c; }
  }
  foreach (var d in new[] { new CUBE.World.Int3(1,0,0), new CUBE.World.Int3(-1,0,0), new CUBE.World.Int3(0,0,1), new CUBE.World.Int3(0,0,-1) }) {
    var n = c + d;
    if (walker.TryStand(n.X + 0.5f, n.Z + 0.5f, c.Y, out int nf)) { var k = new CUBE.World.Int3(n.X, nf, n.Z); if (seen.Add(k)) q.Enqueue(k); }
  }
}
t.GetField("_u", f).SetValue(ex, best.X + 0.5f); t.GetField("_v", f).SetValue(ex, best.Z + 0.5f);
t.GetField("_feet", f).SetValue(ex, best.Y); t.GetField("_shownFeet", f).SetValue(ex, (float)best.Y);
return $"at={best} depth={surface.HeightAt(best.X, best.Z) - best.Y} room={bestScore}/49";
