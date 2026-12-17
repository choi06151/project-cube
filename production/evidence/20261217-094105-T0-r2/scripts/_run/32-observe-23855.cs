// T0 r2 H1: 관찰 전용 렌더 기록(포즈를 덮어쓰지 않는다). 치환: dump = start | dump | stop, C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/evidence/20261217-094105-T0-r2/raw/observe-unpinned-B.json
// 메인 카메라가 URP 에서 그려지기 시작하는 순간(beginCameraRendering)의 포즈·행렬을 프레임마다 적는다. 50-camtrace.cs(onBeforeRender 시점)와 같은 프레임끼리 비교한다.
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Text; using UnityEngine; using UnityEngine.Rendering;
string MODE = "dump"; string OUT = "C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/evidence/20261217-094105-T0-r2/raw/observe-unpinned-B.json";
var inv = System.Globalization.CultureInfo.InvariantCulture;
string F(double x) => x.ToString("R", inv); string V3(Vector3 p) => $"[{F(p.x)},{F(p.y)},{F(p.z)}]";
if (AppDomain.CurrentDomain.GetData("t0r2.obshook") is Action<ScriptableRenderContext, Camera> old) { RenderPipelineManager.beginCameraRendering -= old; AppDomain.CurrentDomain.SetData("t0r2.obshook", null); }
if (MODE == "dump") { var r = AppDomain.CurrentDomain.GetData("t0r2.obsrows") as List<string>; if (r == null) return new { error = "not started" }; File.WriteAllText(OUT, "{\"rows\":[" + string.Join(",", r) + "]}", new UTF8Encoding(false)); return new { rows = r.Count }; }
if (MODE == "stop") return new { stopped = true };
var cam = Camera.main; var rows = new List<string>(); AppDomain.CurrentDomain.SetData("t0r2.obsrows", rows);
Action<ScriptableRenderContext, Camera> hook = (ctx, c) =>
{
    if (c != cam) return;
    rows.Add($"{{\"f\":{Time.frameCount},\"ts\":{F(Time.timeScale)},\"pos\":{V3(c.transform.position)},\"target\":\"{(c.targetTexture != null ? c.targetTexture.width + "x" + c.targetTexture.height : "screen")}\"}}");
    if (rows.Count > 20000) rows.RemoveAt(0);
};
RenderPipelineManager.beginCameraRendering += hook; AppDomain.CurrentDomain.SetData("t0r2.obshook", hook);
return new { started = true, frame = Time.frameCount };
