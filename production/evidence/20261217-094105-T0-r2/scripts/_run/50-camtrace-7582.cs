// T0 r2 H1: 카메라가 움직이는 원인 추적. 프레임마다(onBeforeRender) 카메라 포즈와 추적 내부값을 적는다. 치환: C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/evidence/20261217-094105-T0-r2/raw/camtrace-after-setup-dev.json, 12000
using System; using System.IO; using System.Linq; using System.Reflection; using System.Text;
using CUBE.WorldSelect; using UnityEngine;
string OUT = "C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/evidence/20261217-094105-T0-r2/raw/camtrace-after-setup-dev.json"; int FRAMES = int.Parse("12000");
var inv = System.Globalization.CultureInfo.InvariantCulture; var fl = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
string F(double x) => x.ToString("R", inv); string V3(Vector3 p) => $"[{F(p.x)},{F(p.y)},{F(p.z)}]"; string Q4(Quaternion q) => $"[{F(q.x)},{F(q.y)},{F(q.z)},{F(q.w)}]";
if (AppDomain.CurrentDomain.GetData("t0r2.camhook") is UnityEngine.Events.UnityAction old) Application.onBeforeRender -= old;
var view = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>(); var e = view.ActiveExplorer;
var rig = view.GetType().GetField("_cameraRig", fl).GetValue(view); var rt = rig.GetType();
T G<T>(object o, string n) { var f = o.GetType().GetField(n, fl); return (T)f.GetValue(o); }
var cam = Camera.main; var rows = new StringBuilder(); int n = 0; bool done = false; int start = Time.frameCount;
UnityEngine.Events.UnityAction hook = null;
hook = () =>
{
    if (done) return;
    rows.Append($"{{\"f\":{Time.frameCount},\"t\":{F(Time.timeAsDouble)},\"dt\":{F(Time.deltaTime)},\"pos\":{V3(cam.transform.position)},\"rot\":{Q4(cam.transform.rotation)},\"fov\":{F(cam.fieldOfView)},");
    rows.Append($"\"followFocus\":{V3(G<Vector3>(rig, "_followFocus"))},\"followVel\":{V3(G<Vector3>(rig, "_followVelocity"))},\"detailRot\":{Q4(G<Quaternion>(rig, "_detailRotation"))},\"yaw\":{F(G<float>(rig, "_yaw"))},");
    rows.Append($"\"viewHalf\":{F(e.ViewHalfHeight)},\"cameraLift\":{F(G<float>(e, "_cameraLift"))},\"liftResidual\":{F(G<float>(e, "_cameraLiftResidual"))},\"groundLift\":{F(G<float>(e, "_groundLift"))},\"shownFeet\":{F(G<float>(e, "_shownFeet"))},\"focus\":{V3(e.Focus)}}},");
    if (++n >= FRAMES)
    {
        done = true; Application.onBeforeRender -= hook;
        File.WriteAllText(OUT, $"{{\"startFrame\":{start},\"rows\":[{rows.ToString().TrimEnd(',')}]}}", new UTF8Encoding(false));
    }
};
AppDomain.CurrentDomain.SetData("t0r2.camhook", hook); Application.onBeforeRender += hook;
return new { started = true, start, FRAMES };
