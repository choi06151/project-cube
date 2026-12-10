namespace CUBE.Combat
{
    /// <summary>전체 9군계 선택 중간보스 종류(docs/design/군계별-중간보스-도감.md).</summary>
    public enum MinibossKind
    {
        /// <summary>초원 · 볏단지기 허수왕.</summary>
        ScarecrowKing = 0,

        /// <summary>숲 · 세 줄 재봉거미.</summary>
        LoomSpider = 1,

        /// <summary>설원 · 흰숨 엄니고래.</summary>
        FrostWhale = 2,

        /// <summary>빙판 · 쇄빙선 악어.</summary>
        IcebreakerCroc = 3,

        /// <summary>화산 · 세 발 주물솥.</summary>
        TripodCauldron = 4,

        /// <summary>호수 · 그물할미 문어.</summary>
        NetOctopus = 5,

        /// <summary>사막 · 차양등 낙타.</summary>
        AwningCamel = 6,

        /// <summary>수정 지대 · 엇박 종지기.</summary>
        OffbeatBellkeeper = 7,

        /// <summary>버섯 숲 · 접갓 무희.</summary>
        CapDancer = 8,
    }

    public enum MinibossPhase
    {
        Dormant = 0,
        Telegraph = 1,
        Active = 2,
        Recover = 3,
        Defeated = 4,
    }
}
