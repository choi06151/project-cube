using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>
    /// 시작 위치 표시(디렉터 요청 2026-12-15): 처음에는 어디에도 없고, 마우스가 올라온 슬롯의 바깥면에 할당된다.
    /// 안쪽 면·코어에는 할당되지 않는다.
    /// </summary>
    public sealed class StartMarkerTests
    {
        private static readonly Int3 Up = new(0, 1, 0);
        private static readonly Int3 NegX = new(-1, 0, 0);

        [Test]
        public void Initially_HasNoValue()
        {
            var marker = new StartMarker();
            Assert.IsFalse(marker.HasValue);
        }

        [Test]
        public void AssignOuterFace_SetsCellAndNormal()
        {
            var marker = new StartMarker();
            bool assigned = marker.TryAssign(new Int3(1, 2, 0), Up);
            Assert.IsTrue(assigned);
            Assert.IsTrue(marker.HasValue);
            Assert.AreEqual(new Int3(1, 2, 0), marker.Cell);
            Assert.AreEqual(Up, marker.Normal);
        }

        [Test]
        public void AssignInnerFace_IsRejected_AndKeepsPrevious()
        {
            var marker = new StartMarker();
            marker.TryAssign(new Int3(0, 1, 1), NegX);
            bool assigned = marker.TryAssign(new Int3(0, 1, 1), new Int3(1, 0, 0)); // 같은 칸의 안쪽 면
            Assert.IsFalse(assigned);
            Assert.AreEqual(NegX, marker.Normal);
        }

        [Test]
        public void AssignCoreCell_IsRejected()
        {
            var marker = new StartMarker();
            foreach (Int3 normal in new[] { Up, NegX, new Int3(0, 0, 1), new Int3(1, 0, 0), new Int3(0, -1, 0), new Int3(0, 0, -1) })
            {
                Assert.IsFalse(marker.TryAssign(new Int3(1, 1, 1), normal), $"normal {normal}");
            }

            Assert.IsFalse(marker.HasValue);
        }

        [Test]
        public void AssignDiagonalOrZeroNormal_IsRejected()
        {
            var marker = new StartMarker();
            Assert.IsFalse(marker.TryAssign(new Int3(2, 2, 2), new Int3(0, 0, 0)));
            Assert.IsFalse(marker.TryAssign(new Int3(2, 2, 2), new Int3(1, 1, 0)));
            Assert.IsFalse(marker.HasValue);
        }

        [Test]
        public void AssignAgain_MovesTheMarker()
        {
            var marker = new StartMarker();
            marker.TryAssign(new Int3(0, 0, 0), NegX);
            marker.TryAssign(new Int3(2, 2, 2), Up);
            Assert.AreEqual(new Int3(2, 2, 2), marker.Cell);
            Assert.AreEqual(Up, marker.Normal);
        }

        [Test]
        public void Clear_RemovesTheMarker()
        {
            var marker = new StartMarker();
            marker.TryAssign(new Int3(2, 2, 2), Up);
            marker.Clear();
            Assert.IsFalse(marker.HasValue);
        }

        [Test]
        public void EveryOuterFaceOfEveryNonCoreCell_CanBeAssigned()
        {
            var marker = new StartMarker();
            int assigned = 0;
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                Int3 cell = CubePlacement.OriginalPositionOf(id);
                foreach (Int3 normal in new[] { new Int3(1, 0, 0), new Int3(-1, 0, 0), new Int3(0, 1, 0), new Int3(0, -1, 0), new Int3(0, 0, 1), new Int3(0, 0, -1) })
                {
                    if (marker.TryAssign(cell, normal))
                    {
                        assigned++;
                    }
                }
            }

            Assert.AreEqual(FaceSlots.Count, assigned); // 노출 면 54개와 정확히 같다.
        }
    }
}
