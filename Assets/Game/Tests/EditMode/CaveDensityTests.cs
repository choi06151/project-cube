using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 동굴 입구·지하 굴 밀도: 실제 게임 스케일에서 큰 면(3×3 슬롯)을 돌아다니면 입구를 자주 만나야 한다.
    /// 개미굴(큰 입구)에 더해 슬롯마다 자연 동굴 입구가 있고, 전부 하나의 굴 망으로 이어지며 막힌 주머니가 없다.
    /// </summary>
    public class CaveDensityTests
    {
        // PROVISIONAL(확정 아님): 면당 입구 수 기대 범위(디렉터 요청: 한 큰 면에 8~14개).
        private const int MinEntrancesPerFace = 8;
        private const int MaxEntrancesPerFace = 14;
        private const int SmallSlot = 40;
        private const int MidSlot = SlotScale.BaselineSlotCells;
        private static readonly int[] SampleSeeds = { 12345, 1, 777 };

        // 면 위 입구의 슬롯 좌표(면의 두 축을 슬롯 크기로 나눈 값).
        private static (int Face, int SlotU, int SlotV) SlotOf(TerrainField field, Int3 cell)
        {
            int face = CaveNetworkTests.NearestFace(field, cell);
            int axis = face / 2;
            int[] c = { cell.X, cell.Y, cell.Z };
            int u = System.Math.Min(c[(axis + 1) % 3] / field.SlotSize, CubePlacement.AxisLength - 1);
            int v = System.Math.Min(c[(axis + 2) % 3] / field.SlotSize, CubePlacement.AxisLength - 1);
            return (face, u, v);
        }

        [Test]
        public void RealScale_EveryFace_HasEightToFourteenEntrances_AndEverySlotHasOne()
        {
            foreach (int seed in SampleSeeds)
            {
                var field = new TerrainField(seed, SlotScale.DefaultSlotCells);
                var perFace = new int[6];
                var perSlot = new HashSet<(int, int, int)>();
                foreach (Int3 entrance in field.CaveEntrances)
                {
                    (int face, int u, int v) = SlotOf(field, entrance);
                    perFace[face]++;
                    perSlot.Add((face, u, v));
                }

                for (int face = 0; face < 6; face++)
                {
                    Assert.That(perFace[face], Is.InRange(MinEntrancesPerFace, MaxEntrancesPerFace), $"시드 {seed}: 면 {face} 입구 수");
                    for (int u = 0; u < CubePlacement.AxisLength; u++)
                    {
                        for (int v = 0; v < CubePlacement.AxisLength; v++)
                        {
                            Assert.IsTrue(perSlot.Contains((face, u, v)), $"시드 {seed}: 면 {face} 슬롯 ({u},{v}) 에 입구가 없다");
                        }
                    }
                }
            }
        }

        [Test]
        public void RealScale_EveryFace_KeepsAtLeastOneColonyEntrance()
        {
            foreach (int seed in SampleSeeds)
            {
                var field = new TerrainField(seed, SlotScale.DefaultSlotCells);
                var colonies = new int[6];
                foreach (Int3 entrance in field.ColonyEntrances)
                {
                    colonies[CaveNetworkTests.NearestFace(field, entrance)]++;
                }

                for (int face = 0; face < 6; face++)
                {
                    Assert.That(colonies[face], Is.GreaterThanOrEqualTo(1), $"시드 {seed}: 면 {face} 개미굴");
                }

                Assert.That(field.CaveEntrances.Count, Is.EqualTo(field.ColonyEntrances.Count + field.NaturalCaves.Count), "전체 입구 = 개미굴 + 자연 동굴");
            }
        }

        [Test]
        public void RealScale_NoSealedPockets_AllCaveCellsFormOneNetworkFromColonyEntrances()
        {
            foreach (int seed in SampleSeeds)
            {
                var field = new TerrainField(seed, SlotScale.DefaultSlotCells);
                CaveNetwork caves = field.Caves;
                Assert.That(caves.OpenCellCount, Is.GreaterThan(100000), $"시드 {seed}: 굴 칸 수");
                Assert.AreEqual(caves.OpenCellCount, caves.CountCellsReachableFromEntrances(), $"시드 {seed}: 어떤 입구에서도 닿지 않는 막힌 굴 칸이 있다");
                Assert.AreEqual(caves.OpenCellCount, caves.CountCellsReachableFrom(caves.ColonyEntrances), $"시드 {seed}: 자연 동굴이 개미굴 망과 따로 떨어져 있다");
            }
        }

        [Test]
        public void RealScale_Entrances_AreNotOnLakeSurfaces()
        {
            foreach (int seed in SampleSeeds)
            {
                var field = new TerrainField(seed, SlotScale.DefaultSlotCells, BiomeMap.ForSeed(seed));
                foreach (Int3 entrance in field.CaveEntrances)
                {
                    Assert.IsFalse(field.IsSolid(entrance), $"시드 {seed}: 입구 {entrance} 가 막혀 있다");
                    Assert.AreEqual(0, field.WaterDepthAt(entrance), $"시드 {seed}: 입구 {entrance} 가 호수 수면 위에 있다");
                    Assert.IsFalse(field.IsWaterAt(entrance), $"시드 {seed}: 입구 {entrance} 가 호수다");
                }
            }
        }

        [Test]
        public void MidScale_EveryNaturalCave_CanBeWalkedFromItsMouthDownToItsChamber()
        {
            foreach (int seed in SampleSeeds)
            {
                var field = new TerrainField(seed, MidSlot);
                Assert.That(field.NaturalCaves.Count, Is.GreaterThanOrEqualTo(6 * 3), $"시드 {seed}: 자연 동굴 수");
                foreach (NaturalCave cave in field.NaturalCaves)
                {
                    Assert.IsFalse(field.IsSolid(cave.Entrance), $"시드 {seed}: 자연 동굴 입구 {cave.Entrance} 가 막혀 있다");
                    Assert.IsFalse(field.IsSolid(cave.Bottom), $"시드 {seed}: 자연 동굴 바닥 공동 {cave.Bottom} 가 막혀 있다");
                    Assert.IsTrue(
                        CaveNetworkTests.CanWalk(field, cave.Face, cave.Entrance, cave.Bottom),
                        $"시드 {seed}: 면 {cave.Face} 입구 {cave.Entrance} 에서 공동 {cave.Bottom} 까지 걸어 내려갈 수 없다");
                }
            }
        }

        [Test]
        public void MidScale_ColonyQueenRooms_StayWalkableWithTheExtraCaves()
        {
            var field = new TerrainField(12345, MidSlot);
            for (int colony = 0; colony < field.ColonyEntrances.Count; colony++)
            {
                Int3 entrance = field.ColonyEntrances[colony];
                CaveRoom queen = default;
                foreach (CaveRoom room in field.CaveRooms)
                {
                    if (room.ColonyId == colony && room.Kind == CaveRoomKind.Queen)
                    {
                        queen = room;
                    }
                }

                Assert.IsTrue(
                    CaveNetworkTests.CanWalk(field, CaveNetworkTests.NearestFace(field, entrance), entrance, queen.Center),
                    $"굴 {colony} 입구 {entrance} 에서 여왕방 {queen.Center} 까지 걸어갈 수 없다");
            }
        }

        [Test]
        public void SmallScale_EveryFace_HasAtLeastTwoEntrances_AndNaturalCavesStillBuild()
        {
            foreach (int seed in SampleSeeds)
            {
                var field = new TerrainField(seed, SmallSlot);
                var perFace = new int[6];
                foreach (Int3 entrance in field.CaveEntrances)
                {
                    perFace[CaveNetworkTests.NearestFace(field, entrance)]++;
                }

                for (int face = 0; face < 6; face++)
                {
                    Assert.That(perFace[face], Is.GreaterThanOrEqualTo(2), $"시드 {seed}: 면 {face} 입구 수(작은 스케일)");
                }

                Assert.That(field.NaturalCaves.Count, Is.GreaterThanOrEqualTo(6), $"시드 {seed}: 작은 스케일 자연 동굴 수");
                Assert.AreEqual(field.Caves.OpenCellCount, field.Caves.CountCellsReachableFromEntrances(), $"시드 {seed}: 작은 스케일 막힌 주머니");
            }
        }

        [Test]
        public void SameSeed_GivesTheSameEntrances()
        {
            var a = new TerrainField(12345, MidSlot);
            var b = new TerrainField(12345, MidSlot);
            Assert.AreEqual(a.CaveEntrances.Count, b.CaveEntrances.Count);
            for (int i = 0; i < a.CaveEntrances.Count; i++)
            {
                Assert.AreEqual(a.CaveEntrances[i], b.CaveEntrances[i], $"입구 {i}");
            }

            Assert.AreEqual(a.Caves.OpenCellCount, b.Caves.OpenCellCount);
        }
    }
}
