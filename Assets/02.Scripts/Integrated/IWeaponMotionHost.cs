using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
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
        void StrikeOthers(CombatVector origin, CombatVector forward, float range, float scale);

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
