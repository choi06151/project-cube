using NUnit.Framework;

namespace HarnessSelfTest
{
    // 하네스 자체 검증용. 게임 코드와 무관하며 Assets에는 복사본에서만 주입된다.
    public class CalcTests
    {
        [Test]
        public void Add_ReturnsSum()
        {
            Assert.AreEqual(5, Calc.Add(2, 3));
        }
    }
}
