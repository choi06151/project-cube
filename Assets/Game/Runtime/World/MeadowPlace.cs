namespace CUBE.World
{
    /// <summary>초원 바닥이 어떤 장소로 읽히는가. 나무·턱과의 거리(지형 조건)만으로 정한다.</summary>
    public enum MeadowPlace
    {
        /// <summary>열린 빈터: 짧은 잔디, 완만한 바닥색 변화. 이동·전투 공간이라 가장 비어 있다.</summary>
        Clearing,

        /// <summary>나무 밑동 둘레: 흙·낙엽, 드문 풀.</summary>
        TreeShade,

        /// <summary>낮은 턱의 아래쪽 평지: 긴 풀과 작은 돌 무리.</summary>
        LedgeFoot,
    }
}
