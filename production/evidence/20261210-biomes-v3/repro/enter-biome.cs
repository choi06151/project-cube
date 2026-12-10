// 시드 12345 에서 군계 슬롯 진입. 슬롯 번호: Forest 0, Lake 1, Snow 2, Ice 6, Crystal 7, Mushroom 8, Volcano 10, Grass 11/24, Desert 12.
// 바깥 면만 걸을 수 있어 6방향을 차례로 시도한다. Overview 모드에서 실행.
var v = UnityEngine.Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>();
var t = typeof(CUBE.WorldSelect.WorldSelectView); var f = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
int id = 12; // <- 슬롯 번호
v.Run.TryResetSeed(12345);
t.GetMethod("ApplyNewSeed", f).Invoke(v, null);
string used = "none";
foreach (var n in new[]{UnityEngine.Vector3.up, UnityEngine.Vector3.down, UnityEngine.Vector3.right, UnityEngine.Vector3.left, UnityEngine.Vector3.forward, UnityEngine.Vector3.back}) {
  t.GetMethod("EnterSlot", f).Invoke(v, new object[]{id, n});
  if (v.Mode != CUBE.WorldSelect.WorldSelectMode.Overview) { used = n.ToString(); break; }
}
return "mode=" + v.Mode + " normal=" + used;
