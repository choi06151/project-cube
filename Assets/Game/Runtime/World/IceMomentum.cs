namespace CUBE.World
{
    /// <summary>빙판 관성 이동: 입력을 바로 속도로 쓰지 않고 현재 속도가 목표 속도로 천천히 수렴한다.</summary>
    public static class IceMomentum
    {
        /// <summary>미끄러운 얼음 위 가속·감속 속도(초당 단위 속도 변화). PROVISIONAL.</summary>
        public const float SlipperyRate = 6f;

        /// <summary>일반 노면(눈가루 테두리 포함) 가속·감속 속도.</summary>
        public const float GripRate = 60f;

        /// <summary>한 틱 뒤의 속도(1차원 성분).</summary>
        public static float Step(float velocity, float targetVelocity, bool slippery, float deltaTime)
        {
            float rate = (slippery ? SlipperyRate : GripRate) * deltaTime;
            float delta = targetVelocity - velocity;
            return System.Math.Abs(delta) <= rate ? targetVelocity : velocity + (delta > 0f ? rate : -rate);
        }
    }
}
