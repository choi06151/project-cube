using System;
using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 초원·숲의 작은 연못(디렉터 결정 2026-12-12: "가끔 있으면 좋겠다"). 걸어 들어갈 수 있는 얕은 물이라 호수 얕은 물가와 같은 규칙만 받는다.
    /// 평평한 곳에만 고이고 수레길을 막지 않으며, 물이 둑 밖으로 넘치지 않는다. 개수·크기 문턱은 PROVISIONAL(확정 아님)이다.
    /// </summary>
    public class PondTests
    {
        private const int Step = 2;

        private static readonly int[] Seeds = { 1, 12345, 777 };

        private static readonly BiomeKind[] FaceSet =
        {
            BiomeKind.Grass, BiomeKind.Forest, BiomeKind.Snow, BiomeKind.Ice, BiomeKind.Volcano, BiomeKind.Lake,
        };

        private static readonly Dictionary<int, TerrainField> Fields = new();

        [OneTimeTearDown]
        public void ReleaseFields()
        {
            Fields.Clear();
        }

        [Test]
        public void Ponds_AppearSometimes_OnGrassAndForest(
            [ValueSource(nameof(Seeds))] int seed,
            [Values(BiomeKind.Grass, BiomeKind.Forest)] BiomeKind biome)
        {
            TerrainField field = FieldOf(seed);
            List<List<(int U, int V)>> ponds = PondsOn(field, FaceOf(field, biome), out int samples);
            int water = 0;
            foreach (List<(int U, int V)> pond in ponds)
            {
                water += pond.Count;
            }

            // 슬롯 9개짜리 면에 몇 개. 연못이 바닥을 차지하지는 않는다.
            Assert.That(ponds.Count, Is.InRange(4, 24), $"시드 {seed} {biome}: 연못 수");
            Assert.That(water / (double)samples, Is.LessThan(0.03), $"시드 {seed} {biome}: 물이 너무 넓다");
        }

        [Test]
        public void Ponds_AreSmallAndShallow([ValueSource(nameof(Seeds))] int seed)
        {
            TerrainField field = FieldOf(seed);
            foreach (BiomeKind biome in new[] { BiomeKind.Grass, BiomeKind.Forest })
            {
                foreach (List<(int U, int V)> pond in PondsOn(field, FaceOf(field, biome), out _))
                {
                    // 표본은 두 칸 간격이라 한 표본이 4칸이다. 반지름 7~14칸 원은 약 40~160 표본.
                    Assert.That(pond.Count, Is.InRange(12, 260), $"시드 {seed} {biome}: 연못 크기 {pond[0]}");
                    foreach ((int u, int v) in pond)
                    {
                        Int3 cell = CellOn(field, FaceOf(field, biome), u, v);
                        Assert.That(field.WaterDepthAt(cell), Is.InRange(1, 2), $"얕은 물이어야 한다 {cell}");
                        Assert.AreEqual(SurfaceZone.ShallowWater, field.ZoneAt(cell), $"구역 {cell}");
                    }
                }
            }
        }

        [Test]
        public void PondWater_IsFlat_AndBanksHoldIt([ValueSource(nameof(Seeds))] int seed)
        {
            TerrainField field = FieldOf(seed);
            foreach (BiomeKind biome in new[] { BiomeKind.Grass, BiomeKind.Forest })
            {
                int face = FaceOf(field, biome);
                foreach (List<(int U, int V)> pond in PondsOn(field, face, out _))
                {
                    int level = field.ElevationAt(CellOn(field, face, pond[0].U, pond[0].V));
                    foreach ((int u, int v) in pond)
                    {
                        Assert.AreEqual(level, field.ElevationAt(CellOn(field, face, u, v)), $"시드 {seed} {biome}: 수면이 평평하지 않다 ({u},{v})");
                        for (int i = 0; i < 4; i++)
                        {
                            int nu = u + (i == 0 ? 1 : i == 1 ? -1 : 0);
                            int nv = v + (i == 2 ? 1 : i == 3 ? -1 : 0);
                            Int3 near = CellOn(field, face, nu, nv);
                            if (field.WaterDepthAt(near) == 0)
                            {
                                Assert.That(field.ElevationAt(near), Is.GreaterThanOrEqualTo(level), $"시드 {seed} {biome}: 물이 넘친다 ({nu},{nv})");
                            }
                        }
                    }
                }
            }
        }

        [Test]
        public void Ponds_KeepOffCartPaths([ValueSource(nameof(Seeds))] int seed)
        {
            TerrainField field = FieldOf(seed);
            int face = FaceOf(field, BiomeKind.Grass);
            foreach (List<(int U, int V)> pond in PondsOn(field, face, out _))
            {
                foreach ((int u, int v) in pond)
                {
                    for (int du = -4; du <= 4; du += 2)
                    {
                        for (int dv = -4; dv <= 4; dv += 2)
                        {
                            Assert.AreNotEqual(SurfaceZone.CartPath, field.ZoneAt(CellOn(field, face, u + du, v + dv)), $"시드 {seed}: 수레길 곁 연못 ({u},{v})");
                        }
                    }
                }
            }
        }

        [Test]
        public void OtherDryBiomes_HaveNoPonds([ValueSource(nameof(Seeds))] int seed)
        {
            TerrainField field = FieldOf(seed);
            foreach (BiomeKind biome in new[] { BiomeKind.Snow, BiomeKind.Ice, BiomeKind.Volcano })
            {
                Assert.AreEqual(0, PondsOn(field, FaceOf(field, biome), out _).Count, $"시드 {seed} {biome}");
            }
        }

        [Test]
        public void Ponds_AreTheSameForTheSameSeed()
        {
            TerrainField first = FieldOf(777);
            var second = new TerrainField(777, SlotScale.DefaultSlotCells, BiomeMap.ForSeed(777, FaceSet));
            int face = FaceOf(first, BiomeKind.Grass);
            for (int u = 0; u < first.WorldSize; u += 5)
            {
                for (int v = 0; v < first.WorldSize; v += 5)
                {
                    Int3 cell = CellOn(first, face, u, v);
                    Assert.AreEqual(first.WaterDepthAt(cell), second.WaterDepthAt(cell), $"{cell}");
                }
            }
        }

        // 두 칸 간격 표본에서 이어진 물 덩어리(4방향). 면 가장자리 띠는 옆 면과 섞이므로 뺀다.
        private static List<List<(int U, int V)>> PondsOn(TerrainField field, int face, out int samples)
        {
            int margin = field.WorldSize / 24;
            int size = (field.WorldSize - (2 * margin)) / Step;
            var wet = new bool[size, size];
            samples = size * size;
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    wet[i, j] = field.WaterDepthAt(CellOn(field, face, margin + (i * Step), margin + (j * Step))) > 0;
                }
            }

            var ponds = new List<List<(int U, int V)>>();
            var seen = new bool[size, size];
            var stack = new Stack<(int I, int J)>();
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    if (!wet[i, j] || seen[i, j])
                    {
                        continue;
                    }

                    var pond = new List<(int U, int V)>();
                    seen[i, j] = true;
                    stack.Push((i, j));
                    while (stack.Count > 0)
                    {
                        (int ci, int cj) = stack.Pop();
                        pond.Add((margin + (ci * Step), margin + (cj * Step)));
                        foreach ((int ni, int nj) in new[] { (ci + 1, cj), (ci - 1, cj), (ci, cj + 1), (ci, cj - 1) })
                        {
                            if (ni >= 0 && nj >= 0 && ni < size && nj < size && wet[ni, nj] && !seen[ni, nj])
                            {
                                seen[ni, nj] = true;
                                stack.Push((ni, nj));
                            }
                        }
                    }

                    ponds.Add(pond);
                }
            }

            return ponds;
        }

        private static TerrainField FieldOf(int seed)
        {
            if (!Fields.TryGetValue(seed, out TerrainField field))
            {
                field = new TerrainField(seed, SlotScale.DefaultSlotCells, BiomeMap.ForSeed(seed, FaceSet));
                Fields[seed] = field;
            }

            return field;
        }

        private static int FaceOf(TerrainField field, BiomeKind biome)
        {
            for (int face = 0; face < FaceSlots.FaceCount; face++)
            {
                if (field.Biomes.FaceBiomes[face] == biome)
                {
                    return face;
                }
            }

            throw new InvalidOperationException($"{biome} 면이 없다");
        }

        // 면 좌표 (u, v): 면 축 다음 축이 u, 그다음 축이 v 다(TerrainField 의 면 좌표와 같다).
        private static Int3 CellOn(TerrainField field, int face, int u, int v)
        {
            int along = (face % 2) == 0 ? 0 : field.WorldSize - 1;
            u = Math.Max(0, Math.Min(field.WorldSize - 1, u));
            v = Math.Max(0, Math.Min(field.WorldSize - 1, v));
            switch (face / 2)
            {
                case 0: return new Int3(along, u, v);
                case 1: return new Int3(v, along, u);
                default: return new Int3(u, v, along);
            }
        }
    }
}
