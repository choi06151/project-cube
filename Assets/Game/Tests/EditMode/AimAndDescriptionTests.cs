using CUBE.Combat;
using CUBE.Loot;
using CUBE.Player;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class AimAndDescriptionTests
    {
        [Test]
        public void PlayerMotion_FacesAimDirectionWhileWalkingInWasdDirection()
        {
            var motion = new PlayerMotion();
            var input = new PlayerInput
            {
                MoveX = 1f, // 오른쪽(동쪽)으로 걸음
                MoveY = 0f,
                AimX = -1f, // 마우스는 왼쪽(서쪽)을 가리킴
                AimY = 0f,
            };

            motion.Tick(input, 0.1f);
            Assert.Greater(motion.DeltaX, 0f, "걷는 방향은 WASD 그대로여야 한다");
            Assert.AreEqual(PlayerFacing.West, motion.Facing, "바라보는 방향은 마우스 조준을 따라야 한다");

            // 서 있을 때도 마우스 조준 방향을 바라본다.
            motion.Tick(new PlayerInput { AimX = 0f, AimY = 1f }, 0.1f);
            Assert.AreEqual(PlayerFacing.North, motion.Facing);
        }

        [Test]
        public void WeaponsAndItems_ProvideNonEmptyDescriptionsForHud()
        {
            Assert.IsNotEmpty(WeaponCatalog.DescriptionOf(WeaponCatalog.ById("W001")));
            Assert.IsNotEmpty(WeaponCatalog.DescriptionOf(WeaponCatalog.ById("W054")));
            Assert.IsNotEmpty(ThreeBiomeCatalogData.DescriptionOf("grass-01"));
            Assert.IsNotEmpty(ThreeBiomeCatalogData.DescriptionOf("common-001"));
            Assert.IsNotEmpty(ThreeBiomeCatalogData.DescriptionOf("mushroom-20"));
        }
    }
}
