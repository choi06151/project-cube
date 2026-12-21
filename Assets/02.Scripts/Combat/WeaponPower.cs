using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>이번 프레임에 부유력이 얼마나 드러나는가. <see cref="FloatingWeaponView"/> 가 그린다.</summary>
    public struct WeaponPower
    {
        /// <summary>손에서 검으로 이어지는 힘줄기 세기(0~1).</summary>
        public float Thread;

        /// <summary>치기 직전의 긴장(0~1): 검이 떠오르며 떨고 고리가 커지며 돈다.</summary>
        public float Tension;

        /// <summary>발밑의 돌·먼지가 떠오르는 세기(0~1).</summary>
        public float Rubble;

        /// <summary>휘두른 뒤 검이 겨눈 쪽으로 출렁이는 거리(도트, 음수는 뒤).</summary>
        public float Wobble;

        /// <summary>치는 순간의 번쩍임(1 → 0): 줄이 팽팽해지고 불티가 튄다.</summary>
        public float Snap;

        /// <summary>겨눈 방향(화면 기준, 길이 1).</summary>
        public Vector2 Aim;

        /// <summary>대기 중 기운의 어두운 군계색.</summary>
        public Color32 Dark;

        /// <summary>힘줄기의 군계색.</summary>
        public Color32 Mid;

        /// <summary>힘줄기의 밝은 군계색.</summary>
        public Color32 Light;
    }
}
