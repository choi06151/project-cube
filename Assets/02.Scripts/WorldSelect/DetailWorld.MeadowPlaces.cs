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
        private float[] _latticeElevation;
        private float[] _latticeLedge;
        private Func<int, int, float> _elevationReader;

        /// <summary>이 열이 장소 규칙을 쓰는 초원 군계인가. 숲·다른 군계는 기존 규칙을 쓴다.</summary>
        private bool UsePlaces(int u, int v, Int3 source)
        {
            return _comparisonOverride != null && _comparisonOverride.MeadowPlaces && _comparisonOverride.Graytail
                && SlotBiomeAt(source) == BiomeKind.Grass && UseMeadow(u, v, source);
        }

        // 새 구획을 만들기 전에 부른다. 꼭짓점 비중은 초원 열을 처음 만났을 때 한 번만 계산한다.
        private void BeginPlaces()
        {
            _placeCornersReady = false;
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
            int firstU = u / ChunkSize * ChunkSize;
            int firstV = v / ChunkSize * ChunkSize;
            if (!_placeCornersReady)
            {
                for (int du = 0; du < PlaceSide; du++)
                {
                    for (int dv = 0; dv < PlaceSide; dv++)
                    {
                        MeadowBlend blend = PlaceBlendAt(firstU + du, firstV + dv);
                        _placeCorners[(du * PlaceSide) + dv] = new Vector3(blend.Shade, blend.Foot, blend.Open);
                        _ledgeCorners[(du * PlaceSide) + dv] = UseLedges ? LedgeCornerAt(firstU + du, firstV + dv) : Vector3.zero;
                    }
                }

                _placeCornersReady = true;
            }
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

            int clearU = u - _comparisonOverride.ClearU;
            int clearV = v - _comparisonOverride.ClearV;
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
