using System;

namespace CUBE.Combat
{
    /// <summary>변이가 수치에 주는 영향. PROVISIONAL(확정 아님): 배율은 모두 시험값이다.</summary>
    public static class EnemyMutations
    {
        private const int GiantHealthScale = 3;
        private const float GiantSizeScale = 1.6f;
        private const float SwiftSpeedScale = 1.5f;
        private const float SwiftTimeScale = 0.75f;
        private const float SwiftHealthScale = 0.6f;
        private const float FragmentOffsetSign = -1f;

        /// <summary>분열 변이가 죽을 때 갈라지는 수.</summary>
        public const int SplitCount = 2;

        /// <summary>치유 변이가 주변을 회복시키는 간격(초).</summary>
        public const float HealIntervalSeconds = 2f;

        /// <summary>치유가 닿는 거리.</summary>
        public const float HealRadius = 3f;

        /// <summary>한 번에 회복시키는 체력.</summary>
        public const int HealAmount = 1;

        /// <summary>그림자 변이가 다가가는 동안 자리를 옮기는 간격(초).</summary>
        public const float BlinkIntervalSeconds = 4f;

        /// <summary>그림자 변이가 대상 너머로 넘어가 서는 거리.</summary>
        public const float BlinkDistance = 1.2f;

        /// <summary>이름 앞에 붙는 말.</summary>
        public static string Prefix(EnemyMutation mutation)
        {
            switch (mutation)
            {
                case EnemyMutation.Burning:
                    return "불타는";
                case EnemyMutation.Frozen:
                    return "얼어붙은";
                case EnemyMutation.Toxic:
                    return "맹독";
                case EnemyMutation.Lightning:
                    return "번개";
                case EnemyMutation.Giant:
                    return "거대";
                case EnemyMutation.Splitting:
                    return "분열";
                case EnemyMutation.Swift:
                    return "쾌속";
                case EnemyMutation.Shielded:
                    return "방패";
                case EnemyMutation.Healing:
                    return "치유";
                case EnemyMutation.Shadow:
                    return "그림자";
                default:
                    return string.Empty;
            }
        }

        /// <summary>종의 기본 수치에 변이를 덧씌운다.</summary>
        public static void Apply(EnemyStats stats, EnemyMutationSet set)
        {
            Apply(stats, set.First);
            Apply(stats, set.Second);
        }

        /// <summary>몸 크기 배율(외형·몸 반지름).</summary>
        public static float SizeScale(EnemyMutationSet set) => set.Has(EnemyMutation.Giant) ? GiantSizeScale : 1f;

        /// <summary>갈라진 조각이 죽은 자리에서 벗어나는 방향과 거리. 둘은 서로 반대쪽에 선다.</summary>
        public static CombatVector SplitOffset(int index, float spacing)
        {
            return new CombatVector(index % 2 == 0 ? FragmentOffsetSign * spacing : spacing, 0f);
        }

        /// <summary>치유가 <paramref name="from"/> 에서 퍼질 때 <paramref name="other"/> 가 닿는 거리의 다친 적이면 회복시킨다.</summary>
        public static bool TryHealNearby(CombatVector from, EnemyBrain other)
        {
            return (other.Position - from).Length <= HealRadius && other.Health.TryHeal(HealAmount);
        }

        /// <summary>그림자가 나타날 자리: 적이 보던 방향으로 대상을 지나친 곳(대상의 등 뒤).</summary>
        public static CombatVector BlinkDestination(CombatVector enemy, CombatVector target)
        {
            CombatVector toward = target - enemy;
            CombatVector direction = toward.Length > 0.0001f ? toward.Normalized : new CombatVector(1f, 0f);
            return target + (direction * BlinkDistance);
        }

        private static void Apply(EnemyStats stats, EnemyMutation mutation)
        {
            switch (mutation)
            {
                case EnemyMutation.Giant:
                    stats.MaxHealth *= GiantHealthScale;
                    stats.KnockbackDistance = 0f;
                    break;
                case EnemyMutation.Swift:
                    stats.ApproachSpeed *= SwiftSpeedScale;
                    stats.WanderSpeed *= SwiftSpeedScale;
                    stats.TelegraphSeconds *= SwiftTimeScale;
                    stats.RecoverSeconds *= SwiftTimeScale;
                    stats.MaxHealth = Math.Max(1, (int)(stats.MaxHealth * SwiftHealthScale));
                    break;
                case EnemyMutation.Shielded:
                    stats.ShieldLayers += 1;
                    break;
            }
        }
    }
}
