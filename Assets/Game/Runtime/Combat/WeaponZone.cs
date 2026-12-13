using System;

namespace CUBE.Combat
{
    /// <summary>주무기가 남긴 구역·표식·표시 하나. 계산은 <see cref="WeaponArts"/> 가 하고 화면은 이것을 읽어 그린다.</summary>
    public sealed class WeaponZone
    {
        internal WeaponZone(WeaponZoneKind kind, Weapon weapon, CombatVector position, float radius, float duration)
        {
            Kind = kind;
            Weapon = weapon;
            Position = position;
            End = position;
            Radius = radius;
            Duration = duration;
            Remaining = duration;
        }

        public WeaponZoneKind Kind { get; }

        /// <summary>만든 무기. 누적 아이템이 만들었으면 null.</summary>
        public Weapon Weapon { get; }

        /// <summary>누적 아이템이 만든 구역이면 그 아이템. 무기가 만들었으면 null.</summary>
        public string ItemId { get; internal set; }

        public CombatVector Position { get; internal set; }

        /// <summary>선분 모양(고랑·줄·실·줄기)의 다른 쪽 끝.</summary>
        public CombatVector End { get; internal set; }

        public CombatVector Direction { get; internal set; }

        public float Radius { get; internal set; }

        /// <summary>부채꼴 표시의 반각(도).</summary>
        public float HalfAngleDegrees { get; internal set; }

        public float Duration { get; }

        public float Remaining { get; internal set; }

        /// <summary>0(생긴 순간)~1(사라지기 직전).</summary>
        public float Progress => Duration > 0f ? Math.Max(0f, Math.Min(1f, 1f - (Remaining / Duration))) : 1f;

        /// <summary>적에게 붙은 표식이면 그 적. 없으면 -1.</summary>
        public int TargetId { get; internal set; } = -1;

        /// <summary>실로 이은 두 번째 적. 없으면 -1.</summary>
        public int SecondTargetId { get; internal set; } = -1;

        /// <summary>굴러가던 미끼가 멈춰 그 자리에 놓였는가.</summary>
        public bool IsResting { get; internal set; }

        /// <summary>이 거리 안의 적이 이쪽으로 끌린다. 0 이면 미끼가 아니다.</summary>
        internal float LureRadius { get; set; }

        /// <summary>이 길이를 넘으면 실이 팽팽하다.</summary>
        internal float TautLength { get; set; }
    }
}
