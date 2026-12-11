using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>군계 식별 문자열·표시 이름과 코어 인접 슬롯. 슬롯 정의·배정·섞기는 <see cref="FaceSlotTests"/> 가 검증한다.</summary>
    public sealed class BiomeMapTests
    {
        [Test]
        public void CoreAdjacentBiomes_ReflectCurrentSixFaceCenterSlots_AfterRotation()
        {
            BiomeMap biomes = BiomeMap.ForSeed(42);
            CubePlacement placement = CubePlacement.CreateInitial();

            // 코어와 면을 공유하는 6칸과 바깥 방향: +X, -X, +Z, -Z, +Y, -Y.
            (Int3 Cell, int Face)[] slots =
            {
                (new Int3(2, 1, 1), 1),
                (new Int3(0, 1, 1), 0),
                (new Int3(1, 1, 2), 5),
                (new Int3(1, 1, 0), 4),
                (new Int3(1, 2, 1), 3),
                (new Int3(1, 0, 1), 2),
            };

            BiomeKind[] initial = biomes.CoreAdjacentBiomes(placement);
            Assert.AreEqual(6, initial.Length);
            for (int i = 0; i < 6; i++)
            {
                Assert.AreEqual(biomes.AtWorldFace(placement, slots[i].Cell, slots[i].Face), initial[i]);
                Assert.AreEqual(biomes.FaceBiomes[slots[i].Face], initial[i], "완성 상태에서는 면 가운데 슬롯이 그 면의 군계");
            }

            placement = placement.RotateLayer(Axis.Y, 1, 1);
            placement = placement.RotateLayer(Axis.X, 1, 1);
            BiomeKind[] rotated = biomes.CoreAdjacentBiomes(placement);
            for (int i = 0; i < 6; i++)
            {
                Assert.AreEqual(biomes.AtWorldFace(placement, slots[i].Cell, slots[i].Face), rotated[i]);
            }
        }

        [Test]
        public void IdAndDisplayName_CoverAllThreeBiomes()
        {
            Assert.AreEqual("grass", BiomeMap.IdOf(BiomeKind.Grass));
            Assert.AreEqual("forest", BiomeMap.IdOf(BiomeKind.Forest));
            Assert.AreEqual("snow", BiomeMap.IdOf(BiomeKind.Snow));
            Assert.AreEqual("초원", BiomeMap.DisplayName(BiomeKind.Grass));
            Assert.AreEqual("숲", BiomeMap.DisplayName(BiomeKind.Forest));
            Assert.AreEqual("설원", BiomeMap.DisplayName(BiomeKind.Snow));
        }
    }
}
