// T1 r3 R2-2/R2-3: 가장자리 위치의 표시 지형·물리 지형·접지 대응 관찰(검증 전용, 읽기만, 훅 없음, 게임 코드 무변경).
// 표시 표면은 실제 표시 구획 메시(_chunks)를, 물리 표면은 실제 충돌 구획 메시(_collision)를 같은 방식(삼각형 수직 광선)으로 읽는다.
// 치환 없음. 출력은 JSON 객체(eval 결과).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

var fl = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
var view = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>();
var e = view.ActiveExplorer;
object GE(string n) => e.GetType().GetField(n, fl).GetValue(e);
var world = (DetailWorld)GE("_world");
var wt = typeof(DetailWorld);
object GW(string n) => wt.GetField(n, fl).GetValue(world);
var surface = (DetailSurface)GW("_surface");
float u = (float)GE("_u"), v = (float)GE("_v"); int feet = (int)GE("_feet"); float shown = (float)GE("_shownFeet");
int W = surface.Width, cu = Mathf.Clamp(Mathf.FloorToInt(u), 0, W - 1), cv = Mathf.Clamp(Mathf.FloorToInt(v), 0, W - 1);
var basisAt = wt.GetMethod("BasisAt", fl);
object basis = basisAt.Invoke(world, new object[] { u, v });
Vector3 up = ((Vector3)basis.GetType().GetProperty("Up").GetValue(basis)).normalized;
bool collisionMode = (bool)GW("_collisionMode");
float BS = DetailWorld.BlockSize;

// 실제 표시·충돌 메시를 한 좌표계(월드 루트 로컬)로 모은다
var chunks = (Dictionary<Vector2Int, GameObject>)GW("_chunks");
var coll = (System.Collections.IDictionary)GW("_collision");
Transform root = null; foreach (var go in chunks.Values) { if (go != null) { root = go.transform.parent; break; } }
Matrix4x4 toRoot(Transform t) => root.worldToLocalMatrix * t.localToWorldMatrix;
// 수직 광선(−up 방향)이 닿는 가장 높은 삼각형 지점의 up 방향 높이(발 기준 상대, 블록 단위). 못 맞히면 null.
(double? hit, int tris, int meshes) Ray(IEnumerable<(Mesh m, Matrix4x4 mat)> meshes, Vector3 origin)
{
    double? best = null; int t = 0, mc = 0;
    foreach (var (m, mat) in meshes)
    {
        if (m == null) continue;
        var wb = m.bounds; // 메시 로컬 경계로 거칠게 거른다(루트 로컬로 옮긴 8점의 경계가 광선과 겹치는지)
        Vector3 c0 = wb.min, c1 = wb.max; var mn = new Vector3(1e30f, 1e30f, 1e30f); var mx = -mn;
        for (int i = 0; i < 8; i++) { var p = mat.MultiplyPoint3x4(new Vector3((i & 1) == 0 ? c0.x : c1.x, (i & 2) == 0 ? c0.y : c1.y, (i & 4) == 0 ? c0.z : c1.z)); mn = Vector3.Min(mn, p); mx = Vector3.Max(mx, p); }
        // 광선과 AABB 슬랩 검사(방향 −up)
        Vector3 d = -up; float tmin = -1e9f, tmax = 1e9f; bool miss = false;
        for (int a = 0; a < 3; a++)
        {
            float o = origin[a], dd = d[a], lo = mn[a], hi = mx[a];
            if (Mathf.Abs(dd) < 1e-9f) { if (o < lo || o > hi) { miss = true; break; } }
            else { float t1 = (lo - o) / dd, t2 = (hi - o) / dd; if (t1 > t2) { var s = t1; t1 = t2; t2 = s; } tmin = Mathf.Max(tmin, t1); tmax = Mathf.Min(tmax, t2); if (tmin > tmax) { miss = true; break; } }
        }
        if (miss) continue;
        mc++;
        var vs = m.vertices; var ts = m.triangles; t += ts.Length / 3;
        for (int i = 0; i + 2 < ts.Length; i += 3)
        {
            Vector3 a0 = mat.MultiplyPoint3x4(vs[ts[i]]), a1 = mat.MultiplyPoint3x4(vs[ts[i + 1]]), a2 = mat.MultiplyPoint3x4(vs[ts[i + 2]]);
            // Möller–Trumbore, 방향 d = −up
            Vector3 e1 = a1 - a0, e2 = a2 - a0, pv = Vector3.Cross(d, e2); float det = Vector3.Dot(e1, pv);
            if (Mathf.Abs(det) < 1e-12f) continue; float inv = 1f / det; Vector3 tv = origin - a0;
            float uu = Vector3.Dot(tv, pv) * inv; if (uu < 0f || uu > 1f) continue;
            Vector3 qv = Vector3.Cross(tv, e1); float vv = Vector3.Dot(d, qv) * inv; if (vv < 0f || uu + vv > 1f) continue;
            float tt = Vector3.Dot(e2, qv) * inv; if (tt < 0f) continue;
            double h = -tt; // origin 에서 −up 으로 tt 만큼 내려간 점 = origin + up*(-tt)
            if (best == null || h > best.Value) best = h;
        }
    }
    return (best, t, mc);
}
// 광선 원점: 발 위치(표시 좌표 ToPosition) 위쪽 40블록. 발 기준 상대 높이 = (히트 지점 − 발)·up
Vector3 feetDisplay = world.ToPosition(u, shown, v), feetCanon = world.ToCanonical(u, shown, v);
Vector3 sdisp = world.ToPosition(cu + 0.5f, surface.HeightAt(cu, cv), cv + 0.5f), scanon = world.ToCanonical(cu + 0.5f, surface.HeightAt(cu, cv), cv + 0.5f);
float lift = 40f * BS;
var dispMeshes = chunks.Values.Where(g => g != null).Select(g => (g.GetComponent<MeshFilter>()?.sharedMesh, toRoot(g.transform))).ToList();
var rd = Ray(dispMeshes, feetDisplay + (up * lift));
// 표시 메시 윗면 높이(발 기준): 광선 원점이 feet+lift 이므로 hit 은 원점 기준(−tt). 발 기준 = hit + lift (단위 월드 → 블록으로 BS 로 나눈다)
double? dispTop = rd.hit.HasValue ? (rd.hit.Value + lift) / BS : (double?)null;
// 충돌 구획은 _collisionRoot 아래(표시 루트의 역회전)에 있고 정점이 정규 좌표다. 정규 발 위치와 같은 좌표계(_collisionRoot 로컬)에서 광선을 쏜다.
var collRoot = (Transform)GW("_collisionRoot");
var collMeshes = new List<(Mesh, Matrix4x4)>(); int collObjs = 0;
foreach (System.Collections.DictionaryEntry kv in coll)
{
    var c = kv.Value; var go = (GameObject)c.GetType().GetField("Object").GetValue(c); var mesh = (Mesh)c.GetType().GetField("Mesh").GetValue(c);
    if (go != null && collRoot != null) { collObjs++; collMeshes.Add((mesh, collRoot.worldToLocalMatrix * go.transform.localToWorldMatrix)); }
}
var rc = Ray(collMeshes, feetCanon + (up * lift));
double? collTop = rc.hit.HasValue ? (rc.hit.Value + lift) / BS : (double?)null;
// 이웃 열 높이(3x3)와 침하량
var nb = new List<object>();
for (int dv = -1; dv <= 1; dv++) for (int du = -1; du <= 1; du++) { int a = Mathf.Clamp(cu + du, 0, W - 1), b = Mathf.Clamp(cv + dv, 0, W - 1); nb.Add(new { du, dv, H = surface.HeightAt(a, b), sunk = surface.SunkDepthAt(a, b) }); }
// 표시 구획·충돌 구획 존재(발 열이 속한 구획)
int chunkSize = 16; var key = new Vector2Int(cu / chunkSize, cv / chunkSize);
bool hasDispChunk = chunks.ContainsKey(key) && chunks[key] != null;
var dispRenderer = hasDispChunk ? chunks[key].GetComponent<MeshRenderer>() : null;
int dispVerts = hasDispChunk ? (chunks[key].GetComponent<MeshFilter>()?.sharedMesh?.vertexCount ?? 0) : 0;
var cam = Camera.main; var pl = (Transform)GE("_player");
var motor = GE("_motor"); bool grounded = (bool)motor.GetType().GetProperty("Grounded").GetValue(motor);
Vector3 playerWorld = pl.position;
Vector3 groundPt = e.GroundPoint(cu, feet, cv); e.TrySurfaceGroundPoint(cu, cv, out Vector3 surfPt);
Vector3 V3(Vector3 p) => p;
string S(Vector3 p) => $"[{p.x:R},{p.y:R},{p.z:R}]";
return new
{
    frame = Time.frameCount, collisionMode, W, u, v, feet, shownFeet = shown, column = new[] { cu, cv },
    H = surface.HeightAt(cu, cv), sunk = surface.SunkDepthAt(cu, cv), isSunk = surface.IsSunkAt(cu, cv), inEdgeBand = surface.IsInEdgeBand(u, v), unfilteredH = surface.UnfilteredHeightAt(cu, cv),
    neighbors3x3 = nb,
    displayFeet = S(feetDisplay), canonicalFeet = S(feetCanon), displayColumnTop = S(sdisp), canonicalColumnTop = S(scanon),
    displayMinusCanonicalFeet = S(feetDisplay - feetCanon),
    explorerGroundPoint = S(groundPt), trySurfaceGroundPoint = S(surfPt), playerWorld = S(playerWorld),
    grounded, covered = (bool)GE("_covered"), inCave = e.InCave,
    displayChunkKey = new[] { key.x, key.y }, hasDispChunk, dispRendererEnabled = dispRenderer != null && dispRenderer.enabled, dispChunkVerts = dispVerts, displayChunkCount = chunks.Count,
    collisionChunkCount = coll.Count, collisionObjects = collObjs,
    displaySurfaceHitFeetRelBlocks = dispTop, displayMeshesTested = rd.meshes, displayTrisTested = rd.tris,
    physicalSurfaceHitFeetRelBlocks = collTop, collMeshesTested = rc.meshes, collTrisTested = rc.tris,
    note = "표시/물리 표면 상대 높이는 발 위치에서 -up 광선이 닿은 가장 높은 삼각형의 발 대비 상대 높이(블록). null=히트 없음(그 구획에 삼각형 없음).",
    cam = cam == null ? "none" : $"{cam.transform.position.x:R},{cam.transform.position.y:R},{cam.transform.position.z:R}",
    time = Time.timeScale
};
