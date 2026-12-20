using System;

namespace CUBE.World
{
    public sealed partial class TerrainField
    {
        // PROVISIONAL(확정 아님): 자리 폭(칸). 마른 땅에서 이만큼 안의 얕은 물이 물가, 물에서 이만큼 안의 땅이 모래 기슭·둑이다.
        private const int WaterlineReach = 5;
        private const int BeachReach = 3;
        private const int BankReach = 12;
        private const int DeepEdgeDepth = 5;

        // 징검길은 좁아서 바로 옆 물풀도 길을 가린다.
        private const int CausewayClearance = 3;

        // 벽에서 이만큼 안, 이 높이 차 이상이면 턱이다. 한 칸짜리 잔 단은 턱으로 보지 않는다.
        private const int LedgeReach = 3;
        private const int LedgeMinRise = 2;

        // 용암 홈의 세기(0..1)가 이 사이인 곳이 용암 곁이다. 홈은 0.5 부터라서 맞닿은 줄은 비어 위험한 경계가 또렷하다.
        private const double LavaRimMin = 0.04;
        private const double LavaRimMax = 0.40;

        // 연못은 작아서 물가 띠를 좁게 잡아야 가운데에 수련이 뜰 여울이 남는다.
        private const int PondWaterlineReach = 2;

        // 광맥 세기가 이보다 크고 광맥은 아닌 곳이 광맥 발치다.
        private const double VeinRimMin = 0.05;

        // 8방향. 짝수 번째가 축 방향이다.
        private static readonly int[] CoverStepU = { 1, 1, 0, -1, -1, -1, 0, 1 };
        private static readonly int[] CoverStepV = { 0, 1, 1, 1, 0, -1, -1, -1 };

        /// <summary>
        /// 원본 칸의 식생 자리. 이웃도 원본 지형에서 읽으므로 층을 돌려 슬롯이 다른 곳에 가도 식생은 슬롯과 함께 움직인다.
        /// 초원·숲은 연못 둘레만 물가 자리로 나누고 나머지는 <see cref="CoverPlace.Open"/> 이다.
        /// </summary>
        public CoverPlace CoverPlaceAt(Int3 cell)
        {
            if (_biomes == null)
            {
                return CoverPlace.Open;
            }

            Int3 point = Contains(cell) ? ProjectToSurface(cell) : ClampToWorld(cell);
            int face = SurfaceFaceOf(point);
            if (face < 0)
            {
                return CoverPlace.Open;
            }

            switch (_biomes.FaceBiomes[face])
            {
                case BiomeKind.Lake: return LakePlaceAt(point, face);
                case BiomeKind.Ice: return IcePlaceAt(point, face);
                case BiomeKind.Snow:
                case BiomeKind.Desert: return LedgePlaceAt(point, face);
                case BiomeKind.Volcano: return VolcanoPlaceAt(point, face);
                case BiomeKind.Crystal: return CrystalPlaceAt(point, face);
                case BiomeKind.Grass:
                case BiomeKind.Forest: return PondPlaceAt(point, face);
                // 갓 선반은 오르는 발판이라 통째로 턱 위다(발판 아래 바닥의 턱 판정과 섞지 않는다).
                case BiomeKind.Mushroom: return ZoneAt(point) == SurfaceZone.CapShelf ? CoverPlace.LedgeTop : LedgePlaceAt(point, face);
                default: return CoverPlace.Open;
            }
        }

        private CoverPlace LakePlaceAt(Int3 point, int face)
        {
            SurfaceZone zone = ZoneAt(point);
            if (AnyAround(point, face, CausewayClearance, 1, IsCausewayAt))
            {
                return CoverPlace.None;
            }

            if (zone == SurfaceZone.DeepWater)
            {
                return WaterDepthAtSurface(point) <= DeepEdgeDepth ? CoverPlace.DeepEdge : CoverPlace.OpenWater;
            }

            if (zone == SurfaceZone.ShallowWater)
            {
                return AnyAround(point, face, WaterlineReach, 1, near => !IsWaterAt(near)) ? CoverPlace.Waterline : CoverPlace.Shallows;
            }

            if (IsShoreAt(point) || AnyAround(point, face, BeachReach, 1, IsWaterAt))
            {
                return CoverPlace.Beach;
            }

            // 둑은 폭이 넓어 세 칸씩 건너뛰어 찾아도 놓치지 않는다.
            if (AnyAround(point, face, BankReach, 3, IsWaterAt))
            {
                return CoverPlace.Bank;
            }

            return LedgePlaceAt(point, face);
        }

        private CoverPlace PondPlaceAt(Int3 point, int face)
        {
            // 대부분의 칸은 연못에서 멀다. 이웃을 훑기 전에 자기 칸 연못과의 거리로 걸러 낸다.
            PondPlan pond = PondAround(point, face);
            if (pond == null)
            {
                return CoverPlace.Open;
            }

            int axis = face / 2;
            double du = Coordinate(point, (axis + 1) % 3) - pond.U;
            double dv = Coordinate(point, (axis + 2) % 3) - pond.V;
            double reach = (pond.Radius * pond.Stretch * 1.3) + PondShoreCells + BankReach + 2;
            if ((du * du) + (dv * dv) > reach * reach)
            {
                return CoverPlace.Open;
            }

            if (IsWaterAt(point))
            {
                return AnyAround(point, face, PondWaterlineReach, 1, near => !IsWaterAt(near)) ? CoverPlace.Waterline : CoverPlace.Shallows;
            }

            if (IsShoreAt(point) || AnyAround(point, face, BeachReach, 1, IsWaterAt))
            {
                return CoverPlace.Beach;
            }

            return AnyAround(point, face, BankReach, 3, IsWaterAt) ? CoverPlace.Bank : CoverPlace.Open;
        }

        private CoverPlace IcePlaceAt(Int3 point, int face)
        {
            switch (ZoneAt(point))
            {
                case SurfaceZone.ShallowWater:
                case SurfaceZone.DeepWater: return CoverPlace.None;
                case SurfaceZone.FrostRim: return CoverPlace.CrackRim;
                default: return LedgePlaceAt(point, face);
            }
        }

        private CoverPlace VolcanoPlaceAt(Int3 point, int face)
        {
            double lava = LavaGrooveWeight(point, face);
            if (lava > LavaRimMax)
            {
                return CoverPlace.None;
            }

            return lava > LavaRimMin ? CoverPlace.LavaRim : LedgePlaceAt(point, face);
        }

        private CoverPlace CrystalPlaceAt(Int3 point, int face)
        {
            if (ZoneAt(point) == SurfaceZone.CrystalVein)
            {
                return CoverPlace.VeinTop;
            }

            return CrystalVeinWeight(point, face) > VeinRimMin ? CoverPlace.VeinRim : LedgePlaceAt(point, face);
        }

        // 한쪽은 벽이고 반대쪽은 평평해야 턱이다. 계속 오르내리는 비탈은 너른 바닥으로 본다.
        private CoverPlace LedgePlaceAt(Int3 point, int face)
        {
            int here = ElevationAt(point);
            bool top = false;
            for (int i = 0; i < CoverStepU.Length; i++)
            {
                for (int reach = 1; reach <= LedgeReach; reach++)
                {
                    int rise = ElevationAt(CoverNeighbor(point, face, CoverStepU[i] * reach, CoverStepV[i] * reach)) - here;
                    if (Math.Abs(rise) < LedgeMinRise)
                    {
                        continue;
                    }

                    int behind = ElevationAt(CoverNeighbor(point, face, -CoverStepU[i] * LedgeReach, -CoverStepV[i] * LedgeReach)) - here;
                    if (Math.Abs(behind) < LedgeMinRise)
                    {
                        if (rise > 0)
                        {
                            return CoverPlace.LedgeFoot;
                        }

                        top = true;
                    }

                    break;
                }
            }

            return top ? CoverPlace.LedgeTop : CoverPlace.Open;
        }

        private bool AnyAround(Int3 point, int face, int reach, int step, Func<Int3, bool> matches)
        {
            if (matches(point))
            {
                return true;
            }

            for (int distance = step; distance <= reach; distance += step)
            {
                for (int i = 0; i < CoverStepU.Length; i++)
                {
                    if (matches(CoverNeighbor(point, face, CoverStepU[i] * distance, CoverStepV[i] * distance)))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // 면 위에서 옆으로 옮긴 표면 칸. 면 밖으로 나가면 가장자리 칸에 붙인다.
        private Int3 CoverNeighbor(Int3 point, int face, int du, int dv)
        {
            switch (face / 2)
            {
                case 0: return ClampToWorld(new Int3(point.X, point.Y + du, point.Z + dv));
                case 1: return ClampToWorld(new Int3(point.X + du, point.Y, point.Z + dv));
                default: return ClampToWorld(new Int3(point.X + du, point.Y + dv, point.Z));
            }
        }
    }
}
