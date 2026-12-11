namespace CUBE.World
{
    /// <summary>플레이어가 할 수 있는 층 회전 한 번.</summary>
    public readonly struct LayerMove
    {
        public LayerMove(Axis axis, int layer, int quarterTurns)
        {
            Axis = axis;
            Layer = layer;
            QuarterTurns = quarterTurns;
        }

        /// <summary>회전축.</summary>
        public Axis Axis { get; }

        /// <summary>축 방향 층 번호 0~2.</summary>
        public int Layer { get; }

        /// <summary>90° 단위 횟수. 음수는 반대 방향.</summary>
        public int QuarterTurns { get; }

        /// <summary>되돌리는 회전.</summary>
        public LayerMove Inverse()
        {
            return new LayerMove(Axis, Layer, -QuarterTurns);
        }

        public override string ToString()
        {
            return $"{Axis}[{Layer}]×{QuarterTurns}";
        }
    }
}
