using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 시안 v3 가 한 군계의 지형 열에 입히는 재질 묶음(텍스처 여섯 장과 명암 틴트).
    /// 군계마다 하나씩 두어, 슬롯 경계를 넘어 보이는 이웃 군계도 같은 룩으로 이어서 그린다.
    /// PROVISIONAL(확정 아님): 비교 후보.
    /// </summary>
    public sealed class BiomeLookSet
    {
        public Texture2D Grass { get; set; }

        public Texture2D GrassSide { get; set; }

        public Texture2D Dirt { get; set; }

        public Texture2D Stone { get; set; }

        public Texture2D Bark { get; set; }

        public Texture2D Leaf { get; set; }

        public Color? HighlightTint { get; set; }

        public Color? ShadowTint { get; set; }
    }
}
