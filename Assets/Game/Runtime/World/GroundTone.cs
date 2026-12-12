namespace CUBE.World
{
    /// <summary>
    /// 넓은 한 색 바닥(빙판·깊은 물)을 나누는 무늬. 눈에 보이는 색만 다르고 구역(<see cref="SurfaceZone"/>)과 발밑 기믹은 그대로다.
    /// </summary>
    public enum GroundTone
    {
        /// <summary>구역의 원래 색.</summary>
        Base = 0,

        /// <summary>공기가 섞여 옅은 얼음.</summary>
        IcePale,

        /// <summary>속이 비치는 짙은 얼음.</summary>
        IceDeep,

        /// <summary>얼음판 사이의 얇은 이음 금.</summary>
        IceSeam,

        /// <summary>여울 바로 밖의 중간 물색.</summary>
        WaterShelf,

        /// <summary>호수 가운데의 짙은 물.</summary>
        WaterAbyss,

        /// <summary>수면의 짧은 물결.</summary>
        WaterRipple,

        /// <summary>바람이 쓸고 간 푸르스름한 눈 골.</summary>
        SnowHollow,

        /// <summary>눈밭의 바람 결.</summary>
        SnowRipple,

        /// <summary>볕에 바랜 옅은 모래.</summary>
        SandPale,

        /// <summary>굵고 짙은 모래.</summary>
        SandCoarse,

        /// <summary>모래의 바람 결.</summary>
        SandRipple,

        /// <summary>현무암 바닥의 그을린 자리.</summary>
        BasaltScorch,

        /// <summary>현무암 바닥에 얇게 덮인 화산재.</summary>
        BasaltAsh,

        /// <summary>모암 바닥의 젖은 듯 짙은 판.</summary>
        HostDark,

        /// <summary>모암 바닥의 깨진 자갈판.</summary>
        HostGravel,

        /// <summary>초원 풀밭의 짙고 무성한 자리.</summary>
        GrassLush,

        /// <summary>초원 풀밭의 마른 자리.</summary>
        GrassDry,

        /// <summary>숲 바닥의 이끼 낀 자리.</summary>
        ForestMoss,

        /// <summary>숲 바닥의 낙엽 쌓인 자리.</summary>
        ForestLitter,

        /// <summary>균사 바닥의 하얗게 핀 자리.</summary>
        MyceliumPale,

        /// <summary>균사 바닥의 썩어 짙은 자리.</summary>
        MyceliumDark,
    }
}
