// T1 r3 R2-1: 실제 소품 생성 경로 측정(검증 전용, 게임 코드·씬·설정 무변경, 훅 없음).
// 실제 DetailWorld.AddDecoration 을 리플렉션으로 호출해 새 MeshBuilder 에 쌓인 실제 정점을 읽는다(게임의 _builder 는 건드리지 않는다).
// 치환: 0 96 0 2376 (열 창 [U0,U1) x [V0,V1)), C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/evidence/20261217-1912-T1-r3/r2-1-props/props-before.jsonl (JSONL 출력 경로, 덮어쓰지 않고 이어 쓴다), 0 (1이면 정점 전체 기록)
// 열 선택은 AddColumn/AddBandColumn 의 AddDecoration 호출 전 조건을 그대로 복제한다(복제한 조건은 출력의 pre 필드로 남긴다).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

var inv = System.Globalization.CultureInfo.InvariantCulture;
string F(double x) => x.ToString("R", inv);
var fl = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
var view = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>();
var ex = view.ActiveExplorer;
var world = (DetailWorld)ex.GetType().GetField("_world", fl).GetValue(ex);
var wt = typeof(DetailWorld);
var surface = (DetailSurface)wt.GetField("_surface", fl).GetValue(world);
var scatter = wt.GetField("_scatter", fl).GetValue(world);
var mbType = wt.GetNestedType("MeshBuilder", BindingFlags.NonPublic);
var sharedBuilder = wt.GetField("_builder", fl).GetValue(world);
var trisField = mbType.GetField("_triangles", fl);
int colorCount = ((Array)trisField.GetValue(sharedBuilder)).Length;
var vertField = mbType.GetField("_vertices", fl);
var addDeco = wt.GetMethod("AddDecoration", fl);
var tryFoot = wt.GetMethod("TryFootprintGround", fl);
var basisAt = wt.GetMethod("BasisAt", fl);
var blend = wt.GetMethod("BlendCoords", fl);
var bandMix = wt.GetMethod("TryBandMix", fl);
var slotBiome = wt.GetMethod("SlotBiomeAt", fl);
var biomeAt = scatter.GetType().GetMethod("BiomeAt", fl);
var biomesField = wt.GetField("_biomes", fl);
bool collisionMode = (bool)wt.GetField("_collisionMode", fl).GetValue(world);
int gridRef = (int)wt.GetField("_gridReference", fl).GetValue(world);
var clearM = mbType.GetMethod("Clear");
object builder = Activator.CreateInstance(mbType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new object[] { colorCount }, null);
Vector3 UpOf(object basis) => (Vector3)basis.GetType().GetProperty("Up").GetValue(basis);

int W = surface.Width;
int u0 = Math.Max(0, int.Parse("0")), u1 = Math.Min(W, int.Parse("96")), v0 = Math.Max(0, int.Parse("0")), v1 = Math.Min(W, int.Parse("2376"));
bool full = "0" == "1";
string outPath = "C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/evidence/20261217-1912-T1-r3/r2-1-props/props-before.jsonl";
int PS = DetailWorld.PropScale, R = DetailWorld.Refine; float BS = DetailWorld.BlockSize;
int floor = surface.GroundFloor, rock = surface.RockHeight;
int scanned = 0, preSkip = 0, placed = 0;
var sb = new StringBuilder();
for (int u = u0; u < u1; u++)
{
    if (u % R != 0) continue;
    for (int v = v0; v < v1; v++)
    {
        if (v % R != 0) continue;
        scanned++;
        int height = surface.HeightAt(u, v);
        if (height == 0) { preSkip++; continue; }
        Int3 source = surface.SourceColumn(u, v);
        bool band = surface.IsInEdgeBand(u + 0.5f, v + 0.5f);
        object biome; string pre;
        bool rocky = height > rock;
        if (band)
        {
            biome = biomeAt.Invoke(scatter, new object[] { source });
            var bm = new object[] { u, v, null }; bool mixed = (bool)bandMix.Invoke(world, bm);
            bool volcano = biomesField.GetValue(world) != null && ((mixed ? bm[2] : slotBiome.Invoke(world, new object[] { source })).ToString() == "Volcano");
            if (rocky && !volcano) { preSkip++; continue; }
            if (world.IsTrunk(u, v)) { preSkip++; continue; }
            pre = "band";
        }
        else
        {
            var bc = new object[] { u, v, 0, 0 }; blend.Invoke(world, bc);
            int bu = (int)bc[2], bv = (int)bc[3];
            Int3 look = bu == u && bv == v ? source : surface.SourceColumn(bu, bv);
            biome = biomeAt.Invoke(scatter, new object[] { look });
            var bm = new object[] { u, v, null }; bool mixed = (bool)bandMix.Invoke(world, bm);
            string colBiome = biomesField.GetValue(world) == null ? "Grass" : (mixed ? bm[2] : slotBiome.Invoke(world, new object[] { look })).ToString();
            bool volcano = colBiome == "Volcano";
            int waterDepth = surface.WaterDepthAt(u, v);
            if ((rocky && !volcano) || height < floor || world.IsTrunk(u, v) || (waterDepth > 2 && surface.ZoneAt(u, v) != SurfaceZone.DeepWater)) { preSkip++; continue; }
            pre = "inner";
        }
        clearM.Invoke(builder, null);
        addDeco.Invoke(world, new object[] { builder, u, v, height, source, biome });
        var verts = (List<Vector3>)vertField.GetValue(builder);
        if (verts.Count == 0) continue;
        placed++;
        // 소품 기준 지면: AddDecoration 이 쓰는 값과 같은 TryFootprintGround(가장 낮은 지면)
        var fp = new object[] { u, v, height, 0 }; bool fpOk = (bool)tryFoot.Invoke(world, fp); int ground = (int)fp[3];
        int hiCol = height;
        for (int i = 0; i < 5; i++) { int far = PS - 1, mid = far / 2; int cu = u + (i == 1 || i == 3 ? far : i == 4 ? mid : 0), cv = v + (i == 2 || i == 3 ? far : i == 4 ? mid : 0); hiCol = Math.Max(hiCol, surface.HeightAt(Math.Min(cu, W - 1), Math.Min(cv, W - 1))); }
        float ccu = u + (PS * 0.5f), ccv = v + (PS * 0.5f);
        Vector3 T = world.ToPosition(ccu, ground, ccv);
        Vector3 n = UpOf(basisAt.Invoke(world, new object[] { ccu, ccv })).normalized;
        double minGap = double.MaxValue, maxGap = double.MinValue; ulong h64 = 14695981039346656037UL;
        double minU = double.MaxValue;
        foreach (var p in verts)
        {
            double g = Vector3.Dot(p - T, n) / BS; if (g < minGap) minGap = g; if (g > maxGap) maxGap = g;
            foreach (float c in new[] { p.x, p.y, p.z }) { uint bits = BitConverter.SingleToUInt32Bits(c); for (int s = 0; s < 4; s++) { h64 ^= (byte)(bits >> (8 * s)); h64 *= 1099511628211UL; } }
        }
        var tris = (Array)trisField.GetValue(builder); var cols = new List<string>();
        for (int c = 0; c < tris.Length; c++) { var l = (List<int>)tris.GetValue(c); if (l != null && l.Count > 0) cols.Add($"{c}:{l.Count / 3}"); }
        var ctr = world.ToColumnPosition(ccu, 0, ccv);
        sb.Append($"{{\"face\":[{surface.FaceNormal.X},{surface.FaceNormal.Y},{surface.FaceNormal.Z}],\"u\":{u},\"v\":{v},\"pre\":\"{pre}\",\"H\":{height},\"ground\":{ground},\"hiCol\":{hiCol},\"sunk\":{surface.SunkDepthAt(u, v)},\"sunkEdge\":{surface.SunkDepthAt(Math.Min(u + PS - 1, W - 1), Math.Min(v + PS - 1, W - 1))},\"nearEdge\":{(u < PS || v < PS || u + PS >= W || v + PS >= W ? 1 : 0)},\"overEdge\":{(u + PS > W || v + PS > W ? 1 : 0)},\"nVerts\":{verts.Count},\"mats\":\"{string.Join(",", cols)}\",\"minGap\":{F(minGap)},\"maxGap\":{F(maxGap)},\"vhash\":\"{h64:x16}\",\"T\":[{F(T.x)},{F(T.y)},{F(T.z)}],\"n\":[{F(n.x)},{F(n.y)},{F(n.z)}]");
        if (full)
        {
            sb.Append(",\"verts\":[" + string.Join(",", verts.Select(p => $"[{F(p.x)},{F(p.y)},{F(p.z)}]")) + "]");
        }
        sb.Append("}\n");
    }
}
Directory.CreateDirectory(Path.GetDirectoryName(outPath));
File.AppendAllText(outPath, sb.ToString(), new UTF8Encoding(false));
return new { W, u0, u1, v0, v1, scanned, preSkip, placed, collisionMode, gridRef, face = surface.FaceNormal.ToString() };
