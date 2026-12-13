using System.Collections.Generic;
using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 순찰 조우(docs/design/적-도감-개편.md "조우 방식"): 떼 한 무리에 돌격이나 사수가 한둘 섞이고, 중장은 가끔 하나.
    /// 같은 시드·슬롯이면 늘 같은 구성이어야 처치 기록(적 id)이 유지된다.
    /// </summary>
    public class EnemyPackPlanTests
    {
        [Test]
        public void Patrol_HasOneSwarmOfSixToTwelve_OneOrTwoEscorts_AndAtMostOneHeavy()
        {
            for (int slot = 0; slot < 54; slot++)
            {
                IReadOnlyList<EnemyPackMember> pack = EnemyPackPlan.Patrol(12345, slot);
                int swarm = Count(pack, EnemyRole.Swarm);
                int escorts = Count(pack, EnemyRole.Charger) + Count(pack, EnemyRole.Shooter);
                int heavy = Count(pack, EnemyRole.Heavy);

                Assert.That(swarm, Is.InRange(6, 12), $"slot {slot}");
                Assert.That(escorts, Is.InRange(1, 2), $"slot {slot}");
                Assert.LessOrEqual(heavy, 1, $"slot {slot}");
            }
        }

        [Test]
        public void Patrol_IsDeterministic_AndMemberIndexIsStable()
        {
            IReadOnlyList<EnemyPackMember> a = EnemyPackPlan.Patrol(777, 10);
            IReadOnlyList<EnemyPackMember> b = EnemyPackPlan.Patrol(777, 10);

            Assert.AreEqual(a.Count, b.Count);
            for (int i = 0; i < a.Count; i++)
            {
                Assert.AreEqual(i, a[i].Index);
                Assert.AreEqual(a[i].Role, b[i].Role);
                Assert.AreEqual(a[i].Offset.X, b[i].Offset.X);
                Assert.AreEqual(a[i].Offset.Z, b[i].Offset.Z);
                Assert.AreEqual(a[i].Group, b[i].Group);
            }
        }

        [Test]
        public void Patrol_VariesAcrossSlots_AndHeaviesAppearInSomeButNotAll()
        {
            var swarmSizes = new HashSet<int>();
            int withHeavy = 0;
            for (int slot = 0; slot < 54; slot++)
            {
                IReadOnlyList<EnemyPackMember> pack = EnemyPackPlan.Patrol(2026, slot);
                swarmSizes.Add(Count(pack, EnemyRole.Swarm));
                withHeavy += Count(pack, EnemyRole.Heavy);
            }

            Assert.Greater(swarmSizes.Count, 1);
            Assert.That(withHeavy, Is.InRange(8, 30), "중장은 슬롯 셋 중 하나꼴(PROVISIONAL)");
        }

        [Test]
        public void SwarmMembers_StayClustered_AndOthersStandApart()
        {
            for (int slot = 0; slot < 54; slot++)
            {
                foreach (EnemyPackMember member in EnemyPackPlan.Patrol(99, slot))
                {
                    if (member.Role == EnemyRole.Swarm)
                    {
                        Assert.AreEqual(0, member.Group);
                        Assert.LessOrEqual(member.Offset.Length, EnemyPackPlan.SwarmSpread + 0.001f);
                    }
                    else if (member.Role == EnemyRole.Heavy)
                    {
                        Assert.AreEqual(1, member.Group, "중장은 떼와 다른 자리에서 혼자 돌아다닌다");
                    }
                    else
                    {
                        Assert.AreEqual(0, member.Group);
                        Assert.Greater(member.Offset.Length, EnemyPackPlan.SwarmSpread);
                    }
                }
            }
        }

        private static int Count(IReadOnlyList<EnemyPackMember> pack, EnemyRole role)
        {
            int count = 0;
            foreach (EnemyPackMember member in pack)
            {
                if (member.Role == role)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
