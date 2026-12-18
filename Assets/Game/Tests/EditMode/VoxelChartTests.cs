using System;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>복셀 선형 좌표계(큐브 칸 공통 공간): 모든 면이 같은 3D 점을 같은 위치로 읽는다.</summary>
    public class VoxelChartTests
    {
        private const int Seed = 12345;
        private const int SlotCells = 16;

        private static readonly Int3[] Normals =
        {
            new Int3(1, 0, 0), new Int3(-1, 0, 0), new Int3(0, 1, 0), new Int3(0, -1, 0), new Int3(0, 0, 1), new Int3(0, 0, -1),
        };

        private static DetailSurface Create(Int3 normal, bool linear)
        {
            var terrain = new TerrainField(Seed, SlotCells);
            var surface = new DetailSurface(terrain, CubePlacement.CreateInitial(), normal, 2);
            surface.LinearChart = linear;
            return surface;
        }

        [Test]
        public void LinearChart_IsOffByDefault_AndKeepsRoundedMapping()
        {
            DetailSurface surface = Create(new Int3(0, 1, 0), false);
            SurfaceVector3 old = surface.WorldPosition(100.5f, surface.HeightAt(100, 100), 100.5f);
            surface.LinearChart = true;
            SurfaceVector3 chart = surface.WorldPosition(100.5f, surface.HeightAt(100, 100), 100.5f);
            surface.LinearChart = false;
            SurfaceVector3 again = surface.WorldPosition(100.5f, surface.HeightAt(100, 100), 100.5f);
            Assert.AreEqual(old.Y, again.Y, 1e-4f);
            // 선형 좌표의 높이는 열 높이에서 면 반변을 뺀 값 그대로다(상대 보정 없음).
            Assert.AreEqual(surface.HeightAt(100, 100) - (surface.Width * 0.5f), chart.Y, 1e-3f);
        }

        [Test]
        public void ChartPosition_RoundTrips_ThroughFaceCoordinates()
        {
            foreach (Int3 normal in Normals)
            {
                DetailSurface surface = Create(normal, true);
                SurfaceVector3 p = surface.WorldPosition(37.25f, 410.5f, 801.75f);
                surface.ChartFaceCoordinates(p, out float u, out float h, out float v);
                Assert.AreEqual(37.25f, u, 1e-3f, normal.ToString());
                Assert.AreEqual(410.5f, h, 1e-3f, normal.ToString());
                Assert.AreEqual(801.75f, v, 1e-3f, normal.ToString());
            }
        }

        [Test]
        public void SamePoint_ReadsTheSameInEveryFace()
        {
            DetailSurface top = Create(new Int3(0, 1, 0), true);
            SurfaceVector3 p = top.WorldPosition(20.5f, 700f, 300.5f);
            foreach (Int3 normal in Normals)
            {
                DetailSurface other = Create(normal, true);
                other.ChartFaceCoordinates(p, out float u, out float h, out float v);
                SurfaceVector3 q = other.WorldPosition(u, h, v);
                Assert.AreEqual(p.X, q.X, 1e-3f, normal.ToString());
                Assert.AreEqual(p.Y, q.Y, 1e-3f, normal.ToString());
                Assert.AreEqual(p.Z, q.Z, 1e-3f, normal.ToString());
            }
        }

        [Test]
        public void ChartPosition_MatchesVoxelCellCenters_InCoarseUnits()
        {
            DetailSurface surface = Create(new Int3(1, 0, 0), true);
            // 칸 (cu, ch, cv) 의 낮은 모서리(칸 단위)는 월드 칸 중심 좌표 - 0.5 와 같다.
            var faceCell = new Int3(5, 9, 11);
            Int3 world = surface.FaceCellToWorldCell(faceCell);
            float half = (surface.CoarseWidthInCells - 1) * 0.5f;
            SurfaceVector3 p = surface.WorldPosition(faceCell.X * 2f + 1f, faceCell.Y * 2f + 1f, faceCell.Z * 2f + 1f);
            // 거친 칸 중심(블록 단위 2배 해상도의 한가운데)은 월드 칸 중심이다.
            Assert.AreEqual(world.X - half, p.X / 2f, 1e-3f);
            Assert.AreEqual(world.Y - half, p.Y / 2f, 1e-3f);
            Assert.AreEqual(world.Z - half, p.Z / 2f, 1e-3f);
        }

        [Test]
        public void BodyNormal_IsRadialOnTheRoundedEdge_AndAxisOnTheFlat()
        {
            DetailSurface surface = Create(new Int3(0, 1, 0), true);
            float half = surface.Width * 0.5f;
            float inner = half - surface.EdgeBand;
            SurfaceVector3 flat = surface.BodyNormalAt(new SurfaceVector3(0f, half - 3f, 0f));
            Assert.AreEqual(1f, flat.Y, 1e-4f);
            // 위·+x 모서리 호의 45도 점.
            float c = inner + (surface.EdgeBand * 0.7071f);
            SurfaceVector3 diagonal = surface.BodyNormalAt(new SurfaceVector3(c, c, 0f));
            Assert.AreEqual(0.7071f, diagonal.X, 1e-3f);
            Assert.AreEqual(0.7071f, diagonal.Y, 1e-3f);
        }

        [Test]
        public void Owner_SwitchesAtTheDiagonalOfTheRoundedEdge()
        {
            DetailSurface surface = Create(new Int3(0, 1, 0), true);
            float half = surface.Width * 0.5f;
            float inner = half - surface.EdgeBand;
            Assert.AreEqual(new Int3(0, 1, 0), surface.ChartOwner(new SurfaceVector3(inner + 5f, half - 2f, 0f)));
            Assert.AreEqual(new Int3(1, 0, 0), surface.ChartOwner(new SurfaceVector3(half - 2f, inner + 5f, 0f)));
            Assert.AreEqual(new Int3(0, 0, -1), surface.ChartOwner(new SurfaceVector3(0f, 0f, -half + 1f)));
        }
    }
}
