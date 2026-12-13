namespace CUBE.Combat
{
    /// <summary>각성 기록에 쓰는 무기 행동(docs/design/주무기-진화-방식.md 1절 숙련·시련·운·희생).</summary>
    public enum WeaponDeed
    {
        Kill,
        Hit,
        ReturnHit,
        Block,
        Pull,
        MultiHit,
        WallKill,
        Rampage,
        WetKill,
        BurnKill,
        FrozenKill,
        PoisonKill,
        WeatherKill,
        BossKill,
        ChestOpen,
        Sacrifice,
    }
}
