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
        // 디렉터 요청 2026-12-15(재): 후처리 비네트와 겹쳐 모서리가 거의 검게 눌려서 세기 0.5 → 0.3, 어두워지기 시작하는 위치 0.85 → 1.0, 끝 1.35 → 1.7.
        private const float Strength = 0.3f;
        private const float Start = 1.0f;
        private const float End = 1.7f;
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
                // HideAndDontSave 오브젝트는 스크립트 재컴파일·플레이 재시작에도 남지만 정적 _instance 는 null 로 돌아간다.
                // 그대로 새로 만들면 지난 판의 것이 쌓여 비네팅이 겹겹이 어두워진다(2026-12-15 에디터에서 58개 확인). 남은 것을 먼저 치운다.
                foreach (VignetteOverlay stale in Resources.FindObjectsOfTypeAll<VignetteOverlay>())
                {
                    Destroy(stale.gameObject);
                }

                _instance = new GameObject("VignetteOverlay") { hideFlags = HideFlags.HideAndDontSave }
                    .AddComponent<VignetteOverlay>();
            }

            _instance._lastRequest = Time.unscaledTime;
        }

        private void OnGUI()
        {
            // 지난 판의 요청 시각이 지금 시간보다 크면(플레이를 다시 켜서 시간이 0 부터 시작) 차이가 음수라 계속 그려졌다. 음수도 오래된 것으로 본다.
            float age = Time.unscaledTime - _lastRequest;
            if (age > StaleSeconds || age < 0f || this != _instance)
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
                    float t = Mathf.Clamp01((Mathf.Sqrt((dx * dx) + (dy * dy)) - Start) / (End - Start));
                    texture.SetPixel(x, y, new Color(0.04f, 0.06f, 0.12f, t * t * (3f - (2f * t)) * Strength));
                }
            }

            texture.Apply(false, true);
            return texture;
        }
    }
}
