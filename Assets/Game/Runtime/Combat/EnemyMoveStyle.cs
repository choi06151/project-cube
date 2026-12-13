namespace CUBE.Combat
{
    /// <summary>일반 적이 쓰는 이동 방식.</summary>
    public enum EnemyMoveStyle
    {
        /// <summary>땅에 붙어 걷거나 미끄러진다.</summary>
        Glide,

        /// <summary>폴짝폴짝 뛴다.</summary>
        Hop,

        /// <summary>뿌리 박혀 움직이지 않는다.</summary>
        Rooted,
    }
}
