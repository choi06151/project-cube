// CUBE T1 전 진단(검증 전용, 기준선 아님): localToWorld 직렬화 순서(행 우선 m00,m01,m02,m03,m10,…)가 Unity 의 실제 변환과 일치하는지 독립 확인한다.
// 변환된 벡터(TransformVector/TransformPoint)가 배열에서 읽은 열과 같아야 한다. 게임 상태를 바꾸지 않는다. 인자: AppDomain "t1pre.args" 의 out.
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Reflection; using System.Text; using CUBE.World; using CUBE.WorldSelect; using UnityEngine;
var inv = System.Globalization.CultureInfo.InvariantCulture; var any = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
string OUT = ""; foreach (var part in (AppDomain.CurrentDomain.GetData("t1pre.args") as string ?? "").Split(';')) { int ix = part.IndexOf('='); if (ix > 0 && part.Substring(0, ix) == "out") OUT = part.Substring(ix + 1); }
var view = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>(); var e = view.ActiveExplorer;
object Get(object o, string n) => o.GetType().GetField(n, any).GetValue(o);
var world = (DetailWorld)Get(e, "_world"); var chunks = (Dictionary<Vector2Int, GameObject>)Get(world, "_chunks"); var player = (Transform)Get(e, "_player");
string F(float x) => x.ToString("R", inv); string V(Vector3 p) => $"[{F(p.x)},{F(p.y)},{F(p.z)}]";
string Row(Matrix4x4 m) => "[" + string.Join(",", Enumerable.Range(0, 16).Select(i => F(m[i / 4, i % 4]))) + "]";
var sb = new StringBuilder("{\"objects\":[");
var objs = new List<(string name, Transform t)> { ("chunk:" + chunks.Keys.OrderBy(k => k.x).ThenBy(k => k.y).First(), chunks[chunks.Keys.OrderBy(k => k.x).ThenBy(k => k.y).First()].transform), ("player", player), ("worldRoot", (Transform)Get(world, "_root")) };
var colRoot = Get(world, "_collisionRoot") as Transform; if (colRoot != null) objs.Add(("collisionRoot", colRoot));
bool first = true; bool allOk = true;
foreach (var (name, t) in objs)
{
    var m = t.localToWorldMatrix; var a = Enumerable.Range(0, 16).Select(i => m[i / 4, i % 4]).ToArray();
    // 행 우선 가정: 열 c 의 성분 = a[0*4+c], a[1*4+c], a[2*4+c]
    Vector3 col0 = new Vector3(a[0], a[4], a[8]), col1 = new Vector3(a[1], a[5], a[9]), col2 = new Vector3(a[2], a[6], a[10]), col3 = new Vector3(a[3], a[7], a[11]);
    bool okR = (t.TransformVector(Vector3.right) - col0).magnitude < 1e-4f, okU = (t.TransformVector(Vector3.up) - col1).magnitude < 1e-4f, okF = (t.TransformVector(Vector3.forward) - col2).magnitude < 1e-4f, okT = (t.TransformPoint(Vector3.zero) - col3).magnitude < 1e-3f;
    allOk &= okR && okU && okF && okT;
    if (!first) sb.Append(","); first = false;
    sb.Append($"{{\"name\":\"{name}\",\"rowMajor\":{Row(m)},\"position\":{V(t.position)},\"euler\":{V(t.rotation.eulerAngles)},\"lossyScale\":{V(t.lossyScale)},\"transformRight\":{V(t.TransformVector(Vector3.right))},\"transformUp\":{V(t.TransformVector(Vector3.up))},\"transformForward\":{V(t.TransformVector(Vector3.forward))},\"transformOrigin\":{V(t.TransformPoint(Vector3.zero))},\"matchRight\":{okR.ToString().ToLower()},\"matchUp\":{okU.ToString().ToLower()},\"matchForward\":{okF.ToString().ToLower()},\"matchOrigin\":{okT.ToString().ToLower()}}}");
}
sb.Append($"],\"allRowMajorColumnsMatch\":{allOk.ToString().ToLower()}}}");
File.WriteAllText(OUT, sb.ToString(), new UTF8Encoding(false));
return new { allOk };
