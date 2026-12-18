namespace CUBE.World
{
    /// <summary>
    /// 그리디 병합으로 합친 직사각형 면. <see cref="Cell"/> 은 사각형의 한쪽 끝 고체 칸이고, Width 는 첫째 축, Height 는 둘째 축으로 뻗는다.
    /// 축: PosX/NegX 는 (Y, Z), PosY/NegY 는 (X, Z), PosZ/NegZ 는 (X, Y).
    /// </summary>
    public readonly struct VoxelQuad
    {
        public VoxelQuad(Int3 cell, VoxelFaceDirection direction, int width, int height, int key)
        {
            Cell = cell;
            Direction = direction;
            Width = width;
            Height = height;
            Key = key;
        }

        /// <summary>사각형 시작 칸(최소 좌표).</summary>
        public Int3 Cell { get; }

        /// <summary>면이 바라보는 방향.</summary>
        public VoxelFaceDirection Direction { get; }

        /// <summary>첫째 축 길이(칸).</summary>
        public int Width { get; }

        /// <summary>둘째 축 길이(칸).</summary>
        public int Height { get; }

        /// <summary>병합 키(호출자가 정한 재질·색 구분 값).</summary>
        public int Key { get; }
    }
}
