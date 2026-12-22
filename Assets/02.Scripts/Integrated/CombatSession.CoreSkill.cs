using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.World;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 삼면 코어의 왼면 스킬(R). 끼운 파츠의 군계마다 기술이 하나씩 있고 대기시간은 모두 같다
    /// (성장-탐험-전면개편안 §3.1). 모든 수치는 PROVISIONAL(확정 아님).
    /// </summary>
    internal sealed partial class CombatSession
    {
        private const float SkillCooldownSeconds = 8f;
        private const float SkillKillCutSeconds = 1.5f;
        private const float SkillRingSeconds = 0.3f;

        // 돌풍 방출(초원)
        private const float WindRadius = 4f;
        private const float WindPushDistance = 2.5f;
        private const float WindPushSeconds = 0.18f;

        // 올가미 덫(숲): 전방 부채꼴 고정
        private const float SnareRange = 5f;
        private const float SnareHalfAngle = 40f;
        private const float SnareRootSeconds = 2.5f;

        // 눈보라 장막(설원): 주변 둔화 후 동결
        private const float BlizzardRadius = 4f;
        private const float BlizzardSlowSeconds = 3f;
        private const float BlizzardFreezeSeconds = 1.2f;

        // 거울 방패(빙판): 정면 탄을 3배 피해로 되돌린다
        private const float MirrorRadius = 3.5f;
        private const int MirrorDamageScale = 3;

        // 분화 강타(화산): 주변 지면 용암 기둥
        private const float EruptionRadius = 3.5f;
        private const int EruptionDamage = 3;
        private const float EruptionBurnSeconds = 3f;

        // 급류 소환(호수): 전방 해일로 적시고 밀침
        private const float TorrentRange = 5f;
        private const float TorrentHalfAngle = 45f;
        private const float TorrentWetSeconds = 5f;
        private const float TorrentPushDistance = 2.5f;

        // 유사 소용돌이(사막): 주변 적을 앞 한 점으로 흡입
        private const float QuicksandRadius = 5f;
        private const float QuicksandAhead = 1.5f;
        private const float QuicksandSlowSeconds = 2f;

        // 수정 말뚝(수정): 앞에 기둥을 세워 가까운 적을 지지고 적 탄을 지운다
        private const float StakeAhead = 3f;
        private const float StakeSeconds = 6f;
        private const float StakeRadius = 1.8f;
        private const float StakeZapSeconds = 0.5f;
        private const int StakeZapDamage = 2;

        // 환각 포자탄(버섯): 주변 적을 환각·중독에 빠뜨려 서로 싸우게 한다
        private const float SporeRadius = 4f;
        private const float SporeHallucinationSeconds = 4f;
        private const int SporePoisonStacks = 2;

        private readonly CoreSkillCooldown _skillCooldown = new(SkillCooldownSeconds, SkillKillCutSeconds);
        private readonly List<(BiomeEnemyField.SpawnEntry Entry, EasedPush Push)> _skillPushes = new();
        private readonly List<CrystalStake> _stakes = new();
        private SpriteRenderer _skillRing;
        private float _skillRingLeft;
        private float _skillRingRadius;

        private sealed class CrystalStake
        {
            public CombatVector Position;
            public float Left;
            public float ZapClock;
            public SpriteRenderer Ring;
        }

        /// <summary>R 스킬이 다시 쓸 수 있게 되기까지 남은 초.</summary>
        public float SkillCooldownRemaining => _skillCooldown.Remaining;

        /// <summary>작업장용: 주운 것처럼 그 면의 파츠를 바로 바꾼다(빠진 파츠는 버린다).</summary>
        public void EquipCoreNow(BiomeKind part, TriCoreFace face)
        {
            Core.Equip(face, part);
            ShowCoreParts();
            string news = ResonanceNews();
            if (news.Length > 0)
            {
                ShowBanner($"{CorePartCatalog.NameOf(part, face)} 장착{news}");
            }

            Log(CombatEventKind.Workshop, $"코어 {face}: {CorePartCatalog.NameOf(part, face)} 장착");
        }

        /// <summary>작업장용: 세 면을 모두 비우고 R 대기도 처음으로 돌린다.</summary>
        public void ClearCoreParts()
        {
            Core.Clear();
            _knownResonance = default;
            ShowCoreParts();
            _skillCooldown.Reset();
            Log(CombatEventKind.Workshop, "코어 비우기");
        }

        /// <summary>작업장용: R 스킬 대기를 없앤다.</summary>
        public void ResetSkillCooldown() => _skillCooldown.Reset();

        /// <summary>왼면 스킬 파츠의 이름(HUD용). 비어 있으면 null.</summary>
        public string CoreSkillName => Core.SkillBiome is { } biome ? CorePartCatalog.NameOf(biome, TriCoreFace.Skill) : null;

        /// <summary>코어 스킬을 쓴다. 파츠가 없거나 대기 중이면 false.</summary>
        public bool TryUseCoreSkill()
        {
            if (Player == null || PlayerHealth.IsDead)
            {
                return false;
            }

            if (Core.SkillBiome is not { } biome)
            {
                ShowBanner("코어 왼면에 스킬 파츠가 없다");
                return false;
            }

            string name = CorePartCatalog.NameOf(biome, TriCoreFace.Skill);
            if (!_skillCooldown.TryUse())
            {
                ShowBanner($"{name} {Mathf.CeilToInt(_skillCooldown.Remaining)}초 뒤");
                return false;
            }

            CombatVector center = Flat(Player.Position);
            CombatVector facing = SkillFacing();
            float radius;
            string result;
            switch (biome)
            {
                case BiomeKind.Grass:
                    radius = WindRadius;
                    result = $"탄 {EraseShotsAround(center)}발 삭제, 적 {PushEnemiesFrom(center)}마리 밀침";
                    break;
                case BiomeKind.Forest:
                    radius = SnareRange;
                    result = $"적 {ApplyInCone(center, facing, SnareRange, SnareHalfAngle, Snare)}마리 고정";
                    break;
                case BiomeKind.Snow:
                    radius = BlizzardRadius;
                    result = $"적 {ApplyInRadius(center, BlizzardRadius, FreezeStorm)}마리 둔화 후 동결";
                    break;
                case BiomeKind.Ice:
                    radius = MirrorRadius;
                    result = $"탄 {ReflectShotsInFront(center, facing)}발 3배로 반사";
                    break;
                case BiomeKind.Volcano:
                    radius = EruptionRadius;
                    result = $"적 {ApplyInRadius(center, EruptionRadius, e => Erupt(e, center))}마리 용암 기둥";
                    break;
                case BiomeKind.Lake:
                    radius = TorrentRange;
                    result = $"적 {ApplyInCone(center, facing, TorrentRange, TorrentHalfAngle, e => Soak(e, facing))}마리 해일";
                    break;
                case BiomeKind.Desert:
                    radius = QuicksandRadius;
                    result = $"적 {Vortex(center, facing)}마리 흡입";
                    break;
                case BiomeKind.Crystal:
                    radius = StakeRadius;
                    PlaceStake(center + (facing * StakeAhead));
                    result = "수정 말뚝 설치";
                    break;
                default:
                    radius = SporeRadius;
                    result = $"적 {ApplyInRadius(center, SporeRadius, Spore)}마리 환각·중독";
                    break;
            }

            ShowSkillRing(center, radius, biome);
            Log(CombatEventKind.Gear, $"{name}: {result}");
            return true;
        }

        private CombatVector SkillFacing()
        {
            CombatVector aim = Flat(_worldAimDirection);
            return aim.Length > 0.01f ? aim.Normalized : new CombatVector(1f, 0f);
        }

        // 원 안의 살아 있는 적 모두에게 효과를 준다. 몇 마리에게 줬는지 돌려준다.
        private int ApplyInRadius(CombatVector center, float radius, System.Action<BiomeEnemyField.SpawnEntry> effect)
        {
            int count = 0;
            foreach (BiomeEnemyField.SpawnEntry entry in Enemies.Entries)
            {
                if (IsAlive(entry) && (entry.Actor.Brain.Position - center).Length <= radius + entry.Actor.BodyRadius)
                {
                    effect(entry);
                    count++;
                }
            }

            return count;
        }

        private int ApplyInCone(CombatVector center, CombatVector facing, float range, float halfAngle, System.Action<BiomeEnemyField.SpawnEntry> effect)
        {
            float minDot = Mathf.Cos(halfAngle * Mathf.Deg2Rad);
            int count = 0;
            foreach (BiomeEnemyField.SpawnEntry entry in Enemies.Entries)
            {
                if (!IsAlive(entry))
                {
                    continue;
                }

                CombatVector toEnemy = entry.Actor.Brain.Position - center;
                float distance = toEnemy.Length;
                if (distance > range + entry.Actor.BodyRadius
                    || (distance > 0.01f && CombatVector.Dot(toEnemy * (1f / distance), facing) < minDot))
                {
                    continue;
                }

                effect(entry);
                count++;
            }

            return count;
        }

        private void Snare(BiomeEnemyField.SpawnEntry entry)
        {
            entry.Actor.Brain.Status.ApplyRoot(SnareRootSeconds);
            _resonance.Mark(entry.CombatId);
        }

        private static void FreezeStorm(BiomeEnemyField.SpawnEntry entry)
        {
            entry.Actor.Brain.Status.ApplySlow(BlizzardSlowSeconds);
            entry.Actor.Brain.Status.ApplyFreeze(BlizzardFreezeSeconds);
        }

        private void Erupt(BiomeEnemyField.SpawnEntry entry, CombatVector center)
        {
            HurtEnemy(entry, EruptionDamage, center, "분화 강타");
            if (IsAlive(entry))
            {
                entry.Actor.Brain.Status.ApplyBurn(EruptionBurnSeconds);
            }
        }

        private void Soak(BiomeEnemyField.SpawnEntry entry, CombatVector facing)
        {
            entry.Actor.Brain.Status.ApplyWet(TorrentWetSeconds);
            if (entry.Spec.Move != EnemyMoveStyle.Rooted)
            {
                _skillPushes.Add((entry, new EasedPush(facing * TorrentPushDistance, WindPushSeconds)));
            }
        }

        private static void Spore(BiomeEnemyField.SpawnEntry entry)
        {
            entry.Actor.Brain.Status.ApplyHallucination(SporeHallucinationSeconds);
            entry.Actor.Brain.Status.ApplyPoison(SporePoisonStacks);
        }

        private int Vortex(CombatVector center, CombatVector facing)
        {
            CombatVector point = center + (facing * QuicksandAhead);
            return ApplyInRadius(center, QuicksandRadius, entry =>
            {
                entry.Actor.Brain.Status.ApplySlow(QuicksandSlowSeconds);
                _resonance.Expose(entry.CombatId);
                if (entry.Spec.Move == EnemyMoveStyle.Rooted)
                {
                    return;
                }

                CombatVector pull = point - entry.Actor.Brain.Position;
                _skillPushes.Add((entry, new EasedPush(pull, WindPushSeconds * 2f)));
            });
        }

        // 정면 반원 안의 적 탄을 3배 피해의 내 탄으로 되돌린다.
        private int ReflectShotsInFront(CombatVector center, CombatVector facing)
        {
            Weapon weapon = Weapon.Current;
            int reflected = 0;
            for (int i = _enemyShots.Count - 1; i >= 0; i--)
            {
                ProjectileView shot = _enemyShots[i];
                CombatVector toShot = shot.Projectile.Position - center;
                if (toShot.Length > MirrorRadius || (toShot.Length > 0.01f && CombatVector.Dot(toShot.Normalized, facing) < 0f))
                {
                    continue;
                }

                _enemyShots.RemoveAt(i);
                AddPlayerShot(new PlayerProjectile(
                    weapon, shot.Projectile.Position, shot.Projectile.Direction * -1f, ReflectedDamageOf(weapon) * MirrorDamageScale,
                    isShard: true, overrideRange: ReflectedRange, overrideSpeed: ReflectedSpeed));
                shot.Destroy();
                reflected++;
            }

            return reflected;
        }

        private int EraseShotsAround(CombatVector center)
        {
            int erased = 0;
            for (int i = _enemyShots.Count - 1; i >= 0; i--)
            {
                if ((_enemyShots[i].Projectile.Position - center).Length <= WindRadius)
                {
                    _enemyShots[i].Destroy();
                    _enemyShots.RemoveAt(i);
                    erased++;
                }
            }

            return erased;
        }

        // 뿌리 박힌 적은 밀리지 않는다(무리 분리와 같은 규칙). 중간보스·코어 심장은 대상이 아니다.
        private int PushEnemiesFrom(CombatVector center)
        {
            int count = 0;
            foreach (BiomeEnemyField.SpawnEntry entry in Enemies.Entries)
            {
                if (!IsAlive(entry) || entry.Spec.Move == EnemyMoveStyle.Rooted)
                {
                    continue;
                }

                CombatVector away = entry.Actor.Brain.Position - center;
                float distance = away.Length;
                if (distance > WindRadius + entry.Actor.BodyRadius)
                {
                    continue;
                }

                CombatVector direction = distance > 0.01f ? away * (1f / distance) : new CombatVector(1f, 0f);
                _skillPushes.Add((entry, new EasedPush(direction * WindPushDistance, WindPushSeconds)));
                count++;
            }

            return count;
        }

        private void HurtEnemy(BiomeEnemyField.SpawnEntry entry, int damage, CombatVector from, string source)
        {
            EnemySnapshot before = Snapshot(entry);
            if (entry.Actor.Brain.TakeDamage(damage, from))
            {
                LogHit(source, entry, before, entry.Actor.Brain.Health.Current);
                Enemies.NotifyDamaged(entry);
            }
        }

        private void PlaceStake(CombatVector position)
        {
            var stake = new CrystalStake { Position = position, Left = StakeSeconds };
            var ring = new GameObject("CrystalStake");
            ring.transform.SetParent(Player.Body.transform.parent, false);
            stake.Ring = ring.AddComponent<SpriteRenderer>();
            stake.Ring.sprite = PixelShapes.Ring(StakeRadius);
            stake.Ring.sortingOrder = GroundSorting.GroundLayer;
            Color32 glow = CorePlateArt.Glow(CoreRamp.Crystal);
            stake.Ring.color = new Color32(glow.r, glow.g, glow.b, 200);
            stake.Ring.transform.SetPositionAndRotation(
                new Vector3(position.X, Player.Position.y + 0.05f, position.Z), Quaternion.FromToRotation(Vector3.up, Player.Up) * Quaternion.Euler(90f, 0f, 0f));
            _stakes.Add(stake);
        }

        private void TickCoreSkill(float deltaTime)
        {
            _skillCooldown.Tick(deltaTime);
            TickCoreFate();
            for (int i = _skillPushes.Count - 1; i >= 0; i--)
            {
                (BiomeEnemyField.SpawnEntry entry, EasedPush push) = _skillPushes[i];
                if (!IsAlive(entry) || push.Done)
                {
                    _skillPushes.RemoveAt(i);
                    continue;
                }

                CombatVector before = entry.Actor.Brain.Position;
                entry.Actor.Brain.ApplyPush(push.Step(deltaTime));
                _skillPushes[i] = (entry, push); // 구조체라 진행한 값을 다시 넣어야 끝난다
                StopAtWalls(entry.Actor, before);
            }

            TickStakes(deltaTime);
            if (_skillRingLeft <= 0f || _skillRing == null)
            {
                return;
            }

            _skillRingLeft = Mathf.Max(0f, _skillRingLeft - deltaTime);
            float progress = 1f - (_skillRingLeft / SkillRingSeconds);
            float size = Mathf.Lerp(0.25f, 1f, 1f - ((1f - progress) * (1f - progress)));
            _skillRing.transform.localScale = new Vector3(size, size, 1f);
            Color c = _skillRing.color;
            _skillRing.color = new Color(c.r, c.g, c.b, 0.9f * (1f - progress));
            _skillRing.enabled = _skillRingLeft > 0f;
        }

        private void TickStakes(float deltaTime)
        {
            for (int i = _stakes.Count - 1; i >= 0; i--)
            {
                CrystalStake stake = _stakes[i];
                stake.Left -= deltaTime;
                if (stake.Left <= 0f)
                {
                    Object.Destroy(stake.Ring.gameObject);
                    _stakes.RemoveAt(i);
                    continue;
                }

                for (int s = _enemyShots.Count - 1; s >= 0; s--)
                {
                    if ((_enemyShots[s].Projectile.Position - stake.Position).Length <= StakeRadius)
                    {
                        _enemyShots[s].Destroy();
                        _enemyShots.RemoveAt(s);
                    }
                }

                stake.ZapClock += deltaTime;
                if (stake.ZapClock < StakeZapSeconds)
                {
                    continue;
                }

                stake.ZapClock = 0f;
                CombatVector at = stake.Position;
                foreach (BiomeEnemyField.SpawnEntry entry in Enemies.Entries)
                {
                    if (IsAlive(entry) && (entry.Actor.Brain.Position - at).Length <= StakeRadius + entry.Actor.BodyRadius)
                    {
                        HurtEnemy(entry, StakeZapDamage, at, "수정 말뚝");
                    }
                }
            }
        }

        private void ShowSkillRing(CombatVector center, float radius, BiomeKind biome)
        {
            if (_skillRing == null)
            {
                var ring = new GameObject("CoreSkillRing");
                ring.transform.SetParent(Player.Body.transform.parent, false);
                _skillRing = ring.AddComponent<SpriteRenderer>();
                _skillRing.sortingOrder = GroundSorting.GroundLayer;
            }

            _skillRingRadius = radius;
            _skillRing.sprite = PixelShapes.Ring(radius);
            Color32 glow = CorePlateArt.Glow((CoreRamp)(int)biome);
            _skillRing.color = new Color32(glow.r, glow.g, glow.b, 230);
            _skillRing.transform.SetPositionAndRotation(
                Player.Position + (Player.Up * 0.05f), Quaternion.FromToRotation(Vector3.up, Player.Up) * Quaternion.Euler(90f, 0f, 0f));
            _skillRingLeft = SkillRingSeconds;
        }

        private void ClearCoreSkill()
        {
            _skillPushes.Clear();
            _skillRingLeft = 0f;
            if (_skillRing != null)
            {
                _skillRing.enabled = false;
            }

            foreach (CrystalStake stake in _stakes)
            {
                if (stake.Ring != null)
                {
                    Object.Destroy(stake.Ring.gameObject);
                }
            }

            _stakes.Clear();
        }
    }
}
