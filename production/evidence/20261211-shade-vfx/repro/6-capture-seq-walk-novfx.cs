// 연속 캡처: 0.15초마다 8초 동안 게임 화면을 저장한다(에디터 갱신 콜백). WALK 가 참이면 그동안 주인공을 왼쪽(화면 기준 그늘 쪽)으로 걷게 한다.
// 결과: production/evidence/20261211-shade-vfx/seq-<NAME>/f###.png. 끝나면 콜백을 스스로 뗀다.
using UnityEngine;
if (!Application.isPlaying) return "STOP: not playing";
string NAME = "walk-novfx"; bool WALK = true;
Time.timeScale = 1f;
string dir = System.IO.Path.GetFullPath("production/evidence/20261211-shade-vfx/seq-" + NAME); System.IO.Directory.CreateDirectory(dir);
var e = Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>().ActiveExplorer;
float start = Time.realtimeSinceStartup, next = start, last = start; int n = 0;
UnityEditor.EditorApplication.CallbackFunction cb = null;
cb = () => {
  float now = Time.realtimeSinceStartup;
  if (WALK && Application.isPlaying) e.WalkWorld(new Vector2(-0.9f, 0.45f).normalized, 2.2f * (now - last));
  last = now;
  if (now >= next && Application.isPlaying) { ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(dir, $"f{n:000}.png")); n++; next += 0.15f; }
  if (now - start > 8f || !Application.isPlaying) UnityEditor.EditorApplication.update -= cb;
};
UnityEditor.EditorApplication.update += cb;
return "capturing " + dir;
