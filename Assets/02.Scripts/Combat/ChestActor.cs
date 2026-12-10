using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 시험용 보물상자의 화면: 군계 시트(64px 칸 × 18열 한 줄, production/art-candidates/chest/gen/chest_gen.lua)를 재생한다.
    /// 열 0~3 대기, 4~15 열림, 16~17 열린 뒤 대기. 무엇이 나오는지는 <c>CUBE.Loot.ChestOpener</c> 가 이미 확정했고,
    /// 이 클래스는 <see cref="BeginOpen"/> 으로 받은 결과를 보여 주기만 한다.
    /// </summary>
    public sealed class ChestActor : MonoBehaviour
    {
        // PROVISIONAL(확정 아님): 재생 속도와 아이콘 연출 시간·높이는 시험값이다.
        private const int FrameSize = 64;
        private const int FrameCount = 18;
        private const float PixelsPerUnit = 28f;
        private const float PivotPixelsAboveBottom = 10f;
        private const float DepthLift = 0.8f;
        private const int IdleFirst = 0;
        private const int IdleCount = 4;
        private const int OpenFirst = 4;
        private const int OpenLast = 15;
        private const int HeldFirst = 16;
        private const int HeldCount = 2;
        private const float IdleFps = 3f;
        private const float OpenFps = 10f;
        private const float HeldFps = 2f;
        private const float IconAppearTime = 0.7f;
        private const float IconRiseTime = 0.9f;
        private const float IconStartHeight = 0.7f;
        private const float IconEndHeight = 1.9f;
        private const float IconScale = 0.8f;
        private const float IconTotalTime = 4f;
        private const float IconFadeTime = 0.5f;

        private Sprite[] _frames;
        private SpriteRenderer _body;
        private SpriteRenderer _icon;
        private Sprite _iconSprite;
        private Vector3 _ground;
        private float _clock;
        private float _openTime = -1f;

        /// <summary>상자가 서 있는 땅 위 위치.</summary>
        public Vector3 GroundPosition => _ground;

        /// <summary>한 번이라도 열렸는가(열리는 중 포함).</summary>
        public bool IsOpen => _openTime >= 0f;

        /// <summary>아이콘과 이름을 보여 주는 동안 남은 시간. 0 이면 연출이 끝났다.</summary>
        public float RevealRemaining => _iconSprite != null && _openTime >= IconAppearTime ? Mathf.Max(0f, IconTotalTime - _openTime) : 0f;

        /// <summary>아이콘이 떠 있는 월드 위치(이름 표시 기준).</summary>
        public Vector3 IconWorldPosition => _ground + Vector3.up * CurrentIconHeight();

        public void Configure(Texture2D sheet)
        {
            sheet.filterMode = FilterMode.Point;
            _frames = new Sprite[FrameCount];
            for (int i = 0; i < FrameCount; i++)
            {
                _frames[i] = Sprite.Create(
                    sheet,
                    new Rect(i * FrameSize, 0f, FrameSize, FrameSize),
                    new Vector2(0.5f, PivotPixelsAboveBottom / FrameSize),
                    PixelsPerUnit);
            }

            _body = new GameObject("Body").AddComponent<SpriteRenderer>();
            _body.transform.SetParent(transform, false);
            _icon = new GameObject("RevealIcon").AddComponent<SpriteRenderer>();
            _icon.transform.SetParent(transform, false);
            _icon.enabled = false;
        }

        private void OnDestroy()
        {
            // 상자는 가까워질 때마다 만들고 멀어지면 지우므로 만든 스프라이트를 함께 지운다.
            if (_frames != null)
            {
                foreach (Sprite frame in _frames)
                {
                    Destroy(frame);
                }
            }

            if (_iconSprite != null)
            {
                Destroy(_iconSprite);
            }
        }

        /// <summary>땅 위 <paramref name="ground"/> 에 놓는다. 이미 열린 상자면 열린 모습으로 놓는다.</summary>
        public void Place(Vector3 ground, bool alreadyOpened)
        {
            _ground = ground;
            transform.position = ground;
            _clock = 0f;
            _openTime = alreadyOpened ? IconTotalTime + 10f : -1f;
            _iconSprite = null;
        }

        /// <summary>열림 연출을 시작한다. <paramref name="icon"/> 이 있으면 빛기둥 위로 떠올라 보인다(없으면 빈 상자).</summary>
        public void BeginOpen(Texture2D icon)
        {
            _openTime = 0f;
            if (icon != null)
            {
                icon.filterMode = FilterMode.Point;
                _iconSprite = Sprite.Create(icon, new Rect(0f, 0f, icon.width, icon.height), new Vector2(0.5f, 0.5f), PixelsPerUnit);
            }
        }

        public void Render(float deltaTime, Camera camera)
        {
            if (_frames == null || camera == null)
            {
                return;
            }

            _clock += deltaTime;
            if (_openTime >= 0f)
            {
                _openTime += deltaTime;
            }

            Quaternion view = camera.transform.rotation;
            Vector3 viewOffset = view * (Vector3.back * DepthLift);
            _body.sprite = _frames[CurrentFrame()];
            _body.sortingOrder = GroundSorting.Order(_ground, camera);
            _body.transform.SetPositionAndRotation(_ground + viewOffset, view);

            float remaining = RevealRemaining;
            _icon.enabled = remaining > 0f;
            if (_icon.enabled)
            {
                _icon.sprite = _iconSprite;
                _icon.sortingOrder = _body.sortingOrder + 3;
                _icon.transform.SetPositionAndRotation(_ground + Vector3.up * CurrentIconHeight() + viewOffset, view);
                _icon.transform.localScale = Vector3.one * IconScale;
                float alpha = Mathf.Clamp01(remaining / IconFadeTime);
                _icon.color = new Color(1f, 1f, 1f, alpha);
            }
        }

        private int CurrentFrame()
        {
            if (_openTime < 0f)
            {
                return IdleFirst + Mathf.FloorToInt(_clock * IdleFps) % IdleCount;
            }

            int opening = OpenFirst + Mathf.FloorToInt(_openTime * OpenFps);
            if (opening <= OpenLast)
            {
                return opening;
            }

            float heldTime = _openTime - (OpenLast - OpenFirst + 1) / OpenFps;
            return HeldFirst + Mathf.FloorToInt(heldTime * HeldFps) % HeldCount;
        }

        private float CurrentIconHeight()
        {
            float t = Mathf.Clamp01((_openTime - IconAppearTime) / IconRiseTime);
            float eased = 1f - (1f - t) * (1f - t);
            return Mathf.Lerp(IconStartHeight, IconEndHeight, eased);
        }
    }
}
