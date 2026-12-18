using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>복셀 고체 판정의 고립 복셀 정리: 본체와 이어지지 않은 작은 덩어리만 지우고 본체·동굴 천장은 그대로 둔다.</summary>
    public class VoxelOrphanTests
    {
        private const int Seed = 12345;
        private const int SlotCells = 132;

        // 2026-12-18 분석(시드 12345, 슬롯 132): 모서리 둥근 띠의 지표 경계에 한 칸짜리 고립 복셀이 있다.
        private static readonly Int3 KnownOrphan = new Int3(373, 369, 82);

        private static DetailSurface Create(Int3 normal)
        {
            BiomeMap map = BiomeMap.ForSeed(Seed, (BiomeKind[])System.Enum.GetValues(typeof(BiomeKind)));
            var terrain = new TerrainField(Seed, SlotCells, map);
            return new DetailSurface(terrain, CubePlacement.CreateInitial(), normal, 1);
        }

        [Test]
        public void KnownOrphan_IsSolidInRaw_ButClearedInCleanedRead()
        {
            DetailSurface surface = Create(new Int3(0, 1, 0));
            Assert.IsTrue(surface.IsSolidWorldCellRaw(KnownOrphan), "분석에서 찾은 고립 복셀이 원본에 있어야 한다");
            Assert.IsFalse(surface.IsSolidWorldCell(KnownOrphan));
        }

        [Test]
        public void CleanedRead_LeavesNoSmallFloatingComponent_InWindowAroundKnownOrphan()
        {
            DetailSurface surface = Create(new Int3(0, 1, 0));
            const int R = 24;
            int side = (2 * R) + 1;
            Int3 c = KnownOrphan;
            bool Solid(int x, int y, int z) => surface.IsSolidWorldCell(new Int3(c.X - R + x, c.Y - R + y, c.Z - R + z));
            var seen = new bool[side * side * side];
            int Idx(int x, int y, int z) => (((x * side) + y) * side) + z;
            var stack = new Stack<(int, int, int)>();
            int floating = 0;
            for (int x = 0; x < side; x++)
            {
                for (int y = 0; y < side; y++)
                {
                    for (int z = 0; z < side; z++)
                    {
                        if (seen[Idx(x, y, z)] || !Solid(x, y, z))
                        {
                            continue;
                        }

                        int size = 0;
                        bool touchesBorder = false;
                        seen[Idx(x, y, z)] = true;
                        stack.Push((x, y, z));
                        while (stack.Count > 0)
                        {
                            (int a, int b, int d) = stack.Pop();
                            size++;
                            touchesBorder |= a == 0 || b == 0 || d == 0 || a == side - 1 || b == side - 1 || d == side - 1;
                            foreach ((int dx, int dy, int dz) in new[] { (1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1) })
                            {
                                int na = a + dx;
                                int nb = b + dy;
                                int nd = d + dz;
                                if ((uint)na >= side || (uint)nb >= side || (uint)nd >= side || seen[Idx(na, nb, nd)] || !Solid(na, nb, nd))
                                {
                                    continue;
                                }

                                seen[Idx(na, nb, nd)] = true;
                                stack.Push((na, nb, nd));
                            }
                        }

                        if (!touchesBorder)
                        {
                            floating++;
                        }
                    }
                }
            }

            Assert.AreEqual(0, floating, "창 안에 본체와 떨어진 덩어리가 남으면 안 된다");
        }

        [Test]
        public void CleanedRead_ChangesOnlyAFewCells_NotTheBody()
        {
            DetailSurface surface = Create(new Int3(0, 1, 0));
            int removed = 0;
            int solid = 0;
            for (int x = 300; x < 396; x += 1)
            {
                for (int y = 330; y < 396; y++)
                {
                    for (int z = 40; z < 130; z += 2)
                    {
                        var cell = new Int3(x, y, z);
                        bool raw = surface.IsSolidWorldCellRaw(cell);
                        solid += raw ? 1 : 0;
                        removed += raw && !surface.IsSolidWorldCell(cell) ? 1 : 0;
                    }
                }
            }

            Assert.Greater(solid, 10000);
            Assert.Less(removed, 40, "정리가 본체를 깎으면 안 된다");
        }

        [Test]
        public void CleanedRead_IsDeterministic_AndOnlyRemovesNeverAdds()
        {
            DetailSurface a = Create(new Int3(0, 1, 0));
            DetailSurface b = Create(new Int3(1, 0, 0));
            for (int x = 360; x < 390; x++)
            {
                for (int y = 360; y < 385; y++)
                {
                    for (int z = 70; z < 95; z++)
                    {
                        var cell = new Int3(x, y, z);
                        bool cleanedA = a.IsSolidWorldCell(cell);
                        Assert.AreEqual(cleanedA, b.IsSolidWorldCell(cell), "면과 무관하게 같은 결과여야 한다");
                        Assert.IsTrue(!cleanedA || a.IsSolidWorldCellRaw(cell), "정리는 고체를 더하지 않는다");
                    }
                }
            }
        }
    }
}
