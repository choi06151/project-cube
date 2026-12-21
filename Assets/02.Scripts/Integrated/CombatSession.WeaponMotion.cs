using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Player;
using UnityEngine;
using PlayerInput = CUBE.Player.PlayerInput;

namespace CUBE.Integrated
{
    /// <summary>
    /// 동작 방식(<see cref="IWeaponMotion"/>)이 있는 무기를 드는 일과, 그 동작이 본체에 요청하는 일.
    /// 태양의 대검은 주무기 칸에 든 무기를 따르고, 여행자의 직검은 무기 카탈로그에 없어 따로 든다(피해는 칸의 무기 값). PROVISIONAL(확정 아님).
    /// </summary>
    internal sealed partial class CombatSession : IWeaponMotionHost
    {
        private const string TravelerSwordKey = "TravelerSword";
        private const string SunGreatswordId = "W014";
        private const string SunGreatswordKey = "SunGreatsword";

        private readonly Dictionary<string, IWeaponMotion> _motions = new();
        private IWeaponMotion _motion;
        private string _motionKey;
        private bool _holdsTravelerSword;
        // 큐브 화면에 다녀와 플레이어를 다시 만들어도 주운 직검은 남는다.
        private bool _travelerKept;

        /// <summary>지금 외형에서 동작 무기의 몸 그림을 쓸 수 있는가(기본 주인공 외형만).</summary>
        public bool MotionBodyAllowed { get; set; } = true;

        /// <summary>동작 무기를 쓰는 중인가.</summary>
        public bool HoldsMotionWeapon => _motion != null;

        private IWeaponMotion ActiveMotion => _motion;

        /// <summary>시험용: 직검 → 태양의 대검 → 맨손 순서로 바꿔 든다.</summary>
        public void CycleTestWeapon()
        {
            if (Player == null || !MotionBodyAllowed)
            {
                return;
            }

            if (_holdsTravelerSword)
            {
                SetTravelerSword(false);
                CUBE.Combat.Weapon held = Weapon.Current;
                if (Weapon.IsArmed)
                {
                    _arts.Cancel(held);
                    Weapon.Clear();
                    Pickups.DropWeapon(held, Player.Position);
                }

                Weapon.TryPickUp(WeaponCatalog.ById(SunGreatswordId), 0f, out _);
                _reactions.Equipped(Weapon.Current);
            }
            else if (Weapon.Current.Id == SunGreatswordId)
            {
                _arts.Cancel(Weapon.Current);
                Weapon.Clear();
                _reactions.Equipped(Weapon.Current);
            }
            else
            {
                SetTravelerSword(true);
            }

            SyncMotion();
        }

        /// <summary>직검을 들거나 내려놓는다.</summary>
        public void SetTravelerSword(bool on)
        {
            _holdsTravelerSword = on && LoadMotion(TravelerSwordKey) != null;
            _travelerKept = _holdsTravelerSword;
            SyncMotion();
        }

        /// <summary>동작 무기를 들었으면 그 무기가 입력을 먼저 가져간다.</summary>
        public PlayerInput TickWeaponMotion(PlayerInput input, Camera camera, float deltaTime)
        {
            SyncMotion();
            return ActiveMotion?.Tick(input, camera, deltaTime) ?? input;
        }

        // 든 것이 바뀌면 앞 동작을 내려놓고 새 동작으로 갈아 끼운다.
        private void SyncMotion()
        {
            string key = Player == null || !MotionBodyAllowed ? null
                : _holdsTravelerSword ? TravelerSwordKey
                : Weapon.Current.Id == SunGreatswordId ? SunGreatswordKey
                : null;
            if (key == _motionKey)
            {
                return;
            }

            _motion?.Stop();
            _motionKey = key;
            _motion = key == null ? null : LoadMotion(key);
        }

        // 플레이어 개체가 사라지면 거기 붙인 그림도 함께 사라지므로 동작을 모두 버린다.
        private void ForgetMotions()
        {
            _motion?.Stop();
            _motion = null;
            _motionKey = null;
            _holdsTravelerSword = false;
            _motions.Clear();
        }

        void IWeaponMotionHost.BeginSwing(CombatVector forward) => _reactions.BeginSwing(forward);

        void IWeaponMotionHost.EndSwing(CombatVector origin, CombatVector forward, List<WeaponTarget> struck, bool finisher)
        {
            CUBE.Combat.Weapon weapon = Weapon.Current;
            int damage = StagedDamage(weapon) + Effects.CurrentStats.AttackPower;
            if (_motionKey == SunGreatswordKey)
            {
                _arts.SunGreatswordFollowUp(weapon, StageOfWeapon(weapon), origin, forward, damage, struck, finisher);
            }

            _reactions.EndSwing(weapon, origin, forward, damage, canMiss: true);
        }

        DetailPlayer IWeaponMotionHost.Player => Player;

        PlayerCoreView IWeaponMotionHost.Core => CoreView;

        bool IWeaponMotionHost.IsDead => PlayerHealth.IsDead;

        IReadOnlyList<WeaponTarget> IWeaponMotionHost.Targets => ((IWeaponField)this).Targets;

        CombatVector IWeaponMotionHost.ScreenDirection(int octant, Camera camera)
        {
            (float x, float y) = EightWay.Vector(octant);
            return ((FacingDirection(PlayerFacing.East, camera) * x) + (FacingDirection(PlayerFacing.North, camera) * y)).Normalized;
        }

        bool IWeaponMotionHost.Strike(WeaponTarget target, float scale, CombatVector from) =>
            ((IWeaponField)this).Strike(Weapon.Current, target, MotionDamage(scale), from, melee: true);

        void IWeaponMotionHost.StrikeOthers(CombatVector origin, CombatVector forward, float range, float scale) =>
            ((IWeaponField)this).StrikeOthers(Weapon.Current, origin, forward, range, MotionDamage(scale));

        void IWeaponMotionHost.FlushHits() => FlushHits();

        void IWeaponMotionHost.Feel(HitFeelKind kind, CombatVector direction) => _feel.Trigger(kind, direction);

        private int MotionDamage(float scale) =>
            Mathf.Max(1, Mathf.RoundToInt((StagedDamage(Weapon.Current) + Effects.CurrentStats.AttackPower) * scale));

        private IWeaponMotion LoadMotion(string key)
        {
            if (Player == null)
            {
                return null;
            }

            if (!_motions.TryGetValue(key, out IWeaponMotion motion))
            {
                motion = new ComboWeaponMotion(this, key);
                _motions.Add(key, motion);
            }

            return motion.Load() ? motion : null;
        }

        // 바닥에 꽂힌 직검 그림. 플레이어가 아직 없거나 자원이 없으면 null.
        private Sprite TravelerSwordIcon() => LoadMotion(TravelerSwordKey)?.Icon;

        // 시작 지점·바닥의 직검을 줍는다. 들고 있던 무기는 발밑에 내려놓는다.
        private bool PickUpSword(WorldPickupField.PickupEntry entry)
        {
            SetTravelerSword(true);
            if (!_holdsTravelerSword)
            {
                return false;
            }

            Pickups.MarkTaken(entry);
            if (Weapon.IsArmed)
            {
                CUBE.Combat.Weapon held = Weapon.Current;
                _arts.Cancel(held);
                Weapon.Clear();
                Pickups.DropWeapon(held, Player.Position);
                _reactions.Equipped(Weapon.Current);
            }

            SyncMotion();
            ShowBanner($"{_motion.DisplayName} 장착");
            return true;
        }
    }
}
