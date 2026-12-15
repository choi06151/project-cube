using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CUBE.Shared;
using CUBE.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 원본 지형을 슬롯별 메시로 만든다. 메시는 슬롯의 원본 칸을 슬롯 로컬 좌표(한 변 1)에 놓은 것이라,
    /// 슬롯 Transform 을 옮기고 돌리면 지형이 함께 움직인다. 층을 돌릴 때 다시 만들지 않는다.
    /// </summary>
    public sealed partial class CubeTerrainRenderer : IDisposable
    {
        // 팔레트 번호. 풀 윗면은 지면 높이(골짜기 → 능선)로 나눠 멀리서도 지형의 흐름이 읽히게 한다.
        private const int ValleyGrass = 0;
        private const int PlainGrass = 1;
        private const int SlopeGrass = 2;
        private const int RidgeGrass = 3;
        // 4·5·6 은 예전 공통 흙·돌·바위 자리(폐기, 사용하지 않는다). 절삭면은 군계별 지층색을 쓴다.

        private const int SnowColor = 7;
        private const int MouthDark = 8;
        private const int MouthRing = 9;
        // 호수 수면(얕은 물·깊은 물)·물가 기슭 색(PROVISIONAL).
        private const int LakeShallowColor = 10;
        private const int LakeDeepColor = 11;
        private const int LakeShoreColor = 12;
        // 9군계 프로토타입: 군계당 4단 표면색(인덱스 13 ~ 48, 총 36개).
        private const int BiomeBase = 13;
        // 군계별 3단 절삭면 지층색(군계당 5색: 표피·중간·중간 줄무늬·심층·심층 열맥/정동).
        private const int StrataBase = BiomeBase + (BiomeMap.BiomeCount * 4);
        // 지표 구역 윗면색(SurfaceZone 값 그대로 오프셋). 색이 없는 구역 자리는 비워 둔다.
        private const int ZoneBase = StrataBase + (BiomeMap.BiomeCount * BiomePalette.StratumCount);
        private const int ZoneCount = 21;
        // 대형 상징물·시그니처 건물 복셀색(PropColor 값 그대로 오프셋).
        private const int PropBase = ZoneBase + ZoneCount;
        private const int TotalPaletteCount = PropBase + 40;

        // 절삭면 층 두께(표본 칸 단위, 표본 한 칸 = 원본 stride 칸). PROVISIONAL(확정 아님): 표피 1, 중간 1, 심층 2+(절삭면에서 세 단이 한눈에 읽히도록 얇게).
        private const int SkinLayers = 1;
        private const int MidLayers = 1;

        // 굴 입구 표시: 입구에서 이 칸 수 안은 어두운 구멍색, 그 바깥 이 칸 수까지는 주황 테두리. 멀리서도 입구가 보이게 한다. PROVISIONAL(확정 아님).
        private const int MouthDarkRadius = 8;
        private const int MouthRingRadius = 16;

        // 에베레스트 높이의 이 백분율보다 위는 눈 색. PROVISIONAL(확정 아님).
        private const int SnowLinePercent = 55;

        // PROVISIONAL(확정 아님): 기본 10색 + 9군계×4단 색.
        private static readonly Color[] BasePalette =
        {
            new(0.30f, 0.55f, 0.42f),
            new(0.52f, 0.73f, 0.43f),
            new(0.69f, 0.82f, 0.48f),
            new(0.87f, 0.88f, 0.60f),
            new(0.62f, 0.48f, 0.33f),
            new(0.55f, 0.52f, 0.58f),
            new(0.74f, 0.71f, 0.76f),
            new(0.97f, 0.98f, 1.00f),
            new(0.14f, 0.08f, 0.22f),
            new(1.00f, 0.55f, 0.12f),
            new(0.42f, 0.80f, 0.84f),
            new(0.20f, 0.48f, 0.66f),
            new(0.78f, 0.75f, 0.60f),
        };

        private static readonly Int3[] Directions =
        {
            new Int3(1, 0, 0), new Int3(-1, 0, 0),
            new Int3(0, 1, 0), new Int3(0, -1, 0),
            new Int3(0, 0, 1), new Int3(0, 0, -1),
        };

        // 스스로 빛나는 색(용암·마그마 열맥·발광 구역). 둘레 블록에 빛이 번진다.
        private readonly bool[] _glows = new bool[TotalPaletteCount];
        // 팔레트 색은 정점 데이터로 넣고 재질은 일반·강조 두 개만 쓴다(전에는 팔레트마다 재질 2개, 310개였다).
        // 색은 재질 색과 같게 선형 공간 값으로 미리 바꿔 둔다. 강조색은 예전처럼 감마 공간에서 흰색 쪽으로 18% 섞는다.
        private readonly Vector4[] _palette = new Vector4[TotalPaletteCount];
        private readonly Vector4[] _paletteHighlight = new Vector4[TotalPaletteCount];
        private readonly Material _normalMaterial;
        private readonly Material _highlightMaterial;
        private readonly MeshRenderer[] _renderers = new MeshRenderer[CubePlacement.SlotCount];
        private readonly Mesh[] _meshes = new Mesh[CubePlacement.SlotCount];
        private readonly Transform[] _slots;

        public CubeTerrainRenderer(Transform[] slots)
        {
            _slots = slots;
            // 블록 모서리 그늘을 정점색으로 받는 전용 셰이더. 없으면(빌드에서 빠진 경우) 예전처럼 URP Lit 을 쓴다.
            Shader shader = Resources.Load<Shader>("Overview/OverviewVoxel") ?? Shader.Find("Universal Render Pipeline/Lit");
            _normalMaterial = CreateMaterial(shader, false);
            _highlightMaterial = CreateMaterial(shader, true);
            for (int i = 0; i < BasePalette.Length; i++)
            {
                // 물 표면 반짝임·반사(OverviewVoxel 셰이더의 물 표시).
                DefineColor(i, BasePalette[i], false, i == LakeShallowColor || i == LakeDeepColor);
            }

            for (int b = 0; b < BiomeMap.BiomeCount; b++)
            {
                for (int t = 0; t < 4; t++)
                {
                    DefineColor(BiomeBase + (b * 4) + t, BiomePalette.OverviewTier((BiomeKind)b, t), false, false);
                }
            }

            for (int b = 0; b < BiomeMap.BiomeCount; b++)
            {
                for (int t = 0; t < BiomePalette.StratumCount; t++)
                {
                    DefineColor(StrataBase + (b * BiomePalette.StratumCount) + t, BiomePalette.Stratum((BiomeKind)b, t), (BiomeKind)b == BiomeKind.Volcano && t == 4, false);
                }
            }

            for (int z = 0; z < ZoneCount; z++)
            {
                if (BiomePalette.TryZoneColor((SurfaceZone)z, out Color zoneColor, out bool glow))
                {
                    DefineColor(ZoneBase + z, zoneColor, glow, false);
                }
            }

            for (int p = 0; p < OverviewProps.Count; p++)
            {
                var propColor = (PropColor)p;
                DefineColor(PropBase + p, OverviewProps.ColorOf(propColor), OverviewProps.IsEmissive(propColor), false);
            }

            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                var child = new GameObject("Terrain");
                child.transform.SetParent(slots[id], false);
                _meshes[id] = new Mesh { name = $"SlotTerrain {id}", indexFormat = IndexFormat.UInt32 };
                child.AddComponent<MeshFilter>().sharedMesh = _meshes[id];
                _renderers[id] = child.AddComponent<MeshRenderer>();
                CreateMoteObject(id, slots[id]);
            }
        }

        /// <summary>지형을 바꾼다(새 시드). 군계별 대형 상징물과 시그니처 건물도 슬롯 메시에 함께 만든다.</summary>
        public void Build(TerrainField terrain, BiomeMap biomes = null, SignatureBuildingPlan buildings = null)
        {
            Apply(Prepare(terrain, biomes, buildings), CubePlacement.SlotCount);
        }

        /// <summary>
        /// 슬롯 27개의 메시 자료를 계산한다. Unity 객체를 만지지 않으므로 어느 스레드에서든 부를 수 있다(새 시드 생성을 작업 스레드로 돌린다).
        /// 지형 질의는 결정적이고 캐시는 같은 값을 덮어쓰기만 하므로 순서와 상관없이 결과가 같다. 동굴 망은 지연 생성이라 먼저 만든다.
        /// </summary>
        public PreparedBuild Prepare(TerrainField terrain, BiomeMap biomes = null, SignatureBuildingPlan buildings = null)
        {
            _ = terrain.Caves;
            var geometry = new SlotGeometry[CubePlacement.SlotCount];
            Parallel.For(0, CubePlacement.SlotCount, id => geometry[id] = ComputeSlot(terrain, id, biomes, buildings));
            return new PreparedBuild(geometry);
        }

        /// <summary>
        /// 준비된 메시 자료를 슬롯에 채운다(메인 스레드). 한 번에 maxSlots 개까지만 채우고, 호출을 거듭해 나눠 채울 수 있다.
        /// </summary>
        /// <returns>아직 채우지 못한 슬롯 수(0이면 끝).</returns>
        public int Apply(PreparedBuild prepared, int maxSlots)
        {
            int applied = 0;
            while (prepared.Next < prepared.Slots.Length && applied < maxSlots)
            {
                ApplySlot(prepared.Next, prepared.Slots[prepared.Next]);
                prepared.Next++;
                applied++;
            }

            return prepared.Slots.Length - prepared.Next;
        }

        /// <summary>작업 스레드가 계산해 둔 슬롯 메시 자료 묶음.</summary>
        public sealed class PreparedBuild
        {
            internal PreparedBuild(SlotGeometry[] slots)
            {
                Slots = slots;
            }

            internal SlotGeometry[] Slots { get; }

            internal int Next { get; set; }
        }

        /// <summary>슬롯의 지형 메시. 새 시드에서도 같은 객체를 다시 채운다.</summary>
        public Mesh MeshOf(int slotId)
        {
            return _meshes[slotId];
        }

        public void SetHighlighted(int slotId, bool highlighted)
        {
            _renderers[slotId].sharedMaterial = highlighted ? _highlightMaterial : _normalMaterial;
        }

        public void Dispose()
        {
            foreach (Mesh mesh in _meshes)
            {
                UnityEngine.Object.Destroy(mesh);
            }

            UnityEngine.Object.Destroy(_normalMaterial);
            UnityEngine.Object.Destroy(_highlightMaterial);
            DisposeMotes();

        }

        private static Material CreateMaterial(Shader shader, bool highlighted)
        {
            var material = new Material(shader) { name = highlighted ? "OverviewVoxel_Highlight" : "OverviewVoxel" };
            material.SetFloat(ShaderIds.Smoothness, 0f);
            material.SetFloat(ShaderIds.Metallic, 0f);
            material.SetFloat("_Highlight", highlighted ? 1f : 0f);
            return material;
        }

        // 팔레트 한 칸: xyz = 선형 색, w = 표시(1 물, 2 자체 발광 — 조명과 무관하게 밝고 맥동하며 둘레로 빛이 번진다). PROVISIONAL(확정 아님).
        private void DefineColor(int index, Color color, bool emissive, bool water)
        {
            float flags = (water ? 1f : 0f) + (emissive ? 2f : 0f);
            Color linear = color.linear;
            Color highlight = Color.Lerp(color, Color.white, 0.18f).linear;
            _palette[index] = new Vector4(linear.r, linear.g, linear.b, flags);
            _paletteHighlight[index] = new Vector4(highlight.r, highlight.g, highlight.b, flags);
            _glows[index] = emissive;
        }

        // 여기서 slotId 는 작은 큐브(셀) 번호다. 군계는 칸마다 그 칸이 속한 슬롯(큰 면에 노출된 작은 큐브 면)의 것을 읽는다:
        // 꼭짓점 큐브처럼 한 큐브에 면이 여럿이면 면마다 군계가 달라 한 메시 안에서 색이 갈린다.
        private SlotGeometry ComputeSlot(TerrainField terrain, int slotId, BiomeMap biomes, SignatureBuildingPlan buildings)
        {
            int size = terrain.SlotSize;
            int stride = SlotScale.OverviewSampleStride(size, OverviewCellsPerSlot);
            int gridSize = size / stride;
            int sampleOffset = stride / 2;
            Int3 origin = CubePlacement.OriginalPositionOf(slotId);
            var first = new Int3(origin.X * size, origin.Y * size, origin.Z * size);

            // 지형이 솟은 바깥면 쪽으로 격자를 늘린다. 솟은 땅은 원본 지형의 일부라서 슬롯과 함께 움직인다.
            var low = new[] { 0, 0, 0 };
            var high = new[] { gridSize, gridSize, gridSize };
            foreach (Int3 direction in Directions)
            {
                int rise = terrain.FaceMountainHeight(origin, direction);
                if (rise == 0)
                {
                    continue;
                }

                int riseGrid = (rise + stride) / stride;
                int axis = direction.X != 0 ? 0 : direction.Y != 0 ? 1 : 2;
                if (direction.X + direction.Y + direction.Z > 0)
                {
                    high[axis] = gridSize + riseGrid + 1;
                }
                else
                {
                    low[axis] = -riseGrid - 1;
                }
            }

            int dimX = high[0] - low[0];
            int dimY = high[1] - low[1];
            int dimZ = high[2] - low[2];
            var solid = new bool[dimX * dimY * dimZ];
            for (int z = low[2]; z < high[2]; z++)
            {
                int cz = first.Z + (z * stride) + sampleOffset;
                for (int y = low[1]; y < high[1]; y++)
                {
                    int cy = first.Y + (y * stride) + sampleOffset;
                    int rowBase = dimX * ((y - low[1]) + (dimY * (z - low[2])));
                    for (int x = low[0]; x < high[0]; x++)
                    {
                        int cx = first.X + (x * stride) + sampleOffset;
                        solid[(x - low[0]) + rowBase] = terrain.IsSolid(new Int3(cx, cy, cz));
                    }
                }
            }

            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var colors = new List<Color>();
            var triangles = new List<int>[TotalPaletteCount];
            var glowSources = new HashSet<Int3>();
            var litFaces = new List<GlowFace>();
            bool SolidAt(Int3 cell)
            {
                return cell.X >= low[0] && cell.X < high[0] && cell.Y >= low[1] && cell.Y < high[1] && cell.Z >= low[2] && cell.Z < high[2]
                    && solid[(cell.X - low[0]) + (dimX * ((cell.Y - low[1]) + (dimY * (cell.Z - low[2]))))];
            }

            // 지역 함수를 면마다 Func 로 넘기면 면마다 대리자가 새로 만들어진다(시드 하나에 수십만 개). 한 번만 만든다.
            Func<Int3, bool> solidAt = SolidAt;

            for (int z = low[2]; z < high[2]; z++)
            {
                for (int y = low[1]; y < high[1]; y++)
                {
                    for (int x = low[0]; x < high[0]; x++)
                    {
                        if (!solid[(x - low[0]) + (dimX * ((y - low[1]) + (dimY * (z - low[2]))))])
                        {
                            continue;
                        }

                        var local = new Int3(x, y, z);
                        var worldCell = new Int3(
                            first.X + (x * stride) + sampleOffset,
                            first.Y + (y * stride) + sampleOffset,
                            first.Z + (z * stride) + sampleOffset);
                        BiomeKind biome = terrain.BiomeAt(worldCell, biomes);

                        // 칸에만 달린 색조(고도·얼룩)는 드러난 면이 처음 나올 때 한 번만 계산한다.
                        bool tintReady = false;
                        Color cellTint = default;
                        foreach (Int3 direction in Directions)
                        {
                            Int3 next = local + direction;
                            bool inGrid = next.X >= low[0] && next.X < high[0] && next.Y >= low[1] && next.Y < high[1] && next.Z >= low[2] && next.Z < high[2];

                            // 격자(슬롯) 경계 면은 항상 만든다: 층을 돌리거나 벌렸을 때 구멍이 보이면 안 된다.
                            if (inGrid && solid[(next.X - low[0]) + (dimX * ((next.Y - low[1]) + (dimY * (next.Z - low[2]))))])
                            {
                                continue;
                            }

                            var nextWorldCell = new Int3(
                                first.X + (next.X * stride) + sampleOffset,
                                first.Y + (next.Y * stride) + sampleOffset,
                                first.Z + (next.Z * stride) + sampleOffset);

                            // 슬롯 경계 너머가 고체면 조립 상태에선 틈 안쪽에서만 보이는 면이다. 어두우면 지형을 따라 선이 그려져 보이므로 군계 기본색으로 둔다.
                            int faceColor = !inGrid && terrain.IsSolid(nextWorldCell)
                                ? SurfaceColorForBiome(biome, 1)
                                : ColorIndex(terrain, worldCell, direction, biome, stride);
                            triangles[faceColor] ??= new List<int>();
                            if (_glows[faceColor])
                            {
                                glowSources.Add(next);
                            }
                            else
                            {
                                litFaces.Add(new GlowFace(vertices.Count, next));
                            }

                            AddFace(vertices, normals, triangles[faceColor], local, direction, gridSize);
                            if (!tintReady)
                            {
                                cellTint = HeightTint(terrain, worldCell) * Patch(worldCell, stride) * SurfaceDetail(biome, worldCell, stride);
                                tintReady = true;
                            }

                            AddFaceShade(colors, local, direction, CellHash(worldCell, stride), cellTint, solidAt);
                        }
                    }
                }
            }

            var motes = new List<MoteSeed>();
            if (biomes != null)
            {
                AddProps(terrain, biomes, buildings, slotId, solid, low, high, stride, gridSize, vertices, normals, colors, triangles, motes);
            }

            while (colors.Count < vertices.Count)
            {
                colors.Add(new Color(1f, 1f, 1f, 0f));
            }

            SpreadGlow(colors, glowSources, litFaces);

            // 면마다 정점 4개를 따로 쓰므로 정점 하나는 팔레트 색 하나에만 속한다. 색별 삼각형 목록을 한 서브메시로 합친다.
            var palette = new Vector4[vertices.Count];
            var paletteHighlight = new Vector4[vertices.Count];
            var merged = new List<int>();
            for (int i = 0; i < triangles.Length; i++)
            {
                List<int> list = triangles[i];
                if (list == null)
                {
                    continue;
                }

                foreach (int vertex in list)
                {
                    palette[vertex] = _palette[i];
                    paletteHighlight[vertex] = _paletteHighlight[i];
                }

                merged.AddRange(list);
            }

            return new SlotGeometry(vertices, normals, colors, palette, paletteHighlight, merged, motes);
        }

        private void ApplySlot(int slotId, SlotGeometry geometry)
        {
            Mesh mesh = _meshes[slotId];
            mesh.Clear();
            mesh.SetVertices(geometry.Vertices);
            mesh.SetNormals(geometry.Normals);
            mesh.SetColors(geometry.Colors);
            mesh.SetUVs(3, geometry.Palette);
            mesh.SetUVs(4, geometry.PaletteHighlight);
            mesh.subMeshCount = 1;
            mesh.SetTriangles(geometry.Triangles, 0);
            mesh.RecalculateBounds();
            ApplyMotes(slotId, geometry.Motes);
            SetHighlighted(slotId, false);
        }

        // 작업 스레드가 만든 슬롯 하나의 메시 자료(Unity 객체는 메인 스레드에서만 만질 수 있어 자료만 넘긴다).
        internal sealed class SlotGeometry
        {
            public SlotGeometry(List<Vector3> vertices, List<Vector3> normals, List<Color> colors, Vector4[] palette, Vector4[] paletteHighlight, List<int> triangles, List<MoteSeed> motes)
            {
                Motes = motes;
                Vertices = vertices;
                Normals = normals;
                Colors = colors;
                Palette = palette;
                PaletteHighlight = paletteHighlight;
                Triangles = triangles;
            }

            public List<Vector3> Vertices { get; }

            public List<Vector3> Normals { get; }

            public List<Color> Colors { get; }

            public Vector4[] Palette { get; }

            public Vector4[] PaletteHighlight { get; }

            public List<int> Triangles { get; }

            /// <summary>군계별로 떠다니는 작은 입자의 씨앗(위치·방향·종류). 입자 메시를 만든다.</summary>
            public List<MoteSeed> Motes { get; }
        }

        // 고체 칸의 드러난 면 하나의 색. 그 면이 바라보는 빈칸이 속한 큐브 면의 바깥쪽이 "위"다.
        private static int ColorIndex(TerrainField terrain, Int3 cell, Int3 direction, BiomeKind biome, int stride)
        {
            int mouth = MouthColor(terrain, cell);
            if (mouth >= 0)
            {
                return mouth;
            }

            int depth = terrain.DepthOf(cell);
            if (depth < -(terrain.EverestHeight * SnowLinePercent / 100))
            {
                // 화산 꼭대기는 눈 대신 재(중간층 회색)다. 탐험 화면과 같다.
                return biome == BiomeKind.Volcano ? StrataIndex(biome, 2) : SnowColor; // 에베레스트 위쪽만 눈(보통 능선은 이 높이에 못 미친다)
            }

            int surface = terrain.SurfaceDepthAt(cell);
            int belowSurface = depth - surface;
            int layer = belowSurface / Math.Max(1, stride);

            // 절삭면(드러난 옆면): 표피 → 중간층 → 심층. 공통 갈색 흙·회색 돌은 쓰지 않는다(2026-12-11 명세).
            // 전체 화면에서는 맨 위 블록의 옆면(layer 0)이 군계 표면색이라, 두 칸 이상 드러난 곳(절벽·단면)부터 지층이 읽힌다.
            if (layer >= SkinLayers + MidLayers)
            {
                return StrataIndex(biome, StratumOf(biome, cell, layer, true));
            }

            if (surface < -terrain.RockRise)
            {
                return StrataIndex(biome, 3);
            }

            if (layer >= SkinLayers && !IsTop(terrain, cell + direction, direction))
            {
                return StrataIndex(biome, StratumOf(biome, cell, layer, false));
            }

            int waterDepth = terrain.WaterDepthAt(cell);
            if (waterDepth > 0)
            {
                return waterDepth <= 2 ? LakeShallowColor : LakeDeepColor;
            }

            if (terrain.IsShoreAt(cell))
            {
                return LakeShoreColor;
            }

            SurfaceZone zone = terrain.ZoneAt(cell);
            if (biome == BiomeKind.Volcano && zone != SurfaceZone.LavaGroove && IsBridgingLava(terrain, cell, direction, stride))
            {
                // 표본 간격(stride)에 걸러져 용암 줄기가 끊기지 않게, 마주 보는 두 이웃 표본이 모두 용암이면 이 칸도 용암으로 잇는다.
                zone = SurfaceZone.LavaGroove;
            }

            if (BiomePalette.TryZoneColor(zone, out _, out _))
            {
                return ZoneBase + (int)zone;
            }

            int elevation = terrain.ElevationAt(cell);
            int step = Math.Max(1, Math.Min(terrain.SlotSize, SlotScale.BaselineSlotCells) / 22);
            if (elevation <= -step)
            {
                return SurfaceColorForBiome(biome, 0);
            }

            if (elevation <= step)
            {
                return SurfaceColorForBiome(biome, 1);
            }

            return SurfaceColorForBiome(biome, elevation <= step * 3 ? 2 : 3);
        }

        // 면에 평행한 한 축의 앞뒤 이웃 표본이 모두 용암 홈이면 true(좁은 틈 때문에 줄기가 끊기는 것만 메운다).
        private static bool IsBridgingLava(TerrainField terrain, Int3 cell, Int3 direction, int stride)
        {
            int s = Math.Max(1, stride);
            var a = direction.X != 0 ? new Int3(0, s, 0) : new Int3(s, 0, 0);
            var b = direction.Z != 0 ? new Int3(0, s, 0) : new Int3(0, 0, s);
            return (terrain.ZoneAt(cell + a) == SurfaceZone.LavaGroove && terrain.ZoneAt(cell - a) == SurfaceZone.LavaGroove)
                || (terrain.ZoneAt(cell + b) == SurfaceZone.LavaGroove && terrain.ZoneAt(cell - b) == SurfaceZone.LavaGroove);
        }

        private static int StrataIndex(BiomeKind biome, int stratum)
        {
            return StrataBase + ((int)biome * BiomePalette.StratumCount) + stratum;
        }

        private static int CellHash(Int3 cell, int stride)
        {
            unchecked
            {
                int s = Math.Max(1, stride);
                return ((cell.X / s * 73856093) ^ (cell.Y / s * 19349663) ^ (cell.Z / s * 83492791)) & 0x7fffffff;
            }
        }

        // 지층 번호: 0 표피, 1 중간, 2 중간 줄무늬/섬유, 3 심층, 4 심층 열맥/정동.
        private static int StratumOf(BiomeKind biome, Int3 cell, int layer, bool deep)
        {
            int hash = CellHash(cell, 1);
            if (!deep)
            {
                // 중간층 줄무늬는 깊이 번호로 정해 수평 띠가 이어지게 한다(무작위 점무늬 금지). 군계마다 띠 위치만 다르다.
                int offset = biome switch { BiomeKind.Forest or BiomeKind.Mushroom => 1, BiomeKind.Crystal or BiomeKind.Volcano => 0, _ => 2 };
                bool stripe = ((layer + offset) & 1) == 0;
                return stripe ? 2 : 1;
            }

            bool vein = biome switch
            {
                // 화산 열맥은 무작위 점이 아니라 끊기지 않는 가로 띠 한 겹(절삭면에서 이어진 용암 균열).
                BiomeKind.Volcano => layer == SkinLayers + MidLayers + 1,
                BiomeKind.Crystal => (hash % 19) == 0,
                BiomeKind.Mushroom => (hash % 13) == 0,
                BiomeKind.Forest => (hash % 17) == 0,
                _ => (hash % 23) == 0,
            };
            return vein ? 4 : 3;
        }

        private static int SurfaceColorForBiome(BiomeKind biome, int tier)
        {
            return BiomeBase + ((int)biome * 4) + tier;
        }

        // 개미굴 큰 입구(면마다 2~3개) 가까이의 칸이면 구멍/테두리 색 번호, 아니면 -1. 작은 자연 동굴 입구는 큐브 화면에 그리지 않는다(탐험 화면에서 발견).
        private static int MouthColor(TerrainField terrain, Int3 cell)
        {
            int best = int.MaxValue;
            IReadOnlyList<Int3> entrances = terrain.ColonyEntrances;
            for (int i = 0; i < entrances.Count; i++)
            {
                Int3 entrance = entrances[i];
                int dx = cell.X - entrance.X;
                int dy = cell.Y - entrance.Y;
                int dz = cell.Z - entrance.Z;
                best = Math.Min(best, (dx * dx) + (dy * dy) + (dz * dz));
            }

            if (best <= MouthDarkRadius * MouthDarkRadius)
            {
                return MouthDark;
            }

            return best <= MouthRingRadius * MouthRingRadius ? MouthRing : -1;
        }

        // 면이 향한 방향이 그 빈칸에서 가장 가까운 큐브 면의 바깥 방향인가(모서리처럼 거리가 같으면 윗면으로 본다).
        private static bool IsTop(TerrainField terrain, Int3 air, Int3 direction)
        {
            int last = terrain.WorldSize - 1;
            int x = Math.Min(air.X, last - air.X);
            int y = Math.Min(air.Y, last - air.Y);
            int z = Math.Min(air.Z, last - air.Z);
            int coordinate = direction.X != 0 ? air.X : direction.Y != 0 ? air.Y : air.Z;
            int ahead = direction.X + direction.Y + direction.Z > 0 ? last - coordinate : coordinate;
            return ahead <= Math.Min(x, Math.Min(y, z));
        }

        private static void AddFace(List<Vector3> vertices, List<Vector3> normals, List<int> triangles, Int3 local, Int3 direction, int size)
        {
            var normal = new Vector3(direction.X, direction.Y, direction.Z);
            Vector3 side = direction.Y != 0 ? Vector3.right : Vector3.up;
            Vector3 other = Vector3.Cross(normal, side);
            Vector3 center = new Vector3(local.X + 0.5f, local.Y + 0.5f, local.Z + 0.5f) + (normal * 0.5f);

            int start = vertices.Count;
            AddVertex(vertices, normals, center - (side * 0.5f) - (other * 0.5f), normal, size);
            AddVertex(vertices, normals, center + (side * 0.5f) - (other * 0.5f), normal, size);
            AddVertex(vertices, normals, center + (side * 0.5f) + (other * 0.5f), normal, size);
            AddVertex(vertices, normals, center - (side * 0.5f) + (other * 0.5f), normal, size);

            // Unity 는 시계 방향이 앞면이다.
            triangles.Add(start);
            triangles.Add(start + 1);
            triangles.Add(start + 2);
            triangles.Add(start);
            triangles.Add(start + 2);
            triangles.Add(start + 3);
        }

        // PROVISIONAL(확정 아님): 모서리 그늘 단계(막힌 이웃 0~3)와 블록마다 다른 밝기 폭.
        // 2026-12-13 큐브 전체 화면 2차: 면이 단색으로 보이지 않게 블록 밝기 폭을 0.08 → 0.14 로 키우고 넓은 얼룩(Patch)을 곱한다.
        private static readonly float[] CornerShade = { 1f, 0.84f, 0.72f, 0.6f };
        private const float BlockJitter = 0.14f;

        // 2026-12-13 큐브 전체 화면 3차: 지형 블록을 상징물 복셀과 같은 크기로 맞춘다(슬롯당 66 → 33 칸, 원본 12칸 = 블록 하나).
        // 한 화면에 블록 크기가 여럿 섞이면 서로 다른 에셋을 붙인 것처럼 보여서다. PROVISIONAL(확정 아님).
        private const int OverviewCellsPerSlot = 33;

        // 고도 색: 골짜기·물가는 어둡고 차갑게, 능선·산은 밝고 따뜻하게. 이 거리에서 지형 굴곡이 읽히는 것은 블록 잡무늬보다 큰 색 덩어리다.
        // PROVISIONAL(확정 아님): 색과 범위.
        private static readonly Color LowTint = new(0.80f, 0.85f, 0.96f, 1f);
        private static readonly Color HighTint = new(1.08f, 1.04f, 0.96f, 1f);

        private static Color HeightTint(TerrainField terrain, Int3 worldCell)
        {
            float depth = terrain.DepthOf(worldCell);
            float t = Mathf.InverseLerp(terrain.MaxRelief, -terrain.EverestHeight * 0.6f, depth);
            return Color.LerpUnclamped(LowTint, HighTint, t * t * (3f - (2f * t)));
        }

        // 넓은 얼룩: 원본 칸 좌표의 저주파 값 노이즈(블록 여러 개에 걸친 밝고 어두운 무늬). PROVISIONAL(확정 아님): 크기 7 표본 칸, 폭 ±10%.
        private const float PatchCells = 4f;
        private const float PatchAmount = 0.10f;

        // 발광 블록 빛 번짐: 표본 칸 반지름과 세기(정점색 알파 = 번짐 정도, 셰이더가 따뜻한 빛을 더한다). PROVISIONAL(확정 아님).
        private const int GlowRadius = 2;
        private const float GlowStrength = 0.85f;

        private readonly struct GlowFace
        {
            public GlowFace(int firstVertex, Int3 air)
            {
                FirstVertex = firstVertex;
                Air = air;
            }

            public int FirstVertex { get; }

            public Int3 Air { get; }
        }

        // 발광 면 앞 빈칸에서 GlowRadius 칸까지 거리(체비쇼프 대신 6방향 걸음 수)를 넓혀, 둘레 면의 정점 알파에 번짐 세기를 넣는다.
        private static void SpreadGlow(List<Color> colors, HashSet<Int3> sources, List<GlowFace> faces)
        {
            if (sources.Count == 0)
            {
                return;
            }

            var distance = new Dictionary<Int3, int>();
            var frontier = new List<Int3>(sources);
            foreach (Int3 cell in sources)
            {
                distance[cell] = 0;
            }

            for (int step = 1; step <= GlowRadius; step++)
            {
                var next = new List<Int3>();
                foreach (Int3 cell in frontier)
                {
                    foreach (Int3 direction in Directions)
                    {
                        Int3 n = cell + direction;
                        if (!distance.ContainsKey(n))
                        {
                            distance[n] = step;
                            next.Add(n);
                        }
                    }
                }

                frontier = next;
            }

            foreach (GlowFace face in faces)
            {
                if (!distance.TryGetValue(face.Air, out int d))
                {
                    continue;
                }

                float t = 1f - (d / (GlowRadius + 1f));
                float glow = GlowStrength * t * t;
                for (int i = 0; i < 4; i++)
                {
                    Color c = colors[face.FirstVertex + i];
                    c.a = Mathf.Max(c.a, glow);
                    colors[face.FirstVertex + i] = c;
                }
            }
        }

        private static Color Patch(Int3 worldCell, int stride)
        {
            float s = stride * PatchCells;
            float n = ValueNoise(worldCell.X / s, worldCell.Y / s, worldCell.Z / s);
            float v = 1f + (PatchAmount * ((n * 2f) - 1f));
            return new Color(v, v, v, 1f);
        }

        private static float ValueNoise(float x, float y, float z)
        {
            int ix = Mathf.FloorToInt(x);
            int iy = Mathf.FloorToInt(y);
            int iz = Mathf.FloorToInt(z);
            float fx = Smooth(x - ix);
            float fy = Smooth(y - iy);
            float fz = Smooth(z - iz);
            float Lerp3(int ox, int oy)
            {
                return Mathf.Lerp(Lattice(ix + ox, iy + oy, iz), Lattice(ix + ox, iy + oy, iz + 1), fz);
            }

            float a = Mathf.Lerp(Lerp3(0, 0), Lerp3(1, 0), fx);
            float b = Mathf.Lerp(Lerp3(0, 1), Lerp3(1, 1), fx);
            return Mathf.Lerp(a, b, fy);
        }

        private static float Smooth(float t)
        {
            return t * t * (3f - (2f * t));
        }

        private static float Lattice(int x, int y, int z)
        {
            unchecked
            {
                uint h = ((uint)x * 73856093u) ^ ((uint)y * 19349663u) ^ ((uint)z * 83492791u);
                h ^= h >> 13;
                h *= 1274126177u;
                h ^= h >> 16;
                return (h & 1023u) / 1023f;
            }
        }

        // 드러난 면의 네 모서리 색. 면 앞 빈칸 둘레의 이웃 블록이 막을수록 어둡다(마인크래프트식 모서리 그늘).
        // 꼭짓점 순서는 AddFace 와 같다. 알파는 발광 번짐 자리(0 = 없음, SpreadGlow 가 채운다).
        private static void AddFaceShade(List<Color> colors, Int3 local, Int3 direction, int hash, Color patch, Func<Int3, bool> solidAt)
        {
            Int3 side = direction.Y != 0 ? new Int3(1, 0, 0) : new Int3(0, 1, 0);
            var other = new Int3(
                (direction.Y * side.Z) - (direction.Z * side.Y),
                (direction.Z * side.X) - (direction.X * side.Z),
                (direction.X * side.Y) - (direction.Y * side.X));
            Int3 air = local + direction;
            float tint = 1f - (BlockJitter * 0.5f) + (BlockJitter * ((hash & 255) / 255f));
            for (int corner = 0; corner < 4; corner++)
            {
                int s = corner == 0 || corner == 3 ? -1 : 1;
                int o = corner < 2 ? -1 : 1;
                var alongSide = new Int3(side.X * s, side.Y * s, side.Z * s);
                var alongOther = new Int3(other.X * o, other.Y * o, other.Z * o);
                bool a = solidAt(air + alongSide);
                bool b = solidAt(air + alongOther);
                bool c = solidAt(air + alongSide + alongOther);
                int blocked = a && b ? 3 : (a ? 1 : 0) + (b ? 1 : 0) + (c ? 1 : 0);
                float shade = CornerShade[blocked] * tint;
                colors.Add(new Color(shade * patch.r, shade * patch.g, shade * patch.b, 0f));
            }
        }

        private static void AddVertex(List<Vector3> vertices, List<Vector3> normals, Vector3 cellPoint, Vector3 normal, int size)
        {
            vertices.Add((cellPoint / size) - (Vector3.one * 0.5f));
            normals.Add(normal);
        }
    }
}
