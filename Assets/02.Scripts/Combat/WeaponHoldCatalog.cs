using System.Collections.Generic;
using CUBE.Combat;

namespace CUBE.CombatView
{
    /// <summary>
    /// 주무기 54종을 쥐는 법. 좌표는 <c>Resources/Weapons/&lt;id&gt;.png</c>(32×32)에서 잰 PROVISIONAL(확정 아님) 값이라 원화가 바뀌면 다시 잰다.
    /// </summary>
    public static class WeaponHoldCatalog
    {
        private static readonly WeaponHold Default = new(WeaponHoldStyle.Swing, 8, 25, 45);

        private static readonly Dictionary<string, WeaponHold> Holds = new()
        {
            ["W001"] = new(WeaponHoldStyle.Carry, 16, 20, 0),
            ["W002"] = new(WeaponHoldStyle.Swing, 8, 25, 45),
            ["W003"] = new(WeaponHoldStyle.Thrust, 12, 20, 45),
            ["W004"] = new(WeaponHoldStyle.Carry, 16, 22, 0),
            ["W005"] = new(WeaponHoldStyle.Swing, 16, 24, 90),
            ["W006"] = new(WeaponHoldStyle.Carry, 16, 18, 0),
            ["W007"] = new(WeaponHoldStyle.Carry, 22, 8, 0),
            ["W008"] = new(WeaponHoldStyle.Carry, 14, 20, 0),
            ["W009"] = new(WeaponHoldStyle.Swing, 8, 26, 45),

            ["W010"] = new(WeaponHoldStyle.Swing, 8, 25, 62),
            ["W011"] = new(WeaponHoldStyle.Thrust, 14, 18, 45),
            ["W012"] = new(WeaponHoldStyle.Carry, 16, 20, 0),
            ["W013"] = new(WeaponHoldStyle.Swing, 25, 23, 111),
            ["W014"] = new(WeaponHoldStyle.Thrust, 16, 24, 90),

            ["W015"] = new(WeaponHoldStyle.Swing, 16, 25, 90),
            ["W016"] = new(WeaponHoldStyle.Swing, 16, 25, 90),
            ["W017"] = new(WeaponHoldStyle.Aim, 8, 24, 0),
            ["W018"] = new(WeaponHoldStyle.Thrust, 6, 28, 25),
            ["W019"] = new(WeaponHoldStyle.Aim, 5, 18, 0),

            ["W020"] = new(WeaponHoldStyle.Carry, 14, 20, 0),
            ["W021"] = new(WeaponHoldStyle.Swing, 16, 25, 90),
            ["W022"] = new(WeaponHoldStyle.Carry, 16, 8, 0),
            ["W023"] = new(WeaponHoldStyle.Swing, 6, 25, 45),
            ["W024"] = new(WeaponHoldStyle.Swing, 8, 24, 90),

            ["W025"] = new(WeaponHoldStyle.Thrust, 10, 22, 45),
            ["W026"] = new(WeaponHoldStyle.Carry, 9, 11, 0),
            ["W027"] = new(WeaponHoldStyle.Carry, 16, 20, 0),
            ["W028"] = new(WeaponHoldStyle.Swing, 5, 26, 45),
            ["W029"] = new(WeaponHoldStyle.Carry, 6, 8, 0),

            ["W030"] = new(WeaponHoldStyle.Swing, 9, 24, 90),
            ["W031"] = new(WeaponHoldStyle.Thrust, 10, 23, 45),
            ["W032"] = new(WeaponHoldStyle.Thrust, 6, 25, 45),
            ["W033"] = new(WeaponHoldStyle.Thrust, 16, 22, 90),
            ["W034"] = new(WeaponHoldStyle.Swing, 11, 9, 303),

            ["W035"] = new(WeaponHoldStyle.Swing, 8, 24, 45),
            ["W036"] = new(WeaponHoldStyle.Carry, 13, 6, 0),
            ["W037"] = new(WeaponHoldStyle.Thrust, 8, 23, 45),
            ["W038"] = new(WeaponHoldStyle.Aim, 5, 18, 0),
            ["W039"] = new(WeaponHoldStyle.Carry, 9, 11, 0),

            ["W040"] = new(WeaponHoldStyle.Swing, 16, 27, 90),
            ["W041"] = new(WeaponHoldStyle.Swing, 5, 27, 45),
            ["W042"] = new(WeaponHoldStyle.Carry, 16, 5, 0),
            ["W043"] = new(WeaponHoldStyle.Aim, 4, 18, 0),
            ["W044"] = new(WeaponHoldStyle.Swing, 8, 23, 72),

            ["W045"] = new(WeaponHoldStyle.Thrust, 16, 26, 90),
            ["W046"] = new(WeaponHoldStyle.Swing, 16, 27, 90),
            ["W047"] = new(WeaponHoldStyle.Carry, 16, 18, 0),
            ["W048"] = new(WeaponHoldStyle.Thrust, 16, 25, 90),
            ["W049"] = new(WeaponHoldStyle.Carry, 16, 26, 0),

            ["W050"] = new(WeaponHoldStyle.Swing, 7, 25, 45),
            ["W051"] = new(WeaponHoldStyle.Carry, 17, 19, 0),
            ["W052"] = new(WeaponHoldStyle.Aim, 6, 20, 0),
            ["W053"] = new(WeaponHoldStyle.Thrust, 9, 24, 45),
            ["W054"] = new(WeaponHoldStyle.Carry, 16, 17, 0),
        };

        public static WeaponHold Of(Weapon weapon) => Holds.TryGetValue(weapon.Id, out WeaponHold hold) ? hold : Default;
    }
}
