namespace CUBE.World
{
    /// <summary>
    /// 군계별 지표 특수 구역. 같은 군계 안에서도 바닥 성격(길·물·용암·사암 기둥 등)이 갈리는 곳을 데이터로 구분한다.
    /// 뷰(색·머티리얼·소품)와 발밑 기믹(노면 효과)이 같은 판정을 읽는다. PROVISIONAL(확정 아님).
    /// </summary>
    public enum SurfaceZone
    {
        /// <summary>그 군계의 기본 바닥.</summary>
        Plain = 0,

        /// <summary>초원: 슬롯을 가로지르는 맨흙 수레길 띠.</summary>
        CartPath = 1,

        /// <summary>숲: 캐노피 아래 밀집 수림.</summary>
        Grove = 2,

        /// <summary>숲: 작은 공터·낙엽길.</summary>
        Clearing = 3,

        /// <summary>설원: 다져진 길(눈이 얕다).</summary>
        PackedSnow = 4,

        /// <summary>설원: 두꺼운 신설 구역.</summary>
        DeepSnow = 5,

        /// <summary>빙판: 매끈한 얼음판(미끄러움).</summary>
        SmoothIce = 6,

        /// <summary>빙판: 판 사이 열린 검푸른 물틈.</summary>
        Crevasse = 7,

        /// <summary>빙판: 물틈 가장자리의 눈가루 테두리(정상 제동).</summary>
        FrostRim = 8,

        /// <summary>화산: 식은 현무암 바탕.</summary>
        Basalt = 9,

        /// <summary>화산: 발광 용암 홈.</summary>
        LavaGroove = 10,

        /// <summary>호수: 마른 기슭.</summary>
        Shore = 11,

        /// <summary>호수: 연옥색 얕은 여울.</summary>
        ShallowWater = 12,

        /// <summary>호수: 청남색 깊은 물.</summary>
        DeepWater = 13,

        /// <summary>사막: 사구의 바람받이 면.</summary>
        DuneWindward = 14,

        /// <summary>사막: 사구의 가파른 미끄럼면.</summary>
        DuneSlip = 15,

        /// <summary>사막: 노출 사암 바위(메사·뷰트와 그 발치).</summary>
        Sandstone = 16,

        /// <summary>수정: 무광 모암 바닥.</summary>
        HostRock = 17,

        /// <summary>수정: 광맥(결정이 솟는 띠).</summary>
        CrystalVein = 18,

        /// <summary>버섯 숲: 균사가 뻗은 부식토 바닥.</summary>
        MyceliumFloor = 19,

        /// <summary>버섯 숲: 선반 모양 갓 윗면.</summary>
        CapShelf = 20,
    }
}
