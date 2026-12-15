namespace CUBE.Audio
{
    /// <summary>같은 재질의 변형 클립을 고른다. 바로 앞에 쓴 것은 다시 고르지 않는다.</summary>
    public static class FootstepVariant
    {
        /// <summary>
        /// 0..<paramref name="count"/>-1 중 하나. <paramref name="previous"/> 와 다르게(클립이 둘 이상일 때), <paramref name="roll"/>(0~1)로 고른다.
        /// 클립이 없으면 -1.
        /// </summary>
        public static int Pick(int previous, int count, double roll)
        {
            if (count <= 0)
            {
                return -1;
            }

            if (count == 1)
            {
                return 0;
            }

            bool hasPrevious = previous >= 0 && previous < count;
            int choices = hasPrevious ? count - 1 : count;
            int index = (int)(roll * choices);
            if (index >= choices)
            {
                index = choices - 1;
            }
            else if (index < 0)
            {
                index = 0;
            }

            return hasPrevious && index >= previous ? index + 1 : index;
        }
    }
}
