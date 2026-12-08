using System;

namespace CUBE.World
{
    /// <summary>
    /// 시드로 연속된 원본 지형(높이장)을 만든다.
    /// </summary>
    public static class TerrainGenerator
    {
        // PROVISIONAL(확정 아님): 인접 셀 사이 높이 차의 허용 상한. 시험용 임시값이며 PRD 확정 사항이 아니다.
        public const float MaxHeightStepPerCell = 1.0f;

        // PROVISIONAL(확정 아님): 노이즈 종류(단일 옥타브 값 노이즈), 최대 높이, 격자 주기. 시험용 임시값이다.
        private const float Amplitude = 8f;
        private const int LatticePeriod = 16;

        /// <summary>
        /// 같은 시드와 크기에서 항상 같은 높이장을 만든다. 슬롯 경계를 모르는 하나의 연속 함수로 샘플링한다.
        /// </summary>
        public static HeightField Generate(int seed, int width, int depth)
        {
            var field = new HeightField(width, depth);
            for (int z = 0; z < depth; z++)
            {
                for (int x = 0; x < width; x++)
                {
                    field[x, z] = Sample(seed, x, z);
                }
            }

            return field;
        }

        private static float Sample(int seed, int x, int z)
        {
            int cellX = FloorDiv(x, LatticePeriod);
            int cellZ = FloorDiv(z, LatticePeriod);
            float tx = Smooth((x - (cellX * LatticePeriod)) / (float)LatticePeriod);
            float tz = Smooth((z - (cellZ * LatticePeriod)) / (float)LatticePeriod);

            float h00 = Lattice(seed, cellX, cellZ);
            float h10 = Lattice(seed, cellX + 1, cellZ);
            float h01 = Lattice(seed, cellX, cellZ + 1);
            float h11 = Lattice(seed, cellX + 1, cellZ + 1);

            float bottom = h00 + ((h10 - h00) * tx);
            float top = h01 + ((h11 - h01) * tx);
            return (bottom + ((top - bottom) * tz)) * Amplitude;
        }

        private static float Smooth(float t)
        {
            return t * t * (3f - (2f * t));
        }

        private static int FloorDiv(int value, int divisor)
        {
            int quotient = value / divisor;
            return (value % divisor != 0 && value < 0) ? quotient - 1 : quotient;
        }

        // 격자점 해시 → [0, 1). 시드·좌표만 입력이므로 결정적이다.
        private static float Lattice(int seed, int x, int z)
        {
            unchecked
            {
                uint hash = (uint)seed;
                hash ^= (uint)x * 0x9E3779B1u;
                hash = ((hash << 13) | (hash >> 19)) * 0x85EBCA6Bu;
                hash ^= (uint)z * 0xC2B2AE35u;
                hash ^= hash >> 16;
                hash *= 0x85EBCA6Bu;
                hash ^= hash >> 13;
                return (hash & 0xFFFFFFu) / (float)0x1000000;
            }
        }
    }
}
