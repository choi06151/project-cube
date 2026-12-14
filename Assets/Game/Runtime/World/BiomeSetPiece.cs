using System;

namespace CUBE.World
{
    /// <summary>
    /// 군계 전용 중간 크기 구조물(눈높이 장소 표시). 나무·풀 사이를 채워 "그 군계의 장소"처럼 보이게 한다.
    /// 값은 정확히 한 군계에만 속한다. 초원·숲은 쓰지 않는다. PROVISIONAL(확정 아님): 종류·크기·모양은 시안이다.
    /// </summary>
    public enum BiomeSetPiece
    {
        None = 0,

        // 설원: 눈에 묻힌 통나무집 잔해 / 얼어붙은 모닥불 자리 / 눈사람 무리
        SnowCabinRuin,
        SnowFrozenCamp,
        SnowSnowmen,

        // 빙판: 얼음 아치 / 얼음에 갇힌 고목 / 빛나는 얼음 균열
        IceArch,
        IceTrappedTree,
        IceGlowFissure,

        // 화산: 식은 용암 줄기 / 연기 나는 분기공 기둥 / 불탄 석조 잔해
        VolcanoColdFlow,
        VolcanoSmokeSpire,
        VolcanoBurntRuin,

        // 호수: 부서진 선착장 / 뒤집힌 나룻배 / 그물 말뚝
        LakeBrokenPier,
        LakeOverturnedBoat,
        LakeNetPosts,

        // 사막: 부서진 석주 / 묻힌 항아리 / 마른 우물
        DesertBrokenColumns,
        DesertBuriedJars,
        DesertDryWell,

        // 수정: 큰 수정 노두 / 버려진 광차 / 광맥 벽
        CrystalOutcrop,
        CrystalMineCart,
        CrystalOreWall,

        // 버섯 숲: 속 빈 그루터기 / 균사 기둥 / 포자 웅덩이
        MushroomHollowStump,
        MushroomMyceliumPillars,
        MushroomSporePool,
    }

    /// <summary><see cref="BiomeSetPiece"/> 분류 규칙(순수 계산).</summary>
    public static class BiomeSetPieces
    {
        private static readonly BiomeSetPiece[] Snow = { BiomeSetPiece.SnowCabinRuin, BiomeSetPiece.SnowFrozenCamp, BiomeSetPiece.SnowSnowmen };
        private static readonly BiomeSetPiece[] Ice = { BiomeSetPiece.IceArch, BiomeSetPiece.IceTrappedTree, BiomeSetPiece.IceGlowFissure };
        private static readonly BiomeSetPiece[] Volcano = { BiomeSetPiece.VolcanoColdFlow, BiomeSetPiece.VolcanoSmokeSpire, BiomeSetPiece.VolcanoBurntRuin };
        private static readonly BiomeSetPiece[] Lake = { BiomeSetPiece.LakeBrokenPier, BiomeSetPiece.LakeOverturnedBoat, BiomeSetPiece.LakeNetPosts };
        private static readonly BiomeSetPiece[] Desert = { BiomeSetPiece.DesertBrokenColumns, BiomeSetPiece.DesertBuriedJars, BiomeSetPiece.DesertDryWell };
        private static readonly BiomeSetPiece[] Crystal = { BiomeSetPiece.CrystalOutcrop, BiomeSetPiece.CrystalMineCart, BiomeSetPiece.CrystalOreWall };
        private static readonly BiomeSetPiece[] Mushroom = { BiomeSetPiece.MushroomHollowStump, BiomeSetPiece.MushroomMyceliumPillars, BiomeSetPiece.MushroomSporePool };

        /// <summary>그 군계가 가진 구조물 종류. 초원·숲은 비어 있다.</summary>
        public static BiomeSetPiece[] KindsOf(BiomeKind biome)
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
                default: return Array.Empty<BiomeSetPiece>();
            }
        }

        /// <summary>구조물이 속한 군계. <see cref="BiomeSetPiece.None"/> 은 초원으로 본다.</summary>
        public static BiomeKind HomeBiome(BiomeSetPiece piece)
        {
            foreach (BiomeKind biome in (BiomeKind[])Enum.GetValues(typeof(BiomeKind)))
            {
                if (Array.IndexOf(KindsOf(biome), piece) >= 0)
                {
                    return biome;
                }
            }

            return BiomeKind.Grass;
        }

        /// <summary>
        /// 걸어서 지나가지 못하게 막는 구조물인가(충돌 상자를 둔다). 바닥에 깔린 평평한 것(용암 줄기·균열·웅덩이)은 지나갈 수 있다.
        /// </summary>
        public static bool IsSolid(BiomeSetPiece piece)
        {
            switch (piece)
            {
                case BiomeSetPiece.None:
                case BiomeSetPiece.VolcanoColdFlow:
                case BiomeSetPiece.IceGlowFissure:
                case BiomeSetPiece.MushroomSporePool:
                case BiomeSetPiece.SnowFrozenCamp:
                    return false;
                default:
                    return true;
            }
        }

        /// <summary>충돌 상자의 한 변 절반(소품 단위). 눈에 보이는 몸통보다 조금 작게 잡아 모서리에서 걸리지 않게 한다.</summary>
        public static float SolidHalfExtent(BiomeSetPiece piece)
        {
            switch (piece)
            {
                case BiomeSetPiece.SnowCabinRuin: return 0.9f;
                case BiomeSetPiece.SnowSnowmen: return 0.5f;
                case BiomeSetPiece.IceArch: return 1.0f;
                case BiomeSetPiece.IceTrappedTree: return 0.5f;
                case BiomeSetPiece.VolcanoSmokeSpire: return 0.5f;
                case BiomeSetPiece.VolcanoBurntRuin: return 0.9f;
                case BiomeSetPiece.LakeBrokenPier: return 0.8f;
                case BiomeSetPiece.LakeOverturnedBoat: return 0.7f;
                case BiomeSetPiece.LakeNetPosts: return 0.6f;
                case BiomeSetPiece.DesertBrokenColumns: return 0.9f;
                case BiomeSetPiece.DesertBuriedJars: return 0.6f;
                case BiomeSetPiece.DesertDryWell: return 0.6f;
                case BiomeSetPiece.CrystalOutcrop: return 0.8f;
                case BiomeSetPiece.CrystalMineCart: return 0.6f;
                case BiomeSetPiece.CrystalOreWall: return 0.9f;
                case BiomeSetPiece.MushroomHollowStump: return 0.8f;
                case BiomeSetPiece.MushroomMyceliumPillars: return 0.7f;
                default: return 0f;
            }
        }
    }
}
