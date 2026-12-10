using System;
using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 작업 2(넓어진 슬롯에 맞춘 군계별 지형 생성): 초원 평탄 구간·낮은 언덕, 호수 연속 수면·물가·시드 다양성,
    /// 숲 완만한 언덕·밀집 나무 군락·공터, 시드 결정성·경계 연속성·회전 복원 검증.
    /// </summary>
    public class BiomeTerrainTests
    {
        private static readonly int[] SampleSeeds = { 12345, 1, 777 };

        [Test]
        public void GrassSlots_HaveLongFlatStretches_AndOccasionalLowHills()
        {
            foreach (int seed in SampleSeeds)
            {
                BiomeMap biomes = BiomeMap.ForSeed(seed);
                var field = new TerrainField(seed, SlotScale.DefaultSlotCells, biomes);

                int grassSlotsChecked = 0;
                int totalSteps = 0;
                int flatSteps = 0;
                int longestFlatRun = 0;
                int maxSpan = 0;

                // 윗면(+Y)과 앞면(-Z, -X)의 초원 슬롯 내부를 검사한다.
                for (int su = 0; su < 3; su++)
                {
                    for (int sv = 0; sv < 3; sv++)
                    {
                        int slotId = CubePlacement.IdOf(new Int3(su, 2, sv));
                        if (biomes.OfSlot(slotId) != BiomeKind.Grass)
                        {
                            continue;
                        }

                        grassSlotsChecked++;
                        int startX = (su * field.SlotSize) + 40;
                        int endX = ((su + 1) * field.SlotSize) - 40;
                        int startZ = (sv * field.SlotSize) + 40;
                        int endZ = ((sv + 1) * field.SlotSize) - 40;
                        int minElev = int.MaxValue;
                        int maxElev = int.MinValue;

                        for (int z = startZ; z < endZ; z += 4)
                        {
                            int run = 0;
                            int prev = field.ElevationAt(new Int3(startX, field.WorldSize - 1, z));
                            for (int x = startX + 1; x < endX; x++)
                            {
                                int elev = field.ElevationAt(new Int3(x, field.WorldSize - 1, z));
                                minElev = Math.Min(minElev, elev);
                                maxElev = Math.Max(maxElev, elev);
                                int diff = Math.Abs(elev - prev);
                                totalSteps++;
                                if (diff == 0)
                                {
                                    flatSteps++;
                                    run++;
                                    longestFlatRun = Math.Max(longestFlatRun, run);
                                }
                                else
                                {
                                    run = 0;
                                }

                                prev = elev;
                            }
                        }

                        maxSpan = Math.Max(maxSpan, maxElev - minElev);
                    }
                }

                if (grassSlotsChecked == 0)
                {
                    continue;
                }

                double flatRatio = flatSteps / (double)totalSteps;
                Assert.That(flatRatio, Is.GreaterThanOrEqualTo(0.55), $"시드 {seed}: 초원 평탄 비율이 너무 낮다");
                Assert.That(longestFlatRun, Is.GreaterThanOrEqualTo(20), $"시드 {seed}: 초원에 길게 이어지는 평탄 구간이 부족하다");
                Assert.That(maxSpan, Is.InRange(2, 16), $"시드 {seed}: 초원 언덕 높이가 너무 평평하거나 과도하다");
            }
        }

        [Test]
        public void LakeSlots_HaveContiguousFlatWaterSurface_AndReadableShoreline_VaryingBySeed()
        {
            var waterFingerprints = new HashSet<string>();

            foreach (int seed in SampleSeeds)
            {
                BiomeMap biomes = BiomeMap.ForSeed(seed);
                var field = new TerrainField(seed, SlotScale.DefaultSlotCells, biomes);
                int checkedLakes = 0;

                for (int slotId = 0; slotId < CubePlacement.SlotCount; slotId++)
                {
                    if (slotId == CubePlacement.CoreSlotId || biomes.OfSlot(slotId) != BiomeKind.Lake)
                    {
                        continue;
                    }

                    Int3 origin = CubePlacement.OriginalPositionOf(slotId);
                    Int3 faceNormal = PrimaryOuterFace(origin);
                    FaceFrame frame = FaceFrame.ForNormal(faceNormal, field.WorldSize);

                    int u0 = FaceSlotOrigin(origin, frame.Right) * field.SlotSize;
                    int v0 = FaceSlotOrigin(origin, frame.Forward) * field.SlotSize;
                    int step = 4;
                    int grid = field.SlotSize / step;
                    var waterMask = new bool[grid * grid];
                    int waterCount = 0;
                    int shoreCount = 0;

                    for (int gu = 0; gu < grid; gu++)
                    {
                        for (int gv = 0; gv < grid; gv++)
                        {
                            Int3 cell = frame.ToWorldCell(new Int3(u0 + (gu * step), field.WorldSize - 1, v0 + (gv * step)));
                            if (field.IsWaterAt(cell))
                            {
                                waterMask[(gu * grid) + gv] = true;
                                waterCount++;
                                Assert.AreEqual(
                                    TerrainField.LakeWaterElevation,
                                    field.ElevationAt(cell),
                                    $"시드 {seed} 슬롯 {slotId}: 호수 수면 높이가 일정하지 않다");
                            }
                            else if (field.IsShoreAt(cell))
                            {
                                shoreCount++;
                            }
                        }
                    }

                    checkedLakes++;
                    double waterShare = waterCount / (double)(grid * grid);
                    int largestPool = LargestComponent(waterMask, grid);
                    double contiguousRatio = waterCount > 0 ? largestPool / (double)waterCount : 0.0;

                    Assert.That(waterShare, Is.InRange(0.08, 0.55), $"시드 {seed} 슬롯 {slotId}: 호수 수면 비율");
                    Assert.That(contiguousRatio, Is.GreaterThanOrEqualTo(0.85), $"시드 {seed} 슬롯 {slotId}: 호수 수면이 하나로 이어지지 않았다");
                    Assert.That(shoreCount, Is.GreaterThanOrEqualTo(12), $"시드 {seed} 슬롯 {slotId}: 물가(기슭)가 부족하다");

                    if (checkedLakes == 1)
                    {
                        waterFingerprints.Add($"{waterCount}:{largestPool}:{shoreCount}");
                    }
                }

                Assert.That(checkedLakes, Is.GreaterThanOrEqualTo(2), $"시드 {seed}: 호수 슬롯이 2개 이상이어야 한다");
            }

            Assert.That(waterFingerprints.Count, Is.GreaterThanOrEqualTo(2), "시드가 달라도 호수 형태·크기가 같다");
        }

        [Test]
        public void ForestSlots_HaveMoreUndulationThanGrass_AndDenseClusteredTreesWithClearings()
        {
            var scatter = new DetailScatter(12345);
            int grassTrees = 0;
            int forestTrees = 0;
            int forestClearingSamples = 0;
            int treesInsideClearing = 0;
            int samples = 0;

            for (int x = 0; x < 360; x += 6)
            {
                for (int z = 0; z < 360; z += 6)
                {
                    var source = new Int3(x, 1187, z);
                    samples++;
                    if (scatter.TreeAt(source, BiomeKind.Grass) != TreeKind.None)
                    {
                        grassTrees++;
                    }

                    bool clearing = scatter.IsForestClearing(source);
                    if (clearing)
                    {
                        forestClearingSamples++;
                    }

                    TreeKind forestTree = scatter.TreeAt(source, BiomeKind.Forest);
                    if (forestTree != TreeKind.None)
                    {
                        forestTrees++;
                        if (clearing)
                        {
                            treesInsideClearing++;
                        }
                    }
                }
            }

            double grassDensity = grassTrees / (double)samples;
            double forestDensity = forestTrees / (double)samples;
            double clearingShare = forestClearingSamples / (double)samples;

            Assert.That(forestDensity, Is.GreaterThanOrEqualTo(0.30), "숲 나무 밀도가 충분하지 않다");
            Assert.That(forestDensity, Is.GreaterThan(grassDensity * 3.0), "숲은 초원보다 나무가 훨씬 빽빽해야 한다");
            Assert.That(clearingShare, Is.InRange(0.10, 0.40), "숲에 간헐적인 공터가 있어야 한다");
            Assert.AreEqual(0, treesInsideClearing, "공터 안에는 나무가 서지 않아야 한다");

            // 지형 기복: 숲이 초원보다 언덕 변화가 더 활발하다.
            BiomeMap biomes = BiomeMap.ForSeed(12345);
            var field = new TerrainField(12345, SlotScale.DefaultSlotCells, biomes);
            double grassRoughness = AverageSlotSlope(field, biomes, BiomeKind.Grass);
            double forestRoughness = AverageSlotSlope(field, biomes, BiomeKind.Forest);
            Assert.That(forestRoughness, Is.GreaterThan(grassRoughness * 1.2), "숲 지형이 초원보다 언덕 기복이 더 있어야 한다");
        }

        [Test]
        public void BiomeTerrain_IsDeterministic_SeamlessAtInitialPlacement_AndRestoresAfterRotation()
        {
            BiomeMap biomesA = BiomeMap.ForSeed(12345);
            BiomeMap biomesB = BiomeMap.ForSeed(12345);
            var fieldA = new TerrainField(12345, SlotScale.DefaultSlotCells, biomesA);
            var fieldB = new TerrainField(12345, SlotScale.DefaultSlotCells, biomesB);

            // 결정성
            for (int x = 0; x < fieldA.WorldSize; x += 29)
            {
                for (int z = 0; z < fieldA.WorldSize; z += 29)
                {
                    var cell = new Int3(x, fieldA.WorldSize - 1, z);
                    Assert.AreEqual(fieldA.ReliefAt(cell), fieldB.ReliefAt(cell));
                    Assert.AreEqual(fieldA.WaterDepthAt(cell), fieldB.WaterDepthAt(cell));
                }
            }

            // 최초 배치 슬롯 경계 연속성(인공 단차 없음)
            int seamCliffs = 0;
            int seamSamples = 0;
            int s = fieldA.SlotSize;
            for (int seam = s; seam < fieldA.WorldSize; seam += s)
            {
                for (int other = 60; other < fieldA.WorldSize - 60; other += 2)
                {
                    int dx = Math.Abs(fieldA.ElevationAt(new Int3(seam - 1, fieldA.WorldSize - 1, other)) - fieldA.ElevationAt(new Int3(seam, fieldA.WorldSize - 1, other)));
                    int dz = Math.Abs(fieldA.ElevationAt(new Int3(other, fieldA.WorldSize - 1, seam - 1)) - fieldA.ElevationAt(new Int3(other, fieldA.WorldSize - 1, seam)));
                    if (dx >= 3) seamCliffs++;
                    if (dz >= 3) seamCliffs++;
                    seamSamples += 2;
                }
            }

            Assert.That(seamCliffs / (double)seamSamples, Is.LessThanOrEqualTo(0.05), "군계 경계에 인공 절벽이 생겼다");

            // 회전 후 복원
            CubePlacement initial = CubePlacement.CreateInitial();
            CubePlacement rotated = initial.RotateLayer(Axis.Y, 2, 1).RotateLayer(Axis.X, 0, -1);
            CubePlacement restored = rotated.RotateLayer(Axis.X, 0, 1).RotateLayer(Axis.Y, 2, -1);

            var initSurface = new DetailSurface(fieldA, initial, new Int3(0, 1, 0), 1);
            var restSurface = new DetailSurface(fieldA, restored, new Int3(0, 1, 0), 1);
            for (int u = 40; u < initSurface.Width - 40; u += 47)
            {
                for (int v = 40; v < initSurface.Width - 40; v += 47)
                {
                    Assert.AreEqual(initSurface.HeightAt(u, v), restSurface.HeightAt(u, v));
                    Assert.AreEqual(initSurface.WaterDepthAt(u, v), restSurface.WaterDepthAt(u, v));
                }
            }
        }

        private static double AverageSlotSlope(TerrainField field, BiomeMap biomes, BiomeKind target)
        {
            long sumDiff = 0;
            long count = 0;
            for (int slotId = 0; slotId < CubePlacement.SlotCount; slotId++)
            {
                if (slotId == CubePlacement.CoreSlotId || biomes.OfSlot(slotId) != target)
                {
                    continue;
                }

                Int3 origin = CubePlacement.OriginalPositionOf(slotId);
                Int3 normal = PrimaryOuterFace(origin);
                FaceFrame frame = FaceFrame.ForNormal(normal, field.WorldSize);
                int u0 = FaceSlotOrigin(origin, frame.Right) * field.SlotSize;
                int v0 = FaceSlotOrigin(origin, frame.Forward) * field.SlotSize;

                for (int u = u0 + 48; u < u0 + field.SlotSize - 48; u += 4)
                {
                    for (int v = v0 + 48; v < v0 + field.SlotSize - 48; v += 4)
                    {
                        int h0 = field.ElevationAt(frame.ToWorldCell(new Int3(u, field.WorldSize - 1, v)));
                        int hx = field.ElevationAt(frame.ToWorldCell(new Int3(u + 1, field.WorldSize - 1, v)));
                        int hz = field.ElevationAt(frame.ToWorldCell(new Int3(u, field.WorldSize - 1, v + 1)));
                        sumDiff += Math.Abs(h0 - hx) + Math.Abs(h0 - hz);
                        count += 2;
                    }
                }
            }

            return count > 0 ? sumDiff / (double)count : 0.0;
        }

        private static Int3 PrimaryOuterFace(Int3 origin)
        {
            if (origin.Y == 2) return new Int3(0, 1, 0);
            if (origin.Y == 0) return new Int3(0, -1, 0);
            if (origin.X == 2) return new Int3(1, 0, 0);
            if (origin.X == 0) return new Int3(-1, 0, 0);
            return origin.Z == 2 ? new Int3(0, 0, 1) : new Int3(0, 0, -1);
        }

        private static int FaceSlotOrigin(Int3 slotOrigin, Int3 axis)
        {
            int dot = (slotOrigin.X * axis.X) + (slotOrigin.Y * axis.Y) + (slotOrigin.Z * axis.Z);
            return axis.X + axis.Y + axis.Z > 0 ? dot : 2 + dot;
        }

        private static int LargestComponent(bool[] mask, int size)
        {
            var visited = new bool[mask.Length];
            var queue = new Queue<int>();
            int best = 0;
            for (int i = 0; i < mask.Length; i++)
            {
                if (!mask[i] || visited[i])
                {
                    continue;
                }

                visited[i] = true;
                queue.Enqueue(i);
                int count = 0;
                while (queue.Count > 0)
                {
                    int cur = queue.Dequeue();
                    count++;
                    int x = cur / size;
                    int z = cur % size;
                    for (int d = 0; d < 4; d++)
                    {
                        int nx = x + (d == 0 ? 1 : d == 1 ? -1 : 0);
                        int nz = z + (d == 2 ? 1 : d == 3 ? -1 : 0);
                        int next = (nx * size) + nz;
                        if ((uint)nx < size && (uint)nz < size && mask[next] && !visited[next])
                        {
                            visited[next] = true;
                            queue.Enqueue(next);
                        }
                    }
                }

                best = Math.Max(best, count);
            }

            return best;
        }
    }
}
