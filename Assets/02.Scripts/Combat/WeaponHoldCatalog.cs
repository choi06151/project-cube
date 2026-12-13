using System.Collections.Generic;
using CUBE.Combat;

namespace CUBE.CombatView
{
    /// <summary>
    /// 주무기 54종을 쥐는 법. 좌표는 <c>Resources/Weapons/&lt;id&gt;.png</c>(16×16)에서 잰 PROVISIONAL(확정 아님) 값이다.
    /// 원화를 바꾸면 <c>production/art/candidates/v2/import_weapons16.py</c> 로 다시 잰다.
    /// </summary>
    public static class WeaponHoldCatalog
    {
        private static readonly WeaponHold Default = new(WeaponHoldStyle.Swing, 4, 12, 45);

        private static readonly Dictionary<string, WeaponHold> Holds = new()
        {
            ["W001"] = new(WeaponHoldStyle.Carry, 8, 7, 0),
            ["W002"] = new(WeaponHoldStyle.Swing, 2, 13, 40),
            ["W003"] = new(WeaponHoldStyle.Thrust, 2, 13, 45),
            ["W004"] = new(WeaponHoldStyle.Carry, 8, 7, 0),
            ["W005"] = new(WeaponHoldStyle.Swing, 2, 13, 30),
            ["W006"] = new(WeaponHoldStyle.Carry, 8, 8, 0),
            ["W007"] = new(WeaponHoldStyle.Carry, 8, 7, 0),
            ["W008"] = new(WeaponHoldStyle.Carry, 8, 8, 0),
            ["W009"] = new(WeaponHoldStyle.Swing, 2, 13, 51),

            ["W010"] = new(WeaponHoldStyle.Swing, 2, 12, 36),
            ["W011"] = new(WeaponHoldStyle.Carry, 7, 7, 0),
            ["W012"] = new(WeaponHoldStyle.Swing, 1, 10, 28),
            ["W013"] = new(WeaponHoldStyle.Carry, 9, 6, 0),
            ["W014"] = new(WeaponHoldStyle.Swing, 1, 12, 41),

            ["W015"] = new(WeaponHoldStyle.Swing, 2, 12, 32),
            ["W016"] = new(WeaponHoldStyle.Swing, 2, 12, 38),
            ["W017"] = new(WeaponHoldStyle.Aim, 6, 6, 0),
            ["W018"] = new(WeaponHoldStyle.Carry, 8, 7, 0),
            ["W019"] = new(WeaponHoldStyle.Aim, 8, 7, 0),

            ["W020"] = new(WeaponHoldStyle.Swing, 2, 13, 50),
            ["W021"] = new(WeaponHoldStyle.Aim, 7, 8, 0),
            ["W022"] = new(WeaponHoldStyle.Swing, 4, 13, 48),
            ["W023"] = new(WeaponHoldStyle.Swing, 2, 12, 38),
            ["W024"] = new(WeaponHoldStyle.Thrust, 2, 13, 45),

            ["W025"] = new(WeaponHoldStyle.Carry, 8, 7, 0),
            ["W026"] = new(WeaponHoldStyle.Carry, 8, 7, 0),
            ["W027"] = new(WeaponHoldStyle.Swing, 2, 12, 40),
            ["W028"] = new(WeaponHoldStyle.Carry, 8, 6, 0),
            ["W029"] = new(WeaponHoldStyle.Thrust, 1, 12, 34),

            ["W030"] = new(WeaponHoldStyle.Thrust, 1, 11, 36),
            ["W031"] = new(WeaponHoldStyle.Carry, 8, 9, 0),
            ["W032"] = new(WeaponHoldStyle.Swing, 1, 13, 45),
            ["W033"] = new(WeaponHoldStyle.Aim, 8, 7, 0),
            ["W034"] = new(WeaponHoldStyle.Swing, 1, 12, 38),

            ["W035"] = new(WeaponHoldStyle.Swing, 2, 12, 41),
            ["W036"] = new(WeaponHoldStyle.Carry, 8, 7, 0),
            ["W037"] = new(WeaponHoldStyle.Thrust, 1, 12, 41),
            ["W038"] = new(WeaponHoldStyle.Swing, 1, 12, 41),
            ["W039"] = new(WeaponHoldStyle.Carry, 8, 7, 0),

            ["W040"] = new(WeaponHoldStyle.Swing, 2, 13, 52),
            ["W041"] = new(WeaponHoldStyle.Swing, 3, 13, 47),
            ["W042"] = new(WeaponHoldStyle.Carry, 7, 7, 0),
            ["W043"] = new(WeaponHoldStyle.Aim, 8, 7, 0),
            ["W044"] = new(WeaponHoldStyle.Swing, 2, 12, 38),

            ["W045"] = new(WeaponHoldStyle.Carry, 7, 7, 0),
            ["W046"] = new(WeaponHoldStyle.Swing, 2, 13, 38),
            ["W047"] = new(WeaponHoldStyle.Aim, 9, 6, 0),
            ["W048"] = new(WeaponHoldStyle.Swing, 2, 13, 45),
            ["W049"] = new(WeaponHoldStyle.Aim, 8, 7, 0),

            ["W050"] = new(WeaponHoldStyle.Swing, 2, 12, 38),
            ["W051"] = new(WeaponHoldStyle.Aim, 8, 8, 0),
            ["W052"] = new(WeaponHoldStyle.Thrust, 1, 12, 38),
            ["W053"] = new(WeaponHoldStyle.Aim, 8, 7, 0),
            ["W054"] = new(WeaponHoldStyle.Swing, 4, 13, 50),
        };

        public static WeaponHold Of(Weapon weapon) => Holds.TryGetValue(weapon.Id, out WeaponHold hold) ? hold : Default;
    }
}
