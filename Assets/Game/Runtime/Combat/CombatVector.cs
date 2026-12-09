using System;

namespace CUBE.Combat
{
    /// <summary>지면 평면(x, z) 위의 좌표·방향. 전투 계산은 엔진 타입 없이 이것만 쓴다.</summary>
    public readonly struct CombatVector
    {
        public CombatVector(float x, float z)
        {
            X = x;
            Z = z;
        }

        public float X { get; }

        public float Z { get; }

        public float Length => (float)Math.Sqrt(X * X + Z * Z);

        /// <summary>길이 1 방향. 길이가 0 이면 0 벡터다.</summary>
        public CombatVector Normalized
        {
            get
            {
                float length = Length;
                return length > 0.00001f ? new CombatVector(X / length, Z / length) : default;
            }
        }

        public static CombatVector operator +(CombatVector a, CombatVector b) => new(a.X + b.X, a.Z + b.Z);

        public static CombatVector operator -(CombatVector a, CombatVector b) => new(a.X - b.X, a.Z - b.Z);

        public static CombatVector operator *(CombatVector a, float scale) => new(a.X * scale, a.Z * scale);

        public static float Dot(CombatVector a, CombatVector b) => a.X * b.X + a.Z * b.Z;

        /// <summary>점과 선분 사이의 가장 짧은 거리. 한 프레임에 지나간 경로를 판정할 때 쓴다.</summary>
        public static float DistanceToSegment(CombatVector point, CombatVector from, CombatVector to)
        {
            CombatVector segment = to - from;
            float lengthSquared = Dot(segment, segment);
            float t = lengthSquared > 0f ? Math.Max(0f, Math.Min(1f, Dot(point - from, segment) / lengthSquared)) : 0f;
            return (point - (from + segment * t)).Length;
        }

        public override string ToString() => $"({X:0.###}, {Z:0.###})";
    }
}
