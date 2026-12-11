// 이 면의 초원에서 둘레(±6블록) 보이는 높이 차가 10~20블록인 절벽 옆으로 간다. 구도 E 는 4-shot-E.cs.
using UnityEngine;
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
Time.timeScale = 1f;
var v = Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>(); var e = v.ActiveExplorer;
var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
var s = (CUBE.World.DetailSurface)e.GetType().GetField("_surface", bf).GetValue(e); int W = s.Width; int M = s.EdgeBand + 30;
var hist = new int[12]; var cliffs = new System.Collections.Generic.List<(float, int, int)>();
for (int u = M; u < W - M; u += 10) for (int w = M; w < W - M; w += 10) {
  if (s.Terrain.BiomeAt(s.SourceColumn(u, w)) != CUBE.World.BiomeKind.Grass || s.MouthDistanceSquared(u, w) < 600) continue;
  float lo = 1e9f, hi = -1e9f; for (int a = -6; a <= 6; a += 3) for (int b = -6; b <= 6; b += 3) { float h = s.GroundElevationAt(u + a, w + b); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
  float r = hi - lo; hist[Mathf.Clamp((int)(r / 2), 0, 11)]++; if (r >= 10f && r <= 20f && s.HeightAt(u, w) <= s.RockHeight) cliffs.Add((-r, u, w));
}
// 절벽 둘레에서 낮은 쪽부터 설 수 있는 자리를 찾는다(나무·바위에 막힌 곳은 건너뛴다).
bool ok = false; int su = 0, sv = 0, bu = 0, bv = 0; float best = 0; cliffs.Sort();
foreach (var k in cliffs) {
  bu = k.Item2; bv = k.Item3; best = -k.Item1;
  var cand = new System.Collections.Generic.List<(float, int, int)>();
  for (int a = -20; a <= 20; a += 4) for (int b = -20; b <= 20; b += 4) if (a * a + b * b >= 64) cand.Add((s.GroundElevationAt(bu + a, bv + b) + (a * a + b * b) * 0.004f, bu + a, bv + b));
  cand.Sort();
  foreach (var c in cand) { su = c.Item2; sv = c.Item3; if (e.TrySetPosition(new Vector3((su + 0.5f - W * 0.5f) * 0.5f, 0f, (sv + 0.5f - W * 0.5f) * 0.5f))) { ok = true; break; } }
  if (ok) break;
}
foreach (var en in Object.FindObjectsByType<CUBE.CombatView.EnemyActor>(FindObjectsSortMode.None)) en.Relocate(en.transform.position + new Vector3(300f, 0f, 300f));
return $"seed={v.Run.Seed} cliff=({bu},{bv}) relief={best:F1} blocks stand=({su},{sv}) ok={ok} hist(2-block bins)=" + string.Join(",", hist);
