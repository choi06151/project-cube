// 주인공 둘레에서 가장 가까운 KIND 나무(TreeKind)를 찾아 그 옆(SIDE: 0 = 앞쪽 옆, 1 = 뒤쪽)에 세운다. 적은 치운다.
using UnityEngine; using CUBE.World;
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
var KIND = TreeKind.ObsidianPillar; int SIDE = 0;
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
int su = SIDE == 0 ? tu + 11 : tu + 2, sv = SIDE == 0 ? tv - 5 : tv + 8;
bool ok = false;
// 지붕 아래(굴·용암 홈의 걷어내기 화면)거나 기둥 발치와 높이가 많이 다르면 건너뛴다. 화면 오른쪽 옆(+u)을 먼저 본다.
int baseH = e.SurfaceHeightAt(tu + 2, tv + 2);
for (int r = 9; r <= 16 && !ok; r += 1) foreach (var dvv in new[] { 2, 0, 4, -2, 6, -4 }) {
  su = tu + 2 + r; sv = tv + 2 + dvv;
  if (System.Math.Abs(e.SurfaceHeightAt(su, sv) - baseH) > 2) continue;
  if (!e.TrySetPosition(new Vector3((su + 0.5f - W * 0.5f) * 0.5f, 0f, (sv + 0.5f - W * 0.5f) * 0.5f))) continue;
  if (e.IsUnderRoof) continue;
  ok = true; break; }
var icH = Object.FindFirstObjectByType<CUBE.Integrated.IntegratedCombatController>(); var hp = icH.GetType().GetField("_playerHealth", bf).GetValue(icH); hp.GetType().GetMethod("TryHeal").Invoke(hp, new object[] { 99 });
foreach (var en in Object.FindObjectsByType<CUBE.CombatView.EnemyActor>(FindObjectsSortMode.None)) en.Relocate(en.transform.position + new Vector3(300f, 0f, 300f));
return $"tree={KIND}@({tu},{tv}) stand=({su},{sv}) ok={ok} dist={Mathf.Sqrt(best):F0}";
