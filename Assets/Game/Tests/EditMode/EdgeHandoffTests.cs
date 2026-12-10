using System;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    public class EdgeHandoffTests
    {
        private const int SlotSize = 132;
        private const int Refine = 2;

        private static readonly Int3[] Normals =
        {
            new Int3(1, 0, 0), new Int3(-1, 0, 0), new Int3(0, 1, 0),
            new Int3(0, -1, 0), new Int3(0, 0, 1), new Int3(0, 0, -1),
        };

        [Test]
        public void EdgeHandoff_KeepsTheWorldPositionContinuousOnAllTwelveEdges()
        {
            int attempts = 0;
            float worst = 0f;
            string worstCase = string.Empty;
            foreach (int seed in new[] { 12345, 7 })
            {
                var terrain = new TerrainField(seed, SlotSize);
                CubePlacement placement = CubePlacement.CreateInitial();

                // 면 지형 생성이 느리므로 시드마다 면 6개를 한 번만 만든다.
                var surfaces = new DetailSurface[Normals.Length];
                for (int i = 0; i < Normals.Length; i++)
                {
                    surfaces[i] = new DetailSurface(terrain, placement, Normals[i], Refine);
                }

                for (int fromIndex = 0; fromIndex < Normals.Length; fromIndex++)
                {
                    Int3 normal = Normals[fromIndex];
                    DetailSurface from = surfaces[fromIndex];
                    FaceFrame frame = FaceFrame.ForNormal(normal, from.Width);
                    for (int toIndex = 0; toIndex < Normals.Length; toIndex++)
                    {
                        Int3 direction = Normals[toIndex];
                        if (Dot(direction, normal) != 0)
                        {
                            continue;
                        }

                        DetailSurface to = surfaces[toIndex];
                        bool toRight = Dot(direction, frame.Right) != 0;
                        bool positive = toRight ? Dot(direction, frame.Right) > 0 : Dot(direction, frame.Forward) > 0;
                        float edge = positive ? from.Width : 0f;
                        foreach (float fraction in new[] { 0.2f, 0.37f, 0.5f, 0.71f })
                        {
                            float along = from.Width * fraction;
                            float u = toRight ? edge : along;
                            float v = toRight ? along : edge;
                            Assert.That(from.IsInEdgeBand(u, v), Is.True, "경계는 둥근 띠 안이다");

                            int feet = from.HeightAt((int)Math.Floor(u), (int)Math.Floor(v));
                            FaceCrossing crossing = FaceCrossing.Plan(frame, direction, u, v, from.Width, 0f);
                            Assert.That(EdgeHandoff.TryResolve(to, crossing, out int nextFeet), Is.True);

                            attempts++;
                            SurfaceVector3 before = from.WorldPosition(u, feet, v);
                            SurfaceVector3 after = to.WorldPosition(crossing.U, nextFeet, crossing.V);
                            float distance = Distance(before, after);
                            if (distance > worst)
                            {
                                worst = distance;
                                worstCase = $"seed {seed} {normal}->{direction} along={along}";
                            }
                        }
                    }
                }
            }

            Assert.That(attempts, Is.EqualTo(2 * 24 * 4));
            Assert.That(worst, Is.LessThan(1f), $"넘김 직전·직후 월드 위치 차이 최대 {worst} ({worstCase})");
        }

        [Test]
        public void EdgeBand_CoversTheRoundedStripAndNotTheFlatMiddle()
        {
            var terrain = new TerrainField(12345, SlotSize);
            var surface = new DetailSurface(terrain, CubePlacement.CreateInitial(), new Int3(0, 1, 0), Refine);

            Assert.That(surface.EdgeBand, Is.EqualTo(terrain.EdgeRadius * Refine));
            Assert.That(surface.IsInEdgeBand(0f, surface.Width * 0.5f), Is.True);
            Assert.That(surface.IsInEdgeBand(surface.Width - 1f, surface.Width * 0.5f), Is.True);
            Assert.That(surface.IsInEdgeBand(surface.Width * 0.5f, surface.Width * 0.5f), Is.False);
        }

        private static float Distance(SurfaceVector3 a, SurfaceVector3 b)
        {
            float dx = a.X - b.X;
            float dy = a.Y - b.Y;
            float dz = a.Z - b.Z;
            return (float)Math.Sqrt((dx * dx) + (dy * dy) + (dz * dz));
        }

        private static int Dot(Int3 a, Int3 b)
        {
            return (a.X * b.X) + (a.Y * b.Y) + (a.Z * b.Z);
        }
    }
}
