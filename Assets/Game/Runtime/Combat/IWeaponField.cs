using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary><see cref="WeaponArts"/> 가 싸움터에서 보고 시키는 것. 피해·기록·아이템 보너스는 싸움터 쪽이 갖는다.</summary>
    public interface IWeaponField
    {
        /// <summary>살아 있는 일반 적.</summary>
        IReadOnlyList<WeaponTarget> Targets { get; }

        /// <summary>적 하나에 피해를 준다. 실제로 들어갔으면 true.</summary>
        /// <param name="melee">근접 적중 아이템 효과를 받는 공격이면 true.</param>
        bool Strike(Weapon weapon, WeaponTarget target, int damage, CombatVector from, bool melee);

        /// <summary>목록에 없는 대상(중간보스·코어)을 정면 <paramref name="range"/> 안에서 친다.</summary>
        bool StrikeOthers(Weapon weapon, CombatVector origin, CombatVector facing, float range, int damage);

        /// <summary>맞혔으니 닳게 한다. 그 무기를 이미 내려놓았으면 무시한다.</summary>
        void Wear(Weapon weapon);

        /// <summary>파편·충격파처럼 날아가는 것을 더 내보낸다.</summary>
        void Launch(PlayerProjectile shot);

        /// <summary>밀려나던 적이 벽에 막혔다.</summary>
        void HitWall(WeaponTarget target);

        /// <summary>그 자리 땅 높이(m). 벽·턱 판정은 두 자리의 차이로만 한다.</summary>
        float HeightAt(CombatVector point);
    }
}
