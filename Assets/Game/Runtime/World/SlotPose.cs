namespace CUBE.World
{
    /// <summary>
    /// 슬롯 자세: 큐브 안의 위치(각 축 0~2)와 방향.
    /// </summary>
    public readonly struct SlotPose
    {
        public SlotPose(Int3 position, Orientation orientation)
        {
            Position = position;
            Orientation = orientation;
        }

        /// <summary>슬롯이 놓인 칸. 각 축 0~2.</summary>
        public Int3 Position { get; }

        /// <summary>슬롯 내용이 돌아간 방향.</summary>
        public Orientation Orientation { get; }
    }
}
