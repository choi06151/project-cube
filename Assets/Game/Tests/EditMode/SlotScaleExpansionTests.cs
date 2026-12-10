using System;
using CUBE.Player;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 작업 1(전체 슬롯 크기 3배 확장): 기준선 대비 3배 거리·9배 면적, 블록 크기·이동 속도 유지,
    /// 지형 기복 스케일 고정, 3×3×3 균등 슬롯·층 회전 복원 검증.
    /// </summary>
    public class SlotScaleExpansionTests
    {
        [Test]
        public void DefaultSlotCells_IsThreeTimesBaseline_AndSurfaceAreaIsNineTimes()
        {
            Assert.AreEqual(132, SlotScale.BaselineSlotCells);
            Assert.AreEqual(3, SlotScale.ExpansionFactor);
            Assert.AreEqual(396, SlotScale.DefaultSlotCells);
            Assert.AreEqual(2, SlotScale.DetailRefine);
            Assert.AreEqual(0.5f, SlotScale.BlockSize, 0.0001f);

            float baselineLength = SlotScale.SlotWorldLength(SlotScale.BaselineSlotCells);
            float expandedLength = SlotScale.SlotWorldLength(SlotScale.DefaultSlotCells);
            Assert.AreEqual(132f, baselineLength, 0.001f);
            Assert.AreEqual(396f, expandedLength, 0.001f);
            Assert.AreEqual(baselineLength * 3f, expandedLength, 0.001f);

            float baselineArea = SlotScale.SlotWorldArea(SlotScale.BaselineSlotCells);
            float expandedArea = SlotScale.SlotWorldArea(SlotScale.DefaultSlotCells);
            Assert.AreEqual(baselineArea * 9f, expandedArea, 0.01f);
        }

        [Test]
        public void FlatTraversalTime_TriplesAtConstantSpeed_ForExplorerAndPlayerMotion()
        {
            float baseExplorerTime = SlotScale.FlatTraversalSeconds(
                SlotScale.BaselineSlotCells,
                SlotScale.ExplorerWalkBlocksPerSecond);
            float expandedExplorerTime = SlotScale.FlatTraversalSeconds(
                SlotScale.DefaultSlotCells,
                SlotScale.ExplorerWalkBlocksPerSecond);

            Assert.AreEqual(15f, baseExplorerTime, 0.001f);
            Assert.AreEqual(45f, expandedExplorerTime, 0.001f);
            Assert.AreEqual(baseExplorerTime * 3f, expandedExplorerTime, 0.001f);

            float basePlayerTime = SlotScale.FlatTraversalSeconds(
                SlotScale.BaselineSlotCells,
                PlayerMotion.WalkSpeed);
            float expandedPlayerTime = SlotScale.FlatTraversalSeconds(
                SlotScale.DefaultSlotCells,
                PlayerMotion.WalkSpeed);

            Assert.AreEqual(basePlayerTime * 3f, expandedPlayerTime, 0.001f);
        }

        [Test]
        public void ExpandedTerrainField_KeepsFeatureScale_AndTriplesFlatBoundaryDistance()
        {
            var baseline = new TerrainField(12345, SlotScale.BaselineSlotCells);
            var expanded = new TerrainField(12345, SlotScale.DefaultSlotCells);

            Assert.AreEqual(SlotScale.DefaultSlotCells * 3, expanded.WorldSize);
            // 기존 언덕 높이·폭·모서리 곡률을 3배로 늘리지 않고 기준선 스케일을 유지한다.
            Assert.AreEqual(baseline.MaxRelief, expanded.MaxRelief);
            Assert.AreEqual(baseline.EdgeRadius, expanded.EdgeRadius);
            Assert.AreEqual(baseline.EverestHeight, expanded.EverestHeight);

            CubePlacement initial = CubePlacement.CreateInitial();
            var baseSurface = new DetailSurface(baseline, initial, new Int3(0, 1, 0), SlotScale.DetailRefine);
            var expSurface = new DetailSurface(expanded, initial, new Int3(0, 1, 0), SlotScale.DetailRefine);

            Assert.AreEqual(264, baseSurface.SlotWidth);
            Assert.AreEqual(792, expSurface.SlotWidth);

            // 가운데 슬롯(1,2,1)의 평탄한 기준선에서 양쪽 경계 간 실제 월드 거리 비교.
            SurfaceVector3 baseA = baseSurface.WorldPosition(baseSurface.SlotWidth, baseSurface.HeightAt(baseSurface.SlotWidth, baseSurface.Width / 2), baseSurface.Width / 2);
            SurfaceVector3 baseB = baseSurface.WorldPosition(baseSurface.SlotWidth * 2, baseSurface.HeightAt(baseSurface.SlotWidth * 2, baseSurface.Width / 2), baseSurface.Width / 2);
            float baseDist = HorizontalWorldDistance(baseA, baseB);

            SurfaceVector3 expA = expSurface.WorldPosition(expSurface.SlotWidth, expSurface.HeightAt(expSurface.SlotWidth, expSurface.Width / 2), expSurface.Width / 2);
            SurfaceVector3 expB = expSurface.WorldPosition(expSurface.SlotWidth * 2, expSurface.HeightAt(expSurface.SlotWidth * 2, expSurface.Width / 2), expSurface.Width / 2);
            float expDist = HorizontalWorldDistance(expA, expB);

            Assert.That(baseDist, Is.InRange(131f, 133f));
            Assert.That(expDist, Is.InRange(395f, 397f));
            Assert.That(expDist / baseDist, Is.InRange(2.98f, 3.02f));
        }

        [Test]
        public void ExpandedTerrainField_RotationMovesSlotsAndRestoresExactSurface()
        {
            var terrain = new TerrainField(12345, SlotScale.DefaultSlotCells);
            CubePlacement initial = CubePlacement.CreateInitial();
            CubePlacement rotated = initial.RotateLayer(Axis.Y, 2, 1);
            CubePlacement restored = rotated.RotateLayer(Axis.Y, 2, -1);

            var initSurface = new DetailSurface(terrain, initial, new Int3(0, 1, 0), 1);
            var rotSurface = new DetailSurface(terrain, rotated, new Int3(0, 1, 0), 1);
            var restSurface = new DetailSurface(terrain, restored, new Int3(0, 1, 0), 1);

            int differences = 0;
            for (int su = 0; su < 3; su++)
            {
                for (int sv = 0; sv < 3; sv++)
                {
                    int u = (su * terrain.SlotSize) + (terrain.SlotSize / 2);
                    int v = (sv * terrain.SlotSize) + (terrain.SlotSize / 2);
                    int hInit = initSurface.HeightAt(u, v);
                    int hRot = rotSurface.HeightAt(u, v);
                    int hRest = restSurface.HeightAt(u, v);
                    Assert.AreEqual(hInit, hRest, $"복원 불일치 ({u},{v})");
                    if (hInit != hRot)
                    {
                        differences++;
                    }
                }
            }

            Assert.That(differences, Is.GreaterThan(0), "층 회전 후 표면 높이가 이동해야 한다");
        }

        [Test]
        public void OverviewSampleStride_DividesDefaultSlotCellsCleanly()
        {
            int stride = SlotScale.OverviewSampleStride(SlotScale.DefaultSlotCells);
            Assert.That(stride, Is.GreaterThanOrEqualTo(3));
            Assert.AreEqual(0, SlotScale.DefaultSlotCells % stride);
            Assert.AreEqual(1, SlotScale.OverviewSampleStride(16));
        }

        private static float HorizontalWorldDistance(SurfaceVector3 a, SurfaceVector3 b)
        {
            float dx = (b.X - a.X) * SlotScale.BlockSize;
            float dz = (b.Z - a.Z) * SlotScale.BlockSize;
            return (float)Math.Sqrt((dx * dx) + (dz * dz));
        }
    }
}
