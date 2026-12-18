// T0 r2 상태 전환. 치환: setup = setup | off | on, 732.634644 1762.51733 2326 (setup 에서만)
// setup: 탐험자를 (u,v,feet)로 순간이동(r1 과 같은 호출). off: world.Cutaway=null(explorer._cutaway 는 유지). on: explorer._cutaway 를 world 에 복원.
using System.Reflection;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;
string MODE = "setup";
var w = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>();
var e = w.ActiveExplorer;
var fl = BindingFlags.NonPublic | BindingFlags.Instance;
object GetE(string n) => e.GetType().GetField(n, fl).GetValue(e);
var world = (DetailWorld)e.GetType().GetField("_world", fl).GetValue(e);
if (MODE == "setup")
{
    void Set(string name, object val) => e.GetType().GetField(name, fl).SetValue(e, val);
    float su = float.Parse("732.634644", System.Globalization.CultureInfo.InvariantCulture);
    float sv = float.Parse("1762.51733", System.Globalization.CultureInfo.InvariantCulture);
    int sf = int.Parse("2326");
    Set("_u", su); Set("_v", sv); Set("_feet", sf); Set("_shownFeet", (float)sf);
    e.OverrideViewHalfHeight(6.4f);
    e.GetType().GetMethod("TeleportMotor", fl).Invoke(e, new object[] { true });
    e.GetType().GetMethod("Place", fl).Invoke(e, null);
}
else if (MODE == "off") { world.Cutaway = null; }
else if (MODE == "on") { world.Cutaway = (CaveCutaway)GetE("_cutaway"); }
return new { MODE, frame = Time.frameCount, worldCutawayNull = world.Cutaway == null, explorerCutawayNull = GetE("_cutaway") == null, inCave = e.InCave };
