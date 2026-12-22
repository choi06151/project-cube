using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Relics;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>무기 동작이 전투 본체에서 쓰는 것. 피해 계산과 기록은 본체가 맡는다.</summary>
    internal interface IWeaponMotionHost
    {
        DetailPlayer Player { get; }

        PlayerCoreView Core { get; }

        bool IsDead { get; }

        IReadOnlyList<WeaponTarget> Targets { get; }

        /// <summary>화면 8방향(EightWay)을 지금 면 위의 방향(길이 1)으로 바꾼다.</summary>
        CombatVector ScreenDirection(int octant, Camera camera);

        /// <summary>적 하나를 근접으로 벤다. 피해는 지금 무기 값에 <paramref name="scale"/> 을 곱한다.</summary>
        bool Strike(WeaponTarget target, float scale, CombatVector from);

        /// <summary>적이 아닌 것(지형 물체 등)을 친다.</summary>
        /// <returns>맞은 것이 있으면 true.</returns>
        bool StrikeOthers(CombatVector origin, CombatVector forward, float range, float scale);

        /// <summary>그 자리 땅 높이(월드). 쏜 것이 벽을 알아보는 데 쓴다.</summary>
        float GroundAt(CombatVector point);

        /// <summary>지금 가진 유물이 공격 모양에 더하는 규칙.</summary>
        RelicShotRules Relics { get; }

        /// <summary>휘두름과 쏜 것이 빨라지는 배율(평소 1).</summary>
        float Tempo { get; }

        /// <summary>콤보 한 타나 특수기를 시작했다. 빗나가도 부른다.</summary>
        void AttackStarted(CombatVector forward);

        /// <summary>홀드 특수기를 시작했다.</summary>
        void SpecialUsed();

        /// <summary>근접 무기가 날린 검기를 그린다.</summary>
        void ShowWave(CombatVector at, CombatVector direction, float age, float size);

        /// <summary>콤보 한 타의 첫 판정 직전.</summary>
        void BeginSwing(CombatVector forward);

        /// <summary>콤보 한 타의 첫 판정 직후. 무기 고유의 뒤따르는 효과를 낸다.</summary>
        /// <param name="struck">이번에 벤 적.</param>
        void EndSwing(CombatVector origin, CombatVector forward, List<WeaponTarget> struck, bool finisher);

        /// <summary>이번 판정의 기록을 마무리한다.</summary>
        void FlushHits();

        void Feel(HitFeelKind kind, CombatVector direction);
    }
}
