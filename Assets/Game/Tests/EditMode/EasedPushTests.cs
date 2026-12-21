using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class EasedPushTests
    {
        [Test]
        public void Steps_AddUpToTheTotalWhateverTheFrameLengths()
        {
            foreach (float step in new[] { 0.01f, 0.033f, 0.2f })
            {
                var push = new EasedPush(new CombatVector(2f, -1f), 0.14f);
                var moved = new CombatVector(0f, 0f);
                for (int i = 0; i < 100 && !push.Done; i++)
                {
                    moved += push.Step(step);
                }

                Assert.IsTrue(push.Done);
                Assert.AreEqual(2f, moved.X, 0.001f);
                Assert.AreEqual(-1f, moved.Z, 0.001f);
            }
        }

        [Test]
        public void Step_IsFastFirstAndSlowsDown_AndStopsAfterTheEnd()
        {
            var push = new EasedPush(new CombatVector(1f, 0f), 0.2f);
            float first = push.Step(0.1f).X;
            float second = push.Step(0.1f).X;
            Assert.Greater(first, second);
            Assert.AreEqual(0f, push.Step(0.1f).X, 0.0001f);
        }
    }
}
