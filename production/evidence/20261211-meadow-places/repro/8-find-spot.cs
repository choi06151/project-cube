// 다른 시드: 시작 자리 둘레에서 나무 그늘·턱 아래·빈터가 한 화면(반경 약 8 월드)에 함께 들어오는 자리로 주인공을 옮긴다. 구도 E 는 4-shot-E.cs 로 건다.
using UnityEngine;
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
var v = Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>(); var e = v.ActiveExplorer;
if (v.Mode != CUBE.WorldSelect.WorldSelectMode.InSlot) return "not yet " + v.Mode;
var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
var w = e.GetType().GetField("_world", bf).GetValue(e); var m = w.GetType().GetMethod("PlaceBlendAt", bf);
int W = e.SurfaceWidth; int hu = Mathf.FloorToInt(e.FaceFraction.x * W), hv = Mathf.FloorToInt(e.FaceFraction.y * W);
const int N = 60; var place = new int[N, N]; int[] count = new int[3];
for (int a = 0; a < N; a++) for (int b = 0; b < N; b++) { var bl = (CUBE.World.MeadowBlend)m.Invoke(w, new object[] { hu + (a - N / 2) * 4, hv + (b - N / 2) * 4 }); place[a, b] = (int)bl.Place; count[place[a, b]]++; }
int best = -1, bu = hu, bv = hv;
for (int a = 5; a < N - 5; a++) for (int b = 5; b < N - 5; b++) {
  if (place[a, b] != 0) continue; int s = 0, f = 0, o = 0;
  for (int x = -4; x <= 4; x++) for (int y = -4; y <= 4; y++) { int p = place[a + x, b + y]; if (p == 1) s++; else if (p == 2) f++; else o++; }
  int score = Mathf.Min(s, 8) * 3 + Mathf.Min(f, 14) * 2 + Mathf.Min(o, 40) / 4; if (s == 0 || f == 0) score = 0;
  if (score > best) { best = score; bu = hu + (a - N / 2) * 4; bv = hv + (b - N / 2) * 4; }
}
// TrySetPosition 은 윗면 기준으로 x·z 를 면 좌표로 읽으므로, 어느 면에서도 되게 면 좌표를 그 식으로 되돌려 넣는다.
bool ok = e.TrySetPosition(new Vector3((bu + 0.5f - W * 0.5f) * 0.5f, 0f, (bv + 0.5f - W * 0.5f) * 0.5f));
foreach (var en in Object.FindObjectsByType<CUBE.CombatView.EnemyActor>(FindObjectsSortMode.None)) en.Relocate(en.transform.position + new Vector3(300f, 0f, 300f));
float t = N * N; return $"seed={v.Run.Seed} biome={e.StandingBiome} start=({hu},{hv}) spot=({bu},{bv}) ok={ok} score={best} share clearing={count[0] / t:P0} shade={count[1] / t:P0} foot={count[2] / t:P0}";
