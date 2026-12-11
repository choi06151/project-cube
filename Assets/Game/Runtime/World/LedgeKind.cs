namespace CUBE.World
{
    /// <summary>초원 턱 한 구간의 겉모습. 높이·충돌에는 영향이 없다.</summary>
    public enum LedgeKind
    {
        /// <summary>윗면 잔디가 벽으로 살짝 넘어온 곳.</summary>
        Grass,

        /// <summary>흙 단면이 드러난 곳.</summary>
        Soil,

        /// <summary>작은 돌이 박힌 곳.</summary>
        Stone,
    }
}
