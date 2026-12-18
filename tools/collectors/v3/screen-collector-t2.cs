// CUBE T2 화면 수집기 어댑터 v2 = T1 전 화면 수집기(screen-collector.cs, "v1") + _collisionMode 읽기만 구조적 해당 없음 허용(CollisionModeJson) + 자기 파일명 기록. 그 밖의 수집 필드·계산은 v1 과 같다. 원래 머리말:
// CUBE T1 전 화면 수집기 v2 (검증 전용). T0 r2 의 10-snapshot.cs 를 확장한 것이다: 기존 필드·계산·의미는 그대로이고, 청크 행에
// localToWorld[16](행 우선) 과 subMeshRangesHash(정본 §5.7.2 부속 정의), 최상위에 faceNormal 수집과 수집기 식별(collector.sha)을 더했다.
// 게임 코드는 읽기만 한다(리플렉션). 이 파일에는 치환 토큰이 없다: 파일 SHA-256 이 실행된 바이트의 SHA-256 이다. 인자는 AppDomain 데이터 "t1pre.args"(키=값;…): out, label, sha.
// 논리 좌표 / 정규 좌표 / 표시 공간 좌표 / 렌더러 월드 좌표 / 화면(뷰포트·픽셀) 좌표 / 존재·가시성을 서로 다른 키로 분리해 적는다.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

var t1args = new Dictionary<string, string>();
foreach (var part in (AppDomain.CurrentDomain.GetData("t1pre.args") as string ?? "").Split(';')) { int ix = part.IndexOf('='); if (ix > 0) t1args[part.Substring(0, ix)] = part.Substring(ix + 1); }
string LABEL = t1args.TryGetValue("label", out var t1label) ? t1label : "";
string OUT = t1args.TryGetValue("out", out var t1out) ? t1out : "";
string COLLECTOR_SHA = t1args.TryGetValue("sha", out var t1sha) ? t1sha : "";
if (OUT == "") return new { error = "args: out 필요" };
// 정본 §5.7.2: FNV-1a 변형 64비트 워드 단위(시작값 1469598103934665603). subMeshRangesHash = subMeshCount → 서브메시마다 indexStart, indexCount, topology, baseVertex(int32 부호 확장)
ulong SubMeshRangesHash(Mesh m)
{
    ulong h = 1469598103934665603UL;
    unchecked
    {
        h = (h ^ (ulong)(uint)m.subMeshCount) * 1099511628211UL;
        for (int si = 0; si < m.subMeshCount; si++)
        {
            var d = m.GetSubMesh(si);
            foreach (int x in new[] { d.indexStart, d.indexCount, (int)d.topology, d.baseVertex }) h = (h ^ (ulong)(long)x) * 1099511628211UL;
        }
    }
    return h;
}
var inv = System.Globalization.CultureInfo.InvariantCulture;
var fl = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
string F(double x) => x.ToString("R", inv);
string V3(Vector3 p) => $"[{F(p.x)},{F(p.y)},{F(p.z)}]";
string B(bool b) => b ? "true" : "false";
string Q(string s) => "\"" + (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
string M4(Matrix4x4 m) => "[" + string.Join(",", Enumerable.Range(0, 16).Select(i => F(m[i / 4, i % 4]))) + "]";

var view = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>();
var e = view.ActiveExplorer;
object GetE(string n) => e.GetType().GetField(n, fl).GetValue(e);
var world = (DetailWorld)GetE("_world");
var surface = (DetailSurface)GetE("_surface");
object GetW(string n) => world.GetType().GetField(n, fl).GetValue(world);
// v3 호환: _undergroundBlend 는 float 가 아니라 UndergroundBlend 객체다. Value 를 읽는다.
float UndergroundBlendValue()
{
    var b = GetW("_undergroundBlend");
    return (float)b.GetType().GetProperty("Value").GetValue(b);
}
// T2 어댑터 v2: _collisionMode 는 T2 에서 필드째 제거된다. 필드가 있으면 v1 과 같은 값(bool)을 그대로 읽고, 없으면 false 로 대신 채우지 않고
// "구조적 해당 없음" 표식을 적는다(조용히 틀린 값을 쓰지 않는다). 다른 필드가 없으면 기존처럼 NullReference 로 실패한다.
string CollisionModeJson()
{
    var f = world.GetType().GetField("_collisionMode", fl);
    if (f != null) return B((bool)f.GetValue(world));
    return "{\"status\":\"notApplicable\",\"reason\":\"structural: _collisionMode field removed in T2\"}";
}
var chunks = (Dictionary<Vector2Int, GameObject>)GetW("_chunks");
var sigs = (Dictionary<Vector2Int, int>)GetW("_signatures");
var billboards = (Dictionary<Vector2Int, List<GameObject>>)GetW("_billboards");
var root = (Transform)GetW("_root");
var cutawayW = world.Cutaway;
var cutawayE = world.Cutaway;
var signatureOf = world.GetType().GetMethod("SignatureOf", fl);
const int CS = 16; // DetailWorld.ChunkSize(private const)
float u = (float)GetE("_u"), v = (float)GetE("_v"); int feet = (int)GetE("_feet");
var cam = Camera.main;
var sb = new StringBuilder(1 << 20);

sb.Append("{");
sb.Append($"\"schema\":\"screen-raw/2\",\"collector\":{{\"file\":\"screen-collector-t2.cs\",\"sha\":{Q(COLLECTOR_SHA)},\"basedOn\":\"T0 r2 10-snapshot.cs\"}},\"label\":{Q(LABEL)},\"frame\":{Time.frameCount},\"realtime\":{F(Time.realtimeSinceStartupAsDouble)},\"time\":{F(Time.timeAsDouble)},\"timeScale\":{F(Time.timeScale)},\"deltaTime\":{F(Time.deltaTime)},\"fixedTime\":{F(Time.fixedTimeAsDouble)},");

// ---- 카메라(실제 렌더에 쓰는 값) ----
sb.Append($"\"camera\":{{\"name\":{Q(cam.name)},\"pos\":{V3(cam.transform.position)},\"rot\":[{F(cam.transform.rotation.x)},{F(cam.transform.rotation.y)},{F(cam.transform.rotation.z)},{F(cam.transform.rotation.w)}],");
sb.Append($"\"view\":{M4(cam.worldToCameraMatrix)},\"proj\":{M4(cam.projectionMatrix)},\"ortho\":{B(cam.orthographic)},\"fov\":{F(cam.fieldOfView)},\"orthoSize\":{F(cam.orthographicSize)},\"near\":{F(cam.nearClipPlane)},\"far\":{F(cam.farClipPlane)},");
sb.Append($"\"pixelW\":{cam.pixelWidth},\"pixelH\":{cam.pixelHeight},\"screenW\":{Screen.width},\"screenH\":{Screen.height},\"targetTexture\":{B(cam.targetTexture != null)},\"pinned\":{B(AppDomain.CurrentDomain.GetData("t0r2.pin") != null)}}},");

// ---- 탐험자·가림 상태 ----
float groundLift = (float)GetE("_groundLift");
sb.Append("\"explorer\":{");
sb.Append($"\"faceNormal\":{Q($"{e.FaceNormal.X},{e.FaceNormal.Y},{e.FaceNormal.Z}")},\"seed\":{view.Run.Seed},\"slot\":{e.StandingSlotId},\"faceUp\":{V3(e.FaceUpVector)},\"u\":{F(u)},\"v\":{F(v)},\"feet\":{feet},\"shownFeet\":{F((float)GetE("_shownFeet"))},");
sb.Append($"\"covered\":{B((bool)GetE("_cave").GetType().GetProperty("InCaveSpace").GetValue(GetE("_cave")))},\"inCave\":{B(e.InCave)},\"explorerCutawayNull\":{B(cutawayE == null)},\"worldCutawayNull\":{B(cutawayW == null)},");
sb.Append($"\"collisionMode\":{CollisionModeJson()},\"gridReference\":{(int)GetW("_gridReference")},\"focus\":{V3(e.Focus)},\"groundLift\":{F(groundLift)},");
sb.Append($"\"undergroundBlend\":{F(UndergroundBlendValue())},\"shaderGtCave\":{F(Shader.GetGlobalFloat("_GtCave"))},\"shaderGtMood\":{F(Shader.GetGlobalFloat("_GtMood"))},");
sb.Append($"\"roofTint\":{V3(new Vector3(Shader.GetGlobalColor("_GtRoofTint").r, Shader.GetGlobalColor("_GtRoofTint").g, Shader.GetGlobalColor("_GtRoofTint").a))},");
sb.Append($"\"viewHalfHeight\":{F(e.ViewHalfHeight)}");
sb.Append("},");

// ---- 조명(단면이 실제 렌더 경로에서 발동했는지의 증거) ----
var lanternL = GetW("_lantern") as Light; var torchL = GetW("_torchLights") as Light[]; var sunL = RenderSettings.sun;
var torchPos = (Dictionary<Vector2Int, List<Vector3>>)GetW("_torches");
sb.Append($"\"lighting\":{{\"ambient\":[{F(RenderSettings.ambientLight.r)},{F(RenderSettings.ambientLight.g)},{F(RenderSettings.ambientLight.b)}],\"sunIntensity\":{F(sunL != null ? sunL.intensity : -1)},\"sunEuler\":{V3(sunL != null ? sunL.transform.rotation.eulerAngles : Vector3.zero)},\"lanternEnabled\":{B(lanternL != null && lanternL.enabled)},\"lanternIntensity\":{F(lanternL != null ? lanternL.intensity : -1)},\"torchLightsEnabled\":{(torchL == null ? -1 : torchL.Count(l => l.enabled))},\"torchLightIntensity\":{F(torchL != null && torchL.Length > 0 ? torchL[0].intensity : -1)},\"torchChunks\":{torchPos.Count},\"torchTotal\":{torchPos.Values.Sum(l => l.Count)}}},");
// ---- 준비 상태(고정 대기 시간이 아니라 상태로 판정) ----
var job = GetW("_job");
var pending = (System.Collections.IList)GetW("_pending");
int unbuilt = 0;
foreach (var kv in sigs) if (kv.Value == -1) unbuilt++;
object buildingCave = GetE("_buildingCave");
sb.Append($"\"ready\":{{\"jobActive\":{B(job != null)},\"jobKey\":{Q(job == null ? "" : job.GetType().GetField("Key").GetValue(job).ToString())},\"pendingList\":{pending.Count},\"caveChanged\":{B((bool)GetW("_caveChanged"))},\"signatureMinus1\":{unbuilt},\"streamRemaining\":{(int)GetE("_streamRemaining")},\"buildingCave\":{B(buildingCave != null)},\"chunkCount\":{chunks.Count}}},");

// ---- 청크 표 ----
var tri = new Dictionary<Vector2Int, (Vector3[] verts, int[] tris, Bounds bounds)>();
sb.Append("\"chunks\":[");
bool first = true;
foreach (var key in chunks.Keys.OrderBy(k => k.x).ThenBy(k => k.y))
{
    var go = chunks[key];
    int stored = sigs[key];
    int recomputed = (int)signatureOf.Invoke(world, new object[] { key });
    bool nearByCutaway = cutawayW != null && cutawayW.IsNearChunk(key.x, key.y, CS);
    var mf = go != null ? go.GetComponent<MeshFilter>() : null;
    var mr = go != null ? go.GetComponent<MeshRenderer>() : null;
    var mesh = mf != null ? mf.sharedMesh : null;
    int vc = 0, tc = 0; double vh = 0; Bounds wb = default; ulong full = 1469598103934665603UL; string matIds = "";
    if (mesh != null)
    {
        var vs = mesh.vertices; vc = vs.Length;
        var ts = mesh.triangles; tc = ts.Length / 3;
        var wv = new Vector3[vs.Length];
        var t = go.transform;
        for (int i = 0; i < vs.Length; i++) { wv[i] = t.TransformPoint(vs[i]); vh += (wv[i].x * 1.0 + wv[i].y * 3.0 + wv[i].z * 7.0); }
        wb = mr.bounds;
        tri[key] = (wv, ts, wb);
        // 메시 전체 내용 해시(위치·법선·색·uv0/1·삼각형)와 재질 목록: 위치 합계만으로는 놓칠 수 있는 변화를 잡는다.
        void Mix(ulong x) { unchecked { full = (full ^ x) * 1099511628211UL; } }
        foreach (var p in vs) { Mix((ulong)BitConverter.SingleToInt32Bits(p.x)); Mix((ulong)BitConverter.SingleToInt32Bits(p.y)); Mix((ulong)BitConverter.SingleToInt32Bits(p.z)); }
        foreach (var nn in mesh.normals) { Mix((ulong)BitConverter.SingleToInt32Bits(nn.x)); Mix((ulong)BitConverter.SingleToInt32Bits(nn.y)); Mix((ulong)BitConverter.SingleToInt32Bits(nn.z)); }
        foreach (var cc in mesh.colors32) { Mix(((ulong)cc.r << 24) | ((ulong)cc.g << 16) | ((ulong)cc.b << 8) | cc.a); }
        var uvs = new List<Vector2>();
        mesh.GetUVs(0, uvs); foreach (var q in uvs) { Mix((ulong)BitConverter.SingleToInt32Bits(q.x)); Mix((ulong)BitConverter.SingleToInt32Bits(q.y)); }
        uvs.Clear(); mesh.GetUVs(1, uvs); foreach (var q in uvs) { Mix((ulong)BitConverter.SingleToInt32Bits(q.x)); Mix((ulong)BitConverter.SingleToInt32Bits(q.y)); }
        foreach (var ii in ts) Mix((ulong)ii);
        matIds = string.Join("|", mr.sharedMaterials.Select(m2 => m2 != null ? m2.name : "null"));
    }
    if (!first) sb.Append(",");
    first = false;
    sb.Append($"{{\"key\":\"{key.x},{key.y}\",\"storedSig\":{stored},\"recomputedSig\":{recomputed},\"near\":{(stored >= 0 ? stored & 3 : -1)},\"passage\":{(stored >= 0 ? stored >> 2 : -1)},\"nearByCutaway\":{B(nearByCutaway)},");
    sb.Append($"\"goId\":{(go != null ? go.GetInstanceID() : 0)},\"meshId\":{(mesh != null ? mesh.GetInstanceID() : 0)},\"verts\":{vc},\"tris\":{tc},\"vhash\":{F(vh)},\"fullHash\":\"{full:X16}\",\"localToWorld\":{(go != null ? M4(go.transform.localToWorldMatrix) : "null")},\"subMeshRangesHash\":{(mesh != null ? "\"" + SubMeshRangesHash(mesh).ToString("X16") + "\"" : "null")},\"materials\":{Q(matIds)},\"subMeshes\":{(mesh != null ? mesh.subMeshCount : 0)},\"rendererEnabled\":{B(mr != null && mr.enabled)},\"active\":{B(go != null && go.activeInHierarchy)},\"boundsCenter\":{V3(wb.center)},\"boundsSize\":{V3(wb.size)}}}");
}
sb.Append("],");

// ---- 보조: 점-삼각형 최근접 거리, 선분 가림 ----
Vector3 ClosestOnTri(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
{
    Vector3 ab = b - a, ac = c - a, ap = p - a;
    float d1 = Vector3.Dot(ab, ap), d2 = Vector3.Dot(ac, ap);
    if (d1 <= 0 && d2 <= 0) return a;
    Vector3 bp = p - b; float d3 = Vector3.Dot(ab, bp), d4 = Vector3.Dot(ac, bp);
    if (d3 >= 0 && d4 <= d3) return b;
    float vc2 = d1 * d4 - d3 * d2;
    if (vc2 <= 0 && d1 >= 0 && d3 <= 0) return a + ab * (d1 / (d1 - d3));
    Vector3 cp = p - c; float d5 = Vector3.Dot(ab, cp), d6 = Vector3.Dot(ac, cp);
    if (d6 >= 0 && d5 <= d6) return c;
    float vb = d5 * d2 - d1 * d6;
    if (vb <= 0 && d2 >= 0 && d6 <= 0) return a + ac * (d2 / (d2 - d6));
    float va = d3 * d6 - d5 * d4;
    if (va <= 0 && (d4 - d3) >= 0 && (d5 - d6) >= 0) return b + (c - b) * ((d4 - d3) / ((d4 - d3) + (d5 - d6)));
    float denom = 1f / (va + vb + vc2);
    return a + ab * (vb * denom) + ac * (vc2 * denom);
}
float DistToChunks(Vector3 p, IEnumerable<Vector2Int> keys, out Vector3 nearest)
{
    float best = float.MaxValue; nearest = p;
    foreach (var k in keys)
    {
        if (!tri.TryGetValue(k, out var m)) continue;
        if (m.bounds.SqrDistance(p) > best * best) continue;
        var vs = m.verts; var ts = m.tris;
        for (int i = 0; i < ts.Length; i += 3)
        {
            Vector3 q = ClosestOnTri(p, vs[ts[i]], vs[ts[i + 1]], vs[ts[i + 2]]);
            float d = (q - p).sqrMagnitude;
            if (d < best * best) { best = Mathf.Sqrt(d); nearest = q; }
        }
    }
    return best == float.MaxValue ? -1f : best;
}
IEnumerable<Vector2Int> Around(int ku, int kv, int r)
{
    for (int a = -r; a <= r; a++) for (int c = -r; c <= r; c++) yield return new Vector2Int(ku + a, kv + c);
}
// 카메라에서 점까지의 선분이 다른 지오메트리에 먼저 막히는가(셰이더 discard 는 알 수 없다: 정보용)
int OccludersOnSegment(Vector3 from, Vector3 to, float eps)
{
    Vector3 dir = to - from; float len = dir.magnitude; dir /= len; int hits = 0;
    foreach (var m in tri.Values)
    {
        if (!m.bounds.IntersectRay(new Ray(from, dir), out float bd) || bd > len) continue;
        var vs = m.verts; var ts = m.tris;
        for (int i = 0; i < ts.Length; i += 3)
        {
            Vector3 a = vs[ts[i]], b = vs[ts[i + 1]], c = vs[ts[i + 2]];
            Vector3 e1 = b - a, e2 = c - a, pv = Vector3.Cross(dir, e2);
            float det = Vector3.Dot(e1, pv);
            if (Mathf.Abs(det) < 1e-9f) continue;
            float inv2 = 1f / det; Vector3 tv = from - a;
            float uu = Vector3.Dot(tv, pv) * inv2; if (uu < 0 || uu > 1) continue;
            Vector3 qv = Vector3.Cross(tv, e1);
            float vv = Vector3.Dot(dir, qv) * inv2; if (vv < 0 || uu + vv > 1) continue;
            float t = Vector3.Dot(e2, qv) * inv2;
            if (t > 0.01f && t < len - eps) { hits++; }
        }
    }
    return hits;
}

string Sample(string id, string kind, float su, int h, float sv, bool withOcc)
{
    int iu = Mathf.FloorToInt(su), iv = Mathf.FloorToInt(sv);
    Vector3 disp = world.ToPosition(su, h, sv), dispH1 = world.ToPosition(su, h + 1, sv);
    Vector3 canon = world.ToCanonical(su, h, sv);
    Vector3 wp = root.TransformPoint(disp), wpH1 = root.TransformPoint(dispH1);
    var key = new Vector2Int(Mathf.FloorToInt(su / CS), Mathf.FloorToInt(sv / CS));
    bool exists = tri.ContainsKey(key);
    float d0 = DistToChunks(wp, Around(key.x, key.y, 1), out Vector3 n0);
    float d1 = DistToChunks(wpH1, Around(key.x, key.y, 1), out Vector3 n1);
    Vector3 vp = cam.WorldToViewportPoint(wp);
    bool inFrustum = vp.z > 0 && vp.x >= 0 && vp.x <= 1 && vp.y >= 0 && vp.y <= 1;
    int occ = withOcc && exists ? OccludersOnSegment(cam.transform.position, wp, 0.05f) : -1;
    return $"{{\"id\":{Q(id)},\"kind\":{Q(kind)},\"logic\":{{\"u\":{F(su)},\"v\":{F(sv)},\"h\":{h},\"column\":[{iu},{iv}],\"sunk\":{surface.SunkDepthAt(iu, iv)},\"surfaceH\":{surface.HeightAt(iu, iv)}}},\"canonical\":{V3(canon)},\"display\":{V3(disp)},\"displayH1\":{V3(dispH1)},\"world\":{V3(wp)},\"worldH1\":{V3(wpH1)},\"chunk\":\"{key.x},{key.y}\",\"chunkExists\":{B(exists)},\"meshDist\":{F(d0)},\"meshDistH1\":{F(d1)},\"meshNearest\":{V3(n0)},\"viewport\":{V3(vp)},\"inFrustum\":{B(inFrustum)},\"geomOccluders\":{occ}}}";
}

var samples = new List<string>();
// 1) 캐릭터 발: 논리 발 + 실제 오브젝트
samples.Add(Sample("feet", "feet-logical", u, feet, v, true));
// 2) 실제 동굴 바닥(굴 지도의 바닥 높이): 발 열 주변 3x3(간격 2)
var cave = (CaveMap)GetW("_cave");
for (int du = -2; du <= 2; du += 2)
    for (int dv = -2; dv <= 2; dv += 2)
    {
        int fu = Mathf.FloorToInt(u) + du, fv = Mathf.FloorToInt(v) + dv;
        int? fh = cave?.FloorAt(fu, fv);
        if (fh.HasValue) samples.Add(Sample($"cave{du}_{dv}", "cave-floor", fu + 0.5f, fh.Value, fv + 0.5f, true));
        else samples.Add($"{{\"id\":\"cave{du}_{dv}\",\"kind\":\"cave-floor\",\"noFloor\":true,\"logic\":{{\"u\":{F(fu + 0.5f)},\"v\":{F(fv + 0.5f)}}}}}");
    }
// 3) 공통 지형 표면 25표본(r1 과 같은 격자, 같은 id)
for (int du = -8; du <= 8; du += 4)
    for (int dv = -8; dv <= 8; dv += 4)
    {
        float su = Mathf.Floor(u) + du + 0.5f, sv = Mathf.Floor(v) + dv + 0.5f;
        int h = surface.HeightAt(Mathf.FloorToInt(su), Mathf.FloorToInt(sv));
        samples.Add(Sample($"c{du}_{dv}", "surface-grid", su, h, sv, true));
    }
// 4) 먼 지형: 8방향 거리 24·40(범위 밖이면 chunkExists=false 로 기록)
int width = surface.Width;
int[] dists = { 24, 40 };
int[,] dirs = { { 1, 0 }, { 1, 1 }, { 0, 1 }, { -1, 1 }, { -1, 0 }, { -1, -1 }, { 0, -1 }, { 1, -1 } };
foreach (int dd in dists)
    for (int k = 0; k < 8; k++)
    {
        int fu = Mathf.FloorToInt(u) + dirs[k, 0] * dd, fv = Mathf.FloorToInt(v) + dirs[k, 1] * dd;
        if (fu < 0 || fv < 0 || fu >= width || fv >= width) continue;
        samples.Add(Sample($"far{dd}_{k}", "far-terrain", fu + 0.5f, surface.HeightAt(fu, fv), fv + 0.5f, false));
    }
sb.Append("\"samples\":[" + string.Join(",", samples) + "],");

// ---- 캐릭터 실제 오브젝트 ----
var player = (Transform)GetE("_player");
var pr = player.GetComponentsInChildren<Renderer>(true);
float dFoot = DistToChunks(player.position, Around(Mathf.FloorToInt(u / CS), Mathf.FloorToInt(v / CS), 1), out Vector3 nFoot);
sb.Append($"\"hero\":{{\"playerWorld\":{V3(player.position)},\"playerActive\":{B(player.gameObject.activeInHierarchy)},\"meshDistFromPlayerOrigin\":{F(dFoot)},\"meshNearest\":{V3(nFoot)},\"renderers\":[");
sb.Append(string.Join(",", pr.Select(r => $"{{\"name\":{Q(r.name)},\"enabled\":{B(r.enabled)},\"visible\":{B(r.isVisible)},\"boundsMin\":{V3(r.bounds.min)},\"boundsMax\":{V3(r.bounds.max)},\"viewportFoot\":{V3(cam.WorldToViewportPoint(new Vector3(r.bounds.center.x, r.bounds.min.y, r.bounds.center.z)))}}}")));
sb.Append("]},");

// ---- 소품(빌보드): 발에서 가까운 24개를 이름+반올림 위치로 식별 ----
var props = new List<(string id, GameObject go, float d)>();
foreach (var kv in billboards)
    foreach (var go in kv.Value)
    {
        if (go == null) continue;
        Vector3 p = go.transform.position;
        string id = $"{go.name}@{Mathf.Round(p.x * 100) / 100f},{Mathf.Round(p.y * 100) / 100f},{Mathf.Round(p.z * 100) / 100f}";
        props.Add((id, go, (p - player.position).sqrMagnitude));
    }
sb.Append($"\"propTotal\":{props.Count},\"propChunkKeys\":{billboards.Count},\"props\":[");
sb.Append(string.Join(",", props.OrderBy(p => p.d).ThenBy(p => p.id, StringComparer.Ordinal).Take(24).Select(p =>
{
    var rr = p.go.GetComponentInChildren<Renderer>();
    Vector3 vp = cam.WorldToViewportPoint(p.go.transform.position);
    return $"{{\"id\":{Q(p.id)},\"goId\":{p.go.GetInstanceID()},\"active\":{B(p.go.activeInHierarchy)},\"rendererEnabled\":{B(rr != null && rr.enabled)},\"visible\":{B(rr != null && rr.isVisible)},\"viewport\":{V3(vp)},\"pos\":{V3(p.go.transform.position)}}}";
})));
sb.Append("]}");

File.WriteAllText(OUT, sb.ToString(), new UTF8Encoding(false));
return new { LABEL, frame = Time.frameCount, chunks = chunks.Count, samples = samples.Count, props = props.Count, bytes = sb.Length };
