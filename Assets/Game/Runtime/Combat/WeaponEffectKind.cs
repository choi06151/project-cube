namespace CUBE.Combat
{
    /// <summary>주무기 고유 효과 연계(docs/design/주무기-도감.md 전체 27종).</summary>
    public enum WeaponEffectKind
    {
        None = 0,
        Knockback = 1,
        Stagger = 2,
        WetSplash = 3,
        Ricochet = 4,
        Slow = 5,
        Pull = 6,
        RicochetShards = 7,
        DelayedOuterArc = 8,
        SidePush = 9,
        Root = 10,
        Pierce = 11,
        Shards = 12,
        RippleSlow = 13,
        Decoy = 14,
        RippleStagger = 15,
        Stealth = 16,
        Light = 17,
    }
}
