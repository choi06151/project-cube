using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// PRD §4 검증 기준 6: 시작 위치 빛이 회전 전후로 월드 좌표에 고정되어 있다.
    /// 빛 칸은 월드 시드에서 정해진다(시드를 바꾸면 빛 위치도 바뀐다).
    /// </summary>
    public class StartLightTests
    {
        private static readonly Axis[] AllAxes = { Axis.X, Axis.Y, Axis.Z };
        private static readonly int[] SampleSeeds = { 12345, 1, 99, 2026, 777777 };

        [Test]
        public void ForSeed_SameSeed_GivesSameCell()
        {
            foreach (int seed in SampleSeeds)
            {
                Assert.AreEqual(StartLight.ForSeed(seed).Cell, StartLight.ForSeed(seed).Cell, $"시드 {seed}");
            }
        }

        [Test]
        public void ForSeed_Cell_IsInsideCube_AndNeverTheCore()
        {
            for (int seed = -50; seed < 2000; seed++)
            {
                Int3 cell = StartLight.ForSeed(seed).Cell;

                Assert.That(cell.X, Is.InRange(0, CubePlacement.AxisLength - 1), $"시드 {seed}");
                Assert.That(cell.Y, Is.InRange(0, CubePlacement.AxisLength - 1), $"시드 {seed}");
                Assert.That(cell.Z, Is.InRange(0, CubePlacement.AxisLength - 1), $"시드 {seed}");
                Assert.AreNotEqual(CubePlacement.CorePosition, cell, $"시드 {seed}");
            }
        }

        [Test]
        public void ForSeed_Cell_IsAlwaysOnAFaceTheCameraSees_TopOrFrontSides()
        {
            for (int seed = -50; seed < 3000; seed++)
            {
                Int3 cell = StartLight.ForSeed(seed).Cell;

                Assert.IsTrue(StartLight.IsOnVisibleFace(cell), $"시드 {seed}, 칸 {cell} 은 위·앞·옆 면에 닿지 않는다");
            }
        }

        [Test]
        public void IsOnVisibleFace_MatchesTopAndTwoFrontSides()
        {
            int visible = 0;
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                Int3 cell = CubePlacement.OriginalPositionOf(id);
                bool expected = cell.Y == 2 || cell.X == 0 || cell.Z == 0;
                Assert.AreEqual(expected, StartLight.IsOnVisibleFace(cell), $"칸 {cell}");
                if (expected && id != CubePlacement.CoreSlotId)
                {
                    visible++;
                }
            }

            Assert.AreEqual(19, visible, "코어를 뺀 보이는 칸은 19개");
        }

        [Test]
        public void ForSeed_DifferentSeeds_ReachAllNineteenVisibleCells()
        {
            var cells = new HashSet<Int3>();
            for (int seed = 0; seed < 3000; seed++)
            {
                cells.Add(StartLight.ForSeed(seed).Cell);
            }

            Assert.AreEqual(19, cells.Count, "보이는 19칸이 모두 나와야 한다");
        }

        [Test]
        public void ForSeed_ConsecutiveSeeds_ChangeTheCell()
        {
            int changed = 0;
            for (int seed = 0; seed < 100; seed++)
            {
                if (StartLight.ForSeed(seed).Cell != StartLight.ForSeed(seed + 1).Cell)
                {
                    changed++;
                }
            }

            Assert.That(changed, Is.GreaterThan(80), "이웃한 시드끼리 빛 칸이 거의 항상 달라야 한다");
        }

        [Test]
        public void InitialPlacement_SlotUnderLight_IsTheSlotAtTheLightCell()
        {
            CubePlacement placement = CubePlacement.CreateInitial();

            foreach (int seed in SampleSeeds)
            {
                StartLight light = StartLight.ForSeed(seed);

                Assert.AreEqual(placement.SlotIdAt(light.Cell), light.SlotIdUnder(placement), $"시드 {seed}");
            }
        }

        [Test]
        public void RotateLayerThroughLightCell_ChangesSlotUnderLight()
        {
            CubePlacement start = CubePlacement.CreateInitial();

            foreach (int seed in SampleSeeds)
            {
                StartLight light = StartLight.ForSeed(seed);
                int before = light.SlotIdUnder(start);
                int changedAxes = 0;
                foreach (Axis axis in AllAxes)
                {
                    CubePlacement turned = start.RotateLayer(axis, light.Cell.Get(axis), 1);
                    if (light.SlotIdUnder(turned) != before)
                    {
                        changedAxes++;
                    }
                }

                // 빛 칸이 어느 축의 회전축 위(면 중심)에 있으면 그 축 회전에선 슬롯이 안 바뀐다. 모서리·변 칸이면 세 축 모두 바뀐다.
                Assert.That(changedAxes, Is.GreaterThanOrEqualTo(2), $"시드 {seed}, 빛 칸 {light.Cell}");
            }
        }

        [Test]
        public void RotateLayerNotContainingLightCell_KeepsSlotUnderLight()
        {
            CubePlacement start = CubePlacement.CreateInitial();

            foreach (int seed in SampleSeeds)
            {
                StartLight light = StartLight.ForSeed(seed);
                int before = light.SlotIdUnder(start);
                foreach (Axis axis in AllAxes)
                {
                    for (int layer = 0; layer < CubePlacement.AxisLength; layer++)
                    {
                        if (layer == light.Cell.Get(axis))
                        {
                            continue;
                        }

                        CubePlacement turned = start.RotateLayer(axis, layer, 1);

                        Assert.AreEqual(before, light.SlotIdUnder(turned), $"시드 {seed}, {axis} 축 {layer}층은 빛 칸을 지나지 않는다");
                    }
                }
            }
        }

        [Test]
        public void AfterManyRandomTurns_SlotUnderLight_IsAlwaysTheSlotLocatedAtTheLightCell()
        {
            foreach (int seed in SampleSeeds)
            {
                StartLight light = StartLight.ForSeed(seed);
                var moves = ScrambleHelper.CreateMoves(seed, 30);
                CubePlacement placement = CubePlacement.CreateInitial();
                for (int i = 0; i < moves.Count; i++)
                {
                    placement = placement.RotateLayer(moves[i].Axis, moves[i].LayerIndex, moves[i].QuarterTurns);

                    int slotId = light.SlotIdUnder(placement);
                    Assert.AreEqual(light.Cell, placement.GetPose(slotId).Position, $"시드 {seed}, {i + 1}번째 회전 뒤 빛 아래 슬롯이 빛 칸에 없다");
                }
            }
        }

        [Test]
        public void RotateAndReverse_RestoresSlotUnderLight()
        {
            var moves = ScrambleHelper.CreateMoves(7, 25);
            CubePlacement start = CubePlacement.CreateInitial();
            CubePlacement restored = ScrambleHelper.ApplyReversed(ScrambleHelper.Apply(start, moves), moves);
            StartLight light = StartLight.ForSeed(12345);

            Assert.AreEqual(light.SlotIdUnder(start), light.SlotIdUnder(restored));
        }
    }
}
