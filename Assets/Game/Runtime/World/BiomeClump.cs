using System;

namespace CUBE.World
{
    /// <summary>
    /// 군계 전용 풀·소품 무리의 종류. 한 칸에 하나씩 흩어진 소품과 달리 한 자리에 같은 계열 여러 개가 크기·높이를 달리해 모여 선다.
    /// 값은 정확히 한 군계에만 속한다. 초원·숲은 자체 장소 규칙이 있어 쓰지 않는다. PROVISIONAL(확정 아님): 종류와 모양은 시안이다.
    /// </summary>
    public enum BiomeClump
    {
        None = 0,

        // 설원: 마른 억새밭 / 눈 둔덕 무더기 / 눈 덮인 열매 관목 무리
        SnowReedBed,
        SnowDriftMounds,
        SnowBerryThicket,

        // 빙판: 서리꽃 무리 / 얼음 파편 군집 / 금 간 얼음판 조각
        IceFrostBloom,
        IceShardCluster,
        IceSlabs,

        // 화산: 불꽃 이끼 띠 / 흑요석 파편 무더기 / 유황 분기공과 재 둔덕
        VolcanoEmberMoss,
        VolcanoObsidianScatter,
        VolcanoSulfurVent,

        // 호수: 갈대밭 / 자갈·조개 둑 / 물가 이끼버섯 무리
        LakeReedBed,
        LakePebbleBank,
        LakeMossShrooms,

        // 사막: 마른 풀 다발 / 용설란 군락 / 뼈와 사암 조각 무더기
        DesertDryGrass,
        DesertAgaveGrove,
        DesertBonePile,

        // 수정: 수정순 군집 / 석영초 무리 / 수정 파편 흩뿌림
        CrystalSproutCluster,
        CrystalBellPatch,
        CrystalShardScatter,

        // 버섯 숲: 버섯 고리 / 발광 버섯 군집 / 포자 이끼 무리
        MushroomRing,
        MushroomGlowCluster,
        MushroomMossPatch,
    }

    /// <summary><see cref="BiomeClump"/> 분류 규칙(순수 계산).</summary>
    public static class BiomeClumps
    {
        private static readonly BiomeClump[] Snow = { BiomeClump.SnowReedBed, BiomeClump.SnowDriftMounds, BiomeClump.SnowBerryThicket };
        private static readonly BiomeClump[] Ice = { BiomeClump.IceFrostBloom, BiomeClump.IceShardCluster, BiomeClump.IceSlabs };
        private static readonly BiomeClump[] Volcano = { BiomeClump.VolcanoEmberMoss, BiomeClump.VolcanoObsidianScatter, BiomeClump.VolcanoSulfurVent };
        private static readonly BiomeClump[] Lake = { BiomeClump.LakeReedBed, BiomeClump.LakePebbleBank, BiomeClump.LakeMossShrooms };
        private static readonly BiomeClump[] Desert = { BiomeClump.DesertDryGrass, BiomeClump.DesertAgaveGrove, BiomeClump.DesertBonePile };
        private static readonly BiomeClump[] Crystal = { BiomeClump.CrystalSproutCluster, BiomeClump.CrystalBellPatch, BiomeClump.CrystalShardScatter };
        private static readonly BiomeClump[] Mushroom = { BiomeClump.MushroomRing, BiomeClump.MushroomGlowCluster, BiomeClump.MushroomMossPatch };

        /// <summary>그 군계가 가진 무리 종류. 초원·숲은 비어 있다.</summary>
        public static BiomeClump[] KindsOf(BiomeKind biome)
        {
            switch (biome)
            {
                case BiomeKind.Snow: return Snow;
                case BiomeKind.Ice: return Ice;
                case BiomeKind.Volcano: return Volcano;
                case BiomeKind.Lake: return Lake;
                case BiomeKind.Desert: return Desert;
                case BiomeKind.Crystal: return Crystal;
                case BiomeKind.Mushroom: return Mushroom;
                default: return Array.Empty<BiomeClump>();
            }
        }

        /// <summary>무리가 속한 군계. <see cref="BiomeClump.None"/> 은 초원으로 본다.</summary>
        public static BiomeKind HomeBiome(BiomeClump clump)
        {
            foreach (BiomeKind biome in (BiomeKind[])Enum.GetValues(typeof(BiomeKind)))
            {
                if (Array.IndexOf(KindsOf(biome), clump) >= 0)
                {
                    return biome;
                }
            }

            return BiomeKind.Grass;
        }
    }
}
