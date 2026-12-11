// 캐릭터를 턱 바로 옆에 세운다. where: 0 = 턱 아래 벽에 붙어서, 1 = 턱 중간 디딤면, 2 = 턱 윗면 가장자리. 실행 뒤 2초 흐르게 하고 멈춘다.
using UnityEngine;
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
int where = 0;
Time.timeScale = 1f;
var e = Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>().ActiveExplorer;
foreach (var a in Object.FindObjectsByType<CUBE.CombatView.EnemyActor>(FindObjectsSortMode.None)) a.Relocate(a.transform.position + new Vector3(300f, 0f, 300f));
int[] us = { 274, 278, 283 }; e.TrySurfaceGroundPoint(us[where], 2048, out Vector3 g); bool ok = e.TrySetPosition(g);
var s = ""; for (int u = 270; u < 290; u++) { e.TrySurfaceGroundPoint(u, 2048, out Vector3 p); s += $"{u}:{p.y - 576f:F2} "; }
return $"ok={ok} at={g} " + s;
