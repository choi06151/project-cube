namespace CUBE.World
{
    /// <summary>발밑이 밟힌 뒤 남기는 흔적(잔상)의 종류. PROVISIONAL(확정 아님).</summary>
    public enum TrailKind
    {
        /// <summary>흔적 없음.</summary>
        None = 0,

        /// <summary>깊은 눈: 푹 꺼진 발자국.</summary>
        Snow = 1,

        /// <summary>마른 모래: 얕게 파인 발자국과 흙먼지.</summary>
        Sand = 2,

        /// <summary>물: 퍼지는 물결 고리.</summary>
        Water = 3,
    }
}
