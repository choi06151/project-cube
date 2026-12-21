using CUBE.Combat;
using CUBE.Loot;
using CUBE.Player;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class AimAndDescriptionTests
    {
        // 디렉터 결정(2026-12-21): 평소에는 WASD 로 움직이는 쪽을 보고, 공격할 때만 마우스 쪽을 본다.
        [Test]
        public void PlayerMotion_FacesMoveDirectionAndIgnoresAimWhenNotAttacking()
        {
            var motion = new PlayerMotion();
            motion.Tick(new PlayerInput { MoveX = 1f, AimX = -1f }, 0.1f);
            Assert.Greater(motion.DeltaX, 0f);
            Assert.AreEqual(PlayerFacing.East, motion.Facing, "걸을 때는 이동 방향을 본다");

            // 서 있으면 마우스가 어디 있든 마지막 방향을 유지한다.
            motion.Tick(new PlayerInput { AimY = 1f }, 0.1f);
            Assert.AreEqual(PlayerFacing.East, motion.Facing);
        }

        [Test]
        public void PlayerMotion_AttackFacesTheAimAndKeepsItAfterwards()
        {
            var motion = new PlayerMotion();
            motion.Tick(new PlayerInput { MoveX = 1f }, 0.1f);
            motion.Tick(new PlayerInput { Attack = true, AimX = -1f }, 0.02f);
            Assert.AreEqual(PlayerFacing.West, motion.Facing);

            for (int i = 0; i < 100; i++)
            {
                motion.Tick(new PlayerInput { AimY = 1f }, 0.02f);
            }

            Assert.AreEqual(PlayerAction.Idle, motion.Action);
            Assert.AreEqual(PlayerFacing.West, motion.Facing, "공격한 방향을 그대로 본다");
        }

        [Test]
        public void PlayerMotion_FaceTowardTurnsAStandingBody()
        {
            var motion = new PlayerMotion();
            motion.FaceToward(0f, 1f);
            motion.Tick(new PlayerInput(), 0.1f);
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
