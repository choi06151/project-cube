using System.Collections.Generic;
using CUBE.Combat;
using CUBE.Loot;
using CUBE.World;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 삼면 코어 오른면(운명 파츠) 패시브 9종(성장-탐험-전면개편안 §3.1). 타격·처치·투척·상자 열기 같은 기존 지점에 끼어든다.
    /// 수치는 <see cref="CoreFateRules"/> 와 이 파일의 상수이며 모두 PROVISIONAL(확정 아님).
    /// </summary>
    internal sealed partial class CombatSession
    {
        private const int CloverExtraPercent = 30;
        private const float IceShardRange = 2.8f;
        private const float IceShardSpeed = 9f;
        private const float SplitHalfAngle = 35f;
        private const int SplitDamage = 1;
        private const float ExperienceBonusPercent = 25f;

        private readonly HashSet<PlayerProjectile> _splitShots = new();
        private readonly System.Random _cloverRandom = new(7);

        private BiomeKind? Fate => Core.FateBiome;

        // 공격력에 더해지는 운명 패시브 몫(황금 천칭).
        private int FateAttackBonus() => Fate == BiomeKind.Desert ? CoreFateRules.GoldPower(Experience.Amount) : 0;

        // 도탄 횟수에 더해지는 운명 패시브 몫(결정 프리즘).
        private int FateBounceBonus() => Fate == BiomeKind.Ice ? 1 : 0;

        // 매 프레임: 모든 적에게 중독 배수를 맞추고, 회복량 보정을 켠다.
        private void TickCoreFate()
        {
            int multiplier = Fate == BiomeKind.Mushroom ? 2 : 1;
            foreach (BiomeEnemyField.SpawnEntry entry in Enemies.Entries)
            {
                if (entry.Actor != null)
                {
                    entry.Actor.Brain.Status.PoisonStackMultiplier = multiplier;
                }
            }

            _reactions.BoostHealing = Fate == BiomeKind.Lake;
        }

        // 무기가 적에게 한 번 맞은 뒤(살아 있든 죽었든) 호출한다. 맞기 직전의 상태를 받는다.
        private void ApplyFateOnStrike(BiomeEnemyField.SpawnEntry entry, bool wasFrozen, bool wasBurning, bool wasWet, CombatVector from)
        {
            if (Fate is not { } fate || !IsAlive(entry))
            {
                return;
            }

            EnemyBrain brain = entry.Actor.Brain;
            switch (fate)
            {
                case BiomeKind.Forest:
                    if (CoreFateRules.IsBehind(from, brain.Position, brain.Facing))
                    {
                        brain.TakeDamage(CoreFateRules.BackstabBonus, from);
                        Enemies.NotifyDamaged(entry);
                        Log(CombatEventKind.Gear, $"야행의 눈: 배후 타격 +{CoreFateRules.BackstabBonus}");
                    }

                    break;
                case BiomeKind.Snow:
                    if (wasFrozen)
                    {
                        brain.Status.ClearFreeze();
                        BurstIceShards(brain.Position);
                        Log(CombatEventKind.Gear, "서리 심장: 얼음 파편 폭발");
                    }

                    break;
                case BiomeKind.Volcano:
                    if (wasBurning)
                    {
                        brain.Status.AddBurnStack();
                    }

                    break;
                case BiomeKind.Lake:
                    if (wasWet)
                    {
                        brain.TakeDamage(CoreFateRules.WetBonus, from);
                        Enemies.NotifyDamaged(entry);
                    }

                    break;
            }
        }

        private void BurstIceShards(CombatVector origin)
        {
            for (int k = 0; k < 4; k++)
            {
                float radians = (k * Mathf.PI * 0.5f) + (Mathf.PI * 0.25f);
                AddPlayerShot(new PlayerProjectile(
                    Weapon.Current, origin, new CombatVector(Mathf.Cos(radians), Mathf.Sin(radians)),
                    damage: 1, isShard: true, overrideRange: IceShardRange, overrideSpeed: IceShardSpeed));
            }
        }

        // 적이 죽은 직후(OnEnemyDefeated)에 부른다.
        private void ApplyFateOnKill(BiomeEnemyField.SpawnEntry entry)
        {
            if (Fate is not { } fate || entry?.Actor == null)
            {
                return;
            }

            EnemyStatus status = entry.Actor.Brain.Status;
            switch (fate)
            {
                case BiomeKind.Volcano when status.IsBurning:
                    DamageEnemiesAround(entry.Actor.Brain.Position, CoreFateRules.CorpseBlastRadius, CoreFateRules.CorpseBlastDamage, "불씨 화로 시체 폭발");
                    break;
                case BiomeKind.Mushroom when status.IsPoisoned:
                    if (Effects.GrantShield())
                    {
                        ShowBanner("균사 뿌리: 보호막");
                    }

                    break;
                case BiomeKind.Desert:
                    Experience.Add(Mathf.CeilToInt(KillReward.ExperienceFor(entry.Spec) * ExperienceBonusPercent / 100f));
                    break;
            }
        }

        // 투사체가 적이나 수정 말뚝을 맞히면 두 갈래로 갈라진다(분광 핵). 갈라진 조각은 다시 갈라지지 않는다.
        private void SplitShot(PlayerProjectile projectile)
        {
            if (Fate != BiomeKind.Crystal || projectile.IsShard || !_splitShots.Add(projectile))
            {
                return;
            }

            for (int sign = -1; sign <= 1; sign += 2)
            {
                float radians = sign * SplitHalfAngle * Mathf.Deg2Rad;
                float cos = Mathf.Cos(radians);
                float sin = Mathf.Sin(radians);
                CombatVector d = projectile.Direction;
                var rotated = new CombatVector((d.X * cos) - (d.Z * sin), (d.X * sin) + (d.Z * cos));
                AddPlayerShot(new PlayerProjectile(
                    projectile.Weapon, projectile.Position, rotated, SplitDamage, isShard: true, overrideRange: IceShardRange, overrideSpeed: IceShardSpeed));
            }

            Log(CombatEventKind.Gear, "분광 핵: 투사체 분열");
        }

        // 수정 말뚝을 지나는 투사체도 갈라진다.
        private void SplitThroughStakes(PlayerProjectile projectile)
        {
            if (Fate != BiomeKind.Crystal || projectile.IsShard)
            {
                return;
            }

            foreach (CrystalStake stake in _stakes)
            {
                if ((projectile.Position - stake.Position).Length <= StakeRadius)
                {
                    SplitShot(projectile);
                    return;
                }
            }
        }

        // 상자를 연 뒤 네잎 클로버가 있으면 일정 확률로 아이템 하나를 더 준다(상자 등급은 아직 없어서 무료 리롤로 대신한다).
        private void CloverBonus(ChestOpener opener, string chestId, string biomeId, ChestOpenResult opened)
        {
            if (Fate != BiomeKind.Grass || opened.Item == null || _cloverRandom.Next(100) >= CloverExtraPercent)
            {
                return;
            }

            ChestOpenResult extra = opener.Open($"{chestId}#clover", biomeId);
            if (extra.Item != null)
            {
                LogAcquired("네잎 클로버", extra);
                ShowBanner("네잎 클로버: 아이템 하나 더!");
            }
        }

        private void ClearCoreFate() => _splitShots.Clear();
    }
}
