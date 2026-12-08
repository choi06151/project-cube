using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// PRD §3 검증 기준 1(결정성)과 2(최초 배치의 슬롯 경계 연속성).
    /// </summary>
    public class TerrainTests
    {
        // PROVISIONAL(확정 아님): 시험용 슬롯 크기와 시드.
        private const int SlotSize = 16;
        private const int Seed = 12345;
        private const int Total = SlotSize * SlotLayout.SlotsPerAxis;
        private const float Epsilon = 1e-4f;

        [Test]
        public void Generate_SameSeed_ProducesIdenticalField()
        {
            HeightField first = TerrainGenerator.Generate(Seed, Total, Total);
            HeightField second = TerrainGenerator.Generate(Seed, Total, Total);

            Assert.AreEqual(0, CountDifferences(first, second));
        }

        [Test]
        public void Generate_DifferentSeeds_ProduceDifferentFields()
        {
            HeightField first = TerrainGenerator.Generate(Seed, Total, Total);
            HeightField second = TerrainGenerator.Generate(Seed + 1, Total, Total);

            Assert.Greater(CountDifferences(first, second), 0);
        }

        [Test]
        public void InitialPlacement_SlotSeams_HaveNoArtificialStep()
        {
            HeightField source = TerrainGenerator.Generate(Seed, Total, Total);
            HeightField placed = SlotLayout.Compose(SplitIntoSlots(source));

            // 원본 자체가 연속인지(이웃 셀 차가 상한 이내) 확인한다.
            Assert.LessOrEqual(MaxNeighborStep(source), TerrainGenerator.MaxHeightStepPerCell + Epsilon);

            // 슬롯 경계(x, z 방향)의 이웃 셀 차도 같은 상한 이내여야 한다.
            for (int seam = 1; seam < SlotLayout.SlotsPerAxis; seam++)
            {
                int edge = seam * SlotSize;
                for (int i = 0; i < Total; i++)
                {
                    float stepX = System.Math.Abs(placed[edge - 1, i] - placed[edge, i]);
                    float stepZ = System.Math.Abs(placed[i, edge - 1] - placed[i, edge]);
                    Assert.LessOrEqual(stepX, TerrainGenerator.MaxHeightStepPerCell + Epsilon, $"x 경계 {edge}, z={i}");
                    Assert.LessOrEqual(stepZ, TerrainGenerator.MaxHeightStepPerCell + Epsilon, $"z 경계 {edge}, x={i}");
                }
            }

            // 최초 배치는 원본과 완전히 같아야 한다.
            Assert.AreEqual(0, CountDifferences(source, placed));
        }

        private static HeightField[,] SplitIntoSlots(HeightField source)
        {
            var slots = new HeightField[SlotLayout.SlotsPerAxis, SlotLayout.SlotsPerAxis];
            for (int slotZ = 0; slotZ < SlotLayout.SlotsPerAxis; slotZ++)
            {
                for (int slotX = 0; slotX < SlotLayout.SlotsPerAxis; slotX++)
                {
                    slots[slotX, slotZ] = SlotLayout.ExtractSlot(source, slotX, slotZ, SlotSize);
                }
            }

            return slots;
        }

        private static int CountDifferences(HeightField a, HeightField b)
        {
            Assert.AreEqual(a.Width, b.Width);
            Assert.AreEqual(a.Depth, b.Depth);

            int count = 0;
            for (int z = 0; z < a.Depth; z++)
            {
                for (int x = 0; x < a.Width; x++)
                {
                    if (System.Math.Abs(a[x, z] - b[x, z]) > Epsilon)
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        private static float MaxNeighborStep(HeightField field)
        {
            float max = 0f;
            for (int z = 0; z < field.Depth; z++)
            {
                for (int x = 0; x < field.Width; x++)
                {
                    if (x + 1 < field.Width)
                    {
                        max = System.Math.Max(max, System.Math.Abs(field[x, z] - field[x + 1, z]));
                    }

                    if (z + 1 < field.Depth)
                    {
                        max = System.Math.Max(max, System.Math.Abs(field[x, z] - field[x, z + 1]));
                    }
                }
            }

            return max;
        }
    }
}
