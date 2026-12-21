using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Player;
using UnityEngine;
using PlayerInput = CUBE.Player.PlayerInput;

namespace CUBE.Integrated
{
    /// <summary>
    /// 동작 방식이 있는 무기를 드는 일과, 그 동작(<see cref="IWeaponMotion"/>)이 본체에 요청하는 일.
    /// 지금은 여행자의 직검 하나뿐이고 무기 카탈로그에 없으므로 피해는 지금 든 무기의 값을 기준으로 한다. PROVISIONAL(확정 아님).
    /// </summary>
    internal sealed partial class CombatSession : IWeaponMotionHost
    {
        private const string TravelerSwordKey = "TravelerSword";

        private IWeaponMotion _motion;
        // 큐브 화면에 다녀와 플레이어를 다시 만들어도 주운 무기는 남는다.
        private bool _motionHeld;

        /// <summary>동작 무기(직검)를 들고 있는가.</summary>
        public bool HoldsMotionWeapon { get; private set; }

        private IWeaponMotion ActiveMotion => HoldsMotionWeapon ? _motion : null;

        DetailPlayer IWeaponMotionHost.Player => Player;

        PlayerCoreView IWeaponMotionHost.Core => CoreView;

        bool IWeaponMotionHost.IsDead => PlayerHealth.IsDead;

        IReadOnlyList<WeaponTarget> IWeaponMotionHost.Targets => ((IWeaponField)this).Targets;

        /// <summary>직검을 들거나 내려놓는다.</summary>
        public void SetMotionWeapon(bool on)
        {
            _motion?.Stop();
            HoldsMotionWeapon = on && LoadMotion();
            _motionHeld = HoldsMotionWeapon;
        }

        /// <summary>동작 무기를 들었으면 그 무기가 입력을 먼저 가져간다.</summary>
        public PlayerInput TickWeaponMotion(PlayerInput input, Camera camera, float deltaTime) =>
            ActiveMotion?.Tick(input, camera, deltaTime) ?? input;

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

        private bool LoadMotion()
        {
            if (Player == null)
            {
                return false;
            }

            _motion ??= new ComboWeaponMotion(this, TravelerSwordKey);
            return _motion.Load();
        }

        // 바닥에 꽂힌 직검 그림. 플레이어가 아직 없거나 자원이 없으면 null.
        private Sprite TravelerSwordIcon() => LoadMotion() ? _motion.Icon : null;

        // 시작 지점·바닥의 직검을 줍는다. 들고 있던 무기는 발밑에 내려놓는다.
        private bool PickUpSword(WorldPickupField.PickupEntry entry)
        {
            SetMotionWeapon(true);
            if (!HoldsMotionWeapon)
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

            ShowBanner($"{_motion.DisplayName} 장착");
            return true;
        }
    }
}
