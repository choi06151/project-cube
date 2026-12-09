using System;
using CUBE.Player;
using CUBE.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 확대 화면의 탐험: 클릭한 면의 상세 지면(블록 1개 = 1 단위)을 도트 캐릭터가 걷는다.
    /// 면 전체가 이어져 있어 걸어서 이웃 슬롯으로 넘어간다. 모서리를 넘는 이동은 아직 없다.
    /// </summary>
    public sealed class SlotExplorer : IDisposable
    {
        // PROVISIONAL(확정 아님): 시험용 수치. 캐릭터 약 PropScale(2)블록, 화면 반높이 기본은 캐릭터의 10배(디렉터 요청 2026-12-09: 더 가까이).
        // 디렉터 결정(2026-12-09, 임시): 걷기를 2배로 올려 슬롯 한 변을 약 15초에 건넌다(이전 30초).
        // 캐릭터 크기(블록). 나무·장식과 같은 배율이다.
        private const float HeroScale = DetailWorld.PropScale;
        private const float SlotCrossSeconds = 15f;

        private const float DefaultViewHalfHeight = 10f * DetailWorld.PropScale;
        private const float MinViewHalfHeight = 6f * DetailWorld.PropScale;
        private const float MaxViewHalfHeight = 60f;

        // PROVISIONAL(확정 아님): 56px 시트의 캐릭터(약 48px)가 약 1블록 높이가 되도록 한다. 발 피벗은 시트 아래에서 6px.
        private const float SheetPixelsPerBlock = 48f;
        private const float SheetFeetPivotPixels = 6f;
        private const float IdleFrameSeconds = 0.15f;
        private const float WalkFrameSeconds = 0.1f;
        private const int IdleFrames = 4;
        private const int WalkFrames = 8;

        /// <summary>진입 연출이 시작되는 화면 반높이(블록).</summary>
        public const float ArrivalViewHalfHeight = 22f * DetailWorld.PropScale;

        private readonly TerrainField _terrain;
        private readonly CubePlacement _placement;
        private readonly DetailSurface _surface;
        private readonly DetailWorld _world;
        private readonly FaceWalker _walker;
        private readonly FaceFrame _faceFrame;
        private readonly Transform _player;
        private readonly SpriteRenderer _sprite;
        private readonly Material _silhouetteMaterial;
        private readonly SpriteRenderer _silhouette;

        private float _u;
        private float _v;
        private int _feet;
        private float _shownFeet;
        private float _walkClock;
        private readonly Sprite[] _sheetSprites;
        private PlayerFacing _facing = PlayerFacing.South;

        /// <param name="slotPosition">클릭한 슬롯의 현재 격자 위치. 그 면의 가운데에서 시작한다.</param>
        /// <param name="faceNormal">클릭한 바깥면의 법선.</param>
        public SlotExplorer(Transform parent, TerrainField terrain, CubePlacement placement, Int3 slotPosition, Int3 faceNormal, Texture2D playerSheet = null)
        {
            _terrain = terrain;
            _placement = placement;
            _surface = new DetailSurface(terrain, placement, faceNormal);
            _faceFrame = FaceFrame.ForNormal(faceNormal, _surface.Width);
            _world = new DetailWorld(parent, _surface, new DetailScatter(terrain.Seed));

            // 상세 지면은 항상 위(+Y)가 위인 공간에 만든다.
            _walker = new FaceWalker(FaceFrame.ForNormal(new Int3(0, 1, 0), _surface.Width), _world.IsSolid, _surface.MaxHeight);

            _player = new GameObject("Explorer").transform;
            _player.localScale = Vector3.one * HeroScale;
            _player.SetParent(parent, false);

            GameObject shadowCaster = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            shadowCaster.name = "ShadowCaster";
            UnityEngine.Object.Destroy(shadowCaster.GetComponent<Collider>());
            shadowCaster.transform.SetParent(_player, false);
            shadowCaster.transform.localPosition = new Vector3(0f, 0.5f, 0f);
            shadowCaster.transform.localScale = new Vector3(0.6f, 0.5f, 0.6f);
            shadowCaster.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.ShadowsOnly;

            _sheetSprites = CutSheet(playerSheet);
            Sprite sprite = _sheetSprites != null
                ? _sheetSprites[0]
                : CUBE.Shared.PlaceholderHeroSprite.Create();
            _sprite = AddSprite("Sprite", sprite);

            // 지형·나무에 가려도 위치를 알 수 있게 흐린 모습을 항상 위에 겹쳐 그린다.
            _silhouetteMaterial = new Material(Shader.Find("UI/Default"));
            _silhouetteMaterial.SetInt("unity_GUIZTestMode", (int)CompareFunction.Always);
            _silhouette = AddSprite("Silhouette", sprite);
            _silhouette.sharedMaterial = _silhouetteMaterial;
            _silhouette.color = new Color(1f, 1f, 1f, 0.3f);
            _silhouette.sortingOrder = 1;

            Spawn(slotPosition);
            Visible = false;
        }

        /// <summary>상세 지면과 캐릭터를 보일지.</summary>
        public bool Visible
        {
            set
            {
                _world.Visible = value;
                _player.gameObject.SetActive(value);
            }
        }

        /// <summary>상세 공간에서 카메라가 볼 점.</summary>
        public Vector3 Focus => _world.ToPosition(_u, _shownFeet, _v);

        /// <summary>큐브 화면에서 진입 지점의 위치(큐브 중심 원점, 슬롯 한 변 1).</summary>
        public Vector3 CubeFocus
        {
            get
            {
                float scale = (float)CubePlacement.AxisLength / _surface.Width;
                float half = CubePlacement.AxisLength * 0.5f;
                return (ToVector(_faceFrame.Right) * ((_u * scale) - half))
                    + (ToVector(_faceFrame.Up) * (half - 0.1f))
                    + (ToVector(_faceFrame.Forward) * ((_v * scale) - half));
            }
        }

        /// <summary>큐브 화면에서 클릭한 면을 바닥으로 보는 카메라 방향.</summary>
        public Quaternion CubeCameraRotation =>
            Quaternion.LookRotation(ToVector(_faceFrame.Forward), ToVector(_faceFrame.Up)) * Quaternion.Euler(35.264f, 45f, 0f);

        /// <summary>직교 카메라 크기(블록).</summary>
        public float ViewHalfHeight { get; private set; } = DefaultViewHalfHeight;

        /// <summary>캐릭터가 지금 있는 슬롯 번호.</summary>
        public int StandingSlotId
        {
            get
            {
                Int3 cell = _faceFrame.ToWorldCell(new Int3(Mathf.FloorToInt(_u), _surface.Width - 1, Mathf.FloorToInt(_v)));
                int size = _surface.SlotWidth;
                return _placement.SlotIdAt(new Int3(cell.X / size, cell.Y / size, cell.Z / size));
            }
        }

        /// <summary>지금 슬롯 안에서의 위치(블록).</summary>
        public Vector2Int PositionInSlot => new(Mathf.FloorToInt(_u) % _surface.SlotWidth, Mathf.FloorToInt(_v) % _surface.SlotWidth);

        public int SlotWidth => _surface.SlotWidth;

        public void Tick(float deltaTime, Keyboard keyboard)
        {
            _walkClock = 0f;
            if (keyboard != null)
            {
                ReadInput(deltaTime, keyboard);
            }

            _world.Stream(_u, _v, StreamRadius(ViewHalfHeight), 6);
            _shownFeet = Mathf.Lerp(_shownFeet, _feet, 1f - Mathf.Exp(-18f * deltaTime));
            Place();
        }

        /// <summary>화면 기준 방향으로 걷는다(x 오른쪽, y 위). 막히면 한 축씩 미끄러진다.</summary>
        public void Walk(Vector2 screenDirection, float distance)
        {
            if (screenDirection.sqrMagnitude < 0.0001f)
            {
                return;
            }

            _walkClock = 1f;
            _facing = FacingOf(screenDirection);

            // 화면 위 = (+u,+v) 대각선, 화면 오른쪽 = (+u,-v).
            Vector2 move = new Vector2(screenDirection.y + screenDirection.x, screenDirection.y - screenDirection.x).normalized * distance;
            if (!TryMoveTo(_u + move.x, _v + move.y) && !TryMoveTo(_u + move.x, _v))
            {
                TryMoveTo(_u, _v + move.y);
            }
        }

        public void Dispose()
        {
            _world.Dispose();
            UnityEngine.Object.Destroy(_player.gameObject);
            UnityEngine.Object.Destroy(_silhouetteMaterial);
            if (_sheetSprites != null)
            {
                foreach (Sprite sprite in _sheetSprites)
                {
                    UnityEngine.Object.Destroy(sprite);
                }
            }
        }

        private static PlayerFacing FacingOf(Vector2 screenDirection)
        {
            if (Mathf.Abs(screenDirection.x) >= Mathf.Abs(screenDirection.y))
            {
                return screenDirection.x >= 0f ? PlayerFacing.East : PlayerFacing.West;
            }

            return screenDirection.y >= 0f ? PlayerFacing.North : PlayerFacing.South;
        }

        // 시트 전체를 칸 단위로 자른다. 행 = 방향, 열 = PlayerSheet 의 동작 순서.
        private static Sprite[] CutSheet(Texture2D sheet)
        {
            if (sheet == null)
            {
                return null;
            }

            const int Size = PlayerSheet.FrameSize;
            var sprites = new Sprite[PlayerSheet.Rows * PlayerSheet.Columns];
            var pivot = new Vector2(0.5f, SheetFeetPivotPixels / Size);
            for (int row = 0; row < PlayerSheet.Rows; row++)
            {
                for (int column = 0; column < PlayerSheet.Columns; column++)
                {
                    var rect = new Rect(column * Size, (PlayerSheet.Rows - 1 - row) * Size, Size, Size);
                    sprites[(row * PlayerSheet.Columns) + column] =
                        Sprite.Create(sheet, rect, pivot, SheetPixelsPerBlock, 0, SpriteMeshType.FullRect);
                }
            }

            return sprites;
        }

        private void ShowSheetFrame()
        {
            bool walking = _walkClock > 0f;
            float step = walking ? WalkFrameSeconds : IdleFrameSeconds;
            int count = walking ? WalkFrames : IdleFrames;
            int frame = Mathf.FloorToInt(Time.time / step) % count;
            int column = PlayerSheet.Column(walking ? PlayerAction.Walk : PlayerAction.Idle, frame);
            Sprite sprite = _sheetSprites[((int)_facing * PlayerSheet.Columns) + column];
            _sprite.sprite = sprite;
            _silhouette.sprite = sprite;
        }

        private static Vector3 ToVector(Int3 value)
        {
            return new Vector3(value.X, value.Y, value.Z);
        }

        private static float StreamRadius(float viewHalfHeight)
        {
            return (viewHalfHeight * 3f) + 16f;
        }

        private SpriteRenderer AddSprite(string name, Sprite sprite)
        {
            var spriteObject = new GameObject(name);
            spriteObject.transform.SetParent(_player, false);

            // 세운 스프라이트는 쿼터뷰에서 세로가 cos(35.264°)로 줄어 보이므로 그만큼 늘린다.
            spriteObject.transform.localScale = new Vector3(1f, 1f / 0.8165f, 1f);
            var spriteRenderer = spriteObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            return spriteRenderer;
        }

        // 클릭한 슬롯 면의 가운데에서 가까운 순서로 설 수 있는 열을 찾는다.
        private void Spawn(Int3 slotPosition)
        {
            int size = _surface.SlotWidth;
            var slotCenter = new Int3(
                (slotPosition.X * size) + (size / 2),
                (slotPosition.Y * size) + (size / 2),
                (slotPosition.Z * size) + (size / 2));
            Int3 center = _faceFrame.ToFaceCell(slotCenter);

            _u = center.X + 0.5f;
            _v = center.Z + 0.5f;
            _feet = _surface.HeightAt(center.X, center.Z);
            bool found = false;
            for (int radius = 0; radius <= 20 && !found; radius++)
            {
                for (int du = -radius; du <= radius && !found; du++)
                {
                    for (int dv = -radius; dv <= radius && !found; dv++)
                    {
                        int u = center.X + du;
                        int v = center.Z + dv;
                        if (!_world.IsTrunk(u, v)
                            && _walker.TryStand(u + 0.5f, v + 0.5f, _surface.HeightAt(u, v), out int feet))
                        {
                            _u = u + 0.5f;
                            _v = v + 0.5f;
                            _feet = feet;
                            found = true;
                        }
                    }
                }
            }

            _shownFeet = _feet;
            _world.Stream(_u, _v, StreamRadius(ArrivalViewHalfHeight), int.MaxValue);
            Place();
        }

        private void ReadInput(float deltaTime, Keyboard keyboard)
        {
            if (keyboard.qKey.isPressed)
            {
                ViewHalfHeight = Mathf.Max(MinViewHalfHeight, ViewHalfHeight - (12f * DetailWorld.PropScale * deltaTime));
            }

            if (keyboard.eKey.isPressed)
            {
                ViewHalfHeight = Mathf.Min(MaxViewHalfHeight, ViewHalfHeight + (12f * DetailWorld.PropScale * deltaTime));
            }

            float horizontal = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f)
                - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f);
            float vertical = (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f)
                - (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1f : 0f);
            if (horizontal != 0f && _sheetSprites == null)
            {
                _sprite.flipX = horizontal < 0f;
                _silhouette.flipX = _sprite.flipX;
            }

            Walk(new Vector2(horizontal, vertical), _surface.SlotWidth / SlotCrossSeconds * deltaTime);
        }

        private bool TryMoveTo(float u, float v)
        {
            if (!_walker.TryStand(u, v, _feet, out int feet))
            {
                return false;
            }

            _u = u;
            _v = v;
            _feet = feet;
            return true;
        }

        private void Place()
        {
            _player.SetPositionAndRotation(Focus, Quaternion.Euler(0f, 45f, 0f));

            if (_sheetSprites != null)
            {
                ShowSheetFrame();
            }

            // 걷는 동안 살짝 통통 튄다(시트 캐릭터는 걷기 프레임에 이미 흔들림이 있다).
            float bob = _walkClock > 0f && _sheetSprites == null ? Mathf.Abs(Mathf.Sin(Time.time * 12f)) * 0.06f : 0f;
            _sprite.transform.localPosition = new Vector3(0f, bob, 0f);
            _silhouette.transform.localPosition = _sprite.transform.localPosition;
        }
    }
}
