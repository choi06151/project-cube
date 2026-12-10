// (중간에서 멈춰 캡처) 경사로 중턱까지만 걷는다(240프레임).
using UnityEngine;
var v = Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>(); var e = v.ActiveExplorer;
var ic = Object.FindFirstObjectByType<CUBE.Integrated.IntegratedCombatController>();
var bf = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var pl = (CUBE.Integrated.DetailPlayer)typeof(CUBE.Integrated.IntegratedCombatController).GetField("_player", bf).GetValue(ic);
Vector3 g; e.TrySurfaceGroundPoint(268, 2063, out g); e.TrySetPosition(g); pl.Reset(e.Focus);
var cam = Camera.main; var sb = new System.Text.StringBuilder();
float maxAbs = 0f; float maxStep = 0f; float prevY = pl.Position.y; int blocked = 0; Vector3 prev = pl.Position;
for (int i = 0; i <= 240; i++) {
  pl.Tick(new CUBE.Player.PlayerInput{ MoveX = 1f }, 1f/60f, e, cam);
  Vector3 p = pl.Position; Vector3 s = e.SnapToGround(p);
  float d = p.y - s.y; maxAbs = Mathf.Max(maxAbs, Mathf.Abs(d)); maxStep = Mathf.Max(maxStep, Mathf.Abs(p.y - prevY)); prevY = p.y;
  if ((p - prev).sqrMagnitude < 1e-8f) blocked++; prev = p;
  if (i % 60 == 0) sb.AppendLine("f" + i + " pos=" + p.ToString("F2") + " groundY=" + s.y.ToString("F2") + " delta=" + d.ToString("F3") + " focusY=" + e.Focus.y.ToString("F2"));
}
sb.AppendLine("maxAbsDelta=" + maxAbs.ToString("F3") + " maxFrameYStep=" + maxStep.ToString("F3") + " stillFrames=" + blocked);
return sb.ToString();
