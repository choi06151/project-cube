using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 전체 9군계(초원·숲·설원·빙판·화산·호수·사막·수정 지대·버섯 숲) 공용 큐브 색 팔레트.
    /// 큐브 전체 뷰, 확대 뷰, 미니맵, 시그니처 건물, 보스 6면 껍질이 같은 색 기준을 공유한다.
    /// </summary>
    public static class BiomePalette
    {
        // PROVISIONAL(확정 아님): 파스텔 복셀 9군계 대표 색.
        public static Color AccentOf(BiomeKind biome)
        {
            return biome switch
            {
                BiomeKind.Forest => new Color(0.24f, 0.50f, 0.32f, 1f),
                BiomeKind.Snow => new Color(0.86f, 0.91f, 0.98f, 1f),
                BiomeKind.Ice => new Color(0.54f, 0.84f, 0.96f, 1f),
                BiomeKind.Volcano => new Color(0.36f, 0.24f, 0.24f, 1f),
                BiomeKind.Lake => new Color(0.30f, 0.68f, 0.78f, 1f),
                BiomeKind.Desert => new Color(0.90f, 0.74f, 0.50f, 1f),
                BiomeKind.Crystal => new Color(0.68f, 0.54f, 0.92f, 1f),
                BiomeKind.Mushroom => new Color(0.64f, 0.44f, 0.66f, 1f),
                _ => new Color(0.54f, 0.78f, 0.44f, 1f),
            };
        }

        /// <summary>미니맵 슬롯 칸의 군계 색(약간 변화를 줘 이웃 슬롯과 구분한다).</summary>
        public static Color MinimapColor(BiomeKind biome, int slotId)
        {
            float t = (slotId * 37 % 100) / 100f;
            Color baseCol = AccentOf(biome);
            return Color.Lerp(Color.Lerp(baseCol, Color.black, 0.14f), Color.Lerp(baseCol, Color.white, 0.14f), t);
        }

        /// <summary>큐브 전체 뷰 4단 높이 색(0=골짜기 .. 3=능선). 호수 마른 기슭은 물가 풀색으로 구분한다.</summary>
        public static Color OverviewTier(BiomeKind biome, int tier)
        {
            Color baseCol = biome == BiomeKind.Lake ? new Color(0.44f, 0.70f, 0.52f, 1f) : AccentOf(biome);
            return tier switch
            {
                0 => Color.Lerp(baseCol, Color.black, 0.26f),
                1 => baseCol,
                2 => Color.Lerp(baseCol, Color.white, 0.14f),
                _ => Color.Lerp(baseCol, Color.white, 0.28f),
            };
        }

        /// <summary>확대 뷰 지면 3단 색. 호수 마른 기슭은 수면(청록·남청)과 구분되는 물가 풀색을 쓴다.</summary>
        public static Color DetailTier(BiomeKind biome, int shade)
        {
            Color baseCol = biome == BiomeKind.Lake ? new Color(0.44f, 0.70f, 0.52f, 1f) : AccentOf(biome);
            return shade switch
            {
                1 => Color.Lerp(baseCol, Color.black, 0.08f),
                2 => Color.Lerp(baseCol, Color.white, 0.08f),
                _ => baseCol,
            };
        }
    }
}
