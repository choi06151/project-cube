using System;

namespace CUBE.World
{
    /// <summary>
    /// 지하 조명 비율(0 = 지상 조명, 1 = 지하 조명). 굴 안팎이 바뀌어도 한 프레임에 바뀌지 않게 서서히 옮긴다.
    /// "지하 조명을 원하는가"는 호출하는 쪽이 정한다(동굴 단면 객체를 직접 읽지 않는다).
    /// </summary>
    public sealed class UndergroundBlend
    {
        /// <summary>현재 비율(0~1).</summary>
        public float Value { get; private set; }

        /// <summary>조금이라도 지하 조명이 섞여 있는가.</summary>
        public bool IsUnderground => Value > 0f;

        /// <summary>목표(원하면 1, 아니면 0)를 향해 <paramref name="fadeSeconds"/> 에 걸쳐 일정 속도로 옮긴다.</summary>
        public void Step(bool wantUnderground, float deltaTime, float fadeSeconds)
        {
            float target = wantUnderground ? 1f : 0f;
            float maxDelta = deltaTime / fadeSeconds;
            Value = Math.Abs(target - Value) <= maxDelta ? target : Value + (Math.Sign(target - Value) * maxDelta);
        }

        /// <summary>전환 없이 즉시 맞춘다(월드 정리 등).</summary>
        public void Snap(bool underground)
        {
            Value = underground ? 1f : 0f;
        }
    }
}
