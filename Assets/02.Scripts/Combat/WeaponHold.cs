using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>무기 원화(16×16)에서 손이 쥐는 점과 무기가 뻗는 방향.</summary>
    public readonly struct WeaponHold
    {
        public WeaponHold(WeaponHoldStyle style, int gripX, int gripY, int axisDegrees)
        {
            Style = style;
            Grip = new Vector2(gripX, gripY);
            AxisDegrees = axisDegrees;
        }

        public WeaponHoldStyle Style { get; }

        /// <summary>손잡이 자리(왼쪽 위 원점 픽셀).</summary>
        public Vector2 Grip { get; }

        /// <summary>손잡이에서 끝을 보는 방향(화면 반시계, 0 = 오른쪽).</summary>
        public int AxisDegrees { get; }
    }
}
