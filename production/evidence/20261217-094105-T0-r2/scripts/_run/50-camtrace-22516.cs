// T0 r2 H1: 카메라가 움직이는 원인 추적. 프레임마다(onBeforeRender, 렌더 직전) 카메라 포즈와 추적 내부값을 읽어 메모리에 쌓는다.
// 치환: dump = start | dump | stop, C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/evidence/20261217-094105-T0-r2/raw/observe-camtrace-unpinned-B.json(dump 때). 값이 바뀐 프레임 + 100프레임마다 한 줄만 적어 파일을 줄인다(생략된 프레임은 직전 값과 같다).
// 주의: onBeforeRender 시점은 게임의 LateUpdate 이후, URP beginCameraRendering(30-pin.cs 가 포즈를 되돌리는 곳) 이전이라 '게임이 정한 포즈'를 본다.
using System; using System.Collections.Generic; using System.IO; using System.Reflection; using System.Text;
using CUBE.WorldSelect; using UnityEngine;
string MODE = "dump"; string OUT = "C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/evidence/20261217-094105-T0-r2/raw/observe-camtrace-unpinned-B.json";
var inv = System.Globalization.CultureInfo.InvariantCulture; var fl = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
string F(double x) => x.ToString("R", inv); string V3(Vector3 p) => $"[{F(p.x)},{F(p.y)},{F(p.z)}]"; string Q4(Quaternion q) => $"[{F(q.x)},{F(q.y)},{F(q.z)},{F(q.w)}]";
if (MODE == "dump")
{
    var rows0 = AppDomain.CurrentDomain.GetData("t0r2.camrows") as List<string>;
    if (rows0 == null) return new { error = "not started" };
    File.WriteAllText(OUT, $"{{\"note\":\"changed-or-every-100th-frame\",\"count\":{rows0.Count},\"rows\":[{string.Join(",", rows0)}]}}", new UTF8Encoding(false));
    return new { rows = rows0.Count, frame = Time.frameCount };
}
if (AppDomain.CurrentDomain.GetData("t0r2.camhook") is UnityEngine.Events.UnityAction old) { Application.onBeforeRender -= old; AppDomain.CurrentDomain.SetData("t0r2.camhook", null); }
if (MODE == "stop") return new { stopped = true };
var view = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>(); var e = view.ActiveExplorer;
var rig = view.GetType().GetField("_cameraRig", fl).GetValue(view);
T G<T>(object o, string n) => (T)o.GetType().GetField(n, fl).GetValue(o);
var cam = Camera.main; var rows = new List<string>(); string prev = null; int sinceLast = 0;
AppDomain.CurrentDomain.SetData("t0r2.camrows", rows);
UnityEngine.Events.UnityAction hook = () =>
{
    string key = $"{V3(cam.transform.position)}{Q4(cam.transform.rotation)}";
    if (key == prev && ++sinceLast < 100) return;
    sinceLast = 0; prev = key;
    rows.Add($"{{\"f\":{Time.frameCount},\"t\":{F(Time.timeAsDouble)},\"pos\":{V3(cam.transform.position)},\"rot\":{Q4(cam.transform.rotation)},\"followFocus\":{V3(G<Vector3>(rig, "_followFocus"))},\"followVel\":{V3(G<Vector3>(rig, "_followVelocity"))},\"viewHalf\":{F(e.ViewHalfHeight)},\"cameraLift\":{F(G<float>(e, "_cameraLift"))},\"focus\":{V3(e.Focus)}}}");
};
AppDomain.CurrentDomain.SetData("t0r2.camhook", hook); Application.onBeforeRender += hook;
return new { started = true, frame = Time.frameCount };
