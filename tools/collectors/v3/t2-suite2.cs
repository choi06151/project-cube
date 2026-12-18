// CUBE T2 검증 전용 in-process 실험 모음 (게임 코드 무변경, 리플렉션만 사용). 정본: docs/architecture-v2-a1-r2.md §2.5 ①~⑥.
// 이 파일에는 치환 토큰이 없다: 파일 SHA-256 이 실행된 바이트의 SHA-256 이다. 인자는 AppDomain 데이터 "t1pre.args"(키=값;…)로 받는다.
// 인자: out(출력 JSON), label, sha, modes(쉼표: order,inter,buf,coords,coll), expectFace, expectSeed, expectSlot, stride(buf 격자 간격, 기본 8)
// 주의: 충돌 캐시와 화면 빌더 버퍼를 직접 건드린다. 1회용 세션에서만 쓴다(세션 종료 후 재생 모드를 다시 시작한다). 시작 때 화면 청크 작업이 비어 있어야 한다.
// 호출하는 비공개 메서드(이름·시그니처는 T2 변경 전후 같다): DetailWorld.BeginChunk(Vector2Int, GameObject), RunChunk(ChunkJob, long), BuildCollisionChunk(Vector2Int, bool, int).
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
var MODES = new HashSet<string>(Arg("modes").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
if (string.IsNullOrEmpty(OUT) || MODES.Count == 0) return new { error = "args: out/modes 필요" };
int STRIDE = int.TryParse(Arg("stride"), out var sx0) ? sx0 : 8;

string Q(string s) => "\"" + (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
string B(bool b) => b ? "true" : "false";
string F32(float x) => float.IsNaN(x) ? "\"NaN\"" : float.IsInfinity(x) ? "\"Inf\"" : x.ToString("R", inv);
var errors = new List<string>();

object Fld(object o, string name)
{
    var f = o?.GetType().GetField(name, any);
    if (f == null) { errors.Add($"{o?.GetType().Name}.{name}: 필드 없음"); return null; }
    return f.GetValue(o);
}
MethodInfo Meth(Type t, string name)
{
    var m = t.GetMethod(name, any);
    if (m == null) errors.Add($"{t.Name}.{name}: 메서드 없음");
    return m;
}

var view = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>();
var e = view != null ? view.ActiveExplorer : null;
if (e == null) return new { error = "탐험자 없음" };
var world = Fld(e, "_world") as DetailWorld;
var surface = Fld(e, "_surface") as DetailSurface;
var registry = Fld(world, "_collision") as IDictionary;
var wt = typeof(DetailWorld);
var mBegin = Meth(wt, "BeginChunk"); var mRun = Meth(wt, "RunChunk"); var mBuildCol = Meth(wt, "BuildCollisionChunk");
var fBuilder = wt.GetField("_builder", any);
if (world == null || surface == null || registry == null || mBegin == null || mRun == null || mBuildCol == null || fBuilder == null)
    return new { error = "접근 실패", errors };

float pu = (float)Fld(e, "_u"), pv = (float)Fld(e, "_v"); int feet = (int)Fld(e, "_feet"); bool covered = (bool)Fld(e, "_cave").GetType().GetProperty("InCaveSpace").GetValue(Fld(e, "_cave"));
Int3 fn = e.FaceNormal; string faceId = $"{fn.X},{fn.Y},{fn.Z}";
int seed = view.Run.Seed, slot = e.StandingSlotId, width = surface.Width;
int chunkSize = (int)wt.GetField("ChunkSize", anyStatic).GetRawConstantValue();
int depth = (int)wt.GetField("CaveCollisionDepth", anyStatic).GetRawConstantValue();
int bucket = (int)wt.GetField("CaveCollisionBucket", anyStatic).GetRawConstantValue();
int last = (width - 1) / chunkSize;
int cu = Mathf.Clamp(Mathf.FloorToInt(pu / chunkSize), 0, last), cv = Mathf.Clamp(Mathf.FloorToInt(pv / chunkSize), 0, last);
int wantedLow = Mathf.Max(0, ((feet - depth) / bucket) * bucket);

// 사전 조건: 화면 청크 작업이 비어 있어야 실험이 게임의 진행 중 작업을 건드리지 않는다.
var jobNow = Fld(world, "_job"); var pendingNow = Fld(world, "_pending") as IList;
bool idle = jobNow == null && pendingNow != null && pendingNow.Count == 0;

// ---- 해시(정본 §5.7.2 와 같은 정의) ----
ulong OFFSET = 1469598103934665603UL, PRIME = 1099511628211UL;
ulong Mix(ulong h, ulong x) { unchecked { return (h ^ x) * PRIME; } }
ulong Sx(int i) { unchecked { return (ulong)(long)i; } }
ulong Zx(uint i) { return (ulong)i; }
ulong FB(float f) => Sx(BitConverter.SingleToInt32Bits(f));
string Hex(ulong h) => h.ToString("X16");
string MeshLocalHash(Vector3[] vs, int[][] idx, int indexCount)
{
    ulong h = Mix(Mix(OFFSET, Zx((uint)vs.Length)), Zx((uint)indexCount));
    foreach (var p in vs) { h = Mix(h, FB(p.x)); h = Mix(h, FB(p.y)); h = Mix(h, FB(p.z)); }
    foreach (var sub in idx) foreach (var i in sub) h = Mix(h, Zx((uint)i));
    return Hex(h);
}
// 화면 청크 메시: 정점·법선·UV0~3·서브메시 인덱스 전부(충돌 해시보다 넓다)
string ScreenMeshHash(Mesh m)
{
    ulong h = Mix(Mix(OFFSET, Zx((uint)m.vertexCount)), Zx((uint)m.subMeshCount));
    foreach (var p in m.vertices) { h = Mix(h, FB(p.x)); h = Mix(h, FB(p.y)); h = Mix(h, FB(p.z)); }
    foreach (var p in m.normals) { h = Mix(h, FB(p.x)); h = Mix(h, FB(p.y)); h = Mix(h, FB(p.z)); }
    var uv = new List<Vector4>();
    for (int ch = 0; ch < 4; ch++)
    {
        m.GetUVs(ch, uv); h = Mix(h, Zx((uint)uv.Count));
        foreach (var p in uv) { h = Mix(h, FB(p.x)); h = Mix(h, FB(p.y)); h = Mix(h, FB(p.z)); h = Mix(h, FB(p.w)); }
    }
    for (int s = 0; s < m.subMeshCount; s++) { var idx = m.GetIndices(s); h = Mix(h, Zx((uint)idx.Length)); foreach (var i in idx) h = Mix(h, Zx((uint)i)); }
    return Hex(h);
}
ulong HObj(ulong h, object o, int d)
{
    if (o == null) return Mix(h, 1UL);
    if (o is UnityEngine.Object dead && dead == null) return Mix(h, 79UL);   // 파괴된 Unity 객체는 이름을 읽을 수 없다
    switch (o)
    {
        case bool b: return Mix(h, b ? 3UL : 2UL);
        case int i: return Mix(h, Sx(i));
        case uint ui: return Mix(h, Zx(ui));
        case long l: return Mix(h, unchecked((ulong)l));
        case float f: return Mix(h, FB(f));
        case double db: return Mix(h, unchecked((ulong)BitConverter.DoubleToInt64Bits(db)));
        case string s: foreach (char c in s) h = Mix(h, c); return h;
        case Enum en: return Mix(h, unchecked((ulong)Convert.ToInt64(en)));
        case GameObject go:
            {
                h = Mix(h, 77UL); foreach (char c in go.name) h = Mix(h, c);
                var p = go.transform.localPosition; h = Mix(h, FB(p.x)); h = Mix(h, FB(p.y)); h = Mix(h, FB(p.z));
                var mf = go.GetComponent<MeshFilter>();
                if (mf != null && mf.sharedMesh != null) foreach (char c in ScreenMeshHash(mf.sharedMesh)) h = Mix(h, c);
                return h;
            }
        case UnityEngine.Object uo: h = Mix(h, 78UL); if (uo != null) foreach (char c in uo.name) h = Mix(h, c); return h;
        case IEnumerable en2: { ulong n = 0; foreach (var x in en2) { h = HObj(h, x, d + 1); n++; } return Mix(h, n); }
    }
    if (d > 6) return h;
    foreach (var f in o.GetType().GetFields(any)) h = HObj(h, f.GetValue(o), d + 1);
    return h;
}

// ---- 화면 청크 하나를 게임의 BeginChunk/RunChunk 로 만든다(FinishChunk 는 부르지 않는다: 게임 객체를 바꾸지 않기 위해) ----
bool keepFade = false;
var bufferNames = new[] { "_billboardBuffer", "_fadeTreeBuffer", "_fadeTreeGroupBuffer", "_torchBuffer" };
var lookProp = Type.GetType("CUBE.WorldSelect.MeadowBillboardSprites, CUBE.WorldSelect")?.GetProperty("Look", anyStatic);
object lookOriginal = lookProp != null ? lookProp.GetValue(null) : null;
long Freq = System.Diagnostics.Stopwatch.Frequency;
string BufSig()
{
    var sb = new StringBuilder();
    foreach (var n in bufferNames)
    {
        var l = Fld(world, n) as IList;
        sb.Append(n.TrimStart('_')).Append(":").Append(l == null ? -1 : l.Count).Append("/").Append(Hex(l == null ? 0 : HObj(OFFSET, l, 0))).Append(";");
    }
    return sb.ToString();
}
Dictionary<string, string> BufDict()
{
    var d = new Dictionary<string, string>();
    foreach (var n in bufferNames)
    {
        var l = Fld(world, n) as IList;
        d[n] = (l == null ? -1 : l.Count) + "/" + Hex(l == null ? 0 : HObj(OFFSET, l, 0));
    }
    return d;
}
string PlaceSig()
{
    // 장소 모서리 캐시(소유 구획 태그 + 내용)와 군계 정적 상태: 완료 조건 ⑦ 의 "남은 공유 쓰기" 관찰
    var sb = new StringBuilder();
    foreach (var n in new[] { "_placeCornersFirstU", "_placeCornersFirstV", "_placeCornerRows", "_placeCornerColumns", "_placeCornersReady" }) sb.Append(n.TrimStart('_')).Append("=").Append(Fld(world, n)).Append(";");
    sb.Append("corners=").Append(Hex(HObj(OFFSET, Fld(world, "_placeCorners"), 0))).Append(";ledges=").Append(Hex(HObj(OFFSET, Fld(world, "_ledgeCorners"), 0))).Append(";");
    sb.Append("look=").Append(lookProp != null ? lookProp.GetValue(null)?.ToString() : "n/a");
    return sb.ToString();
}
string ScreenResult(out string meshHash, out int verts)
{
    var builder = fBuilder.GetValue(world);
    var mesh = new Mesh { name = "t2-temp" };
    var used = new List<int>();
    builder.GetType().GetMethod("Build", any).Invoke(builder, new object[] { mesh, used });
    meshHash = ScreenMeshHash(mesh); verts = mesh.vertexCount;
    string sig = meshHash + "|" + string.Join(",", used) + "|" + BufSig();
    UnityEngine.Object.DestroyImmediate(mesh);
    return sig;
}
void DisposeBufferObjects()
{
    // 화면 빌드가 만든 나무 페이드 객체(FinishFadeTree)는 FinishChunk 가 인계하지 않으므로 직접 지운다(실험이 장면에 남기지 않게)
    if (Fld(world, "_fadeTreeBuffer") is IList l)
    {
        foreach (var o in l) if (o is GameObject go && go != null) { var mf = go.GetComponent<MeshFilter>(); if (mf != null && mf.sharedMesh != null) UnityEngine.Object.DestroyImmediate(mf.sharedMesh); UnityEngine.Object.DestroyImmediate(go); }
    }
}
string ScreenBuild(Vector2Int key, string stage, Action interject, out string stateAtInterject)
{
    stateAtInterject = "";
    object job = mBegin.Invoke(world, new object[] { key, null });
    var jt = job.GetType();
    var fNext = jt.GetField("NextColumn", any); var fRows = jt.GetField("Rows", any); var fCols = jt.GetField("Columns", any); var fCorners = jt.GetField("CornersDone", any);
    int total = (int)fRows.GetValue(job) * (int)fCols.GetValue(job);
    bool done = false;
    Func<long, bool> run = dl => (bool)mRun.Invoke(world, new object[] { job, dl });
    Func<string> state = () => $"next={(int)fNext.GetValue(job)}/{total},corners={(bool)fCorners.GetValue(job)},placeRows={Fld(world, "_placeCornerRows")}";
    if (interject == null) done = run(long.MaxValue);
    else
    {
        if (stage == "voxels") { done = run(System.Diagnostics.Stopwatch.GetTimestamp()); }                        // 복셀만 만들고 멈춤
        else if (stage == "corners") { run(System.Diagnostics.Stopwatch.GetTimestamp()); done = run(System.Diagnostics.Stopwatch.GetTimestamp() + (Freq / 5000)); }  // 모서리 캐시를 채우는 중
        else
        {
            int target = stage == "mid" ? total / 2 : Math.Max(1, total - 1);
            // 마감 0 = 이미 지난 시각: 한 번 부를 때 열 하나만 만들고 멈춘다. (R1-1: 0.5ms 조각은 빠른 지점에서 마지막 열까지 달려 완료 후 호출이 되었다)
            for (int it = 0; it < 200000 && !done && (int)fNext.GetValue(job) < target; it++) done = run(0L);
        }
        stateAtInterject = state() + (done ? ",alreadyDone" : "");
        interject();
        if (!done) done = run(long.MaxValue);
    }
    if (!done) errors.Add("화면 청크 작업이 끝나지 않음: " + key);
    string sig = ScreenResult(out var mh, out var vc);
    if (!keepFade) DisposeBufferObjects();
    var builder = fBuilder.GetValue(world); builder.GetType().GetProperty("ColorOffset", any).SetValue(builder, 0);
    if (lookProp != null) lookProp.SetValue(null, lookOriginal);
    return sig;
}
string CollisionBuild(Vector2Int key, bool full, out string meta)
{
    int low = full ? wantedLow : -1;
    mBuildCol.Invoke(world, new object[] { key, full, low });
    var entry = registry[key];
    var mesh = (Mesh)entry.GetType().GetField("Mesh", any).GetValue(entry);
    int subCount = mesh.subMeshCount; var idx = new int[subCount][]; long ic = 0;
    for (int s = 0; s < subCount; s++) { idx[s] = mesh.GetIndices(s); ic += idx[s].Length; }
    meta = $"v={mesh.vertexCount},i={ic},full={entry.GetType().GetField("Full", any).GetValue(entry)},low={entry.GetType().GetField("Low", any).GetValue(entry)}";
    return MeshLocalHash(mesh.vertices, idx, (int)ic);
}
Vector2Int Clamp(int x, int z) => new Vector2Int(Mathf.Clamp(x, 0, last), Mathf.Clamp(z, 0, last));

var json = new StringBuilder(1 << 16);
json.Append("{\"schema\":\"t2-suite/1\",\"label\":" + Q(Arg("label")) + ",\"collector\":{\"file\":\"t2-suite.cs\",\"sha\":" + Q(Arg("sha")) + "},");
json.Append("\"env\":{\"unityVersion\":" + Q(Application.unityVersion) + ",\"frame\":" + Time.frameCount + ",\"timeScale\":" + F32(Time.timeScale) + "},");
json.Append("\"state\":{\"seed\":" + seed + ",\"slot\":" + slot + ",\"faceId\":" + Q(faceId) + ",\"u\":" + F32(pu) + ",\"v\":" + F32(pv) + ",\"feet\":" + feet + ",\"covered\":" + B(covered) + ",\"width\":" + width + ",\"centerKey\":\"" + cu + "," + cv + "\",\"wantedLow\":" + wantedLow + ",\"idleBefore\":" + B(idle) + ",\"cutawayActive\":" + B(world.Cutaway != null) + "},");
bool matches = faceId == Arg("expectFace") && seed.ToString() == Arg("expectSeed") && slot.ToString() == Arg("expectSlot");
json.Append("\"worldMatchesExpected\":" + B(matches) + ",");
if (!idle) { errors.Add("화면 청크 작업이 비어 있지 않음(실험 중단)"); }

var keysX = new List<Vector2Int> { Clamp(cu, cv), Clamp(cu + 1, cv), Clamp(cu, cv - 1), Clamp(cu - 6, cv + 4), Clamp(0, 0), Clamp(last, cv) }.Distinct().ToList();
var keysY = new List<Vector2Int> { Clamp(cu, cv), Clamp(cu + 1, cv) }.Distinct().ToList();
var flags = new[] { true, false };
string K(Vector2Int k) => $"{k.x},{k.y}";

// ---- ③ 호출 순서 교환 ----
if (idle && MODES.Contains("order"))
{
    var rows = new List<string>();
    foreach (var x in keysX) foreach (var y in keysY) foreach (var full in flags)
    {
        string st = "", m1, m2, m3;
        // A: 화면 → 충돌, B: 충돌 → 화면, C: A 반복(대조: 같은 순서의 재현성)
        string s1 = ScreenBuild(x, "", null, out st); string c1 = CollisionBuild(y, full, out m1);
        string c2 = CollisionBuild(y, full, out m2); string s2 = ScreenBuild(x, "", null, out st);
        string s3 = ScreenBuild(x, "", null, out st); string c3 = CollisionBuild(y, full, out m3);
        rows.Add("{\"screenKey\":" + Q(K(x)) + ",\"collisionKey\":" + Q(K(y)) + ",\"collisionFull\":" + B(full) + ",\"screenSC\":" + Q(s1) + ",\"screenCS\":" + Q(s2) + ",\"screenRepeat\":" + Q(s3)
            + ",\"collisionSC\":" + Q(c1) + ",\"collisionCS\":" + Q(c2) + ",\"collisionRepeat\":" + Q(c3) + ",\"collisionMeta\":" + Q(m1) + ",\"screenEqual\":" + B(s1 == s2 && s2 == s3) + ",\"collisionEqual\":" + B(c1 == c2 && c2 == c3) + "}");
    }
    json.Append("\"order\":[" + string.Join(",", rows) + "],");
}

// ---- ④ 끼어들기: 화면 작업 도중 BuildCollisionChunk ----
if (idle && MODES.Contains("inter"))
{
    var rows = new List<string>();
    foreach (var x in keysX) foreach (var y in keysY) foreach (var full in flags)
    {
        string st, mm;
        string control = ScreenBuild(x, "", null, out st);
        string soloColl = CollisionBuild(y, full, out mm);
        foreach (var stage in new[] { "voxels", "corners", "mid", "late" })
        {
            string inColl = "", cm = "";
            string inter = ScreenBuild(x, stage, () => { inColl = CollisionBuild(y, full, out cm); }, out st);
            rows.Add("{\"screenKey\":" + Q(K(x)) + ",\"collisionKey\":" + Q(K(y)) + ",\"collisionFull\":" + B(full) + ",\"stage\":" + Q(stage) + ",\"stateAtInterject\":" + Q(st)
                + ",\"screenControl\":" + Q(control) + ",\"screenInterleaved\":" + Q(inter) + ",\"screenEqual\":" + B(control == inter)
                + ",\"collisionSolo\":" + Q(soloColl) + ",\"collisionInterleaved\":" + Q(inColl) + ",\"collisionEqual\":" + B(soloColl == inColl) + "}");
        }
    }
    json.Append("\"interleave\":[" + string.Join(",", rows) + "],");
}

// ---- ⑤ 버퍼 불변성: 충돌 구획을 얼굴 전체에 걸쳐 만들기 전후로 화면 버퍼·장소 캐시를 비교 ----
if (idle && MODES.Contains("buf"))
{
    string st;
    ScreenBuild(keysX[0], "", null, out st);                      // 버퍼를 현실적인 내용으로 채운다(마지막 빌드 결과가 그대로 남는다)
    // ScreenBuild 가 나무 페이드 객체를 지우지만 목록(참조)은 남아 있다: 내용은 이름·위치·메시 해시이며 지워진 객체는 'null' 해시로 동일하게 읽힌다.
    var before = BufDict(); string placeBefore = PlaceSig(); int dictBefore = ((IDictionary)Fld(world, "_torches")).Count;
    int builds = 0; var perFlag = new List<string>();
    foreach (var full in flags)
    {
        var diffs = new List<string>(); int n = 0;
        var keys = new List<Vector2Int>();
        for (int x = 0; x <= last; x += STRIDE) for (int z = 0; z <= last; z += STRIDE) keys.Add(new Vector2Int(x, z));
        for (int dx = -4; dx <= 4; dx++) for (int dz = -4; dz <= 4; dz++) keys.Add(Clamp(cu + dx, cv + dz));
        foreach (var key in keys.Distinct())
        {
            CollisionBuild(key, full, out var mm); builds++; n++;
            var after = BufDict();
            foreach (var nm in bufferNames) if (after[nm] != before[nm]) { diffs.Add(nm + "@" + K(key) + ":" + before[nm] + "->" + after[nm]); before[nm] = after[nm]; }
        }
        perFlag.Add("{\"collisionFull\":" + B(full) + ",\"keysBuilt\":" + n + ",\"bufferChanges\":" + "[" + string.Join(",", diffs.Take(20).Select(Q)) + "],\"bufferChangeCount\":" + diffs.Count + "}");
    }
    string placeAfter = PlaceSig();
    json.Append("\"buffers\":{\"before\":" + Q(string.Join(";", BufDict().Select(kv => kv.Key + "=" + kv.Value))) + ",\"builds\":" + builds + ",\"perFlag\":[" + string.Join(",", perFlag) + "],\"torchesDictCount\":" + dictBefore + ",\"placeCacheBefore\":" + Q(placeBefore) + ",\"placeCacheAfter\":" + Q(placeAfter) + ",\"placeCacheChanged\":" + B(placeBefore != placeAfter) + "},");
}

// ---- ⑤ 보강(R1 ⑤ 미확인): 화면 버퍼 4개가 실제로 채워진 청크에서 충돌 구획을 얼굴 전체에 걸쳐 만들고 내용 보존을 확인 ----
// 먼저 스트라이드 격자로 화면 청크를 만들어 버퍼 개수를 훑고, 채워진 버퍼가 많은 청크(+버퍼별 최다 청크)를 골라 각각 검사한다.
if (idle && MODES.Contains("buf2"))
{
    int scanStride = int.TryParse(Arg("scanstride"), out var ss0) ? ss0 : 6;
    int maxKeys = int.TryParse(Arg("maxkeys"), out var mk0) ? mk0 : 6;
    var scan = new List<(Vector2Int key, int[] n)>(); string st5;
    Func<int[]> counts = () => bufferNames.Select(nm => (Fld(world, nm) as IList)?.Count ?? -1).ToArray();
    for (int x = 0; x <= last; x += scanStride) for (int z = 0; z <= last; z += scanStride)
    {
        var key = new Vector2Int(x, z); ScreenBuild(key, "", null, out st5); scan.Add((key, counts()));
    }
    var hist = new int[5]; foreach (var sc in scan) hist[sc.n.Count(c => c > 0)]++;
    var chosen = new List<Vector2Int>();
    foreach (var sc in scan.OrderByDescending(q => q.n.Count(c => c > 0)).ThenByDescending(q => q.n.Sum())) { if (chosen.Count >= Math.Max(1, maxKeys / 2)) break; if (sc.n.Any(c => c > 0)) chosen.Add(sc.key); }
    for (int b = 0; b < 4; b++) { var best = scan.OrderByDescending(q => q.n[b]).First(); if (best.n[b] > 0 && !chosen.Contains(best.key) && chosen.Count < maxKeys) chosen.Add(best.key); }
    var perKey = new List<string>();
    foreach (var ck in chosen)
    {
        keepFade = true; ScreenBuild(ck, "", null, out st5); keepFade = false;       // 나무 페이드 객체를 살려 둔 채 내용(이름·위치·메시 해시)까지 비교한다
        var before = BufDict(); var cnt = counts(); string placeB = PlaceSig();
        int builds = 0; var perFlag = new List<string>();
        foreach (var full in flags)
        {
            var diffs = new List<string>(); int n = 0;
            var keys = new List<Vector2Int>();
            for (int x = 0; x <= last; x += Math.Max(STRIDE, 12)) for (int z = 0; z <= last; z += Math.Max(STRIDE, 12)) keys.Add(new Vector2Int(x, z));
            for (int dx = -4; dx <= 4; dx++) for (int dz = -4; dz <= 4; dz++) keys.Add(Clamp(ck.x + dx, ck.y + dz));
            foreach (var key in keys.Distinct())
            {
                CollisionBuild(key, full, out var mm); builds++; n++;
                var after = BufDict();
                foreach (var nm in bufferNames) if (after[nm] != before[nm]) { diffs.Add(nm + "@" + K(key) + ":" + before[nm] + "->" + after[nm]); before[nm] = after[nm]; }
            }
            perFlag.Add("{\"collisionFull\":" + B(full) + ",\"keysBuilt\":" + n + ",\"bufferChanges\":[" + string.Join(",", diffs.Take(20).Select(Q)) + "],\"bufferChangeCount\":" + diffs.Count + "}");
        }
        string live = string.Join(";", before.Select(kv => kv.Key + "=" + kv.Value));
        DisposeBufferObjects();
        perKey.Add("{\"key\":" + Q(K(ck)) + ",\"counts\":{\"billboard\":" + cnt[0] + ",\"fadeTree\":" + cnt[1] + ",\"fadeTreeGroup\":" + cnt[2] + ",\"torch\":" + cnt[3] + "},\"nonEmptyBuffers\":" + cnt.Count(c => c > 0) + ",\"bufferHashAtEnd\":" + Q(live) + ",\"builds\":" + builds + ",\"placeCacheChanged\":" + B(PlaceSig() != placeB) + ",\"perFlag\":[" + string.Join(",", perFlag) + "]}");
    }
    json.Append("\"buffersFilled\":{\"scanStride\":" + scanStride + ",\"keysScanned\":" + scan.Count + ",\"nonEmptyHistogram\":[" + string.Join(",", hist) + "],\"chosen\":[" + string.Join(",", perKey) + "]},");
}

// ---- ⑥ 좌표: ToCanonical ↔ ProjectCanonical 왕복과 화면 좌표(ToPosition)를 같은 표본으로 기록 ----
if (MODES.Contains("coords"))
{
    ulong hc = OFFSET, hr = OFFSET, hp = OFFSET; double maxErr = 0; int rowsN = 0; var worst = "";
    ulong lcg = 12345UL; Func<double> rnd = () => { lcg = unchecked(lcg * 6364136223846793005UL + 1442695040888963407UL); return ((lcg >> 11) & 0xFFFFFFFFFFFFFUL) / (double)(1UL << 53); };
    var pts = new List<(float u, float v)>();
    foreach (var a in new[] { 0f, 0.5f, 1f, 7.5f, width / 4f, width / 2f, width - 1f, width - 0.5f, width * 1f }) foreach (var b in new[] { 0f, 0.5f, 1f, 7.5f, width / 4f, width / 2f, width - 1f, width - 0.5f, width * 1f }) pts.Add((a, b));
    for (int i = 0; i < 1500; i++) pts.Add(((float)(rnd() * width), (float)(rnd() * width)));
    pts.Add((pu, pv));
    foreach (var (u0, v0) in pts)
    {
        int col = Mathf.Min(Mathf.FloorToInt(u0), width - 1), row = Mathf.Min(Mathf.FloorToInt(v0), width - 1);
        int g = surface.HeightAt(col, row);
        foreach (var dh in new[] { -3f, 0f, 0.5f, 1f, 5f })
        {
            float h0 = g + dh;
            Vector3 c = world.ToCanonical(u0, h0, v0);
            Vector3 d = world.ToPosition(u0, h0, v0);
            float ru = u0, rv = v0; world.ProjectCanonical(c, ref ru, ref rv, out float rh);
            hc = Mix(Mix(Mix(hc, FB(c.x)), FB(c.y)), FB(c.z)); hp = Mix(Mix(Mix(hp, FB(d.x)), FB(d.y)), FB(d.z));
            hr = Mix(Mix(Mix(hr, FB(ru)), FB(rv)), FB(rh));
            double err = Math.Max(Math.Abs(ru - u0), Math.Max(Math.Abs(rv - v0), Math.Abs(rh - h0)));
            if (err > maxErr) { maxErr = err; worst = $"u={u0:R},v={v0:R},h={h0:R}->({ru:R},{rv:R},{rh:R})"; }
            rowsN++;
        }
    }
    json.Append("\"coords\":{\"samples\":" + rowsN + ",\"toCanonicalHash\":" + Q(Hex(hc)) + ",\"toPositionHash\":" + Q(Hex(hp)) + ",\"projectCanonicalHash\":" + Q(Hex(hr)) + ",\"roundTripMaxError\":" + maxErr.ToString("R", inv) + ",\"worst\":" + Q(worst) + ",\"gridReference\":" + Fld(world, "_gridReference") + "},");
}

// ---- 충돌 해시(용도별): ClearCollision→UpdateCollision 을 공개 API 로 실행해 모든 구획의 메시 해시를 기록(세션의 마지막에 한다) ----
if (MODES.Contains("coll"))
{
    var blocks = new List<string>();
    foreach (var full in flags)
    {
        world.ClearCollision();
        int b0 = world.CollisionBuilds;
        world.UpdateCollision(pu, pv, full, feet, 64, 0f);
        var rows = new List<string>();
        var ks = new List<Vector2Int>(); foreach (DictionaryEntry de in registry) ks.Add((Vector2Int)de.Key);
        foreach (var key in ks.OrderBy(k => k.x).ThenBy(k => k.y))
        {
            var entry = registry[key];
            var mesh = (Mesh)entry.GetType().GetField("Mesh", any).GetValue(entry);
            int subCount = mesh.subMeshCount; var idx = new int[subCount][]; long ic = 0;
            for (int s = 0; s < subCount; s++) { idx[s] = mesh.GetIndices(s); ic += idx[s].Length; }
            rows.Add("{\"key\":" + Q(K(key)) + ",\"vertexCount\":" + mesh.vertexCount + ",\"indexCount\":" + ic + ",\"meshLocalHash\":" + Q(MeshLocalHash(mesh.vertices, idx, (int)ic)) + ",\"full\":" + entry.GetType().GetField("Full", any).GetValue(entry).ToString().ToLowerInvariant() + ",\"low\":" + entry.GetType().GetField("Low", any).GetValue(entry) + "}");
        }
        blocks.Add("{\"underground\":" + B(full) + ",\"argsBudget\":64,\"chunkCount\":" + world.CollisionChunkCount + ",\"buildsDelta\":" + (world.CollisionBuilds - b0) + ",\"rows\":[" + string.Join(",", rows) + "]}");
    }
    json.Append("\"collision\":[" + string.Join(",", blocks) + "],");
}

json.Append("\"errors\":[" + string.Join(",", errors.Select(Q)) + "],\"ok\":" + B(errors.Count == 0) + "}");
File.WriteAllText(OUT, json.ToString(), new UTF8Encoding(false));
return new { ok = errors.Count == 0, errors, modes = string.Join(",", MODES), idle };
