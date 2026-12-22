using CUBE.Combat;
using CUBE.Inventory;
using CUBE.Relics;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class RelicShotRulesTests
    {
        private static RelicShotRules With(params string[] ids)
        {
            var items = new CollectedItems();
            foreach (string id in ids)
            {
                items.Add(id);
            }

            return RelicShotRules.From(items);
        }

        [Test]
        public void NoRelics_ChangeNothing()
        {
            RelicShotRules rules = With();
            MotionShotFlight flight = rules.Apply(new MotionShotFlight { Speed = 5f, Range = 3f, Bounces = 1 });

            Assert.That(rules.Spread, Is.EqualTo(1));
            Assert.That(rules.SpreadDamage(0), Is.EqualTo(1f));
            Assert.That(rules.Size, Is.EqualTo(1f));
            Assert.That(rules.Push, Is.EqualTo(1f));
            Assert.That(rules.Assist, Is.EqualTo(1f));
            Assert.That(rules.AddsWave, Is.False);
            Assert.That(rules.BounceDamage(3), Is.EqualTo(1f));
            Assert.That(flight.Bounces, Is.EqualTo(1));
            Assert.That(flight.Returns, Is.False);
            Assert.That(flight.Homing, Is.EqualTo(0f));
        }

        [Test]
        public void TridentTip_FansThreeWays_AroundTheAim()
        {
            RelicShotRules rules = With(RelicCatalog.TridentTip);

            Assert.That(rules.Spread, Is.EqualTo(3));
            Assert.That(rules.SpreadAngle(0), Is.EqualTo(0f));
            Assert.That(rules.SpreadAngle(1), Is.GreaterThan(0f));
            Assert.That(rules.SpreadAngle(2), Is.EqualTo(-rules.SpreadAngle(1)));
            Assert.That(rules.AddsWave, Is.True);
        }

        [Test]
        public void RubberHeart_BouncesTwice_AndGrowsAQuarterEachTime()
        {
            RelicShotRules rules = With(RelicCatalog.RubberHeart);

            Assert.That(rules.Apply(new MotionShotFlight { Speed = 5f, Bounces = 1 }).Bounces, Is.EqualTo(3));
            Assert.That(rules.BounceDamage(0), Is.EqualTo(1f));
            Assert.That(rules.BounceDamage(2), Is.EqualTo(1.5f).Within(0.0001f));
        }

        [Test]
        public void HawkEye_AndReturnRing_ShapeOnlyWhatFlies()
        {
            RelicShotRules rules = With(RelicCatalog.HawkEye, RelicCatalog.ReturnRing);

            MotionShotFlight flying = rules.Apply(new MotionShotFlight { Speed = 5f });
            MotionShotFlight standing = rules.Apply(new MotionShotFlight { Life = 2f });

            Assert.That(flying.Homing, Is.GreaterThan(0f));
            Assert.That(flying.Returns, Is.True);
            Assert.That(standing.Homing, Is.EqualTo(0f));
            Assert.That(standing.Returns, Is.False);
            Assert.That(rules.Assist, Is.GreaterThan(1f));
        }

        [Test]
        public void HawkEye_KeepsAFasterHoming()
        {
            RelicShotRules rules = With(RelicCatalog.HawkEye);
            Assert.That(rules.Apply(new MotionShotFlight { Speed = 5f, Homing = 9000f }).Homing, Is.EqualTo(9000f));
        }

        [Test]
        public void GiantBelt_DoublesInSize_ButAddsNoWave()
        {
            RelicShotRules rules = With(RelicCatalog.GiantBelt);

            Assert.That(rules.Size, Is.EqualTo(2f).Within(0.0001f));
            Assert.That(rules.Push, Is.GreaterThan(1f));
            Assert.That(rules.AddsWave, Is.False);
        }

        [Test]
        public void TwinShadow_Echoes()
        {
            Assert.That(With(RelicCatalog.TwinShadow).Echoes, Is.True);
        }

        [Test]
        public void ReturningShot_SpendsItsBounces_BeforeTurningBack()
        {
            var shot = new MotionShot(
                new MotionShotFlight { Speed = 10f, Range = 100f, Returns = true, Bounces = 1 }, default, new CombatVector(1f, 0f));
            static bool Wall(CombatVector from, CombatVector to) => to.X > 1.5f || to.X < -1.5f;

            for (int i = 0; i < 3; i++)
            {
                shot.Step(0.1f, default, null, Wall);
            }

            Assert.That(shot.BouncesUsed, Is.EqualTo(1));
            Assert.That(shot.Returning, Is.False);

            for (int i = 0; i < 4 && !shot.Returning; i++)
            {
                shot.Step(0.1f, default, null, Wall);
            }

            Assert.That(shot.Returning, Is.True);
            Assert.That(shot.BouncesUsed, Is.EqualTo(1));
        }

        [Test]
        public void TurnBack_ComesHome()
        {
            var shot = new MotionShot(new MotionShotFlight { Speed = 10f, Range = 100f }, default, new CombatVector(1f, 0f));
            shot.Step(0.2f, default, null, (_, _) => false);
            shot.TurnBack();
            shot.Step(0.3f, default, null, (_, _) => false);
            Assert.That(shot.Done, Is.True);
        }

        [Test]
        public void Catalog_HasTwelveRelics_WithNamesTheHudCanShow()
        {
            Assert.That(RelicCatalog.All.Count, Is.EqualTo(12));
            foreach (RelicEntry entry in RelicCatalog.All)
            {
                Assert.That(CUBE.Loot.ThreeBiomeCatalogData.NameOf(entry.Id), Is.EqualTo(entry.Name));
                Assert.That(CUBE.Loot.ThreeBiomeCatalogData.DescriptionOf(entry.Id), Is.EqualTo(entry.Effect));
            }
        }
    }
}
