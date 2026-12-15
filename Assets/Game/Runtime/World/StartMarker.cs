namespace CUBE.World
{
    /// <summary>
    /// 시작 위치 표시(디렉터 요청 2026-12-15). 처음에는 어디에도 없고, 마우스가 올라온 슬롯의 바깥면에 할당된다.
    /// 표시는 슬롯이 아니라 월드 칸과 면에 붙으므로 층을 돌려도 제자리에 있고 그 칸에 오는 슬롯만 바뀐다(기존 시작 빛과 같은 방식).
    /// 안쪽 면과 코어 칸에는 할당되지 않는다(걸을 수 있는 바닥이 아니다).
    /// </summary>
    public sealed class StartMarker
    {
        /// <summary>표시가 할당되어 있는가.</summary>
        public bool HasValue { get; private set; }

        /// <summary>표시가 있는 월드 칸.</summary>
        public Int3 Cell { get; private set; }

        /// <summary>표시가 있는 바깥면의 방향(축 단위 벡터).</summary>
        public Int3 Normal { get; private set; }

        /// <summary>
        /// 칸의 바깥면에 표시를 옮긴다. 바깥면이 아니면 아무것도 바꾸지 않고 false 를 돌려준다.
        /// </summary>
        public bool TryAssign(Int3 cell, Int3 normal)
        {
            if (!IsOuterFace(cell, normal))
            {
                return false;
            }

            Cell = cell;
            Normal = normal;
            HasValue = true;
            return true;
        }

        /// <summary>표시를 지운다(새 게임).</summary>
        public void Clear()
        {
            HasValue = false;
            Cell = default;
            Normal = default;
        }

        /// <summary>법선이 축 하나를 가리키고 칸이 큐브의 그쪽 바깥층에 있는가.</summary>
        public static bool IsOuterFace(Int3 cell, Int3 normal)
        {
            int outer = CubePlacement.AxisLength - 1;
            int nonZero = (normal.X != 0 ? 1 : 0) + (normal.Y != 0 ? 1 : 0) + (normal.Z != 0 ? 1 : 0);
            if (nonZero != 1 || System.Math.Abs(normal.X + normal.Y + normal.Z) != 1)
            {
                return false;
            }

            return (normal.X != 0 && cell.X == (normal.X > 0 ? outer : 0))
                || (normal.Y != 0 && cell.Y == (normal.Y > 0 ? outer : 0))
                || (normal.Z != 0 && cell.Z == (normal.Z > 0 ? outer : 0));
        }
    }
}
