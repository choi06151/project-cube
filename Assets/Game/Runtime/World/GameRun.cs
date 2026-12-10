namespace CUBE.World
{
    /// <summary>
    /// 한 판(런)의 상태: 월드 시드와 진행 단계(<see cref="RunPhase"/>).
    /// 탐험(배치 확정·슬롯 진입)을 시작한 뒤에는 시드를 초기화할 수 없고, 초기화는 새 게임에서만 가능하다(게임 디렉터 결정 2026-12-08).
    /// </summary>
    public sealed class GameRun
    {
        /// <summary>새 판을 시작한다. 배치 단계(<see cref="RunPhase.Arranging"/>)다.</summary>
        public GameRun(int seed)
        {
            Seed = seed;
            Phase = RunPhase.Arranging;
        }

        /// <summary>이 판의 월드 시드.</summary>
        public int Seed { get; private set; }

        /// <summary>현재 판의 진행 단계.</summary>
        public RunPhase Phase { get; private set; }

        /// <summary>배치 확정 이후 탐험·보스전·종료 상태인가.</summary>
        public bool IsExploring => Phase != RunPhase.Arranging;

        /// <summary>시드를 초기화할 수 있는가. 탐험을 시작하기 전에만 가능하다.</summary>
        public bool CanResetSeed => Phase == RunPhase.Arranging;

        /// <summary>배치를 확정하고 탐험을 시작한다. 이미 시작했으면 아무 일도 없다.</summary>
        public void BeginExploration()
        {
            if (Phase == RunPhase.Arranging)
            {
                Phase = RunPhase.Exploring;
            }
        }

        /// <summary>지하 코어 입구와 상호작용해 최종 코어 보스전으로 진입한다.</summary>
        public bool TryEnterCoreBoss()
        {
            if (Phase != RunPhase.Exploring)
            {
                return false;
            }

            Phase = RunPhase.CoreBoss;
            return true;
        }

        /// <summary>최종 코어 보스를 처치해 승리한다.</summary>
        public bool TryCompleteVictory()
        {
            if (Phase != RunPhase.CoreBoss)
            {
                return false;
            }

            Phase = RunPhase.Victory;
            return true;
        }

        /// <summary>플레이어 사망으로 패배한다.</summary>
        public bool TryCompleteDefeat()
        {
            if (Phase != RunPhase.Exploring && Phase != RunPhase.CoreBoss)
            {
                return false;
            }

            Phase = RunPhase.Defeat;
            return true;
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
            Phase = RunPhase.Arranging;
        }
    }
}
