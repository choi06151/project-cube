using System;

namespace CUBE.Combat
{
    /// <summary>보스 공격 예고·판정 영역 형태.</summary>
    public enum BossHazardKind
    {
        Band = 0,
        Circle = 1,
        Ring = 2,
        Cone = 3,
    }

    /// <summary>중간보스·최종 코어 보스가 공유하는 바닥 위험 영역 기하 판정.</summary>
    public readonly struct BossHazardShape
    {
        public BossHazardShape(
            BossHazardKind kind,
            CombatVector center,
            CombatVector direction,
            float lengthOrOuterRadius,
            float halfWidthOrInnerRadius,
            float halfAngleDegrees = 0f,
            bool isFakePreview = false)
        {
            Kind = kind;
            Center = center;
            Direction = direction.Length > 0.0001f ? direction.Normalized : new CombatVector(1f, 0f);
            LengthOrOuterRadius = lengthOrOuterRadius;
            HalfWidthOrInnerRadius = halfWidthOrInnerRadius;
            HalfAngleDegrees = halfAngleDegrees;
            IsFakePreview = isFakePreview;
        }

        public BossHazardKind Kind { get; }

        public CombatVector Center { get; }

        public CombatVector Direction { get; }

        public float LengthOrOuterRadius { get; }

        public float HalfWidthOrInnerRadius { get; }

        public float HalfAngleDegrees { get; }

        /// <summary>설원 숨구멍처럼 예고만 보이고 실제 피해는 없는 가짜 예고인가.</summary>
        public bool IsFakePreview { get; }

        public static BossHazardShape Band(CombatVector center, CombatVector direction, float halfLength, float halfWidth)
        {
            return new BossHazardShape(BossHazardKind.Band, center, direction, halfLength, halfWidth);
        }

        public static BossHazardShape Circle(CombatVector center, float radius, bool isFakePreview = false)
        {
            return new BossHazardShape(BossHazardKind.Circle, center, new CombatVector(1f, 0f), radius, 0f, 0f, isFakePreview);
        }

        public static BossHazardShape Ring(CombatVector center, float innerRadius, float outerRadius)
        {
            return new BossHazardShape(BossHazardKind.Ring, center, new CombatVector(1f, 0f), outerRadius, innerRadius);
        }

        public static BossHazardShape Cone(CombatVector origin, CombatVector direction, float radius, float halfAngleDegrees)
        {
            return new BossHazardShape(BossHazardKind.Cone, origin, direction, radius, 0f, halfAngleDegrees);
        }

        /// <summary>점(<paramref name="point"/>, 반지름 <paramref name="targetRadius"/>)이 실제 피해 영역에 닿는가.</summary>
        public bool Contains(CombatVector point, float targetRadius)
        {
            if (IsFakePreview)
            {
                return false;
            }

            CombatVector delta = point - Center;
            switch (Kind)
            {
                case BossHazardKind.Circle:
                    return delta.Length <= LengthOrOuterRadius + targetRadius;

                case BossHazardKind.Ring:
                {
                    float dist = delta.Length;
                    return dist >= Math.Max(0f, HalfWidthOrInnerRadius - targetRadius) && dist <= LengthOrOuterRadius + targetRadius;
                }

                case BossHazardKind.Band:
                {
                    float along = Math.Abs(CombatVector.Dot(delta, Direction));
                    var perp = new CombatVector(-Direction.Z, Direction.X);
                    float across = Math.Abs(CombatVector.Dot(delta, perp));
                    return along <= LengthOrOuterRadius + targetRadius && across <= HalfWidthOrInnerRadius + targetRadius;
                }

                case BossHazardKind.Cone:
                {
                    float dist = delta.Length;
                    if (dist > LengthOrOuterRadius + targetRadius)
                    {
                        return false;
                    }

                    if (dist < 0.0001f)
                    {
                        return true;
                    }

                    float cos = CombatVector.Dot(delta.Normalized, Direction);
                    float minCos = (float)Math.Cos(HalfAngleDegrees * Math.PI / 180.0);
                    return cos >= minCos;
                }

                default:
                    return false;
            }
        }
    }
}
