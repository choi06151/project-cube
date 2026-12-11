namespace CUBE.Combat
{
    /// <summary>무기 고유 효과가 실제 전투에서 어디까지 작동하는지 알려 준다. 기본 공격(피해·사거리·소모)은 모든 무기가 작동한다.</summary>
    public static class WeaponEffectSupport
    {
        /// <summary>고유 효과의 작동 상태.</summary>
        public static ItemEffectStatus StatusOf(WeaponEffectKind kind) => ItemEffectStatus.Implemented;
    }
}
