using System;
using System.Collections.Generic;
using CUBE.Inventory;

namespace CUBE.Combat
{
    /// <summary>
    /// 전투에서 일어난 일(휘두름·적중·헛침·투척·처치·피격·회복·착지)에 반응하는 누적 아이템 효과(docs/design/누적-아이템-도감.md, 공용-누적-아이템-도감.md).
    /// 늘 켜져 있는 값(관통 수·이동 속도·보호막 겹)은 <see cref="ItemEffectEngine"/> 이 갖고, 땅이나 적에게 무언가를 하는 효과를 여기서 한다.
    /// 근접은 <c>ItemArts.Melee.cs</c>, 투척은 <c>ItemArts.Shots.cs</c>, 피격·회복·착지·처치는 <c>ItemArts.Body.cs</c>.
    /// 아이템이 주는 피해는 적중으로 치지 않아 효과끼리 끝없이 이어지지 않는다.
    /// </summary>
    public sealed partial class ItemArts : FieldArts
    {
        // PROVISIONAL(확정 아님): 이 클래스의 시간·거리·피해는 모두 시험값이다. 도감에는 수치가 정해져 있지 않다.
        private const float ShortStaggerSeconds = 0.8f;
        private const float StillBeforeDewSeconds = 2f;
        private const float StillBeforeFrostSeconds = 1.5f;
        private const float StillBeforeLadleSeconds = 3f;
        private const float StillBeforeStitchSeconds = 3f;
        private const float LadleQuietRadius = 6f;
        private const float RefreshSeconds = 0.3f;
        private const float PoolWetSeconds = 2f;
        private const float SeedTouchRadius = 0.5f;
        private const float SeedBurstRadius = 1.2f;
        private const float SeedSlowSeconds = 3f;
        private const float OrbArmSeconds = 0.5f;
        private const float TagApproach = 0.6f;
        private const float TagRootSeconds = 1.2f;
        private const float LureStrikeRadius = 1.2f;
        private const float AcornPush = 1f;

        // 아이템 파편은 무기 없이 날 수 없어 돌을 빌린다.
        private static readonly Weapon ShardCarrier = WeaponCatalog.ById("W001");

        private readonly IItemField _game;
        private readonly CollectedItems _items;
        private readonly HashSet<int> _acornPopped = new();
        private CombatVector _owner;
        private bool _isWet;
        private bool _isRaining;
        private float _still;

        public ItemArts(IItemField field, CollectedItems items)
            : base(field)
        {
            _game = field;
            _items = items ?? throw new ArgumentNullException(nameof(items));
        }

        /// <summary>이 클래스가 효과를 내는 아이템.</summary>
        public static IReadOnlyList<string> ItemIds { get; } = new[]
        {
            "004", "005", "006", "013", "014", "016", "017", "022", "026", "027", "028", "032", "033", "034", "036", "037", "038",
            "041", "042", "043", "045", "067", "069", "072", "090", "098", "112", "116",
            "G006", "G007", "G011", "G012", "G013", "G014", "G016", "G017", "G018", "G021", "G023", "G025", "G030",
            "G041", "G042", "G043", "G044", "G046", "G048", "G061", "G081", "G094", "G095", "G097",
        };

        /// <summary>새 판: 남은 구역과 쌓아 둔 준비를 모두 버린다. 장소만 옮길 때는 <see cref="Clear"/> 를 쓴다.</summary>
        public void ResetRun()
        {
            Clear();
            _still = 0f;
            ResetMelee();
            ResetShots();
            ResetBody();
        }

        /// <inheritdoc/>
        public override void Clear()
        {
            base.Clear();
            _acornPopped.Clear();
            _marks.Clear();
            _awaitingMiss = false;
            _dummySpot = null;
            _chaserId = -1;
        }

        /// <summary>플레이어가 어떻게 있는지 알린다. 멈춰 서거나 젖어야 준비되는 아이템이 이것으로 충전된다.</summary>
        public void Sense(float deltaTime, CombatVector owner, bool isMoving, bool isWet, bool isRaining)
        {
            _owner = owner;
            _isWet = isWet;
            _isRaining = isRaining;
            _still = isMoving ? 0f : _still + deltaTime;

            SenseMiss();
            SenseCrowd();
            SenseStillness();
            SenseChaser();
            SenseDummy();
            SenseLureStrikes();
        }

        /// <inheritdoc/>
        protected override bool TickZone(WeaponZone zone, CombatVector owner)
        {
            switch (zone.Kind)
            {
                case WeaponZoneKind.Pool:
                    foreach (WeaponTarget target in Around(zone.Position, zone.Radius))
                    {
                        if (zone.ItemId == "016")
                        {
                            target.Brain.Status.ApplySlow(RefreshSeconds);
                        }
                        else
                        {
                            target.Brain.Status.ApplyWet(PoolWetSeconds);
                        }
                    }

                    return true;
                case WeaponZoneKind.Seed:
                    return !TryBurstSeed(zone);
                case WeaponZoneKind.Orb:
                    if (zone.Duration - zone.Remaining < OrbArmSeconds || (owner - zone.Position).Length > zone.Radius)
                    {
                        return true;
                    }

                    int healed = Heal(1);
                    if (healed > 0)
                    {
                        _game.Announce(zone.ItemId, "회복 구슬 밟음", $"체력 {healed} 회복");
                    }

                    return healed == 0;
                case WeaponZoneKind.Dummy:
                    return (owner - zone.Position).Length > DummyCollapseDistance;
                case WeaponZoneKind.Tag:
                    return TickTag(zone);
                default:
                    return true;
            }
        }

        private bool Has(string itemId) => _items.Contains(itemId);

        private WeaponZone Leave(WeaponZoneKind kind, string itemId, CombatVector position, float radius, float seconds)
        {
            WeaponZone zone = AddZone(kind, null, position, radius, seconds);
            zone.ItemId = itemId;
            return zone;
        }

        private void LeaveLure(WeaponZoneKind kind, string itemId, CombatVector position, float seconds)
        {
            Leave(kind, itemId, position, 0.3f, seconds).LureRadius = ItemLureRadius;
        }

        private void ShowRipple(string itemId, CombatVector center, float radius) => Leave(WeaponZoneKind.Ripple, itemId, center, radius, 0.45f);

        private void ShowBeam(string itemId, CombatVector from, CombatVector to, float halfWidth)
        {
            Leave(WeaponZoneKind.Beam, itemId, from, halfWidth, 0.3f).End = to;
        }

        // 가장 가까운 적. ignoredId 는 건너뛴다.
        private bool TryNearest(CombatVector from, float reach, int ignoredId, out WeaponTarget nearest)
        {
            List<WeaponTarget> found = Around(from, reach);
            found.RemoveAll(target => target.Id == ignoredId);
            nearest = default;
            float best = float.MaxValue;
            foreach (WeaponTarget target in found)
            {
                float distance = (target.Brain.Position - from).Length;
                if (distance < best)
                {
                    best = distance;
                    nearest = target;
                }
            }

            return found.Count > 0;
        }

        private void Spark(string itemId, CombatVector from, WeaponTarget target)
        {
            ShowBeam(itemId, from, target.Brain.Position, 0.12f);
            _game.StrikeByItem(itemId, target, 1, from);
        }

        private void LaunchShards(CombatVector origin, CombatVector forward, float range, int[] ignored, params float[] degrees)
        {
            foreach (float angle in degrees)
            {
                var shard = new PlayerProjectile(
                    ShardCarrier, origin, Rotate(forward, angle), damage: 1, isShard: true, overrideRange: range, overrideSpeed: 9f);
                foreach (int id in ignored)
                {
                    shard.Ignore(id);
                }

                _field.Launch(shard);
            }
        }

        private bool TryBurstSeed(WeaponZone seed)
        {
            if (Around(seed.Position, SeedTouchRadius).Count == 0)
            {
                return false;
            }

            List<WeaponTarget> muddy = Around(seed.Position, SeedBurstRadius);
            muddy.ForEach(target => target.Brain.Status.ApplySlow(SeedSlowSeconds));
            ShowRipple(seed.ItemId, seed.Position, SeedBurstRadius);
            _game.Announce(seed.ItemId, "적이 진흙 씨앗을 밟음", $"적 {muddy.Count}명 둔화 {SeedSlowSeconds:0.#}초");
            return true;
        }

        private bool TickTag(WeaponZone tag)
        {
            if (!TryFind(tag.TargetId, out WeaponTarget tied))
            {
                return false;
            }

            tag.Position = tied.Brain.Position;
            float distance = (tag.Position - _owner).Length;
            _tagFarthest = Math.Max(_tagFarthest, distance);
            if (distance > _tagFarthest - TagApproach)
            {
                return true;
            }

            tied.Brain.Status.ApplyRoot(TagRootSeconds);
            _game.Announce(tag.ItemId, "끈을 묶은 적이 다가옴", $"고정 {TagRootSeconds:0.#}초");
            return false;
        }

        // 112 도토리 뇌관: 적이 미끼 곁에서 공격하면 그 공격마다 한 번 터진다.
        private void SenseLureStrikes()
        {
            if (!Has("112"))
            {
                return;
            }

            foreach (WeaponTarget target in Where(_ => true))
            {
                CombatVector position = target.Brain.Position;
                CombatVector? lure = target.Brain.Phase == EnemyPhase.Attack ? _game.LureFor(position) : null;
                if (lure == null)
                {
                    _acornPopped.Remove(target.Id);
                    continue;
                }

                if ((lure.Value - position).Length <= LureStrikeRadius + target.Radius && _acornPopped.Add(target.Id))
                {
                    ShowRipple("112", lure.Value, LureStrikeRadius);
                    Push(target, Away(target, lure.Value, target.Brain.AttackDirection * -1f) * AcornPush);
                    _game.Announce("112", "적이 미끼를 공격", $"밀어냄 {AcornPush:0.#}");
                }
            }
        }
    }
}
