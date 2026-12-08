namespace CUBE.Player
{
    /// <summary>플레이어 스프라이트 시트 배치: 행 = 방향, 열 = 동작 묶음(idle, walk, attack, dashStart, cloud, dashEnd).</summary>
    public static class PlayerSheet
    {
        public const int FrameSize = 56;
        public const int Columns = 35;
        public const int Rows = 4;

        private static readonly int[] FirstColumn = { 0, 4, 12, 18, 23, 29 };

        /// <summary>그 동작의 프레임이 있는 열 번호.</summary>
        public static int Column(PlayerAction action, int frame) => FirstColumn[(int)action] + frame;
    }
}
