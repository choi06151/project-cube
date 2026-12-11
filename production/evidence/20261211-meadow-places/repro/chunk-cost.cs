// 구획 하나를 다시 만드는 시간(ms). 새 배치/이전 배치. 이미 읽은 지면은 캐시된 상태라, 새 배치의 첫 계산 비용은 cold 로 따로 잰다.
using UnityEngine; using System.Linq;
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
var v = Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>(); var e = v.ActiveExplorer; var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
var w = e.GetType().GetField("_world", bf).GetValue(e); var T = w.GetType(); var cmp = T.GetField("_comparisonOverride", bf).GetValue(w); var P = cmp.GetType().GetProperty("MeadowPlaces");
var blend = T.GetMethod("BuildChunk", bf); int W = e.SurfaceWidth; int cu = Mathf.FloorToInt(e.FaceFraction.x * W) / 16, cv = Mathf.FloorToInt(e.FaceFraction.y * W) / 16;
double Run(bool on) { P.SetValue(cmp, on); var sw = System.Diagnostics.Stopwatch.StartNew(); for (int i = -3; i <= 3; i++) for (int j = -3; j <= 3; j++) Object.Destroy((GameObject)blend.Invoke(w, new object[] { new Vector2Int(cu + i, cv + j), null })); return sw.Elapsed.TotalMilliseconds / 49; }
Run(false); double off = Run(false); T.GetField("_latticeLedge", bf).SetValue(w, null); double cold = Run(true); double warm = Run(true); P.SetValue(cmp, true);
return $"ms/chunk before={off:F2} after(cold)={cold:F2} after(warm)={warm:F2}";
