using System.Collections.Generic;
using CUBE.Combat;
using CUBE.Inventory;
using CUBE.Loot;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class ItemEffectCatalogTests
    {
        [Test]
        public void EveryItemThatChangesTheEngine_IsListed_AndNothingElseIs()
        {
            string baseline = Fingerprint(null);
            var handled = new HashSet<string>(ItemArts.ItemIds);
            var changing = new List<string>();
            var listed = new List<string>();
            foreach (ItemDefinition item in ThreeBiomeCatalogData.Catalog.All)
            {
                if (Fingerprint(item.Id) != baseline || handled.Contains(item.Id))
                {
                    changing.Add(item.Id);
                }

                if (ItemEffectCatalog.Of(item.Id).Status != ItemEffectStatus.NotImplemented)
                {
                    listed.Add(item.Id);
                }
            }

            CollectionAssert.AreEquivalent(changing, listed);
        }

        [Test]
        public void ImplementedItems_HaveACondition_AndOthersStayNotImplemented()
        {
            Assert.AreEqual(ItemEffectStatus.Implemented, ItemEffectCatalog.Of("001").Status);
            Assert.AreEqual(ItemEffectStatus.Implemented, ItemEffectCatalog.Of("G019").Status);
            Assert.AreEqual(ItemEffectStatus.Implemented, ItemEffectCatalog.Of("025").Status);
            Assert.AreEqual(ItemEffectStatus.Implemented, ItemEffectCatalog.Of("013").Status);
            Assert.AreEqual(ItemEffectStatus.NotImplemented, ItemEffectCatalog.Of("008").Status);
            Assert.IsNotEmpty(ItemEffectCatalog.Of("025").Condition);
        }

        [Test]
        public void EveryWorkingItem_HasItsOwnDescription()
        {
            string fallback = ThreeBiomeCatalogData.DescriptionOf("008");
            string shared = fallback.Substring(fallback.IndexOf("누적 효과", System.StringComparison.Ordinal));
            foreach (ItemDefinition item in ThreeBiomeCatalogData.Catalog.All)
            {
                if (ItemEffectCatalog.Of(item.Id).Status == ItemEffectStatus.Implemented)
                {
                    StringAssert.DoesNotContain(shared, ThreeBiomeCatalogData.DescriptionOf(item.Id), item.Id);
                }
            }
        }

        [Test]
        public void Catalog_All_HoldsEveryItemOnce()
        {
            IReadOnlyList<ItemDefinition> all = ThreeBiomeCatalogData.Catalog.All;
            Assert.AreEqual(280, all.Count);
            Assert.AreEqual("025", ThreeBiomeCatalogData.Catalog.Find("025").Id);
            Assert.IsNull(ThreeBiomeCatalogData.Catalog.Find("nope"));
        }

        [Test]
        public void ChestWithOneChosenItem_GivesItOnce_ThenFollowsTheNoDuplicateRule()
        {
            var owned = new CollectedItems();
            ItemDefinition chosen = ThreeBiomeCatalogData.Catalog.Find("025");
            var opener = new ChestOpener(new ItemCatalog(new[] { chosen }), 7, owned);

            ChestOpenResult first = opener.Open("a", chosen.BiomeId);
            ChestOpenResult second = opener.Open("b", chosen.BiomeId);

            Assert.AreEqual("025", first.Item.Id);
            Assert.AreEqual(ChestOpenStatus.PoolExhausted, second.Status);
            Assert.AreEqual(1, owned[0].Count);
        }

        [Test]
        public void Projectile_CountsPiercesItUsed()
        {
            var projectile = new PlayerProjectile(
                WeaponCatalog.ById("W001"), default, new CombatVector(1f, 0f), damage: 2, extraPierces: 1);
            Assert.AreEqual(0, projectile.PiercesUsed);
            projectile.TryRegisterTargetHit(1);
            Assert.AreEqual(1, projectile.PiercesUsed);
            Assert.IsTrue(projectile.Alive);
            projectile.TryRegisterTargetHit(2);
            Assert.AreEqual(1, projectile.PiercesUsed);
            Assert.IsFalse(projectile.Alive);
        }

        [Test]
        public void WeaponEffectSupport_EveryCatalogWeaponWorks()
        {
            foreach (Weapon weapon in WeaponCatalog.All)
            {
                Assert.AreEqual(ItemEffectStatus.Implemented, WeaponEffectSupport.StatusOf(weapon.EffectKind), weapon.Id);
            }
        }

        // 아이템 하나만 든 엔진을 같은 상황(보행·바람·피격·적중·낙하)에 통과시켜 나온 값을 한 줄로 만든다.
        private static string Fingerprint(string itemId)
        {
            var items = new CollectedItems();
            if (itemId != null)
            {
                items.Add(itemId);
            }

            var engine = new ItemEffectEngine(items);
            var parts = new List<object>
            {
                engine.ExtraThrowBounces(),
                engine.ExtraThrowPierces(),
                engine.ThrowImpactShardCount(),
                engine.UsesWindCurve(),
                engine.AdjustFallDamage(2),
            };
            for (int i = 0; i < 70; i++)
            {
                engine.TickMovement(0.1f, isMoving: true, isWindStorm: false);
            }

            PlayerStats stats = engine.CurrentStats;
            parts.Add(engine.ShieldLayers);
            parts.Add($"{stats.MaxHealth}/{stats.MoveSpeed}/{stats.AttackPower}/{stats.AttackSpeed}");
            engine.ResetRun();
            for (int i = 0; i < 30; i++)
            {
                engine.TickMovement(0.1f, isMoving: false, isWindStorm: true);
            }

            parts.Add(engine.ShieldLayers);
            engine.ResetRun();
            DamageMitigationResult taken = engine.BeforePlayerDamaged(1, 5, new CombatVector(1f, 0f));
            MeleeItemBonus bonus = engine.EvaluateMeleeHit(targetWasStaggered: true, attackerId: 5);
            parts.Add($"{taken.FinalDamage}/{taken.SpawnRetaliationShard}");
            parts.Add($"{bonus.ExtraKnockback}/{bonus.RootSeconds}/{bonus.HealAmount}/{bonus.ExtraDamage}");
            return string.Join("|", parts);
        }
    }
}
