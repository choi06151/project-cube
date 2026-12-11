// F-v3-setup(v3 적용 + 주인공(272,2063)·바닥 무기·적 배치) 뒤에 한 번 더 eval: 가지 장착 → 구도 E → 시간 정지.
// 시간 정지(timeScale 0)로 구름 그림자 위상·적·낙엽이 A/B 사이에 움직이지 않는다. 촬영 뒤에는 반드시 Time.timeScale = 1 로 되돌린다.
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
var ic = UnityEngine.Object.FindFirstObjectByType<CUBE.Integrated.IntegratedCombatController>();
typeof(CUBE.Integrated.IntegratedCombatController).GetMethod("HandleInteractKey", System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(ic, null);
UnityEngine.Time.timeScale = 0f;
return "equipped, frozen";
