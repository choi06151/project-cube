using System;
using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 면 단위 큰 지형(디렉터 결정 2026-12-11): 모든 군계는 큰 면 전체를 하나의 풍경으로 만든 뒤 슬롯으로 나눈다.
    /// 슬롯마다 같은 지형이 반복되거나 슬롯 경계에서 패턴이 초기화되면 안 되고, 층을 돌려도 지형은 다시 만들어지지 않는다.
    /// 문턱값은 PROVISIONAL(확정 아님)이다.
    /// </summary>
    public class FaceLandscapeTests
    {
        private const int Axis3 = CubePlacement.AxisLength;

        // 슬롯 한 변을 이 수만큼의 격자로 줄여 본다(작은 질감은 지우고 큰 지형만 남긴다).
        private const int Blocks = 12;

        private static readonly int[] Seeds = { 12345, 1, 777 };

        private static readonly BiomeKind[] SetA =
        {
            BiomeKind.Grass, BiomeKind.Forest, BiomeKind.Snow, BiomeKind.Ice, BiomeKind.Volcano, BiomeKind.Lake,
        };

        private static readonly BiomeKind[] SetB =
        {
            BiomeKind.Desert, BiomeKind.Crystal, BiomeKind.Mushroom, BiomeKind.Grass, BiomeKind.Lake, BiomeKind.Forest,
        };

        private static readonly Dictionary<(int Seed, bool SetA), TerrainField> Fields = new();

        [OneTimeTearDown]
        public void ReleaseFields()
        {
            Fields.Clear();
        }

        [TestCaseSource(nameof(AllBiomes))]
        public void BigLandform_VariesAcrossTheFace_SoSlotsHoldDifferentParts(BiomeKind biome)
        {
            foreach (int seed in Seeds)
            {
                double[,] map = FaceMap(FieldFor(seed, biome), biome);
                double lowest = double.MaxValue;
                double highest = double.MinValue;
                for (int su = 0; su < Axis3; su++)
                {
                    for (int sv = 0; sv < Axis3; sv++)
                    {
                        double mean = SlotMean(map, su, sv);
                        lowest = Math.Min(lowest, mean);
                        highest = Math.Max(highest, mean);
                    }
                }

                Assert.That(highest - lowest, Is.GreaterThanOrEqualTo(biome == BiomeKind.Ice ? 1.0 : 4.0), $"{biome} 시드 {seed}: 슬롯 평균 높이가 모두 비슷해 면 전체의 큰 지형이 없다");
            }
        }

        [TestCaseSource(nameof(AllBiomes))]
        public void SlotsOfOneFace_DoNotRepeatTheSameTerrain(BiomeKind biome)
        {
            foreach (int seed in Seeds)
            {
                double[,] map = FaceMap(FieldFor(seed, biome), biome);
                double sum = 0;
                int pairs = 0;
                for (int a = 0; a < FaceSlots.PerFace; a++)
                {
                    for (int b = a + 1; b < FaceSlots.PerFace; b++)
                    {
                        sum += SlotCorrelation(map, a, b);
                        pairs++;
                    }
                }

                Assert.That(sum / pairs, Is.LessThanOrEqualTo(0.30), $"{biome} 시드 {seed}: 슬롯끼리 지형 모양이 닮았다(반복)");
            }
        }

        [TestCaseSource(nameof(AllBiomes))]
        public void BigLandform_IsOneConnectedShapeAcrossSlots(BiomeKind biome)
        {
            foreach (int seed in Seeds)
            {
                double[,] map = FaceMap(FieldFor(seed, biome), biome);
                int size = map.GetLength(0);
                var values = new List<double>(size * size);
                foreach (double value in map)
                {
                    values.Add(value);
                }

                values.Sort();
                double high = values[values.Count * 3 / 4];
                double low = values[values.Count / 4];

                // 높은 쪽(능선·사구·갓)이나 낮은 쪽(호수·분지·골짜기) 중 하나는 여러 슬롯에 걸친 한 덩어리여야 한다.
                int slots = Math.Max(
                    SlotsTouchedByLargest(map, value => value >= high),
                    SlotsTouchedByLargest(map, value => value <= low));
                Assert.That(slots, Is.GreaterThanOrEqualTo(3), $"{biome} 시드 {seed}: 가장 큰 지형 덩어리가 슬롯 {slots}개에만 걸친다");
            }
        }

        [TestCaseSource(nameof(AllBiomes))]
        public void SlotSeams_DoNotResetElevationOrZonePattern(BiomeKind biome)
        {
            // 경계 한 줄에서 높이나 구역이 바뀌는 비율이, 같은 면의 경계가 아닌 줄들과 비슷해야 한다.
            double seamStep = 0;
            double seamZone = 0;
            double innerStep = 0;
            double innerZone = 0;
            foreach (int seed in Seeds)
            {
                TerrainField field = FieldFor(seed, biome);
                int face = FaceOf(field, biome);
                for (int border = 1; border < Axis3; border++)
                {
                    int seam = border * field.SlotSize;
                    LineChange(field, face, seam, out double step, out double zone);
                    seamStep += step;
                    seamZone += zone;
                    foreach (int offset in new[] { -11, -7, 7, 11 })
                    {
                        LineChange(field, face, seam + offset, out step, out zone);
                        innerStep += step / 4;
                        innerZone += zone / 4;
                    }
                }
            }

            int lines = Seeds.Length * (Axis3 - 1);
            Assert.That(seamStep / lines, Is.LessThanOrEqualTo((innerStep / lines * 1.5) + 0.02), $"{biome}: 슬롯 경계에서 높이가 튄다");
            Assert.That(seamZone / lines, Is.LessThanOrEqualTo((innerZone / lines * 1.5) + 0.02), $"{biome}: 슬롯 경계에서 구역 패턴이 초기화된다");
        }

        [Test]
        public void LakeFace_IsOneBigLake_CrossingMostSlots_WithShoreAround()
        {
            var shapes = new HashSet<int>();
            foreach (int seed in Seeds)
            {
                TerrainField field = FieldFor(seed, BiomeKind.Lake);
                int face = FaceOf(field, BiomeKind.Lake);
                const int Step = 6;
                int size = field.WorldSize / Step;
                var water = new bool[size, size];
                int count = 0;
                int shore = 0;
                for (int u = 0; u < size; u++)
                {
                    for (int v = 0; v < size; v++)
                    {
                        Int3 cell = CellOn(field, face, (u * Step) + (Step / 2), (v * Step) + (Step / 2));
                        water[u, v] = field.IsWaterAt(cell);
                        count += water[u, v] ? 1 : 0;
                        shore += field.IsShoreAt(cell) ? 1 : 0;
                        if (water[u, v])
                        {
                            Assert.AreEqual(TerrainField.LakeWaterElevation, field.ElevationAt(cell), $"시드 {seed}: 수면 높이가 고르지 않다");
                        }
                    }
                }

                List<(int U, int V)> largest = LargestComponent(water);
                var perSlot = new int[Axis3, Axis3];
                foreach ((int u, int v) in largest)
                {
                    perSlot[u * Axis3 / size, v * Axis3 / size]++;
                }

                int touched = 0;
                int partly = 0;
                int slotCells = size * size / FaceSlots.PerFace;
                foreach (int cells in perSlot)
                {
                    touched += cells > slotCells / 50 ? 1 : 0;
                    partly += cells > slotCells / 50 && cells < slotCells * 9 / 10 ? 1 : 0;
                }

                Assert.That(count / (double)(size * size), Is.InRange(0.32, 0.62), $"시드 {seed}: 면에서 물이 차지하는 비율");
                Assert.That(largest.Count / (double)count, Is.GreaterThanOrEqualTo(0.97), $"시드 {seed}: 물이 하나의 큰 호수로 이어지지 않는다");
                Assert.That(touched, Is.GreaterThanOrEqualTo(7), $"시드 {seed}: 큰 호수가 걸친 슬롯 수");
                Assert.That(partly, Is.GreaterThanOrEqualTo(5), $"시드 {seed}: 호안이 지나는 슬롯 수");
                Assert.That(shore, Is.GreaterThan(100), $"시드 {seed}: 물가 띠");
                shapes.Add(count);
            }

            Assert.AreEqual(Seeds.Length, shapes.Count, "시드가 달라도 호수 모양이 같다");
        }

        [Test]
        public void LakeWater_RunsStraightThroughSlotSeams()
        {
            foreach (int seed in Seeds)
            {
                TerrainField field = FieldFor(seed, BiomeKind.Lake);
                int face = FaceOf(field, BiomeKind.Lake);
                int across = 0;
                for (int border = 1; border < Axis3; border++)
                {
                    int seam = border * field.SlotSize;
                    for (int t = 0; t < field.WorldSize; t += 6)
                    {
                        across += field.IsWaterAt(CellOn(field, face, seam - 1, t)) && field.IsWaterAt(CellOn(field, face, seam, t)) ? 1 : 0;
                        across += field.IsWaterAt(CellOn(field, face, t, seam - 1)) && field.IsWaterAt(CellOn(field, face, t, seam)) ? 1 : 0;
                    }
                }

                // 경계선 4개 × 198 표본 중 절반 가까이는 물 위를 지난다(슬롯마다 닫힌 호수면 0이다).
                Assert.That(across, Is.GreaterThanOrEqualTo(260), $"시드 {seed}: 슬롯 경계를 가로지르는 수면");
            }
        }

        [TestCaseSource(nameof(AllBiomes))]
        public void Landscape_IsDeterministic(BiomeKind biome)
        {
            TerrainField first = FieldFor(12345, biome);
            var second = new TerrainField(12345, SlotScale.DefaultSlotCells, BiomeMap.ForSeed(12345, SetOf(biome)));
            int face = FaceOf(first, biome);
            for (int u = 5; u < first.WorldSize; u += 37)
            {
                for (int v = 5; v < first.WorldSize; v += 37)
                {
                    AssertSameGround(first, CellOn(first, face, u, v), second, CellOn(first, face, u, v), $"{biome} ({u},{v})");
                }
            }
        }

        [TestCaseSource(nameof(AllBiomes))]
        public void Rotation_CarriesTheSameTerrain_AndUndoRestoresIt(BiomeKind biome)
        {
            TerrainField field = FieldFor(777, biome);
            int face = FaceOf(field, biome);
            CubePlacement initial = CubePlacement.CreateInitial();
            CubePlacement rotated = initial.RotateLayer(Axis.Y, 2, 1).RotateLayer(Axis.X, 0, -1).RotateLayer(Axis.Z, 1, 2);
            CubePlacement restored = rotated.RotateLayer(Axis.Z, 1, -2).RotateLayer(Axis.X, 0, 1).RotateLayer(Axis.Y, 2, -1);
            int moved = 0;
            for (int u = 7; u < field.WorldSize; u += 41)
            {
                for (int v = 7; v < field.WorldSize; v += 41)
                {
                    Int3 source = CellOn(field, face, u, v);
                    Int3 now = SlotCellMapper.SourceCellToWorldCell(rotated, source, field.SlotSize);
                    moved += now.Equals(source) ? 0 : 1;

                    // 옮겨 간 자리에서 읽어도 원본 칸의 지형·물·군계·구역이 그대로다(새 위치 기준으로 다시 만들지 않는다).
                    Int3 back = SlotCellMapper.WorldCellToSourceCell(rotated, now, field.SlotSize);
                    AssertSameGround(field, source, field, back, $"{biome} 회전 ({u},{v})");
                    Int3 normal = FaceSlots.Normal(face);
                    for (int depth = 0; depth < field.MaxRelief; depth += 5)
                    {
                        Int3 inside = source - new Int3(normal.X * depth, normal.Y * depth, normal.Z * depth);
                        Int3 insideNow = SlotCellMapper.SourceCellToWorldCell(rotated, inside, field.SlotSize);
                        Assert.AreEqual(field.IsSolid(inside), field.IsSolidInWorld(rotated, insideNow), $"{biome} ({u},{v}) 깊이 {depth}");
                        Assert.AreEqual(field.IsSolid(inside), field.IsSolidInWorld(restored, inside), $"{biome} 복원 ({u},{v}) 깊이 {depth}");
                    }

                    Assert.AreEqual(source, SlotCellMapper.WorldCellToSourceCell(restored, source, field.SlotSize), "복원하면 모든 칸이 제자리다");
                }
            }

            Assert.That(moved, Is.GreaterThan(0), "회전이 이 면의 조각을 옮겨야 한다");
        }

        [Test]
        public void EverySlot_StillHasACaveEntrance_OnTheNewLandscape()
        {
            foreach (int seed in Seeds)
            {
                foreach (BiomeKind[] set in new[] { SetA, SetB })
                {
                    TerrainField field = Field(seed, set == SetA);
                    var slots = new HashSet<int>();
                    foreach (Int3 entrance in field.CaveEntrances)
                    {
                        int face = CaveNetworkTests.NearestFace(field, entrance);
                        int cellId = CubePlacement.IdOf(new Int3(entrance.X / field.SlotSize, entrance.Y / field.SlotSize, entrance.Z / field.SlotSize));
                        slots.Add(BiomeMap.SlotIdOfCellFace(cellId, face));
                    }

                    var missing = new List<string>();
                    for (int id = 0; id < FaceSlots.Count; id++)
                    {
                        if (!slots.Contains(id))
                        {
                            missing.Add($"{field.Biomes.OfFaceSlot(id)}#{id}");
                        }
                    }

                    Assert.That(missing, Is.Empty, $"시드 {seed}: 입구가 없는 슬롯 {string.Join(", ", missing)}");
                }
            }
        }

        private static void AssertSameGround(TerrainField a, Int3 cellA, TerrainField b, Int3 cellB, string message)
        {
            Assert.AreEqual(a.ElevationAt(cellA), b.ElevationAt(cellB), message);
            Assert.AreEqual(a.WaterDepthAt(cellA), b.WaterDepthAt(cellB), message);
            Assert.AreEqual(a.BiomeAt(cellA), b.BiomeAt(cellB), message);
            Assert.AreEqual(a.ZoneAt(cellA), b.ZoneAt(cellB), message);
        }

        private static IEnumerable<BiomeKind> AllBiomes()
        {
            foreach (BiomeKind biome in Enum.GetValues(typeof(BiomeKind)))
            {
                yield return biome;
            }
        }

        private static BiomeKind[] SetOf(BiomeKind biome)
        {
            return Array.IndexOf(SetA, biome) >= 0 ? SetA : SetB;
        }

        private static TerrainField FieldFor(int seed, BiomeKind biome)
        {
            return Field(seed, SetOf(biome) == SetA);
        }

        private static TerrainField Field(int seed, bool setA)
        {
            if (!Fields.TryGetValue((seed, setA), out TerrainField field))
            {
                field = new TerrainField(seed, SlotScale.DefaultSlotCells, BiomeMap.ForSeed(seed, setA ? SetA : SetB));
                Fields[(seed, setA)] = field;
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

        private static Int3 CellOn(TerrainField field, int face, int u, int v)
        {
            int along = (face % 2) == 0 ? 0 : field.WorldSize - 1;
            int axis = face / 2;
            return axis == 0 ? new Int3(along, u, v) : axis == 1 ? new Int3(v, along, u) : new Int3(u, v, along);
        }

        // 면 전체를 (3 × Blocks)² 격자의 평균 높이로 줄인다. 시드마다 하나뿐인 최고봉은 군계 지형이 아니므로 뺀다.
        private static double[,] FaceMap(TerrainField field, BiomeKind biome)
        {
            int face = FaceOf(field, biome);
            int size = Blocks * Axis3;
            int block = field.WorldSize / size;
            var map = new double[size, size];
            Int3 peak = field.EverestPeak;
            int clear = field.SlotSize / 5;
            for (int bu = 0; bu < size; bu++)
            {
                for (int bv = 0; bv < size; bv++)
                {
                    double sum = 0;
                    int count = 0;
                    for (int i = block / 6; i < block; i += block / 3)
                    {
                        for (int j = block / 6; j < block; j += block / 3)
                        {
                            Int3 cell = CellOn(field, face, (bu * block) + i, (bv * block) + j);
                            Int3 away = cell - peak;
                            if ((away.X * away.X) + (away.Y * away.Y) + (away.Z * away.Z) < clear * clear)
                            {
                                continue;
                            }

                            sum += field.ElevationAt(cell);
                            count++;
                        }
                    }

                    map[bu, bv] = count > 0 ? sum / count : 0.0;
                }
            }

            return map;
        }

        private static double SlotMean(double[,] map, int su, int sv)
        {
            double sum = 0;
            for (int i = 0; i < Blocks; i++)
            {
                for (int j = 0; j < Blocks; j++)
                {
                    sum += map[(su * Blocks) + i, (sv * Blocks) + j];
                }
            }

            return sum / (Blocks * Blocks);
        }

        private static double SlotCorrelation(double[,] map, int a, int b)
        {
            double meanA = SlotMean(map, a / Axis3, a % Axis3);
            double meanB = SlotMean(map, b / Axis3, b % Axis3);
            double cross = 0;
            double varA = 1e-6;
            double varB = 1e-6;
            for (int i = 0; i < Blocks; i++)
            {
                for (int j = 0; j < Blocks; j++)
                {
                    double da = map[((a / Axis3) * Blocks) + i, ((a % Axis3) * Blocks) + j] - meanA;
                    double db = map[((b / Axis3) * Blocks) + i, ((b % Axis3) * Blocks) + j] - meanB;
                    cross += da * db;
                    varA += da * da;
                    varB += db * db;
                }
            }

            return cross / Math.Sqrt(varA * varB);
        }

        private static int SlotsTouchedByLargest(double[,] map, Func<double, bool> predicate)
        {
            int size = map.GetLength(0);
            var mask = new bool[size, size];
            for (int u = 0; u < size; u++)
            {
                for (int v = 0; v < size; v++)
                {
                    mask[u, v] = predicate(map[u, v]);
                }
            }

            var cells = new Dictionary<int, int>();
            foreach ((int u, int v) in LargestComponent(mask))
            {
                int slot = ((u / Blocks) * Axis3) + (v / Blocks);
                cells[slot] = (cells.TryGetValue(slot, out int n) ? n : 0) + 1;
            }

            int touched = 0;
            foreach (int count in cells.Values)
            {
                touched += count >= 6 ? 1 : 0;
            }

            return touched;
        }

        private static List<(int U, int V)> LargestComponent(bool[,] mask)
        {
            int size = mask.GetLength(0);
            var seen = new bool[size, size];
            var best = new List<(int, int)>();
            for (int u = 0; u < size; u++)
            {
                for (int v = 0; v < size; v++)
                {
                    if (!mask[u, v] || seen[u, v])
                    {
                        continue;
                    }

                    var found = new List<(int, int)> { (u, v) };
                    seen[u, v] = true;
                    for (int i = 0; i < found.Count; i++)
                    {
                        (int cu, int cv) = found[i];
                        for (int d = 0; d < 4; d++)
                        {
                            int nu = cu + (d == 0 ? 1 : d == 1 ? -1 : 0);
                            int nv = cv + (d == 2 ? 1 : d == 3 ? -1 : 0);
                            if ((uint)nu < size && (uint)nv < size && mask[nu, nv] && !seen[nu, nv])
                            {
                                seen[nu, nv] = true;
                                found.Add((nu, nv));
                            }
                        }
                    }

                    if (found.Count > best.Count)
                    {
                        best = found;
                    }
                }
            }

            return best;
        }

        // 면의 두 방향에서 line-1 칸과 line 칸 사이의 평균 높이 차와 구역이 바뀐 비율.
        private static void LineChange(TerrainField field, int face, int line, out double step, out double zone)
        {
            int margin = field.SlotSize / 4;
            int count = 0;
            step = 0;
            zone = 0;
            for (int t = margin; t < field.WorldSize - margin; t += 2)
            {
                for (int d = 0; d < 2; d++)
                {
                    Int3 a = d == 0 ? CellOn(field, face, line - 1, t) : CellOn(field, face, t, line - 1);
                    Int3 b = d == 0 ? CellOn(field, face, line, t) : CellOn(field, face, t, line);
                    step += Math.Abs(field.ElevationAt(a) - field.ElevationAt(b));
                    zone += field.ZoneAt(a) == field.ZoneAt(b) ? 0 : 1;
                    count++;
                }
            }

            step /= count;
            zone /= count;
        }
    }
}
