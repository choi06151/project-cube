using System;

namespace CUBE.World
{
    /// <summary>
    /// 배치의 군계 혼합도(0 = 여섯 면 모두 완성, 1에 가까울수록 섞임). PRD: 배치 확정 시 최종 배치로 산정하며 회전 횟수는 보지 않는다.
    /// </summary>
    public static class MixingDegree
    {
        /// <summary>
        /// 현재 배치의 혼합도. PROVISIONAL(확정 아님): 큰 면마다 (9 − 가장 많은 군계 칸 수) / 8 을 구해 여섯 면을 평균한다.
        /// 공식은 디렉터 결정 전 시험값이다.
        /// </summary>
        public static float Of(BiomeMap biomes, CubePlacement placement)
        {
            if (biomes == null)
            {
                throw new ArgumentNullException(nameof(biomes));
            }

            if (placement == null)
            {
                throw new ArgumentNullException(nameof(placement));
            }

            int maxMixed = FaceSlots.PerFace - 1;
            float sum = 0f;
            var counts = new int[BiomeMap.BiomeCount];
            for (int face = 0; face < FaceSlots.FaceCount; face++)
            {
                Array.Clear(counts, 0, counts.Length);
                int most = 0;
                foreach (BiomeKind biome in biomes.BiomesOnWorldFace(placement, face))
                {
                    most = Math.Max(most, ++counts[(int)biome]);
                }

                sum += (float)(FaceSlots.PerFace - most) / maxMixed;
            }

            return sum / FaceSlots.FaceCount;
        }
    }
}
