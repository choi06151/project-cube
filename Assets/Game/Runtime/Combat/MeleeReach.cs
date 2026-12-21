using System;

namespace CUBE.Combat
{
    /// <summary>근접 휘두름의 거리 계산. 방향은 길이 1 벡터, 위치는 때리는 쪽에서 잰 상대 위치다.</summary>
    public static class MeleeReach
    {
        private const float SamePoint = 0.01f;

        /// <summary>겨눈 쪽으로 <paramref name="from"/>~<paramref name="to"/>, 좌우 <paramref name="halfWidth"/> 인 띠에 닿는가.</summary>
        public static bool InStrip(CombatVector offset, CombatVector forward, float from, float to, float halfWidth, float radius)
        {
            float along = (offset.X * forward.X) + (offset.Z * forward.Z);
            float side = Math.Abs((offset.X * forward.Z) - (offset.Z * forward.X));
            return along >= from - radius && along <= to + radius && side <= halfWidth + radius;
        }

        /// <summary>파고들 수 있는 대상인가: <paramref name="maxDistance"/> 안이고 겨눈 쪽 원뿔 안.</summary>
        public static bool CanCloseIn(CombatVector offset, CombatVector forward, float maxDistance, float coneCosine, float radius)
        {
            float distance = offset.Length;
            if (distance <= SamePoint || distance > maxDistance + radius)
            {
                return false;
            }

            return ((offset.X * forward.X) + (offset.Z * forward.Z)) / distance >= coneCosine;
        }

        /// <summary>대상 앞 <paramref name="stopGap"/> 까지 다가가는 거리. 물러나지 않고 <paramref name="maxStep"/> 을 넘지 않는다.</summary>
        public static float ApproachDistance(float distance, float radius, float stopGap, float maxStep) =>
            Math.Max(0f, Math.Min(maxStep, distance - radius - stopGap));
    }
}
