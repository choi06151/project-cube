using System;

namespace CUBE.World
{
    /// <summary>
    /// 면마다 플레이어가 밝힌 칸(미니맵 밝히기, 디렉터 요청 2026-12-14). 칸 = 면 좌표 <c>cellSize</c> 블록 정사각형이고,
    /// 칸 가운데가 반경 안에 들면 밝혀진다. 한 번 밝혀진 칸은 <see cref="Clear"/> 전까지 계속 밝다.
    /// </summary>
    public sealed class ExplorationReveal
    {
        private readonly bool[][] _revealed;
        private readonly int[] _counts;
        private readonly int[] _versions;
        private readonly int _cellSize;

        public ExplorationReveal(int faceWidth, int cellSize)
        {
            if (faceWidth <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(faceWidth));
            }

            if (cellSize <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cellSize));
            }

            _cellSize = cellSize;
            CellsPerSide = Math.Max(1, faceWidth / cellSize);
            _revealed = new bool[FaceSlots.FaceCount][];
            _counts = new int[FaceSlots.FaceCount];
            _versions = new int[FaceSlots.FaceCount];
            for (int face = 0; face < FaceSlots.FaceCount; face++)
            {
                _revealed[face] = new bool[CellsPerSide * CellsPerSide];
            }
        }

        /// <summary>면 한 변의 칸 수.</summary>
        public int CellsPerSide { get; }

        /// <summary>면 좌표 (u, v) 둘레 반경(블록) 안의 칸을 밝힌다. 면 밖 칸은 건너뛴다.</summary>
        public void Reveal(int face, float u, float v, float radius)
        {
            if ((uint)face >= FaceSlots.FaceCount || radius <= 0f)
            {
                return;
            }

            bool[] cells = _revealed[face];
            int reach = (int)Math.Ceiling(radius / _cellSize) + 1;
            int cu = (int)Math.Floor(u / _cellSize);
            int cv = (int)Math.Floor(v / _cellSize);
            float r2 = radius * radius;
            bool changed = false;
            for (int i = Math.Max(0, cu - reach); i <= Math.Min(CellsPerSide - 1, cu + reach); i++)
            {
                for (int j = Math.Max(0, cv - reach); j <= Math.Min(CellsPerSide - 1, cv + reach); j++)
                {
                    int index = (i * CellsPerSide) + j;
                    if (cells[index])
                    {
                        continue;
                    }

                    float du = ((i + 0.5f) * _cellSize) - u;
                    float dv = ((j + 0.5f) * _cellSize) - v;
                    if ((du * du) + (dv * dv) <= r2)
                    {
                        cells[index] = true;
                        _counts[face]++;
                        changed = true;
                    }
                }
            }

            if (changed)
            {
                _versions[face]++;
            }
        }

        /// <summary>칸이 밝혀졌는가. 면·칸 범위 밖은 false.</summary>
        public bool IsRevealed(int face, int cellU, int cellV)
        {
            return (uint)face < FaceSlots.FaceCount && (uint)cellU < CellsPerSide && (uint)cellV < CellsPerSide
                && _revealed[face][(cellU * CellsPerSide) + cellV];
        }

        /// <summary>면에서 밝혀진 칸 비율(0~1).</summary>
        public float RevealedFraction(int face)
        {
            return (uint)face < FaceSlots.FaceCount ? _counts[face] / (float)(CellsPerSide * CellsPerSide) : 0f;
        }

        /// <summary>면에 새 칸이 밝혀질 때마다 는다(미니맵 그림을 다시 만들 때 쓴다).</summary>
        public int Version(int face) => (uint)face < FaceSlots.FaceCount ? _versions[face] : 0;

        /// <summary>모두 잊는다(새 판).</summary>
        public void Clear()
        {
            for (int face = 0; face < FaceSlots.FaceCount; face++)
            {
                Array.Clear(_revealed[face], 0, _revealed[face].Length);
                _counts[face] = 0;
                _versions[face]++;
            }
        }
    }
}
