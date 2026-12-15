using System.Collections.Generic;
using CUBE.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace CUBE.WorldSelect
{
    // 큐브 전체 뷰의 떠다니는 작은 입자(불씨·포자·눈송이·반딧불·수정 반짝임·모래먼지).
    // 슬롯 메시의 자식이라 층을 돌리면 함께 움직이고, 움직임은 전부 셰이더가 만든다(프레임마다 CPU 일이 없다).
    // 2026-12-15 큐브 화면 "살아 있는 요소". PROVISIONAL(확정 아님): 종류별 확률·크기·속도는 시험값이다.
    public sealed partial class CubeTerrainRenderer
    {
        // 입자 후보 격자 한 칸(격자 칸 수)과 입자 크기(큐브 좌표 단위, 슬롯 한 변이 1).
        private const int MoteBucket = 3;
        private const float MoteSize = 0.013f;

        private readonly MeshRenderer[] _moteRenderers = new MeshRenderer[CubePlacement.SlotCount];
        private readonly Mesh[] _moteMeshes = new Mesh[CubePlacement.SlotCount];
        private Material _moteMaterial;

        /// <summary>입자의 씨앗. Kind: 0 불씨, 1 포자, 2 눈송이, 3 반딧불·꽃가루, 4 수정 반짝임, 5 모래먼지.</summary>
        internal readonly struct MoteSeed
        {
            public MoteSeed(Vector3 position, Vector3 up, float phase, int kind)
            {
                Position = position;
                Up = up;
                Phase = phase;
                Kind = kind;
            }

            public Vector3 Position { get; }

            public Vector3 Up { get; }

            public float Phase { get; }

            public int Kind { get; }
        }

        // 군계별 입자 종류와 놓일 확률. 입자가 없는 군계면 false.
        private static bool MoteFor(BiomeKind biome, out int kind, out float chance)
        {
            kind = 0;
            chance = 0.0f;
            switch (biome)
            {
                case BiomeKind.Volcano:
                    kind = 0;
                    // 2026-12-15 용암 면 노란 점이 잡음처럼 보여 0.06 → 0.02. PROVISIONAL(확정 아님).
                    chance = 0.02f;
                    return true;
                case BiomeKind.Mushroom:
                    kind = 1;
                    chance = 0.10f;
                    return true;
                case BiomeKind.Snow:
                    kind = 2;
                    chance = 0.08f;
                    return true;
                case BiomeKind.Ice:
                    kind = 2;
                    chance = 0.05f;
                    return true;
                case BiomeKind.Forest:
                    kind = 3;
                    chance = 0.07f;
                    return true;
                case BiomeKind.Grass:
                    kind = 3;
                    chance = 0.04f;
                    return true;
                case BiomeKind.Crystal:
                    kind = 4;
                    chance = 0.10f;
                    return true;
                case BiomeKind.Desert:
                    kind = 5;
                    chance = 0.04f;
                    return true;
                default:
                    return false;
            }
        }

        // 한 면에서 후보 격자마다 결정적으로 입자 씨앗을 놓는다(지면 바로 위, 그 면의 바깥 방향이 위).
        private static void AddMotes(
            TerrainField terrain,
            BiomeMap biomes,
            int slotId,
            int dirIndex,
            int axis,
            int sign,
            int t1,
            int t2,
            int[,] top,
            Int3 first,
            int stride,
            int sampleOffset,
            int gridSize,
            List<MoteSeed> motes)
        {
            for (int bu = 0; (bu * MoteBucket) < gridSize; bu++)
            {
                for (int bv = 0; (bv * MoteBucket) < gridSize; bv++)
                {
                    int p = (bu * MoteBucket) + (MoteBucket / 2);
                    int q = (bv * MoteBucket) + (MoteBucket / 2);
                    if (p >= gridSize || q >= gridSize)
                    {
                        continue;
                    }

                    int a = top[p, q];
                    if (a == int.MinValue)
                    {
                        continue;
                    }

                    Int3 worldCell = WorldCellOf(first, stride, sampleOffset, axis, t1, t2, a, p, q);
                    if (!MoteFor(terrain.BiomeAt(worldCell, biomes), out int kind, out float chance))
                    {
                        continue;
                    }

                    uint h = Hash(terrain.Seed, slotId, dirIndex, bu + 301, bv + 307);
                    if (((h >> 3) % 1000u) / 1000f > chance)
                    {
                        continue;
                    }

                    float jitterP = (((h >> 13) % 100u) / 100f) - 0.5f;
                    float jitterQ = (((h >> 19) % 100u) / 100f) - 0.5f;
                    float plane = sign > 0 ? a + 1f : a;
                    float sideP = p + 0.5f + (jitterP * MoteBucket);
                    float sideQ = q + 0.5f + (jitterQ * MoteBucket);
                    var cell = new Vector3(
                        axis == 0 ? plane : t1 == 0 ? sideP : sideQ,
                        axis == 1 ? plane : t1 == 1 ? sideP : sideQ,
                        axis == 2 ? plane : t1 == 2 ? sideP : sideQ);
                    var up = new Vector3(axis == 0 ? sign : 0f, axis == 1 ? sign : 0f, axis == 2 ? sign : 0f);
                    motes.Add(new MoteSeed((cell / gridSize) - (Vector3.one * 0.5f), up, ((h >> 25) % 1000u) / 1000f, kind));
                }
            }
        }

        private void CreateMoteObject(int slotId, Transform slot)
        {
            _moteMaterial ??= CreateMoteMaterial();
            var child = new GameObject("Motes");
            child.transform.SetParent(slot, false);
            _moteMeshes[slotId] = new Mesh { name = $"SlotMotes {slotId}" };
            child.AddComponent<MeshFilter>().sharedMesh = _moteMeshes[slotId];
            MeshRenderer renderer = child.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = _moteMaterial;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            _moteRenderers[slotId] = renderer;
        }

        private static Material CreateMoteMaterial()
        {
            Shader shader = Resources.Load<Shader>("Overview/OverviewMotes");
            if (shader == null)
            {
                return null;
            }

            return new Material(shader) { name = "OverviewMotes" };
        }

        // 씨앗마다 사각형 하나. 위치는 씨앗 한 점이고 모서리 번호·위상·종류는 UV 로 보낸다(셰이더가 카메라를 향하게 펼친다).
        private void ApplyMotes(int slotId, List<MoteSeed> seeds)
        {
            Mesh mesh = _moteMeshes[slotId];
            mesh.Clear();
            if (seeds == null || seeds.Count == 0 || _moteMaterial == null)
            {
                return;
            }

            int count = seeds.Count;
            var vertices = new Vector3[count * 4];
            var normals = new Vector3[count * 4];
            var corners = new Vector4[count * 4];
            var info = new Vector4[count * 4];
            var triangles = new int[count * 6];
            Vector2[] cornerOffsets = { new(-1f, -1f), new(1f, -1f), new(1f, 1f), new(-1f, 1f) };
            for (int i = 0; i < count; i++)
            {
                MoteSeed seed = seeds[i];
                for (int c = 0; c < 4; c++)
                {
                    int v = (i * 4) + c;
                    vertices[v] = seed.Position;
                    normals[v] = seed.Up;
                    corners[v] = new Vector4(cornerOffsets[c].x, cornerOffsets[c].y, seed.Phase, seed.Kind);
                    info[v] = new Vector4(MoteSize, 0f, 0f, 0f);
                }

                int t = i * 6;
                int b = i * 4;
                triangles[t] = b;
                triangles[t + 1] = b + 1;
                triangles[t + 2] = b + 2;
                triangles[t + 3] = b;
                triangles[t + 4] = b + 2;
                triangles[t + 5] = b + 3;
            }

            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.SetUVs(0, corners);
            mesh.SetUVs(1, info);
            mesh.triangles = triangles;

            // 입자는 씨앗에서 위로 조금 떠오르므로 경계를 넉넉히 둔다.
            mesh.RecalculateBounds();
            Bounds bounds = mesh.bounds;
            bounds.Expand(0.4f);
            mesh.bounds = bounds;
        }

        private void DisposeMotes()
        {
            foreach (Mesh mesh in _moteMeshes)
            {
                if (mesh != null)
                {
                    UnityEngine.Object.Destroy(mesh);
                }
            }

            if (_moteMaterial != null)
            {
                UnityEngine.Object.Destroy(_moteMaterial);
            }
        }
    }
}
