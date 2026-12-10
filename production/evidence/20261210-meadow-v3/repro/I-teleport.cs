// 걷기 시퀀스용: 면 좌표(U, V)로 주인공을 옮기고 몸을 맞춘다. U·V 를 바꿔 eval.
using UnityEngine;
var v = Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>(); var e = v.ActiveExplorer;
var ic = Object.FindFirstObjectByType<CUBE.Integrated.IntegratedCombatController>();
var bf = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var pl = (CUBE.Integrated.DetailPlayer)typeof(CUBE.Integrated.IntegratedCombatController).GetField("_player", bf).GetValue(ic);
Vector3 g; e.TrySurfaceGroundPoint(TELE_U, TELE_V, out g); e.TrySetPosition(g); pl.Reset(e.Focus);
var h = typeof(CUBE.Integrated.IntegratedCombatController).GetField("_playerHealth", bf).GetValue(ic);
h.GetType().GetMethod("TryHeal").Invoke(h, new object[]{99});
return "hero=" + e.Focus;
