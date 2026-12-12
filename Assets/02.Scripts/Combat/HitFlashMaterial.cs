using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>맞은 순간 스프라이트를 한 색으로 물들이는 재질. 색의 알파가 물드는 정도다.</summary>
    internal static class HitFlashMaterial
    {
        // PROVISIONAL(확정 아님): 화면 보정과 번짐이 더해져 이 정도여야 도트 형태가 비쳐 보인다.
        public static readonly Color White = new(1f, 1f, 1f, 0.3f);

        private static readonly int ColorId = Shader.PropertyToID("_FlashColor");

        /// <summary>새 재질을 만든다. 셰이더가 없으면 null 이다.</summary>
        public static Material Create()
        {
            Shader shader = Resources.Load<Shader>("Graytail/HitFlashSprite");
            if (shader == null)
            {
                return null;
            }

            var material = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
            material.SetColor(ColorId, White);
            return material;
        }

        /// <summary>물들일 색을 바꾼다.</summary>
        public static void SetColor(Material material, Color color) => material.SetColor(ColorId, color);
    }
}
