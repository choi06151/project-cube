using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class WeaponSlotThrowTests
    {
        [Test]
        public void SingleThrow_ConsumesOnLaunch_AndReturnable_DoesNotOverwriteSwappedWeapon()
        {
            var slot = new WeaponSlot();
            Weapon rock = WeaponCatalog.ById("W001");
            Assert.IsTrue(slot.TryPickUp(rock, 0.5f, out Weapon dropped));
            Assert.IsNull(dropped);
            Assert.Less(slot.DurabilityFraction, 0f);

            Assert.IsTrue(slot.TryConsumeThrow(out Weapon thrown, out _));
            Assert.AreEqual("W001", thrown.Id);
            Assert.AreEqual(Weapon.BareHands, slot.Current);

            Weapon sling = WeaponCatalog.ById("W007");
            Assert.IsTrue(slot.TryPickUp(sling, 0.5f, out _));
            Assert.IsTrue(slot.TryConsumeThrow(out Weapon returnedWeapon, out int gen));
            Assert.AreEqual("W007", returnedWeapon.Id);
            Assert.IsTrue(slot.IsAwaitingReturn);
            Assert.IsFalse(slot.TryConsumeThrow(out _, out _));

            // 비행 중 새 무기로 교체하면 늦게 돌아온 줄돌이 현재 무기를 덮어쓰지 않는다(주무기 도감 규칙).
            Weapon branch = WeaponCatalog.ById("W002");
            Assert.IsTrue(slot.TryPickUp(branch, 0.5f, out Weapon prev));
            Assert.AreEqual("W007", prev.Id);
            Assert.IsFalse(slot.IsAwaitingReturn);

            slot.CompleteReturn(gen);
            Assert.AreEqual("W002", slot.Current.Id);
            Assert.IsFalse(slot.IsAwaitingReturn);
        }
    }
}
