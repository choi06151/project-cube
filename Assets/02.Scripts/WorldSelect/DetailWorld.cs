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

        /// <summary>상세 지면의 해상도 배율. 블록 한 변이 큐브 칸의 1/Refine 이다(디렉터 요청 2026-12-09: 블록을 더 작게, 화면 스케일은 유지).</summary>
        public const int Refine = 2;

        /// <summary>블록 한 변의 월드 길이.</summary>
        public const float BlockSize = 1f / Refine;

        /// <summary>나무·장식·캐릭터의 한 단위가 차지하는 월드 길이(이전 PropScale 2 × 블록 1 = 2). 화면 스케일의 기준이다.</summary>
        public const float PropWorld = 2f;

        /// <summary>나무·장식 한 단위가 차지하는 블록 수.</summary>
        public const int PropScale = (int)(PropWorld * Refine);
        private const int TreeGrid = 6 * PropScale;
        // 충돌용 줄기 높이(블록). 수관은 걷는 데 막지 않는다.
        private const int TrunkHeight = 3;
        // 나무 복셀은 지형 블록과 같은 크기이고, 줄기는 2x2 복셀이다.
        private const int TrunkVoxels = 2;
        // PROVISIONAL: 나무를 키우는 배율(디렉터 요청 2026-12-09). 나무 복셀 하나가 지형 블록 TreeScale 칸을 차지한다.
        private const int TreeScale = 2;
        private const int EdgeCliff = 6 * Refine;

        // PROVISIONAL(확정 아님): 모서리 띠 옆벽의 최대 깊이와 면 경계 쪽 벽 깊이(블록).
        private const int BandWallDepth = 8;
        private const int BandSeamWall = 2;
        // 지면 윗면 아래 이 블록 수까지의 옆면은 흙, 더 깊으면 돌.
        private const int SoilDepth = 3 * Refine;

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
        // 굴 바닥·벽(명도 3단)과 걷어낸 단면.
        private const int CaveFloor = 49;
        private const int CaveWall = 52;
        private const int CutCap = 55;
        // 나무 그림자가 드리운 땅(명도 3단).
        private const int TreeShadow = 56;
        // PROVISIONAL(확정 아님): 그림자는 나무 밑동에서 화면 앞쪽(카메라 쪽)으로 이만큼 밀리고, 종류별 반지름을 쓴다.
        private const float ShadowShift = 0.8f * Refine;

        // PROVISIONAL(확정 아님): 지면(지하에서는 통로 바닥) 아래로 그리는 깊이(블록). 더 깊은 곳은 어둠이다.
        private const int DrawDepth = 18 * Refine;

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
            new(0.66f, 0.58f, 0.60f), new(0.62f, 0.54f, 0.57f), new(0.70f, 0.62f, 0.63f),
            new(0.46f, 0.41f, 0.52f), new(0.43f, 0.38f, 0.49f), new(0.49f, 0.44f, 0.55f),
            new(0.22f, 0.18f, 0.26f),
            new(0.36f, 0.52f, 0.36f), new(0.33f, 0.49f, 0.34f), new(0.39f, 0.55f, 0.38f),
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
        private readonly FaceFrame _faceFrame;
        private readonly Transform _root;
        private readonly Material[] _materials = new Material[Palette.Length];
        private readonly Dictionary<Vector2Int, GameObject> _chunks = new();
        private readonly Dictionary<Vector2Int, int> _signatures = new();
        private readonly List<Vector2Int> _pending = new();
        private readonly Dictionary<Vector2Int, PlacedTree?> _trees = new();
        private readonly DetailScatter _scatter;
        private readonly List<Vector2Int> _stale = new();
        private readonly MeshBuilder _builder = new(Palette.Length);
        private readonly List<int> _usedColors = new();

        public DetailWorld(Transform parent, DetailSurface surface, DetailScatter scatter)
        {
            _surface = surface;
            _faceFrame = FaceFrame.ForNormal(surface.FaceNormal, surface.Width);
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
                // 양면: 굴 속에서는 걷어낸 지붕 사이로 안쪽(뒷면)이 보이는 곳이 있어, 뒷면을 컬링하면 하늘색 구멍이 난다(캡처로 확인).
                material.SetFloat("_Cull", 0f);
                _materials[i] = material;
            }
        }

        private CaveMap _cave;
        private bool _caveChanged;

        /// <summary>지하에 있을 때의 높이 지도. null 이면 실제 지형을 그대로 그린다.</summary>
        public CaveMap Cave
        {
            get => _cave;
            set
            {
                _caveChanged |= _cave != value;
                _cave = value;
            }
        }

        public bool Visible
        {
            set => _root.gameObject.SetActive(value);
        }

        /// <summary>면 좌표(블록) → 월드 위치. 면의 가운데가 x·z 원점이다.</summary>
        public Vector3 ToPosition(float u, float h, float v)
        {
            SurfaceVector3 position = _surface.WorldPosition(u, h, v);
            return new Vector3(position.X * BlockSize, position.Y * BlockSize, position.Z * BlockSize);
        }

        private MeshBasis BasisAt(float u, float v)
        {
            SurfaceVector3 sampled = _surface.SurfaceNormalAt(u, v);
            Vector3 up = new Vector3(sampled.X, sampled.Y, sampled.Z).normalized;
            Vector3 right = Vector3.ProjectOnPlane(ToVector(_faceFrame.Right), up).normalized;
            Vector3 forward = Vector3.Cross(right, up).normalized;
            if (Vector3.Dot(forward, ToVector(_faceFrame.Forward)) < 0f)
            {
                right = -right;
                forward = -forward;
            }

            return new MeshBasis(right, up, forward);
        }

        private static Vector3 ToVector(Int3 value)
        {
            return new Vector3(value.X, value.Y, value.Z);
        }

        /// <summary>보행용: 지형 복셀이거나 나무 줄기인가.</summary>
        public bool IsSolid(Int3 cell)
        {
            int height = _surface.HeightAt(cell.X, cell.Z);
            return _surface.IsSolid(cell)
                || (cell.Y >= height && cell.Y < height + (TrunkHeight * TreeScale) && IsTrunk(cell.X, cell.Z));
        }

        public bool IsTrunk(int u, int v)
        {
            PlacedTree? tree = TreeIn(new Vector2Int(u / TreeGrid, v / TreeGrid));
            return tree.HasValue
                && (uint)(u - tree.Value.Position.x) < TrunkVoxels * TreeScale
                && (uint)(v - tree.Value.Position.y) < TrunkVoxels * TreeScale;
        }

        /// <summary>(u, v) 주변 반경 안의 구획을 만들고 멀리 있는 구획을 지운다.</summary>
        /// <param name="budget">이번에 새로 만들 최대 구획 수.</param>
        /// <param name="maxMilliseconds">0 보다 크면 이 시간을 넘긴 뒤에는 구획을 더 만들지 않는다(최소 1개는 만든다). 남은 구획은 다음 호출이 이어서 만든다.</param>
        public void Stream(float u, float v, float radius, int budget, float maxMilliseconds = 0f)
        {
            int last = (_surface.Width - 1) / ChunkSize;
            int minU = Mathf.Max(0, Mathf.FloorToInt((u - radius) / ChunkSize));
            int maxU = Mathf.Min(last, Mathf.FloorToInt((u + radius) / ChunkSize));
            int minV = Mathf.Max(0, Mathf.FloorToInt((v - radius) / ChunkSize));
            int maxV = Mathf.Min(last, Mathf.FloorToInt((v + radius) / ChunkSize));
            // 지하 지도가 바뀌면 모양이 달라지는 구획만 다시 만들 대상으로 표시한다.
            if (_caveChanged)
            {
                _caveChanged = false;
                _stale.Clear();
                foreach (Vector2Int key in _chunks.Keys)
                {
                    if (_signatures[key] != SignatureOf(key))
                    {
                        _stale.Add(key);
                    }
                }

                foreach (Vector2Int key in _stale)
                {
                    _signatures[key] = -1;
                }
            }

            // 새 구획과 모양이 달라진 구획을 캐릭터에서 가까운 순서로 만든다.
            _pending.Clear();
            for (int x = minU; x <= maxU; x++)
            {
                for (int z = minV; z <= maxV; z++)
                {
                    var key = new Vector2Int(x, z);
                    if (!_chunks.ContainsKey(key) || _signatures[key] == -1)
                    {
                        _pending.Add(key);
                    }
                }
            }

            if (_pending.Count > 1)
            {
                var center = new Vector2((u / ChunkSize) - 0.5f, (v / ChunkSize) - 0.5f);
                _pending.Sort((a, b) => (a - center).sqrMagnitude.CompareTo((b - center).sqrMagnitude));
            }

            long startTicks = System.Diagnostics.Stopwatch.GetTimestamp();
            long limitTicks = (long)(maxMilliseconds * System.Diagnostics.Stopwatch.Frequency / 1000f);
            for (int i = 0; i < _pending.Count && i < budget; i++)
            {
                if (i > 0 && limitTicks > 0 && System.Diagnostics.Stopwatch.GetTimestamp() - startTicks >= limitTicks)
                {
                    break;
                }

                Vector2Int key = _pending[i];
                _chunks.TryGetValue(key, out GameObject existing);
                _chunks[key] = BuildChunk(key, existing);
                _signatures[key] = SignatureOf(key);
            }

            _stale.Clear();
            float keep = radius + (ChunkSize * 2);
            foreach (Vector2Int key in _chunks.Keys)
            {
                float centerU = (key.x + 0.5f) * ChunkSize;
                float centerV = (key.y + 0.5f) * ChunkSize;
                // 굴 지도가 바뀌어 낡았는데 다시 만들 범위 밖인 구획은 지붕이 덮인 채 남아 굴을 가리므로 지운다(범위에 들면 새로 만든다).
                bool outOfRange = key.x < minU || key.x > maxU || key.y < minV || key.y > maxV;
                if (Mathf.Abs(centerU - u) > keep || Mathf.Abs(centerV - v) > keep || (outOfRange && _signatures[key] == -1))
                {
                    _stale.Add(key);
                }
            }

            foreach (Vector2Int key in _stale)
            {
                DestroyChunk(_chunks[key]);
                _chunks.Remove(key);
                _signatures.Remove(key);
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

        // existing 이 있으면 그 오브젝트와 메시를 비워 다시 채운다(오브젝트·메시를 새로 만들고 지우지 않아 쓰레기가 적다).
        private GameObject BuildChunk(Vector2Int key, GameObject existing = null)
        {
            MeshBuilder builder = _builder;
            builder.Clear();
            int firstU = key.x * ChunkSize;
            int firstV = key.y * ChunkSize;
            var voxels = new ChunkVoxels(this, firstU, firstV);
            for (int u = firstU; u < Mathf.Min(firstU + ChunkSize, _surface.Width); u++)
            {
                for (int v = firstV; v < Mathf.Min(firstV + ChunkSize, _surface.Width); v++)
                {
                    AddColumn(builder, voxels, u, v);

                    PlacedTree? tree = TreeIn(new Vector2Int(u / TreeGrid, v / TreeGrid));
                    if (tree.HasValue && tree.Value.Position == new Vector2Int(u, v)
                        && HeightShown(u, v) == _surface.HeightAt(u, v))
                    {
                        AddTree(builder, u, v);
                    }
                }
            }

            GameObject chunk = existing;
            MeshFilter filter;
            MeshRenderer renderer;
            if (chunk == null)
            {
                chunk = new GameObject($"Chunk {key.x},{key.y}");
                chunk.transform.SetParent(_root, false);
                filter = chunk.AddComponent<MeshFilter>();
                filter.sharedMesh = new Mesh { name = "DetailChunk", indexFormat = IndexFormat.UInt32 };
                renderer = chunk.AddComponent<MeshRenderer>();
            }
            else
            {
                filter = chunk.GetComponent<MeshFilter>();
                renderer = chunk.GetComponent<MeshRenderer>();
            }

            builder.Build(filter.sharedMesh, _usedColors);
            var materials = new Material[_usedColors.Count];
            for (int i = 0; i < _usedColors.Count; i++)
            {
                materials[i] = _materials[_usedColors[i]];
            }

            renderer.sharedMaterials = materials;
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

        private int HeightShown(int u, int v)
        {
            int height = _surface.HeightAt(u, v);
            return Cave == null ? height : Cave.DrawHeight(u, v, height);
        }

        private int SignatureOf(Vector2Int key)
        {
            if (Cave == null)
            {
                return 0;
            }

            int signature = 17;
            for (int u = (key.x * ChunkSize) - 1; u <= (key.x + 1) * ChunkSize; u++)
            {
                for (int v = (key.y * ChunkSize) - 1; v <= (key.y + 1) * ChunkSize; v++)
                {
                    signature = unchecked((signature * 31) + (HeightShown(u, v) * 2) + (Cave.FloorAt(u, v).HasValue ? 1 : 0));
                }
            }

            return signature & 0x7fffffff;
        }

        // 둥근 모서리 띠의 열: 복셀 열 높이는 투영 때문에 수백 블록씩 달라 그대로 쌓으면 기둥·구멍이 생긴다.
        // 윗면을 곡면 지면 위에 놓고, 옆벽은 이웃 열과의 실제 곡면 높이 차이만큼만 그린다.
        private void AddBandColumn(MeshBuilder builder, int u, int v)
        {
            int height = _surface.HeightAt(u, v);
            Int3 source = _surface.SourceColumn(u, v);
            Biome biome = _scatter.BiomeAt(source);
            bool rocky = height > _surface.RockHeight;
            int above = height - _surface.Width;
            int everest = _surface.MaxHeight - _surface.Width - 1;
            bool snowy = above > everest * 55 / 100;
            int surfaceColor = snowy ? Snow : rocky ? Rock : InTreeShadow(u, v) ? TreeShadow : GrassOf(biome);

            var drops = new int[Sides.Length];
            int depth = 1;
            for (int i = 0; i < Sides.Length; i++)
            {
                bool outside = (uint)(u + Sides[i].x) >= _surface.Width || (uint)(v + Sides[i].z) >= _surface.Width;
                drops[i] = outside ? BandSeamWall : Mathf.Min(_surface.GroundDrop(u, v, u + Sides[i].x, v + Sides[i].z), BandWallDepth);
                depth = Mathf.Max(depth, drops[i]);
            }

            MeshBasis basis = BasisAt(u + 0.5f, v + 0.5f);
            var cubeSize = new Vector3(_surface.GroundSpacing(u, v, 1, 0), 1f, _surface.GroundSpacing(u, v, 0, 1));
            for (int k = 0; k < depth; k++)
            {
                int h = height - 1 - k;
                Vector3 center = ToPosition(u + 0.5f, h + 0.5f, v + 0.5f);
                if (k == 0)
                {
                    builder.AddFace(center, cubeSize, Vector3Int.up, surfaceColor + (height % 3), basis);
                }

                for (int i = 0; i < Sides.Length; i++)
                {
                    if (k >= drops[i])
                    {
                        continue;
                    }

                    int color = snowy ? Snow + Shade(u, h, v)
                        : rocky ? Rock + Shade(u, h, v)
                        : k < SoilDepth ? Dirt + (h % 3)
                        : Stone;
                    builder.AddFace(center, cubeSize, Sides[i], color, basis);
                }
            }

            if (!rocky && !IsTrunk(u, v))
            {
                AddDecoration(builder, u, v, height, source, biome);
            }
        }

        private void AddColumn(MeshBuilder builder, ChunkVoxels voxels, int u, int v)
        {
            if (_surface.IsInEdgeBand(u + 0.5f, v + 0.5f))
            {
                AddBandColumn(builder, u, v);
                return;
            }

            // 지하 화면에서는 지붕을 걷어낸 열이라 실제 지면(HeightAt)보다 낮게 그린다.
            int height = voxels.TopAt(u, v);
            if (height == 0)
            {
                return; // 공기 여백(고체가 없는 열)
            }

            bool clipped = height < _surface.HeightAt(u, v);
            Int3 source = _surface.SourceColumn(u, v);
            Biome biome = _scatter.BiomeAt(source);
            // 큐브 화면과 같은 기준: 높이 솟은 능선 꼭대기만 바위다.
            bool rocky = height > _surface.RockHeight;
            int above = height - _surface.Width;
            int everest = _surface.MaxHeight - _surface.Width - 1;
            bool snowy = above > everest * 55 / 100;
            int surfaceColor = snowy ? Snow : rocky ? Rock : InTreeShadow(u, v) ? TreeShadow : GrassOf(biome);

            // 그리는 깊이 아래까지 뚫린 곳은 어두운 바닥으로 막아 하늘이 비치지 않게 한다.
            if (!voxels.IsSolid(u, voxels.Low, v) && voxels.Low < height)
            {
                builder.AddFace(ToPosition(u + 0.5f, voxels.Low - 0.5f, v + 0.5f), Vector3.one, Vector3Int.up, CutCap, BasisAt(u + 0.5f, v + 0.5f));
            }

            // 면이 생길 수 있는 높이만 훑는다: 열 아래는 모두 고체라 이웃 열의 그릴 높이 아래에는 옆면이 없다.
            // 한 칸 더 낮추는 이유: 열 맨 위 고체 칸의 윗면과 이웃의 경계가 걸리지 않게 한다.
            int first = Mathf.Min(height, height - EdgeCliff);
            foreach (Vector3Int side in Sides)
            {
                int nextU = u + side.x;
                int nextV = v + side.z;
                bool outside = (uint)nextU >= _surface.Width || (uint)nextV >= _surface.Width;
                first = Mathf.Min(first, outside ? height - EdgeCliff : voxels.TopAt(nextU, nextV));
            }

            MeshBasis columnBasis = BasisAt(u + 0.5f, v + 0.5f);
            for (int h = Mathf.Max(voxels.Low, first - 1); h < voxels.High; h++)
            {
                if (!voxels.IsSolid(u, h, v))
                {
                    continue;
                }

                // 곡면 좌표 변환(ToPosition ≈ 3µs)은 면이 실제로 생기는 칸에서만 한다.
                bool hasCenter = false;
                Vector3 center = default;
                if (!voxels.IsSolid(u, h + 1, v))
                {
                    center = ToPosition(u + 0.5f, h + 0.5f, v + 0.5f);
                    hasCenter = true;
                    // 윗면 명암은 무작위가 아니라 높이 단계로 정한다: 한 칸 오르는 곳마다 색이 바뀌어 디딜 면이 보인다.
                    // 걷어낸 열의 맨 위는 위가 실제로 고체면 단면(CutCap), 빈칸이면 통로 바닥이다.
                    int top = voxels.IsCut(u, h + 1, v) ? CutCap
                        : h == height - 1 && height >= _surface.GroundFloor && !clipped ? surfaceColor + (height % 3)
                        : CaveFloor + (h % 3);
                    builder.AddFace(center, Vector3.one, Vector3Int.up, top, columnBasis);
                }

                foreach (Vector3Int side in Sides)
                {
                    int nextU = u + side.x;
                    int nextV = v + side.z;
                    bool outside = (uint)nextU >= _surface.Width || (uint)nextV >= _surface.Width;
                    bool open = outside ? h >= height - EdgeCliff : !voxels.IsSolid(nextU, h, nextV);
                    if (!open)
                    {
                        continue;
                    }

                    // 옆면은 풀색을 쓰지 않는다: 바로 아래가 흙, 깊게 드러난 곳은 돌이다. 이웃이 걷어낸 칸이면 단면 색이다.
                    int color = !outside && voxels.IsCut(nextU, h, nextV) ? CutCap
                        : snowy ? Snow + Shade(u, h, v)
                        : h < _surface.GroundFloor ? CaveWall + (h % 3)
                        : rocky ? Rock + Shade(u, h, v)
                        : height - 1 - h < SoilDepth ? Dirt + (h % 3)
                        : Stone;
                    if (!hasCenter)
                    {
                        center = ToPosition(u + 0.5f, h + 0.5f, v + 0.5f);
                        hasCenter = true;
                    }

                    builder.AddFace(center, Vector3.one, side, color, columnBasis);
                }
            }

            // 곡면 보정 벽은 걷어낸 열에도 필요하다: 멀리 둥근 면에서는 높이가 다른 이웃 사이에 실틈이 생겨 하늘이 비친다(마젠타 배경 캡처로 확인).
            AddMissingWalls(builder, voxels, u, v, height, rocky, snowy, clipped);

            if (clipped || rocky || height < _surface.GroundFloor || IsTrunk(u, v))
            {
                return;
            }

            AddDecoration(builder, u, v, height, source, biome);
        }

        // 윗면은 곡면 지면(연속 높이)에 놓이지만 복셀 열 높이는 정수라, 이웃보다 지면이 더 높은데 복셀 높이 차가 작으면 사이가 뚫린다.
        // 곡면 높이 차(GroundDrop)가 그려진 벽보다 크면 모자란 만큼 윗쪽 큐브의 옆면을 더 그린다.
        private void AddMissingWalls(MeshBuilder builder, ChunkVoxels voxels, int u, int v, int height, bool rocky, bool snowy, bool clipped)
        {
            MeshBasis basis = default;
            bool basisReady = false;
            foreach (Vector3Int side in Sides)
            {
                int nextU = u + side.x;
                int nextV = v + side.z;
                if ((uint)nextU >= _surface.Width || (uint)nextV >= _surface.Width)
                {
                    continue;
                }

                int nextHeight = voxels.TopAt(nextU, nextV);
                int drawn = Mathf.Max(0, height - nextHeight);
                int needed = Mathf.Min(_surface.GroundDrop(u, v, height, nextU, nextV, nextHeight), drawn + BandWallDepth);
                for (int k = drawn; k < needed; k++)
                {
                    int h = height - 1 - k;
                    if (!voxels.IsSolid(u, h, v))
                    {
                        break;
                    }

                    if (!basisReady)
                    {
                        basis = BasisAt(u + 0.5f, v + 0.5f);
                        basisReady = true;
                    }

                    int color = clipped ? CaveWall + (h % 3)
                        : snowy ? Snow + Shade(u, h, v)
                        : rocky ? Rock + Shade(u, h, v)
                        : k < SoilDepth ? Dirt + (h % 3)
                        : Stone;
                    builder.AddFace(ToPosition(u + 0.5f, h + 0.5f, v + 0.5f), Vector3.one, side, color, basis);
                }
            }
        }

        // 한 열 바닥의 작은 장식. 종류와 확률은 지대가 정한다(DetailScatter).
        private void AddDecoration(MeshBuilder builder, int u, int v, int height, Int3 source, Biome biome)
        {
            Decoration kind = _scatter.DecorationAt(source, biome);
            // 세밀한 열 Refine² 개가 같은 큐브 열을 읽으므로 그중 한 열에만 놓고, 장식이 커진 만큼 넓이당 개수를 유지하려고 일부만 남긴다.
            if (kind == Decoration.None || u % Refine != 0 || v % Refine != 0
                || Hash(source, 4) % (PropScale * PropScale / (Refine * Refine)) != 0)
            {
                return;
            }

            int hash = Hash(source, 2);
            float offsetU = 0.2f + ((hash >> 4) % 100 * 0.006f);
            float offsetV = 0.2f + ((hash >> 11) % 100 * 0.006f);

            // 아래 치수는 장식 단위. (u, v) 열 모서리 기준 위치와 크기에 PropScale 을 곱한다.
            void Box(float du, float up, float dv, Vector3 boxSize, int color) =>
                builder.AddBox(ToPosition(u + (du * PropScale), height + (up * PropScale), v + (dv * PropScale)), boxSize * PropScale, color, BasisAt(u + (du * PropScale), v + (dv * PropScale)));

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

        // 나무: 지형 블록 1칸 단위 복셀로 쌓는다(디렉터 요청 2026-12-09: 레퍼런스처럼 가는 줄기와 좁은 수관, 캐릭터의 3~4배 키).
        // 줄기는 2x2 칸이고 층 폭은 줄기 기준 reach 만큼 사방으로 넓어진다. 소나무는 뾰족한 층층, 키 큰 나무는 긴 줄기, 벚꽃은 넓은 수관이다.
        private void AddTree(MeshBuilder builder, int u, int v)
        {
            PlacedTree tree = TreeIn(new Vector2Int(u / TreeGrid, v / TreeGrid)).Value;
            int ground = _surface.HeightAt(u, v);
            int leaf = LeafOf(tree.Biome, tree.Kind);
            var voxels = new Dictionary<Vector3Int, int>();
            int trunk = tree.Kind == TreeKind.Tall ? 6 : 3;
            for (int i = 0; i < trunk; i++)
            {
                for (int du = 0; du < TrunkVoxels; du++)
                {
                    for (int dv = 0; dv < TrunkVoxels; dv++)
                    {
                        voxels[new Vector3Int(du, i, dv)] = Wood;
                    }
                }
            }

            switch (tree.Kind)
            {
                case TreeKind.Pine:
                    AddLayer(voxels, trunk, 1, true, leaf);
                    AddLayer(voxels, trunk + 1, 1, false, leaf);
                    AddLayer(voxels, trunk + 2, 0, false, leaf);
                    AddLayer(voxels, trunk + 3, 0, false, leaf);
                    voxels[new Vector3Int(0, trunk + 4, 0)] = leaf;
                    break;
                case TreeKind.Tall:
                    AddLayer(voxels, trunk, 1, true, leaf);
                    AddLayer(voxels, trunk + 1, 1, false, leaf);
                    AddLayer(voxels, trunk + 2, 0, false, leaf);
                    AddLayer(voxels, trunk + 3, 0, false, leaf);
                    voxels[new Vector3Int(0, trunk + 4, 0)] = leaf;
                    break;
                case TreeKind.Blossom:
                    AddLayer(voxels, trunk, 2, true, leaf);
                    AddLayer(voxels, trunk + 1, 2, true, leaf);
                    AddLayer(voxels, trunk + 2, 1, true, leaf);
                    AddLayer(voxels, trunk + 3, 0, false, leaf);
                    break;
                default:
                    AddLayer(voxels, trunk, 1, true, leaf);
                    AddLayer(voxels, trunk + 1, 1, false, leaf);
                    AddLayer(voxels, trunk + 2, 0, false, leaf);
                    break;
            }

            foreach (KeyValuePair<Vector3Int, int> voxel in voxels)
            {
                Vector3Int cell = voxel.Key;
                var corner = new Vector3(u + cell.x, ground + cell.y, v + cell.z);
                Vector3 center = new Vector3(u, ground, v) + ((new Vector3(cell.x, cell.y, cell.z) + (Vector3.one * 0.5f)) * TreeScale);
                foreach (Vector3Int direction in Directions)
                {
                    if (!voxels.ContainsKey(cell + direction))
                    {
                        builder.AddFace(
                            ToPosition(center.x, center.y, center.z),
                            Vector3.one * TreeScale,
                            direction,
                            voxel.Value + Shade((int)corner.x, (int)corner.y, (int)corner.z),
                            BasisAt(center.x, center.z));
                    }
                }
            }
        }

        // 나무 그림자가 이 열에 걸리는가. 이웃 칸의 나무까지 본다(수관이 칸 경계를 넘는다).
        private bool InTreeShadow(int u, int v)
        {
            int gridU = u / TreeGrid;
            int gridV = v / TreeGrid;
            for (int du = -1; du <= 1; du++)
            {
                for (int dv = -1; dv <= 1; dv++)
                {
                    if (gridU + du < 0 || gridV + dv < 0)
                    {
                        continue;
                    }

                    PlacedTree? tree = TreeIn(new Vector2Int(gridU + du, gridV + dv));
                    if (tree == null)
                    {
                        continue;
                    }

                    float radius = (tree.Value.Kind == TreeKind.Blossom ? 2.4f : 1.8f) * Refine * TreeScale;
                    float x = u + 0.5f - (tree.Value.Position.x + TreeScale - ShadowShift);
                    float z = v + 0.5f - (tree.Value.Position.y + TreeScale - ShadowShift);
                    if ((x * x) + (z * z) <= radius * radius)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // 한 층의 잎. 줄기(2x2) 둘레로 reach 칸씩 넓어진 정사각형이고, roundCorners 면 네 모서리를 뺀다.
        private static void AddLayer(Dictionary<Vector3Int, int> voxels, int h, int reach, bool roundCorners, int color)
        {
            int last = TrunkVoxels - 1 + reach;
            for (int du = -reach; du <= last; du++)
            {
                for (int dv = -reach; dv <= last; dv++)
                {
                    bool cornerU = du == -reach || du == last;
                    bool cornerV = dv == -reach || dv == last;
                    if (roundCorners && reach > 0 && cornerU && cornerV)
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

        // 구획 하나와 둘레 한 칸의 고체 여부. 아래(Low 밑)는 고체, 위(High 이상)는 빈칸으로 본다.
        // 지하 화면에서는 열마다 "그릴 높이(top)"가 실제 지면보다 낮다. 실제 복셀(_real)은 자르기 전 값이고,
        // IsSolid 는 자른 뒤(h < top) 값이라 잘려 나간 칸(IsCut)은 빈칸으로 보이지만 단면 색으로 구분된다.
        private sealed class ChunkVoxels
        {
            private const int Side = ChunkSize + 2;
            // PROVISIONAL(확정 아님): 자른 높이에서 이만큼 아래까지 실제 고체를 찾는다. 못 찾으면 자른 높이를 그대로 쓴다.
            private const int SnapDepth = 16 * Refine;

            private readonly int[] _real = new int[Side * Side];
            private readonly int[] _clip = new int[Side * Side];
            private readonly int[] _top = new int[Side * Side];
            private readonly int _firstU;
            private readonly int _firstV;

            public ChunkVoxels(DetailWorld world, int firstU, int firstV)
            {
                DetailSurface surface = world._surface;
                _firstU = firstU - 1;
                _firstV = firstV - 1;
                int lowest = int.MaxValue;
                int highest = 0;
                for (int u = 0; u < Side; u++)
                {
                    for (int v = 0; v < Side; v++)
                    {
                        int column = (u * Side) + v;
                        int real = surface.HeightAt(_firstU + u, _firstV + v);
                        int clip = world.HeightShown(_firstU + u, _firstV + v);
                        _real[column] = real;
                        _clip[column] = clip;
                        // 굴 속에서는 자른 높이 바로 아래의 실제 고체 위에 윗면을 놓는다. 자른 높이가 빈 공간 안이면 그 아래 바닥이 보인다.
                        // 열 아래는 전부 고체로 본다(더 깊은 빈칸까지 파면 통로 둘레에서 면이 빠져 하늘이 비친다: 캡처 확인).
                        int top = clip < real ? SnapToSolid(surface, _firstU + u, _firstV + v, clip) : clip;
                        _top[column] = top;
                        highest = Mathf.Max(highest, top);
                        if (top > 0)
                        {
                            lowest = Mathf.Min(lowest, top);
                        }
                    }
                }

                // 맨 위 열의 바로 위 칸까지 실제 값을 담아야 윗면이 단면인지 열린 바닥인지 알 수 있다.
                High = highest + 1;
                Low = Mathf.Max(0, Mathf.Min(lowest, highest) - DrawDepth);
            }

            private static int SnapToSolid(DetailSurface surface, int u, int v, int clip)
            {
                int floor = Mathf.Max(0, clip - SnapDepth);
                for (int h = clip - 1; h >= floor; h--)
                {
                    if (surface.IsSolid(new Int3(u, h, v)))
                    {
                        return h + 1;
                    }
                }

                return clip;
            }

            public int Low { get; }

            /// <summary>그릴 높이(걷어낸 뒤). 구획 둘레 한 칸까지 읽을 수 있다.</summary>
            public int TopAt(int u, int v)
            {
                return _top[((u - _firstU) * Side) + (v - _firstV)];
            }

            public int High { get; }

            public bool IsSolid(int u, int h, int v)
            {
                if (h < Low)
                {
                    return true;
                }

                if (h >= High)
                {
                    return false;
                }

                return h < _top[((u - _firstU) * Side) + (v - _firstV)];
            }

            /// <summary>실제로는 고체인데 지붕을 걷어내느라 그리지 않는 칸인가.</summary>
            public bool IsCut(int u, int h, int v)
            {
                if (h < Low || h >= High)
                {
                    return false;
                }

                int column = ((u - _firstU) * Side) + (v - _firstV);
                return h >= _clip[column] && h < _real[column];
            }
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

            /// <summary>쌓은 면을 비운다. 목록 용량은 남겨 두어 다음 구획에서 다시 할당하지 않는다.</summary>
            public void Clear()
            {
                _vertices.Clear();
                _normals.Clear();
                foreach (List<int> triangles in _triangles)
                {
                    triangles?.Clear();
                }
            }

            public void AddBox(Vector3 center, Vector3 size, int color, MeshBasis basis)
            {
                foreach (Vector3Int direction in Directions)
                {
                    if (direction != Vector3Int.down)
                    {
                        AddFace(center, size, direction, color, basis);
                    }
                }
            }

            public void AddBox(Vector3 center, float size, int color, MeshBasis basis)
            {
                foreach (Vector3Int direction in Directions)
                {
                    if (direction != Vector3Int.down)
                    {
                        AddFace(center, Vector3.one * size, direction, color, basis);
                    }
                }
            }

            public void AddFace(Vector3 boxCenter, Vector3 boxSize, Vector3Int direction, int color, MeshBasis basis)
            {
                boxSize *= BlockSize;
                Vector3 normal = basis.Transform(direction);
                Vector3 sideLocal = direction.y != 0 ? Vector3.right : Vector3.up;
                Vector3 side = basis.Transform(sideLocal);
                Vector3 other = Vector3.Cross(normal, side).normalized;
                float normalSize = direction.x != 0 ? boxSize.x : direction.y != 0 ? boxSize.y : boxSize.z;
                float sideSize = sideLocal.x != 0f ? boxSize.x : sideLocal.y != 0f ? boxSize.y : boxSize.z;
                float otherSize = direction.y != 0 || direction.x != 0 ? boxSize.z : boxSize.x;
                Vector3 center = boxCenter + (normal * normalSize * 0.5f);
                Vector3 halfSide = side * (sideSize * 0.5f);
                Vector3 halfOther = other * (otherSize * 0.5f);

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

            /// <summary>쌓은 면으로 mesh 를 다시 채운다. usedColors 에는 쓴 색 번호(서브메시 순서)를 담는다.</summary>
            public void Build(Mesh mesh, List<int> usedColors)
            {
                mesh.Clear();
                mesh.SetVertices(_vertices);
                mesh.SetNormals(_normals);
                usedColors.Clear();
                for (int i = 0; i < _triangles.Length; i++)
                {
                    if (_triangles[i] != null && _triangles[i].Count > 0)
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
            }
        }

        private readonly struct MeshBasis
        {
            public MeshBasis(Vector3 right, Vector3 up, Vector3 forward)
            {
                Right = right;
                Up = up;
                Forward = forward;
            }

            private Vector3 Right { get; }
            private Vector3 Up { get; }
            private Vector3 Forward { get; }

            public Vector3 Transform(Vector3 local)
            {
                return (Right * local.x) + (Up * local.y) + (Forward * local.z);
            }
        }
    }
}
