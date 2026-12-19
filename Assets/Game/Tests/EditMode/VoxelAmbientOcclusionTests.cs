using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>복셀 면 꼭짓점 AO: 모서리·틈은 어둡고 열린 평지는 그대로이며, 값 묶음(서명)이 병합 키에 안전하게 담긴다.</summary>
    public class VoxelAmbientOcclusionTests
    {
        private static bool Floor(int x, int y, int z)
        {
            return y <= 0;
        }

        [Test]
        public void CornerLevel_FollowsTheClassicRule()
        {
            Assert.AreEqual(3, VoxelAmbientOcclusion.CornerLevel(true, true, false), "양쪽 옆이 막히면 모서리 칸과 무관하게 가장 어둡다");
            Assert.AreEqual(3, VoxelAmbientOcclusion.CornerLevel(true, true, true));
            Assert.AreEqual(2, VoxelAmbientOcclusion.CornerLevel(true, false, true));
            Assert.AreEqual(1, VoxelAmbientOcclusion.CornerLevel(false, false, true));
            Assert.AreEqual(1, VoxelAmbientOcclusion.CornerLevel(true, false, false));
            Assert.AreEqual(0, VoxelAmbientOcclusion.CornerLevel(false, false, false));
        }

        [Test]
        public void OpenFloor_TopFace_HasNoOcclusion()
        {
            int signature = VoxelAmbientOcclusion.Signature(Floor, 0, 0, 0, VoxelFaceDirection.PosY);
            Assert.AreEqual(0, signature);
        }

        [Test]
        public void FloorBesideAWall_DarkensOnlyTheCornersTouchingTheWall()
        {
            // 바닥 y<=0, +x 쪽 옆 칸(1,1,0)에 기둥 하나: 윗면 (0,0,0) 은 +x 쪽 두 꼭짓점이 어두워야 한다.
            bool Solid(int x, int y, int z)
            {
                return y <= 0 || (x == 1 && y == 1 && z == 0);
            }

            int signature = VoxelAmbientOcclusion.Signature(Solid, 0, 0, 0, VoxelFaceDirection.PosY);
            int axisAPlusBMinus = VoxelAmbientOcclusion.CornerOf(signature, true, false);
            int axisAPlusBPlus = VoxelAmbientOcclusion.CornerOf(signature, true, true);
            int axisAMinusBMinus = VoxelAmbientOcclusion.CornerOf(signature, false, false);
            int axisAMinusBPlus = VoxelAmbientOcclusion.CornerOf(signature, false, true);

            // 윗면의 축 a = +x, 축 b = +z. 기둥은 a+ 쪽, z 는 0 이라 b 방향 양쪽 꼭짓점에 모두 걸친다.
            Assert.AreEqual(1, axisAPlusBMinus);
            Assert.AreEqual(1, axisAPlusBPlus);
            Assert.AreEqual(0, axisAMinusBMinus);
            Assert.AreEqual(0, axisAMinusBPlus);
        }

        [Test]
        public void InnerCorner_OfTwoWalls_IsDarkest()
        {
            // 바닥과 두 벽(+x 쪽, +z 쪽)이 만나는 구석: 구석 꼭짓점이 가장 어둡다.
            bool Solid(int x, int y, int z)
            {
                return y <= 0 || (y >= 1 && (x == 1 || z == 1));
            }

            int signature = VoxelAmbientOcclusion.Signature(Solid, 0, 0, 0, VoxelFaceDirection.PosY);
            Assert.AreEqual(3, VoxelAmbientOcclusion.CornerOf(signature, true, true));
            Assert.AreEqual(0, VoxelAmbientOcclusion.CornerOf(signature, false, false));
        }

        [Test]
        public void Signature_FitsInEightBits_AndIsNeverNegative()
        {
            bool Solid(int x, int y, int z)
            {
                return true;
            }

            // 모든 이웃이 막힌 극단값: 네 꼭짓점 모두 3 → 0xFF.
            int signature = VoxelAmbientOcclusion.Signature(Solid, 0, 0, 0, VoxelFaceDirection.PosY);
            Assert.AreEqual(0xFF, signature);
        }

        [Test]
        public void Signature_IsSymmetric_ForOppositeFacesOfAThinSlab()
        {
            // 얇은 판(y == 0 한 층)의 윗면·아랫면은 대칭이라 같은 서명이다.
            bool Slab(int x, int y, int z)
            {
                return y == 0 || (x == 1 && y == 1 && z == 0) || (x == 1 && y == -1 && z == 0);
            }

            int up = VoxelAmbientOcclusion.Signature(Slab, 0, 0, 0, VoxelFaceDirection.PosY);
            int down = VoxelAmbientOcclusion.Signature(Slab, 0, 0, 0, VoxelFaceDirection.NegY);
            Assert.AreEqual(up, down);
        }

        [Test]
        public void IsUniform_IsTrueOnlyWhenAllFourCornersMatch()
        {
            Assert.IsTrue(VoxelAmbientOcclusion.IsUniform(0));
            Assert.IsTrue(VoxelAmbientOcclusion.IsUniform(0xFF));
            Assert.IsTrue(VoxelAmbientOcclusion.IsUniform(0x55));
            Assert.IsFalse(VoxelAmbientOcclusion.IsUniform(0x01));
        }

        [Test]
        public void Axes_ForEachDirection_AreTwoPerpendicularUnitAxes()
        {
            foreach (VoxelFaceDirection direction in System.Enum.GetValues(typeof(VoxelFaceDirection)))
            {
                VoxelAmbientOcclusion.Axes(direction, out Int3 a, out Int3 b);
                Int3 n = VoxelFaceMesher.Normal(direction);
                Assert.AreEqual(1, System.Math.Abs(a.X) + System.Math.Abs(a.Y) + System.Math.Abs(a.Z));
                Assert.AreEqual(1, System.Math.Abs(b.X) + System.Math.Abs(b.Y) + System.Math.Abs(b.Z));
                Assert.AreEqual(0, (a.X * b.X) + (a.Y * b.Y) + (a.Z * b.Z));
                Assert.AreEqual(0, (a.X * n.X) + (a.Y * n.Y) + (a.Z * n.Z));
                Assert.AreEqual(0, (b.X * n.X) + (b.Y * n.Y) + (b.Z * n.Z));
            }
        }
    }
}
