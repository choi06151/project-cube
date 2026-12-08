using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 큐브의 여섯 면 어디에 서든 같은 방식으로 걷기 위한 좌표 변환(<see cref="FaceFrame"/>)과 바닥 찾기(<see cref="FaceWalker"/>).
    /// </summary>
    public class FaceWalkTests
    {
        private const int Size = 12;

        private static readonly Int3[] Normals =
        {
            new Int3(1, 0, 0), new Int3(-1, 0, 0),
            new Int3(0, 1, 0), new Int3(0, -1, 0),
            new Int3(0, 0, 1), new Int3(0, 0, -1),
        };

        [Test]
        public void ForNormal_EveryFace_HasRightHandedAxes()
        {
            foreach (Int3 normal in Normals)
            {
                FaceFrame frame = FaceFrame.ForNormal(normal, Size);

                Assert.AreEqual(normal, frame.Up);
                Assert.AreEqual(frame.Right, Cross(frame.Up, frame.Forward), $"면 {normal}");
            }
        }

        [Test]
        public void ForNormal_NotAUnitAxis_Throws()
        {
            Assert.Throws<System.ArgumentException>(() => FaceFrame.ForNormal(new Int3(1, 1, 0), Size));
            Assert.Throws<System.ArgumentException>(() => FaceFrame.ForNormal(new Int3(0, 0, 0), Size));
        }

        [Test]
        public void ToWorldCell_TopHeight_LandsOnThatOuterFace()
        {
            foreach (Int3 normal in Normals)
            {
                FaceFrame frame = FaceFrame.ForNormal(normal, Size);
                for (int u = 0; u < Size; u++)
                {
                    for (int v = 0; v < Size; v++)
                    {
                        Int3 world = frame.ToWorldCell(new Int3(u, Size - 1, v));
                        int along = (world.X * normal.X) + (world.Y * normal.Y) + (world.Z * normal.Z);
                        Assert.AreEqual(normal.X + normal.Y + normal.Z > 0 ? Size - 1 : 0, along, $"면 {normal} ({u},{v})");
                    }
                }
            }
        }

        [Test]
        public void ToWorldCell_ThenToFaceCell_RoundTripsEveryCell()
        {
            foreach (Int3 normal in Normals)
            {
                FaceFrame frame = FaceFrame.ForNormal(normal, Size);
                var seen = new HashSet<Int3>();
                for (int u = 0; u < Size; u++)
                {
                    for (int h = 0; h < Size; h++)
                    {
                        for (int v = 0; v < Size; v++)
                        {
                            var face = new Int3(u, h, v);
                            Int3 world = frame.ToWorldCell(face);
                            Assert.IsTrue((uint)world.X < Size && (uint)world.Y < Size && (uint)world.Z < Size, $"{world}");
                            Assert.AreEqual(face, frame.ToFaceCell(world));
                            seen.Add(world);
                        }
                    }
                }

                Assert.AreEqual(Size * Size * Size, seen.Count);
            }
        }

        [Test]
        public void TryStand_FlatGround_WorksOnEveryFace()
        {
            foreach (Int3 normal in Normals)
            {
                var ground = new Ground(normal, (u, v) => 5);

                Assert.IsTrue(ground.Walker.TryStand(4.5f, 4.5f, 5, out int feet), $"면 {normal}");
                Assert.AreEqual(5, feet);
            }
        }

        [Test]
        public void TryStand_ClimbsOneStepButNotTwo()
        {
            var ground = new Ground(Normals[2], (u, v) => u >= 8 ? 8 : u >= 6 ? 6 : 5);

            Assert.IsTrue(ground.Walker.TryStand(6.5f, 4.5f, 5, out int feet));
            Assert.AreEqual(6, feet);
            Assert.IsFalse(ground.Walker.TryStand(8.5f, 4.5f, 6, out _));
        }

        [Test]
        public void TryStand_DropsThreeButNotFour()
        {
            var ground = new Ground(Normals[5], (u, v) => u >= 8 ? 2 : u >= 6 ? 3 : 6);

            Assert.IsTrue(ground.Walker.TryStand(6.5f, 4.5f, 6, out int feet));
            Assert.AreEqual(3, feet);
            Assert.IsFalse(ground.Walker.TryStand(8.5f, 4.5f, 6, out _));
        }

        [Test]
        public void TryStand_NeedsTwoCellsOfHeadroom()
        {
            var ground = new Ground(Normals[2], (u, v) => 5);
            ground.Add(4, 6, 4);

            Assert.IsFalse(ground.Walker.TryStand(4.5f, 4.5f, 5, out _));
        }

        [Test]
        public void TryStand_FootprintHangingOffTheFace_IsBlocked()
        {
            var ground = new Ground(Normals[1], (u, v) => 5);

            Assert.IsFalse(ground.Walker.TryStand(0.1f, 4.5f, 5, out _));
            Assert.IsFalse(ground.Walker.TryStand(4.5f, Size - 0.1f, 5, out _));
        }

        [Test]
        public void TryFindSurface_ReturnsTopmostFloor()
        {
            var ground = new Ground(Normals[0], (u, v) => 4);
            ground.Add(3, 8, 3);

            Assert.IsTrue(ground.Walker.TryFindSurface(3, 3, out int feet));
            Assert.AreEqual(9, feet);
            Assert.IsFalse(ground.Walker.TryFindSurface(-1, 3, out _));
        }

        private static Int3 Cross(Int3 a, Int3 b)
        {
            return new Int3((a.Y * b.Z) - (a.Z * b.Y), (a.Z * b.X) - (a.X * b.Z), (a.X * b.Y) - (a.Y * b.X));
        }

        // 면 좌표로 만든 시험 지면: 열 (u, v) 은 높이 height(u, v) 아래가 모두 고체다. Add 로 칸을 더 놓는다.
        private sealed class Ground
        {
            private readonly HashSet<Int3> _solid = new HashSet<Int3>();
            private readonly FaceFrame _frame;

            public Ground(Int3 normal, System.Func<int, int, int> height)
            {
                _frame = FaceFrame.ForNormal(normal, Size);
                for (int u = 0; u < Size; u++)
                {
                    for (int v = 0; v < Size; v++)
                    {
                        for (int h = 0; h < height(u, v); h++)
                        {
                            Add(u, h, v);
                        }
                    }
                }

                Walker = new FaceWalker(_frame, _solid.Contains);
            }

            public FaceWalker Walker { get; }

            public void Add(int u, int h, int v)
            {
                _solid.Add(_frame.ToWorldCell(new Int3(u, h, v)));
            }
        }
    }
}
