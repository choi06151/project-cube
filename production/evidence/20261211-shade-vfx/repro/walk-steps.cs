// 6-capture-seq-walk 과 같은 방향·속도로 3.2초 걸은 자리로 순간 이동(캡처 없이 문제 프레임 재현).
using UnityEngine;
if (!Application.isPlaying) return "STOP: not playing";
var e = Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>().ActiveExplorer;
for (int i = 0; i < 64; i++) e.WalkWorld(new Vector2(-0.9f, 0.45f).normalized, 2.2f * 0.05f);
return "focus=" + e.Focus;
