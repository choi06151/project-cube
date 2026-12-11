// 주인공 둘레 24x24 월드를 0.25 간격으로 위에서 내려쏘아 충돌 면 높이와 지면 높이를 적는다. 켠 상태·끈 상태의 해시와 값이 같아야 한다.
using UnityEngine;
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
var e = Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>().ActiveExplorer; Physics.SyncTransforms();
// 나무(268,2080) 둘레
var c = new Vector3(-462f, 576f, 446f); double sum = 0; int hits = 0; uint hash = 2166136261; int W = e.SurfaceWidth;
for (int i = -48; i <= 48; i++) for (int j = -48; j <= 48; j++) {
  var p = c + new Vector3(i * 0.25f + 0.11f, 12f, j * 0.25f + 0.07f);
  if (Physics.Raycast(p, Vector3.down, out var h, 30f, 1 << 2, QueryTriggerInteraction.Ignore)) { hits++; sum += h.point.y; hash = (hash ^ (uint)Mathf.RoundToInt(h.point.y * 1000f)) * 16777619; }
}
uint ground = 2166136261; for (int u = 240; u < 320; u++) for (int v = 2030; v < 2100; v++) { e.TrySurfaceGroundPoint(u, v, out var g); ground = (ground ^ (uint)Mathf.RoundToInt(g.y * 1000f)) * 16777619; ground = (ground ^ (uint)e.SurfaceHeightAt(u, v)) * 16777619; }
var o0 = 0; var o = typeof(CUBE.WorldSelect.SlotExplorer).GetField("_comparisonOverride", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(e) as CUBE.WorldSelect.GrasslandComparisonOverride;
return $"landmarks={o.ShapedLandmarks} hits={hits} sumY={sum:F3} collisionHash={hash:X8} groundHash={ground:X8}";
