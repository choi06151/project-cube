// 다른 시드(군계 배정 그대로): SEED 의 초원 윗면 슬롯 24 로 들어간다. 자연히 +Y 가 초원인 시드: 15 16 25 30 64 65 70 73 79.
using UnityEngine; using CUBE.WorldSelect;
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
Time.timeScale = 1f;
int seed = 16;
var v = Object.FindFirstObjectByType<WorldSelectView>();
var t = typeof(WorldSelectView); var f = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
v.Run.TryResetSeed(seed);
t.GetMethod("ApplyNewSeed", f).Invoke(v, null);
t.GetMethod("EnterSlot", f).Invoke(v, new object[]{24, Vector3.up});
return "seed=" + v.Run.Seed + " mode=" + v.Mode;
