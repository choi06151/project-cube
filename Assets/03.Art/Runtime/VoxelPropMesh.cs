using System.Collections.Generic;
using UnityEngine;

namespace CUBE.Art
{
    /// <summary>
    /// 작은 큐브를 쌓아 나무·돌·꽃을 한 덩이 메시로 만든다. 둥근 느낌은 큐브 배치로만 낸다.
    /// 피벗은 바닥 중앙이고, 서브메시 번호는 <see cref="Palette"/> 순서와 같다.
    /// </summary>
    public static class VoxelPropMesh
    {
        /// <summary>작은 큐브 한 변(지형 한 칸 = 1).</summary>
        public const float CellSize = 1f / 3f;

        private const int Wood = 0;
        private const int LeafDark = 1;
        private const int LeafMid = 2;
        private const int LeafLight = 3;
        private const int Stone = 4;
        private const int Petal = 5;

        // PROVISIONAL(확정 아님): 따뜻한 시험 팔레트.
        private static readonly Color32[] Colors =
        {
            new(0x8a, 0x5a, 0x44, 255),
            new(0x4f, 0x8a, 0x4c, 255),
            new(0x6c, 0xa6, 0x4e, 255),
            new(0x93, 0xbf, 0x55, 255),
            new(0xb8, 0xa4, 0x9a, 255),
            new(0xf4, 0xd9, 0x8a, 255),
        };

        private static readonly Vector3Int[] Directions =
        {
            Vector3Int.up, Vector3Int.down, Vector3Int.left, Vector3Int.right, new(0, 0, 1), new(0, 0, -1),
        };

        /// <summary>서브메시별 색.</summary>
        public static IReadOnlyList<Color32> Palette => Colors;

        /// <summary>줄기 위에 큐브 뭉치 세 개를 얹은 나무. 같은 <paramref name="seed"/>는 같은 모양이다.</summary>
        public static Mesh Tree(int seed)
        {
            var cells = new Dictionary<Vector3Int, int>();
            int trunk = 6 + (seed & 1);
            for (int y = 0; y < trunk; y++)
            {
                cells[new Vector3Int(0, y, 0)] = Wood;
                cells[new Vector3Int(-1, y, 0)] = Wood;
                cells[new Vector3Int(0, y, -1)] = Wood;
                cells[new Vector3Int(-1, y, -1)] = Wood;
            }

            int side = (seed & 2) == 0 ? 1 : -1;
            AddBlob(cells, new Vector3(0f, trunk + 2.5f, 0f), new Vector3(4.4f, 3.4f, 4.4f), seed);
            AddBlob(cells, new Vector3(2.5f * side, trunk + 1f, -1f), new Vector3(2.8f, 2.2f, 2.8f), seed + 1);
            AddBlob(cells, new Vector3(-1f * side, trunk + 5f, 0.5f), new Vector3(2.8f, 2.4f, 2.8f), seed + 2);
            return Build(cells);
        }

        /// <summary>낮은 돌무더기.</summary>
        public static Mesh Rock(int seed)
        {
            var cells = new Dictionary<Vector3Int, int>();
            for (int x = -1; x <= 0; x++)
            {
                for (int z = -1; z <= 0; z++)
                {
                    cells[new Vector3Int(x, 0, z)] = Stone;
                }
            }

            cells[new Vector3Int((seed & 1) - 1, 1, (seed >> 1 & 1) - 1)] = Stone;
            cells[new Vector3Int(1, 0, (seed >> 2 & 1) - 1)] = Stone;
            return Build(cells);
        }

        /// <summary>줄기 한 칸에 꽃머리 한 칸. 크기는 호출하는 쪽에서 줄인다.</summary>
        public static Mesh Flower()
        {
            return Build(new Dictionary<Vector3Int, int>
            {
                [Vector3Int.zero] = LeafMid,
                [Vector3Int.up] = Petal,
            });
        }

        private static void AddBlob(Dictionary<Vector3Int, int> cells, Vector3 center, Vector3 radius, int seed)
        {
            Vector3Int min = Vector3Int.FloorToInt(center - radius);
            Vector3Int max = Vector3Int.CeilToInt(center + radius);
            for (int x = min.x; x <= max.x; x++)
            {
                for (int y = min.y; y <= max.y; y++)
                {
                    for (int z = min.z; z <= max.z; z++)
                    {
                        var offset = new Vector3(x + 0.5f - center.x, y + 0.5f - center.y, z + 0.5f - center.z);
                        float distance = new Vector3(offset.x / radius.x, offset.y / radius.y, offset.z / radius.z).magnitude;
                        int hash = Hash(x, y, z, seed);

                        // 겉면을 조금 들쭉날쭉하게 해 매끈한 공처럼 보이지 않게 한다.
                        if (distance > 1f - hash % 3 * 0.07f)
                        {
                            continue;
                        }

                        // 색은 2칸 묶음으로 골라 잔점무늬가 되지 않게 한다. 위는 밝게, 아래는 어둡게.
                        float tone = offset.y / radius.y + Hash(x >> 1, y >> 1, z >> 1, seed) % 5 * 0.12f;
                        cells[new Vector3Int(x, y, z)] = tone > 0.6f ? LeafLight : tone > -0.05f ? LeafMid : LeafDark;
                    }
                }
            }
        }

        private static int Hash(int x, int y, int z, int seed)
        {
            return (x * 73856093 ^ y * 19349663 ^ z * 83492791 ^ seed * 2654435) & 0x7fffffff;
        }

        private static Mesh Build(Dictionary<Vector3Int, int> cells)
        {
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>[Colors.Length];
            for (int i = 0; i < triangles.Length; i++)
            {
                triangles[i] = new List<int>();
            }

            foreach (KeyValuePair<Vector3Int, int> cell in cells)
            {
                foreach (Vector3Int direction in Directions)
                {
                    if (cells.ContainsKey(cell.Key + direction))
                    {
                        continue;
                    }

                    Vector3 normal = direction;
                    Vector3 tangent = direction.y != 0 ? Vector3.right : Vector3.up;
                    Vector3 bitangent = Vector3.Cross(normal, tangent);
                    Vector3 face = (Vector3)cell.Key + Vector3.one * 0.5f + normal * 0.5f;
                    int first = vertices.Count;
                    vertices.Add((face + (-tangent - bitangent) * 0.5f) * CellSize);
                    vertices.Add((face + (tangent - bitangent) * 0.5f) * CellSize);
                    vertices.Add((face + (tangent + bitangent) * 0.5f) * CellSize);
                    vertices.Add((face + (-tangent + bitangent) * 0.5f) * CellSize);
                    for (int i = 0; i < 4; i++)
                    {
                        normals.Add(normal);
                    }

                    triangles[cell.Value].AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
                }
            }

            var mesh = new Mesh { name = "VoxelProp", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.subMeshCount = triangles.Length;
            for (int i = 0; i < triangles.Length; i++)
            {
                mesh.SetTriangles(triangles[i], i);
            }

            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
