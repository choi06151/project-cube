namespace CUBE.World
{
    /// <summary>
    /// 군계 전용 풀·소품 무리 배치(순수 계산). 어느 자리에 무슨 무리가 서는지만 정하고 모양은 뷰가 만든다.
    /// 원본 칸 좌표의 해시만 읽어 슬롯을 돌려도 함께 움직인다. PROVISIONAL(확정 아님): 모든 값은 시험값이다.
    /// </summary>
    public sealed partial class DetailScatter
    {
        private const int SaltClump = 131;
        private const int SaltClumpKind = 132;
        private const int SaltClumpPatch = 133;

        // 무리 패치의 크기(원본 칸)와 문턱(0~999). 패치 안은 무리가 잘 서고 밖은 드물다.
        private const int ClumpPatchPeriod = 14;
        private const int ClumpPatchThreshold = 580;
        private const int ClumpInPatchPermille = 600;
        private const int ClumpOutPatchPermille = 40;

        /// <summary>
        /// 무리 자리 후보(원본 칸) 하나에 서는 그 군계 전용 무리. 초원·숲과 소품이 서지 않는 구역에서는 <see cref="BiomeClump.None"/> 이다.
        /// </summary>
        public BiomeClump ClumpAt(Int3 source, BiomeKind biome, SurfaceZone zone)
        {
            BiomeClump[] kinds = BiomeClumps.KindsOf(biome);
            if (kinds.Length == 0 || !PropZoneOpen(biome, zone))
            {
                return BiomeClump.None;
            }

            bool inPatch = SmoothNoise1000(source, ClumpPatchPeriod, SaltClumpPatch) >= ClumpPatchThreshold;
            int chance = inPatch ? ClumpInPatchPermille : ClumpOutPatchPermille;
            if (Hash(source.X, source.Y, source.Z, SaltClump) % 1000 >= chance)
            {
                return BiomeClump.None;
            }

            BiomeClump clump = kinds[Hash(source.X, source.Y, source.Z, SaltClumpKind) % kinds.Length];
            return ClumpAllowedOn(clump, zone) ? clump : BiomeClump.None;
        }

        // 구역이 열려 있어도 무리마다 설 수 있는 곳이 따로 있다(빙판 서리 둘레와 사암 위는 제한).
        private static bool ClumpAllowedOn(BiomeClump clump, SurfaceZone zone)
        {
            switch (zone)
            {
                case SurfaceZone.FrostRim:
                    return false;
                case SurfaceZone.Sandstone:
                    return clump == BiomeClump.DesertBonePile;
                case SurfaceZone.ShallowWater:
                    return false;
                default:
                    return true;
            }
        }
    }
}
