namespace CUBE.World
{
    /// <summary>
    /// 작은 식생·소품이 보는 지형 자리. 군계(<see cref="BiomeKind"/>)와 구역(<see cref="SurfaceZone"/>)만으로는 알 수 없는
    /// 물·용암·광맥과의 거리와 턱의 위아래를 나눈다. <see cref="TerrainField.CoverPlaceAt"/> 가 원본 지형에서 정하므로 층을 돌려도 바뀌지 않는다.
    /// </summary>
    public enum CoverPlace
    {
        /// <summary>아무것도 놓지 않는 자리: 물틈, 징검길과 그 바로 옆.</summary>
        None = 0,

        /// <summary>너른 바닥. 이동·전투 공간이라 낮은 것만 드물게 둔다.</summary>
        Open,

        /// <summary>마른 땅과 맞닿은 얕은 물.</summary>
        Waterline,

        /// <summary>물가에서 떨어진 얕은 여울.</summary>
        Shallows,

        /// <summary>여울 바로 밖의 깊은 물. 들어갈 수 없는 곳이라 물 위에 뜨거나 솟은 것만 둔다.</summary>
        DeepEdge,

        /// <summary>호수 한가운데의 깊은 물.</summary>
        OpenWater,

        /// <summary>물과 맞닿은 모래 기슭.</summary>
        Beach,

        /// <summary>모래 기슭 바로 뒤의 풀땅.</summary>
        Bank,

        /// <summary>물틈 가장자리의 서리 테두리.</summary>
        CrackRim,

        /// <summary>턱 아래쪽 발치.</summary>
        LedgeFoot,

        /// <summary>턱 위쪽 가장자리.</summary>
        LedgeTop,

        /// <summary>용암 홈 곁의 식은 껍질. 홈과 맞닿은 줄은 위험한 경계가 보이게 비운다.</summary>
        LavaRim,

        /// <summary>광맥 위.</summary>
        VeinTop,

        /// <summary>광맥 발치의 모암.</summary>
        VeinRim,
    }
}
