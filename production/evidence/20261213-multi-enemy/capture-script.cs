var fl = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance;
UnityEngine.Application.runInBackground = true;
var w = UnityEngine.Object.FindFirstObjectByType<CUBE.Workshop.CombatWorkshop>(); w.PanelOpen=false;
var inv = System.Globalization.CultureInfo.InvariantCulture;
var place = System.IO.File.ReadAllLines("Temp/stage-place.txt");
var offs = new System.Collections.Generic.List<UnityEngine.Vector2>();
for (int gi = 0; gi < place.Length; gi++) { var en = place[gi].Trim().Split(' '); if (en.Length < 3) continue; if (offs.Count == 0) w.ReplaceEnemies(en[0], 1, 0); else w.AddEnemies(en[0], 1, 0); offs.Add(new UnityEngine.Vector2(float.Parse(en[1], inv), float.Parse(en[2], inv))); }
var s = w.GetType().GetProperty("Session", fl).GetValue(w);
string id = System.IO.File.ReadAllText("Temp/stage-weapon.txt").Trim();
w.EquipNow(id);
var book = (CUBE.Combat.WeaponProgressBook)s.GetType().GetProperty("Progress", fl).GetValue(s);
var prog = book.Of(id);
var cfg = System.IO.File.ReadAllText("Temp/stage-cfg.txt").Trim().Split(' '); var stg = (CUBE.Combat.WeaponStage)System.Enum.Parse(typeof(CUBE.Combat.WeaponStage), cfg[0]); int clicks = int.Parse(cfg[1]); int hold = int.Parse(cfg[2]); int gap = cfg.Length > 3 ? int.Parse(cfg[3]) : 35;
prog.GetType().GetProperty("Stage", fl).SetValue(prog, stg);
var player = s.GetType().GetProperty("Player", fl).GetValue(s);
var ppos = (UnityEngine.Vector3)player.GetType().GetProperty("Position", fl).GetValue(player);
var enemies = s.GetType().GetProperty("Enemies", fl).GetValue(s);
var entries = (System.Collections.IEnumerable)enemies.GetType().GetProperty("Entries", fl).GetValue(enemies);
UnityEngine.Vector3 sum = UnityEngine.Vector3.zero; int n = 0;
foreach (var e in entries)
{
  var actor = e.GetType().GetField("Actor", fl)?.GetValue(e) ?? e.GetType().GetProperty("Actor", fl)?.GetValue(e);
  if (actor == null) continue;
  var brain = (CUBE.Combat.EnemyBrain)actor.GetType().GetProperty("Brain", fl).GetValue(actor);
  if (n < offs.Count) { var g = ppos + new UnityEngine.Vector3(offs[n].x, 0f, offs[n].y); brain.ApplyPush(new CUBE.Combat.CombatVector(g.x - brain.Position.X, g.z - brain.Position.Z)); if (System.IO.File.Exists("Temp/stage-root.txt")) brain.Status.ApplyRoot(6f); }
  sum += new UnityEngine.Vector3(brain.Position.X, ppos.y, brain.Position.Z); n++;
}
var aimTxt = System.IO.File.ReadAllText("Temp/stage-aim.txt").Trim().Split(' ');
var best = ppos + new UnityEngine.Vector3(float.Parse(aimTxt[0], inv), 0f, float.Parse(aimTxt[1], inv));
var screen = UnityEngine.Camera.main.WorldToScreenPoint(best);
var m = UnityEngine.InputSystem.Mouse.current;
var at = new UnityEngine.Vector2(screen.x, screen.y);
string tag = System.IO.File.ReadAllText("Temp/stage-tag.txt").Trim();
var mk = System.IO.File.ReadAllText("Temp/stage-marks.txt").Trim().Split(' '); float[] marks = new float[mk.Length]; for (int i = 0; i < mk.Length; i++) marks[i] = float.Parse(mk[i], System.Globalization.CultureInfo.InvariantCulture);
int f=UnityEngine.Time.frameCount; float clickAt=-1f; int last=-1; int shots=0; System.Action b=null; b=()=>{
  int k = UnityEngine.Time.frameCount - f; if (k == last) return; last = k;
  if (k == 2) UnityEngine.InputSystem.InputSystem.QueueStateEvent(m, new UnityEngine.InputSystem.LowLevel.MouseState{ position = at });
  if (k == 6) UnityEngine.ScreenCapture.CaptureScreenshot($"production/evidence/20261213-multi-enemy/{tag}-0.png");
  for (int c = 0; c < clicks; c++) { int down = 8 + c * gap;
    if (k == down) UnityEngine.InputSystem.InputSystem.QueueStateEvent(m, new UnityEngine.InputSystem.LowLevel.MouseState{ position = at }.WithButton(UnityEngine.InputSystem.LowLevel.MouseButton.Left, true));
    if (k == down + hold) UnityEngine.InputSystem.InputSystem.QueueStateEvent(m, new UnityEngine.InputSystem.LowLevel.MouseState{ position = at }); }
  if (k == 8 + (clicks - 1) * gap) clickAt = UnityEngine.Time.unscaledTime;
  if (clickAt >= 0f && shots < marks.Length && UnityEngine.Time.unscaledTime - clickAt >= marks[shots]) { shots++; UnityEngine.ScreenCapture.CaptureScreenshot($"production/evidence/20261213-multi-enemy/{tag}-{shots}.png"); }
  if (shots >= marks.Length) UnityEngine.InputSystem.InputSystem.onBeforeUpdate-=b; };
UnityEngine.InputSystem.InputSystem.onBeforeUpdate+=b;
return $"ok enemies={n} dist={(best-ppos).magnitude:0.0} screen={screen}";
