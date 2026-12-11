namespace CUBE.Combat
{
    /// <summary>무기 고유 효과가 실제 전투에서 어디까지 작동하는지 알려 준다. 기본 공격(피해·사거리·소모)은 모든 무기가 작동한다.</summary>
    public static class WeaponEffectSupport
    {
        /// <summary>고유 효과의 작동 상태. 고유 효과가 없는 무기는 작동으로 본다.</summary>
        public static ItemEffectStatus StatusOf(WeaponEffectKind kind)
        {
            switch (kind)
            {
                case WeaponEffectKind.DelayedOuterArc:
                case WeaponEffectKind.Decoy:
                case WeaponEffectKind.Stealth:
                case WeaponEffectKind.Light:
                    return ItemEffectStatus.NotImplemented;
                case WeaponEffectKind.Ricochet:
                    return ItemEffectStatus.NotConnected;
                default:
                    return ItemEffectStatus.Implemented;
            }
        }

        /// <summary>일부만 작동하는 효과의 설명. 없으면 빈 문자열.</summary>
        public static string NoteOf(WeaponEffectKind kind)
        {
            switch (kind)
            {
                case WeaponEffectKind.Ricochet:
                    return "벽 도탄이 연결되어 있지 않다(투척 피해만 작동)";
                case WeaponEffectKind.RicochetShards:
                    return "파편은 작동, 벽 도탄은 연결되어 있지 않다";
                case WeaponEffectKind.RippleSlow:
                case WeaponEffectKind.RippleStagger:
                    return "맞은 적에게만 작동, 주변으로 퍼지는 파문은 없다";
                case WeaponEffectKind.DelayedOuterArc:
                case WeaponEffectKind.Decoy:
                case WeaponEffectKind.Stealth:
                case WeaponEffectKind.Light:
                    return "고유 효과 미구현(기본 피해만 작동)";
                default:
                    return string.Empty;
            }
        }
    }
}
