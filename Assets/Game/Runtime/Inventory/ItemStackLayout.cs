using System;

namespace CUBE.Inventory
{
    /// <summary>
    /// 좌측 누적 아이템 줄의 배치 규칙: 하트 아래에서 위→아래로 쌓고, 한 줄(열)이 가득 차면 오른쪽 새 열로 넘어간다.
    /// 화면 크기·픽셀은 모르고 칸 번호만 계산한다.
    /// </summary>
    public static class ItemStackLayout
    {
        // PROVISIONAL(확정 아님): 디렉터 지정 "10개 넘으면 우측으로"(2026-12-10)의 열당 칸 수.
        public const int RowsPerColumn = 10;

        /// <summary>0부터 시작하는 칸 번호의 열(왼쪽부터)과 행(위부터)을 구한다.</summary>
        public static void Locate(int index, out int column, out int row)
        {
            if (index < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            column = index / RowsPerColumn;
            row = index % RowsPerColumn;
        }

        /// <summary>아이템 <paramref name="count"/> 개가 차지하는 열 수.</summary>
        public static int ColumnCount(int count)
        {
            return count <= 0 ? 0 : (count + RowsPerColumn - 1) / RowsPerColumn;
        }
    }
}
