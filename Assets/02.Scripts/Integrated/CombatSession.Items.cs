using CUBE.Combat;
using CUBE.CombatView;

namespace CUBE.Integrated
{
    /// <summary>
    /// <see cref="CombatSession"/> 과 누적 아이템 반응(<see cref="ItemArts"/>)의 이음매. 전투에서 일어난 일을 알려 주고, 아이템이 시키는 피해·보호막·기록을 맡는다.
    /// 탐험과 작업장이 같은 본체를 쓰므로 여기에 이으면 양쪽에서 작동한다.
    /// </summary>
    internal sealed partial class CombatSession
    {
        // PROVISIONAL(확정 아님): 빙상검이 미끄러지는 시간.
        private const float SlideSeconds = 0.18f;

        private readonly ItemArts _reactions;
        private readonly WeaponZoneView _reactionView;
        private bool _isMoving;
        private bool _isWet;
        private bool _isRaining;

        /// <summary>보호막 표시 문구. 없으면 빈 문자열.</summary>
        public string ShieldText
        {
            get
            {
                string front = Effects.ShieldLayers > 0 ? $"보호막 {Effects.ShieldLayers}" : string.Empty;
                string back = _reactions.HasBackShield ? "등 보호막 1" : string.Empty;
                return front.Length > 0 && back.Length > 0 ? $"{front} · {back}" : front + back;
            }
        }

        bool IItemField.HasShield => Effects.ShieldLayers > 0;

        bool IItemField.IsAttackPending => _arts.IsBusy;

        bool IItemField.GrantShield() => Effects.GrantShield();

        void IItemField.StrikeByItem(string itemId, WeaponTarget target, int damage, CombatVector from)
        {
            BiomeEnemyField.SpawnEntry entry = EntryOf(target.Id);
            if (entry == null)
            {
                return;
            }

            EnemySnapshot before = Snapshot(entry);
            if (!target.Brain.TakeDamage(damage, from))
            {
                return;
            }

            LogHit(ItemLabel(itemId), entry, before, target.Brain.Health.Current);
            Enemies.NotifyDamaged(entry);
            if (target.Brain.Health.IsDead)
            {
                _reactions.Killed(target, null, melee: false);
            }
        }

        CombatVector? IItemField.LureFor(CombatVector position) => LureFor(position);

        void IItemField.Announce(string itemId, string condition, string result) => LogItem(itemId, condition, result);

        void IWeaponField.HitWall(WeaponTarget target) => _reactions.WallHit(target);

        // 무기와 아이템이 놓은 미끼 중 가까운 쪽.
        private CombatVector? LureFor(CombatVector position)
        {
            CombatVector? byWeapon = _arts.LureFor(position);
            CombatVector? byItem = _reactions.LureFor(position);
            if (byWeapon == null || byItem == null)
            {
                return byWeapon ?? byItem;
            }

            return (byWeapon.Value - position).Length <= (byItem.Value - position).Length ? byWeapon : byItem;
        }

        private void SwingMelee(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            // 꽂아 둔 것을 거두거나 새로 꽂는 동작은 빗나가도 헛친 것이 아니다.
            bool wasPlanted = _arts.IsPlanted(weapon);
            _reactions.BeginSwing(facing);
            WeaponStage stage = StageOfWeapon(weapon);
            _arts.Swing(weapon, origin, facing, damage, stage, TakeCharge());

            // 빙상검은 베면서 앞으로 미끄러진다.
            float slide = WeaponArts.SlideDistance(weapon, stage);
            if (slide > 0f)
            {
                Player.Lunge(facing, slide, SlideSeconds);
            }

            _reactions.EndSwing(weapon, origin, facing, damage, canMiss: !wasPlanted && !_arts.IsPlanted(weapon));

            // 부패의 계절: 터진 버섯만큼 체력이 찬다.
            int heal = _arts.TakeHeal();
            if (heal > 0)
            {
                _reactions.Heal(heal);
            }
        }
    }
}
