namespace CUBE.WorldSelect
{
    public sealed partial class DetailWorld
    {
        // 수면 윗면 정점 표식: 셰이더(VoxelDioramaGraytail)가 Info.x 의 소수부로 물인지·깊은지·물가(거품)인지 읽는다.
        // 윗면 Info.x 는 100 + 높은 이웃 비트(정수)라, 0.5 미만 소수부는 round 로 지워져 기존 해석에 영향이 없다.
        // PROVISIONAL(확정 아님): 값은 셰이더와 맞춘 약속이다(0.15 얕음, 0.25 깊음, 0.35 얕은 물가, 0.45 깊은 물가).
        private float WaterInfoFraction(int u, int v, int waterDepth)
        {
            bool deep = waterDepth > 2;
            bool shoreline = IsWaterEdgeNeighbor(u + 1, v) || IsWaterEdgeNeighbor(u - 1, v)
                || IsWaterEdgeNeighbor(u, v + 1) || IsWaterEdgeNeighbor(u, v - 1);
            return (deep ? 0.25f : 0.15f) + (shoreline ? 0.2f : 0f);
        }

        // 거품이 이는 이웃: 마른 땅·물가 모래(수심 0) 또는 징검돌. 징검돌은 물 한가운데 있어도 둘레에 물살이 인다.
        private bool IsWaterEdgeNeighbor(int u, int v)
        {
            return _surface.WaterDepthAt(u, v) == 0 || _surface.Terrain.IsCausewayStoneAt(_surface.SourceColumn(u, v));
        }
    }
}
