namespace CUBE.World
{
    /// <summary>초원 장소별 작은 식생 배치. 원본 칸 좌표의 해시만 읽어 슬롯을 돌려도 함께 움직인다. PROVISIONAL(확정 아님): 모든 밀도는 시험값이다.</summary>
    public sealed partial class DetailScatter
    {
        private const int SaltMeadowCover = 121;
        private const int SaltMeadowKind = 122;
        private const int SaltMeadowPatch = 123;
        private const int SaltMeadowLedge = 124;

        // 턱 구간(잔디·흙·돌)이 바뀌는 주기(원본 칸).
        private const int LedgeSegmentPeriod = 3;

        // 풀이 무리 짓는 크기(원본 칸, 1칸 = 월드 1).
        private const int ClearingPatchPeriod = 5;
        private const int FootPatchPeriod = 3;

        // 무리 안쪽으로 보는 노이즈 문턱(0~999). 빈터는 드문 무리, 턱 아래는 절반쯤이 무리다.
        private const int ClearingPatchThreshold = 600;
        private const int FootPatchThreshold = 440;

        // 한 칸에 식생이 설 확률(1/1000).
        private const int ClearingRimPermille = 260;
        private const int ClearingCentrePermille = 90;
        private const int ShadePermille = 35;
        private const int FootClumpPermille = 680;
        private const int FootGapPermille = 15;

        // 무리 안 종류 비율(%).
        private const int ClearingFlowerPercent = 14;
        private const int FootPebblePercent = 24;
        private const int FootFlowerPercent = 5;

        /// <summary>원본 칸 하나에 놓는 작은 식생. 수레길·물·굴 입구처럼 비워야 하는 곳은 부르는 쪽이 거른다.</summary>
        public MeadowCover MeadowCoverAt(Int3 source, MeadowBlend blend)
        {
            int roll = Hash(source.X, source.Y, source.Z, SaltMeadowCover) % 1000;
            int kind = Hash(source.X, source.Y, source.Z, SaltMeadowKind) % 100;
            switch (blend.Place)
            {
                case MeadowPlace.TreeShade:
                    return roll < ShadePermille ? MeadowCover.SparseTuft : MeadowCover.None;

                case MeadowPlace.LedgeFoot:
                    bool inClump = SmoothNoise1000(source, FootPatchPeriod, SaltMeadowPatch) >= FootPatchThreshold;
                    if (roll >= (inClump ? FootClumpPermille : FootGapPermille))
                    {
                        return MeadowCover.None;
                    }

                    return kind < FootPebblePercent ? MeadowCover.Pebbles
                        : kind < FootPebblePercent + FootFlowerPercent ? MeadowCover.Flower
                        : MeadowCover.TallGrass;

                default:
                    if (SmoothNoise1000(source, ClearingPatchPeriod, SaltMeadowPatch) < ClearingPatchThreshold)
                    {
                        return MeadowCover.None;
                    }

                    int chance = ClearingRimPermille - (int)((ClearingRimPermille - ClearingCentrePermille) * blend.Open);
                    return roll >= chance ? MeadowCover.None
                        : kind < ClearingFlowerPercent ? MeadowCover.Flower
                        : MeadowCover.ShortGrass;
            }
        }

        /// <summary>턱 구간 값(0~1). 이어진 칸끼리 천천히 바뀌며 <see cref="MeadowLedges.KindOf"/> 로 잔디·흙·돌을 정한다.</summary>
        public float MeadowLedgeSegmentAt(Int3 source)
        {
            return SmoothNoise1000(source, LedgeSegmentPeriod, SaltMeadowLedge) / 999f;
        }
    }
}
