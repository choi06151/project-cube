using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>적·무기 표시에 쓰는 그림 묶음.</summary>
    internal sealed class CombatSpriteSet
    {
        public Texture2D Shadow { get; set; }

        public Texture2D ArrowHead { get; set; }

        public Texture2D ArrowShaft { get; set; }

        public Texture2D Seed { get; set; }

        public Sprite Branch { get; set; }

        public Texture2D BranchSwing { get; set; }

        public Texture2D SwingArc { get; set; }
    }
}
