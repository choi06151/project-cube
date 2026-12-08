namespace CUBE.World
{
    /// <summary>
    /// 한 판(런)의 상태: 월드 시드와 탐험 시작 여부. 탐험(슬롯 진입)을 시작한 뒤에는 시드를 초기화할 수 없고,
    /// 초기화는 새 게임에서만 가능하다(게임 디렉터 결정 2026-12-08).
    /// </summary>
    public sealed class GameRun
    {
        /// <summary>새 판을 시작한다. 탐험은 아직 시작하지 않은 상태다.</summary>
        public GameRun(int seed)
        {
            Seed = seed;
        }

        /// <summary>이 판의 월드 시드.</summary>
        public int Seed { get; private set; }

        /// <summary>슬롯에 한 번이라도 들어가 탐험이 시작됐는가.</summary>
        public bool IsExploring { get; private set; }

        /// <summary>시드를 초기화할 수 있는가. 탐험을 시작하기 전에만 가능하다.</summary>
        public bool CanResetSeed => !IsExploring;

        /// <summary>탐험을 시작한다(슬롯 진입). 이미 시작했으면 아무 일도 없다.</summary>
        public void BeginExploration()
        {
            IsExploring = true;
        }

        /// <summary>시드를 새 값으로 바꾼다. 탐험 중이면 거부하고 false 를 돌려준다.</summary>
        public bool TryResetSeed(int newSeed)
        {
            if (!CanResetSeed)
            {
                return false;
            }

            Seed = newSeed;
            return true;
        }

        /// <summary>새 게임: 새 시드로 판을 처음부터 시작한다. 탐험 중이어도 가능하다.</summary>
        public void NewGame(int newSeed)
        {
            Seed = newSeed;
            IsExploring = false;
        }
    }
}
