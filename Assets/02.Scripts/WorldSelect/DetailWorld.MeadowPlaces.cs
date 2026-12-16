using System;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 초원 바닥과 작은 식생을 장소(빈터·나무 그늘·턱 아래)로 나눠 그린다. 장소는 <see cref="MeadowPlaces"/> 가 나무와 보이는 지면 높이로 정하고,
    /// 여기서는 블록 꼭짓점 비중을 셰이더에 넘기고 식생을 세운다. 충돌·보행·높이는 바꾸지 않는다.
    /// PROVISIONAL(확정 아님): 크기·여백은 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        private const int PlaceSide = ChunkSize + 1;

        // 원본 1칸 = Refine 블록. 턱은 이 간격으로만 읽어 지면 조회 수를 줄인다.
        private const int PlaceLattice = Refine;

        // 시작 자리 둘레와 수레길 옆에 식생을 비우는 거리(블록).
        private const int PlaceClearRadius = 5;
        private const int PathMargin = 4;

        // 발밑이 둘레에서 가장 낮은 땅보다 이만큼(블록) 넘게 높으면 턱 벽면으로 보고 심지 않는다.
        private const float WallTolerance = 0.3f;

        private readonly Vector3[] _placeCorners = new Vector3[PlaceSide * PlaceSide];
        private bool _placeCornersReady;
        private int _placeCornersFirstU = -1;
        private int _placeCornersFirstV = -1;
        private int _placeCornerRows; // 채운 행 수(0~PlaceSide)
        private int _placeCornerColumns; // 현재 행에서 채운 칸 수
        private float[] _latticeElevation;
        private float[] _latticeLedge;
        private Func<int, int, float> _elevationReader;

        /// <summary>이 열이 장소 규칙을 쓰는 초원 군계인가. 숲·다른 군계는 기존 규칙을 쓴다.</summary>
        private bool UsePlaces(int u, int v, Int3 source)
        {
            return _lookProfile != null && _lookProfile.MeadowPlaces && _lookProfile.Graytail
                && SlotBiomeAt(source) == BiomeKind.Grass && UseMeadow(u, v, source);
        }

        /// <summary>
        /// 초원·숲이 아닌 군계 열이 장소 바닥(큰 오브젝트 군락 아래 그늘 바닥·빈터 밝힘)만 쓰는가(배경 품질 2026-12-14).
        /// 식생·턱 띠는 초원 규칙 그대로 두고 바닥색만 군계 색(<see cref="SetPlaceColors"/>)으로 섞는다.
        /// </summary>
        private bool UsePlaceGround(int u, int v, Int3 source)
        {
            if (_lookProfile == null || !_lookProfile.MeadowPlaces || !_lookProfile.Graytail)
            {
                return false;
            }

            BiomeKind biome = SlotBiomeAt(source);
            return biome != BiomeKind.Grass && biome != BiomeKind.Forest
                && _lookProfile.ContainsOnFace(_surface.FaceNormal, u, v) && IsLookBiome(source);
        }

        // 장소 바닥만: 턱 아래 비중(초록 풀 처리)은 초원 전용이라 0 으로 둔다. 눈·얼음은 빈터의 따뜻한 밝힘도 뺀다.
        private void SetPlaceGroundCorners(MeshBuilder builder, int u, int v, Int3 source)
        {
            EnsureCorners(u, v);
            BiomeKind biome = SlotBiomeAt(source);
            float open = biome == BiomeKind.Snow || biome == BiomeKind.Ice ? 0f : 1f;
            int index = CornerIndex(u, v);
            builder.SetPlaces(
                GroundOnly(_placeCorners[index], open),
                GroundOnly(_placeCorners[index + PlaceSide], open),
                GroundOnly(_placeCorners[index + 1], open),
                GroundOnly(_placeCorners[index + PlaceSide + 1], open));
        }

        private static Vector3 GroundOnly(Vector3 place, float open) => new(place.x, 0f, place.z * open);

        // 군락 그늘 바닥색(흙 대신)과 그 위 작은 점 두 색. PROVISIONAL(확정 아님): 색은 시안이다.
        private static void SetPlaceColors(Material[] set, BiomeKind biome)
        {
            (Color soil, Color a, Color b) = biome switch
            {
                BiomeKind.Desert => (new Color(0.66f, 0.50f, 0.34f), new Color(0.82f, 0.70f, 0.52f), new Color(0.46f, 0.36f, 0.28f)),
                BiomeKind.Snow => (new Color(0.72f, 0.78f, 0.90f), new Color(0.48f, 0.38f, 0.30f), new Color(0.90f, 0.94f, 1.00f)),
                BiomeKind.Ice => (new Color(0.60f, 0.74f, 0.88f), new Color(0.88f, 0.94f, 1.00f), new Color(0.46f, 0.60f, 0.78f)),
                BiomeKind.Volcano => (new Color(0.22f, 0.20f, 0.22f), new Color(0.96f, 0.46f, 0.16f), new Color(0.36f, 0.33f, 0.34f)),
                BiomeKind.Lake => (new Color(0.38f, 0.34f, 0.26f), new Color(0.62f, 0.60f, 0.52f), new Color(0.30f, 0.42f, 0.30f)),
                BiomeKind.Crystal => (new Color(0.46f, 0.42f, 0.58f), new Color(0.84f, 0.70f, 1.00f), new Color(0.62f, 0.86f, 0.92f)),
                BiomeKind.Mushroom => (new Color(0.34f, 0.26f, 0.36f), new Color(0.70f, 0.96f, 0.84f), new Color(0.84f, 0.62f, 0.88f)),
                _ => (new Color(0.49f, 0.40f, 0.29f), new Color(0.56f, 0.42f, 0.24f), new Color(0.36f, 0.28f, 0.20f)),
            };

            foreach (Material material in set)
            {
                if (material == null || !material.HasProperty(PlaceSoilId))
                {
                    continue;
                }

                material.SetColor(PlaceSoilId, soil);
                material.SetColor(PlaceLeafAId, a);
                material.SetColor(PlaceLeafBId, b);
            }
        }

        private static readonly int PlaceSoilId = Shader.PropertyToID("_PlaceSoil");
        private static readonly int PlaceLeafAId = Shader.PropertyToID("_PlaceLeafA");
        private static readonly int PlaceLeafBId = Shader.PropertyToID("_PlaceLeafB");

        // 새 구획을 만들기 전에 부른다. 꼭짓점 비중은 초원 열을 처음 만났을 때 한 번만 계산한다.
        private void BeginPlaces()
        {
            _placeCornersReady = false;
            _placeCornerRows = 0;
            _placeCornerColumns = 0;
        }

        // 다음 윗면 한 장에 네 꼭짓점의 장소 비중을 싣는다.
        private void SetPlaceCorners(MeshBuilder builder, int u, int v)
        {
            EnsureCorners(u, v);
            int index = CornerIndex(u, v);
            builder.SetPlaces(
                _placeCorners[index],
                _placeCorners[index + PlaceSide],
                _placeCorners[index + 1],
                _placeCorners[index + PlaceSide + 1]);
            if (UseLedges)
            {
                builder.SetLedges(
                    _ledgeCorners[index],
                    _ledgeCorners[index + PlaceSide],
                    _ledgeCorners[index + 1],
                    _ledgeCorners[index + PlaceSide + 1]);
            }
        }

        private static int CornerIndex(int u, int v)
        {
            return (u % ChunkSize * PlaceSide) + (v % ChunkSize);
        }

        private void EnsureCorners(int u, int v)
        {
            AdvanceCorners(u / ChunkSize * ChunkSize, v / ChunkSize * ChunkSize, long.MaxValue);
        }

        // 구획 (firstU, firstV) 의 꼭짓점 비중을 행 단위로 채운다. 한 번에 채우면 에디터에서 10~20ms 걸려(열 하나가 떠안아 끊김)
        // 구획 만들기 작업이 deadlineTicks 를 넘기면 멈췄다 이어 가게 한다. 다 채웠으면 true.
        // 구획을 나눠 만드는 중에 충돌 구획 빌드가 끼어들 수 있어, 어느 구획의 값인지 확인하고 다르면 처음부터 다시 채운다.
        private bool AdvanceCorners(int firstU, int firstV, long deadlineTicks)
        {
            if (_placeCornersFirstU != firstU || _placeCornersFirstV != firstV)
            {
                _placeCornersFirstU = firstU;
                _placeCornersFirstV = firstV;
                _placeCornerRows = 0;
                _placeCornerColumns = 0;
                _placeCornersReady = false;
            }

            while (_placeCornerRows < PlaceSide)
            {
                int du = _placeCornerRows;
                while (_placeCornerColumns < PlaceSide)
                {
                    int dv = _placeCornerColumns;
                    MeadowBlend blend = PlaceBlendAt(firstU + du, firstV + dv);
                    _placeCorners[(du * PlaceSide) + dv] = new Vector3(blend.Shade, blend.Foot, blend.Open);
                    _ledgeCorners[(du * PlaceSide) + dv] = UseLedges ? LedgeCornerAt(firstU + du, firstV + dv) : Vector3.zero;
                    _placeCornerColumns++;
                    // 첫 행은 격자 높이를 처음 읽느라 칸마다 비싸서(행 하나가 10ms 넘음) 칸 단위로도 멈춘다.
                    if (System.Diagnostics.Stopwatch.GetTimestamp() >= deadlineTicks
                        && (_placeCornerRows < PlaceSide - 1 || _placeCornerColumns < PlaceSide))
                    {
                        return false;
                    }
                }

                _placeCornerColumns = 0;
                _placeCornerRows++;
            }

            _placeCornersReady = true;
            return true;
        }

        // 블록 꼭짓점 (u, v) 의 장소 비중. 홀수 좌표는 이웃 격자점의 비중을 평균해 바닥색이 한 블록 단위로 끊기지 않게 한다.
        private MeadowBlend PlaceBlendAt(int u, int v)
        {
            float trunk = TrunkDistance(u, v);
            int u0 = u / PlaceLattice * PlaceLattice;
            int v0 = v / PlaceLattice * PlaceLattice;
            int u1 = u == u0 ? u0 : u0 + PlaceLattice;
            int v1 = v == v0 ? v0 : v0 + PlaceLattice;
            MeadowBlend a = MeadowPlaces.Blend(trunk, LedgeAt(u0, v0));
            if (u0 == u1 && v0 == v1)
            {
                return a;
            }

            MeadowBlend b = MeadowPlaces.Blend(trunk, LedgeAt(u1, v0));
            MeadowBlend c = MeadowPlaces.Blend(trunk, LedgeAt(u0, v1));
            MeadowBlend d = MeadowPlaces.Blend(trunk, LedgeAt(u1, v1));
            return new MeadowBlend(
                a.Shade,
                (a.Foot + b.Foot + c.Foot + d.Foot) * 0.25f,
                (a.Open + b.Open + c.Open + d.Open) * 0.25f);
        }

        private float LedgeAt(int u, int v)
        {
            EnsureLattice();
            int index = LatticeIndex(u, v);
            if (float.IsNaN(_latticeLedge[index]))
            {
                _latticeLedge[index] = MeadowPlaces.LedgeDistance(_elevationReader, u, v);
            }

            return _latticeLedge[index];
        }

        private float LatticeElevation(int u, int v)
        {
            int index = LatticeIndex(u, v);
            if (float.IsNaN(_latticeElevation[index]))
            {
                int side = LatticeWidth;
                _latticeElevation[index] = _surface.GroundElevationAt(index / side * PlaceLattice, index % side * PlaceLattice);
            }

            return _latticeElevation[index];
        }

        private int LatticeWidth => (_surface.Width / PlaceLattice) + 1;

        private int LatticeIndex(int u, int v)
        {
            int side = LatticeWidth;
            return (Mathf.Clamp(u / PlaceLattice, 0, side - 1) * side) + Mathf.Clamp(v / PlaceLattice, 0, side - 1);
        }

        // 지면은 배치가 정해진 뒤 바뀌지 않으므로 한 번 읽은 높이를 계속 쓴다.
        private void EnsureLattice()
        {
            if (_latticeLedge != null)
            {
                return;
            }

            int count = LatticeWidth * LatticeWidth;
            _latticeLedge = new float[count];
            _latticeElevation = new float[count];
            _latticeRelief = new float[count];
            _latticeSegment = new float[count];
            Array.Fill(_latticeRelief, float.NaN);
            Array.Fill(_latticeSegment, float.NaN);
            Array.Fill(_latticeLedge, float.NaN);
            Array.Fill(_latticeElevation, float.NaN);
            _elevationReader = LatticeElevation;
        }

        // 가장 가까운 나무 줄기 중심까지의 거리(블록).
        private float TrunkDistance(float u, float v)
        {
            int gridU = Mathf.FloorToInt(u / TreeGrid);
            int gridV = Mathf.FloorToInt(v / TreeGrid);
            float best = MeadowPlaces.Far * MeadowPlaces.Far;
            for (int du = -2; du <= 2; du++)
            {
                for (int dv = -2; dv <= 2; dv++)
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

                    float x = u - (tree.Value.Position.x + TreeScale);
                    float z = v - (tree.Value.Position.y + TreeScale);
                    best = Mathf.Min(best, (x * x) + (z * z));
                }
            }

            return Mathf.Sqrt(best);
        }

        // 장소 규칙을 쓰는 초원에서 남기는 기존 장식. 풀·꽃·작은 돌은 AddPlaceCover 가 대신하고, 버섯은 나무 그늘에만 남긴다.
        // 바위는 충돌이 있으므로 장소와 무관하게 남긴다.
        private bool KeepsDecoration(int u, int v, Decoration kind)
        {
            switch (kind)
            {
                case Decoration.Boulder:
                case Decoration.Bush:
                case Decoration.Log:
                    return true;
                case Decoration.Mushroom:
                    return PlaceBlendAt(u, v).Place == MeadowPlace.TreeShade;
                default:
                    return false;
            }
        }

        // 원본 칸마다 한 번, 장소에 맞는 작은 식생을 세운다.
        private void AddPlaceCover(MeshBuilder builder, int u, int v, Int3 source)
        {
            if (u % Refine != 0 || v % Refine != 0 || _surface.IsInEdgeBand(u + 0.5f, v + 0.5f) || IsTrunk(u, v))
            {
                return;
            }

            int height = _surface.HeightAt(u, v);
            if (height <= 0 || height > _surface.RockHeight || HeightShown(u, v) != height)
            {
                return;
            }

            int clearU = u - _lookProfile.ClearU;
            int clearV = v - _lookProfile.ClearV;
            if ((clearU * clearU) + (clearV * clearV) < PlaceClearRadius * PlaceClearRadius)
            {
                return;
            }

            if (UseLedges && !_surface.IsWaterAt(u, v) && MouthColorAt(u, v) == null && _surface.ZoneAt(u, v) != SurfaceZone.CartPath)
            {
                AddLedgeDetail(builder, u, v, height, source);
            }

            // 뿌리 위에 풀을 세우면 뿌리가 묻힌다.
            if (UseShapedLandmarks && TrunkDistance(u + 1f, v + 1f) < RootReach + 1.5f)
            {
                return;
            }

            MeadowCover cover = _scatter.MeadowCoverAt(source, PlaceBlendAt(u, v));
            if (cover == MeadowCover.None || NearCartPath(u, v) || _surface.IsWaterAt(u, v) || MouthColorAt(u, v) != null)
            {
                return;
            }

            int hash = Hash(source, 6);
            float du = 0.4f + ((hash % 100) * 0.012f);
            float dv = 0.4f + (((hash >> 7) % 100) * 0.012f);
            float size = 0.88f + (((hash >> 14) % 5) * 0.05f);
            if (OnLedgeWall(u, v, du, dv))
            {
                return;
            }

            switch (cover)
            {
                case MeadowCover.ShortGrass:
                    AddBillboard(Pick(MeadowBillboardSprites.ShortTufts, hash), u, v, height, du, 0f, dv, size);
                    break;
                case MeadowCover.SparseTuft:
                    AddBillboard(Pick(MeadowBillboardSprites.Tufts, hash), u, v, height, du, 0f, dv, size * 0.85f);
                    break;
                case MeadowCover.TallGrass:
                    AddBillboard(Pick(MeadowBillboardSprites.TallTufts, hash), u, v, height, du, 0f, dv, size);
                    // 같은 칸 반대편에 한 포기를 더 세워 무리로 보이게 한다.
                    float pairU = 2f - du;
                    float pairV = 2f - dv + 0.3f;
                    if (!OnLedgeWall(u, v, pairU, pairV))
                    {
                        AddBillboard(Pick(MeadowBillboardSprites.TallTufts, hash >> 3), u, v, height, pairU, 0f, pairV, size * 0.85f);
                    }

                    break;
                case MeadowCover.Flower:
                    AddBillboard(Pick(MeadowBillboardSprites.Flowers, hash), u, v, height, du, 0f, dv, size * 0.8f);
                    break;
                case MeadowCover.Pebbles:
                    AddPebbles(builder, u, v, height, hash);
                    break;
            }
        }

        // 낮은 턱은 두세 블록에 걸쳐 오르므로, 심을 자리가 그 계단 위면 풀이 턱 모양을 가린다.
        private bool OnLedgeWall(int u, int v, float du, float dv)
        {
            EnsureLattice();
            float lowest = LatticeElevation(u, v);
            for (int side = -PlaceLattice; side <= PlaceLattice; side += PlaceLattice)
            {
                for (int along = -PlaceLattice; along <= PlaceLattice; along += PlaceLattice)
                {
                    lowest = Mathf.Min(lowest, LatticeElevation(u + side, v + along));
                }
            }

            return _surface.GroundElevationAt(u + du, v + dv) - lowest > WallTolerance;
        }

        private bool NearCartPath(int u, int v)
        {
            return _surface.ZoneAt(u, v) == SurfaceZone.CartPath
                || _surface.ZoneAt(u + PathMargin, v) == SurfaceZone.CartPath
                || _surface.ZoneAt(u - PathMargin, v) == SurfaceZone.CartPath
                || _surface.ZoneAt(u, v + PathMargin) == SurfaceZone.CartPath
                || _surface.ZoneAt(u, v - PathMargin) == SurfaceZone.CartPath;
        }

        private static Sprite Pick(Sprite[] sprites, int hash)
        {
            return sprites[(hash >> 18) % sprites.Length];
        }

        // 턱에서 굴러 내린 작은 돌 셋. 줍는 돌(밝은 베이지, 외곽선)과 헷갈리지 않게 어두운 바위색으로 낮게 둔다.
        private void AddPebbles(MeshBuilder builder, int u, int v, int height, int hash)
        {
            float m = ((hash >> 4) & 1) == 0 ? 1f : -1f;
            AddPebble(builder, u, v, height, 1f, 1f, new Vector3(0.95f, 0.6f, 0.8f));
            AddPebble(builder, u, v, height, 1f + (0.85f * m), 1.35f, new Vector3(0.55f, 0.4f, 0.55f));
            AddPebble(builder, u, v, height, 1f - (0.5f * m), 0.25f, new Vector3(0.45f, 0.32f, 0.4f));
        }

        private void AddPebble(MeshBuilder builder, int u, int v, int height, float du, float dv, Vector3 size)
        {
            if (!OnLedgeWall(u, v, du, dv))
            {
                MeadowBox(builder, u, v, height, du, size.y * 0.5f, dv, size, CompRock + 2);
            }
        }
    }
}
