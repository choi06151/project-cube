using UnityEngine;

namespace CUBE.Shared
{
    /// <summary>
    /// 여러 화면이 같이 쓰는 URP 재질 프로퍼티의 ID. 이름 문자열로 부르면 호출마다 해시를 다시 구하므로 한 번만 구해 둔다.
    /// 한 셰이더에서만 쓰는 프로퍼티는 그 셰이더를 다루는 클래스에 둔다.
    /// </summary>
    public static class ShaderIds
    {
        /// <summary>_BaseColor</summary>
        public static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        /// <summary>_BaseMap</summary>
        public static readonly int BaseMap = Shader.PropertyToID("_BaseMap");

        /// <summary>_EmissionColor</summary>
        public static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

        /// <summary>_Smoothness</summary>
        public static readonly int Smoothness = Shader.PropertyToID("_Smoothness");

        /// <summary>_Metallic</summary>
        public static readonly int Metallic = Shader.PropertyToID("_Metallic");

        /// <summary>_Surface (0 = 불투명, 1 = 반투명)</summary>
        public static readonly int Surface = Shader.PropertyToID("_Surface");

        /// <summary>_SrcBlend</summary>
        public static readonly int SrcBlend = Shader.PropertyToID("_SrcBlend");

        /// <summary>_DstBlend</summary>
        public static readonly int DstBlend = Shader.PropertyToID("_DstBlend");

        /// <summary>_ZWrite</summary>
        public static readonly int ZWrite = Shader.PropertyToID("_ZWrite");

        /// <summary>_Cull</summary>
        public static readonly int Cull = Shader.PropertyToID("_Cull");
    }
}
