namespace CUBE.World
{
    /// <summary>소품 계열. 군계마다 풀 / 꽃·열매 / 버섯·이끼류 / 바닥 소품 네 계열을 전용으로 둔다(명세 "소품 4종").</summary>
    public enum PropSeries
    {
        None = 0,
        Grass = 1,
        Flower = 2,
        Fungus = 3,
        Ground = 4,
    }

    /// <summary>
    /// 탐험 뷰의 군계 전용 사소한 식생·소품. 모든 값은 정확히 한 군계에만 속한다(초원 소품 색 바꾸기 폐기).
    /// 모양은 뷰가 정하고, 어느 군계의 어느 구역에 어떤 것이 서는지는 <see cref="DetailScatter.PropAt"/> 가 정한다.
    /// </summary>
    public enum BiomeProp
    {
        None = 0,

        // 초원: 짧은 잔디·강아지풀 / 데이지·민들레·토끼풀 / 풀그늘 흰 주름버섯 / 디딤돌
        MeadowTuft,
        MeadowFlower,
        MeadowMushroom,
        MeadowStepStone,

        // 숲: 고사리 / 은방울꽃·산딸기 / 말굽·목이버섯 / 낙엽 더미
        ForestFern,
        ForestBerry,
        ForestBracket,
        ForestLeafPile,

        // 설원: 마른 억새·눈 관목 / 설중화·마가목 열매 / 지의류 / 눈뭉치·서리 돌
        SnowReed,
        SnowDrop,
        SnowLichen,
        SnowBall,

        // 빙판: 서리꽃 / 얼음 파편·고드름 / 흰 실금·기포 / 극지 해초
        IceFrostFlower,
        IceShard,
        IceCrack,
        PolarKelp,

        // 화산: 불꽃 이끼 / 유황 결정 / 흑요석 파편·부석 / 잿더미
        VolcanoFireMoss,
        VolcanoSulfur,
        VolcanoObsidian,
        VolcanoAsh,

        // 호수: 갈대·부들 / 수련 / 물가 이끼버섯 / 강자갈·소라껍데기
        LakeReed,
        LakeLily,
        LakeMossShroom,
        LakePebble,

        // 사막: 용설란·마른 풀 / 통선인장 / 회전초 / 사암 조각·짐승 뼈
        DesertAgave,
        DesertBarrel,
        DesertTumbleweed,
        DesertBone,

        // 수정: 미니 수정순 / 석영초 / 광물 지의류 / 수정 파편·운모 자갈
        CrystalSprout,
        CrystalBell,
        CrystalLichen,
        CrystalShard,

        // 버섯 숲: 포자낭 이끼순 / 균사꽃 / 소형 버섯 4종(붉은 점박이·흰 말불·청록 발광·살구 꾀꼬리) / 균사 실핏줄·썩은 껍질
        MushroomSporeMoss,
        MushroomLaceFlower,
        MushroomRedAmanita,
        MushroomPuffball,
        MushroomGlow,
        MushroomChanterelle,
        MushroomVein,
        MushroomBark,

        // 지형 자리(CoverPlace)를 채우는 추가 소품. 위쪽 번호 규칙(군계당 네 개)을 깨지 않게 맨 뒤에 둔다.
        // 호수: 물가 덤불 / 떠밀려 온 나무 / 물 위 이끼 바위. 빙판: 턱에서 떨어진 얼음 무더기.
        LakeBush,
        LakeDriftwood,
        LakeRock,
        IceRubble,

        // 설원: 눈 덮인 덤불 / 눈 모자 바위. 사막: 부채선인장 / 줄무늬 사암 바위.
        SnowBush,
        SnowRock,
        DesertPear,
        DesertRock,

        // 화산·수정 추가: 식은 용암 바위 / 낮은 수정 다발·결정 박힌 모암
        VolcanoRock,
        CrystalCluster,
        CrystalRock,

        // 초원·숲 연못: 물가 갈대 / 수련. 버섯 숲: 갓 위의 흰 혹(광대버섯 갓처럼 보이게)
        PondReed,
        PondLily,
        MushroomCapWart,
    }

    /// <summary><see cref="BiomeProp"/> 와 <see cref="TreeKind"/> 에 대한 순수 분류 규칙.</summary>
    public static class BiomeProps
    {
        /// <summary>그 소품이 속한 군계. <see cref="BiomeProp.None"/> 은 초원으로 본다.</summary>
        public static BiomeKind HomeBiome(BiomeProp prop)
        {
            int value = (int)prop;
            if (value <= 0)
            {
                return BiomeKind.Grass;
            }

            if (value >= (int)BiomeProp.LakeBush)
            {
                switch (prop)
                {
                    case BiomeProp.IceRubble: return BiomeKind.Ice;
                    case BiomeProp.SnowBush:
                    case BiomeProp.SnowRock: return BiomeKind.Snow;
                    case BiomeProp.DesertPear:
                    case BiomeProp.DesertRock: return BiomeKind.Desert;
                    case BiomeProp.VolcanoRock: return BiomeKind.Volcano;
                    case BiomeProp.CrystalCluster:
                    case BiomeProp.CrystalRock: return BiomeKind.Crystal;
                    case BiomeProp.PondReed:
                    case BiomeProp.PondLily: return BiomeKind.Grass;
                    case BiomeProp.MushroomCapWart: return BiomeKind.Mushroom;
                    default: return BiomeKind.Lake;
                }
            }

            if (value >= (int)BiomeProp.MushroomSporeMoss)
            {
                return BiomeKind.Mushroom;
            }

            // 초원부터 수정까지 군계당 정확히 네 개씩 이어진다.
            return (BiomeKind)((value - 1) / 4);
        }

        /// <summary>그 군계의 기본(대표) 지표 구역. 구역 정보가 없는 호출이 쓴다.</summary>
        public static SurfaceZone BaseZone(BiomeKind biome)
        {
            switch (biome)
            {
                case BiomeKind.Forest: return SurfaceZone.Grove;
                case BiomeKind.Snow: return SurfaceZone.DeepSnow;
                case BiomeKind.Ice: return SurfaceZone.SmoothIce;
                case BiomeKind.Volcano: return SurfaceZone.Basalt;
                case BiomeKind.Lake: return SurfaceZone.Shore;
                case BiomeKind.Desert: return SurfaceZone.DuneWindward;
                case BiomeKind.Crystal: return SurfaceZone.HostRock;
                case BiomeKind.Mushroom: return SurfaceZone.MyceliumFloor;
                default: return SurfaceZone.Plain;
            }
        }

        /// <summary>소품의 계열.</summary>
        public static PropSeries SeriesOf(BiomeProp prop)
        {
            int value = (int)prop;
            if (value <= 0)
            {
                return PropSeries.None;
            }

            if (value >= (int)BiomeProp.MushroomSporeMoss)
            {
                switch (prop)
                {
                    case BiomeProp.MushroomSporeMoss: return PropSeries.Grass;
                    case BiomeProp.MushroomLaceFlower: return PropSeries.Flower;
                    case BiomeProp.SnowBush:
                    case BiomeProp.LakeBush:
                    case BiomeProp.PondReed: return PropSeries.Grass;
                    case BiomeProp.PondLily: return PropSeries.Flower;
                    case BiomeProp.DesertPear: return PropSeries.Flower;
                    case BiomeProp.MushroomVein:
                    case BiomeProp.MushroomBark:
                    case BiomeProp.LakeDriftwood:
                    case BiomeProp.LakeRock:
                    case BiomeProp.SnowRock:
                    case BiomeProp.DesertRock:
                    case BiomeProp.VolcanoRock:
                    case BiomeProp.CrystalCluster:
                    case BiomeProp.CrystalRock:
                    case BiomeProp.IceRubble: return PropSeries.Ground;
                    default: return PropSeries.Fungus;
                }
            }

            return (PropSeries)(((value - 1) % 4) + 1);
        }

        /// <summary>버섯 모양인가(설원·화산·수정·사막 금지 대상). 말굽버섯·이끼버섯·주름버섯 포함.</summary>
        public static bool IsMushroom(BiomeProp prop)
        {
            switch (prop)
            {
                case BiomeProp.MeadowMushroom:
                case BiomeProp.ForestBracket:
                case BiomeProp.LakeMossShroom:
                case BiomeProp.MushroomRedAmanita:
                case BiomeProp.MushroomPuffball:
                case BiomeProp.MushroomGlow:
                case BiomeProp.MushroomChanterelle:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>일반 풀·꽃(초원·숲 식생)인가(화산·수정 금지 대상).</summary>
        public static bool IsOrdinaryGrassOrFlower(BiomeProp prop)
        {
            switch (prop)
            {
                case BiomeProp.MeadowTuft:
                case BiomeProp.MeadowFlower:
                case BiomeProp.ForestFern:
                case BiomeProp.ForestBerry:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>잎이 달린 일반 수목인가(수정·빙판 금지 대상). 선인장·거대 버섯·수정 스파이어 등은 수목이 아니다.</summary>
        public static bool IsLeafyTree(TreeKind kind)
        {
            switch (kind)
            {
                case TreeKind.Round:
                case TreeKind.Pine:
                case TreeKind.Tall:
                case TreeKind.Autumn:
                case TreeKind.Blossom:
                case TreeKind.Willow:
                    return true;
                default:
                    return false;
            }
        }
    }
}
