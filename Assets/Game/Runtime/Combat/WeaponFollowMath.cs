using System;

namespace CUBE.Combat
{
    /// <summary>부유 무기가 주인을 따라오는 움직임의 계산. 화면 없이 확인할 수 있게 축 하나씩 다룬다.</summary>
    public static class WeaponFollowMath
    {
        private const float SpringStep = 1f / 120f;

        /// <summary>
        /// 감쇠 스프링을 한 프레임 진행한다. <paramref name="damping"/> 이 1보다 작으면 지나쳤다가 붙는다.
        /// 프레임이 길어도 튀지 않게 잘게 나눠 적분한다.
        /// </summary>
        public static void Spring(ref float position, ref float velocity, float target, float speed, float damping, float deltaTime)
        {
            while (deltaTime > 0f)
            {
                float step = Math.Min(SpringStep, deltaTime);
                float pull = ((target - position) * (speed * speed)) - (velocity * (2f * damping * speed));
                velocity += pull * step;
                position += velocity * step;
                deltaTime -= step;
            }
        }

        /// <summary>
        /// 날아와 자리 잡기의 남은 거리 비율(1에서 0, ease-out-back). 끝 무렵에 0 아래로 살짝 지나친다.
        /// </summary>
        /// <param name="progress">0~1. 벗어나면 잘라 쓴다.</param>
        public static float ArriveLeft(float progress, float overshoot)
        {
            float t = Math.Min(1f, Math.Max(0f, progress)) - 1f;
            return -(((overshoot + 1f) * t * t * t) + (overshoot * t * t));
        }

        /// <summary>흘러 돌아오는 동안 아직 남은 각도의 비율(1에서 0, 부드럽게 시작하고 멈춘다).</summary>
        /// <param name="glide">돌아온 정도 0~1.</param>
        public static float TurnLeft(float glide)
        {
            float left = 1f - Math.Min(1f, Math.Max(0f, glide));
            return left * left * (3f - (2f * left));
        }
    }
}
