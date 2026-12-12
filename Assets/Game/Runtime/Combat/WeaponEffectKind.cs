namespace CUBE.Combat
{
    /// <summary>
    /// 주무기 고유 공격. 공용 무기의 단순 효과 뒤로, 군계 45종은 동작이 저마다 달라 하나씩 갖는다
    /// (docs/design/군계별-주무기-개편안.md "공격과 활용" 칸). 실제 동작은 <see cref="WeaponArts"/> 에 있다.
    /// </summary>
    public enum WeaponEffectKind
    {
        None,

        // 공용
        Knockback,
        Stagger,
        WetSplash,
        Ricochet,
        SidePush,

        // 초원
        LateOuterArc,
        ImpaleToWall,
        DownhillRoll,
        OuterThenInner,
        FurrowFold,

        // 숲
        TipStagger,
        ScaleShards,
        PeckingBolt,
        FarHook,
        GrowthRing,

        // 설원 (눈삽 방패는 Knockback)
        DoubleRake,
        SnowCore,
        DelayedCone,
        BlizzardBanner,

        // 빙판
        WallPin,
        LowGlide,
        WallBurst,
        FinSweepThrust,
        AnchorWire,

        // 화산
        TipPull,
        BackBlast,
        ThrustThenFan,
        JawHold,
        EmberShock,

        // 호수
        WetSidePush,
        OpeningNet,
        WetJet,
        NetReturn,
        LanternLure,

        // 사막
        GroundWave,
        TipSnatch,
        RollingBells,
        HoverReturn,
        EchoSlash,

        // 수정 지대
        SideSplit,
        GroundRipple,
        MirrorReflect,
        SideResonance,
        TriangleChord,

        // 버섯 숲
        SporeSlow,
        LanternSeed,
        PuffballMine,
        MarkBurst,
        Thread,
    }
}
