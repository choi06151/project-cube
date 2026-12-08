using System;
using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 특수 지형 "산": 큐브 바깥면 일부(슬롯 면 4개 중 약 1개)에서 상자 밖으로 솟은 봉우리, 그중 하나가 에베레스트(가장 높음).
    /// 산은 원본 슬롯 면에 붙어 있어서 층을 돌려도 함께 움직이고 계속 바깥을 향한다.
    /// </summary>
    public class MountainTests
    {
        private const int Slot = 16;
        private static readonly int[] Seeds = { 12345, 1, 777, 31337 };

        private static readonly Int3[] Normals =
        {
            new Int3(1, 0, 0), new Int3(-1, 0, 0),
            new Int3(0, 1, 0), new Int3(0, -1, 0),
            new Int3(0, 0, 1), new Int3(0, 0, -1),
        };

        private struct Face
        {
            public Int3 SlotOrigin;
            public Int3 Normal;
            public int Height;
        }

        private static List<Face> OuterSlotFaces(TerrainField field)
        {
            var faces = new List<Face>();
            foreach (Int3 normal in Normals)
            {
                int axisCoordinate = (normal.X + normal.Y + normal.Z) > 0 ? CubePlacement.AxisLength - 1 : 0;
                for (int a = 0; a < CubePlacement.AxisLength; a++)
                {
                    for (int b = 0; b < CubePlacement.AxisLength; b++)
                    {
                        Int3 origin = normal.X != 0 ? new Int3(axisCoordinate, a, b)
                            : normal.Y != 0 ? new Int3(a, axisCoordinate, b)
                            : new Int3(a, b, axisCoordinate);
                        faces.Add(new Face { SlotOrigin = origin, Normal = normal, Height = field.FaceMountainHeight(origin, normal) });
                    }
                }
            }

            return faces;
        }

        // 바깥면 normal 의 열 (u, v) 에서 바깥으로 depth 칸(음수면 바깥) 떨어진 원본 칸.
        private static Int3 CellOnFace(TerrainField field, Int3 normal, int u, int v, int depth)
        {
            int last = field.WorldSize - 1;
            int along = (normal.X + normal.Y + normal.Z) > 0 ? last - depth : depth;
            if (normal.X != 0)
            {
                return new Int3(along, u, v);
            }

            return normal.Y != 0 ? new Int3(v, along, u) : new Int3(u, v, along);
        }

        [Test]
        public void ExactlyOneFace_IsEverest_TheTallest()
        {
            foreach (int seed in Seeds)
            {
                var field = new TerrainField(seed, Slot);
                List<Face> faces = OuterSlotFaces(field);

                int everest = 0;
                foreach (Face face in faces)
                {
                    everest += face.Height == field.EverestHeight ? 1 : 0;
                    Assert.LessOrEqual(face.Height, field.EverestHeight, $"seed {seed}");
                }

                Assert.AreEqual(1, everest, $"seed {seed}: 에베레스트 슬롯은 정확히 하나");
                Assert.Greater(field.EverestHeight, Slot / 2, "에베레스트는 슬롯 반 변보다 높다");
            }
        }

        [Test]
        public void AboutOneInFourSlotFaces_HasAMountain()
        {
            int mountains = 0;
            int total = 0;
            foreach (int seed in Seeds)
            {
                foreach (Face face in OuterSlotFaces(new TerrainField(seed, Slot)))
                {
                    mountains += face.Height > 0 ? 1 : 0;
                    total++;
                }
            }

            double ratio = (double)mountains / total;
            Assert.That(ratio, Is.InRange(0.15, 0.40), $"{mountains}/{total}");
        }

        [Test]
        public void NormalMountains_AreLowerThanEverest_ButStillPoke_OutOfTheBox()
        {
            var field = new TerrainField(12345, Slot);
            foreach (Face face in OuterSlotFaces(field))
            {
                if (face.Height > 0 && face.Height != field.EverestHeight)
                {
                    Assert.That(face.Height, Is.InRange(Slot / 8, (Slot * 2) / 5), "보통 산은 슬롯 변의 1/8 ~ 2/5");
                }
            }
        }

        [Test]
        public void MountainPeak_StandsOutsideTheBox_AtItsHeight()
        {
            foreach (int seed in Seeds)
            {
                var field = new TerrainField(seed, Slot);
                foreach (Face face in OuterSlotFaces(field))
                {
                    if (face.Height == 0)
                    {
                        continue;
                    }

                    int highest = 0;
                    int u0 = OtherCoordinate(face.SlotOrigin, face.Normal, 0) * Slot;
                    int v0 = OtherCoordinate(face.SlotOrigin, face.Normal, 1) * Slot;
                    for (int u = u0; u < u0 + Slot; u++)
                    {
                        for (int v = v0; v < v0 + Slot; v++)
                        {
                            for (int d = 1; d <= field.MaxProtrusion; d++)
                            {
                                if (field.IsSolid(CellOnFace(field, face.Normal, u, v, -d)))
                                {
                                    highest = Math.Max(highest, d);
                                }
                            }
                        }
                    }

                    Assert.That(highest, Is.InRange(face.Height - 1, face.Height), $"seed {seed} {face.SlotOrigin} {face.Normal}");
                }
            }
        }

        [Test]
        public void FacesWithoutMountain_HaveNothingOutsideTheBox()
        {
            foreach (int seed in Seeds)
            {
                var field = new TerrainField(seed, Slot);
                foreach (Face face in OuterSlotFaces(field))
                {
                    if (face.Height != 0)
                    {
                        continue;
                    }

                    int u0 = OtherCoordinate(face.SlotOrigin, face.Normal, 0) * Slot;
                    int v0 = OtherCoordinate(face.SlotOrigin, face.Normal, 1) * Slot;
                    for (int u = u0; u < u0 + Slot; u++)
                    {
                        for (int v = v0; v < v0 + Slot; v++)
                        {
                            for (int d = 1; d <= field.MaxProtrusion; d++)
                            {
                                Assert.IsFalse(field.IsSolid(CellOnFace(field, face.Normal, u, v, -d)), $"seed {seed} {face.SlotOrigin} {face.Normal} ({u},{v}) d={d}");
                            }
                        }
                    }
                }
            }
        }

        [Test]
        public void Mountain_IsSolid_FromTheGroundUpToThePeak_WithoutGaps()
        {
            var field = new TerrainField(12345, Slot);
            foreach (Face face in OuterSlotFaces(field))
            {
                if (face.Height == 0)
                {
                    continue;
                }

                int u = (OtherCoordinate(face.SlotOrigin, face.Normal, 0) * Slot) + (Slot / 2);
                int v = (OtherCoordinate(face.SlotOrigin, face.Normal, 1) * Slot) + (Slot / 2);
                for (int depth = -(face.Height - 2); depth <= 1; depth++)
                {
                    Assert.IsTrue(field.IsSolid(CellOnFace(field, face.Normal, u, v, depth)), $"{face.SlotOrigin} {face.Normal} 깊이 {depth}");
                }
            }
        }

        [Test]
        public void Initial_Placement_ReadsOutsideCellsLikeTheSource()
        {
            var field = new TerrainField(12345, Slot);
            CubePlacement initial = CubePlacement.CreateInitial();
            foreach (Face face in OuterSlotFaces(field))
            {
                if (face.Height == 0)
                {
                    continue;
                }

                int u = (OtherCoordinate(face.SlotOrigin, face.Normal, 0) * Slot) + (Slot / 2);
                int v = (OtherCoordinate(face.SlotOrigin, face.Normal, 1) * Slot) + (Slot / 2);
                for (int d = 1; d <= face.Height; d++)
                {
                    Int3 cell = CellOnFace(field, face.Normal, u, v, -d);
                    Assert.AreEqual(field.IsSolid(cell), field.IsSolidInWorld(initial, cell), $"{cell}");
                }
            }
        }

        [Test]
        public void Mountains_MoveWithTheirSlots_AndStayOutside_AfterRotation()
        {
            var field = new TerrainField(12345, Slot);
            CubePlacement initial = CubePlacement.CreateInitial();
            CubePlacement rotated = initial.RotateLayer(Axis.Y, 2, 1).RotateLayer(Axis.X, 0, -1).RotateLayer(Axis.Z, 1, 1);

            Assert.AreEqual(CountOutside(field, initial), CountOutside(field, rotated), "층을 돌려도 상자 밖으로 솟은 칸 수는 같다");
            Assert.Greater(CountOutside(field, rotated), 0);
        }

        private static int CountOutside(TerrainField field, CubePlacement placement)
        {
            int size = field.WorldSize;
            int margin = field.MaxProtrusion;
            int count = 0;
            for (int x = -margin; x < size + margin; x++)
            {
                for (int y = -margin; y < size + margin; y++)
                {
                    for (int z = -margin; z < size + margin; z++)
                    {
                        bool outsideX = x < 0 || x >= size;
                        bool outsideY = y < 0 || y >= size;
                        bool outsideZ = z < 0 || z >= size;
                        if (!(outsideX || outsideY || outsideZ))
                        {
                            continue;
                        }

                        count += field.IsSolidInWorld(placement, new Int3(x, y, z)) ? 1 : 0;
                    }
                }
            }

            return count;
        }

        // normal 과 수직인 두 축 중 index(0, 1)번째 슬롯 좌표. 축 순서는 (axis+1, axis+2) % 3.
        private static int OtherCoordinate(Int3 origin, Int3 normal, int index)
        {
            int axis = normal.X != 0 ? 0 : normal.Y != 0 ? 1 : 2;
            int other = (axis + 1 + index) % 3;
            return other == 0 ? origin.X : other == 1 ? origin.Y : origin.Z;
        }

    }
}
