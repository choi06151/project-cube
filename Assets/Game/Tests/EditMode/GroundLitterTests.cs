using System;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 블록 단위로 깔리는 작은 바닥 장식(<see cref="GroundLitter"/>)의 배치 규칙: 결정성, 금지 구역, 군계별 종류, 밀도와 무리.
    /// </summary>
    public sealed class GroundLitterTests
    {
        private const int Size = 160;

        private static readonly BiomeKind[] Biomes = (BiomeKind[])Enum.GetValues(typeof(BiomeKind));

        private static SurfaceZone OpenZone(BiomeKind biome)
        {
            switch (biome)
            {
                case BiomeKind.Forest: return SurfaceZone.Grove;
                case BiomeKind.Snow: return SurfaceZone.PackedSnow;
                case BiomeKind.Ice: return SurfaceZone.FrostRim;
                case BiomeKind.Volcano: return SurfaceZone.Basalt;
                case BiomeKind.Lake: return SurfaceZone.Plain;
                case BiomeKind.Desert: return SurfaceZone.DuneWindward;
                case BiomeKind.Crystal: return SurfaceZone.HostRock;
                case BiomeKind.Mushroom: return SurfaceZone.MyceliumFloor;
                default: return SurfaceZone.Plain;
            }
        }

        [Test]
        public void LitterAt_SameSeed_IsIdentical()
        {
            var a = new GroundLitter(2024);
            var b = new GroundLitter(2024);
            for (int u = 0; u < Size; u++)
            {
                for (int v = 0; v < Size; v++)
                {
                    Assert.AreEqual(a.LitterAt(u, v, BiomeKind.Desert, SurfaceZone.DuneWindward), b.LitterAt(u, v, BiomeKind.Desert, SurfaceZone.DuneWindward));
                }
            }
        }

        [Test]
        public void LitterAt_NeverOnWaterLavaOrCrevasse()
        {
            var litter = new GroundLitter(3);
            SurfaceZone[] closed = { SurfaceZone.ShallowWater, SurfaceZone.DeepWater, SurfaceZone.LavaGroove, SurfaceZone.Crevasse };
            foreach (BiomeKind biome in Biomes)
            {
                foreach (SurfaceZone zone in closed)
                {
                    for (int u = 0; u < Size; u++)
                    {
                        for (int v = 0; v < Size; v++)
                        {
                            Assert.AreEqual(LitterKind.None, litter.LitterAt(u, v, biome, zone), $"{biome} {zone} ({u},{v})");
                        }
                    }
                }
            }
        }

        [Test]
        public void LitterAt_OnMushroomCaps_OnlySporeSpecksAndMossFlakes()
        {
            // 버섯 갓 윗면은 걸어 다니는 넓은 단색 판이라 장식을 받되, 서 있는 풀·돌 대신 포자 점과 이끼 조각만 붙는다.
            var litter = new GroundLitter(21);
            int count = 0;
            for (int u = 0; u < Size; u++)
            {
                for (int v = 0; v < Size; v++)
                {
                    LitterKind kind = litter.LitterAt(u, v, BiomeKind.Mushroom, SurfaceZone.CapShelf);
                    if (kind != LitterKind.None)
                    {
                        count++;
                        Assert.That(kind, Is.EqualTo(LitterKind.Specks).Or.EqualTo(LitterKind.Flake), $"({u},{v})");
                    }
                }
            }

            Assert.Greater(count, 0, "갓 위가 비어 있다");
        }

        [Test]
        public void LitterAt_EveryBiome_UsesOnlyItsOwnKinds_AndAtLeastTwoKinds()
        {
            var litter = new GroundLitter(11);
            foreach (BiomeKind biome in Biomes)
            {
                var seen = new bool[Enum.GetValues(typeof(LitterKind)).Length];
                for (int u = 0; u < Size; u++)
                {
                    for (int v = 0; v < Size; v++)
                    {
                        LitterKind kind = litter.LitterAt(u, v, biome, OpenZone(biome));
                        if (kind != LitterKind.None)
                        {
                            Assert.IsTrue(GroundLitter.Allows(biome, kind), $"{biome} 에 {kind}");
                            seen[(int)kind] = true;
                        }
                    }
                }

                int kinds = 0;
                foreach (bool s in seen)
                {
                    kinds += s ? 1 : 0;
                }

                Assert.GreaterOrEqual(kinds, 2, $"{biome} 장식 종류가 너무 적다");
            }
        }

        [Test]
        public void LitterAt_Density_IsModerate_AndNoTwoSideBySide()
        {
            var litter = new GroundLitter(57);
            foreach (BiomeKind biome in Biomes)
            {
                int count = 0;
                for (int u = 0; u < Size; u++)
                {
                    for (int v = 0; v < Size; v++)
                    {
                        bool here = litter.LitterAt(u, v, biome, OpenZone(biome)) != LitterKind.None;
                        count += here ? 1 : 0;
                        if (here)
                        {
                            Assert.AreEqual(LitterKind.None, litter.LitterAt(u + 1, v, biome, OpenZone(biome)), $"{biome} ({u},{v}) u 이웃");
                            Assert.AreEqual(LitterKind.None, litter.LitterAt(u, v + 1, biome, OpenZone(biome)), $"{biome} ({u},{v}) v 이웃");
                        }
                    }
                }

                Assert.That(count / (float)(Size * Size), Is.InRange(0.015f, 0.10f), $"{biome} 밀도");
            }
        }

        [Test]
        public void LitterAt_GathersInPatches()
        {
            // 넓은 칸(16×16)마다 개수를 세면 많은 칸과 적은 칸의 차이가 커야 한다(고르게 뿌린 점무늬가 아님).
            var litter = new GroundLitter(808);
            const int cell = 16;
            int cells = Size / cell;
            int min = int.MaxValue;
            int max = 0;
            for (int cu = 0; cu < cells; cu++)
            {
                for (int cv = 0; cv < cells; cv++)
                {
                    int count = 0;
                    for (int u = cu * cell; u < (cu + 1) * cell; u++)
                    {
                        for (int v = cv * cell; v < (cv + 1) * cell; v++)
                        {
                            count += litter.LitterAt(u, v, BiomeKind.Desert, SurfaceZone.DuneWindward) != LitterKind.None ? 1 : 0;
                        }
                    }

                    min = Math.Min(min, count);
                    max = Math.Max(max, count);
                }
            }

            Assert.GreaterOrEqual(max, (min * 3) + 6, $"무리가 없다 min={min} max={max}");
        }
    }
}
