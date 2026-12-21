using CUBE.Player;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 주인공 곁을 따라다니는 삼면 코어. 보이는 세 면(윗면·왼면·오른면)을 군계 색으로 칠한 도트 큐브이며,
    /// 표시만 한다(파츠 효과와 판정은 아직 없다).
    /// </summary>
    public sealed class PlayerCoreView : MonoBehaviour
    {
        // 몸과 같은 도트 크기: 56칸 기준 28 PPU 인 몸 시트가 66도트 칸을 쓴다.
        private const float ArtPixelsPerUnit = 28f * 66f / PlayerSheet.FrameSize;
        private const float LogicalPixelsPerUnit = 28f;
        private const float FeetPivotPixels = 6f;

        // PROVISIONAL(확정 아님): 자리(56칸 좌표, 왼쪽 위 원점)와 움직임. 부유 무기처럼 등 뒤에 두되, 겹치지 않게 무기보다 위에 둔다.
        private const float RestSide = 18f;
        /// <summary>대기 때 몸에서 옆으로 떨어지는 거리(크기 1 기준 월드). 부유 무기도 같은 거리에 뜬다. PROVISIONAL(확정 아님).</summary>
        public const float RestDistance = RestSide / LogicalPixelsPerUnit;
        private const float RestY = 9f;
        private const float BobPixels = 1.5f;
        private const float BobSpeed = 2.2f;
        private const float FollowSeconds = 0.14f;
        private const float SnapDistance = 2f;
        /// <summary>몸이 이동한 거리 중 지연 없이 바로 따라가는 비율. 부유 무기도 같이 쓴다. PROVISIONAL(확정 아님).</summary>
        public const float CarryRatio = 0.85f;
        private const float FramesPerSecond = 7f; // 16장 = 반 바퀴
        private const float WalkSpin = 2f;
        private const float DashSpin = 4f;
        private const float DriftPixels = 1.2f;
        private const float DriftSpeed = 1.3f;
        private const float HopEverySeconds = 4.5f;
        private const float HopSeconds = 0.55f;
        private const float HopPixels = 6f;
        // 카메라 쪽(앞)·반대쪽(뒤)으로 몸에서 떨어뜨리는 거리. 뒤에 있으면 몸이 깊이로 가린다.
        // 앞 거리는 가림 비침 셰이더의 여유(GraytailHeroXRay 의 DepthSlack)보다 작아야 큐브 위로 몸이 비치지 않는다.
        private const float FrontClearance = 0.5f;
        private const float BackClearance = 0.35f;
        private const float ShadowSize = 0.45f;

        private const int CubeWidth = 15;
        private const int CubeHeight = 16;
        private const int Margin = 3;
        private const int FrameCount = 16;
        private const float HalfEdge = 4.6f; // 45도에서 폭 13도트
        private const float CameraPitchDegrees = 30f;

        private static readonly Color32 Shadow = new(0x33, 0x2a, 0x45, 255);
        private static readonly Color32 White = new(0xf4, 0xf1, 0xe4, 255);

        // 암 → 명. weapon-palette-v1 의 군계 색이며 순서는 CoreRamp 와 같다.
        private static readonly Color32[][] Ramps =
        {
            Ramp(0x2f7a3a, 0x5fbf4a, 0xd4f58a),
            Ramp(0x1f4a3a, 0x2f8059, 0x86dca0),
            Ramp(0x5b5f94, 0xa3a8d6, 0xf3efff),
            Ramp(0x2f6fb0, 0x6cc4ee, 0xddfaff),
            Ramp(0x8c1c24, 0xf0502a, 0xffc845),
            Ramp(0x14347a, 0x2458c8, 0x4fb4ff),
            Ramp(0x0d6470, 0x1aa7a8, 0x86f0d8),
            Ramp(0x6a2fb0, 0xb45cf0, 0xf2c8ff),
            Ramp(0x56701a, 0xa8d420, 0xeeff7a),
            Ramp(0x4a4f66, 0x7d879e, 0xb9c4d4), // 빈 면: 팔레트의 metal
        };

        // 앞 FrameCount 장은 평소, 뒤 FrameCount 장은 한 단계 밝은 그림.
        private readonly Sprite[] _frames = new Sprite[FrameCount * 2];
        private Texture2D _texture;
        private SpriteRenderer _renderer;
        private MeshRenderer _shadow;
        private CoreRamp _top = CoreRamp.Empty;
        private CoreRamp _left = CoreRamp.Empty;
        private CoreRamp _right = CoreRamp.Empty;
        private Vector3 _position;
        private Vector3 _velocity;
        private Vector3 _lastBody;
        private bool _placed;
        private bool _visible;
        // 이번 프레임의 반응. Render 가 쓰고 나면 평소 값으로 돌아간다.
        private Vector2 _offset;
        private float _pull;
        private float _rate = 1f;
        private float _follow = FollowSeconds;
        private bool _bright;
        private float _animation;
        private float _restSeconds;
        private int _takenSide;

        /// <summary>
        /// 다음 <see cref="Render"/> 한 번에만 적용할 무기 반응. 무기마다 언제 얼마나 줄지만 정해 부른다.
        /// </summary>
        /// <param name="offset">화면 기준으로 밀려나는 거리(56칸 도트). 따라가기 지연 없이 바로 보인다.</param>
        /// <param name="pull">0 = 평소 자리, 1 = 몸 가운데.</param>
        /// <param name="rate">문양이 맥동하는 빠르기 배율.</param>
        /// <param name="follow">자리를 따라가는 지연(초). 0 이하면 평소 값.</param>
        /// <param name="bright">세 면을 한 단계 밝게 그린다.</param>
        public void React(Vector2 offset, float pull, float rate, float follow, bool bright)
        {
            _offset = offset;
            _pull = pull;
            _rate = rate;
            _follow = follow > 0f ? follow : FollowSeconds;
            _bright = bright;
        }

        /// <summary>
        /// 다음 <see cref="Render"/> 한 번에만 부유 무기가 있는 쪽을 비켜, 큐브를 반대쪽에 둔다.
        /// </summary>
        /// <param name="side">무기가 있는 화면 쪽. -1 왼쪽, +1 오른쪽.</param>
        public void KeepOffSide(int side) => _takenSide = side;

        public void SetVisible(bool visible)
        {
            _visible = visible;
            if (!visible && _renderer != null)
            {
                _renderer.enabled = false;
                if (_shadow != null)
                {
                    _shadow.enabled = false;
                }

                _placed = false;
            }
        }

        /// <summary>윗면 군계색의 명암 단계(0 암 ~ 2 명). 무기의 힘 효과가 코어와 같은 색을 쓴다.</summary>
        // PROVISIONAL(확정 아님): 윗면이 비어 있으면 무기 효과는 회색 대신 지금까지의 수정색을 유지한다.
        public Color32 Glow(int step) => Ramps[(int)(_top == CoreRamp.Empty ? CoreRamp.Crystal : _top)][step];

        private static readonly Sprite[] PartIcons = new Sprite[Ramps.Length * 2];

        // 큐브에서 떼어 낸 윗면 판에 새긴 소용돌이(디렉터 선택 2026-12-21, production/art/candidates/core-part-v1 A 윗면).
        // k = 먹선, d·m·l = 군계 암·중·명.
        private static readonly string[] PartArt =
        {
            "..........dd..........",
            "........ddlldd........",
            "......ddlllllldd......",
            ".....dlllllllllld.....",
            "...ddllllddddlllldd...",
            ".ddllllldlllldllllldd.",
            "dlllllldllddlldllllllk",
            "dmmlllllldllldlllllddk",
            "dmmmmllllldddllllddddk",
            "dmmmmmlllllllllldddddk",
            ".kdmmmmmlllllldddddkk.",
            "...kdmmmmmlldddddkk...",
            ".....dmmmmmdddddk.....",
            "......kdmmmdddkk......",
            "........kdmdkk........",
            "..........kk..........",
        };

        // 스킬 파츠는 코어의 왼면 모양으로 세운 판이다(놓일 면의 방향, 디렉터 2026-12-21). 바깥으로 퍼지는 문양을 새긴다.
        private static readonly string[] SkillArt =
        {
            ".mmm.............",
            "mmmmmm...........",
            "mlmmmmmm.........",
            "mlllmmmmmk.......",
            "mlllllmmmmmk.....",
            "mlddllllmmmmmk...",
            "mlllllddllmmmmdk.",
            "mlllddddllllmmdk.",
            "mlllddddlllllmdk.",
            "mlddddddddddlmdk.",
            "mlllllddddlllmdk.",
            "kkllllddddlllmdk.",
            "..kkllddlllllmdk.",
            "....kkllllddlmdk.",
            "......kklllllmdk.",
            "........kklllmdk.",
            "..........kklmdk.",
            "............kkk..",
        };

        private static readonly Color32 PartInk = new(0x1a, 0x14, 0x26, 255);

        /// <summary>바닥에 놓인 파츠 그림: 문양을 새긴 군계색 판.</summary>
        public static Sprite PartIcon(CoreRamp ramp, bool skill)
        {
            int slot = (int)ramp + (skill ? Ramps.Length : 0);
            if (PartIcons[slot] != null)
            {
                return PartIcons[slot];
            }

            string[] art = skill ? SkillArt : PartArt;
            int width = art[0].Length;
            int height = art.Length;
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    char dot = art[y][x];
                    if (dot != '.')
                    {
                        // 텍스처는 아래가 0 이라 뒤집는다.
                        pixels[((height - 1 - y) * width) + x] =
                            dot == 'k' ? PartInk : Ramps[(int)ramp][dot == 'd' ? 0 : dot == 'm' ? 1 : 2];
                    }
                }
            }

            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontUnloadUnusedAsset,
            };
            texture.SetPixels32(pixels);
            texture.Apply();
            Sprite icon = Sprite.Create(
                texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), ArtPixelsPerUnit, 0, SpriteMeshType.FullRect);
            icon.hideFlags = HideFlags.DontUnloadUnusedAsset;
            PartIcons[slot] = icon;
            return icon;
        }

        /// <summary>세 면의 군계 색을 바꾼다.</summary>
        public void SetFaces(CoreRamp top, CoreRamp left, CoreRamp right)
        {
            _top = top;
            _left = left;
            _right = right;
            if (_texture != null)
            {
                Paint();
            }
        }

        /// <summary>플레이어 스프라이트를 배치한 뒤에 호출한다.</summary>
        /// <param name="feet">주인공 발 위치(바닥).</param>
        /// <param name="up">서 있는 면의 위쪽.</param>
        public void Render(PlayerMotion motion, SpriteRenderer body, Camera camera, Vector3 feet, Vector3 up)
        {
            if (!_visible)
            {
                return;
            }

            if (_renderer == null)
            {
                Build();
            }

            // 바라보는 반대쪽(아트가 오른쪽을 보므로 서쪽만 오른쪽).
            float side = _takenSide != 0 ? -_takenSide * RestSide
                : motion.Facing == PlayerFacing.West ? RestSide : -RestSide;
            _takenSide = 0;
            float lift = (PlayerSheet.FrameSize - FeetPivotPixels - RestY) + (Mathf.Sin(Time.time * BobSpeed) * BobPixels);
            side += Mathf.Sin(Time.time * DriftSpeed) * DriftPixels;

            // 가만히 서 있고 무기 반응이 없으면 가끔 폴짝 튀며 반 바퀴를 휙 돈다.
            bool resting = motion.Action == PlayerAction.Idle && _offset == Vector2.zero && _pull <= 0f && !_bright;
            _restSeconds = resting ? _restSeconds + Time.deltaTime : 0f;
            float hopTime = (_restSeconds % HopEverySeconds) - (HopEverySeconds - HopSeconds);
            float spin = motion.Action == PlayerAction.Walk ? WalkSpin : motion.Action >= PlayerAction.DashStart ? DashSpin : 1f;
            if (hopTime > 0f)
            {
                lift += Mathf.Sin(Mathf.PI * hopTime / HopSeconds) * HopPixels;
                spin = FrameCount / (HopSeconds * FramesPerSecond);
            }
            float unit = transform.lossyScale.x / LogicalPixelsPerUnit;
            Quaternion view = camera.transform.rotation;
            side *= 1f - _pull;
            lift = Mathf.Lerp(lift, (PlayerSheet.FrameSize * 0.5f) - FeetPivotPixels, _pull);
            // 평소에는 몸 뒤라 캐릭터를 가리지 않는다. 무기 반응으로 몸 가운데로 당길 때만 앞으로 온다.
            bool behind = _pull <= 0f;
            float depth = behind ? BackClearance : -FrontClearance;
            Vector3 target = body.transform.position + (view * new Vector3(side * unit, lift * unit, depth));

            // 면 이동·순간이동처럼 크게 튀면 늦게 따라가지 않고 바로 옮긴다. 일부러 늦게 따라갈 때는 더 벌어져도 된다.
            float snap = _follow > FollowSeconds ? SnapDistance * 3f : SnapDistance;
            if (!_placed || (target - _position).sqrMagnitude > snap * snap)
            {
                _position = target;
                _velocity = Vector3.zero;
                _placed = true;
            }
            else if (Time.deltaTime > 0f)
            {
                // 걷는 동안 뒤처지는 거리를 줄인다. 일부러 늦게 따라가는 반응(돌진)은 그대로 둔다.
                if (_follow <= FollowSeconds)
                {
                    _position += (body.transform.position - _lastBody) * CarryRatio;
                }

                _position = Vector3.SmoothDamp(_position, target, ref _velocity, _follow);
            }

            _lastBody = body.transform.position;
            _animation += Time.deltaTime * FramesPerSecond * _rate * spin;
            _renderer.enabled = true;
            _renderer.sprite = _frames[((int)_animation % FrameCount) + (_bright ? FrameCount : 0)];
            _renderer.color = body.color;
            // 몸과 같은 재질이어야 깊이가 남아 화면 후처리가 배경으로 보고 흐리지 않는다.
            _renderer.sharedMaterial = body.sharedMaterial;
            _renderer.sortingOrder = body.sortingOrder + (behind ? -1 : 1);
            if (_shadow != null)
            {
                // 큐브 바로 밑 바닥. 그림자가 있어야 화면에 붙인 그림이 아니라 떠 있는 물건으로 보인다.
                _shadow.enabled = body.enabled;
                Vector3 under = _position - (up * Vector3.Dot(_position - feet, up));
                _shadow.transform.SetPositionAndRotation(under + (up * 0.03f), Quaternion.FromToRotation(Vector3.up, up));
                _shadow.transform.localScale = new Vector3(ShadowSize, 1f, ShadowSize);
                _shadow.sortingOrder = 1;
            }
            _renderer.transform.SetPositionAndRotation(_position + (view * (Vector3)(_offset * unit)), view);
            React(Vector2.zero, 0f, 1f, 0f, false);
        }

        private static Color32[] Ramp(int dark, int mid, int light) => new[] { Rgb(dark), Rgb(mid), Rgb(light) };

        private static Color32 Rgb(int value) => new((byte)(value >> 16), (byte)(value >> 8), (byte)value, 255);

        private void Build()
        {
            const int Width = CubeWidth + (Margin * 2);
            const int Height = CubeHeight + (Margin * 2);
            _texture = new Texture2D(Width * FrameCount * 2, Height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            Paint();
            for (int i = 0; i < _frames.Length; i++)
            {
                _frames[i] = Sprite.Create(
                    _texture, new Rect(i * Width, 0f, Width, Height), new Vector2(0.5f, 0.5f),
                    ArtPixelsPerUnit, 0, SpriteMeshType.FullRect);
            }

            var child = new GameObject("TriFaceCore");
            child.transform.SetParent(transform, false);
            _renderer = child.AddComponent<SpriteRenderer>();
            _shadow = ContactShadow.CreateFree("Bb");
            if (_shadow != null)
            {
                _shadow.transform.SetParent(transform, false);
            }
        }

        private void Paint()
        {
            var pixels = new Color32[_texture.width * _texture.height];
            for (int frame = 0; frame < _frames.Length; frame++)
            {
                int originX = (frame * (CubeWidth + (Margin * 2))) + Margin;
                PaintCube(pixels, originX, frame % FrameCount, frame >= FrameCount ? 1 : 0);
                if (_left != CoreRamp.Empty || _right != CoreRamp.Empty)
                {
                    PaintSparks(pixels, originX, frame % FrameCount);
                }
            }

            _texture.SetPixels32(pixels);
            _texture.Apply();
        }

        // 위에서 30도로 내려다본 큐브를 세로축으로 돌린 그림. 반 바퀴가 FrameCount 장이고 0번은 모서리가 정면인 모습이다.
        // 빛은 왼쪽 위에서 오므로 윗면이 가장 밝고, 옆면은 오른쪽으로 돌아갈수록 어두워진다.
        // lighten 1 = 면마다 명암을 한 단계 올린다(가장 밝은 단계 위는 흰빛). 팔레트 밖 색을 쓰지 않는다.
        private static Color32 Shade(CoreRamp ramp, int step, int lighten) =>
            step + lighten > 2 ? White : Ramps[(int)ramp][step + lighten];

        private void PaintCube(Color32[] pixels, int originX, int frame, int lighten)
        {
            float yaw = frame * 180f / FrameCount * Mathf.Deg2Rad;
            float sinPitch = Mathf.Sin(CameraPitchDegrees * Mathf.Deg2Rad);
            float cosPitch = Mathf.Cos(CameraPitchDegrees * Mathf.Deg2Rad);
            var centre = new Vector2(CubeWidth * 0.5f, CubeHeight * 0.5f);

            // 0 = 윗면, 1~4 = 옆면. 보이는 면만 네 꼭짓점을 화면(아래가 +y)에 옮긴다.
            var faces = new Vector2[5][];
            var colours = new Color32[5];
            var marks = new Color32[5];
            var darks = new Color32[5]; // 그 면의 군계 암색: 외곽선과 모서리 선에 쓴다
            var top = new Vector2[4];
            for (int i = 0; i < 4; i++)
            {
                top[i] = Project(yaw + (i * Mathf.PI * 0.5f), 1f, centre, sinPitch, cosPitch);
            }

            faces[0] = top;
            colours[0] = Shade(_top, 2, lighten);
            marks[0] = Ramps[(int)_top][1];
            darks[0] = Ramps[(int)_top][0];
            for (int i = 0; i < 4; i++)
            {
                float a = yaw + (i * Mathf.PI * 0.5f);
                float normal = a + (Mathf.PI * 0.25f); // 옆면 i 의 바깥 방향(0 = 정면)
                if (Mathf.Cos(normal) <= 0.05f)
                {
                    continue;
                }

                float next = a + (Mathf.PI * 0.5f);
                faces[i + 1] = new[]
                {
                    top[i], top[(i + 1) % 4],
                    Project(next, -1f, centre, sinPitch, cosPitch), Project(a, -1f, centre, sinPitch, cosPitch),
                };
                CoreRamp ramp = i % 2 == 0 ? _left : _right;
                int step = Mathf.Sin(normal) < 0.2f ? 1 : 0;
                colours[i + 1] = Shade(ramp, step, lighten);
                marks[i + 1] = Ramps[(int)ramp][step + 1];
                darks[i + 1] = Ramps[(int)ramp][0];
            }

            var face = new int[CubeWidth, CubeHeight];
            for (int x = 0; x < CubeWidth; x++)
            {
                for (int y = 0; y < CubeHeight; y++)
                {
                    face[x, y] = -1;
                    var point = new Vector2(x + 0.5f, y + 0.5f);
                    for (int i = 0; i < faces.Length && face[x, y] < 0; i++)
                    {
                        if (faces[i] != null && Inside(faces[i], point))
                        {
                            face[x, y] = i;
                        }
                    }
                }
            }

            for (int x = 0; x < CubeWidth; x++)
            {
                for (int y = 0; y < CubeHeight; y++)
                {
                    int here = face[x, y];
                    if (here < 0)
                    {
                        continue;
                    }

                    // 검은 먹선 대신 큐브 색 계열의 선: 빛 받는 왼쪽·위 둘레는 암색, 반대 둘레는 그늘색.
                    bool lit = x == 0 || y == 0 || face[x - 1, y] < 0 || face[x, y - 1] < 0;
                    bool outer = lit || x == CubeWidth - 1 || y == CubeHeight - 1 || face[x + 1, y] < 0 || face[x, y + 1] < 0;
                    Color32 colour = colours[here];
                    if (outer)
                    {
                        colour = lit ? darks[here] : Shadow;
                    }
                    else if (face[x + 1, y] != here || face[x, y + 1] != here)
                    {
                        colour = here == 0 ? marks[0] : darks[here];
                    }

                    Set(pixels, originX + x, y, colour);
                }
            }

            // 면마다 작은 문양 하나. 차례로 흰빛으로 맥동해 살아 있는 물건처럼 보이게 한다.
            for (int i = 0; i < faces.Length; i++)
            {
                CoreRamp ramp = i == 0 ? _top : (i - 1) % 2 == 0 ? _left : _right;
                if (faces[i] == null || ramp == CoreRamp.Empty)
                {
                    continue;
                }

                Vector2 middle = (faces[i][0] + faces[i][1] + faces[i][2] + faces[i][3]) * 0.25f;
                int mx = Mathf.RoundToInt(middle.x) - 1;
                int my = Mathf.RoundToInt(middle.y) - 1;
                if (mx > 0 && my > 0 && mx + 1 < CubeWidth - 1 && my + 1 < CubeHeight - 1
                    && face[mx, my] == i && face[mx + 1, my + 1] == i)
                {
                    PaintMark(pixels, originX + mx, my, (frame / 3) % 5 == i ? White : marks[i]);
                }
            }
        }

        private static Vector2 Project(float angle, float height, Vector2 centre, float sinPitch, float cosPitch)
        {
            // angle 0 = 보는 쪽 모서리. 앞으로 나온 점일수록 화면 아래에 놓인다.
            float side = Mathf.Sin(angle) * Mathf.Sqrt(2f);
            float near = Mathf.Cos(angle) * Mathf.Sqrt(2f);
            return centre + (new Vector2(side, (near * sinPitch) - (height * cosPitch)) * HalfEdge);
        }

        private static bool Inside(Vector2[] polygon, Vector2 point)
        {
            bool inside = false;
            for (int i = 0, j = polygon.Length - 1; i < polygon.Length; j = i++)
            {
                if ((polygon[i].y > point.y) != (polygon[j].y > point.y)
                    && point.x < polygon[i].x + ((point.y - polygon[i].y) / (polygon[j].y - polygon[i].y) * (polygon[j].x - polygon[i].x)))
                {
                    inside = !inside;
                }
            }

            return inside;
        }

        private static void PaintMark(Color32[] pixels, int x, int y, Color32 colour)
        {
            Set(pixels, x, y, colour);
            Set(pixels, x + 1, y, colour);
            Set(pixels, x, y + 1, colour);
            Set(pixels, x + 1, y + 1, colour);
        }

        private void PaintSparks(Color32[] pixels, int originX, int frame)
        {
            frame %= 8;
            if (frame < 3)
            {
                Set(pixels, originX - 2, 2 - frame, Ramps[(int)_left][2]);
            }
            else if (frame >= 4 && frame < 7)
            {
                Set(pixels, originX + CubeWidth + 1, 13 - (frame - 4), Ramps[(int)_right][2]);
            }
        }

        // 좌표는 큐브 왼쪽 위 원점. 텍스처는 아래가 0 이라 뒤집는다.
        private static void Set(Color32[] pixels, int x, int y, Color32 colour)
        {
            const int Height = CubeHeight + (Margin * 2);
            int width = pixels.Length / Height;
            pixels[((Height - 1 - (y + Margin)) * width) + x] = colour;
        }

        private void OnDestroy()
        {
            foreach (Sprite frame in _frames)
            {
                Destroy(frame);
            }

            Destroy(_texture);
        }
    }
}
