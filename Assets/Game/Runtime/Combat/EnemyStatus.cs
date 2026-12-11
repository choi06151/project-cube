using System;

namespace CUBE.Combat
{
    /// <summary>적 개체에 걸리는 상태이상(둔화·비틀거림·고정·젖음, docs/design/효과-연계-용어집.md).</summary>
    public sealed class EnemyStatus
    {
        // PROVISIONAL(확정 아님): 둔화 시 이동 속도 배율.
        private const float SlowMultiplier = 0.5f;

        public float SlowRemaining { get; private set; }

        public float StaggerRemaining { get; private set; }

        public float RootRemaining { get; private set; }

        public float WetRemaining { get; private set; }

        public bool IsSlowed => SlowRemaining > 0f;

        public bool IsStaggered => StaggerRemaining > 0f;

        public bool IsRooted => RootRemaining > 0f;

        public bool IsWet => WetRemaining > 0f;

        /// <summary>자발적 이동에 곱할 속도 배율(고정·비틀거림=0, 둔화=0.5, 평소=1).</summary>
        public float SpeedMultiplier => IsStaggered || IsRooted ? 0f : IsSlowed ? SlowMultiplier : 1f;

        public void ApplySlow(float seconds)
        {
            if (seconds > SlowRemaining)
            {
                SlowRemaining = seconds;
            }
        }

        public void ApplyStagger(float seconds)
        {
            if (seconds > StaggerRemaining)
            {
                StaggerRemaining = seconds;
            }
        }

        public void ApplyRoot(float seconds)
        {
            if (seconds > RootRemaining)
            {
                RootRemaining = seconds;
            }
        }

        public void ApplyWet(float seconds)
        {
            if (seconds > WetRemaining)
            {
                WetRemaining = seconds;
            }
        }

        /// <summary>비틀거림이 다른 적에게 옮겨 가 이 적은 바로 균형을 되찾는다.</summary>
        public void ClearStagger()
        {
            StaggerRemaining = 0f;
        }

        /// <summary>묶인 발이 풀린다.</summary>
        public void ClearRoot()
        {
            RootRemaining = 0f;
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime <= 0f)
            {
                return;
            }

            SlowRemaining = Math.Max(0f, SlowRemaining - deltaTime);
            StaggerRemaining = Math.Max(0f, StaggerRemaining - deltaTime);
            RootRemaining = Math.Max(0f, RootRemaining - deltaTime);
            WetRemaining = Math.Max(0f, WetRemaining - deltaTime);
        }

        public void Clear()
        {
            SlowRemaining = 0f;
            StaggerRemaining = 0f;
            RootRemaining = 0f;
            WetRemaining = 0f;
        }
    }
}
