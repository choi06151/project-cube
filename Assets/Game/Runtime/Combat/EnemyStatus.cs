using System;

namespace CUBE.Combat
{
    /// <summary>적 개체에 걸리는 상태이상(둔화·비틀거림·고정·젖음·동결·화상·중독, docs/design/효과-연계-용어집.md).</summary>
    public sealed class EnemyStatus
    {
        // PROVISIONAL(확정 아님): 둔화 시 이동 속도 배율.
        private const float SlowMultiplier = 0.5f;

        // PROVISIONAL(확정 아님): 화상은 이 간격마다 1, 중독은 겹마다 1 씩 다치게 한다.
        private const float BurnTickSeconds = 1f;

        private float _burnClock;
        private float _poisonClock;
        private int _lingeringDamage;

        public float SlowRemaining { get; private set; }

        public float StaggerRemaining { get; private set; }

        public float RootRemaining { get; private set; }

        public float WetRemaining { get; private set; }

        public bool IsSlowed => SlowRemaining > 0f;

        public bool IsStaggered => StaggerRemaining > 0f;

        public bool IsRooted => RootRemaining > 0f || IsFrozen;

        public bool IsWet => WetRemaining > 0f;

        public float FreezeRemaining { get; private set; }

        /// <summary>쌓인 중독 겹. 한번 걸리면 죽을 때까지 풀리지 않는다.</summary>
        public int PoisonStacks { get; private set; }

        /// <summary>계속 다친다(겹마다 더). 이동과 공격은 막지 않는다.</summary>
        public bool IsPoisoned => PoisonStacks > 0;

        /// <summary>중독이 쌓일 때 곱하는 배수(균사 뿌리는 2). 1 이상이다.</summary>
        public int PoisonStackMultiplier { get; set; } = 1;

        /// <summary>중독을 겹으로 쌓는다. 쌓이는 양에 <see cref="PoisonStackMultiplier"/> 가 곱해진다.</summary>
        public void ApplyPoison(int stacks = 1)
        {
            PoisonStacks += Math.Max(0, stacks) * Math.Max(1, PoisonStackMultiplier);
        }

        /// <summary>타는 중 쌓인 화상 겹. 겹마다 한 번에 1 씩 더 다치고, 불이 꺼지면 1 로 돌아간다.</summary>
        public int BurnStacks { get; private set; } = 1;

        /// <summary>화상을 한 겹 더 쌓는다(최대 <see cref="CoreFateRules.BurnStackCap"/>).</summary>
        public void AddBurnStack()
        {
            if (!IsBurning)
            {
                return;
            }

            BurnStacks = Math.Min(CoreFateRules.BurnStackCap, BurnStacks + 1);
        }

        public float BurnRemaining { get; private set; }

        /// <summary>환각이 남은 시간. 환각에 빠진 적은 플레이어 대신 가까운 다른 적을 공격한다.</summary>
        public float HallucinationRemaining { get; private set; }

        /// <summary>환각에 빠져 다른 적을 공격하는 중인가.</summary>
        public bool IsHallucinating => HallucinationRemaining > 0f;

        /// <summary>환각을 건다. 이미 빠져 있으면 더 긴 쪽이 남는다.</summary>
        public void ApplyHallucination(float seconds)
        {
            if (seconds > HallucinationRemaining)
            {
                HallucinationRemaining = seconds;
            }
        }

        /// <summary>불이 붙어 일정 시간 계속 다친다. 이동과 공격은 막지 않는다.</summary>
        public bool IsBurning => BurnRemaining > 0f;

        /// <summary>불을 붙인다. 이미 타고 있으면 쌓이지 않고 남은 시간만 새로 찬다.</summary>
        public void ApplyBurn(float seconds)
        {
            if (seconds > BurnRemaining)
            {
                BurnRemaining = seconds;
            }
        }

        /// <summary>지난 <see cref="Tick"/> 들에서 쌓인 화상·중독 피해를 꺼낸다(꺼내면 0 이 된다).</summary>
        public int TakeLingeringDamage()
        {
            int damage = _lingeringDamage;
            _lingeringDamage = 0;
            return damage;
        }

        /// <summary>얼어붙어 이동과 공격이 모두 멈췄다. 고정으로도 센다(비틀거림은 아니다).</summary>
        public bool IsFrozen => FreezeRemaining > 0f;

        public void ApplyFreeze(float seconds)
        {
            if (seconds > FreezeRemaining)
            {
                FreezeRemaining = seconds;
            }
        }

        /// <summary>얼음이 깨지거나 녹는다.</summary>
        public void ClearFreeze()
        {
            FreezeRemaining = 0f;
        }

        /// <summary>자발적 이동에 곱할 속도 배율(고정·동결·비틀거림=0, 둔화=0.5, 평소=1).</summary>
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
            FreezeRemaining = Math.Max(0f, FreezeRemaining - deltaTime);
            HallucinationRemaining = Math.Max(0f, HallucinationRemaining - deltaTime);
            if (IsBurning)
            {
                _burnClock += Math.Min(deltaTime, BurnRemaining);
                while (_burnClock >= BurnTickSeconds)
                {
                    _burnClock -= BurnTickSeconds;
                    _lingeringDamage += BurnStacks;
                }
            }

            if (IsPoisoned)
            {
                _poisonClock += deltaTime;
                while (_poisonClock >= BurnTickSeconds)
                {
                    _poisonClock -= BurnTickSeconds;
                    _lingeringDamage += PoisonStacks;
                }
            }

            BurnRemaining = Math.Max(0f, BurnRemaining - deltaTime);
            if (!IsBurning)
            {
                _burnClock = 0f;
                BurnStacks = 1;
            }
        }

        public void Clear()
        {
            SlowRemaining = 0f;
            StaggerRemaining = 0f;
            RootRemaining = 0f;
            WetRemaining = 0f;
            FreezeRemaining = 0f;
            BurnRemaining = 0f;
            BurnStacks = 1;
            HallucinationRemaining = 0f;
            _burnClock = 0f;
            _poisonClock = 0f;
            _lingeringDamage = 0;
            PoisonStacks = 0;
        }
    }
}
