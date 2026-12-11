using System;
using System.Collections.Generic;
using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>누적 아이템마다 "가졌을 때만 일어나는 일" 하나씩을 같은 상황으로 비교한다.</summary>
    public sealed class ItemArtsTests
    {
        private static readonly CombatVector Origin = default;
        private static readonly CombatVector East = new(1f, 0f);
        private static readonly CombatVector West = new(-1f, 0f);
        private static readonly Weapon Branch = WeaponCatalog.ById("W002");
        private static readonly Weapon Pole = WeaponCatalog.ById("W003");
        private static readonly Weapon Rock = WeaponCatalog.ById("W001");
        private static readonly Weapon Plate = WeaponCatalog.ById("W008");
        private static readonly Weapon Bare = Weapon.BareHands;

        // 상황을 벌인 뒤, 아이템이 있으면 true 없으면 false 여야 하는 결과를 돌려준다.
        private static readonly Dictionary<string, Func<FakeItemField, bool>> Scenarios = new()
        {
            ["004"] = world =>
            {
                WeaponTarget enemy = world.Enemy(1f, 0f);
                world.HitWall(enemy);
                return enemy.Brain.Status.IsStaggered;
            },
            ["005"] = world =>
            {
                WeaponTarget near = world.Enemy(2f, 0f);
                WeaponTarget far = world.Enemy(9f, 0f);
                world.Arts.Landed(Origin);
                return near.Brain.Status.IsStaggered && !far.Brain.Status.IsStaggered;
            },
            ["006"] = world =>
            {
                WeaponTarget enemy = world.Enemy(4f, 2f);
                world.WallX = 5f;
                world.Throw(Plate, East);
                world.Run(0.6f);
                return world.HitsOn(enemy) > 0;
            },
            ["013"] = world =>
            {
                // 던질 때는 비껴 있다가 돌아오는 길에 들어온 적을 친다.
                WeaponTarget enemy = world.Enemy(4f, 5f);
                world.Throw(Rock, East);
                world.Run(0.6f);
                enemy.Brain.ApplyPush(new CombatVector(0f, -5f));
                world.Run(1.2f);
                return world.HitsOn(enemy) > 0;
            },
            ["014"] = world =>
            {
                WeaponTarget first = world.Enemy(4f, 2f);
                WeaponTarget between = world.Enemy(4f, 0f);
                WeaponTarget second = world.Enemy(4f, -2f);
                world.ThrowAt(Rock, first);
                world.ThrowAt(Rock, second);
                return world.HitsOn(between) > 0;
            },
            ["016"] = world =>
            {
                WeaponTarget enemy = world.Enemy(4f, 0f);
                WeaponTarget beside = world.Enemy(4f, 1.2f);
                world.Run(0.6f);
                world.ThrowAt(Rock, enemy);
                world.Run(0.1f);
                return beside.Brain.Status.IsSlowed;
            },
            ["017"] = world =>
            {
                WeaponTarget enemy = world.Enemy(2f, 1.2f);
                world.WallX = 5f;
                world.Throw(Plate, East);
                world.Run(0.8f);
                return world.HitsOn(enemy) > 0;
            },
            ["022"] = world =>
            {
                WeaponTarget enemy = world.Enemy(3.2f, 0f);
                world.Swing(Bare, East);
                world.Run(0.05f);
                return enemy.Brain.Position.X > 3.5f;
            },
            ["026"] = world =>
            {
                WeaponTarget enemy = world.Enemy(1f, 0f);
                world.HurtBy(enemy, facing: West);
                Assert.AreEqual(1f, enemy.Brain.Position.X, 0.01f, "뒤에서 맞으면 발동하지 않는다");
                world.HurtBy(enemy, facing: East);
                return enemy.Brain.Position.X > 1.5f;
            },
            ["027"] = world =>
            {
                WeaponTarget enemy = world.Enemy(1f, 0f);
                world.Swing(Branch, East);
                world.Swing(Branch, East);
                Assert.IsFalse(enemy.Brain.Status.IsStaggered);
                world.Swing(Branch, East);
                return enemy.Brain.Status.IsStaggered;
            },
            ["028"] = world => world.Arts.TryReflect(),
            ["032"] = world =>
            {
                WeaponTarget enemy = world.Enemy(1f, 0f);
                world.HurtBy(enemy, facing: East);
                world.Run(0.1f);
                return enemy.Brain.Status.IsWet;
            },
            ["033"] = world =>
            {
                WeaponTarget enemy = world.Enemy(1f, 0f);
                enemy.Brain.Status.ApplyWet(5f);
                world.Swing(Branch, East);
                return enemy.Brain.Status.IsRooted;
            },
            ["034"] = world =>
            {
                WeaponTarget enemy = world.Enemy(2f, 0f);
                world.HurtBy(enemy, facing: East);
                Assert.AreEqual(0, world.HitsOn(enemy), "젖지 않으면 발동하지 않는다");
                world.IsWet = true;
                world.Run(0.1f);
                world.HurtBy(enemy, facing: East);
                return world.HitsOn(enemy) > 0;
            },
            ["036"] = world =>
            {
                world.BreakShield(West);
                return world.Launched == 3;
            },
            ["037"] = world =>
            {
                WeaponTarget enemy = world.Enemy(1.5f, 0f);
                world.HasShield = true;
                world.Run(2f);
                world.BreakShield(West);
                return enemy.Brain.Status.IsSlowed;
            },
            ["038"] = world =>
            {
                WeaponTarget enemy = world.Enemy(2f, 0f);
                world.IsWet = true;
                world.Run(0.1f);
                world.HurtBy(enemy, facing: East);
                return world.Arts.LureFor(enemy.Brain.Position) != null;
            },
            ["041"] = world =>
            {
                WeaponTarget enemy = world.Enemy(1f, 0f);
                world.Kill(enemy, Branch, East);
                return world.Arts.LureFor(new CombatVector(3f, 0f)) != null;
            },
            ["042"] = world =>
            {
                WeaponTarget enemy = world.Enemy(1f, 0f);
                WeaponTarget next = world.Enemy(6f, 0f);
                world.Kill(enemy, Branch, East);
                world.Run(0.2f);
                Assert.IsFalse(next.Brain.Status.IsSlowed);
                next.Brain.ApplyPush(new CombatVector(-5f, 0f));
                world.Run(0.1f);
                return next.Brain.Status.IsSlowed;
            },
            ["043"] = world =>
            {
                world.Run(3.5f);
                WeaponTarget enemy = world.Enemy(1f, 0f);
                world.HurtBy(enemy, facing: East, amount: 2);
                return world.PlayerHealth.Current == 4;
            },
            ["045"] = world =>
            {
                world.PlayerHealth.TryDamage(3);
                world.Kill(world.Enemy(1f, 0f), Branch, East);
                return world.HasShield;
            },
            ["067"] = world =>
            {
                WeaponTarget enemy = world.Enemy(4f, 0f);
                world.IsRaining = true;
                world.Run(2.5f);
                world.IsRaining = false;
                world.Run(0.1f);
                world.ThrowAt(Rock, enemy);
                return enemy.Brain.Status.IsWet;
            },
            ["069"] = world =>
            {
                WeaponTarget enemy = world.Enemy(1f, 0f);
                world.Arts.Landed(Origin);
                world.Run(0.1f);
                return enemy.Brain.Status.IsWet;
            },
            ["072"] = world =>
            {
                WeaponTarget enemy = world.Enemy(3f, 0f);
                WeaponTarget behind = world.Enemy(5f, 0.5f);
                enemy.Brain.Status.ApplyWet(5f);
                world.ThrowAt(Rock, enemy);
                return behind.Brain.Status.IsWet;
            },
            ["090"] = world =>
            {
                WeaponTarget enemy = world.Enemy(1f, 0f);
                enemy.Brain.Status.ApplyRoot(5f);
                world.Swing(Branch, East);
                return enemy.Brain.Position.X < -0.3f && !enemy.Brain.Status.IsRooted;
            },
            ["098"] = world =>
            {
                WeaponTarget enemy = world.Enemy(5f, 0f);
                world.Arts.Landed(Origin);
                world.ThrowAt(Rock, enemy);
                return enemy.Brain.Position.X < 4f;
            },
            ["112"] = world =>
            {
                WeaponTarget enemy = world.Enemy(1f, 0f);
                world.WeaponLure = Origin;
                world.TickBrain(enemy, EnemyPhase.Attack, Origin);
                float before = enemy.Brain.Position.Length;
                world.Run(0.05f);
                return enemy.Brain.Position.Length > before + 0.5f;
            },
            ["116"] = world =>
            {
                world.PlayerHealth.TryDamage(2);
                world.Arts.Heal(1);
                return world.Arts.LureFor(new CombatVector(2f, 0f)) != null;
            },
            ["G006"] = world =>
            {
                WeaponTarget near = world.Enemy(1f, 0f);
                WeaponTarget far = world.Enemy(0f, 4f);
                world.Swing(Branch, East);
                world.ThrowAt(Rock, far);
                int first = world.Launched;
                world.ThrowAt(Rock, near);
                Assert.AreEqual(first, world.Launched, "한 번만 준비된다");
                return first > 0;
            },
            ["G007"] = world =>
            {
                WeaponTarget first = world.Enemy(4f, 2f);
                WeaponTarget second = world.Enemy(4f, -2f);
                world.ThrowAt(Rock, first);
                world.ThrowAt(Rock, first);
                Assert.IsFalse(first.Brain.Status.IsSlowed);
                world.ThrowAt(Rock, second);
                return second.Brain.Status.IsSlowed;
            },
            ["G011"] = world =>
            {
                WeaponTarget enemy = world.Enemy(Pole.Range + 0.7f, 0f);
                world.Swing(Pole, East);
                Assert.AreEqual(0, world.HitsOn(enemy));
                world.Swing(Pole, East);
                return world.HitsOn(enemy) > 0;
            },
            ["G012"] = world =>
            {
                WeaponTarget enemy = world.Enemy(1f, 0f);
                world.Swing(Branch, East);
                world.Run(1f);
                world.Swing(Branch, East);
                return enemy.Brain.Status.IsStaggered;
            },
            ["G013"] = world =>
            {
                WeaponTarget enemy = world.Enemy(1f, 0f);
                world.Swing(Branch, East);
                int before = world.HitsOn(enemy);
                world.Swing(Branch, West);
                return world.HitsOn(enemy) > before;
            },
            ["G014"] = world =>
            {
                WeaponTarget enemy = world.Enemy(1f, 0f);

                // 도약은 지나가며 치므로, 아무도 TryHit 으로 맞지 않은 채 끝나면 헛친 것이다.
                world.TickBrain(enemy, EnemyPhase.Recover, Origin);
                world.Swing(Pole, enemy.Brain.Position.Normalized);
                return enemy.Brain.Status.IsRooted;
            },
            ["G016"] = world =>
            {
                world.Enemy(1f, 0.4f);
                world.Enemy(1f, -0.4f);
                world.Swing(Branch, East);
                return world.Launched == 1;
            },
            ["G017"] = world =>
            {
                WeaponTarget enemy = world.Enemy(1f, 0f);
                WeaponTarget behind = world.Enemy(2.5f, 0f);
                world.Arts.Equipped(Branch);
                world.Swing(Bare, East);
                float pushed = behind.Brain.Position.X;
                world.Swing(Bare, East);
                Assert.AreEqual(pushed, behind.Brain.Position.X, 0.01f, "새 무기를 집어야 다시 준비된다");
                Assert.AreEqual(1f, enemy.Brain.Position.X, 0.01f);
                return pushed > 2.9f;
            },
            ["G018"] = world =>
            {
                world.Kill(world.Enemy(1f, 0f), Pole, East);
                WeaponTarget wide = world.Enemy(1.2f, 1.2f);
                world.Swing(Pole, East);
                int hits = world.HitsOn(wide);
                world.Swing(Pole, East);
                Assert.AreEqual(hits, world.HitsOn(wide), "한 번만 넓어진다");
                return hits > 0;
            },
            ["G021"] = world =>
            {
                WeaponTarget enemy = world.Enemy(1f, 0f);
                world.Swing(Branch, East);
                enemy.Brain.ApplyPush(new CombatVector(3f, 0f));
                world.Run(0.1f);
                Assert.IsFalse(enemy.Brain.Status.IsRooted);
                enemy.Brain.ApplyPush(new CombatVector(-1.5f, 0f));
                world.Run(0.1f);
                return enemy.Brain.Status.IsRooted;
            },
            ["G023"] = world =>
            {
                WeaponTarget enemy = world.Enemy(1f, 0f);
                world.Enemy(-1.5f, 0f);
                world.Swing(Branch, East);
                return Math.Abs(enemy.Brain.Position.Z) > 1f;
            },
            ["G025"] = world =>
            {
                WeaponTarget dazed = world.Enemy(1f, 1.6f);
                WeaponTarget enemy = world.Enemy(1f, 0f);
                dazed.Brain.Status.ApplyStagger(2f);
                world.Swing(Pole, East);
                return enemy.Brain.Status.IsStaggered && !dazed.Brain.Status.IsStaggered;
            },
            ["G030"] = world =>
            {
                WeaponTarget enemy = world.Enemy(2f, 0f);
                world.HurtBy(enemy, facing: East);
                world.Run(1f);
                bool slowed = enemy.Brain.Status.IsSlowed;
                world.WeaponLure = new CombatVector(5f, 0f);
                world.Run(1f);
                Assert.IsFalse(enemy.Brain.Status.IsSlowed, "다른 목표를 잡으면 풀린다");
                return slowed;
            },
            ["G041"] = world =>
            {
                world.HurtBy(world.Enemy(1f, 0f), facing: East, amount: 2);
                world.Run(3.5f);
                return world.PlayerHealth.Current == 4;
            },
            ["G042"] = world =>
            {
                WeaponTarget enemy = world.Enemy(1f, 0f);
                world.PlayerHealth.TryDamage(4);
                world.Arts.Heal(1);
                world.HurtBy(enemy, facing: East);
                return enemy.Brain.Status.IsRooted;
            },
            ["G043"] = world =>
            {
                WeaponTarget enemy = world.Enemy(1f, 0f);
                world.HurtBy(enemy, facing: East, amount: 9);
                if (world.PlayerHealth.Current != 1)
                {
                    return false;
                }

                world.Arts.Heal(2);
                Assert.AreEqual(2, world.PlayerHealth.Current, "첫 회복은 절반만 받는다");
                world.Arts.Heal(2);
                Assert.AreEqual(4, world.PlayerHealth.Current);
                world.HurtBy(enemy, facing: East, amount: 9);
                Assert.IsTrue(world.PlayerHealth.IsDead, "판당 한 번이다");
                return true;
            },
            ["G044"] = world =>
            {
                WeaponTarget enemy = world.Enemy(1f, 0f);
                world.HurtBy(enemy, facing: East, amount: 2);
                Assert.IsFalse(world.HasShield);
                world.HurtBy(enemy, facing: East);
                bool granted = world.HasShield;
                world.HasShield = false;
                world.HurtBy(enemy, facing: East);
                Assert.IsFalse(world.HasShield, "절반 위로 회복해야 다시 준비된다");
                return granted;
            },
            ["G046"] = world =>
            {
                world.PlayerHealth.TryDamage(3);
                world.Arts.Equipped(Branch);
                world.Arts.Equipped(Pole);
                return world.PlayerHealth.Current == 3;
            },
            ["G048"] = world =>
            {
                WeaponTarget enemy = world.Enemy(-1f, 0f);
                world.HurtBy(enemy, facing: East);
                Assert.IsFalse(world.Arts.TryAbsorbFromBehind(push: West, facing: East), "정면은 막지 않는다");
                return world.Arts.TryAbsorbFromBehind(push: East, facing: East);
            },
            ["G061"] = world =>
            {
                world.Kill(world.Enemy(1f, 0f), Branch, East);
                world.Run(0.1f);
                Assert.IsNull(world.Arts.LureFor(new CombatVector(2f, 0f)));
                world.Owner = new CombatVector(-2f, 0f);
                world.Run(0.1f);
                bool stood = world.Arts.LureFor(new CombatVector(2f, 0f)) != null;
                world.Owner = new CombatVector(1f, 0f);
                world.Run(0.1f);
                Assert.IsNull(world.Arts.LureFor(new CombatVector(2f, 0f)), "다가가면 무너진다");
                return stood;
            },
            ["G081"] = world =>
            {
                world.Enemy(1f, 0f);
                WeaponTarget other = world.Enemy(3f, 0f);
                world.Swing(Bare, East);
                world.Swing(Bare, East);
                Assert.AreEqual(0, world.HitsOn(other));
                world.Swing(Bare, East);
                return world.HitsOn(other) > 0;
            },
            ["G094"] = world =>
            {
                WeaponTarget enemy = world.Enemy(3f, 0f, health: 1);
                world.PlayerHealth.TryDamage(2);
                world.ThrowAt(Rock, enemy, isLast: true);
                world.Run(1f);
                return world.PlayerHealth.Current == 4;
            },
            ["G095"] = world =>
            {
                WeaponTarget first = world.Enemy(1f, 0f);
                world.Swing(Branch, East);
                first.Brain.ApplyPush(new CombatVector(9f, 0f));
                world.Kill(world.Enemy(1f, 0f), Bare, East);
                return world.HasShield;
            },
            ["G097"] = world =>
            {
                WeaponTarget enemy = world.Enemy(1f, 0f);
                world.Swing(Branch, East);
                world.Swing(Branch, East);
                Assert.IsFalse(enemy.Brain.Status.IsStaggered);
                world.Swing(Pole, East);
                return enemy.Brain.Status.IsStaggered;
            },
        };

        private static IEnumerable<string> ScenarioIds => Scenarios.Keys;

        // G011 은 같은 방향으로 이어 휘두르면 더 멀리 닿는다.
        [TestCase(false, 1)]
        [TestCase(true, 0)]
        public void ExtendedSwing_DoesNotReachThroughAWall(bool walled, int expected)
        {
            var world = new FakeItemField();
            world.Items.Add("G011");
            float distance = Pole.Range + 0.7f;
            if (walled)
            {
                world.WallX = distance - 0.95f;
                world.WallEndX = distance - 0.45f;
            }

            WeaponTarget enemy = world.Enemy(distance, 0f);
            world.Swing(Pole, East);
            world.Swing(Pole, East);
            Assert.AreEqual(expected > 0, world.HitsOn(enemy) > 0);
        }

        [Test]
        public void EveryHandledItem_HasAScenario()
        {
            CollectionAssert.AreEquivalent(Scenarios.Keys, ItemArts.ItemIds);
        }

        [TestCaseSource(nameof(ScenarioIds))]
        public void Item_TakesEffectAndIsAnnounced_OnlyWhenOwned(string itemId)
        {
            var without = new FakeItemField();
            Assert.IsFalse(Scenarios[itemId](without), "아이템이 없는데 효과가 났다");
            CollectionAssert.IsEmpty(without.Announced);

            var with = new FakeItemField();
            with.Items.Add(itemId);
            Assert.IsTrue(Scenarios[itemId](with), "아이템이 있는데 효과가 나지 않았다");
            CollectionAssert.Contains(with.Announced, itemId);
        }

        [Test]
        public void AllItemsTogether_DoNotChainForever()
        {
            var world = new FakeItemField();
            foreach (string id in ItemArts.ItemIds)
            {
                world.Items.Add(id);
            }

            world.WallX = 6f;
            for (int i = 0; i < 8; i++)
            {
                WeaponTarget enemy = world.Enemy(1f, 0f, health: 6);
                world.Enemy(2f, 1f, health: 6);
                world.Arts.Equipped(Branch);
                world.Swing(i % 2 == 0 ? Branch : Bare, i % 3 == 0 ? West : East);
                world.Throw(Plate, East, isLast: true);
                world.Arts.Landed(Origin);
                world.HurtBy(enemy, facing: East);
                world.Arts.ShieldBroken(West, East);
                world.Run(0.5f);
            }

            world.Run(15f);
            Assert.Less(world.Announced.Count, 400);
            Assert.IsEmpty(world.Arts.Zones);
        }

        [Test]
        public void SwingThatLandsLate_IsNotAMiss()
        {
            var world = new FakeItemField();
            world.Items.Add("022");
            WeaponTarget enemy = world.Enemy(1f, 0f);
            world.IsAttackPending = true;
            world.Arts.BeginSwing(East);
            world.Arts.EndSwing(Branch, Origin, East, 1, canMiss: true);
            world.Run(0.1f);
            world.MeleeHit(Branch, enemy, 1);
            world.IsAttackPending = false;
            world.Run(0.1f);
            CollectionAssert.IsEmpty(world.Announced);
        }

        [Test]
        public void Clear_ForgetsEverythingStoredForTheRun()
        {
            var world = new FakeItemField();
            world.Items.Add("G043");
            world.Items.Add("G048");
            world.HurtBy(world.Enemy(-1f, 0f), facing: East, amount: 9);
            Assert.IsTrue(world.Arts.HasBackShield);
            world.Arts.ResetRun();
            Assert.IsFalse(world.Arts.HasBackShield);
            Assert.AreEqual(0, world.Arts.LastStand(5), "새 판에는 다시 한 번 버틴다");
        }
    }
}
