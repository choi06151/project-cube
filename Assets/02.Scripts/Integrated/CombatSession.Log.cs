using System;
using CUBE.Combat;
using CUBE.Loot;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary><see cref="CombatSession"/> 의 이벤트 기록. 결과가 적용된 뒤의 실제 값을 읽어 적는다. 듣는 곳이 없으면 문장을 만들지 않는다.</summary>
    internal sealed partial class CombatSession
    {
        private const float FullPedometerSpeed = PlayerStats.DefaultMoveSpeed + 0.2499f;

        /// <summary>결과가 확정된 일을 알린다.</summary>
        public event Action<CombatEvent> Logged;

        /// <summary>이벤트를 남긴다.</summary>
        public void Log(CombatEventKind kind, string text)
        {
            Logged?.Invoke(new CombatEvent(Time.timeSinceLevelLoad, kind, text));
        }

        private void LogItem(string itemId, string condition, string result)
        {
            if (Logged != null)
            {
                Log(CombatEventKind.Item, $"{ItemLabel(itemId)} {condition} → {result}");
            }
        }

        private void LogMovementItems(bool isMoving, int shieldBefore, float speedBefore, float speed)
        {
            if (Effects.ShieldLayers > shieldBefore)
            {
                LogItem(isMoving ? "035" : "076", isMoving ? "6초 무피격 보행" : "바람 속 2초 정지", $"보호막 {shieldBefore} → {Effects.ShieldLayers}");
            }

            if (speed >= FullPedometerSpeed && speedBefore < FullPedometerSpeed)
            {
                LogItem("G031", "5초 연속 보행", $"이동 속도 {PlayerStats.DefaultMoveSpeed:0.00} → {speed:0.00}배");
            }
        }

        // 때리기 전과 후의 실제 값을 비교해 적는다(무기 설명을 옮겨 적지 않는다).
        private void LogHit(string attack, BiomeEnemyField.SpawnEntry entry, EnemySnapshot before, int healthAfter)
        {
            if (Logged == null || entry.Actor == null)
            {
                return;
            }

            EnemyBrain brain = entry.Actor.Brain;
            string text = $"{attack} → {entry.Label} · 피해 {before.Health - healthAfter} · 체력 {before.Health} → {healthAfter}";
            if (healthAfter <= 0)
            {
                Log(CombatEventKind.Hit, text + " · 처치");
                return;
            }

            text += StatusChange("비틀거림", before.Stagger, brain.Status.StaggerRemaining);
            text += StatusChange("고정", before.Root, brain.Status.RootRemaining);
            text += StatusChange("둔화", before.Slow, brain.Status.SlowRemaining);
            text += StatusChange("젖음", before.Wet, brain.Status.WetRemaining);
            float moved = (brain.Position - before.Position).Length;
            if (moved > 0.05f)
            {
                text += $" · 위치 이동 {moved:0.0}";
            }

            Log(CombatEventKind.Hit, text);
        }

        private void LogMeleeItems(BiomeEnemyField.SpawnEntry entry, MeleeItemBonus bonus, int healthBefore)
        {
            if (Logged == null)
            {
                return;
            }

            LogAttackPower();

            // 쓰러진 적은 밀리거나 묶이지 않으므로 발동했다고 적지 않는다.
            if (!entry.Actor.Brain.Health.IsDead)
            {
                if (bonus.ExtraKnockback > 0f)
                {
                    LogItem("003", "근접 적중", $"{entry.Label} 추가 밀림 {bonus.ExtraKnockback:0.0}");
                }

                if (bonus.RootSeconds > 0f)
                {
                    LogItem("025", "비틀거리는 적 근접 적중", $"{entry.Label} 고정 {entry.Actor.Brain.Status.RootRemaining:0.0}초");
                }
            }

            if (bonus.HealAmount > 0)
            {
                LogItem("040", $"{entry.Label}에게 반격 적중", PlayerHealth.Current > healthBefore
                    ? $"체력 {healthBefore} → {PlayerHealth.Current}"
                    : "체력이 가득 차 회복 없음");
            }
        }

        private void LogProjectileItems(PlayerProjectile projectile, BiomeEnemyField.SpawnEntry entry)
        {
            if (Logged == null || projectile.IsShard)
            {
                return;
            }

            LogAttackPower();

            // 무기 자체 관통을 다 쓴 다음의 관통이 아이템 몫이다.
            if (projectile.Alive && Effects.ExtraThrowPierces() > 0 && projectile.PiercesUsed > WeaponArts.InnatePierces(projectile.Weapon))
            {
                LogItem("G001", "투척 적중", $"{entry.Label}을(를) 뚫고 계속 날아감");
            }
        }

        private void LogAttackPower()
        {
            if (Effects.CurrentStats.AttackPower > 0)
            {
                LogItem("G098", "공격 적중", $"피해 +{Effects.CurrentStats.AttackPower}");
            }
        }

        private void LogBounce(PlayerProjectile projectile)
        {
            // 무기 자체 도탄을 다 쓴 다음의 도탄이 아이템 몫이다.
            if (Effects.ExtraThrowBounces() > 0 && projectile.BouncesUsed > projectile.Weapon.InnateBounces)
            {
                LogItem("001", "투척물이 벽에 부딪힘", "한 번 더 튕겨 날아감");
            }
        }

        private void LogThrow(Weapon thrown, bool isWindStorm)
        {
            if (Logged == null)
            {
                return;
            }

            if (thrown.ConsumeKind == WeaponConsumeKind.SingleThrow)
            {
                Log(CombatEventKind.Gear, $"{thrown.DisplayName} 던짐 · 소모되어 맨손");
            }

            if (isWindStorm && Effects.UsesWindCurve())
            {
                LogItem("020", "바람 폭풍에서 투척", "투척물이 바람을 타고 휨");
            }
        }

        private void LogDeflect(Weapon weapon)
        {
            if (Logged != null)
            {
                Log(CombatEventKind.Hit, $"{weapon.DisplayName} → 적 탄을 {(WeaponArts.Reflects(weapon, StageOfWeapon(weapon)) ? "되돌림" : "쳐냄")}");
            }
        }

        private void LogBroken(Weapon worn)
        {
            if (Logged != null)
            {
                Log(CombatEventKind.Gear, $"{worn.DisplayName} 내구도 0 · 부러져 맨손");
            }
        }

        private void LogShieldAbsorb(string source, int amount, int shieldBefore)
        {
            if (Logged != null)
            {
                Log(CombatEventKind.Item, $"보호막이 {source}의 피해 {amount} 흡수 · 보호막 {shieldBefore} → {Effects.ShieldLayers}");
            }
        }

        private void LogPlayerDamage(string source, int before)
        {
            if (Logged != null)
            {
                string fallen = PlayerHealth.IsDead ? " (쓰러짐)" : string.Empty;
                Log(CombatEventKind.Player, $"{source}에 피격 · 내 체력 {before} → {PlayerHealth.Current}{fallen}");
            }
        }

        private void LogEquipped(string how, Weapon dropped)
        {
            if (Logged == null)
            {
                return;
            }

            string durability = Weapon.Current.MaxDurability > 0
                ? $" (내구도 {Weapon.Durability}/{Weapon.Current.MaxDurability})"
                : string.Empty;
            string swap = dropped != null ? $" · {dropped.DisplayName} 내려놓음" : string.Empty;
            Log(CombatEventKind.Gear, $"{Weapon.Current.DisplayName} {how}{durability}{swap} · 누적 아이템 {Items.Count}종 보유");
        }

        private void LogAcquired(string source, ChestOpenResult result)
        {
            if (Logged != null)
            {
                Log(CombatEventKind.Gear, result.Item != null
                    ? $"{source}에서 {ItemLabel(result.Item.Id)} 획득 · 누적 {Items.Count}종"
                    : $"{source}: 나올 아이템 없음(이미 가진 아이템은 다시 나오지 않는다)");
            }
        }

        private EnemySnapshot Snapshot(BiomeEnemyField.SpawnEntry entry)
        {
            return Logged != null ? new EnemySnapshot(entry.Actor.Brain) : default;
        }

        private static string ItemLabel(string itemId) => $"[{itemId} {ThreeBiomeCatalogData.NameOf(itemId)}]";

        private static string StatusChange(string name, float before, float after)
        {
            return after > before + 0.01f ? $" · {name} {after:0.0}초" : string.Empty;
        }

        /// <summary>때리기 직전 적의 값.</summary>
        private readonly struct EnemySnapshot
        {
            public EnemySnapshot(EnemyBrain brain)
            {
                Health = brain.Health.Current;
                Position = brain.Position;
                Slow = brain.Status.SlowRemaining;
                Stagger = brain.Status.StaggerRemaining;
                Root = brain.Status.RootRemaining;
                Wet = brain.Status.WetRemaining;
            }

            public int Health { get; }

            public CombatVector Position { get; }

            public float Slow { get; }

            public float Stagger { get; }

            public float Root { get; }

            public float Wet { get; }
        }
    }
}
