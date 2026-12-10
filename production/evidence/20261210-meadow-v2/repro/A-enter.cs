// 1) Play 중 eval 로 실행: 시드 12345, 초원 슬롯 24 윗면(+Y) 진입. InSlot 이 될 때까지 약 1~2초 기다린다.
var v = UnityEngine.Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>();
var t = typeof(CUBE.WorldSelect.WorldSelectView); var f = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
v.Run.TryResetSeed(12345);
t.GetMethod("ApplyNewSeed", f).Invoke(v, null);
t.GetMethod("EnterSlot", f).Invoke(v, new object[]{24, UnityEngine.Vector3.up});
return "seed=" + v.Run.Seed + " mode=" + v.Mode;
