using CUBE.Inventory;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 좌측 누적 아이템 줄: 위에서 아래로 쌓이고 10개를 넘으면 오른쪽 새 줄로 넘어가는 배치(<see cref="ItemStackLayout"/>)와
    /// 같은 아이템은 한 칸에 개수로 합쳐지는 목록(<see cref="CollectedItems"/>).
    /// </summary>
    public class CollectedItemsTests
    {
        [Test]
        public void Layout_FirstTenFillTheFirstColumnTopToBottom()
        {
            for (int i = 0; i < 10; i++)
            {
                ItemStackLayout.Locate(i, out int column, out int row);

                Assert.AreEqual(0, column, $"index {i}");
                Assert.AreEqual(i, row, $"index {i}");
            }
        }

        [Test]
        public void Layout_EleventhGoesToTheTopOfTheNextColumnOnTheRight()
        {
            ItemStackLayout.Locate(10, out int column, out int row);

            Assert.AreEqual(1, column);
            Assert.AreEqual(0, row);
        }

        [Test]
        public void Layout_TwentyFirstStartsTheThirdColumn()
        {
            ItemStackLayout.Locate(20, out int column, out int row);
            Assert.AreEqual(2, column);
            Assert.AreEqual(0, row);

            ItemStackLayout.Locate(29, out column, out row);
            Assert.AreEqual(2, column);
            Assert.AreEqual(9, row);
        }

        [Test]
        public void Layout_ColumnCount_RoundsUp()
        {
            Assert.AreEqual(0, ItemStackLayout.ColumnCount(0));
            Assert.AreEqual(1, ItemStackLayout.ColumnCount(1));
            Assert.AreEqual(1, ItemStackLayout.ColumnCount(10));
            Assert.AreEqual(2, ItemStackLayout.ColumnCount(11));
        }

        [Test]
        public void Add_NewItem_TakesTheNextSlotInPickupOrder()
        {
            var items = new CollectedItems();

            items.Add("branch");
            items.Add("key");

            Assert.AreEqual(2, items.Count);
            Assert.AreEqual("branch", items[0].Id);
            Assert.AreEqual("key", items[1].Id);
        }

        [Test]
        public void Add_SameItemAgain_StacksIntoOneSlotWithACount()
        {
            var items = new CollectedItems();

            items.Add("seed");
            items.Add("seed", 2);

            Assert.AreEqual(1, items.Count);
            Assert.AreEqual(3, items[0].Count);
        }

        [Test]
        public void Add_NonPositiveAmount_ChangesNothing()
        {
            var items = new CollectedItems();

            items.Add("seed", 0);
            items.Add("seed", -1);

            Assert.AreEqual(0, items.Count);
        }

        [Test]
        public void Clear_EmptiesTheList()
        {
            var items = new CollectedItems();
            items.Add("seed");

            items.Clear();

            Assert.AreEqual(0, items.Count);
        }
    }
}
