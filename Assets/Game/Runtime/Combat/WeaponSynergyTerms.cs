namespace CUBE.Combat
{
    /// <summary>
    /// 주무기 고유 효과가 일으키는 연계 용어(<see cref="CUBE.Inventory.ItemChainTerms"/> 와 같은 낱말). 시너지 HUD 가 쓴다.
    /// PROVISIONAL(확정 아님): 대응이 분명한 효과만 적었다. 나머지는 용어가 정해지면 더한다.
    /// </summary>
    public static class WeaponSynergyTerms
    {
        /// <summary>그 효과의 연계 용어. 없으면 null.</summary>
        public static string Of(WeaponEffectKind kind)
        {
            switch (kind)
            {
                case WeaponEffectKind.Knockback:
                case WeaponEffectKind.SidePush:
                case WeaponEffectKind.WetSidePush:
                    return "밀려남";
                case WeaponEffectKind.Stagger:
                case WeaponEffectKind.TipStagger:
                    return "비틀거림";
                case WeaponEffectKind.WetSplash:
                case WeaponEffectKind.WetJet:
                    return "젖음";
                case WeaponEffectKind.Ricochet:
                    return "도탄";
                case WeaponEffectKind.ImpaleToWall:
                case WeaponEffectKind.WallPin:
                    return "고정";
                case WeaponEffectKind.ScaleShards:
                    return "파편";
                case WeaponEffectKind.SporeSlow:
                    return "둔화";
                case WeaponEffectKind.LanternLure:
                    return "미끼";
                case WeaponEffectKind.MarkBurst:
                    return "표식";
                case WeaponEffectKind.TipPull:
                case WeaponEffectKind.FarHook:
                    return "끌림";
                case WeaponEffectKind.GroundRipple:
                case WeaponEffectKind.GroundWave:
                    return "파문";
                case WeaponEffectKind.MirrorReflect:
                    return "반사";
                default:
                    return null;
            }
        }
    }
}
