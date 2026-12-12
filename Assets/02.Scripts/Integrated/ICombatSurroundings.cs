using CUBE.Combat;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// <see cref="CombatSession"/> 이 싸우는 장소가 더하는 것: 보스처럼 일반 적 목록 밖의 대상과 엄폐물.
    /// 탐험은 <see cref="IntegratedCombatController"/>, 평지 작업장은 <see cref="CUBE.Workshop.CombatWorkshop"/> 이 구현한다.
    /// </summary>
    internal interface ICombatSurroundings
    {
        /// <summary>true 면 일반 적 대신 이 장소의 대상만 친다(코어 보스방).</summary>
        bool ReplacesFieldEnemies { get; }

        /// <summary><paramref name="range"/> 안을 정면으로 친 공격이 이 장소의 대상에 맞았으면 피해를 주고 true.</summary>
        bool TryStrikeMelee(Vector3 worldOrigin, CombatVector origin, CombatVector facing, float range, int damage);

        /// <summary>투척물이 이 장소의 대상에 닿았으면 피해를 준다.</summary>
        void StrikeProjectile(PlayerProjectile projectile, float groundY);

        /// <summary>엄폐물에 막혀 사라져야 하는 적 발사체면 true.</summary>
        bool BlocksEnemyShot(Projectile shot);

        /// <summary>그 자리 땅 높이. 투척물과 밀려난 적이 벽·턱을 알아보는 데 쓴다.</summary>
        /// <param name="level">높이를 알 수 없을 때 쓸 값(플레이어가 선 높이).</param>
        float GroundHeightAt(CombatVector point, float level);

        /// <summary>적이 <paramref name="from"/> 에서 <paramref name="to"/> 로 갈 때 벽에 막혀 멈추는 자리. 막는 것이 없으면 <paramref name="to"/> 다.</summary>
        CombatVector StopAtWalls(CombatVector from, CombatVector to, float radius);
    }
}
