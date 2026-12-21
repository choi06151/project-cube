namespace CUBE.Player
{
    /// <summary>플레이어 스프라이트 시트 배치: 행 = 방향, 열 = 동작 묶음(idle, walk, attack, dashStart, cloud, dashEnd).</summary>
    public static class PlayerSheet
    {
        public const int FrameSize = 56;
        public const int Columns = 35;

        /// <summary>뛰는 그림이 있는 시트에서 뛰기 첫 칸(<see cref="Columns"/> 칸의 공중 자세 다음).</summary>
        public const int RunColumn = Columns + 1;
        public const int Rows = 4;

        private static readonly int[] FirstColumn = { 0, 4, 12, 18, 23, 29 };

        /// <summary>대각선 시트(행 = 오른아래, 오른위, 왼위, 왼아래)에서 그 방향의 행. 대각선이 아니면 -1.</summary>
        public static int DiagonalRow(int octant) => octant switch { 7 => 0, 1 => 1, 3 => 2, 5 => 3, _ => -1 };

        /// <summary>그 동작의 프레임이 있는 열 번호.</summary>
        public static int Column(PlayerAction action, int frame) => FirstColumn[(int)action] + frame;
    }
}
