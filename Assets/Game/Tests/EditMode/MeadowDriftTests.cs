using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 소품 밀도 변주: 빈터 풀밭의 꽃과 풀이 칸마다 섞이지 않고 "꽃밭 / 풀밭" 덩어리로 갈린다.
    /// 구성 비율은 PROVISIONAL(확정 아님)이라 테스트는 덩어리 사이의 격차만 고정한다. 전체 밀도는 MeadowPlacesTests 가 지킨다.
    /// </summary>
    public class MeadowDriftTests
    {
        private static readonly int[] Seeds = { 12345, 16, 64 };

        private const int Block = 12;
        private const int Blocks = 10;

        [Test]
        public void ClearingFlowers_FormDriftsInsteadOfMixingEvenly()
        {
            foreach (int seed in Seeds)
            {
                var scatter = new DetailScatter(seed);
                MeadowBlend rim = new MeadowBlend(0f, 0f, 0f);
                double highest = 0.0;
                double lowest = 1.0;
                for (int bx = 0; bx < Blocks; bx++)
                {
                    for (int bz = 0; bz < Blocks; bz++)
                    {
                        int flowers = 0;
                        int filled = 0;
                        for (int x = 0; x < Block; x++)
                        {
                            for (int z = 0; z < Block; z++)
                            {
                                MeadowCover cover = scatter.MeadowCoverAt(new Int3((bx * Block) + x, 1187, (bz * Block) + z), rim);
                                if (cover == MeadowCover.None)
                                {
                                    continue;
                                }

                                filled++;
                                flowers += cover == MeadowCover.Flower ? 1 : 0;
                            }
                        }

                        if (filled < 8)
                        {
                            continue;
                        }

                        double share = flowers / (double)filled;
                        highest = System.Math.Max(highest, share);
                        lowest = System.Math.Min(lowest, share);
                    }
                }

                Assert.GreaterOrEqual(highest - lowest, 0.45, $"시드 {seed}: 꽃 비율 격차 {lowest:P0}~{highest:P0}");
            }
        }

        [Test]
        public void ClearingCentre_HasDenseFlowerPatchesEvenInCombatSpace()
        {
            foreach (int seed in Seeds)
            {
                var scatter = new DetailScatter(seed);
                MeadowBlend centre = MeadowPlaces.Blend(MeadowPlaces.Far, MeadowPlaces.Far);
                double densest = 0.0;
                for (int bx = 0; bx < Blocks; bx++)
                {
                    for (int bz = 0; bz < Blocks; bz++)
                    {
                        int flowers = 0;
                        for (int x = 0; x < Block; x++)
                        {
                            for (int z = 0; z < Block; z++)
                            {
                                MeadowCover cover = scatter.MeadowCoverAt(new Int3((bx * Block) + x, 1187, (bz * Block) + z), centre);
                                flowers += cover == MeadowCover.Flower ? 1 : 0;
                            }
                        }

                        densest = System.Math.Max(densest, flowers / (double)(Block * Block));
                    }
                }

                Assert.GreaterOrEqual(densest, 0.18, $"시드 {seed}: 가장 빽빽한 꽃밭 {densest:P0}");
            }
        }
    }
}
