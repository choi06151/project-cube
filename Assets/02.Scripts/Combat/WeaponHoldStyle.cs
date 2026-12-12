namespace CUBE.CombatView
{
    /// <summary>손에 쥔 무기를 공격 동작에서 어떻게 움직이는가.</summary>
    public enum WeaponHoldStyle
    {
        /// <summary>몸동작을 따라 호를 그리며 휘두른다.</summary>
        Swing,

        /// <summary>바라보는 쪽으로 곧게 내지른다.</summary>
        Thrust,

        /// <summary>바라보는 쪽을 겨눈다(쇠뇌·총).</summary>
        Aim,

        /// <summary>돌리지 않고 몸 앞으로 내민다(방패·공·그물).</summary>
        Carry,
    }
}
