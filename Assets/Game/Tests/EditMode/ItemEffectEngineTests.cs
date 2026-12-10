using CUBE.Combat;
using CUBE.Inventory;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class ItemEffectEngineTests
    {
        [Test]
        public void RepresentativeTenItems_TriggerUnderConfiguredEvents()
        {
            var items = new CollectedItems();
            var engine = new ItemEffectEngine(items);

            // 001 고무 심장(도탄 +1), G001 관통 영수증(관통 +1)
            Assert.AreEqual(0, engine.ExtraThrowBounces());
            Assert.AreEqual(0, engine.ExtraThrowPierces());
            items.Add("001");
            items.Add("G001");
            Assert.AreEqual(1, engine.ExtraThrowBounces());
            Assert.AreEqual(1, engine.ExtraThrowPierces());

            // 003 산양의 마디뼈(근접 밀려남), 025 잠긴 턱관절(비틀거림 적 고정)
            items.Add("003");
            items.Add("025");
            MeleeItemBonus melee = engine.EvaluateMeleeHit(targetWasStaggered: true, attackerId: 10);
            Assert.Greater(melee.ExtraKnockback, 0f);
            Assert.Greater(melee.RootSeconds, 0f);

            // 002 깨진 어금니(투척 충돌 파편 3발)
            items.Add("002");
            Assert.AreEqual(3, engine.ThrowImpactShardCount());

            // 106 건초 베개(낙하 피해 경감)
            Assert.AreEqual(2, engine.AdjustFallDamage(2));
            items.Add("106");
            Assert.AreEqual(1, engine.AdjustFallDamage(2));

            // 035 황금 누에(6초 무피격 보행 → 보호막 1겹), G031 장거리 만보기(연속 이동 속도 증가)
            items.Add("035");
            items.Add("G031");
            for (int i = 0; i < 65; i++)
            {
                engine.TickMovement(0.1f, isMoving: true, isWindStorm: false);
            }

            Assert.AreEqual(1, engine.ShieldLayers);
            Assert.Greater(engine.CurrentStats.MoveSpeed, PlayerStats.DefaultMoveSpeed);

            // 보호막이 피해 1회 흡수
            DamageMitigationResult blocked = engine.BeforePlayerDamaged(1, attackerId: 99, new CombatVector(1f, 0f));
            Assert.AreEqual(0, blocked.FinalDamage);
            Assert.AreEqual(0, engine.ShieldLayers);

            // 021 화살고슴 밤송이(피격 파편) + 040 바느질 게(같은 적 반격 회복)
            items.Add("021");
            items.Add("040");
            DamageMitigationResult taken = engine.BeforePlayerDamaged(1, attackerId: 99, new CombatVector(1f, 0f));
            Assert.AreEqual(1, taken.FinalDamage);
            Assert.IsTrue(taken.SpawnRetaliationShard);

            MeleeItemBonus counter = engine.EvaluateMeleeHit(targetWasStaggered: false, attackerId: 99);
            Assert.AreEqual(1, counter.HealAmount);
            // 같은 피격에 대해 1회만 회복
            MeleeItemBonus secondHit = engine.EvaluateMeleeHit(targetWasStaggered: false, attackerId: 99);
            Assert.AreEqual(0, secondHit.HealAmount);
        }
    }
}
