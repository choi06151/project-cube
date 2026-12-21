using System.Collections.Generic;
using CUBE.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 상세 지면의 충돌 메시. 화면용 구획 메시와 따로 만든다: 지붕을 걷어낸 모양·반투명 지붕(RoofGhost)·풀 꽃 빌보드·나무 수관(잎)은 넣지 않고,
    /// 실제 막히는 지형(굴 속 벽·바닥·천장 포함)과 나무 줄기·바위만 넣는다. 지붕 걷어내기와 무관한 "정규 좌표"(실제 복셀 위치)로 한 번 만들면
    /// 걷어내기가 바뀌어도 다시 굽지 않는다(디렉터 요청 2026-12-11).
    /// </summary>
    public sealed partial class DetailWorld
    {
        /// <summary>충돌 구획이 놓이는 물리 레이어(기본 레이저·클릭 판정에 걸리지 않는 Ignore Raycast).</summary>
        public const int CollisionLayer = 2;

        /// <summary>충돌 질의에 쓰는 레이어 마스크.</summary>
        public static int CollisionMask => 1 << CollisionLayer;

        // PROVISIONAL(확정 아님): 굴 속에서 읽는 충돌 깊이(블록)와 그 높이를 묶는 단위, 그리고 충돌을 유지하는 구획 반경.
        private const int CaveCollisionDepth = 14 * Refine;
        private const int CaveCollisionBucket = 8 * Refine;
        private const int SurfaceCollisionRadius = 2;
        private const int CaveCollisionRadius = 1;

        /// <summary>
        /// 메시를 만드는 용도. 화면 구획과 충돌 구획은 같은 생성 경로(<c>AddColumn</c> 등)를 쓰되, 용도를 인자로 받아 좌표·소품·복셀 읽기를 가른다.
        /// 실행 중에 바뀌는 공유 필드 없이 호출부가 용도를 정한다.
        /// </summary>
        private enum BuildPurpose
        {
            /// <summary>화면 구획: 공통 격자 좌표(<see cref="ToPosition"/>)와 화면 전용 소품·장식을 쓴다.</summary>
            Screen,

            /// <summary>충돌 구획: 정규 좌표(<see cref="ToCanonical"/>)로 실제 막히는 지형·줄기·바위만 넣는다.</summary>
            Collision,
        }

        private sealed class CollisionChunk
        {
            public GameObject Object;
            public Mesh Mesh;
            public MeshCollider Collider;
            public bool Full;
            public int Low;
        }

        private readonly Dictionary<Vector2Int, CollisionChunk> _collision = new();
        private readonly MeshBuilder _collisionBuilder = new(ExtendedPaletteCount);
        private readonly List<int> _collisionColors = new();
        private readonly List<Vector2Int> _collisionPending = new();
        private Transform _collisionRoot;

        /// <summary>지금 읽고 있는 충돌 구획 수(진단용).</summary>
        public int CollisionChunkCount => _collision.Count;

        /// <summary>지금까지 만든 충돌 구획 수와 걸린 시간(진단용, 밀리초 합).</summary>
        public int CollisionBuilds { get; private set; }

        /// <summary>충돌 구획을 만드는 데 쓴 시간 합(밀리초, 진단용).</summary>
        public double CollisionBuildMilliseconds { get; private set; }

        /// <summary>
        /// 지붕 걷어내기와 상관없는 정규 좌표(= 걷어내기가 없을 때의 <see cref="ToPosition"/>)로 면 좌표를 월드 위치로 바꾼다.
        /// 물리 위치는 항상 이 좌표다.
        /// </summary>
        public Vector3 ToCanonical(float u, float h, float v)
        {
            SurfaceVector3 position = _surface.WorldPosition(u, h, v);
            return new Vector3(position.X * BlockSize, position.Y * BlockSize, position.Z * BlockSize);
        }

        // 공통 생성 경로의 좌표: 화면은 공통 격자(ToPosition), 충돌은 정규 좌표(ToCanonical). 용도는 호출부가 인자로 정한다.
        private Vector3 PositionFor(BuildPurpose purpose, float u, float h, float v)
        {
            return purpose == BuildPurpose.Collision ? ToCanonical(u, h, v) : ToPosition(u, h, v);
        }

        // 열 (u, v) 의 연속 지면점(정규 좌표). 면 밖 좌표는 가장자리의 접선으로 이어 늘린다.
        private Vector3 GroundExtended(float u, float v)
        {
            float width = _surface.Width;
            float clampedU = Mathf.Clamp(u, 0f, width);
            float clampedV = Mathf.Clamp(v, 0f, width);
            Vector3 ground = GroundPoint(clampedU, clampedV);
            if (clampedU != u)
            {
                ground += TangentU(clampedU, clampedV) * (u - clampedU);
            }

            if (clampedV != v)
            {
                ground += TangentV(clampedU, clampedV) * (v - clampedV);
            }

            return ground;
        }

        private Vector3 GroundPoint(float u, float v)
        {
            int column = Mathf.Min(Mathf.FloorToInt(u), _surface.Width - 1);
            int row = Mathf.Min(Mathf.FloorToInt(v), _surface.Width - 1);
            return ToCanonical(u, _surface.HeightAt(column, row), v);
        }

        private Vector3 TangentU(float u, float v)
        {
            float width = _surface.Width;
            float low = Mathf.Max(0f, u - 0.5f);
            float high = Mathf.Min(width, u + 0.5f);
            return (GroundPoint(high, v) - GroundPoint(low, v)) / Mathf.Max(0.0001f, high - low);
        }

        private Vector3 TangentV(float u, float v)
        {
            float width = _surface.Width;
            float low = Mathf.Max(0f, v - 0.5f);
            float high = Mathf.Min(width, v + 0.5f);
            return (GroundPoint(u, high) - GroundPoint(u, low)) / Mathf.Max(0.0001f, high - low);
        }

        /// <summary>
        /// 물리 위치(정규 좌표)를 이 면의 (u, v, h) 로 되돌린다. (u, v) 는 기준 값에서 뉴턴 반복으로 구하고, 면 밖으로 나간 값은 그대로 돌려준다
        /// (모서리 넘기 판정용). h 는 열의 지면 높이 + 지면점에서 법선 방향으로 잰 오프셋(블록)이다.
        /// </summary>
        public void ProjectCanonical(Vector3 position, ref float u, ref float v, out float h)
        {
            if (_surface.LinearChart)
            {
                _surface.ChartFaceCoordinates(new SurfaceVector3(position.x / BlockSize, position.y / BlockSize, position.z / BlockSize), out u, out h, out v);
                return;
            }

            float width = _surface.Width;
            for (int i = 0; i < 4; i++)
            {
                float cu = Mathf.Clamp(u, 0f, width);
                float cv = Mathf.Clamp(v, 0f, width);
                Vector3 normal = SurfaceNormalVector(cu, cv);
                Vector3 residual = Vector3.ProjectOnPlane(position - GroundExtended(u, v), normal);
                Vector3 tu = TangentU(cu, cv);
                Vector3 tv = TangentV(cu, cv);
                float a11 = Vector3.Dot(tu, tu);
                float a12 = Vector3.Dot(tu, tv);
                float a22 = Vector3.Dot(tv, tv);
                float b1 = Vector3.Dot(residual, tu);
                float b2 = Vector3.Dot(residual, tv);
                float det = (a11 * a22) - (a12 * a12);
                if (det < 1e-8f)
                {
                    break;
                }

                float du = ((b1 * a22) - (b2 * a12)) / det;
                float dv = ((a11 * b2) - (a12 * b1)) / det;
                u = Mathf.Clamp(u + du, -width, width * 2f);
                v = Mathf.Clamp(v + dv, -width, width * 2f);
                if (Mathf.Abs(du) + Mathf.Abs(dv) < 0.002f)
                {
                    break;
                }
            }

            float sampleU = Mathf.Clamp(u, 0f, width);
            float sampleV = Mathf.Clamp(v, 0f, width);
            Vector3 up = SurfaceNormalVector(sampleU, sampleV);
            int column = Mathf.Min(Mathf.FloorToInt(sampleU), _surface.Width - 1);
            int row = Mathf.Min(Mathf.FloorToInt(sampleV), _surface.Width - 1);
            h = _surface.HeightAt(column, row) + (Vector3.Dot(position - GroundExtended(u, v), up) / BlockSize);
        }

        /// <summary>면 좌표 (u, v) 의 바깥 단위 법선(면 밖은 가장자리 값).</summary>
        public Vector3 SurfaceNormalVector(float u, float v)
        {
            SurfaceVector3 normal = _surface.SurfaceNormalAt(Mathf.Clamp(u, 0f, _surface.Width), Mathf.Clamp(v, 0f, _surface.Width));
            return new Vector3(normal.X, normal.Y, normal.Z).normalized;
        }

        /// <summary>(u, v) 가 놓인 충돌 구획이 지금 쓸 만한가(굴 속이면 실제 복셀을 읽은 구획이어야 한다).</summary>
        public bool HasUsableCollision(float u, float v, bool underground)
        {
            var key = new Vector2Int(Mathf.FloorToInt(Mathf.Clamp(u, 0f, _surface.Width - 1f) / ChunkSize), Mathf.FloorToInt(Mathf.Clamp(v, 0f, _surface.Width - 1f) / ChunkSize));
            if (VoxelCoversChunk(key))
            {
                return VoxelCollisionReady;
            }

            return _collision.TryGetValue(key, out CollisionChunk chunk) && (!underground || chunk.Full);
        }

        /// <summary>
        /// (u, v) 둘레의 충돌 구획을 준비하고 먼 것을 지운다. 플레이어가 선 구획은 시간 한도와 상관없이 즉시 만든다.
        /// </summary>
        /// <param name="underground">굴 속인가. true 면 실제 복셀 전체를 읽은 구획만 쓸 만하다.</param>
        /// <param name="feetBlock">발 높이(블록). 굴 속 충돌의 깊이 한계를 정한다.</param>
        /// <param name="budget">이번에 만들 최대 구획 수(서 있는 구획 제외).</param>
        /// <param name="maxMilliseconds">0 보다 크면 서 있는 구획 외 구획 만들기에 쓰는 시간 한도.</param>
        public void UpdateCollision(float u, float v, bool underground, int feetBlock, int budget, float maxMilliseconds)
        {
            int last = (_surface.Width - 1) / ChunkSize;
            int radius = underground ? CaveCollisionRadius : SurfaceCollisionRadius;
            int centerU = Mathf.Clamp(Mathf.FloorToInt(u / ChunkSize), 0, last);
            int centerV = Mathf.Clamp(Mathf.FloorToInt(v / ChunkSize), 0, last);
            int wantedLow = underground
                ? Mathf.Max(0, ((feetBlock - CaveCollisionDepth) / CaveCollisionBucket) * CaveCollisionBucket)
                : -1;

            _collisionPending.Clear();
            for (int x = Mathf.Max(0, centerU - radius); x <= Mathf.Min(last, centerU + radius); x++)
            {
                for (int z = Mathf.Max(0, centerV - radius); z <= Mathf.Min(last, centerV + radius); z++)
                {
                    var key = new Vector2Int(x, z);
                    // 복셀이 지형 충돌을 맡는 구획은 소품(나무 줄기·바위·세트 피스) 충돌만 이 경로가 만든다.
                    bool covered = VoxelCoversChunk(key);
                    if (!_collision.TryGetValue(key, out CollisionChunk existing)
                        || (!covered && underground && (!existing.Full || existing.Low > wantedLow)))
                    {
                        _collisionPending.Add(key);
                    }
                }
            }

            if (_collisionPending.Count > 1)
            {
                var center = new Vector2Int(centerU, centerV);
                _collisionPending.Sort((a, b) => (a - center).sqrMagnitude.CompareTo((b - center).sqrMagnitude));
            }

            long startTicks = System.Diagnostics.Stopwatch.GetTimestamp();
            long limitTicks = (long)(maxMilliseconds * System.Diagnostics.Stopwatch.Frequency / 1000f);
            int built = 0;
            bool any = false;
            for (int i = 0; i < _collisionPending.Count; i++)
            {
                Vector2Int key = _collisionPending[i];
                bool standing = key.x == centerU && key.y == centerV;
                if (!standing)
                {
                    if (built >= budget
                        || (limitTicks > 0 && System.Diagnostics.Stopwatch.GetTimestamp() - startTicks >= limitTicks))
                    {
                        break;
                    }

                    built++;
                }

                BuildCollisionChunk(key, underground, wantedLow);
                any = true;
            }

            List<Vector2Int> drop = null;
            foreach (Vector2Int key in _collision.Keys)
            {
                if (Mathf.Abs(key.x - centerU) > radius + 1 || Mathf.Abs(key.y - centerV) > radius + 1)
                {
                    (drop ??= new List<Vector2Int>()).Add(key);
                }
            }

            if (drop != null)
            {
                foreach (Vector2Int key in drop)
                {
                    DestroyCollisionChunk(_collision[key]);
                    _collision.Remove(key);
                }
            }

            if (any)
            {
                // 같은 프레임의 물리 질의가 새 콜라이더를 보게 한다.
                Physics.SyncTransforms();
            }
        }

        /// <summary>모든 충돌 구획을 지운다(지형 높이가 바뀐 뒤 등).</summary>
        public void ClearCollision()
        {
            foreach (CollisionChunk chunk in _collision.Values)
            {
                DestroyCollisionChunk(chunk);
            }

            _collision.Clear();
        }

        private void BuildCollisionChunk(Vector2Int key, bool full, int low)
        {
            long start = System.Diagnostics.Stopwatch.GetTimestamp();
            // 충돌 경로는 화면용 공유 버퍼(빌보드·페이드 나무·횃불)에 쓰지 않는다(호출부가 BuildPurpose 로 분기한다). 되돌리는 코드는 두지 않는다.
            MeshBuilder builder = _collisionBuilder;
            builder.Clear();
            builder.ColorOffset = 0;
            int firstU = key.x * ChunkSize;
            int firstV = key.y * ChunkSize;
            bool propsOnly = VoxelCoversChunk(key);
            ChunkVoxels voxels = propsOnly ? null : new ChunkVoxels(this, firstU, firstV, BuildPurpose.Collision, full, full ? low : -1);
            for (int u = firstU; u < Mathf.Min(firstU + ChunkSize, _surface.Width); u++)
            {
                for (int v = firstV; v < Mathf.Min(firstV + ChunkSize, _surface.Width); v++)
                {
                    if (!propsOnly)
                    {
                        AddColumn(builder, voxels, u, v, BuildPurpose.Collision);
                    }

                    PlacedTree? tree = TreeIn(new Vector2Int(u / TreeGrid, v / TreeGrid));
                    if (tree.HasValue && tree.Value.Position == new Vector2Int(u, v))
                    {
                        if (IsBiomeLarge(tree.Value.Kind))
                        {
                            AddLargeObjectCollision(builder, u, v, tree.Value);
                        }
                        else
                        {
                            AddTrunkCollision(builder, u, v, tree.Value);
                        }
                    }

                    AddSetPieceCollision(builder, u, v);
                }
            }

            if (_collisionRoot == null)
            {
                _collisionRoot = new GameObject("Collision").transform;
                _collisionRoot.SetParent(_root, false);

                // 캐릭터 물리(CapsuleMotor)는 내부(큐브) 좌표로 움직인다. 확대 공간의 회전을 상쇄해 충돌체를 그 좌표에 둔다.
                _collisionRoot.localRotation = Quaternion.Inverse(_viewRotation);
            }

            if (!_collision.TryGetValue(key, out CollisionChunk chunk))
            {
                var go = new GameObject($"Collision {key.x},{key.y}") { layer = CollisionLayer };
                go.transform.SetParent(_collisionRoot, false);
                chunk = new CollisionChunk { Object = go, Collider = null };
                _collision[key] = chunk;
            }

            if (propsOnly && builder.VertexCount == 0)
            {
                chunk.Full = full;
                chunk.Low = low;
                return; // 소품이 없는 구획: 충돌체를 만들지 않는다(다시 대기열에 오르지 않게 기록만 남긴다)
            }

            chunk.Collider ??= chunk.Object.AddComponent<MeshCollider>();

            // 새 메시를 만들어 바꿔 끼운다(굽는 것은 콜라이더에 붙일 때 한 번).
            var mesh = new Mesh { name = "DetailCollision", indexFormat = IndexFormat.UInt32 };
            builder.Build(mesh, _collisionColors);
            chunk.Collider.sharedMesh = null;
            chunk.Collider.cookingOptions = MeshColliderCookingOptions.CookForFasterSimulation | MeshColliderCookingOptions.UseFastMidphase;
            chunk.Collider.sharedMesh = mesh;
            if (chunk.Mesh != null)
            {
                Object.Destroy(chunk.Mesh);
            }

            chunk.Mesh = mesh;
            chunk.Full = full;
            chunk.Low = low;

            CollisionBuilds++;
            CollisionBuildMilliseconds += (System.Diagnostics.Stopwatch.GetTimestamp() - start) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
        }

        private static void DestroyCollisionChunk(CollisionChunk chunk)
        {
            if (chunk.Mesh != null)
            {
                Object.Destroy(chunk.Mesh);
            }

            if (chunk.Object != null)
            {
                Object.Destroy(chunk.Object);
            }
        }

        // 나무 줄기 한 개: 수관은 넣지 않는다. 줄기 폭은 TrunkVoxels 복셀(TreeScale 블록씩).
        private void AddTrunkCollision(MeshBuilder builder, int u, int v, PlacedTree tree)
        {
            int ground = _surface.HeightAt(u, v);
            int trunk = !IsBiomeLarge(tree.Kind) && tree.Kind == TreeKind.Tall ? 6 : TrunkHeight;
            float width = TrunkVoxels * TreeScale;
            float height = trunk * TreeScale;
            Vector3 center = ToCanonical(u + (width * 0.5f), ground + (height * 0.5f), v + (width * 0.5f));
            builder.AddBox(center, new Vector3(width, height, width), Stone, BasisAt(u + (width * 0.5f), v + (width * 0.5f)));
        }

        // 군계 대형 오브젝트(선인장·거대 버섯·수정 스파이어·유빙 갈빗대·흑요석 기둥·탄화 고사목·수양버들·사암 기둥): 보이는 복셀 면 그대로를 충돌로 쓴다.
        // 예전에는 줄기 발치 4x4 칸 상자뿐이라 팔·갓·넓은 아랫부분은 통과됐다(디렉터 요청 2026-12-15). 수양버들 늘어진 가닥은 걸리적거려서 뺀다.
        private void AddLargeObjectCollision(MeshBuilder builder, int u, int v, PlacedTree tree)
        {
            int ground = _surface.HeightAt(u, v);
            var large = new Dictionary<Vector3Int, int>();
            BuildBiomeLarge(large, tree.Kind, Hash(new Int3(u, v, 9), 6));
            if (tree.Kind == TreeKind.Willow)
            {
                var strands = new List<Vector3Int>();
                foreach (Vector3Int cell in large.Keys)
                {
                    if (cell.y < 5 && (cell.x < 0 || cell.x > 1 || cell.z < 0 || cell.z > 1))
                    {
                        strands.Add(cell);
                    }
                }

                foreach (Vector3Int cell in strands)
                {
                    large.Remove(cell);
                }
            }

            EmitVoxels(builder, u, v, ground, large, false, BuildPurpose.Collision);
        }

        // 막히는 바위(Boulder)·통나무(Log) 한 개(덤불은 통과). 장식 종류 고르는 규칙은 AddDecoration 과 같다.
        private void AddBoulderCollision(MeshBuilder builder, int u, int v, int height, Int3 source, Biome biome)
        {
            Decoration kind;
            if (_biomes == null)
            {
                kind = _scatter.DecorationAt(source, biome);
            }
            else
            {
                BiomeKind slot = SlotBiomeAt(source);
                SurfaceZone zone = _surface.ZoneAt(u, v);
                BiomeProp prop = _scatter.PropAt(source, slot, zone, _surface.CoverPlaceAt(u, v));
                if (prop != BiomeProp.None && !UseMeadow(u, v, source))
                {
                    return;
                }

                kind = prop != BiomeProp.None ? LegacyKindOf(prop) : Decoration.None;
                bool treeBiome = slot == BiomeKind.Grass || slot == BiomeKind.Forest;
                if (kind == Decoration.None && treeBiome && zone != SurfaceZone.CartPath && !IsPondSide(u, v))
                {
                    kind = _scatter.DecorationAt(source, biome);
                }
            }

            float scale = PropScale;
            if (kind == Decoration.Bush)
            {
                return; // 덤불은 지나갈 수 있다(디렉터 요청 2026-12-15): 보이기만 하고 충돌은 넣지 않는다.
            }

            if (kind == Decoration.Log)
            {
                int logHash = Hash(source, 2);
                Vector3 logSize = (logHash & 1) == 0 ? new Vector3(1.7f, 0.4f, 0.45f) : new Vector3(0.45f, 0.4f, 1.7f);
                builder.AddBox(
                    ToCanonical(u + (0.5f * scale), height + (0.2f * scale), v + (0.5f * scale)),
                    logSize * scale,
                    Stone,
                    BasisAt(u + (0.5f * scale), v + (0.5f * scale)));
                return;
            }

            if (kind != Decoration.Boulder)
            {
                return;
            }

            builder.AddBox(
                ToCanonical(u + (0.5f * PropScale), height + (0.6f * scale), v + (0.5f * PropScale)),
                new Vector3(1.5f, 1.2f, 1.5f) * scale,
                Stone,
                BasisAt(u + (0.5f * PropScale), v + (0.5f * PropScale)));
        }
    }
}
