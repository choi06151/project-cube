// 바닥 소품 전후 비교: 고정 시드의 여섯 면 전체 칸에 바닥 소품만 쌓아 정점·삼각형·접지 그림자를 해시한다.
var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
var type = System.Type.GetType("CUBE.WorldSelect.DetailWorld, CUBE.WorldSelect", true);
var builderType = type.GetNestedType("MeshBuilder", flags);
var layout = CUBE.World.RunLayout.ForSeed(12301);
var terrain = new CUBE.World.TerrainField(12301, CUBE.World.SlotScale.DefaultSlotCells, layout.Biomes);
int refine = CUBE.World.SlotScale.DetailRefine;
var look = new CUBE.WorldSelect.DetailLookProfile();
void Set(string name, object value) { var p = look.GetType().GetProperty(name); p.SetValue(look, value); }
Set("Graytail", true); Set("ShapedLandmarks", true); Set("VoxelCrowns", true);
var names = type.GetMethod("AddBiomeFloorCell", flags) != null
    ? new[] { "AddBiomeFloorCell" }
    : new[] { "AddForestFloorCell", "AddSnowFloorCell", "AddDesertFloorCell", "AddVolcanoFloorCell", "AddCrystalFloorCell", "AddMushroomFloorCell" };
var methods = System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(names, n => type.GetMethod(n, flags)));
var output = new System.Text.StringBuilder();
var normals = new[] { new CUBE.World.Int3(1,0,0), new CUBE.World.Int3(-1,0,0), new CUBE.World.Int3(0,1,0), new CUBE.World.Int3(0,-1,0), new CUBE.World.Int3(0,0,1), new CUBE.World.Int3(0,0,-1) };
var parent = new UnityEngine.GameObject("floorhash");
try
{
    foreach (var normal in normals)
    {
        var surface = new CUBE.World.DetailSurface(terrain, layout.Start, normal, refine);
        var world = System.Activator.CreateInstance(type, flags, null, new object[] { parent.transform, surface, new CUBE.World.DetailScatter(12301), layout.Biomes }, null);
        type.GetField("_lookProfile", flags).SetValue(world, look);
        var builder = System.Activator.CreateInstance(builderType, flags, null, new object[] { (int)type.GetField("TotalPaletteCount", flags).GetRawConstantValue() }, null);
        var sourceColumn = surface.GetType().GetMethod("SourceColumn", new[] { typeof(int), typeof(int) });
        for (int v = 0; v < surface.Width; v += refine)
        for (int u = 0; u < surface.Width; u += refine)
        {
            var source = sourceColumn.Invoke(surface, new object[] { u, v });
            var args = new object[] { builder, u, v, source };
            foreach (var m in methods) m.Invoke(world, args);
        }
        unchecked
        {
            ulong h = 1469598103934665603UL;
            void Mix(float f) { h = (h ^ (uint)System.BitConverter.SingleToInt32Bits(f)) * 1099511628211UL; }
            var verts = (System.Collections.Generic.List<UnityEngine.Vector3>)builderType.GetField("_vertices", flags).GetValue(builder);
            var uvs = (System.Collections.Generic.List<UnityEngine.Vector2>)builderType.GetField("_uvs", flags).GetValue(builder);
            var tris = (System.Collections.Generic.List<int>[])builderType.GetField("_triangles", flags).GetValue(builder);
            foreach (var p in verts) { Mix(p.x); Mix(p.y); Mix(p.z); }
            foreach (var p in uvs) { Mix(p.x); Mix(p.y); }
            for (int i = 0; i < tris.Length; i++) if (tris[i] != null) foreach (var t in tris[i]) { Mix(i); Mix(t); }
            var boards = (System.Collections.IList)type.GetField("_billboardBuffer", flags).GetValue(world);
            foreach (var b in boards)
                foreach (var f in b.GetType().GetFields(flags & ~System.Reflection.BindingFlags.Static))
                {
                    var val = f.GetValue(b);
                    if (val is UnityEngine.Vector3 p) { Mix(p.x); Mix(p.y); Mix(p.z); }
                    else if (val is float s) Mix(s);
                    else if (val is UnityEngine.Color c) { Mix(c.r); Mix(c.a); }
                }
            output.AppendLine($"face {normal.X},{normal.Y},{normal.Z}: biome={layout.Biomes.GetType().Name} verts={verts.Count} boards={boards.Count} hash={h:x16}");
        }
    }
}
finally { UnityEngine.Object.DestroyImmediate(parent); }

return output.ToString();
