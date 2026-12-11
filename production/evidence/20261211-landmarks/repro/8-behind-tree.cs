// 주인공 둘레에서 가장 가까운 KIND 나무(TreeKind)를 찾아 그 옆(SIDE: 0 = 앞쪽 옆, 1 = 뒤쪽)에 세운다. 적은 치운다.
using UnityEngine; using CUBE.World;
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
var KIND = TreeKind.Round; int SIDE = 1;
var e = Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>().ActiveExplorer; int W = e.SurfaceWidth;
var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
var w = e.GetType().GetField("_world", bf).GetValue(e); var treeIn = w.GetType().GetMethod("TreeIn", bf);
int hu = Mathf.FloorToInt(e.FaceFraction.x * W), hv = Mathf.FloorToInt(e.FaceFraction.y * W); int grid = 12;
float best = 1e9f; int tu = 0, tv = 0;
for (int a = -25; a <= 25; a++) for (int b = -25; b <= 25; b++) {
  var t = treeIn.Invoke(w, new object[] { new Vector2Int(hu / grid + a, hv / grid + b) }); if (t == null) continue;
  var k = (TreeKind)t.GetType().GetProperty("Kind").GetValue(t); if (KIND == TreeKind.Round ? !(k == TreeKind.Round || k == TreeKind.Tall) : k != KIND) continue;
  var p = (Vector2Int)t.GetType().GetProperty("Position").GetValue(t); float d = (p - new Vector2Int(hu, hv)).sqrMagnitude; if (d < best) { best = d; tu = p.x; tv = p.y; } }
if (best > 1e8f) return "none";
// 구도 E(yaw 18)에서 화면 아래쪽(-v)이 카메라 쪽이다: 앞쪽 옆 = 줄기 오른쪽 아래, 뒤쪽 = 줄기 위(+v).
int su = SIDE == 0 ? tu + 7 : tu + 2, sv = SIDE == 0 ? tv - 2 : tv + 8;
bool ok = false; int bu0 = su, bv0 = sv;
// 막힌 자리면 둘레 몇 칸을 차례로 시도한다.
foreach (var off in new[] { (0, 0), (2, 0), (0, -2), (3, -2), (-2, -3), (4, 2), (0, 3), (5, 0) }) { su = bu0 + off.Item1; sv = bv0 + off.Item2; if (e.TrySetPosition(new Vector3((su + 0.5f - W * 0.5f) * 0.5f, 0f, (sv + 0.5f - W * 0.5f) * 0.5f))) { ok = true; break; } }
var icH = Object.FindFirstObjectByType<CUBE.Integrated.IntegratedCombatController>(); var hp = icH.GetType().GetField("_playerHealth", bf).GetValue(icH); hp.GetType().GetMethod("TryHeal").Invoke(hp, new object[] { 99 });
foreach (var en in Object.FindObjectsByType<CUBE.CombatView.EnemyActor>(FindObjectsSortMode.None)) en.Relocate(en.transform.position + new Vector3(300f, 0f, 300f));
return $"tree={KIND}@({tu},{tv}) stand=({su},{sv}) ok={ok} dist={Mathf.Sqrt(best):F0}";
