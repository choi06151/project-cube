using System;
using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 슬롯마다 다른 지형 성격(<see cref="SlotTerrainStyle"/>): 험한 슬롯과 완만한 슬롯이 섞이고, 최초 배치에서는 경계가 이어진다.
    /// </summary>
    public class SlotTerrainStyleTests
    {
        // 성격 차이는 실제 크기에 가까워야 드러난다(작은 슬롯은 높낮이 폭이 최소값에 묶인다).
        private const int Slot = 88;
        private static readonly int[] Seeds = { 12345, 1, 777 };

        [Test]
        public void OuterSlots_AreHalfRugged_AndEveryFaceHasBothStyles()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                var field = new TerrainField(seed, 16);
                int rugged = 0;
                for (int id = 0; id < CubePlacement.SlotCount; id++)
                {
                    if (!CubePlacement.IsCoreSlot(id))
                    {
                        rugged += field.StyleOfSlot(CubePlacement.OriginalPositionOf(id)) == SlotTerrainStyle.Rugged ? 1 : 0;
                    }
                }

                Assert.AreEqual(13, rugged, $"시드 {seed}: 험한 슬롯 수");

                for (int axis = 0; axis < 3; axis++)
                {
                    for (int side = 0; side < CubePlacement.AxisLength; side += CubePlacement.AxisLength - 1)
                    {
                        var styles = new HashSet<SlotTerrainStyle>();
                        for (int a = 0; a < CubePlacement.AxisLength; a++)
                        {
                            for (int b = 0; b < CubePlacement.AxisLength; b++)
                            {
                                Int3 origin = axis == 0 ? new Int3(side, a, b) : axis == 1 ? new Int3(a, side, b) : new Int3(a, b, side);
                                styles.Add(field.StyleOfSlot(origin));
                            }
                        }

                        Assert.AreEqual(2, styles.Count, $"시드 {seed}: 축 {axis} 면 {side} 가 한 가지 성격뿐이다");
                    }
                }
            }
        }

        [Test]
        public void GentleSlots_AreWalkableEverywhere_RuggedSlots_HaveCliffs()
        {
            foreach (int seed in Seeds)
            {
                var field = new TerrainField(seed, Slot);
                int gentleBig = 0;
                int ruggedCliffs = 0;
                int ruggedCells = 0;

                // 윗면(+Y) 슬롯 9개. 경계에서 섞이는 띠(슬롯 변의 1/4)를 뺀 가운데만 본다.
                for (int i = 0; i < CubePlacement.AxisLength; i++)
                {
                    for (int k = 0; k < CubePlacement.AxisLength; k++)
                    {
                        bool rugged = field.StyleOfSlot(new Int3(i, 2, k)) == SlotTerrainStyle.Rugged;
                        for (int x = (i * Slot) + (Slot / 4); x < ((i + 1) * Slot) - (Slot / 4); x++)
                        {
                            for (int z = (k * Slot) + (Slot / 4); z < ((k + 1) * Slot) - (Slot / 4); z++)
                            {
                                if (NearEverest(field, x, z))
                                {
                                    continue; // 최고봉 비탈은 성격과 별개인 특수 지형이다.
                                }

                                int relief = TopRelief(field, x, z);
                                int step = Math.Max(Math.Abs(relief - TopRelief(field, x + 1, z)), Math.Abs(relief - TopRelief(field, x, z + 1)));
                                if (rugged)
                                {
                                    ruggedCells++;
                                    ruggedCliffs += step >= 3 ? 1 : 0;
                                }
                                else
                                {
                                    gentleBig += step > 1 ? 1 : 0;
                                }
                            }
                        }
                    }
                }

                Assert.AreEqual(0, gentleBig, $"시드 {seed}: 완만한 슬롯에 걸어 오를 수 없는 단차가 있다");
                Assert.That(ruggedCliffs / (double)ruggedCells, Is.InRange(0.01, 0.20), $"시드 {seed}: 험한 슬롯의 절벽 비율");
            }
        }

        [Test]
        public void InitialPlacement_SeamsAreNoSteeperThanRuggedGround()
        {
            foreach (int seed in Seeds)
            {
                var field = new TerrainField(seed, Slot);
                int seamCliffs = 0;
                int seamCells = 0;
                for (int seam = Slot; seam < field.WorldSize; seam += Slot)
                {
                    for (int other = Slot / 4; other < field.WorldSize - (Slot / 4); other++)
                    {
                        seamCliffs += Math.Abs(TopRelief(field, seam - 1, other) - TopRelief(field, seam, other)) >= 3 ? 1 : 0;
                        seamCliffs += Math.Abs(TopRelief(field, other, seam - 1) - TopRelief(field, other, seam)) >= 3 ? 1 : 0;
                        seamCells += 2;
                    }
                }

                Assert.That(seamCliffs / (double)seamCells, Is.LessThanOrEqualTo(0.10), $"시드 {seed}: 슬롯 경계를 따라 인공 절벽이 섰다");
            }
        }

        [Test]
        public void TopFace_MostGroundIsReachableOnFoot()
        {
            foreach (int seed in Seeds)
            {
                var terrain = new TerrainField(seed, 48);
                var surface = new DetailSurface(terrain, CubePlacement.CreateInitial(), new Int3(0, 1, 0));
                int width = surface.Width;
                var visited = new bool[width * width];
                var queue = new Queue<int>();
                int largest = 0;
                for (int start = 0; start < visited.Length; start++)
                {
                    if (visited[start])
                    {
                        continue;
                    }

                    visited[start] = true;
                    queue.Enqueue(start);
                    int count = 0;
                    while (queue.Count > 0)
                    {
                        int current = queue.Dequeue();
                        count++;
                        int u = current / width;
                        int v = current % width;
                        int height = surface.HeightAt(u, v);
                        for (int d = 0; d < 4; d++)
                        {
                            int nu = u + (d == 0 ? 1 : d == 1 ? -1 : 0);
                            int nv = v + (d == 2 ? 1 : d == 3 ? -1 : 0);
                            // 한 칸 오르고 내리는 길만 센다(되돌아올 수 있는 길).
                            if ((uint)nu < width && (uint)nv < width && !visited[(nu * width) + nv] && Math.Abs(surface.HeightAt(nu, nv) - height) <= 1)
                            {
                                visited[(nu * width) + nv] = true;
                                queue.Enqueue((nu * width) + nv);
                            }
                        }
                    }

                    largest = Math.Max(largest, count);
                }

                Assert.That(largest / (double)visited.Length, Is.GreaterThanOrEqualTo(0.65), $"시드 {seed}: 걸어서 이어지는 땅이 좁다");
            }
        }

        private static bool NearEverest(TerrainField field, int x, int z)
        {
            Int3 peak = field.EverestPeak;
            return peak.Y == field.WorldSize - 1 && Math.Abs(peak.X - x) < field.SlotSize * 3 / 5 && Math.Abs(peak.Z - z) < field.SlotSize * 3 / 5;
        }

        // 윗면 열 (x, z) 의 지면 깊이.
        private static int TopRelief(TerrainField field, int x, int z)
        {
            return field.ReliefAt(new Int3(x, field.WorldSize - 1, z));
        }
    }
}
