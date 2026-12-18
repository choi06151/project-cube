// CUBE T1 전 충돌 수집기 v1 (검증 전용). 정본: docs/architecture-v2-a1-r2.md §3.4.1·§5.7.1 G7·§5.7.2.
// 게임 코드·씬·설정은 읽기 전용 리플렉션으로만 읽는다. 상태를 바꾸는 호출은 게임의 공개 메서드 ClearCollision()·UpdateCollision(...)뿐이다
// (mode=force 일 때만). 이 파일에는 치환 토큰이 없다: 파일 SHA-256 이 실행된 바이트의 SHA-256 이다. 인자는 AppDomain 데이터 "t1pre.args" 로 받는다.
// 인자 형식: "키=값;키=값". 키: out(출력 JSON 경로), label, point, session, cycle, mode(observe|force), expectFace, expectSeed, expectSlot, sha(드라이버가 계산한 이 파일의 SHA-256), dumpDir(선택).
// 충돌 수집 세션은 1회용이다: mode=force 는 ClearCollision→UpdateCollision 으로 실제 충돌 캐시를 바꾼다(되돌릴 수 없음).
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

var inv = System.Globalization.CultureInfo.InvariantCulture;
var any = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
var anyStatic = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static;
var A = new Dictionary<string, string>();
foreach (var part in (AppDomain.CurrentDomain.GetData("t1pre.args") as string ?? "").Split(';'))
{
    int ix = part.IndexOf('=');
    if (ix > 0) A[part.Substring(0, ix)] = part.Substring(ix + 1);
}
string Arg(string k) => A.TryGetValue(k, out var v) ? v : "";
string OUT = Arg("out");
string MODE = Arg("mode");
if (string.IsNullOrEmpty(OUT) || (MODE != "observe" && MODE != "force")) return new { error = "args: out/mode 필요", args = string.Join(";", A.Select(kv => kv.Key + "=" + kv.Value)) };

string Q(string s) => "\"" + (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
string B(bool b) => b ? "true" : "false";
string F32(float x) => float.IsNaN(x) ? "\"NaN\"" : float.IsPositiveInfinity(x) ? "\"Infinity\"" : float.IsNegativeInfinity(x) ? "\"-Infinity\"" : x.ToString("R", inv);
string F64(double x) => double.IsNaN(x) ? "\"NaN\"" : double.IsPositiveInfinity(x) ? "\"Infinity\"" : double.IsNegativeInfinity(x) ? "\"-Infinity\"" : x.ToString("R", inv);
string Mark(string reason) => "{\"status\":\"notCollected\",\"reason\":" + Q(reason) + "}";
string M16(Matrix4x4 m) => "[" + string.Join(",", Enumerable.Range(0, 16).Select(i => F32(m[i / 4, i % 4]))) + "]";   // 행 우선 m00,m01,m02,m03,m10,…,m33 (정본 §5.7.2 부속 정의)
string StrArr(IEnumerable<string> xs) => "[" + string.Join(",", xs.Select(Q)) + "]";

var errors = new List<string>();
object Fld(object o, string name)
{
    if (o == null) { errors.Add($"{name}: 대상 null"); return null; }
    var f = o.GetType().GetField(name, any);
    if (f == null) { errors.Add($"{o.GetType().Name}.{name}: 필드 없음"); return null; }
    return f.GetValue(o);
}
object Prop(object o, string name)
{
    if (o == null) { errors.Add($"{name}: 대상 null"); return null; }
    var p = o.GetType().GetProperty(name, any);
    if (p == null) { errors.Add($"{o.GetType().Name}.{name}: 속성 없음"); return null; }
    return p.GetValue(o);
}

// ---- B1: 접근 경로(읽기 전용 리플렉션) ----
var view = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>();
if (view == null) errors.Add("WorldSelectView 없음");
var e = view != null ? view.ActiveExplorer : null;
if (view != null && e == null) errors.Add("ActiveExplorer 없음");
var world = e != null ? Fld(e, "_world") as DetailWorld : null;
if (e != null && world == null) errors.Add("SlotExplorer._world 해석 실패");
var surface = e != null ? Fld(e, "_surface") as DetailSurface : null;
var registry = world != null ? Fld(world, "_collision") as IDictionary : null;
if (world != null && registry == null) errors.Add("DetailWorld._collision 해석 실패");
var worldRoot = world != null ? Fld(world, "_root") as Transform : null;
Func<Transform> colRootNow = () => world != null ? Fld(world, "_collisionRoot") as Transform : null;
var constants = new Dictionary<string, int>();
foreach (var cn in new[] { "CaveCollisionDepth", "CaveCollisionBucket", "SurfaceCollisionRadius", "CaveCollisionRadius", "ChunkSize", "Refine" })
{
    var cf = typeof(DetailWorld).GetField(cn, anyStatic);
    if (cf == null) errors.Add($"DetailWorld.{cn}: 상수 없음"); else constants[cn] = Convert.ToInt32(cf.GetRawConstantValue());
}
bool accessOk = errors.Count == 0 && e != null && world != null && surface != null && registry != null && worldRoot != null;

if (!accessOk)
{
    var failJson = "{\"schema\":\"collision-raw/1\",\"label\":" + Q(Arg("label")) + ",\"mode\":" + Q(MODE) + ",\"collector\":{\"sha\":" + Q(Arg("sha")) + "},\"access\":{\"ok\":false,\"errors\":" + StrArr(errors) + "}}";
    File.WriteAllText(OUT, failJson, new UTF8Encoding(false));
    return new { ok = false, errors };
}

// ---- 상태 ----
float u = (float)Fld(e, "_u"), v = (float)Fld(e, "_v"); int feet = (int)Fld(e, "_feet"); bool covered = (bool)Fld(e, "_cave").GetType().GetProperty("InCaveSpace").GetValue(Fld(e, "_cave"));
Int3 fn = e.FaceNormal; string faceId = $"{fn.X},{fn.Y},{fn.Z}";
int seed = view.Run.Seed, slot = e.StandingSlotId, width = surface.Width;
int chunkSize = constants["ChunkSize"];
int radius = covered ? constants["CaveCollisionRadius"] : constants["SurfaceCollisionRadius"];
int last = (width - 1) / chunkSize;
int cu = Mathf.Clamp(Mathf.FloorToInt(u / chunkSize), 0, last), cv = Mathf.Clamp(Mathf.FloorToInt(v / chunkSize), 0, last);
var formula = new List<string>();
for (int x = Mathf.Max(0, cu - radius); x <= Mathf.Min(last, cu + radius); x++)
    for (int z = Mathf.Max(0, cv - radius); z <= Mathf.Min(last, cv + radius); z++) formula.Add($"{x},{z}");
int wantedLow = covered ? Mathf.Max(0, ((feet - constants["CaveCollisionDepth"]) / constants["CaveCollisionBucket"]) * constants["CaveCollisionBucket"]) : -1;   // 게임 생성식(소스 상수 읽기): 정보용

// ---- 해시(정본 §5.7.2) ----
ulong OFFSET = 1469598103934665603UL, PRIME = 1099511628211UL;
ulong Mix(ulong h, ulong x) { unchecked { return (h ^ x) * PRIME; } }
ulong Sx(int i) { unchecked { return (ulong)(long)i; } }          // (ulong)int: 부호 확장
ulong Zx(uint i) { return (ulong)i; }                              // UInt32 영 확장
string MeshLocalHash(Vector3[] vs, int[][] idx, int indexCount)
{
    ulong h = Mix(Mix(OFFSET, Zx((uint)vs.Length)), Zx((uint)indexCount));
    foreach (var p in vs) { h = Mix(h, Sx(BitConverter.SingleToInt32Bits(p.x))); h = Mix(h, Sx(BitConverter.SingleToInt32Bits(p.y))); h = Mix(h, Sx(BitConverter.SingleToInt32Bits(p.z))); }
    foreach (var sub in idx) foreach (var i in sub) h = Mix(h, Zx((uint)i));
    return h.ToString("X16");
}

string RowFor(string key, GameObject go, object entry)
{
    var sb = new StringBuilder();
    var errs = new List<string>();
    sb.Append("{\"faceId\":" + Q(faceId) + ",\"key\":" + Q(key));
    sb.Append(",\"count\":@COUNT@");
    var col = go != null ? go.GetComponent<MeshCollider>() : null;
    sb.Append(",\"hasCollider\":" + B(col != null));
    if (go != null) sb.Append(",\"objectName\":" + Q(go.name) + ",\"layer\":" + go.layer + ",\"activeInHierarchy\":" + B(go.activeInHierarchy));
    // 빌드 인자(CollisionChunk.Full/Low)는 비공개 → 읽기 전용 리플렉션
    object full = entry != null ? entry.GetType().GetField("Full", any).GetValue(entry) : null;
    object low = entry != null ? entry.GetType().GetField("Low", any).GetValue(entry) : null;
    sb.Append(",\"full\":" + (full is bool fb ? B(fb) : Mark("레지스트리 항목 없음")));
    sb.Append(",\"low\":" + (low is int li ? li.ToString(inv) : Mark("레지스트리 항목 없음")));
    sb.Append(",\"undergroundArg\":" + (MODE == "force" ? B(covered) : Mark("mode=observe: 호출 인자 없음")));
    if (col != null)
    {
        Mesh mesh = col.sharedMesh;
        sb.Append(",\"sharedMesh\":" + (mesh != null ? "\"ok\"" : "\"null\""));
        if (mesh != null)
        {
            bool readable = mesh.isReadable;
            sb.Append(",\"readable\":" + B(readable));
            sb.Append(",\"vertexCount\":" + mesh.vertexCount);
            int subCount = mesh.subMeshCount; long idxCount = 0;
            for (int s = 0; s < subCount; s++) idxCount += (long)mesh.GetIndexCount(s);
            sb.Append(",\"indexCount\":" + idxCount + ",\"subMeshCount\":" + subCount + ",\"indexFormat\":" + Q(mesh.indexFormat.ToString()));
            if (readable)
            {
                var vs = mesh.vertices; var idx = new int[subCount][];
                for (int s = 0; s < subCount; s++) idx[s] = mesh.GetIndices(s);
                sb.Append(",\"meshLocalHash\":\"" + MeshLocalHash(vs, idx, (int)idxCount) + "\"");
                sb.Append(",\"indexCountMod3\":" + (idxCount % 3));
                var reg = entry != null ? entry.GetType().GetField("Mesh", any).GetValue(entry) as Mesh : null;
                sb.Append(",\"registryMeshSame\":" + B(reg != null && object.ReferenceEquals(reg, mesh)));
                if (!string.IsNullOrEmpty(Arg("dumpDir")) && A.ContainsKey("dumpDir"))
                {
                    var path = Path.Combine(Arg("dumpDir"), $"mesh-{Arg("point")}-{Arg("session")}-c{Arg("cycle")}-{key.Replace(',', '_')}.bin");
                    using (var bw = new BinaryWriter(File.Create(path)))
                    {
                        bw.Write(vs.Length); bw.Write((int)idxCount);
                        foreach (var p in vs) { bw.Write(BitConverter.SingleToInt32Bits(p.x)); bw.Write(BitConverter.SingleToInt32Bits(p.y)); bw.Write(BitConverter.SingleToInt32Bits(p.z)); }
                        foreach (var sub in idx) foreach (var i in sub) bw.Write((uint)i);
                    }
                    sb.Append(",\"dump\":" + Q(Path.GetFileName(path)));
                }
            }
            else sb.Append(",\"meshLocalHash\":" + Mark("mesh.isReadable=false: 정점·인덱스를 읽을 수 없음"));
        }
    }
    sb.Append(",\"localToWorld\":" + (go != null ? M16(go.transform.localToWorldMatrix) : Mark("객체 없음")));
    sb.Append("}");
    return sb.ToString();
}

var colRoot0 = colRootNow();
var pre = new HashSet<int>();
if (colRoot0 != null) foreach (Transform child in colRoot0) pre.Add(child.gameObject.GetInstanceID());

// 자연 상태(수집 전, 읽기 전용)
string NaturalJson()
{
    var sb = new StringBuilder();
    sb.Append("{\"chunkCount\":" + world.CollisionChunkCount + ",\"builds\":" + world.CollisionBuilds + ",\"registryCount\":" + registry.Count + ",\"rootChildren\":" + pre.Count + ",\"entries\":[");
    bool first = true;
    var ks = new List<(int x, int z, object entry)>();
    foreach (DictionaryEntry de in registry) { var k = (Vector2Int)de.Key; ks.Add((k.x, k.y, de.Value)); }
    foreach (var t in ks.OrderBy(t => t.x).ThenBy(t => t.z))
    {
        if (!first) sb.Append(",");
        first = false;
        var go = t.entry.GetType().GetField("Object", any).GetValue(t.entry) as GameObject;
        sb.Append(RowFor($"{t.x},{t.z}", go, t.entry).Replace("@COUNT@", "1"));
    }
    sb.Append("]}");
    return sb.ToString();
}

var json = new StringBuilder(1 << 16);
json.Append("{\"schema\":\"collision-raw/1\",\"label\":" + Q(Arg("label")) + ",\"point\":" + Q(Arg("point")) + ",\"session\":" + Q(Arg("session")) + ",\"cycle\":" + Q(Arg("cycle")) + ",\"mode\":" + Q(MODE) + ",");
json.Append("\"collector\":{\"file\":\"collision-collector.cs\",\"sha\":" + Q(Arg("sha")) + "},");
json.Append("\"env\":{\"unityVersion\":" + Q(Application.unityVersion) + ",\"isPlaying\":" + B(Application.isPlaying) + ",\"timeScale\":" + F32(Time.timeScale) + ",\"frameStart\":" + Time.frameCount + "},");
json.Append("\"state\":{\"seed\":" + seed + ",\"slot\":" + slot + ",\"faceId\":" + Q(faceId) + ",\"u\":" + F32(u) + ",\"v\":" + F32(v) + ",\"feet\":" + feet + ",\"covered\":" + B(covered) + ",\"width\":" + width + ",\"centerKey\":\"" + cu + "," + cv + "\"},");
json.Append("\"gameConstants\":{" + string.Join(",", constants.Select(kv => Q(kv.Key) + ":" + kv.Value)) + "},");
json.Append("\"derived\":{\"radius\":" + radius + ",\"last\":" + last + ",\"wantedLowFromSource\":" + wantedLow + "},");
json.Append("\"worldRootLocalToWorld\":" + M16(worldRoot.localToWorldMatrix) + ",\"collisionRootLocalToWorld\":" + (colRoot0 != null ? M16(colRoot0.localToWorldMatrix) : Mark("충돌 루트 아직 없음")) + ",");
json.Append("\"natural\":" + NaturalJson());

if (MODE == "observe")
{
    json.Append(",\"access\":{\"ok\":true,\"errors\":[]}}");
    File.WriteAllText(OUT, json.ToString(), new UTF8Encoding(false));
    return new { ok = true, mode = MODE, natural = world.CollisionChunkCount, registry = registry.Count };
}

// ---- force: Clear → Update → 수집 (한 프레임 안에서, 게임 강제 경로 인자 budget=64, ms=0) ----
bool matches = faceId == Arg("expectFace") && seed.ToString() == Arg("expectSeed") && slot.ToString() == Arg("expectSlot") && object.ReferenceEquals(view.ActiveExplorer, e);
int frame0 = Time.frameCount;
world.ClearCollision();
int countAfterClear = world.CollisionChunkCount, registryAfterClear = registry.Count, buildsAfterClear = world.CollisionBuilds;
var colRootMid = colRootNow();
int childrenAfterClear = colRootMid != null ? colRootMid.childCount : 0;
bool updateReturned = false; string updateError = "";
int buildsBefore = world.CollisionBuilds; double msBefore = world.CollisionBuildMilliseconds;
var sw = System.Diagnostics.Stopwatch.StartNew();
try { world.UpdateCollision(u, v, covered, feet, 64, 0f); updateReturned = true; }
catch (Exception ex) { updateError = ex.GetType().Name + ": " + ex.Message; }
sw.Stop();
int chunkCount = world.CollisionChunkCount, buildsDelta = world.CollisionBuilds - buildsBefore, registryCount = registry.Count;
double buildMs = world.CollisionBuildMilliseconds - msBefore;
int frame1 = Time.frameCount;

// 수집 대상: Clear 전 자식 집합(pre)에 없는 것만(Destroy 는 프레임 끝까지 미룬다)
var colRoot1 = colRootNow();
var fresh = new Dictionary<string, List<GameObject>>();
int preStill = 0;
if (colRoot1 != null)
    foreach (Transform child in colRoot1)
    {
        if (pre.Contains(child.gameObject.GetInstanceID())) { preStill++; continue; }
        var nm = child.gameObject.name; string key = nm.StartsWith("Collision ") ? nm.Substring("Collision ".Length) : nm;
        if (!fresh.TryGetValue(key, out var lst)) fresh[key] = lst = new List<GameObject>();
        lst.Add(child.gameObject);
    }
var entries = new Dictionary<string, object>();
foreach (DictionaryEntry de in registry) { var k = (Vector2Int)de.Key; entries[$"{k.x},{k.y}"] = de.Value; }
var allKeys = new SortedSet<string>(entries.Keys.Concat(fresh.Keys), Comparer<string>.Create((a, b) =>
{
    var pa = a.Split(','); var pb = b.Split(',');
    int ca = int.TryParse(pa[0], out var ax) ? ax : int.MaxValue; int cb = int.TryParse(pb[0], out var bx) ? bx : int.MaxValue;
    if (ca != cb) return ca.CompareTo(cb);
    int za = pa.Length > 1 && int.TryParse(pa[1], out var az) ? az : int.MaxValue; int zb = pb.Length > 1 && int.TryParse(pb[1], out var bz) ? bz : int.MaxValue;
    return za != zb ? za.CompareTo(zb) : string.CompareOrdinal(a, b);
}));
var rows = new List<string>();
foreach (var key in allKeys)
{
    entries.TryGetValue(key, out var entry);
    fresh.TryGetValue(key, out var objs);
    GameObject go = null;
    if (entry != null) go = entry.GetType().GetField("Object", any).GetValue(entry) as GameObject;
    if (go == null && objs != null && objs.Count > 0) go = objs[0];
    int cnt = objs != null ? objs.Count : 0;
    rows.Add(RowFor(key, go, entry).Replace("@COUNT@", cnt.ToString(inv)));
}

json.Append(",\"access\":{\"ok\":true,\"errors\":[]},");
json.Append("\"args\":{\"underground\":" + B(covered) + ",\"budget\":64,\"ms\":0},");
json.Append("\"expected\":{\"faceId\":" + Q(faceId) + ",\"underground\":" + B(covered) + ",\"formulaKeys\":" + StrArr(formula) + "},");
json.Append("\"world\":{\"matchesExpected\":" + B(matches) + ",\"faceId\":" + Q(faceId) + ",\"expectFace\":" + Q(Arg("expectFace")) + ",\"seed\":" + seed + ",\"slot\":" + slot + "},");
json.Append("\"clearPost\":{\"countAfterClear\":" + countAfterClear + ",\"registryAfterClear\":" + registryAfterClear + ",\"buildsAfterClear\":" + buildsAfterClear + ",\"rootChildrenAfterClear\":" + childrenAfterClear + ",\"preChildren\":" + pre.Count + "},");
json.Append("\"updateReturned\":" + B(updateReturned) + ",\"updateError\":" + Q(updateError) + ",\"updateMilliseconds\":" + F64(sw.Elapsed.TotalMilliseconds) + ",\"buildMillisecondsDelta\":" + F64(buildMs) + ",");
json.Append("\"frames\":{\"start\":" + frame0 + ",\"end\":" + frame1 + "},");
json.Append("\"counts\":{\"chunkCount\":" + chunkCount + ",\"buildsDelta\":" + buildsDelta + ",\"registryCount\":" + registryCount + "},");
json.Append("\"deferredDestroy\":{\"preObjectsStillInHierarchy\":" + preStill + ",\"freshObjects\":" + fresh.Values.Sum(l => l.Count) + ",\"freshKeysNotInRegistry\":" + StrArr(fresh.Keys.Where(k => !entries.ContainsKey(k))) + "},");
json.Append("\"collisionRootLocalToWorldAfter\":" + (colRoot1 != null ? M16(colRoot1.localToWorldMatrix) : Mark("충돌 루트 없음")) + ",");
json.Append("\"rows\":[" + string.Join(",", rows) + "]}");
File.WriteAllText(OUT, json.ToString(), new UTF8Encoding(false));
return new { ok = true, mode = MODE, faceId, covered, keys = formula.Count, rows = rows.Count, countAfterClear, updateReturned, chunkCount, buildsDelta, registryCount, updateError };
