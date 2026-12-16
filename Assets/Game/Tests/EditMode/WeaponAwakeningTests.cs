using System.Collections.Generic;
using CUBE.Combat;
using CUBE.Inventory;
using CUBE.Loot;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>각성 재료 조합·난이도 별·성능 배율(docs/design/주무기-진화-방식.md).</summary>
    public sealed class WeaponAwakeningTests
    {
        // ── 조합과 별 ──

        [Test]
        public void EveryWeapon_HasOneToThreeRequirements_AndStarsMatchTheBook()
        {
            var wrong = new List<string>();
            foreach (Weapon weapon in WeaponCatalog.All)
            {
                IReadOnlyList<AwakeningRequirement> recipe = WeaponAwakening.RecipeOf(weapon.Id);
                Assert.That(recipe.Count, Is.InRange(1, 3), weapon.Id);
                if (WeaponAwakening.BookStarsOf(weapon.Id) != WeaponAwakening.StarsOf(weapon.Id))
                {
                    wrong.Add($"{weapon.Id} 문서 {WeaponAwakening.BookStarsOf(weapon.Id)} 계산 {WeaponAwakening.StarsOf(weapon.Id)} 점수 {WeaponAwakening.ScoreOf(weapon.Id):0.00}");
                }
            }

            Assert.IsEmpty(wrong, string.Join(" / ", wrong));
        }

        [Test]
        public void Recipes_DifferInSizeAndStars()
        {
            var sizes = new HashSet<int>();
            var stars = new HashSet<int>();
            foreach (Weapon weapon in WeaponCatalog.All)
            {
                sizes.Add(WeaponAwakening.RecipeOf(weapon.Id).Count);
                stars.Add(WeaponAwakening.StarsOf(weapon.Id));
            }

            CollectionAssert.AreEquivalent(new[] { 1, 2, 3 }, sizes);
            CollectionAssert.AreEquivalent(new[] { 1, 2, 3, 4, 5 }, stars);
        }

        [TestCase("W024", 2.0f, 1)]   // 열쇠 영웅 1개
        [TestCase("W001", 13.0f, 5)]  // 운 처치 5% ×3(기대 60번) + 열쇠 일반
        [TestCase("W005", 4.8f, 3)]   // 운 상자 50% 연속 3(기대 14번) + 대가 체력 1
        [TestCase("W026", 6.0f, 4)]   // 운 처치 20% 연속 2(기대 30번)
        [TestCase("W010", 4.17f, 3)]  // 숙련 끌기 40 + 열쇠 고급
        public void Score_FollowsTheTable(string id, float score, int stars)
        {
            Assert.AreEqual(score, WeaponAwakening.ScoreOf(id), 0.01f);
            Assert.AreEqual(stars, WeaponAwakening.StarsOf(id));
        }

        [TestCase(1, 2.0f)]
        [TestCase(3, 2.5f)]
        [TestCase(5, 3.0f)]
        public void AwakenedPower_GrowsWithStars(int stars, float multiplier)
        {
            Assert.AreEqual(multiplier, WeaponAwakening.PowerMultiplier(WeaponStage.Awakened, stars), 0.001f);
        }

        [Test]
        public void EvolvedPower_IsTheSameForAll_AndBaseIsOne()
        {
            Assert.AreEqual(1.5f, WeaponAwakening.PowerMultiplier(WeaponStage.Evolved, 1), 0.001f);
            Assert.AreEqual(1.5f, WeaponAwakening.PowerMultiplier(WeaponStage.Evolved, 5), 0.001f);
            Assert.AreEqual(1f, WeaponAwakening.PowerMultiplier(WeaponStage.Base, 5), 0.001f);
        }

        // ── 단계 ──

        [Test]
        public void RecipeMetWithoutEvolution_StaysBase()
        {
            // 겨울왕의 깃발창: 각성 = 멈춘 회중시계 하나. 진화 전이면 각성하지 않는다.
            var items = new CollectedItems();
            items.Add("common-038");
            var progress = new WeaponProgress();
            Assert.AreEqual(WeaponStage.Base, WeaponEvolution.StageOf("W024", items, progress));
        }

        [Test]
        public void EvolvedAndRecipeMet_Awakens()
        {
            var items = Evolved("W024");
            var progress = new WeaponProgress();
            Assert.AreEqual(WeaponStage.Evolved, WeaponEvolution.StageOf("W024", items, progress));
            items.Add("common-038");
            Assert.AreEqual(WeaponStage.Awakened, WeaponEvolution.StageOf("W024", items, progress));
        }

        [Test]
        public void Stage_StaysOnceReached()
        {
            var items = Evolved("W024");
            items.Add("common-038");
            var progress = new WeaponProgress();
            Assert.AreEqual(WeaponStage.Awakened, WeaponEvolution.StageOf("W024", items, progress));
            Assert.AreEqual(WeaponStage.Awakened, WeaponEvolution.StageOf("W024", new CollectedItems(), progress));
        }

        [Test]
        public void Deeds_CountOnlyAfterEvolution()
        {
            // 양치기 지팡이: 숙련 끌기 40 + 사슴뿔 부적(숲-08).
            var progress = new WeaponProgress();
            WeaponAwakening.Record("W010", progress, WeaponDeed.Pull, 40);
            var items = Evolved("W010");
            items.Add("forest-08");
            Assert.AreEqual(WeaponStage.Evolved, WeaponEvolution.StageOf("W010", items, progress));

            WeaponAwakening.Record("W010", progress, WeaponDeed.Pull, 39);
            Assert.AreEqual(WeaponStage.Evolved, WeaponEvolution.StageOf("W010", items, progress));
            WeaponAwakening.Record("W010", progress, WeaponDeed.Pull);
            Assert.AreEqual(WeaponStage.Awakened, WeaponEvolution.StageOf("W010", items, progress));
        }

        [Test]
        public void Luck_CountsSuccesses()
        {
            // 돌: 처치마다 5%, 세 번 성공 + 부석(화산-02).
            var items = Evolved("W001");
            items.Add("volcano-02");
            var progress = new WeaponProgress();
            WeaponEvolution.StageOf("W001", items, progress);
            var rolls = new Queue<double>(new[] { 0.01, 0.5, 0.02, 0.9, 0.04 });
            for (int i = 0; i < 4; i++)
            {
                WeaponAwakening.Record("W001", progress, WeaponDeed.Kill, 1, rolls.Dequeue);
            }

            Assert.AreEqual(2, progress.LuckSuccesses);
            Assert.AreEqual(WeaponStage.Evolved, WeaponEvolution.StageOf("W001", items, progress));
            WeaponAwakening.Record("W001", progress, WeaponDeed.Kill, 1, rolls.Dequeue);
            Assert.AreEqual(WeaponStage.Awakened, WeaponEvolution.StageOf("W001", items, progress));
        }

        [Test]
        public void ConsecutiveLuck_ResetsOnFailure()
        {
            // 얼음 고리: 처치마다 20%, 연속 두 번.
            var items = Evolved("W026");
            var progress = new WeaponProgress();
            WeaponEvolution.StageOf("W026", items, progress);
            var rolls = new Queue<double>(new[] { 0.1, 0.5, 0.1, 0.1 });
            WeaponAwakening.Record("W026", progress, WeaponDeed.Kill, 1, rolls.Dequeue);
            WeaponAwakening.Record("W026", progress, WeaponDeed.Kill, 1, rolls.Dequeue);
            Assert.AreEqual(0, progress.LuckSuccesses);
            WeaponAwakening.Record("W026", progress, WeaponDeed.Kill, 1, rolls.Dequeue);
            Assert.AreEqual(WeaponStage.Evolved, WeaponEvolution.StageOf("W026", items, progress));
            WeaponAwakening.Record("W026", progress, WeaponDeed.Kill, 1, rolls.Dequeue);
            Assert.AreEqual(WeaponStage.Awakened, WeaponEvolution.StageOf("W026", items, progress));
        }

        [Test]
        public void Luck_OnlyRollsOnItsTrigger()
        {
            // 헌 망치는 상자를 열 때 굴린다. 처치로는 굴리지 않는다.
            var items = Evolved("W005");
            var progress = new WeaponProgress();
            WeaponEvolution.StageOf("W005", items, progress);
            WeaponAwakening.Record("W005", progress, WeaponDeed.Kill, 1, () => 0.0);
            Assert.AreEqual(0, progress.LuckSuccesses);
            WeaponAwakening.Record("W005", progress, WeaponDeed.ChestOpen, 1, () => 0.0);
            Assert.AreEqual(1, progress.LuckSuccesses);
        }

        [Test]
        public void Sacrifice_CountsMergedCopies()
        {
            // 냄비 뚜껑: 희생 2 + 유빙 방패(빙판-11).
            var items = Evolved("W004");
            items.Add("ice-11");
            var progress = new WeaponProgress();
            WeaponEvolution.StageOf("W004", items, progress);
            WeaponAwakening.Record("W004", progress, WeaponDeed.Sacrifice);
            Assert.AreEqual(WeaponStage.Evolved, WeaponEvolution.StageOf("W004", items, progress));
            WeaponAwakening.Record("W004", progress, WeaponDeed.Sacrifice);
            Assert.AreEqual(WeaponStage.Awakened, WeaponEvolution.StageOf("W004", items, progress));
        }

        [Test]
        public void HealthPrice_WaitsForTheChoice_ThenLowersMaxHealth()
        {
            // 접이 부채: 대가 체력 1 + 폭풍의 눈(초원-17).
            var items = Evolved("W009");
            items.Add("grass-17");
            var progress = new WeaponProgress();
            Assert.AreEqual(WeaponStage.Evolved, WeaponEvolution.StageOf("W009", items, progress));
            Assert.IsTrue(WeaponAwakening.CanAwaken("W009", items, progress, maxHealth: 5));
            Assert.IsFalse(WeaponAwakening.CanAwaken("W009", items, progress, maxHealth: 1), "마지막 체력은 바칠 수 없다");

            int maxHealth = 5;
            Assert.IsTrue(WeaponAwakening.TryAwaken("W009", items, progress, ref maxHealth));
            Assert.AreEqual(4, maxHealth);
            Assert.AreEqual(WeaponStage.Awakened, WeaponEvolution.StageOf("W009", items, progress));
        }

        [Test]
        public void ItemPrice_TakesTheLowestQualifyingItem_ThatIsNotAKey()
        {
            // 수확의 쌍낫: 열쇠 둘 + 대가 전설 이상 아이템 하나.
            var items = Evolved("W012");
            items.Add("forest-19");
            items.Add("common-019");
            var progress = new WeaponProgress();
            WeaponEvolution.StageOf("W012", items, progress);
            int maxHealth = 5;
            Assert.IsFalse(WeaponAwakening.CanAwaken("W012", items, progress, maxHealth), "열쇠는 바치지 않는다");

            string legendary = FirstOfGrade(ItemGrade.Legendary, WeaponEvolution.KeysOf("W012"));
            string mythic = FirstOfGrade(ItemGrade.Mythic, WeaponEvolution.KeysOf("W012"));
            items.Add(mythic);
            items.Add(legendary);
            Assert.IsTrue(WeaponAwakening.TryAwaken("W012", items, progress, ref maxHealth));
            Assert.IsFalse(items.Contains(legendary));
            Assert.IsTrue(items.Contains(mythic));
            Assert.AreEqual(5, maxHealth);
            Assert.AreEqual(WeaponStage.Awakened, WeaponEvolution.StageOf("W012", items, progress));
        }

        [Test]
        public void FamilyRequirement_CountsAllFamilyItems()
        {
            // 나뭇가지: 세계수 가지(숲-18) + 타격 계열 6개.
            var items = Evolved("W002");
            items.Add("forest-18");
            var progress = new WeaponProgress();
            Assert.AreEqual(WeaponStage.Evolved, WeaponEvolution.StageOf("W002", items, progress));
            AddFamily(items, ItemFamily.Strike, 3, "W002");
            Assert.AreEqual(WeaponStage.Awakened, WeaponEvolution.StageOf("W002", items, progress));
        }

        [Test]
        public void ProgressBook_KeepsOneRecordPerWeapon()
        {
            var book = new WeaponProgressBook();
            Assert.AreSame(book.Of("W001"), book.Of("W001"));
            Assert.AreNotSame(book.Of("W001"), book.Of("W002"));
            book.Clear();
            Assert.AreEqual(0, book.Of("W001").LuckSuccesses);
        }

        [Test]
        public void CollectedItems_RemoveTakesOneCopy()
        {
            var items = new CollectedItems();
            items.Add("grass-01", 2);
            Assert.IsTrue(items.Remove("grass-01"));
            Assert.AreEqual(1, items[0].Count);
            Assert.IsTrue(items.Remove("grass-01"));
            Assert.IsFalse(items.Contains("grass-01"));
            Assert.IsFalse(items.Remove("grass-01"));
        }

        // ── 도우미 ──

        // 진화 열쇠 + 무기 계열 아이템 3개(어느 무기의 열쇠도 아닌 것).
        // ── 조건 표시(주무기 정보 상단 한 줄, 디렉터 요청 2026-12-16): 대가를 뺀 재료가 몇 개 갖춰졌나 ──

        [Test]
        public void ProgressOf_CountsMetRequirements()
        {
            // 양치기 지팡이: 숙련 끌기 40 + 사슴뿔 부적(숲-08).
            var items = Evolved("W010");
            var progress = new WeaponProgress();
            WeaponEvolution.StageOf("W010", items, progress);
            Assert.AreEqual((0, 2), WeaponAwakening.ProgressOf("W010", items, progress));

            items.Add("forest-08");
            Assert.AreEqual((1, 2), WeaponAwakening.ProgressOf("W010", items, progress));

            WeaponAwakening.Record("W010", progress, WeaponDeed.Pull, 39);
            Assert.AreEqual((1, 2), WeaponAwakening.ProgressOf("W010", items, progress));

            WeaponAwakening.Record("W010", progress, WeaponDeed.Pull);
            Assert.AreEqual((2, 2), WeaponAwakening.ProgressOf("W010", items, progress));
        }

        [Test]
        public void ProgressOf_DoesNotCountThePrice()
        {
            // 헌 망치: 운 상자 연속 3 + 대가 체력 1. 대가는 각성 순간에 치르므로 재료 수에 넣지 않는다.
            var items = Evolved("W005");
            var progress = new WeaponProgress();
            Assert.AreEqual((0, 1), WeaponAwakening.ProgressOf("W005", items, progress));
        }

        [Test]
        public void ProgressOf_UnknownWeaponOrNull_IsEmpty()
        {
            Assert.AreEqual((0, 0), WeaponAwakening.ProgressOf("nope", new CollectedItems(), new WeaponProgress()));
            Assert.AreEqual((0, 0), WeaponAwakening.ProgressOf("W010", null, new WeaponProgress()));
            Assert.AreEqual((0, 0), WeaponAwakening.ProgressOf("W010", new CollectedItems(), null));
        }

        // ── 조건 표시: 진화·각성에 세어진 계열 아이템의 이름을 나열하려고 id 목록을 낸다 ──

        [Test]
        public void FamilyItemIds_ListsTheCountedItems_AndNotTheKey()
        {
            var items = Evolved("W010");
            IReadOnlyList<string> ids = WeaponEvolution.FamilyItemIds("W010", items);
            Assert.AreEqual(WeaponEvolution.FamilyItemCount("W010", items), ids.Count);
            CollectionAssert.DoesNotContain(ids, WeaponEvolution.KeysOf("W010")[0]);
            foreach (string id in ids)
            {
                Assert.IsTrue(items.Contains(id), id);
            }
        }

        [Test]
        public void FamilyItemIds_UnknownWeaponOrNull_IsEmpty()
        {
            Assert.IsEmpty(WeaponEvolution.FamilyItemIds("nope", new CollectedItems()));
            Assert.IsEmpty(WeaponEvolution.FamilyItemIds("W010", null));
        }

        [Test]
        public void IsRequirementMet_FollowsEachKind()
        {
            // 양치기 지팡이: 끌기 40 + 사슴뿔 부적(숲-08).
            var items = Evolved("W010");
            var progress = new WeaponProgress();
            WeaponEvolution.StageOf("W010", items, progress);
            IReadOnlyList<AwakeningRequirement> recipe = WeaponAwakening.RecipeOf("W010");
            foreach (AwakeningRequirement requirement in recipe)
            {
                Assert.IsFalse(WeaponAwakening.IsRequirementMet("W010", requirement, items, progress), requirement.Kind.ToString());
            }

            items.Add("forest-08");
            WeaponAwakening.Record("W010", progress, WeaponDeed.Pull, 40);
            foreach (AwakeningRequirement requirement in recipe)
            {
                Assert.IsTrue(WeaponAwakening.IsRequirementMet("W010", requirement, items, progress), requirement.Kind.ToString());
            }
        }

        private static CollectedItems Evolved(string weaponId)
        {
            var items = new CollectedItems();
            items.Add(WeaponEvolution.KeysOf(weaponId)[0]);
            AddFamily(items, WeaponCatalog.ById(weaponId).Family, 3, weaponId);
            return items;
        }

        private static void AddFamily(CollectedItems items, ItemFamily family, int count, string weaponId)
        {
            int added = 0;
            foreach (ItemDefinition definition in ThreeBiomeCatalogData.Catalog.All)
            {
                if (added == count)
                {
                    return;
                }

                if (!items.Contains(definition.Id) && HasFamily(definition.Id, family) && !IsAnyKey(definition.Id)
                    && !IsHighGrade(definition.Id))
                {
                    items.Add(definition.Id);
                    added++;
                }
            }

            Assert.AreEqual(count, added, weaponId);
        }

        private static string FirstOfGrade(ItemGrade grade, IReadOnlyList<string> exclude)
        {
            foreach (ItemDefinition definition in ThreeBiomeCatalogData.Catalog.All)
            {
                if (ItemGradeCatalog.TryGetItemGrade(definition.Id, out ItemGrade g) && g == grade && !IsAnyKey(definition.Id))
                {
                    return definition.Id;
                }
            }

            Assert.Fail($"{grade} 아이템 없음");
            return null;
        }

        // 도우미가 넣는 계열 아이템이 대가(전설 이상) 판정에 끼지 않게 한다.
        private static bool IsHighGrade(string id)
        {
            return ItemGradeCatalog.TryGetItemGrade(id, out ItemGrade grade) && grade >= ItemGrade.Legendary;
        }

        private static bool HasFamily(string id, ItemFamily family)
        {
            foreach (ItemFamily f in ThreeBiomeCatalogData.FamiliesOf(id))
            {
                if (f == family)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsAnyKey(string itemId)
        {
            foreach (Weapon weapon in WeaponCatalog.All)
            {
                foreach (string key in WeaponEvolution.KeysOf(weapon.Id))
                {
                    if (key == itemId)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
