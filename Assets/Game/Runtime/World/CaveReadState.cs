namespace CUBE.World
{
    /// <summary>
    /// 청크 메시가 굴 속 실제 복셀을 읽는지 가르는 값. 청크를 다시 만들지 정하는 서명과 메시 입력이 같은 함수를 쓰게 해서
    /// "서명이 같으면 입력도 같다"가 구성으로 보장된다.
    /// 단면이 켜져도 가까운 청크만 입력이 달라지므로, 먼 청크는 단면 유무와 상관없이 같은 값(<see cref="Surface"/>)이다.
    /// (T0 실측: 단면 토글마다 서명 144개가 바뀌었지만 메시 내용 변경은 0 이었다.)
    /// </summary>
    public static class CaveReadState
    {
        /// <summary>지표만 읽는다(단면 없음, 또는 먼 청크).</summary>
        public const int Surface = 0;

        /// <summary>굴 속 실제 복셀을 읽는다(단면이 있고 플레이어 가까운 청크).</summary>
        public const int CaveVoxels = 2;

        /// <summary>청크 (<paramref name="chunkU"/>, <paramref name="chunkV"/>)의 읽기 상태.</summary>
        public static int Of(CaveCutaway cutaway, int chunkU, int chunkV, int chunkSize)
        {
            return ReadsCaveVoxels(cutaway, chunkU, chunkV, chunkSize) ? CaveVoxels : Surface;
        }

        /// <summary>청크가 굴 속 복셀을 읽어 그려야 하는가.</summary>
        public static bool ReadsCaveVoxels(CaveCutaway cutaway, int chunkU, int chunkV, int chunkSize)
        {
            return cutaway != null && cutaway.IsNearChunk(chunkU, chunkV, chunkSize);
        }
    }
}
