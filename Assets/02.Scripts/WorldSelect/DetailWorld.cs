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

        /// <summary>나무·장식·캐릭터의 한 단위가 차지하는 지형 블록 수. 지형 큐브가 그만큼 잘게 보인다.</summary>
        public const int PropScale = 2;

        private const int TreeGrid = 6 * PropScale;
        private const int TrunkHeight = 3 * PropScale;
        private const int EdgeCliff = 6;
        // 지면 윗면 아래 이 블록 수까지의 옆면은 흙, 더 깊으면 돌.
        private const int SoilDepth = 3;

        private const int Grass = 0;
        private const int Rock = 3;
        private const int Dirt = 6;
        private const int Leaf = 9;
        private const int Wood = 12;
        private const int Stone = 15;
        private const int Flower = 16;
        private const int FlowerCount = 4;

        // 지대별 땅 색(명도 3단), 잎 색(명도 3단), 버섯, 눈. 번호는 아래 팔레트 순서와 같다.
        private const int GrassForest = 20;
        private const int GrassFlowerField = 23;
        private const int GrassBoulder = 26;
        private const int GrassAutumn = 29;
        private const int GrassBlossom = 32;
        private const int LeafPine = 35;
        private const int LeafAutumn = 38;
        private const int LeafBlossom = 41;
        private const int MushroomCap = 44;
        private const int MushroomStem = 45;
        private const int Snow = 46;

        private static readonly Color[] Palette =
        {
            new(0.66f, 0.84f, 0.52f), new(0.60f, 0.80f, 0.50f), new(0.70f, 0.86f, 0.56f),
            new(0.82f, 0.80f, 0.88f), new(0.78f, 0.77f, 0.86f), new(0.86f, 0.84f, 0.92f),
            new(0.64f, 0.47f, 0.33f), new(0.60f, 0.43f, 0.30f), new(0.68f, 0.51f, 0.36f),
            new(0.45f, 0.74f, 0.50f), new(0.50f, 0.78f, 0.54f), new(0.42f, 0.70f, 0.48f),
            new(0.66f, 0.50f, 0.40f), new(0.60f, 0.45f, 0.36f), new(0.60f, 0.45f, 0.36f),
            new(0.56f, 0.54f, 0.62f),
            new(1f, 0.72f, 0.82f), new(1f, 0.93f, 0.62f), new(0.98f, 0.98f, 1f), new(0.80f, 0.74f, 1f),
            new(0.52f, 0.74f, 0.46f), new(0.48f, 0.70f, 0.44f), new(0.56f, 0.78f, 0.50f),
            new(0.78f, 0.90f, 0.60f), new(0.74f, 0.88f, 0.58f), new(0.82f, 0.93f, 0.64f),
            new(0.68f, 0.76f, 0.56f), new(0.64f, 0.72f, 0.54f), new(0.72f, 0.80f, 0.60f),
            new(0.80f, 0.80f, 0.50f), new(0.76f, 0.76f, 0.46f), new(0.84f, 0.84f, 0.54f),
            new(0.72f, 0.88f, 0.70f), new(0.68f, 0.85f, 0.67f), new(0.76f, 0.91f, 0.73f),
            new(0.30f, 0.58f, 0.46f), new(0.34f, 0.62f, 0.48f), new(0.27f, 0.54f, 0.43f),
            new(0.96f, 0.62f, 0.30f), new(0.92f, 0.48f, 0.28f), new(0.98f, 0.74f, 0.36f),
            new(1.00f, 0.76f, 0.84f), new(0.98f, 0.70f, 0.80f), new(1.00f, 0.82f, 0.88f),
            new(0.92f, 0.36f, 0.38f), new(0.97f, 0.93f, 0.82f),
            new(0.97f, 0.98f, 1.00f), new(0.93f, 0.95f, 0.99f), new(1.00f, 1.00f, 1.00f),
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
        private readonly Dictionary<Vector2Int, PlacedTree?> _trees = new();
        private readonly DetailScatter _scatter;
        private readonly List<Vector2Int> _stale = new();

        public DetailWorld(Transform parent, DetailSurface surface, DetailScatter scatter)
        {
            _surface = surface;
            _scatter = scatter;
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
            return cell.Y < height || (cell.Y < height + TrunkHeight && IsTrunk(cell.X, cell.Z));
        }

        public bool IsTrunk(int u, int v)
        {
            PlacedTree? tree = TreeIn(new Vector2Int(u / TreeGrid, v / TreeGrid));
            return tree.HasValue
                && (uint)(u - tree.Value.Position.x) < PropScale
                && (uint)(v - tree.Value.Position.y) < PropScale;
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

        private readonly struct PlacedTree
        {
            public PlacedTree(Vector2Int position, TreeKind kind, Biome biome)
            {
                Position = position;
                Kind = kind;
                Biome = biome;
            }

            public Vector2Int Position { get; }

            public TreeKind Kind { get; }

            public Biome Biome { get; }
        }

        // 격자 한 칸에 나무가 있으면 그 줄기 열. 지대가 종류와 밀도를 정하고, 평평한 땅에만 선다.
        private PlacedTree? TreeIn(Vector2Int grid)
        {
            if (_trees.TryGetValue(grid, out PlacedTree? cached))
            {
                return cached;
            }

            PlacedTree? tree = null;
            int centerU = (grid.x * TreeGrid) + (TreeGrid / 2);
            int centerV = (grid.y * TreeGrid) + (TreeGrid / 2);
            if (centerU < _surface.Width - (3 * PropScale) && centerV < _surface.Width - (3 * PropScale))
            {
                int hash = Hash(_surface.SourceColumn(centerU, centerV), 1);
                int u = centerU + ((((hash >> 8) % 3) - 1) * PropScale);
                int v = centerV + ((((hash >> 16) % 3) - 1) * PropScale);
                int height = _surface.HeightAt(u, v);
                bool flat = height > 0 && height <= _surface.RockHeight;
                for (int du = 0; du < PropScale && flat; du++)
                {
                    for (int dv = 0; dv < PropScale && flat; dv++)
                    {
                        flat = _surface.HeightAt(u + du, v + dv) == height;
                    }
                }

                if (flat)
                {
                    Int3 source = _surface.SourceColumn(u, v);
                    Biome biome = _scatter.BiomeAt(source);
                    TreeKind kind = _scatter.TreeAt(source, biome);
                    if (kind != TreeKind.None)
                    {
                        tree = new PlacedTree(new Vector2Int(u, v), kind, biome);
                    }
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
                    PlacedTree? tree = TreeIn(new Vector2Int(u / TreeGrid, v / TreeGrid));
                    if (tree.HasValue && tree.Value.Position == new Vector2Int(u, v))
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

        private static int GrassOf(Biome biome)
        {
            switch (biome)
            {
                case Biome.Forest:
                    return GrassForest;
                case Biome.FlowerField:
                    return GrassFlowerField;
                case Biome.BoulderField:
                    return GrassBoulder;
                case Biome.Autumn:
                    return GrassAutumn;
                case Biome.Blossom:
                    return GrassBlossom;
                default:
                    return Grass;
            }
        }

        private static int LeafOf(Biome biome, TreeKind kind)
        {
            switch (kind)
            {
                case TreeKind.Pine:
                    return LeafPine;
                case TreeKind.Autumn:
                    return LeafAutumn;
                case TreeKind.Blossom:
                    return LeafBlossom;
                default:
                    return Leaf;
            }
        }

        private void AddColumn(MeshBuilder builder, int u, int v)
        {
            int height = _surface.HeightAt(u, v);
            if (height == 0)
            {
                return; // 공기 여백(고체가 없는 열)
            }

            Int3 source = _surface.SourceColumn(u, v);
            Biome biome = _scatter.BiomeAt(source);
            // 큐브 화면과 같은 기준: 높이 솟은 능선 꼭대기만 바위다.
            bool rocky = height > _surface.RockHeight;
            int above = height - _surface.Width;
            int everest = _surface.MaxHeight - _surface.Width - 1;
            bool snowy = above > everest * 55 / 100;
            int surfaceColor = snowy ? Snow : rocky ? Rock : GrassOf(biome);
            // 윗면 명암은 무작위가 아니라 높이 단계로 정한다: 한 칸 오르는 곳마다 색이 바뀌어 디딜 면이 보인다.
            builder.AddFace(ToPosition(u + 0.5f, height - 0.5f, v + 0.5f), Vector3.one, Vector3Int.up, surfaceColor + (height % 3));

            foreach (Vector3Int side in Sides)
            {
                int nextU = u + side.x;
                int nextV = v + side.z;
                bool outside = (uint)nextU >= _surface.Width || (uint)nextV >= _surface.Width;
                int next = outside ? height - EdgeCliff : _surface.HeightAt(nextU, nextV);
                for (int h = next; h < height; h++)
                {
                    // 옆면은 풀색을 쓰지 않는다: 바로 아래가 흙, 깊게 드러난 곳은 돌이다.
                    int color = snowy ? Snow + Shade(u, h, v)
                        : rocky ? Rock + Shade(u, h, v)
                        : height - 1 - h < SoilDepth ? Dirt + (h % 3)
                        : Stone;
                    builder.AddFace(ToPosition(u + 0.5f, h + 0.5f, v + 0.5f), Vector3.one, side, color);
                }
            }

            if (rocky || IsTrunk(u, v))
            {
                return;
            }

            AddDecoration(builder, u, v, height, source, biome);
        }

        // 한 열 바닥의 작은 장식. 종류와 확률은 지대가 정한다(DetailScatter).
        private void AddDecoration(MeshBuilder builder, int u, int v, int height, Int3 source, Biome biome)
        {
            Decoration kind = _scatter.DecorationAt(source, biome);
            // 장식이 커진 만큼 넓이당 개수를 유지하려고 PropScale² 열 중 하나만 남긴다.
            if (kind == Decoration.None || Hash(source, 4) % (PropScale * PropScale) != 0)
            {
                return;
            }

            int hash = Hash(source, 2);
            float offsetU = 0.2f + ((hash >> 4) % 100 * 0.006f);
            float offsetV = 0.2f + ((hash >> 11) % 100 * 0.006f);

            // 아래 치수는 장식 단위. (u, v) 열 모서리 기준 위치와 크기에 PropScale 을 곱한다.
            void Box(float du, float up, float dv, Vector3 boxSize, int color) =>
                builder.AddBox(ToPosition(u + (du * PropScale), height + (up * PropScale), v + (dv * PropScale)), boxSize * PropScale, color);

            int pick = (hash >> 7) % FlowerCount;
            switch (kind)
            {
                case Decoration.Flower:
                    Box(offsetU, 0.14f, offsetV, Vector3.one * 0.28f, Flower + pick);
                    break;
                case Decoration.TallGrass:
                    int blade = GrassOf(biome) + 1;
                    Box(offsetU, 0.32f, offsetV, new Vector3(0.16f, 0.64f, 0.16f), blade);
                    Box(1f - offsetU, 0.22f, 1f - offsetV, new Vector3(0.14f, 0.44f, 0.14f), blade);
                    break;
                case Decoration.Mushroom:
                    Box(0.5f, 0.15f, 0.5f, new Vector3(0.14f, 0.30f, 0.14f), MushroomStem);
                    Box(0.5f, 0.36f, 0.5f, new Vector3(0.42f, 0.16f, 0.42f), MushroomCap);
                    break;
                case Decoration.SmallStone:
                    Box(0.5f, 0.22f, 0.5f, Vector3.one * 0.55f, Stone);
                    break;
                case Decoration.Boulder:
                    Box(0.5f, 0.6f, 0.5f, new Vector3(1.5f, 1.2f, 1.5f), Stone);
                    Box(0.5f, 1.3f, 0.5f, new Vector3(0.8f, 0.5f, 0.8f), Stone);
                    break;
                case Decoration.Bush:
                    Box(0.5f, 0.42f, 0.5f, new Vector3(0.95f, 0.84f, 0.95f), LeafOf(biome, biome == Biome.Autumn ? TreeKind.Autumn : biome == Biome.Blossom ? TreeKind.Blossom : TreeKind.Round) + Shade(u, height, v));
                    break;
                case Decoration.Log:
                    Vector3 size = (hash & 1) == 0 ? new Vector3(1.7f, 0.4f, 0.45f) : new Vector3(0.45f, 0.4f, 1.7f);
                    Box(0.5f, 0.2f, 0.5f, size, Wood);
                    break;
            }
        }

        // 나무: 줄기 위에 종류별 잎 모양을 얹는다. 둥근/단풍/벚꽃은 같은 형태에 색이 다르고, 소나무는 뾰족하고 키 큰 나무는 줄기가 길다.
        private void AddTree(MeshBuilder builder, int u, int v)
        {
            PlacedTree tree = TreeIn(new Vector2Int(u / TreeGrid, v / TreeGrid)).Value;
            int ground = _surface.HeightAt(u, v);
            int leaf = LeafOf(tree.Biome, tree.Kind);
            var voxels = new Dictionary<Vector3Int, int>();
            int trunk = tree.Kind == TreeKind.Tall ? 5 : 3;
            for (int i = 0; i < trunk; i++)
            {
                voxels[new Vector3Int(0, i, 0)] = Wood;
            }

            switch (tree.Kind)
            {
                case TreeKind.Pine:
                    AddLayer(voxels, 2, 2, true, leaf);
                    AddLayer(voxels, 3, 1, false, leaf);
                    AddLayer(voxels, 4, 1, true, leaf);
                    AddLayer(voxels, 5, 0, false, leaf);
                    AddLayer(voxels, 6, 0, false, leaf);
                    break;
                case TreeKind.Tall:
                    AddLayer(voxels, 4, 2, true, leaf);
                    AddLayer(voxels, 5, 1, false, leaf);
                    AddLayer(voxels, 6, 1, false, leaf);
                    AddLayer(voxels, 7, 0, false, leaf);
                    break;
                case TreeKind.Blossom:
                    AddLayer(voxels, 3, 2, true, leaf);
                    AddLayer(voxels, 4, 2, true, leaf);
                    AddLayer(voxels, 5, 1, false, leaf);
                    break;
                default:
                    AddLayer(voxels, 2, 1, false, leaf);
                    AddLayer(voxels, 3, 1, false, leaf);
                    AddLayer(voxels, 4, 0, false, leaf);
                    break;
            }

            foreach (KeyValuePair<Vector3Int, int> voxel in voxels)
            {
                Vector3Int cell = voxel.Key;
                var corner = new Vector3(u + (cell.x * PropScale), ground + (cell.y * PropScale), v + (cell.z * PropScale));
                Vector3 center = corner + (Vector3.one * (PropScale * 0.5f));
                foreach (Vector3Int direction in Directions)
                {
                    if (!voxels.ContainsKey(cell + direction))
                    {
                        builder.AddFace(
                            ToPosition(center.x, center.y, center.z),
                            Vector3.one * PropScale,
                            direction,
                            voxel.Value + Shade((int)corner.x, (int)corner.y, (int)corner.z));
                    }
                }
            }
        }

        // 한 층의 잎. radius 만큼의 정사각형이고 roundCorners 면 네 모서리를 뺀다.
        private static void AddLayer(Dictionary<Vector3Int, int> voxels, int h, int radius, bool roundCorners, int color)
        {
            for (int du = -radius; du <= radius; du++)
            {
                for (int dv = -radius; dv <= radius; dv++)
                {
                    if (roundCorners && radius > 0 && Mathf.Abs(du) == radius && Mathf.Abs(dv) == radius)
                    {
                        continue;
                    }

                    voxels[new Vector3Int(du, h, dv)] = color;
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

            public void AddBox(Vector3 center, Vector3 size, int color)
            {
                foreach (Vector3Int direction in Directions)
                {
                    if (direction != Vector3Int.down)
                    {
                        AddFace(center, size, direction, color);
                    }
                }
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
