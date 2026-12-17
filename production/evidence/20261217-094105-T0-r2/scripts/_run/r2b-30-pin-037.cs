// T0 r2 H1: 카메라 고정 + 렌더 기록. 치환: ring = pin | unpin | ring, C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/evidence/20261217-094105-T0-r2/raw/r2b-A-entrance-natural-ring.json(ring 때 JSON 경로)
// pin  : 지금의 Camera.main 포즈를 기억하고, URP beginCameraRendering 에서 그 포즈로 되돌린 뒤 렌더에 쓰인 행렬·해상도를 링 버퍼(최근 64건)에 적는다.
// unpin: 훅 제거. ring: 링 버퍼를 파일로 저장. 게임 코드는 읽기만 한다(포즈를 되돌리는 것은 렌더 직전 한 번이며 다음 프레임에 게임이 다시 정한다).
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Text;
using UnityEngine; using UnityEngine.Rendering;
string MODE = "ring"; string OUT = "C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/evidence/20261217-094105-T0-r2/raw/r2b-A-entrance-natural-ring.json"; int SINCE = int.Parse("5018");
var inv = System.Globalization.CultureInfo.InvariantCulture;
string F(double x) => x.ToString("R", inv); string V3(Vector3 p) => $"[{F(p.x)},{F(p.y)},{F(p.z)}]"; string Q4(Quaternion q) => $"[{F(q.x)},{F(q.y)},{F(q.z)},{F(q.w)}]";
string M4(Matrix4x4 m) => "[" + string.Join(",", Enumerable.Range(0, 16).Select(i => F(m[i / 4, i % 4]))) + "]";
var oldHook = AppDomain.CurrentDomain.GetData("t0r2.pinhook") as Action<ScriptableRenderContext, Camera>;
if (MODE == "pin" || MODE == "unpin") { if (oldHook != null) { RenderPipelineManager.beginCameraRendering -= oldHook; AppDomain.CurrentDomain.SetData("t0r2.pinhook", null); AppDomain.CurrentDomain.SetData("t0r2.pin", null); } }
if (MODE == "pin")
{
    var cam = Camera.main; Vector3 pos = cam.transform.position; Quaternion rot = cam.transform.rotation;
    var ring = new List<string>(); long n = 0;
    Action<ScriptableRenderContext, Camera> hook = (ctx, c) =>
    {
        if (c != cam) return;
        Vector3 p0 = c.transform.position; Quaternion r0 = c.transform.rotation;
        c.transform.SetPositionAndRotation(pos, rot);
        var tt = c.targetTexture;
        ring.Add($"{{\"n\":{n++},\"frame\":{Time.frameCount},\"time\":{F(Time.timeAsDouble)},\"timeScale\":{F(Time.timeScale)},\"camera\":\"{c.name}\",\"posBefore\":{V3(p0)},\"rotBefore\":{Q4(r0)},\"pos\":{V3(c.transform.position)},\"rot\":{Q4(c.transform.rotation)},\"view\":{M4(c.worldToCameraMatrix)},\"proj\":{M4(c.projectionMatrix)},\"pixelW\":{c.pixelWidth},\"pixelH\":{c.pixelHeight},\"target\":\"{(tt != null ? tt.width + "x" + tt.height : "screen")}\",\"fov\":{F(c.fieldOfView)},\"ortho\":{(c.orthographic ? "true" : "false")}}}");
        if (ring.Count > 4000) ring.RemoveAt(0);
    };
    RenderPipelineManager.beginCameraRendering += hook;
    AppDomain.CurrentDomain.SetData("t0r2.pinhook", hook); AppDomain.CurrentDomain.SetData("t0r2.pin", ring);
    return new { pinned = true, frame = Time.frameCount, pos = V3(pos), rot = Q4(rot) };
}
if (MODE == "ring")
{
    var ring = AppDomain.CurrentDomain.GetData("t0r2.pin") as List<string>;
    if (ring == null) return new { error = "not pinned" };
    // SINCE 프레임 이후만. 평소 프레임(목표가 화면 크기와 같은 것)은 처음·마지막 2건만, 다른 크기로 그려진 렌더(캡처)는 전부 남긴다.
    var win = ring.Where(r => { int i = r.IndexOf("\"frame\":") + 8; int j = r.IndexOf(',', i); return int.Parse(r.Substring(i, j - i)) >= SINCE; }).ToList();
    var keep = new List<string>();
    for (int i = 0; i < win.Count; i++) { bool special = !win[i].Contains("\"target\":\"1920x1080\""); if (special || i < 2 || i >= win.Count - 2) keep.Add(win[i]); }
    File.WriteAllText(OUT, "{\"windowEntries\":" + win.Count + ",\"kept\":" + keep.Count + ",\"entries\":[" + string.Join(",", keep) + "]}", new UTF8Encoding(false));
    return new { windowEntries = win.Count, kept = keep.Count, frame = Time.frameCount };
}
return new { MODE, frame = Time.frameCount };
