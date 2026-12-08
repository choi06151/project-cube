using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// PRD §4 검증 기준 3(회전 후 복원)과 7(지형이 슬롯과 함께 이동)의 배치 계산 부분.
    /// </summary>
    public class CubePlacementTests
    {
        private static readonly Axis[] AllAxes = { Axis.X, Axis.Y, Axis.Z };

        [Test]
        public void CreateInitial_HasTwentySevenSlots_WithCoreAtCenter()
        {
            CubePlacement placement = CubePlacement.CreateInitial();

            Assert.AreEqual(27, CubePlacement.SlotCount);
            Assert.AreEqual(new Int3(1, 1, 1), CubePlacement.CorePosition);
            Assert.AreEqual(CubePlacement.CoreSlotId, placement.SlotIdAt(CubePlacement.CorePosition));
            Assert.IsTrue(CubePlacement.IsCoreSlot(CubePlacement.CoreSlotId));
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                SlotPose pose = placement.GetPose(id);
                Assert.AreEqual(CubePlacement.OriginalPositionOf(id), pose.Position, $"슬롯 {id}");
                Assert.AreEqual(Orientation.Identity, pose.Orientation, $"슬롯 {id}");
                Assert.AreEqual(id, CubePlacement.IdOf(pose.Position));
            }
        }

        [Test]
        public void RotateLayer_FourQuarterTurns_RestoresPlacement_ForEveryAxisAndLayer()
        {
            CubePlacement start = CubePlacement.CreateInitial();

            foreach (Axis axis in AllAxes)
            {
                for (int layer = 0; layer < CubePlacement.AxisLength; layer++)
                {
                    CubePlacement turned = start
                        .RotateLayer(axis, layer, 1)
                        .RotateLayer(axis, layer, 1)
                        .RotateLayer(axis, layer, 1)
                        .RotateLayer(axis, layer, 1);

                    Assert.IsTrue(turned.IsSameAs(start), $"축 {axis}, 층 {layer}");
                }
            }
        }

        [Test]
        public void RotateLayer_ThenOppositeTurn_RestoresPlacement_ForEveryAxisAndLayer()
        {
            CubePlacement start = CubePlacement.CreateInitial();

            foreach (Axis axis in AllAxes)
            {
                for (int layer = 0; layer < CubePlacement.AxisLength; layer++)
                {
                    CubePlacement back = start.RotateLayer(axis, layer, 1).RotateLayer(axis, layer, -1);

                    Assert.IsTrue(back.IsSameAs(start), $"축 {axis}, 층 {layer}");
                }
            }
        }

        [Test]
        public void RotateLayer_ChangesPlacement_ForEveryAxisAndLayer()
        {
            CubePlacement start = CubePlacement.CreateInitial();

            foreach (Axis axis in AllAxes)
            {
                for (int layer = 0; layer < CubePlacement.AxisLength; layer++)
                {
                    CubePlacement turned = start.RotateLayer(axis, layer, 1);

                    Assert.IsFalse(turned.IsSameAs(start), $"축 {axis}, 층 {layer}");
                }
            }
        }

        [Test]
        public void RotateLayer_MovesSlotToExpectedPosition()
        {
            CubePlacement start = CubePlacement.CreateInitial();

            // X 축 층 0, +90°: 중심 기준 (x, y, z) -> (x, -z, y). (0,1,2) -> (0,0,1)
            CubePlacement turnedX = start.RotateLayer(Axis.X, 0, 1);
            Assert.AreEqual(new Int3(0, 0, 1), turnedX.GetPose(CubePlacement.IdOf(new Int3(0, 1, 2))).Position);

            // Y 축 층 1, +90°: (x, y, z) -> (z, y, -x). (2,1,0) -> (0,1,0)
            CubePlacement turnedY = start.RotateLayer(Axis.Y, 1, 1);
            Assert.AreEqual(new Int3(0, 1, 0), turnedY.GetPose(CubePlacement.IdOf(new Int3(2, 1, 0))).Position);

            // Z 축 층 2, +90°: (x, y, z) -> (-y, x, z). (1,2,2) -> (0,1,2)
            CubePlacement turnedZ = start.RotateLayer(Axis.Z, 2, 1);
            Assert.AreEqual(new Int3(0, 1, 2), turnedZ.GetPose(CubePlacement.IdOf(new Int3(1, 2, 2))).Position);
        }

        [Test]
        public void RotateLayer_OnlyMovesTheTurnedLayer()
        {
            CubePlacement start = CubePlacement.CreateInitial();

            foreach (Axis axis in AllAxes)
            {
                for (int layer = 0; layer < CubePlacement.AxisLength; layer++)
                {
                    CubePlacement turned = start.RotateLayer(axis, layer, 1);
                    int changed = 0;
                    for (int id = 0; id < CubePlacement.SlotCount; id++)
                    {
                        bool inLayer = start.GetPose(id).Position.Get(axis) == layer;
                        bool same = turned.GetPose(id).Position == start.GetPose(id).Position
                            && turned.GetPose(id).Orientation == start.GetPose(id).Orientation;
                        if (!inLayer)
                        {
                            Assert.IsTrue(same, $"층 밖 슬롯 {id} 이 움직였다 (축 {axis}, 층 {layer})");
                        }
                        else if (!same)
                        {
                            changed++;
                        }
                    }

                    // 층 안 슬롯은 모두 방향이 바뀐다(위치가 그대로인 중심 슬롯 포함).
                    Assert.AreEqual(9, changed, $"축 {axis}, 층 {layer}");
                }
            }
        }

        [Test]
        public void RotateLayer_MiddleLayer_KeepsCoreAtCenterButTurnsIt()
        {
            CubePlacement start = CubePlacement.CreateInitial();

            foreach (Axis axis in AllAxes)
            {
                CubePlacement turned = start.RotateLayer(axis, 1, 1);
                SlotPose core = turned.GetPose(CubePlacement.CoreSlotId);

                Assert.AreEqual(CubePlacement.CorePosition, core.Position, $"축 {axis}");
                Assert.AreEqual(Orientation.Rotation(axis, 1), core.Orientation, $"축 {axis}");
            }
        }

        [Test]
        public void RotateLayer_OuterLayer_LeavesCoreUntouched()
        {
            CubePlacement start = CubePlacement.CreateInitial();

            foreach (Axis axis in AllAxes)
            {
                foreach (int layer in new[] { 0, 2 })
                {
                    SlotPose core = start.RotateLayer(axis, layer, 1).GetPose(CubePlacement.CoreSlotId);

                    Assert.AreEqual(CubePlacement.CorePosition, core.Position, $"축 {axis}, 층 {layer}");
                    Assert.AreEqual(Orientation.Identity, core.Orientation, $"축 {axis}, 층 {layer}");
                }
            }
        }

        [Test]
        public void RotateLayer_ManyRandomTurns_KeepsTwentySevenDistinctPositions()
        {
            List<ScrambleHelper.Move> moves = ScrambleHelper.CreateMoves(2024, 80);
            CubePlacement placement = CubePlacement.CreateInitial();

            for (int i = 0; i < moves.Count; i++)
            {
                placement = placement.RotateLayer(moves[i].Axis, moves[i].LayerIndex, moves[i].QuarterTurns);

                var seen = new HashSet<Int3>();
                for (int id = 0; id < CubePlacement.SlotCount; id++)
                {
                    Assert.IsTrue(seen.Add(placement.GetPose(id).Position), $"{i}번째 회전 뒤 칸 {placement.GetPose(id).Position} 중복");
                }

                Assert.AreEqual(CubePlacement.CorePosition, placement.GetPose(CubePlacement.CoreSlotId).Position, $"{i}번째 회전 뒤 코어 이동");
            }
        }

        [Test]
        public void RotateLayer_ManyRandomTurns_ThenReversed_RestoresPlacement()
        {
            CubePlacement start = CubePlacement.CreateInitial();
            List<ScrambleHelper.Move> moves = ScrambleHelper.CreateMoves(7, 60);

            CubePlacement scrambled = ScrambleHelper.Apply(start, moves);
            CubePlacement restored = ScrambleHelper.ApplyReversed(scrambled, moves);

            Assert.IsFalse(scrambled.IsSameAs(start), "섞은 배치가 최초와 같으면 테스트가 의미 없다");
            Assert.IsTrue(restored.IsSameAs(start));
        }

        [Test]
        public void RotateLayer_DoesNotChangeTheOriginalPlacement()
        {
            CubePlacement start = CubePlacement.CreateInitial();

            start.RotateLayer(Axis.X, 0, 1);

            Assert.IsTrue(start.IsSameAs(CubePlacement.CreateInitial()));
        }

        [Test]
        public void RotateLayer_InvalidLayerIndex_Throws()
        {
            CubePlacement start = CubePlacement.CreateInitial();

            Assert.Throws<System.ArgumentOutOfRangeException>(() => start.RotateLayer(Axis.X, -1, 1));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => start.RotateLayer(Axis.X, 3, 1));
        }
    }
}
