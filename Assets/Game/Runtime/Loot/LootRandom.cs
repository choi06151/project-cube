namespace CUBE.Loot
{
    /// <summary>
    /// (시드, 문자열 키)에서 만드는 결정적 난수. 플랫폼과 .NET 구현에 따라 달라지지 않도록 직접 만든 정수 해시를 쓴다
    /// (<c>System.Random</c>·<c>string.GetHashCode</c> 는 쓰지 않는다).
    /// </summary>
    internal struct LootRandom
    {
        private uint _state;

        public LootRandom(int seed, string key, uint salt)
        {
            uint hash = 2166136261u;
            foreach (char c in key)
            {
                hash = unchecked((hash ^ c) * 16777619u);
            }

            _state = unchecked(hash ^ ((uint)seed * 2654435761u) ^ (salt * 40503u));
        }

        /// <summary>0 이상 <paramref name="bound"/> 미만의 정수.</summary>
        public int Next(int bound)
        {
            unchecked
            {
                _state += 0x9E3779B9u;
                uint z = _state;
                z = (z ^ (z >> 16)) * 0x85EBCA6Bu;
                z = (z ^ (z >> 13)) * 0xC2B2AE35u;
                z ^= z >> 16;
                return (int)(z % (uint)bound);
            }
        }
    }
}
