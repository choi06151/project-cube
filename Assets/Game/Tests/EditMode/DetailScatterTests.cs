using System;
using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 확대 화면의 지대(숲·꽃밭·바위밭·단풍·벚꽃·초원)와 장식 배치 규칙(<see cref="DetailScatter"/>).
    /// 큐브와 확대 화면이 장식까지 같을 필요는 없다(디렉터 결정 2026-12-09): 확대 화면이 더 다채롭다.
    /// </summary>
    public class DetailScatterTests
    {
        private const int Size = 264;

        private static IEnumerable<Int3> Columns(int step)
        {
            for (int u = 0; u < Size; u += step)
            {
                for (int v = 0; v < Size; v += step)
                {
                    yield return new Int3(u, Size - 1, v);
                }
            }
        }

        [Test]
        public void SameSeed_GivesSameBiomesAndDecorations()
        {
            var a = new DetailScatter(12345);
            var b = new DetailScatter(12345);
            foreach (Int3 cell in Columns(7))
            {
                Biome biome = a.BiomeAt(cell);
                Assert.AreEqual(biome, b.BiomeAt(cell));
                Assert.AreEqual(a.DecorationAt(cell, biome), b.DecorationAt(cell, biome));
                Assert.AreEqual(a.TreeAt(cell, biome), b.TreeAt(cell, biome));
            }
        }

        [Test]
        public void EveryBiome_AppearsInAReasonableShare()
        {
            foreach (int seed in new[] { 12345, 1, 777 })
            {
                var scatter = new DetailScatter(seed);
                var counts = new int[Enum.GetValues(typeof(Biome)).Length];
                int total = 0;
                foreach (Int3 cell in Columns(3))
                {
                    counts[(int)scatter.BiomeAt(cell)]++;
                    total++;
                }

                for (int i = 0; i < counts.Length; i++)
                {
                    Assert.That(counts[i] / (double)total, Is.InRange(0.03, 0.40), $"seed {seed} {(Biome)i}");
                }
            }
        }

        [Test]
        public void Biomes_FormLargeRegions_NotNoise()
        {
            var scatter = new DetailScatter(12345);
            int same = 0;
            int pairs = 0;
            for (int u = 0; u < Size - 1; u++)
            {
                for (int v = 0; v < Size - 1; v += 5)
                {
                    pairs++;
                    same += scatter.BiomeAt(new Int3(u, Size - 1, v)) == scatter.BiomeAt(new Int3(u + 1, Size - 1, v)) ? 1 : 0;
                }
            }

            Assert.That(same / (double)pairs, Is.GreaterThanOrEqualTo(0.95), "이웃 열이 같은 지대여야 한다(구역이 덩어리)");
        }

        [Test]
        public void Forest_HasMoreTrees_ThanMeadow_AndFlowerField_HasMoreFlowers()
        {
            var scatter = new DetailScatter(12345);
            Assert.Greater(scatter.TreeChancePercent(Biome.Forest), scatter.TreeChancePercent(Biome.Meadow) * 4);
            Assert.Greater(scatter.TreeChancePercent(Biome.Autumn), 40);
            Assert.Greater(scatter.TreeChancePercent(Biome.Blossom), 40);
            Assert.Greater(scatter.DecorationChancePermille(Biome.FlowerField, Decoration.Flower), scatter.DecorationChancePermille(Biome.Meadow, Decoration.Flower) * 3);
            Assert.Greater(scatter.DecorationChancePermille(Biome.BoulderField, Decoration.SmallStone), scatter.DecorationChancePermille(Biome.Meadow, Decoration.SmallStone) * 5);
            Assert.Greater(scatter.DecorationChancePermille(Biome.Forest, Decoration.Mushroom), 0);
        }

        [Test]
        public void ManyKinds_OfDecorationsAndTrees_ActuallyShowUp()
        {
            var scatter = new DetailScatter(12345);
            var decorations = new HashSet<Decoration>();
            var trees = new HashSet<TreeKind>();
            foreach (Int3 cell in Columns(1))
            {
                Biome biome = scatter.BiomeAt(cell);
                decorations.Add(scatter.DecorationAt(cell, biome));
                trees.Add(scatter.TreeAt(cell, biome));
            }

            foreach (Decoration kind in Enum.GetValues(typeof(Decoration)))
            {
                Assert.IsTrue(decorations.Contains(kind), $"{kind} 장식이 나오지 않는다");
            }

            foreach (TreeKind kind in Enum.GetValues(typeof(TreeKind)))
            {
                Assert.IsTrue(trees.Contains(kind), $"{kind} 나무가 나오지 않는다");
            }
        }

        [Test]
        public void DifferentSeeds_GiveDifferentLayouts()
        {
            var a = new DetailScatter(12345);
            var b = new DetailScatter(54321);
            int different = 0;
            foreach (Int3 cell in Columns(11))
            {
                different += a.BiomeAt(cell) != b.BiomeAt(cell) ? 1 : 0;
            }

            Assert.Greater(different, 20);
        }
    }
}
