using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 초원의 낮은 턱이 균일한 평행선으로 보이지 않게 잔디·흙·돌 구간을 입힌다. 턱 하나는 작은 계단 세 줄로 그려지므로
    /// 벽과 디딤면이 같은 구간 값을 함께 읽어야 한 덩어리로 보인다. 지형 높이·충돌·점프는 바꾸지 않는다.
    /// PROVISIONAL(확정 아님): 확률·크기는 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        // 셰이더가 벽을 알아보는 값: x = LedgeWallMark + 윗면에서 몇 번째 칸. 윗면은 x 가 0~1(계단 비중)이다.
        private const float LedgeWallMark = 2f;

        // 둘레 높이 차를 재는 거리(격자 칸). 낮은 턱 하나와 여러 단이 이어진 비탈을 구별한다.
        private const int ReliefReach = 3;

        private const int LedgeStonePercent = 62;
        private const int LedgeTuftPercent = 34;

        // 변화를 줄인 높은 비탈에는 튀어나온 돌·풀을 더하지 않는다.
        private const float LedgeDetailVariety = 0.8f;

        // 격자점마다 한 번만 재는 둘레 높이 차와 구간 값(NaN = 아직 안 잼). 구획을 만들 때 같은 이웃을 거듭 읽지 않게 한다.
        private float[] _latticeRelief;
        private float[] _latticeSegment;

        private readonly Vector3[] _ledgeCorners = new Vector3[PlaceSide * PlaceSide];

        private bool UseLedges => _comparisonOverride != null && _comparisonOverride.MeadowLedges;

        // 블록 꼭짓점의 (계단 비중, 구간 값, 변화 세기).
        private Vector3 LedgeCornerAt(int u, int v)
        {
            int u0 = u / PlaceLattice * PlaceLattice;
            int v0 = v / PlaceLattice * PlaceLattice;
            int u1 = u == u0 ? u0 : u0 + PlaceLattice;
            int v1 = v == v0 ? v0 : v0 + PlaceLattice;
            EnsureLattice();
            float relief = Mathf.Max(Mathf.Max(ReliefAround(u0, v0), ReliefAround(u1, v0)), Mathf.Max(ReliefAround(u0, v1), ReliefAround(u1, v1)));
            if (relief <= 0.01f)
            {
                return Vector3.zero;
            }

            float elevation = (LatticeElevation(u0, v0) + LatticeElevation(u1, v0) + LatticeElevation(u0, v1) + LatticeElevation(u1, v1)) * 0.25f;
            ElevationRange(u0 - PlaceLattice, u1 + PlaceLattice, v0 - PlaceLattice, v1 + PlaceLattice, out float low, out float high);
            float segment = (LedgeSegment(u0, v0) + LedgeSegment(u1, v0) + LedgeSegment(u0, v1) + LedgeSegment(u1, v1)) * 0.25f;
            return new Vector3(MeadowLedges.TreadWeight(elevation, low, high), segment, MeadowLedges.Variety(relief));
        }

        private float ReliefAround(int u, int v)
        {
            int index = LatticeIndex(u, v);
            if (float.IsNaN(_latticeRelief[index]))
            {
                const int Reach = ReliefReach * PlaceLattice;
                ElevationRange(u - Reach, u + Reach, v - Reach, v + Reach, out float low, out float high);
                _latticeRelief[index] = high - low;
            }

            return _latticeRelief[index];
        }

        private void ElevationRange(int minU, int maxU, int minV, int maxV, out float low, out float high)
        {
            low = float.MaxValue;
            high = float.MinValue;
            for (int u = minU; u <= maxU; u += PlaceLattice)
            {
                for (int v = minV; v <= maxV; v += PlaceLattice)
                {
                    float elevation = LatticeElevation(u, v);
                    low = Mathf.Min(low, elevation);
                    high = Mathf.Max(high, elevation);
                }
            }
        }

        private float LedgeSegment(int u, int v)
        {
            int index = LatticeIndex(u, v);
            if (float.IsNaN(_latticeSegment[index]))
            {
                _latticeSegment[index] = _scatter.MeadowLedgeSegmentAt(_surface.SourceColumn(u, v));
            }

            return _latticeSegment[index];
        }

        // 다음 옆면 한 장에 턱 구간을 싣는다. depth 는 윗면에서 몇 번째 칸인가(0 = 맨 위).
        private void SetLedgeWall(MeshBuilder builder, int u, int v, Vector3Int side, int depth)
        {
            EnsureCorners(u, v);
            int index = CornerIndex(u, v);
            int first = index + (side.x > 0 ? PlaceSide : side.z > 0 ? 1 : 0);
            int second = first + (side.x != 0 ? 1 : PlaceSide);
            Vector3 corner = (_ledgeCorners[first] + _ledgeCorners[second]) * 0.5f;
            var wall = new Vector3(LedgeWallMark + depth, corner.y, corner.z);
            builder.SetLedges(wall, wall, wall, wall);
        }

        // 턱 계단 위에 돌을 반쯤 묻고 잔디 포기를 걸쳐 곧은 모서리 선을 끊는다. 높이 약 0.2 월드라 디딤면을 가리지 않고 충돌도 없다.
        private void AddLedgeDetail(MeshBuilder builder, int u, int v, int height, Int3 source)
        {
            Vector3 ledge = LedgeCornerAt(u + 1, v + 1);
            if (ledge.x < 0.6f || ledge.z < LedgeDetailVariety)
            {
                return;
            }

            int hash = Hash(source, 8);
            int roll = hash % 100;
            switch (MeadowLedges.KindOf(ledge.y))
            {
                case LedgeKind.Stone when roll < LedgeStonePercent:
                    float m = ((hash >> 7) & 1) == 0 ? 1f : -1f;
                    float wide = 0.8f + (((hash >> 8) % 4) * 0.12f);
                    MeadowBox(builder, u, v, height, 1f, 0.12f, 1f, new Vector3(wide, 0.6f, 0.85f), CompRock + 2);
                    MeadowBox(builder, u, v, height, 1f - (0.3f * m), 0.08f, 1f + (1.0f * m), new Vector3(0.5f, 0.42f, 0.5f), CompRock + 2);
                    break;
                case LedgeKind.Grass when roll < LedgeTuftPercent:
                    AddBillboard(Pick(MeadowBillboardSprites.ShortTufts, hash), u, v, height, 1f, 0f, 1f, 1.05f);
                    break;
            }
        }
    }
}
