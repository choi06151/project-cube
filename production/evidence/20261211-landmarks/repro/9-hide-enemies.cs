// 촬영 보조: 적을 멀리 보내고 그림을 끈다(게임 규칙 변경 아님).
using UnityEngine;
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
foreach (var a in Object.FindObjectsByType<CUBE.CombatView.EnemyActor>(FindObjectsSortMode.None)) { a.Relocate(a.transform.position + new Vector3(300f, 0f, 300f)); foreach (var r in a.GetComponentsInChildren<Renderer>()) r.enabled = false; }
var ic = Object.FindFirstObjectByType<CUBE.Integrated.IntegratedCombatController>(); var bf = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var h = ic.GetType().GetField("_playerHealth", bf).GetValue(ic); h.GetType().GetMethod("TryHeal").Invoke(h, new object[]{99});
Time.timeScale = 0f; return "hidden, frozen";
