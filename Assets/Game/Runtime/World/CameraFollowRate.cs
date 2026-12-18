using System;

namespace CUBE.World
{
    /// <summary>
    /// 확대 카메라 추적의 "뒤처짐 따라잡기 속도"(초당, 지수 보간 계수) 설정값 규칙. 클수록 빨리 따라잡는다.
    /// 인스펙터 값이 잘못되면 호출하는 쪽이 진단 한 번을 남기고 기본값으로 돌아가게 한다.
    /// </summary>
    public static class CameraFollowRate
    {
        /// <summary>기존 하드코딩 값. PROVISIONAL(확정 아님).</summary>
        public const float Default = 5f;

        /// <summary>허용 범위 아래 끝(포함). PROVISIONAL(확정 아님).</summary>
        public const float Min = 0.5f;

        /// <summary>허용 범위 위 끝(포함). PROVISIONAL(확정 아님).</summary>
        public const float Max = 60f;

        /// <summary>범위 안이면 그대로, 아니면(NaN·무한대 포함) 기본값을 돌려준다.</summary>
        public static float Resolve(float value, out bool usedDefault)
        {
            bool valid = !float.IsNaN(value) && !float.IsInfinity(value) && value >= Min && value <= Max;
            usedDefault = !valid;
            return valid ? value : Default;
        }

        /// <summary>한 프레임에 초과 뒤처짐을 줄이는 비율(0~1).</summary>
        public static float CatchUpFactor(float rate, float deltaTime)
        {
            return 1f - (float)Math.Exp(-rate * deltaTime);
        }
    }
}
