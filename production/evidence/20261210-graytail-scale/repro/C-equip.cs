// 3) B 가 끝나고 몇 프레임 뒤 eval 로 실행: 나뭇가지 장착(F 키와 같은 경로).
var ic = UnityEngine.Object.FindFirstObjectByType<CUBE.Integrated.IntegratedCombatController>();
typeof(CUBE.Integrated.IntegratedCombatController).GetMethod("HandleInteractKey", System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(ic, null);
return "equipped attempt";
