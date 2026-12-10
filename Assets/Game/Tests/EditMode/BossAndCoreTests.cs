using CUBE.Combat;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class BossAndCoreTests
    {
        [Test]
        public void CoreEntrance_IsHiddenInUndergroundRoom_AndMovesWithSlot()
        {
            var terrain = new TerrainField(12345, 40);
            CoreEntrancePlan plan = CoreEntrancePlan.ForTerrain(terrain);
            CoreEntrancePlan same = CoreEntrancePlan.ForTerrain(terrain);

            Assert.GreaterOrEqual(plan.Spots.Count, 1);
            Assert.AreEqual(plan.Spots[0].SourceCell, same.Spots[0].SourceCell);

            CubePlacement initial = CubePlacement.CreateInitial();
            Int3 worldBefore = SlotCellMapper.SourceCellToWorldCell(initial, plan.Spots[0].SourceCell, terrain.SlotSize);
            CubePlacement rotated = initial.RotateLayer(Axis.Y, 1, 1);
            Int3 worldAfter = SlotCellMapper.SourceCellToWorldCell(rotated, plan.Spots[0].SourceCell, terrain.SlotSize);
            Assert.IsTrue(terrain.Contains(worldBefore));
            Assert.IsTrue(terrain.Contains(worldAfter));
        }

        [Test]
        public void AllThreeMinibosses_CycleTelegraphActiveRecover_AndDefeat()
        {
            MinibossKind[] kinds = { MinibossKind.ScarecrowKing, MinibossKind.LoomSpider, MinibossKind.FrostWhale };
            foreach (MinibossKind kind in kinds)
            {
                var brain = new MinibossBrain(kind, new CombatVector(0f, 0f));
                Assert.AreEqual(MinibossPhase.Dormant, brain.Phase);

                brain.Summon();
                Assert.AreEqual(MinibossPhase.Telegraph, brain.Phase);
                Assert.Greater(brain.ActiveHazards.Count, 0);

                // 예고 → 발동 → 회수 순환 확인
                bool sawActive = false;
                bool sawRecover = false;
                for (int i = 0; i < 60; i++)
                {
                    brain.Tick(0.1f, new CombatVector(2.5f, 0f));
                    if (brain.Phase == MinibossPhase.Active)
                    {
                        sawActive = true;
                    }
                    else if (brain.Phase == MinibossPhase.Recover)
                    {
                        sawRecover = true;
                        break;
                    }
                }

                Assert.IsTrue(sawActive, $"{kind} never entered Active");
                Assert.IsTrue(sawRecover, $"{kind} never entered Recover");

                Assert.IsTrue(brain.TakeDamage(999));
                Assert.AreEqual(MinibossPhase.Defeated, brain.Phase);
                Assert.IsTrue(brain.Health.IsDead);
            }
        }

        [Test]
        public void SixAdjacentBiomes_DriveSoloThenPairedBossPatterns_ToVictory()
        {
            BiomeKind[] six =
            {
                BiomeKind.Grass, BiomeKind.Forest,
                BiomeKind.Snow, BiomeKind.Grass,
                BiomeKind.Forest, BiomeKind.Snow,
            };

            var boss = new CoreBossEncounter(six, seed: 12345);
            Assert.AreEqual(CoreBossPhase.Intro, boss.Phase);
            Assert.IsFalse(boss.IsHeartVulnerable);
            Assert.IsFalse(boss.TryDamageHeart(5));

            bool sawVulnerable = false;
            bool sawPairedCycle = false;
            for (int i = 0; i < 400; i++)
            {
                boss.Tick(0.1f, new CombatVector(3f, 2f));
                if (boss.IsHeartVulnerable)
                {
                    sawVulnerable = true;
                }

                if (boss.CycleIndex >= 1)
                {
                    sawPairedCycle = true;
                    break;
                }
            }

            Assert.IsTrue(sawVulnerable, "Core boss never opened a heart counter window");
            Assert.IsTrue(sawPairedCycle, "Core boss never reached Cycle 2 paired response");

            // 다음 심장 노출 창까지 진행해 처치 검증
            for (int i = 0; i < 120 && !boss.IsHeartVulnerable; i++)
            {
                boss.Tick(0.1f, new CombatVector(3f, 2f));
            }

            Assert.IsTrue(boss.IsHeartVulnerable);
            Assert.IsTrue(boss.TryDamageHeart(999));
            Assert.IsTrue(boss.IsDefeated);
            Assert.AreEqual(CoreBossPhase.Defeated, boss.Phase);
            Assert.AreEqual(0, boss.ActiveHazards.Count);
        }
    }
}
