using System;

namespace CUBE.Combat
{
    /// <summary>코어 스킬의 재사용 대기. 적을 처치하면 남은 시간이 줄어든다.</summary>
    public sealed class CoreSkillCooldown
    {
        private readonly float _seconds;
        private readonly float _killCut;

        public CoreSkillCooldown(float seconds, float killCutSeconds)
        {
            _seconds = seconds;
            _killCut = killCutSeconds;
        }

        /// <summary>다시 쓸 수 있을 때까지 남은 시간(초).</summary>
        public float Remaining { get; private set; }

        /// <summary>쓸 수 있으면 대기를 시작하고 true.</summary>
        public bool TryUse()
        {
            if (Remaining > 0f)
            {
                return false;
            }

            Remaining = _seconds;
            return true;
        }

        public void Tick(float deltaTime) => Remaining = Math.Max(0f, Remaining - deltaTime);

        public void NoteKill() => Remaining = Math.Max(0f, Remaining - _killCut);

        public void Reset() => Remaining = 0f;
    }
}
