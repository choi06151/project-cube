using System;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    public class RoundedSurfaceTests
    {
        private const int SlotSize = 132;
        private const float Tolerance = 0.0001f;

        [Test]
        public void AdjacentFaceSamples_AgreeAlongAllTwelveRoundedEdges()
        {
            var terrain = new TerrainField(12345, SlotSize);
            var surface = new RoundedSurface(terrain, CubePlacement.CreateInitial(), 2);
            int width = terrain.WorldSize * 2;
            float half = width * 0.5f;

            foreach (Int3 firstNormal in FaceNormals())
            {
                foreach (Int3 secondNormal in FaceNormals())
                {
                    if (Dot(firstNormal, secondNormal) != 0)
                    {
                        continue;
                    }

                    Int3 along = Cross(firstNormal, secondNormal);
                    foreach (int sign in new[] { -1, 1 })
                    {
                        var edgePoint = new SurfaceVector3(
                            firstNormal.X * half + secondNormal.X * half,
                            firstNormal.Y * half + secondNormal.Y * half,
                            firstNormal.Z * half + secondNormal.Z * half);
                        edgePoint = Add(edgePoint, Scale(along, sign * (half * 0.4f)));

                        RoundedSurfacePoint first = SampleAt(surface, width, half, firstNormal, edgePoint);
                        RoundedSurfacePoint second = SampleAt(surface, width, half, secondNormal, edgePoint);

                        AssertVector(first.Position, second.Position, $"{firstNormal} to {secondNormal}, edge sign {sign}");
                        AssertVector(first.Normal, second.Normal, $"normal {firstNormal} to {secondNormal}, edge sign {sign}");
                    }
                }
            }
        }

        [Test]
        public void TerrainSurfacePositions_StayCloseAcrossTheTopToEastEdge()
        {
            var terrain = new TerrainField(12345, SlotSize);
            CubePlacement placement = CubePlacement.CreateInitial();
            var top = new DetailSurface(terrain, placement, new Int3(0, 1, 0), 2);
            var east = new DetailSurface(terrain, placement, new Int3(1, 0, 0), 2);
            int width = top.Width;
            int along = width / 2;
            var topPoint = top.WorldPosition(width, top.HeightAt(width - 1, along), along);
            var eastPoint = east.WorldPosition(0, east.HeightAt(0, along), along);
            float distance = Distance(topPoint, eastPoint);

            Assert.That(distance, Is.LessThan(2f), $"지면 높이 top={top.HeightAt(width - 1, along)}, east={east.HeightAt(0, along)}, gap={distance}");
        }

        [Test]
        public void FaceCrossing_MapsPlayerToTheSameRoundedEdgePoint()
        {
            var terrain = new TerrainField(12345, SlotSize);
            CubePlacement placement = CubePlacement.CreateInitial();
            var top = new DetailSurface(terrain, placement, new Int3(0, 1, 0), 2);
            var east = new DetailSurface(terrain, placement, new Int3(1, 0, 0), 2);
            int width = top.Width;
            float u = width - 0.5f;
            float v = width * 0.5f;
            FaceCrossing crossing = FaceCrossing.Plan(FaceFrame.ForNormal(new Int3(0, 1, 0), width), new Int3(1, 0, 0), u, v, width, 0.5f);
            int topHeight = top.HeightAt(width - 1, (int)v);
            int eastU = Math.Max(0, Math.Min(east.Width - 1, (int)crossing.U));
            int eastV = Math.Max(0, Math.Min(east.Width - 1, (int)crossing.V));
            SurfaceVector3 from = top.WorldPosition(u, topHeight, v);
            SurfaceVector3 to = east.WorldPosition(crossing.U, east.HeightAt(eastU, eastV), crossing.V);

            Assert.That(Distance(from, to), Is.LessThan(1f),
                "작은 발 반경을 넘기는 동안 면 경계에서 건너뛰는 거리는 상세 블록 하나보다 작아야 한다.");
        }

        [Test]
        public void FaceCrossing_PreservesDistanceFromTheRoundedEdge()
        {
            int width = SlotSize * 3 * 2;
            FaceFrame top = FaceFrame.ForNormal(new Int3(0, 1, 0), width);
            float distanceFromEdge = 1.25f;
            FaceCrossing crossing = FaceCrossing.Plan(
                top,
                new Int3(1, 0, 0),
                width - distanceFromEdge,
                width * 0.4f,
                width,
                0.5f);

            Assert.That(crossing.U, Is.EqualTo(distanceFromEdge).Within(Tolerance),
                "옆면 진입 좌표는 현재 위치의 모서리까지 남은 거리를 유지해야 한다.");
            Assert.That(crossing.V, Is.EqualTo(width * 0.4f).Within(Tolerance),
                "모서리를 따라가는 좌표는 바뀌면 안 된다.");
        }

        private static RoundedSurfacePoint SampleAt(RoundedSurface surface, int width, float half, Int3 normal, SurfaceVector3 point)
        {
            FaceFrame frame = FaceFrame.ForNormal(normal, width);
            float u = Dot(point, frame.Right) + half;
            float v = Dot(point, frame.Forward) + half;
            return surface.Sample(normal, u, v);
        }

        private static Int3[] FaceNormals()
        {
            return new[]
            {
                new Int3(1, 0, 0), new Int3(-1, 0, 0),
                new Int3(0, 1, 0), new Int3(0, -1, 0),
                new Int3(0, 0, 1), new Int3(0, 0, -1),
            };
        }

        private static int Dot(Int3 left, Int3 right)
        {
            return (left.X * right.X) + (left.Y * right.Y) + (left.Z * right.Z);
        }

        private static float Dot(SurfaceVector3 left, Int3 right)
        {
            return (left.X * right.X) + (left.Y * right.Y) + (left.Z * right.Z);
        }

        private static Int3 Cross(Int3 left, Int3 right)
        {
            return new Int3(
                (left.Y * right.Z) - (left.Z * right.Y),
                (left.Z * right.X) - (left.X * right.Z),
                (left.X * right.Y) - (left.Y * right.X));
        }

        private static SurfaceVector3 Add(SurfaceVector3 left, SurfaceVector3 right)
        {
            return new SurfaceVector3(left.X + right.X, left.Y + right.Y, left.Z + right.Z);
        }

        private static SurfaceVector3 Scale(Int3 value, float scale)
        {
            return new SurfaceVector3(value.X * scale, value.Y * scale, value.Z * scale);
        }

        private static void AssertVector(SurfaceVector3 actual, SurfaceVector3 expected, string message)
        {
            Assert.That(Math.Abs(actual.X - expected.X), Is.LessThan(Tolerance), $"{message}: x");
            Assert.That(Math.Abs(actual.Y - expected.Y), Is.LessThan(Tolerance), $"{message}: y");
            Assert.That(Math.Abs(actual.Z - expected.Z), Is.LessThan(Tolerance), $"{message}: z");
        }

        private static float Distance(SurfaceVector3 first, SurfaceVector3 second)
        {
            float x = first.X - second.X;
            float y = first.Y - second.Y;
            float z = first.Z - second.Z;
            return (float)Math.Sqrt((x * x) + (y * y) + (z * z));
        }
    }
}
