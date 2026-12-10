using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 상세 화면 가장자리를 어둡게 하는 비네팅. 다른 모든 IMGUI(체력 하트·안내·버튼)보다 항상 아래에 깔리도록
    /// 별도 컴포넌트로 가장 큰 <see cref="GUI.depth"/>(맨 뒤)에서 그린다. 디렉터 요청 2026-12-10: UI 는 비네팅과 상관없이 항상 최상단.
    /// </summary>
    public sealed class VignetteOverlay : MonoBehaviour
    {
        // PROVISIONAL(확정 아님): 비네팅 세기와 시작 위치(디렉터 요청 2026-12-09, 레퍼런스의 어두운 둘레).
        private const float Strength = 0.5f;
        private const float Start = 0.55f;
        private const int BackDepth = 10000; // IMGUI 는 깊이가 클수록 먼저(아래에) 그린다.
        private const float StaleSeconds = 0.25f;

        private static VignetteOverlay _instance;

        private Texture2D _texture;
        private float _lastRequest = float.NegativeInfinity;

        /// <summary>이번 프레임에 비네팅을 그리도록 요청한다. OnGUI 안에서 매 프레임 부른다.</summary>
        public static void Request()
        {
            if (_instance == null)
            {
                _instance = new GameObject("VignetteOverlay") { hideFlags = HideFlags.HideAndDontSave }
                    .AddComponent<VignetteOverlay>();
            }

            _instance._lastRequest = Time.unscaledTime;
        }

        private void OnGUI()
        {
            if (Time.unscaledTime - _lastRequest > StaleSeconds)
            {
                return;
            }

            GUI.depth = BackDepth;
            if (_texture == null)
            {
                _texture = Build();
            }

            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), _texture, ScaleMode.StretchToFill, true);
        }

        private void OnDestroy()
        {
            if (_texture != null)
            {
                Destroy(_texture);
            }

            if (_instance == this)
            {
                _instance = null;
            }
        }

        private static Texture2D Build()
        {
            const int width = 64;
            const int height = 36;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                hideFlags = HideFlags.HideAndDontSave,
            };
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float dx = ((x + 0.5f) / width * 2f) - 1f;
                    float dy = ((y + 0.5f) / height * 2f) - 1f;
                    float t = Mathf.Clamp01((Mathf.Sqrt((dx * dx) + (dy * dy)) - Start) / (1.35f - Start));
                    texture.SetPixel(x, y, new Color(0.04f, 0.06f, 0.12f, t * t * (3f - (2f * t)) * Strength));
                }
            }

            texture.Apply(false, true);
            return texture;
        }
    }
}
