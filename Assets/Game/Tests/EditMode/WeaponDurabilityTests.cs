using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>주무기 내구도: 맞힌 휘두름 한 번에 1 줄고, 다 닳으면 부러져 맨손이 된다.</summary>
    public class WeaponDurabilityTests
    {
        private static readonly Weapon Stick = new Weapon("stick", 1.8f, 80f, 1, 3);

        [Test]
        public void Branch_Breaks_BareHandsNever()
        {
            Assert.Greater(Weapon.Branch.MaxDurability, 0);
            var slot = new WeaponSlot();

            for (int i = 0; i < 50; i++)
            {
                slot.BeginSwing();
                Assert.IsFalse(slot.RegisterHit());
            }

            Assert.AreSame(Weapon.BareHands, slot.Current);
        }

        [Test]
        public void AHit_CostsOne_AndWhiffsCostNothing()
        {
            WeaponSlot slot = Holding(Stick);

            slot.BeginSwing();
            slot.BeginSwing();
            Assert.AreEqual(3, slot.Durability);
            slot.RegisterHit();

            Assert.AreEqual(2, slot.Durability);
        }

        [Test]
        public void SeveralTargetsInOneSwing_CostOnlyOne()
        {
            WeaponSlot slot = Holding(Stick);
            slot.BeginSwing();

            slot.RegisterHit();
            slot.RegisterHit();
            slot.RegisterHit();

            Assert.AreEqual(2, slot.Durability);
        }

        [Test]
        public void LastHit_BreaksTheWeapon_BackToBareHands()
        {
            WeaponSlot slot = Holding(Stick);

            Assert.IsFalse(Hit(slot));
            Assert.IsFalse(Hit(slot));
            Assert.IsTrue(Hit(slot));

            Assert.AreSame(Weapon.BareHands, slot.Current);
            Assert.IsFalse(slot.IsArmed);
            Assert.AreEqual(0, slot.Durability);
            Assert.IsFalse(Hit(slot));
        }

        [Test]
        public void PickingUpAgain_StartsAtFullDurability()
        {
            WeaponSlot slot = Holding(Stick);
            Hit(slot);
            slot.Clear();

            slot.TryPickUp(Stick, 0f, out _);

            Assert.AreEqual(3, slot.Durability);
        }

        private static WeaponSlot Holding(Weapon weapon)
        {
            var slot = new WeaponSlot();
            slot.TryPickUp(weapon, 0f, out _);
            return slot;
        }

        private static bool Hit(WeaponSlot slot)
        {
            slot.BeginSwing();
            return slot.RegisterHit();
        }
    }
}
