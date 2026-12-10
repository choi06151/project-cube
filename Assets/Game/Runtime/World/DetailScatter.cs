using System;

namespace CUBE.World
{
    /// <summary>확대 화면의 지대. 지형 높이와 별개로 땅 색·나무·장식 구성을 정한다.</summary>
    public enum Biome
    {
        Meadow,
        Forest,
        FlowerField,
        BoulderField,
        Autumn,
        Blossom,
    }

    /// <summary>한 열 바닥에 놓는 작은 장식.</summary>
    public enum Decoration
    {
        None,
        Flower,
        TallGrass,
        Mushroom,
        SmallStone,
        Boulder,
        Bush,
        Log,
    }

    /// <summary>나무 종류.</summary>
    public enum TreeKind
    {
        None,
        Round,
        Pine,
        Tall,
        Autumn,
        Blossom,
    }

    /// <summary>
    /// 확대 화면의 지대·장식 배치 규칙(순수 계산). 원본 지형 칸 좌표(<see cref="SlotCellMapper"/> 의 결과)를 받아서
    /// 슬롯을 돌려도 장식이 슬롯과 함께 움직인다. 큐브 화면과 장식까지 같을 필요는 없다(디렉터 결정 2026-12-09):
    /// 큐브는 큰 특징만 보이고 확대 화면이 더 다채롭다.
    /// </summary>
    public sealed class DetailScatter
    {
        // PROVISIONAL(확정 아님): 지대 크기·확률은 모두 시험용 임시값이다.
        private const int RegionSize = 48;
        private const int SaltRegion = 101;
        private const int SaltBiome = 102;
        private const int SaltTree = 103;
        private const int SaltTreeKind = 104;
        private const int SaltDecoration = 105;
        private const int SaltCluster = 106;
        private const int SaltForestClearing = 107;
        private const int SaltForestGrove = 108;

        // PROVISIONAL(확정 아님): 숲 공터·군락 주기(원본 칸)와 확률(%).
        private const int ForestClearingPeriod = 36;
        private const int ForestGrovePeriod = 16;
        private const int ForestClearingThreshold = 340; // 0..999 중 하위 약 22% 부근이 공터
        private const int ForestGroveThreshold = 520;    // 상위 군락은 밀집 배치

        // PROVISIONAL(확정 아님): 장식 무리. 패치(한 변 ClusterPatch 칸) 중 ClusterPercent% 에만 장식이 3.3배로 몰리고 나머지는 0.3배다.
        private const int ClusterPatch = 7;
        private const int ClusterPercent = 25;

        // 지대별 나무 확률(%).
        private static readonly int[] TreePercent = { 10, 85, 6, 4, 60, 60 };

        // 지대(행) × 장식(열: None 제외 Flower~Log)의 확률(1/1000).
        private static readonly int[][] DecorationPermille =
        {
            // Flower TallGrass Mushroom SmallStone Boulder Bush Log
            new[] { 50, 80, 0, 6, 0, 8, 0 },     // Meadow
            new[] { 6, 30, 25, 5, 0, 20, 6 },    // Forest
            new[] { 300, 40, 0, 0, 0, 4, 0 },    // FlowerField
            new[] { 6, 20, 0, 70, 18, 0, 0 },    // BoulderField
            new[] { 0, 40, 10, 8, 0, 15, 8 },    // Autumn
            new[] { 60, 50, 0, 0, 0, 12, 0 },    // Blossom
        };

        private readonly int _seed;

        /// <param name="seed">월드 시드.</param>
        public DetailScatter(int seed)
        {
            _seed = seed;
        }

        /// <summary>원본 지형 칸이 속한 지대. 큰 덩어리(약 <c>RegionSize</c> 칸)로 나뉜다.</summary>
        public Biome BiomeAt(Int3 source)
        {
            int cellX = FloorDiv(source.X, RegionSize);
            int cellY = FloorDiv(source.Y, RegionSize);
            int cellZ = FloorDiv(source.Z, RegionSize);
            long best = long.MaxValue;
            int bestBiome = 0;
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dz = -1; dz <= 1; dz++)
                    {
                        int gx = cellX + dx;
                        int gy = cellY + dy;
                        int gz = cellZ + dz;
                        long px = ((long)gx * RegionSize) + (Hash(gx, gy, gz, SaltRegion) % RegionSize);
                        long py = ((long)gy * RegionSize) + (Hash(gx, gy, gz, SaltRegion + 7) % RegionSize);
                        long pz = ((long)gz * RegionSize) + (Hash(gx, gy, gz, SaltRegion + 13) % RegionSize);
                        long distance = ((px - source.X) * (px - source.X)) + ((py - source.Y) * (py - source.Y)) + ((pz - source.Z) * (pz - source.Z));
                        if (distance < best)
                        {
                            best = distance;
                            bestBiome = Hash(gx, gy, gz, SaltBiome) % TreePercent.Length;
                        }
                    }
                }
            }

            return (Biome)bestBiome;
        }

        /// <summary>그 지대에서 나무가 설 확률(%).</summary>
        public int TreeChancePercent(Biome biome)
        {
            return TreePercent[(int)biome];
        }

        /// <summary>그 지대에서 그 장식이 한 열에 놓일 확률(1/1000).</summary>
        public int DecorationChancePermille(Biome biome, Decoration kind)
        {
            return kind == Decoration.None ? 0 : DecorationPermille[(int)biome][(int)kind - 1];
        }

        /// <summary>숲 군계에서 간헐적인 공터 구역인가(원본 좌표 기반 → 회전 시 함께 이동). PROVISIONAL.</summary>
        public bool IsForestClearing(Int3 source)
        {
            return SmoothNoise1000(source, ForestClearingPeriod, SaltForestClearing) < ForestClearingThreshold;
        }

        /// <summary>실제 9군계(<see cref="BiomeKind"/>) 기준 나무 배치. 숲은 군락을 이루며 공터를 남기고, 초원은 드물게 배치한다. PROVISIONAL.</summary>
        public TreeKind TreeAt(Int3 source, BiomeKind slotBiome)
        {
            int chance;
            switch (slotBiome)
            {
                case BiomeKind.Forest:
                    if (IsForestClearing(source))
                    {
                        return TreeKind.None;
                    }

                    bool inGrove = SmoothNoise1000(source, ForestGrovePeriod, SaltForestGrove) >= ForestGroveThreshold;
                    chance = inGrove ? 84 : 36;
                    break;
                case BiomeKind.Grass:
                    chance = 5;
                    break;
                case BiomeKind.Lake:
                    chance = 7;
                    break;
                case BiomeKind.Snow:
                    chance = 9;
                    break;
                default:
                    return TreeKind.None;
            }

            if (Hash(source.X, source.Y, source.Z, SaltTree) % 100 >= chance)
            {
                return TreeKind.None;
            }

            int roll = Hash(source.X, source.Y, source.Z, SaltTreeKind) % 100;
            return slotBiome switch
            {
                BiomeKind.Forest => roll < 45 ? TreeKind.Pine : roll < 80 ? TreeKind.Round : TreeKind.Tall,
                BiomeKind.Snow => TreeKind.Pine,
                BiomeKind.Lake => roll < 65 ? TreeKind.Round : TreeKind.Pine,
                _ => roll < 70 ? TreeKind.Round : TreeKind.Tall,
            };
        }

        // 0..999 부드러운 3D 값 노이즈(공터·나무 군락 밀도용).
        private int SmoothNoise1000(Int3 source, int period, int salt)
        {
            int gx = FloorDiv(source.X, period);
            int gy = FloorDiv(source.Y, period);
            int gz = FloorDiv(source.Z, period);
            double tx = (source.X - (gx * period)) / (double)period;
            double ty = (source.Y - (gy * period)) / (double)period;
            double tz = (source.Z - (gz * period)) / (double)period;
            double sx = tx * tx * (3.0 - (2.0 * tx));
            double sy = ty * ty * (3.0 - (2.0 * ty));
            double sz = tz * tz * (3.0 - (2.0 * tz));

            double c000 = Hash(gx, gy, gz, salt) % 1000;
            double c100 = Hash(gx + 1, gy, gz, salt) % 1000;
            double c010 = Hash(gx, gy + 1, gz, salt) % 1000;
            double c110 = Hash(gx + 1, gy + 1, gz, salt) % 1000;
            double c001 = Hash(gx, gy, gz + 1, salt) % 1000;
            double c101 = Hash(gx + 1, gy, gz + 1, salt) % 1000;
            double c011 = Hash(gx, gy + 1, gz + 1, salt) % 1000;
            double c111 = Hash(gx + 1, gy + 1, gz + 1, salt) % 1000;

            double x00 = c000 + ((c100 - c000) * sx);
            double x10 = c010 + ((c110 - c010) * sx);
            double x01 = c001 + ((c101 - c001) * sx);
            double x11 = c011 + ((c111 - c011) * sx);
            double y0 = x00 + ((x10 - x00) * sy);
            double y1 = x01 + ((x11 - x01) * sy);
            return (int)Math.Round(y0 + ((y1 - y0) * sz));
        }

        /// <summary>나무 자리 후보 열(<paramref name="source"/>)에 서는 나무 종류. 안 서면 None.</summary>
        public TreeKind TreeAt(Int3 source, Biome biome)
        {
            if (Hash(source.X, source.Y, source.Z, SaltTree) % 100 >= TreePercent[(int)biome])
            {
                return TreeKind.None;
            }

            int roll = Hash(source.X, source.Y, source.Z, SaltTreeKind) % 100;
            switch (biome)
            {
                case Biome.Forest:
                    return roll < 50 ? TreeKind.Pine : roll < 80 ? TreeKind.Round : TreeKind.Tall;
                case Biome.Meadow:
                    return roll < 70 ? TreeKind.Round : TreeKind.Tall;
                case Biome.BoulderField:
                    return TreeKind.Pine;
                case Biome.Autumn:
                    return roll < 80 ? TreeKind.Autumn : TreeKind.Tall;
                case Biome.Blossom:
                    return TreeKind.Blossom;
                default:
                    return TreeKind.Round;
            }
        }

        /// <summary>한 열 바닥에 놓는 장식. 없으면 None.</summary>
        public Decoration DecorationAt(Int3 source, Biome biome)
        {
            int roll = Hash(source.X, source.Y, source.Z, SaltDecoration) % 1000;
            roll = InCluster(source) ? roll * 10 / 33 : roll * 10 / 3;
            int[] table = DecorationPermille[(int)biome];
            int accumulated = 0;
            for (int i = 0; i < table.Length; i++)
            {
                accumulated += table[i];
                if (roll < accumulated)
                {
                    return (Decoration)(i + 1);
                }
            }

            return Decoration.None;
        }

        // 장식이 몰리는 패치인가. 패치는 세 좌표를 ClusterPatch 칸 단위로 나눈 덩어리다.
        private bool InCluster(Int3 source)
        {
            return Hash(FloorDiv(source.X, ClusterPatch), FloorDiv(source.Y, ClusterPatch), FloorDiv(source.Z, ClusterPatch), SaltCluster) % 100 < ClusterPercent;
        }

        private static int FloorDiv(int value, int divisor)
        {
            int quotient = value / divisor;
            return (value % divisor != 0 && value < 0) ? quotient - 1 : quotient;
        }

        private int Hash(int x, int y, int z, int salt)
        {
            unchecked
            {
                uint hash = (uint)_seed ^ ((uint)salt * 0x27D4EB2Fu);
                hash ^= (uint)x * 0x9E3779B1u;
                hash = ((hash << 13) | (hash >> 19)) * 0x85EBCA6Bu;
                hash ^= (uint)y * 0xC2B2AE35u;
                hash = ((hash << 15) | (hash >> 17)) * 0x165667B1u;
                hash ^= (uint)z * 0xD3A2646Cu;
                hash ^= hash >> 16;
                hash *= 0x85EBCA6Bu;
                hash ^= hash >> 13;
                return (int)(hash & 0x7fffffffu);
            }
        }
    }
}
