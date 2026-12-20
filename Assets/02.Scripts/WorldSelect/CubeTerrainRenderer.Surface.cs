using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    // 큐브 전체 뷰의 군계별 지면 무늬. 칸마다 곱하는 색조(정점색)라서 도형·메시가 늘지 않는다.
    // 2026-12-15 큐브 화면 "표면 단조로움" 보강. PROVISIONAL(확정 아님): 무늬 크기·세기는 모두 시험값이다.
    public sealed partial class CubeTerrainRenderer
    {
        // 칸의 지면 무늬 색조(곱하는 값, 1 이하). 칸 하나가 한 점이라 도트 느낌으로 읽힌다.
        private static Color SurfaceDetail(BiomeKind biome, Int3 cell, int stride)
        {
            float s = Mathf.Max(1, stride);
            float x = cell.X / s;
            float y = cell.Y / s;
            float z = cell.Z / s;
            switch (biome)
            {
                case BiomeKind.Ice:
                    return IceDetail(x, y, z);
                case BiomeKind.Desert:
                    return DesertDetail(x, y, z);
                case BiomeKind.Grass:
                    return GrassDetail(x, y, z);
                case BiomeKind.Forest:
                    return ForestDetail(x, y, z);
                case BiomeKind.Snow:
                    return SnowDetail(x, y, z);
                case BiomeKind.Volcano:
                    return VolcanoDetail(x, y, z);
                case BiomeKind.Crystal:
                    return CrystalDetail(x, y, z);
                case BiomeKind.Mushroom:
                    return MushroomDetail(x, y, z);
                default:
                    return Color.white;
            }
        }

        // 얼음: 휘어진 가는 균열선(짙은 푸른색)과 서리가 낀 밝은 자리.
        private static Color IceDetail(float x, float y, float z)
        {
            float warp = ValueNoise((x + 40f) / 9f, y / 9f, (z + 40f) / 9f);
            float crack = Mathf.Abs(ValueNoise((x + (warp * 6f)) / 11f, y / 11f, (z + (warp * 6f)) / 11f) - 0.5f);
            float thin = Mathf.Abs(ValueNoise((x + 90f) / 5f, (y + 90f) / 5f, (z + 90f) / 5f) - 0.5f);
            float frost = ValueNoise((x - 70f) / 7f, y / 7f, (z - 70f) / 7f);
            // 눈이 덮인 듯 밝은 자리와 드러난 푸른 얼음의 대비(콘셉트 시트 2026-12-20: 얼음과 눈의 조화).
            float v = frost > 0.62f ? 1f : 0.88f;
            if (crack < 0.022f)
            {
                return new Color(0.66f * v, 0.78f * v, 0.92f * v, 1f);
            }

            if (thin < 0.012f && frost < 0.5f)
            {
                return new Color(0.78f * v, 0.87f * v, 0.96f * v, 1f);
            }

            return new Color(v, v, v, 1f);
        }

        // 사막: 바람이 만든 모래 물결 띠와 큰 사구 얼룩.
        private static Color DesertDetail(float x, float y, float z)
        {
            float warp = ValueNoise(x / 12f, y / 12f, z / 12f) * 3.2f;
            float wave = Mathf.Sin(((x * 0.8f) + (z * 0.55f) + (y * 0.4f) + warp) * 1.35f);
            float ripple = 0.5f + (0.5f * wave);
            float dune = ValueNoise((x + 25f) / 16f, y / 16f, (z + 25f) / 16f);
            float v = 0.91f + (0.09f * ripple);
            float tone = dune > 0.6f ? 0.96f : 1f;
            return new Color(v * tone, v * tone * 0.985f, v * tone * 0.94f, 1f);
        }

        // 초원: 풀 길이에 따른 연·진 초록 얼룩과 메마른 노란 자리.
        private static Color GrassDetail(float x, float y, float z)
        {
            float blade = ValueNoise(x / 2.6f, y / 2.6f, z / 2.6f);
            float patch = ValueNoise((x + 55f) / 10f, y / 10f, (z + 55f) / 10f);
            float v = 0.88f + (0.12f * blade);
            if (patch > 0.72f)
            {
                return new Color(v, v * 0.94f, v * 0.68f, 1f);
            }

            return new Color(v * 0.96f, v, v * 0.95f, 1f);
        }

        // 숲: 이끼 낀 어두운 자리와 낙엽이 깔린 갈색 자리.
        private static Color ForestDetail(float x, float y, float z)
        {
            float moss = ValueNoise(x / 3f, y / 3f, z / 3f);
            float litter = ValueNoise((x - 33f) / 8f, y / 8f, (z - 33f) / 8f);
            float v = 0.86f + (0.14f * moss);
            if (litter > 0.66f)
            {
                return new Color(v, v * 0.86f, v * 0.7f, 1f);
            }

            return new Color(v * 0.95f, v, v * 0.93f, 1f);
        }

        // 설원: 바람이 쌓은 눈 이랑 줄무늬와 푸른 그늘 얼룩.
        private static Color SnowDetail(float x, float y, float z)
        {
            float warp = ValueNoise(x / 10f, y / 10f, z / 10f) * 2.4f;
            float drift = 0.5f + (0.5f * Mathf.Sin(((x * 0.7f) + (z * 0.7f) + warp) * 1.15f));
            float shade = ValueNoise((x + 17f) / 9f, y / 9f, (z + 17f) / 9f);
            float v = 0.95f + (0.05f * drift);
            return shade > 0.64f ? new Color(v * 0.9f, v * 0.94f, v, 1f) : new Color(v, v, v, 1f);
        }

        // 화산: 한쪽으로 흐른 재 줄무늬와 식은 붉은 갈색 자리.
        private static Color VolcanoDetail(float x, float y, float z)
        {
            float streak = ValueNoise(x / 2.2f, (y + z) / 9f, (z - x) / 9f);
            float scorch = ValueNoise((x + 8f) / 7f, y / 7f, (z + 8f) / 7f);
            float v = 0.84f + (0.16f * streak);
            return scorch > 0.66f ? new Color(v, v * 0.82f, v * 0.76f, 1f) : new Color(v, v, v, 1f);
        }

        // 수정 지대: 보랏빛이 도는 자리와 가는 광맥 줄.
        private static Color CrystalDetail(float x, float y, float z)
        {
            float tint = ValueNoise(x / 6f, y / 6f, z / 6f);
            float vein = Mathf.Abs(ValueNoise((x + 60f) / 7f, (y + 60f) / 7f, (z + 60f) / 7f) - 0.5f);
            float v = 0.9f + (0.1f * tint);
            if (vein < 0.018f)
            {
                return new Color(v * 0.8f, v * 0.74f, v, 1f);
            }

            return new Color(v * 0.95f, v * 0.92f, v, 1f);
        }

        // 버섯 숲: 분홍·보라로 번지는 얼룩과 드문드문 어두운 포자 점.
        private static Color MushroomDetail(float x, float y, float z)
        {
            float bloom = ValueNoise(x / 5f, y / 5f, z / 5f);
            float v = 0.88f + (0.12f * bloom);
            float spot = Lattice(Mathf.FloorToInt(x), Mathf.FloorToInt(y), Mathf.FloorToInt(z));
            if (spot > 0.97f)
            {
                return new Color(v * 0.78f, v * 0.7f, v * 0.82f, 1f);
            }

            return new Color(v, v * 0.93f, v * 0.97f, 1f);
        }
    }
}
