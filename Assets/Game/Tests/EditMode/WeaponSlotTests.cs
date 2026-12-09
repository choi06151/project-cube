using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>주무기: 맨손으로 시작하고, 가까이서 주우며, 한 번에 하나만 든다(PRD 주무기).</summary>
    public class WeaponSlotTests
    {
        [Test]
        public void StartsBareHanded()
        {
            var slot = new WeaponSlot();

            Assert.AreSame(Weapon.BareHands, slot.Current);
            Assert.IsFalse(slot.IsArmed);
        }

        [Test]
        public void Branch_ReachesFartherThanBareHands()
        {
            Assert.Greater(Weapon.Branch.Range, Weapon.BareHands.Range);
        }

        [Test]
        public void PickUp_NearbyWeapon_Equips_WithNothingToDrop()
        {
            var slot = new WeaponSlot();

            Assert.IsTrue(slot.TryPickUp(Weapon.Branch, WeaponSlot.PickUpDistance, out Weapon dropped));

            Assert.AreSame(Weapon.Branch, slot.Current);
            Assert.IsTrue(slot.IsArmed);
            Assert.IsNull(dropped);
        }

        [Test]
        public void PickUp_TooFar_ChangesNothing()
        {
            var slot = new WeaponSlot();

            Assert.IsFalse(slot.TryPickUp(Weapon.Branch, WeaponSlot.PickUpDistance + 0.1f, out _));

            Assert.IsFalse(slot.IsArmed);
        }

        [Test]
        public void PickUp_WhileArmed_HandsBackThePreviousWeaponToDrop()
        {
            var slot = new WeaponSlot();
            var other = new Weapon("other", 1f, 45f, 1);
            slot.TryPickUp(Weapon.Branch, 0f, out _);

            slot.TryPickUp(other, 0f, out Weapon dropped);

            Assert.AreSame(Weapon.Branch, dropped);
            Assert.AreSame(other, slot.Current);
        }

        [Test]
        public void Clear_ReturnsToBareHands()
        {
            var slot = new WeaponSlot();
            slot.TryPickUp(Weapon.Branch, 0f, out _);

            slot.Clear();

            Assert.IsFalse(slot.IsArmed);
        }
    }
}
