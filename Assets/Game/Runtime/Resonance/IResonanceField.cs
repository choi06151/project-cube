using System.Collections.Generic;
using CUBE.Combat;

namespace CUBE.Resonance
{
    /// <summary><see cref="ResonanceArts"/> 가 싸움터에서 보고 시키는 것.</summary>
    public interface IResonanceField
    {
        /// <summary>살아 있는 적. 부를 때마다 같은 목록을 다시 채울 수 있으므로 담아 두지 않는다.</summary>
        IReadOnlyList<WeaponTarget> Targets { get; }

        /// <summary>지금 무기의 한 타 피해.</summary>
        int AttackDamage { get; }

        /// <summary>공명이 직접 주는 피해. 적중 효과를 다시 부르지 않는다.</summary>
        void StrikeByResonance(WeaponTarget target, int damage, CombatVector from);

        /// <summary>목록에 없는 대상(중간보스·코어)이 범위 안에 있으면 친다.</summary>
        void StrikeOthersByResonance(CombatVector at, float radius, int damage);

        /// <summary>큰 것이 떨어지거나 터졌다.</summary>
        void Impact(ResonanceEffectKind kind, CombatVector at);
    }
}
