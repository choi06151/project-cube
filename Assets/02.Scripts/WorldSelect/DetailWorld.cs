using System;
using System.Collections.Generic;
using CUBE.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 상세 지면(<see cref="DetailSurface"/>)을 블록 1개 = 1 단위의 메시로 그린다. 캐릭터 주변 구획만 만들고 멀어지면 지운다.
    /// 나무·꽃·작은 바위는 원본 지형 위치로 정해 슬롯과 함께 움직인다. 좌표는 면 좌표 (u, h, v) 이고 h 가 위다.
    /// </summary>
    public sealed class DetailWorld : IDisposable
    {
        // PROVISIONAL(확정 아님): 배치·색 수치는 모두 시험용이다(색은 DioramaTestView 의 파스텔 팔레트).
        private const int ChunkSize = 16;
        private const int TreeGrid = 9;
        private const int TreePercent = 45;
        private const int EdgeCliff = 6;
        private const int RockHeight = DetailSurface.BaseHeight + (3 * DetailSurface.BlocksPerLevel) + 2;

        private const int Grass = 0;
        private const int Rock = 3;
        private const int Dirt = 6;
        private const int Leaf = 9;
        private const int Wood = 12;
        private const int Stone = 15;
        private const int Flower = 16;
        private const int FlowerCount = 4;

        private static readonly Color[] Palette =
        {
            new(0.66f, 0.84f, 0.52f), new(0.60f, 0.80f, 0.50f), new(0.70f, 0.86f, 0.56f),
            new(0.82f, 0.80f, 0.88f), new(0.78f, 0.77f, 0.86f), new(0.86f, 0.84f, 0.92f),
            new(0.80f, 0.66f, 0.52f), new(0.75f, 0.61f, 0.48f), new(0.84f, 0.70f, 0.56f),
            new(0.45f, 0.74f, 0.50f), new(0.50f, 0.78f, 0.54f), new(0.42f, 0.70f, 0.48f),
            new(0.66f, 0.50f, 0.40f), new(0.60f, 0.45f, 0.36f), new(0.60f, 0.45f, 0.36f),
            new(0.74f, 0.72f, 0.80f),
            new(1f, 0.72f, 0.82f), new(1f, 0.93f, 0.62f), new(0.98f, 0.98f, 1f), new(0.80f, 0.74f, 1f),
        };

        private static readonly Vector3Int[] Sides =
        {
            new(1, 0, 0), new(-1, 0, 0), new(0, 0, 1), new(0, 0, -1),
        };

        private static readonly Vector3Int[] Directions =
        {
            new(1, 0, 0), new(-1, 0, 0), new(0, 1, 0), new(0, -1, 0), new(0, 0, 1), new(0, 0, -1),
        };

        private readonly DetailSurface _surface;
        private readonly Transform _root;
        private readonly Material[] _materials = new Material[Palette.Length];
        private readonly Dictionary<Vector2Int, GameObject> _chunks = new();
        private readonly Dictionary<Vector2Int, Vector2Int?> _trees = new();
        private readonly List<Vector2Int> _stale = new();

        public DetailWorld(Transform parent, DetailSurface surface)
        {
            _surface = surface;
            _root = new GameObject("DetailWorld").transform;
            _root.SetParent(parent, false);

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            for (int i = 0; i < Palette.Length; i++)
            {
                var material = new Material(shader);
                material.SetColor("_BaseColor", Palette[i]);
                material.SetFloat("_Smoothness", 0f);
                material.SetFloat("_Metallic", 0f);
                _materials[i] = material;
            }
        }

        public bool Visible
        {
            set => _root.gameObject.SetActive(value);
        }

        /// <summary>면 좌표(블록) → 월드 위치. 면의 가운데가 x·z 원점이다.</summary>
        public Vector3 ToPosition(float u, float h, float v)
        {
            float half = _surface.Width * 0.5f;
            return new Vector3(u - half, h, v - half);
        }

        /// <summary>보행용: 지면 속이거나 나무 줄기인가.</summary>
        public bool IsSolid(Int3 cell)
        {
            int height = _surface.HeightAt(cell.X, cell.Z);
            return cell.Y < height || (cell.Y < height + 3 && IsTrunk(cell.X, cell.Z));
        }

        public bool IsTrunk(int u, int v)
        {
            Vector2Int? tree = TreeIn(new Vector2Int(u / TreeGrid, v / TreeGrid));
            return tree.HasValue && tree.Value.x == u && tree.Value.y == v;
        }

        /// <summary>(u, v) 주변 반경 안의 구획을 만들고 멀리 있는 구획을 지운다.</summary>
        /// <param name="budget">이번에 새로 만들 최대 구획 수.</param>
        public void Stream(float u, float v, float radius, int budget)
        {
            int last = (_surface.Width - 1) / ChunkSize;
            int minU = Mathf.Max(0, Mathf.FloorToInt((u - radius) / ChunkSize));
            int maxU = Mathf.Min(last, Mathf.FloorToInt((u + radius) / ChunkSize));
            int minV = Mathf.Max(0, Mathf.FloorToInt((v - radius) / ChunkSize));
            int maxV = Mathf.Min(last, Mathf.FloorToInt((v + radius) / ChunkSize));
            for (int x = minU; x <= maxU && budget > 0; x++)
            {
                for (int z = minV; z <= maxV && budget > 0; z++)
                {
                    var key = new Vector2Int(x, z);
                    if (!_chunks.ContainsKey(key))
                    {
                        _chunks[key] = BuildChunk(key);
                        budget--;
                    }
                }
            }

            _stale.Clear();
            float keep = radius + (ChunkSize * 2);
            foreach (Vector2Int key in _chunks.Keys)
            {
                float centerU = (key.x + 0.5f) * ChunkSize;
                float centerV = (key.y + 0.5f) * ChunkSize;
                if (Mathf.Abs(centerU - u) > keep || Mathf.Abs(centerV - v) > keep)
                {
                    _stale.Add(key);
                }
            }

            foreach (Vector2Int key in _stale)
            {
                DestroyChunk(_chunks[key]);
                _chunks.Remove(key);
            }
        }

        public void Dispose()
        {
            foreach (GameObject chunk in _chunks.Values)
            {
                DestroyChunk(chunk);
            }

            _chunks.Clear();
            foreach (Material material in _materials)
            {
                UnityEngine.Object.Destroy(material);
            }

            UnityEngine.Object.Destroy(_root.gameObject);
        }

        private static void DestroyChunk(GameObject chunk)
        {
            UnityEngine.Object.Destroy(chunk.GetComponent<MeshFilter>().sharedMesh);
            UnityEngine.Object.Destroy(chunk);
        }

        private static int Hash(Int3 value, int salt)
        {
            unchecked
            {
                uint hash = ((uint)value.X * 73856093u) ^ ((uint)value.Y * 19349663u) ^ ((uint)value.Z * 83492791u) ^ ((uint)salt * 2654435761u);
                hash ^= hash >> 13;
                hash *= 0x85EBCA6Bu;
                hash ^= hash >> 16;
                return (int)(hash & 0x7fffffffu);
            }
        }

        // 격자 한 칸에 나무가 있으면 그 줄기 열. 평평한 풀밭에만 선다.
        private Vector2Int? TreeIn(Vector2Int grid)
        {
            if (_trees.TryGetValue(grid, out Vector2Int? cached))
            {
                return cached;
            }

            Vector2Int? tree = null;
            int centerU = (grid.x * TreeGrid) + (TreeGrid / 2);
            int centerV = (grid.y * TreeGrid) + (TreeGrid / 2);
            if (centerU < _surface.Width - 2 && centerV < _surface.Width - 2)
            {
                int hash = Hash(_surface.SourceColumn(centerU, centerV), 1);
                int u = centerU + ((hash >> 8) % 5) - 2;
                int v = centerV + ((hash >> 16) % 5) - 2;
                int height = _surface.HeightAt(u, v);
                bool flat = height < RockHeight
                    && _surface.HeightAt(u - 1, v) == height && _surface.HeightAt(u + 1, v) == height
                    && _surface.HeightAt(u, v - 1) == height && _surface.HeightAt(u, v + 1) == height;
                if (hash % 100 < TreePercent && flat)
                {
                    tree = new Vector2Int(u, v);
                }
            }

            _trees[grid] = tree;
            return tree;
        }

        private GameObject BuildChunk(Vector2Int key)
        {
            var builder = new MeshBuilder(Palette.Length);
            int firstU = key.x * ChunkSize;
            int firstV = key.y * ChunkSize;
            for (int u = firstU; u < Mathf.Min(firstU + ChunkSize, _surface.Width); u++)
            {
                for (int v = firstV; v < Mathf.Min(firstV + ChunkSize, _surface.Width); v++)
                {
                    AddColumn(builder, u, v);
                    if (IsTrunk(u, v))
                    {
                        AddTree(builder, u, v);
                    }
                }
            }

            var chunk = new GameObject($"Chunk {key.x},{key.y}");
            chunk.transform.SetParent(_root, false);
            Mesh mesh = builder.Build(out List<int> used);
            chunk.AddComponent<MeshFilter>().sharedMesh = mesh;
            var materials = new Material[used.Count];
            for (int i = 0; i < used.Count; i++)
            {
                materials[i] = _materials[used[i]];
            }

            chunk.AddComponent<MeshRenderer>().sharedMaterials = materials;
            return chunk;
        }

        private void AddColumn(MeshBuilder builder, int u, int v)
        {
            int height = _surface.HeightAt(u, v);
            bool rocky = height >= RockHeight;
            int surfaceColor = rocky ? Rock : Grass;
            builder.AddFace(ToPosition(u + 0.5f, height - 0.5f, v + 0.5f), Vector3.one, Vector3Int.up, surfaceColor + Shade(u, height - 1, v));

            foreach (Vector3Int side in Sides)
            {
                int nextU = u + side.x;
                int nextV = v + side.z;
                bool outside = (uint)nextU >= _surface.Width || (uint)nextV >= _surface.Width;
                int next = outside ? height - EdgeCliff : _surface.HeightAt(nextU, nextV);
                for (int h = next; h < height; h++)
                {
                    int color = h == height - 1 ? surfaceColor : rocky ? Rock : Dirt;
                    builder.AddFace(ToPosition(u + 0.5f, h + 0.5f, v + 0.5f), Vector3.one, side, color + Shade(u, h, v));
                }
            }

            if (rocky || IsTrunk(u, v))
            {
                return;
            }

            int hash = Hash(_surface.SourceColumn(u, v), 2);
            float offsetU = 0.2f + ((hash >> 4) % 100 * 0.006f);
            float offsetV = 0.2f + ((hash >> 11) % 100 * 0.006f);
            if (hash % 29 == 0)
            {
                builder.AddBox(ToPosition(u + offsetU, height + 0.14f, v + offsetV), 0.28f, Flower + ((hash >> 7) % FlowerCount));
            }
            else if (hash % 97 == 1)
            {
                builder.AddBox(ToPosition(u + 0.5f, height + 0.22f, v + 0.5f), 0.55f, Stone);
            }
        }

        // 줄기 3칸, 그 위 3×3 잎 두 겹과 꼭대기 한 칸(DioramaTestView 의 나무와 같은 모양).
        private void AddTree(MeshBuilder builder, int u, int v)
        {
            int ground = _surface.HeightAt(u, v);
            var voxels = new Dictionary<Vector3Int, int>();
            for (int i = 0; i < 3; i++)
            {
                voxels[new Vector3Int(u, ground + i, v)] = Wood;
            }

            for (int du = -1; du <= 1; du++)
            {
                for (int dv = -1; dv <= 1; dv++)
                {
                    voxels[new Vector3Int(u + du, ground + 2, v + dv)] = Leaf;
                    voxels[new Vector3Int(u + du, ground + 3, v + dv)] = Leaf;
                }
            }

            voxels[new Vector3Int(u, ground + 4, v)] = Leaf;
            foreach (KeyValuePair<Vector3Int, int> voxel in voxels)
            {
                Vector3Int cell = voxel.Key;
                foreach (Vector3Int direction in Directions)
                {
                    if (!voxels.ContainsKey(cell + direction))
                    {
                        builder.AddFace(
                            ToPosition(cell.x + 0.5f, cell.y + 0.5f, cell.z + 0.5f),
                            Vector3.one,
                            direction,
                            voxel.Value + Shade(cell.x, cell.y, cell.z));
                    }
                }
            }
        }

        private int Shade(int u, int h, int v)
        {
            return Hash(new Int3(u, h, v), 3) % 3;
        }

        private sealed class MeshBuilder
        {
            private readonly List<Vector3> _vertices = new();
            private readonly List<Vector3> _normals = new();
            private readonly List<int>[] _triangles;

            public MeshBuilder(int colorCount)
            {
                _triangles = new List<int>[colorCount];
            }

            public void AddBox(Vector3 center, float size, int color)
            {
                foreach (Vector3Int direction in Directions)
                {
                    if (direction != Vector3Int.down)
                    {
                        AddFace(center, Vector3.one * size, direction, color);
                    }
                }
            }

            public void AddFace(Vector3 boxCenter, Vector3 boxSize, Vector3Int direction, int color)
            {
                Vector3 normal = direction;
                Vector3 side = direction.y != 0 ? Vector3.right : Vector3.up;
                Vector3 other = Vector3.Cross(normal, side);
                Vector3 center = boxCenter + (Vector3.Scale(normal, boxSize) * 0.5f);
                Vector3 halfSide = Vector3.Scale(side, boxSize) * 0.5f;
                Vector3 halfOther = Vector3.Scale(other, boxSize) * 0.5f;

                int start = _vertices.Count;
                _vertices.Add(center - halfSide - halfOther);
                _vertices.Add(center + halfSide - halfOther);
                _vertices.Add(center + halfSide + halfOther);
                _vertices.Add(center - halfSide + halfOther);
                for (int i = 0; i < 4; i++)
                {
                    _normals.Add(normal);
                }

                List<int> triangles = _triangles[color] ??= new List<int>();
                triangles.Add(start);
                triangles.Add(start + 1);
                triangles.Add(start + 2);
                triangles.Add(start);
                triangles.Add(start + 2);
                triangles.Add(start + 3);
            }

            public Mesh Build(out List<int> usedColors)
            {
                var mesh = new Mesh { name = "DetailChunk", indexFormat = IndexFormat.UInt32 };
                mesh.SetVertices(_vertices);
                mesh.SetNormals(_normals);
                usedColors = new List<int>();
                for (int i = 0; i < _triangles.Length; i++)
                {
                    if (_triangles[i] != null)
                    {
                        usedColors.Add(i);
                    }
                }

                mesh.subMeshCount = usedColors.Count;
                for (int i = 0; i < usedColors.Count; i++)
                {
                    mesh.SetTriangles(_triangles[usedColors[i]], i);
                }

                mesh.RecalculateBounds();
                return mesh;
            }
        }
    }
}
