using System.Collections.Generic;
using System.Linq;
using CUBE.Combat;
using CUBE.Inventory;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 좌측 누적 줄에서 효과가 이어지는 아이템(앞 아이템의 결과가 뒤 아이템의 발동 조건)을 한 칸에 겹쳐 묶는 규칙
    /// (<see cref="ItemChainGroups"/>, 연계 용어는 docs/design/효과-연계-용어집.md).
    /// </summary>
    public class ItemChainGroupsTests
    {
        [Test]
        public void Ricochet_FeedsTheBentHorseshoe_SoTheyShareOneSlot()
        {
            List<int[]> groups = ItemChainGroups.Build(new[] { "001", "017" });

            Assert.AreEqual(1, groups.Count);
            CollectionAssert.AreEqual(new[] { 0, 1 }, groups[0]);
        }

        [Test]
        public void ChainedItemPickedFirst_StillSitsUnderTheItemThatFeedsIt()
        {
            List<int[]> groups = ItemChainGroups.Build(new[] { "017", "001" });

            Assert.AreEqual(1, groups.Count);
            CollectionAssert.AreEqual(new[] { 1, 0 }, groups[0]);
        }

        [Test]
        public void UnrelatedItems_KeepTheirOwnSlotsInPickupOrder()
        {
            List<int[]> groups = ItemChainGroups.Build(new[] { "002", "017", "035" });

            Assert.AreEqual(3, groups.Count);
            CollectionAssert.AreEqual(new[] { 0 }, groups[0]);
            CollectionAssert.AreEqual(new[] { 1 }, groups[1]);
            CollectionAssert.AreEqual(new[] { 2 }, groups[2]);
        }

        [Test]
        public void PlayerActions_AreNotChains()
        {
            // 포개진 접시(처치 → 근접)는 근접을 '만들지' 않는다. 근접·투척·피격 같은 플레이어 행동으로는 묶지 않는다.
            List<int[]> groups = ItemChainGroups.Build(new[] { "G018", "003" });

            Assert.AreEqual(2, groups.Count);
        }

        [Test]
        public void LongChain_StacksInOrder()
        {
            // 마디뼈가 밀고(밀려남 → 벽 충돌) → 귀걸이가 비틀거리게 하고 → 턱관절이 고정 → 뒤집개 발톱이 끌어온다.
            List<int[]> groups = ItemChainGroups.Build(new[] { "090", "025", "003", "004" });

            Assert.AreEqual(1, groups.Count);
            CollectionAssert.AreEqual(new[] { 2, 3, 1, 0 }, groups[0]);
        }

        [Test]
        public void UnknownIds_StandAlone()
        {
            List<int[]> groups = ItemChainGroups.Build(new[] { "X999", "001" });

            Assert.AreEqual(2, groups.Count);
        }

        [Test]
        public void AllWorkingItemsTogether_EachAppearsExactlyOnce()
        {
            string[] ids = ItemChainTerms.Ids.ToArray();
            List<int[]> groups = ItemChainGroups.Build(ids);

            int[] seen = groups.SelectMany(g => g).OrderBy(i => i).ToArray();
            CollectionAssert.AreEqual(Enumerable.Range(0, ids.Length).ToArray(), seen);
            Assert.Less(groups.Count, ids.Length, "연계가 하나도 묶이지 않았다");
        }

        [Test]
        public void ChainTable_CoversOnlyWorkingItems()
        {
            Assert.AreEqual(66, ItemChainTerms.Ids.Count());
            foreach (string id in ItemChainTerms.Ids)
            {
                Assert.AreEqual(ItemEffectStatus.Implemented, ItemEffectCatalog.Of(id).Status, id);
            }
        }
    }
}
