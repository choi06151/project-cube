using CUBE.Combat;
using CUBE.Player;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 2D 도트 일반 적(4방향). 그림은 가까운 화면 방향만 보여 주므로, 예고 중에는 바닥 화살표가 실제 공격 방향과 거리를 알려 준다.
    /// 시트: 행 = <see cref="PlayerFacing"/>, 열 = 자세(production/art-candidates/&lt;적&gt;/gen/*_gen.lua, 적마다 같은 열 구성).
    /// </summary>
    public sealed class SpriteSheetAppearance : EnemyAppearance
    {
        // PROVISIONAL(확정 아님): 도트 크기·시간·화살표 모양은 시험값이다.
        private const int FrameSize = 56;
        private const int Columns = 12;
        private const int Rows = 4;
        private const float PixelsPerUnit = 28f;
        private const float CenterPivotPixels = 14f;
        private const float DepthLift = 0.8f;
        private const float FeetBelowPivot = 6f / 28f; // 시트 피벗(아래 14px)에서 발 밑 줄(아래 8px)까지, 스쿼시 기준점.
        private const float ArrowStart = 0.65f;

        private const int Idle = 0;
        private const int IdleLow = 1;
        private const int Hop = 2;
        private const int Crouch = 3;
        private const int WindUp = 4;
        private const int WindUpBlink = 5;
        private const int Leap = 6;
        private const int Splat = 7;
        private const int SplatWobble = 8;
        private const int Rise = 9;
        private const int Dying = 10;
        private const int Scattered = 11;

        [SerializeField] private Texture2D _sheet;
        [SerializeField] private Texture2D _flashSheet;
        [SerializeField] private Texture2D _shadowTexture;
        [SerializeField] private Texture2D _arrowHeadTexture;
        [SerializeField] private Texture2D _arrowShaftTexture;

        [Tooltip("뛰지 않고 걷는 적: 움직이는 동안 걸음 자세를 번갈아 보여 준다.")]
        [SerializeField] private bool _walks;

        private Sprite[] _sprites;
        private Sprite[] _flashSprites;
        private SpriteRenderer _body;
        private SpriteRenderer _shadow;
        private SpriteRenderer _arrowHead;
        private SpriteRenderer _arrowShaft;
        private readonly PixelDisintegration _death = new();
        private int _lastAliveIndex;
        private Camera _camera;
        private PlayerFacing _facing = PlayerFacing.South;
        private float _clock;
        private Vector3 _lastGround;
        private bool _moved;

        /// <summary>런타임 장면에서 도트 시트를 연결한다.</summary>
        public void Configure(Texture2D sheet, Texture2D flashSheet, Texture2D shadowTexture, Texture2D arrowHead, Texture2D arrowShaft, bool walks)
        {
            _sheet = sheet;
            _flashSheet = flashSheet;
            _shadowTexture = shadowTexture;
            _arrowHeadTexture = arrowHead;
            _arrowShaftTexture = arrowShaft;
            _walks = walks;
        }

        public override void ResetPose()
        {
            if (_sprites == null)
            {
                Build();
            }

            _facing = PlayerFacing.South;
            _clock = 0f;
            _death.Clear();
        }

        // 공통 소멸 효과(PixelDisintegration): 마지막으로 보이던 도트를 2칸 조각으로 쪼갠다.
        private void BeginDeath(Vector3 ground, Quaternion view, Vector3 viewOffset, float height)
        {
            Color[] pixels = PixelDisintegration.ReadSprite(_sprites[_lastAliveIndex], out int width, out int rows);
            _death.Begin(
                transform, pixels, width, rows, 2, PixelsPerUnit, new Vector2(FrameSize * 0.5f, CenterPivotPixels),
                ground + Vector3.up * height + viewOffset, view, viewOffset, ground.y, GetInstanceID());
        }

        public override void Render(EnemyBrain brain, float deltaTime)
        {
            _clock += deltaTime;
            _facing = ScreenFacing.Choose(brain.Facing, _facing);

            Vector3 ground = transform.position;
            if (deltaTime > 0f)
            {
                _moved = (ground - _lastGround).sqrMagnitude > 0.00001f;
            }

            _lastGround = ground;
            bool dead = brain.Phase == EnemyPhase.Dead;
            int column = ColumnFor(brain);
            int index = (int)_facing * Columns + column;
            _body.enabled = !dead;
            _body.sprite = brain.HitFlashRemaining > 0f ? _flashSprites[index] : _sprites[index];
            _body.sortingOrder = GroundSorting.Order(ground, _camera);
            Quaternion view = _camera.transform.rotation;
            Vector3 viewOffset = view * (Vector3.back * DepthLift);
            // 스쿼시: 발 밑은 그대로 두고 몸만 납작·길쭉해지도록, 줄어든 만큼 중심을 낮춘다.
            float squashY = brain.Reaction.ScaleY;
            float squashWide = brain.Reaction.ScaleXZ;
            _body.transform.SetPositionAndRotation(
                ground + Vector3.up * (brain.Height + brain.Reaction.Lift) + viewOffset + view * (Vector3.up * (FeetBelowPivot * (squashY - 1f))),
                view);
            _body.transform.localScale = new Vector3(squashWide, squashY, 1f);

            bool visible = true;
            if (dead)
            {
                if (!_death.Active)
                {
                    BeginDeath(ground, view, viewOffset, brain.Height);
                }

                _death.Render(brain.PhaseTime, _camera);
                visible = !_death.IsFinished(brain.PhaseTime);
            }
            else
            {
                // 죽기 직전에 보이던 자세를 조각의 원본으로 쓴다.
                _lastAliveIndex = index;
                if (_death.Active)
                {
                    _death.Clear();
                }
            }

            _shadow.enabled = visible;
            _shadow.transform.position = ground + Vector3.up * 0.01f;
            _shadow.transform.localScale = Vector3.one * Mathf.Lerp(1.15f, 0.8f, brain.Height) * squashWide;

            RenderArrow(brain, ground);
        }

        private int ColumnFor(EnemyBrain brain)
        {
            float time = brain.PhaseTime;
            switch (brain.Phase)
            {
                case EnemyPhase.Telegraph:
                    if (time < brain.Stats.TelegraphSeconds * 0.2f)
                    {
                        return Crouch;
                    }

                    return Mathf.Repeat(time, 0.18f) < 0.12f ? WindUp : WindUpBlink;

                case EnemyPhase.Attack:
                    return Leap;

                case EnemyPhase.Recover:
                    float progress = time / Mathf.Max(0.01f, brain.Stats.RecoverSeconds);
                    if (progress < 0.6f)
                    {
                        return Mathf.Repeat(time, 0.26f) < 0.15f ? Splat : SplatWobble;
                    }

                    return progress < 0.85f ? Rise : IdleLow;

                case EnemyPhase.Dead:
                    return time < 0.15f ? Dying : Scattered;

                default:
                    if (brain.Height > 0.04f || (_walks && _moved && Mathf.Repeat(_clock, 0.3f) < 0.15f))
                    {
                        return Hop;
                    }

                    return Mathf.Repeat(_clock, 0.7f) < 0.35f ? Idle : IdleLow;
            }
        }

        // 예고 동안에만, 고정된 공격 방향으로 착지점까지 그린다.
        private void RenderArrow(EnemyBrain brain, Vector3 ground)
        {
            bool show = brain.Phase == EnemyPhase.Telegraph;
            _arrowHead.enabled = show;
            _arrowShaft.enabled = show;
            if (!show)
            {
                return;
            }

            var direction = new Vector3(brain.AttackDirection.X, 0f, brain.AttackDirection.Z);
            Quaternion flat = Quaternion.LookRotation(Vector3.down, direction);
            float headLength = _arrowHeadTexture.height / PixelsPerUnit;
            float shaftLength = Mathf.Max(0f, brain.AttackReach - headLength - ArrowStart);
            Vector3 lift = Vector3.up * 0.02f;

            _arrowShaft.transform.SetPositionAndRotation(ground + lift + direction * ArrowStart, flat);
            _arrowShaft.transform.localScale =
                new Vector3(1f, shaftLength / (_arrowShaftTexture.height / PixelsPerUnit), 1f);
            _arrowHead.transform.SetPositionAndRotation(ground + lift + direction * brain.AttackReach, flat);

            float progress = brain.PhaseTime / Mathf.Max(0.01f, brain.Stats.TelegraphSeconds);
            var color = new Color(1f, 1f, 1f, Mathf.Lerp(0.55f, 1f, progress));
            _arrowHead.color = color;
            _arrowShaft.color = color;
        }

        private void Build()
        {
            _camera = Camera.main;
            _sprites = Slice(_sheet);
            _flashSprites = Slice(_flashSheet);
            _body = Child("Body", null, 0);
            _shadow = Child("Shadow", Whole(_shadowTexture, new Vector2(0.5f, 0.5f)), GroundSorting.GroundLayer);
            _shadow.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            _arrowShaft = Child(
                "ArrowShaft", Whole(_arrowShaftTexture, new Vector2(0.5f, 0f)), GroundSorting.GroundLayer + 1);
            _arrowHead = Child(
                "ArrowHead", Whole(_arrowHeadTexture, new Vector2(0.5f, 1f)), GroundSorting.GroundLayer + 2);
        }

        private SpriteRenderer Child(string name, Sprite sprite, int order)
        {
            var child = new GameObject(name);
            child.transform.SetParent(transform, false);
            var renderer = child.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            return renderer;
        }

        private static Sprite[] Slice(Texture2D sheet)
        {
            var sprites = new Sprite[Rows * Columns];
            var pivot = new Vector2(0.5f, CenterPivotPixels / FrameSize);
            for (int row = 0; row < Rows; row++)
            {
                for (int column = 0; column < Columns; column++)
                {
                    var rect = new Rect(column * FrameSize, (Rows - 1 - row) * FrameSize, FrameSize, FrameSize);
                    sprites[row * Columns + column] =
                        Sprite.Create(sheet, rect, pivot, PixelsPerUnit, 0, SpriteMeshType.FullRect);
                }
            }

            return sprites;
        }

        private static Sprite Whole(Texture2D texture, Vector2 pivot)
        {
            var rect = new Rect(0f, 0f, texture.width, texture.height);
            return Sprite.Create(texture, rect, pivot, PixelsPerUnit, 0, SpriteMeshType.FullRect);
        }
    }
}
