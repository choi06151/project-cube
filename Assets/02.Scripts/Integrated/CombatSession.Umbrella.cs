using CUBE.Combat;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// <see cref="CombatSession"/> 의 우산버섯 창(W052): 떨어지는 동안 갓을 펴 활강하고, 공중에서 공격하면 내리꽂는다.
    /// 충격파와 다시 튀어 오를 높이는 <see cref="WeaponArts.PlungeLanded"/> 가 정한다. 각성하면 튀어 오른 정점에서 다시 내리꽂는다.
    /// </summary>
    internal sealed partial class CombatSession
    {
        // PROVISIONAL(확정 아님): 환각에 빠진 적이 다른 적을 찾는 거리.
        private const float InfightRange = 8f;

        private readonly System.Collections.Generic.List<(int Id, CombatVector Position)> _infightBuffer = new();
        private Weapon _plungeWeapon;
        private int _plungeDamage;
        private bool _bouncing;

        private void StartPlunge(Weapon weapon, int damage)
        {
            _plungeWeapon = weapon;
            _plungeDamage = damage;
            _bouncing = false;
            Player.Plunge();
        }

        // 매 프레임: 든 무기가 우산버섯 창이면 떨어질 때 갓을 편다. 내리꽂은 뒤 땅에 닿으면 터지고, 단계에 따라 다시 튀어 오른다.
        private void TickUmbrella()
        {
            Weapon held = HeldWeapon();
            Player.Gliding = (held != null && WeaponArts.Glides(held) && _plungeWeapon == null) || _mushroomGliding;
            if (_plungeWeapon == null)
            {
                return;
            }

            WeaponStage stage = StageOfWeapon(_plungeWeapon);
            if (_bouncing && Player.IsAirborne && !Player.IsPlunging && stage == WeaponStage.Awakened
                && Player.VerticalSpeed <= 0f)
            {
                // 운석 우산: 튀어 오른 정점에서 다시 내리꽂는다.
                _bouncing = false;
                Player.Plunge();
            }

            if (!Player.JustLanded)
            {
                return;
            }

            if (_bouncing)
            {
                // 튕김 창은 한 번만 튀어 오르고 그냥 내려앉는다.
                _plungeWeapon = null;
                return;
            }

            CombatVector at = Flat(Player.Position);
            float bounce = _arts.PlungeLanded(_plungeWeapon, stage, at, Player.LastAirDrop, _plungeDamage);
            _feel.Trigger(HitFeelKind.Kill, new CombatVector(0f, 1f));
            FlushHits();
            if (bounce > 0f)
            {
                _bouncing = true;
                Player.Bounce(bounce);
            }
            else
            {
                _plungeWeapon = null;
            }
        }
    }
}
