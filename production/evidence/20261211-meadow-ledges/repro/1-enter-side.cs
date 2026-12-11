// 시드 12345 의 실제 초원 면(+X)으로 들어간다(군계 배정 그대로).
using UnityEngine; using CUBE.World; using CUBE.WorldSelect;
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
Time.timeScale = 1f;
var v = Object.FindFirstObjectByType<WorldSelectView>();
var t = typeof(WorldSelectView); var f = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
v.Run.TryResetSeed(12345);
t.GetMethod("ApplyNewSeed", f).Invoke(v, null);
int id = CubePlacement.IdOf(new Int3(2, 1, 1));
t.GetMethod("EnterSlot", f).Invoke(v, new object[]{id, Vector3.right});
return "slot=" + id + " mode=" + v.Mode;
