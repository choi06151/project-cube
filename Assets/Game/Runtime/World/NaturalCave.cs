namespace CUBE.World
{
    /// <summary>
    /// 개미굴과 별개인 자연 동굴 하나: 지면에서 걸어 내려가는 경사 입구와, 그 끝(얕은 동굴 층)의 공동.
    /// 모든 값은 원본 칸 좌표다.
    /// </summary>
    public readonly struct NaturalCave
    {
        public NaturalCave(int face, Int3 entrance, Int3 bottom)
        {
            Face = face;
            Entrance = entrance;
            Bottom = bottom;
        }

        /// <summary>입구가 있는 바깥면 번호(<see cref="CaveNetwork.NearestFace"/> 와 같은 규칙).</summary>
        public int Face { get; }

        /// <summary>입구 경사 맨 위 칸(하늘 쪽 끝). 개미굴 입구와 같은 규칙으로 지면보다 한 칸 얕다.</summary>
        public Int3 Entrance { get; }

        /// <summary>입구 경사가 닿는 아래쪽 공동의 가운데 칸.</summary>
        public Int3 Bottom { get; }
    }
}
