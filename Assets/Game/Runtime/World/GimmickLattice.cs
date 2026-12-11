namespace CUBE.World
{
    /// <summary>격자 칸 하나에 놓을 발밑 기믹 자리(증기 분기공·통나무·수정 기둥·말불버섯). 순수 계산.</summary>
    public readonly struct GimmickSite
    {
        public GimmickSite(float x, float z, float roll, float angleRadians)
        {
            X = x;
            Z = z;
            Roll = roll;
            AngleRadians = angleRadians;
        }

        /// <summary>칸 안 자리(상세 공간 X).</summary>
        public float X { get; }

        /// <summary>칸 안 자리(상세 공간 Z).</summary>
        public float Z { get; }

        /// <summary>0 이상 1 미만의 결정적 주사위(놓을지·종류 정하는 데 쓴다).</summary>
        public float Roll { get; }

        /// <summary>자리마다 정해진 방향(통나무 눕는 방향 등).</summary>
        public float AngleRadians { get; }
    }

    /// <summary>씨앗과 칸 번호만으로 칸마다 기믹 자리 하나를 정한다. 같은 입력은 항상 같은 자리다. PROVISIONAL(확정 아님): 간격.</summary>
    public static class GimmickLattice
    {
        /// <summary>격자 한 칸의 한 변 길이(상세 공간 단위).</summary>
        public const float Spacing = 9f;

        /// <summary>칸 가장자리에서 떨어뜨리는 여백(이웃 칸과 겹치지 않게).</summary>
        public const float Margin = 1.5f;

        public static GimmickSite SiteInCell(int seed, int cellX, int cellZ)
        {
            uint h = Mix(unchecked((uint)seed) ^ 0x9E3779B9u, unchecked((uint)cellX), unchecked((uint)cellZ));
            float span = Spacing - (2f * Margin);
            float x = (cellX * Spacing) + Margin + (Unit(h, 0) * span);
            float z = (cellZ * Spacing) + Margin + (Unit(h, 1) * span);
            return new GimmickSite(x, z, Unit(h, 2), Unit(h, 3) * 6.2831855f);
        }

        private static uint Mix(uint a, uint b, uint c)
        {
            unchecked
            {
                uint h = a;
                h = (h ^ b) * 0x85EBCA6Bu;
                h ^= h >> 13;
                h = (h ^ c) * 0xC2B2AE35u;
                h ^= h >> 16;
                return h;
            }
        }

        private static float Unit(uint hash, int salt)
        {
            unchecked
            {
                uint h = (hash + ((uint)salt * 0x27D4EB2Fu)) * 0x165667B1u;
                h ^= h >> 15;
                return (h & 0xFFFFFFu) / 16777216f;
            }
        }
    }
}
