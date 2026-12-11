using CUBE.Combat;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// <see cref="CombatSession"/> 이 싸우는 장소가 더하는 것: 보스처럼 일반 적 목록 밖의 대상과 엄폐물.
    /// 탐험은 <see cref="IntegratedCombatController"/> 가 구현하고, 평지 작업장은 쓰지 않는다(null).
    /// </summary>
    internal interface ICombatSurroundings
    {
        /// <summary>true 면 일반 적 대신 이 장소의 대상만 친다(코어 보스방).</summary>
        bool ReplacesFieldEnemies { get; }

        /// <summary>근접 공격이 이 장소의 대상에 맞았으면 피해를 주고 true.</summary>
        bool TryStrikeMelee(Vector3 worldOrigin, CombatVector origin, CombatVector facing, Weapon weapon, int damage);

        /// <summary>투척물이 이 장소의 대상에 닿았으면 피해를 준다.</summary>
        void StrikeProjectile(PlayerProjectile projectile, float groundY);

        /// <summary>엄폐물에 막혀 사라져야 하는 적 발사체면 true.</summary>
        bool BlocksEnemyShot(Projectile shot);
    }
}
