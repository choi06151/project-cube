// 걷기·구도 촬영 동안 적이 주인공을 죽이지 않게: 모든 적을 멀리 옮기고 체력을 채운다(촬영 보조일 뿐 게임 규칙 변경 아님).
using UnityEngine;
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
foreach (var a in Object.FindObjectsByType<CUBE.CombatView.EnemyActor>(FindObjectsSortMode.None)) a.Relocate(a.transform.position + new Vector3(300f, 0f, 300f));
var ic = Object.FindFirstObjectByType<CUBE.Integrated.IntegratedCombatController>();
var bf = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var h = typeof(CUBE.Integrated.IntegratedCombatController).GetField("_playerHealth", bf).GetValue(ic);
h.GetType().GetMethod("TryHeal").Invoke(h, new object[]{99});
return "enemies moved away, healed";
