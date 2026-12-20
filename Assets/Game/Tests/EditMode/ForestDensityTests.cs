using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>숲 퀄리티 업(2026-12-20): 군락 밖이 휑하지 않아야 한다. 공터는 규칙대로 비운다.</summary>
    public sealed class ForestDensityTests
    {
        private const int Spacing = 6;
        private const int Window = 6; // 한 창 = 6x6 표본(216칸 사방)

        // PROVISIONAL(확정 아님): 가장 성긴 4분의 1 창의 나무 비율 하한.
        private const double SparseQuartileFloor = 0.60;

        [TestCase(12345)]
        [TestCase(777)]
        [TestCase(31337)]
        public void Forest_SparsestQuartileOfWindows_StillHasTrees_AndClearingsStayEmpty(int seed)
        {
            var scatter = new DetailScatter(seed);
            const int Count = 360 / Spacing;
            var densities = new List<double>();

            for (int wx = 0; wx + Window <= Count; wx += Window)
            {
                for (int wz = 0; wz + Window <= Count; wz += Window)
                {
                    int open = 0;
                    int trees = 0;
                    for (int x = wx; x < wx + Window; x++)
                    {
                        for (int z = wz; z < wz + Window; z++)
                        {
                            var source = new Int3(x * Spacing, 1187, z * Spacing);
                            bool clearing = scatter.IsForestClearing(source);
                            TreeKind tree = scatter.TreeAt(source, BiomeKind.Forest);
                            if (clearing)
                            {
                                Assert.AreEqual(TreeKind.None, tree, "공터 안에는 나무가 서지 않는다");
                                continue;
                            }

                            open++;
                            if (tree != TreeKind.None)
                            {
                                trees++;
                            }
                        }
                    }

                    if (open >= 20)
                    {
                        densities.Add(trees / (double)open);
                    }
                }
            }

            Assert.GreaterOrEqual(densities.Count, 6, "표본 창이 너무 적다");
            densities.Sort();
            double quartile = densities[densities.Count / 4];
            Assert.GreaterOrEqual(quartile, SparseQuartileFloor, $"시드 {seed}: 가장 성긴 4분위 창의 나무 비율 {quartile:P0}");
        }
    }
}
