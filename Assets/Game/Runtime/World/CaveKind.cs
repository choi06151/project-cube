namespace CUBE.World
{
    /// <summary>원본 칸이 지하 동굴 망에서 어떤 공간인가.</summary>
    public enum CaveKind
    {
        /// <summary>동굴이 아니다(바위이거나 하늘).</summary>
        None,

        /// <summary>자연 통로나 둥근 공동.</summary>
        Passage,

        /// <summary>던전 방(네모난 인공 방). 통로로 이어져 있다.</summary>
        Room,
    }
}
