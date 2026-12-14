using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>모서리 이웃 슬롯 조회: 큐브가 그 면을 내놓지 않는 칸(면 가운데 등)에서도 예외 없이 false 를 돌려준다.</summary>
    public class FaceSlotLookupTests
    {
        [Test]
        public void TryFaceSlotIdAt_FaceCenterCell_InnerFace_ReturnsFalse()
        {
            CubePlacement placement = CubePlacement.CreateInitial();
            Int3 faceCenterTop = new Int3(1, 2, 1);

            Assert.That(placement.TryFaceSlotIdAt(faceCenterTop, FaceSlots.FaceOfNormal(new Int3(-1, 0, 0)), out int id), Is.False);
            Assert.AreEqual(-1, id);
        }

        [Test]
        public void TryFaceSlotIdAt_ExposedFace_MatchesFaceSlotIdAt()
        {
            CubePlacement placement = CubePlacement.CreateInitial();
            Int3[] cells = { new Int3(0, 2, 1), new Int3(0, 2, 0), new Int3(1, 2, 1), new Int3(2, 0, 2) };
            for (int face = 0; face < FaceSlots.FaceCount; face++)
            {
                foreach (Int3 cell in cells)
                {
                    if (FaceSlots.IsExposed(cell, face))
                    {
                        Assert.That(placement.TryFaceSlotIdAt(cell, face, out int id), Is.True);
                        Assert.AreEqual(placement.FaceSlotIdAt(cell, face), id);
                    }
                    else
                    {
                        Assert.That(placement.TryFaceSlotIdAt(cell, face, out _), Is.False);
                    }
                }
            }
        }
    }
}
