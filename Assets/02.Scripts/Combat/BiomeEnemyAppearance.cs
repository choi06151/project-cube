using CUBE.Combat;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 군계 적의 2D 도트 외형. 시트는 한 줄(동쪽을 본 옆모습), 서쪽은 좌우 뒤집어 보여 준다
    /// (production/art-candidates/enemies/gen/*.lua). 열: 0 대기, 1 이동, 2 예고, 3 고유 행동, 4 회수, 5 처치.
    /// 들소만 9열이라 대기·이동·예고를 둘씩 번갈아 쓰고, 열 6·7·8 이 고유 행동·회수·처치다.
    /// </summary>
    public sealed class BiomeEnemyAppearance : EnemyAppearance
    {
        // PROVISIONAL(확정 아님): 도트 크기·교대 속도·피격 점멸 색은 시험값이다.
        private const int FrameSize = 56;
        private const float PixelsPerUnit = 28f;
        private const float PivotPixelsAboveBottom = 6f;
        private const float DepthLift = 0.8f;
        private const float ArrowStart = 0.65f;
        private const float DiagonalScale = 0.70710677f;

        // 맞은 순간 이만큼은 하얗게, 나머지 피격 표시 시간은 붉게 보인다.
        private const float WhiteSeconds = 0.06f;

        private static readonly Color FrozenTint = new(0.55f, 0.82f, 1f, 1f);
        private static readonly Color BurningTint = new(1f, 0.62f, 0.35f, 1f);
        private static readonly Color PoisonedTint = new(0.62f, 1f, 0.5f, 1f);

        private static Material _flashMaterial;

        private Texture2D _sheet;
        private Texture2D _shadowTexture;
        private Texture2D _arrowHeadTexture;
        private Texture2D _arrowShaftTexture;
        private Sprite[] _sprites;
        private Material _bodyMaterial;
        private SpriteRenderer _body;
        private SpriteRenderer _shadow;
        private SpriteRenderer _arrowHead;
        private SpriteRenderer _arrowShaft;
        private readonly PixelDisintegration _death = new();
        private int _lastAliveColumn;
        private Camera _camera;
        private bool _faceRight = true;
        private float _clock;
        private Vector3 _lastGround;
        private bool _moved;

        public void Configure(Texture2D sheet, Texture2D shadowTexture, Texture2D arrowHead, Texture2D arrowShaft)
        {
            _sheet = sheet;
            _shadowTexture = shadowTexture;
            _arrowHeadTexture = arrowHead;
            _arrowShaftTexture = arrowShaft;
        }

        public override void ResetPose()
        {
            if (_sprites == null)
            {
                Build();
            }

            _clock = 0f;
            _death.Clear();
        }

        public override void Render(EnemyBrain brain, float deltaTime)
        {
            _clock += deltaTime;
            Vector3 ground = transform.position;
            if (deltaTime > 0f)
            {
                _moved = (ground - _lastGround).sqrMagnitude > 0.00001f;
            }

            _lastGround = ground;

            float screenRight = (brain.Facing.X - brain.Facing.Z) * DiagonalScale;
            if (Mathf.Abs(screenRight) > 0.05f)
            {
                _faceRight = screenRight > 0f;
            }

            bool dead = brain.Phase == EnemyPhase.Dead;
            int column = ColumnFor(brain);
            _body.enabled = !dead;
            _body.sprite = _sprites[column];
            _body.flipX = !_faceRight;
            bool white = !dead && brain.HitFlashRemaining > brain.Stats.HitFlashSeconds - WhiteSeconds;
            // 언 적은 얼음빛, 타는 적은 주황빛, 중독된 적은 초록빛으로 물든다(맞은 순간의 붉은빛이 먼저고, 얼음 → 불 → 독 순).
            _body.color = brain.HitFlashRemaining > 0f && !white ? new Color(1f, 0.55f, 0.55f, 1f)
                : brain.Status.IsFrozen ? FrozenTint : brain.Status.IsBurning ? BurningTint
                : brain.Status.IsPoisoned ? PoisonedTint : Color.white;
            ShowWhite(white);
            _body.sortingOrder = GroundSorting.Order(ground, _camera);
            Quaternion view = _camera.transform.rotation;
            Vector3 viewOffset = view * (Vector3.back * DepthLift);
            float squashY = brain.Reaction.ScaleY;
            float squashWide = brain.Reaction.ScaleXZ;
            _body.transform.SetPositionAndRotation(
                ground + Vector3.up * brain.Height + viewOffset + view * (Vector3.up * (PivotPixelsAboveBottom / PixelsPerUnit * (squashY - 1f))),
                view);
            _body.transform.localScale = new Vector3(squashWide, squashY, 1f);

            bool visible = true;
            if (dead)
            {
                if (!_death.Active)
                {
                    Color[] pixels = PixelDisintegration.ReadSprite(_sprites[_lastAliveColumn], out int width, out int rows);
                    // 뒤집어 보이던 도트는 조각 원본도 뒤집어 쓴다.
                    if (!_faceRight)
                    {
                        MirrorRows(pixels, width, rows);
                    }

                    _death.Begin(
                        transform, pixels, width, rows, 2, PixelsPerUnit, new Vector2(FrameSize * 0.5f, PivotPixelsAboveBottom),
                        ground + Vector3.up * brain.Height + viewOffset, view, viewOffset, ground.y, GetInstanceID());
                }

                _death.Render(brain.PhaseTime, _camera);
                visible = !_death.IsFinished(brain.PhaseTime);
            }
            else
            {
                _lastAliveColumn = column;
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

        private void ShowWhite(bool white)
        {
            if (_flashMaterial == null)
            {
                _flashMaterial = HitFlashMaterial.Create();
            }

            _body.sharedMaterial = white && _flashMaterial != null ? _flashMaterial : _bodyMaterial;
        }

        private static void MirrorRows(Color[] pixels, int width, int rows)
        {
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < width / 2; x++)
                {
                    int a = y * width + x;
                    int b = y * width + (width - 1 - x);
                    (pixels[a], pixels[b]) = (pixels[b], pixels[a]);
                }
            }
        }

        private int ColumnFor(EnemyBrain brain)
        {
            int columns = _sprites.Length;
            bool nine = columns >= 9;
            int attack = nine ? 6 : 3;
            int recover = nine ? 7 : 4;
            int dead = columns - 1;
            switch (brain.Phase)
            {
                case EnemyPhase.Telegraph:
                    if (nine)
                    {
                        return brain.PhaseTime < brain.Stats.TelegraphSeconds * 0.5f ? 4 : 5;
                    }

                    return 2;
                case EnemyPhase.Attack:
                    return attack;
                case EnemyPhase.Recover:
                    return recover;
                case EnemyPhase.Dead:
                    return dead;
                default:
                    if (_moved)
                    {
                        if (nine)
                        {
                            return Mathf.Repeat(_clock, 0.4f) < 0.2f ? 2 : 3;
                        }

                        return Mathf.Repeat(_clock, 0.3f) < 0.15f ? 1 : 0;
                    }

                    return nine && Mathf.Repeat(_clock, 1.2f) > 0.6f ? 1 : 0;
            }
        }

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
            _arrowShaft.transform.localScale = new Vector3(1f, shaftLength / (_arrowShaftTexture.height / PixelsPerUnit), 1f);
            _arrowHead.transform.SetPositionAndRotation(ground + lift + direction * brain.AttackReach, flat);

            float progress = brain.PhaseTime / Mathf.Max(0.01f, brain.Stats.TelegraphSeconds);
            var color = new Color(1f, 1f, 1f, Mathf.Lerp(0.55f, 1f, progress));
            _arrowHead.color = color;
            _arrowShaft.color = color;
        }

        private void Build()
        {
            _camera = Camera.main;
            _sheet.filterMode = FilterMode.Point;
            int columns = _sheet.width / FrameSize;
            _sprites = new Sprite[columns];
            var pivot = new Vector2(0.5f, PivotPixelsAboveBottom / FrameSize);
            for (int i = 0; i < columns; i++)
            {
                _sprites[i] = Sprite.Create(_sheet, new Rect(i * FrameSize, 0f, FrameSize, FrameSize), pivot, PixelsPerUnit, 0, SpriteMeshType.FullRect);
            }

            _body = Child("Body", null, 0);
            _bodyMaterial = _body.sharedMaterial;
            _shadow = Child("Shadow", Whole(_shadowTexture, new Vector2(0.5f, 0.5f)), GroundSorting.GroundLayer);
            _shadow.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            _arrowShaft = Child("ArrowShaft", Whole(_arrowShaftTexture, new Vector2(0.5f, 0f)), GroundSorting.GroundLayer + 1);
            _arrowHead = Child("ArrowHead", Whole(_arrowHeadTexture, new Vector2(0.5f, 1f)), GroundSorting.GroundLayer + 2);
        }

        private SpriteRenderer Child(string childName, Sprite sprite, int order)
        {
            var child = new GameObject(childName);
            child.transform.SetParent(transform, false);
            var renderer = child.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            return renderer;
        }

        private static Sprite Whole(Texture2D texture, Vector2 pivot)
        {
            return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), pivot, PixelsPerUnit, 0, SpriteMeshType.FullRect);
        }
    }
}
