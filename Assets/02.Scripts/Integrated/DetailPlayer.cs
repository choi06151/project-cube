using System;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Player;
using CUBE.Shared;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;
using PlayerInput = CUBE.Player.PlayerInput;

namespace CUBE.Integrated
{
    /// <summary>
    /// 통합 장면의 플레이어. 이동·공격·대시 계산은 <see cref="PlayerMotion"/>, 지형 충돌·나무·굴·화면 흐름은 <see cref="SlotExplorer"/> 가 맡고,
    /// 여기서는 그 사이를 잇고 도트 스프라이트(<see cref="PlayerController"/> 와 같은 시트·배율)를 그린다.
    /// <see cref="PlayerController"/> 는 카메라를 직접 움직이므로 월드 선택 카메라와 싸워서 쓰지 않는다.
    /// </summary>
    public sealed class DetailPlayer : IDisposable
    {
        // PROVISIONAL(확정 아님): PlayerController 와 같은 값. 1 블록 ≈ 1m 로 보고 그대로 쓴다.
        private const float PixelsPerUnit = 28f;
        private const float FeetPivotPixels = 6f;
        private const float DepthLift = 0.4f;
        // 대시처럼 한 프레임에 멀리 가도 벽을 통과하지 않게 이 거리(블록)마다 충돌을 확인한다.
        private const float MaxStep = 0.3f;

        private PlayerMotion _motion = new();
        private Vector3 _up = Vector3.up;
        private int _pendingFallDamage;
        private float _lastYaw;
        private bool _hasYaw;
        private Sprite[] _sprites;
        private PlayerDashTrail _trail; // 대시 잔상·먼지. 먼지 그림이 있는 기본 시트만
        private Sprite[] _diagonalSprites; // 대각선 걷기·대기. 없으면 4방향 시트만 쓴다
        private readonly SpriteRenderer _renderer;
        private readonly GameObject _root;
        private GameObject _shieldRing;
        private GameObject _wetDrop;
        private readonly PlayerFloatView _float;
        private bool _floating;
        private bool _movingNow;
        private static readonly int WetnessId = Shader.PropertyToID("_GtWetness");
        private SurfaceZone _groundZone = SurfaceZone.Plain;
        private WeatherKind _groundWeather = WeatherKind.Clear;
        private bool _groundBeach;
        private GroundEffect _groundEffect = GroundEffects.Evaluate(SurfaceZone.Plain, WeatherKind.Clear);
        private Vector2 _iceVelocity;
        // 공중 표시: 스프라이트를 접은 자세로 그릴지, 발 아래 바닥까지의 높이(월드 단위), 평평한 방에서 스프라이트만 들어 올린 높이.
        private bool _airborne;
        private float _groundGap;
        private float _spriteLift;
        private readonly AirbornePhysics _flatAir = new();
        private float _flatHeight;
        private float _flatPeak;
        private AirbornePhysics _activeAir;
        private bool _wasAirborne;
        private float _airPeak;

        // PROVISIONAL(확정 아님): 맞았을 때 밀리는 거리(월드)와 찌그러짐. 조작은 끊지 않는다.
        private const float FlinchDistance = 0.45f;
        private const float FlinchSeconds = 0.12f;
        private const float FlinchSquash = 0.16f;
        private const float FlinchSquashSeconds = 0.28f;
        private readonly HitReaction _flinch = new();

        public DetailPlayer(Transform parent, Texture2D sheet)
        {
            _root = new GameObject("DetailPlayer");
            _root.transform.SetParent(parent, false);
            _root.transform.localScale = Vector3.one * SlotExplorer.ExplorationScale;
            _sprites = CutSheet(sheet);

            _renderer = new GameObject("Sprite").AddComponent<SpriteRenderer>();
            _renderer.transform.SetParent(_root.transform, false);
            _float = new PlayerFloatView(_root.transform, _renderer, PixelsPerUnit, FeetPivotPixels);
        }

        private static Sprite[] CutSheet(Texture2D sheet)
        {
            // 칸 크기는 시트 높이에서 읽는다. 더 촘촘한 시트(112px 등)도 월드에서의 크기와 발 위치는 56px 시트와 같다.
            int size = sheet.height / PlayerSheet.Rows;
            float pixelsPerUnit = PixelsPerUnit * size / PlayerSheet.FrameSize;
            int columns = sheet.width / size;
            var sprites = new Sprite[PlayerSheet.Rows * columns];
            var pivot = new Vector2(0.5f, FeetPivotPixels / PlayerSheet.FrameSize);
            for (int row = 0; row < PlayerSheet.Rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    var rect = new Rect(column * size, (PlayerSheet.Rows - 1 - row) * size, size, size);
                    sprites[(row * columns) + column] =
                        Sprite.Create(sheet, rect, pivot, pixelsPerUnit, 0, SpriteMeshType.FullRect);
                }
            }

            return sprites;
        }

        /// <summary>외형 시트를 바꾼다(탐험가 후보 전환). 이동·공격·피격 계산은 <see cref="PlayerMotion"/> 이 하므로 변하지 않는다.</summary>
        /// <param name="diagonal">같은 열 배치의 대각선 시트. 없으면 4방향만 쓴다.</param>
        /// <param name="dashDust">대시 먼지 띠. 있으면 잔상·먼지 연출을 켠다.</param>
        public void SetSheet(Texture2D sheet, Texture2D diagonal = null, Texture2D dashDust = null)
        {
            _trail?.Dispose();
            _trail = dashDust != null ? new PlayerDashTrail(_root.transform, dashDust) : null;
            DestroySprites();
            _sprites = CutSheet(sheet);
            _diagonalSprites = diagonal != null && diagonal.width == sheet.width && diagonal.height == sheet.height
                ? CutSheet(diagonal)
                : null;
        }

        /// <summary>발밑 구역과 그 자리 날씨를 알려 준다. 매 프레임 <see cref="Tick"/> 전에 호출한다(노면 속도·빙판 관성에 쓴다).</summary>
        /// <param name="onBeach">호수 물가 모래 띠 위인가(모래 발자국용).</param>
        public void SetGroundContext(SurfaceZone zone, WeatherKind weather, bool onBeach = false)
        {
            _groundZone = zone;
            _groundWeather = weather;
            _groundBeach = onBeach;
        }

        // 비 웅덩이는 셰이더가 그리는 칸이다. 같은 노이즈로 발밑을 판정한다(면 평면 좌표 = 셰이더의 plane).
        private bool IsOnPuddle(SlotExplorer explorer)
        {
            float wetness = Shader.GetGlobalFloat(WetnessId);
            if (wetness <= 0.001f)
            {
                return false;
            }

            float u = Vector3.Dot(Position, explorer.FaceRightVector);
            float v = Vector3.Dot(Position, explorer.FaceForwardVector);
            return PuddleField.Contains(u, v, DetailWorld.BlockSize, wetness);
        }

        /// <summary>이번 프레임에 밀려나는 속도(상세 공간 월드, 증기 분출 등). 매 프레임 <see cref="Tick"/> 전에 정한다.</summary>
        public Vector3 ExternalPush { get; set; }

        /// <summary>지난 <see cref="Tick"/> 에서 적용한 노면 효과(경사 반영).</summary>
        public GroundEffect GroundEffect => _groundEffect;

        /// <summary>이동·공격·대시 상태.</summary>
        public PlayerMotion Motion => _motion;

        /// <summary>발 위치(상세 공간).</summary>
        public Vector3 Position { get; private set; }

        /// <summary>서 있는 면의 위쪽.</summary>
        public Vector3 Up => _up;

        /// <summary>플레이어 스프라이트. 무기 표시가 이 위치를 기준으로 그린다.</summary>
        public SpriteRenderer Body => _renderer;

        /// <summary>입력을 읽을 수 있는가(쓰러지면 false).</summary>
        public bool Enabled { get; set; } = true;

        /// <summary>기본 스탯·아이템에 의한 이동 속도 배율.</summary>
        public float MoveSpeedMultiplier { get; set; } = 1f;

        /// <summary>
        /// 큰 블록 시험 프리셋 전용: 지형 블록이 화면에서 커 보이는 만큼 이동 속도도 줄여 화면상 속도를 유지한다.
        /// 기본 1이며 규칙에는 쓰이지 않는다. PROVISIONAL(확정 아님).
        /// </summary>
        public float PreviewSpeedScale { get; set; } = 1f;

        /// <summary>하고 있는 동작에 따른 걷기 배율(무기를 휘두르는 동안 천천히 미끄러진다).</summary>
        public float ActionSpeedScale { get; set; } = 1f;

        /// <summary>스프라이트만 키운다(후보 외형 크기 시험용). 이동·충돌 계산은 그대로다. PROVISIONAL(확정 아님).</summary>
        public float VisualScale { get; set; } = 1f;

        private PlayerModel3D _model;
        private Quaternion _modelRotation = Quaternion.identity;

        /// <summary>외형 방식을 바꾼다(스프라이트 ↔ 3D 모델 시험). 이동·충돌·공격 계산은 그대로다. PROVISIONAL(확정 아님).</summary>
        public void SetBodyStyle(PlayerBodyStyle style)
        {
            _model?.Dispose();
            _model = PlayerModel3D.Create(_root.transform, style);
            _modelRotation = Quaternion.identity;
            _renderer.enabled = _model == null;
        }

        // 화면 기준 4방향을 면 위의 월드 방향으로 바꿔 모델을 돌린다(앞 = +Z).
        private void RenderModel(Camera camera, float sink)
        {
            Quaternion view = camera.transform.rotation;
            Vector3 forward = Vector3.ProjectOnPlane(view * Vector3.forward, _up);
            Vector3 right = Vector3.ProjectOnPlane(view * Vector3.right, _up);
            forward = forward.sqrMagnitude > 1e-6f ? forward.normalized : Vector3.forward;
            right = right.sqrMagnitude > 1e-6f ? right.normalized : Vector3.right;
            Vector3 heading = _motion.Facing switch
            {
                PlayerFacing.North => forward,
                PlayerFacing.East => right,
                PlayerFacing.West => -right,
                _ => -forward,
            };

            Quaternion target = Quaternion.LookRotation(heading, _up);
            _modelRotation = _modelRotation == Quaternion.identity
                ? target
                : Quaternion.Slerp(_modelRotation, target, 1f - Mathf.Exp(-16f * Time.deltaTime));
            Transform root = _model.Root;
            root.rotation = _modelRotation;
            root.position = Position + (_up * (0.02f - sink));
            root.localScale = Vector3.one * VisualScale;
            _model.Tick(Time.time, _movingNow);
        }

        public bool Visible
        {
            set => _root.SetActive(value);
        }

        /// <summary>맞아서 <paramref name="push"/> 쪽으로 조금 밀리며 움찔한다. 0 벡터면 제자리에서 움찔한다.</summary>
        public void Flinch(CombatVector push)
        {
            _flinch.Trigger(push, FlinchDistance, FlinchSeconds, FlinchSquash, FlinchSquashSeconds);
        }

        /// <summary>무기 동작으로 앞으로 미끄러진다(빙상검). 벽에서는 밀림과 같이 멈춘다.</summary>
        public void Lunge(CombatVector direction, float distance, float seconds)
        {
            _flinch.Trigger(direction, distance, seconds, 0f, 0f);
        }

        /// <summary>공중에서 더 뛸 수 있는 횟수(삼면 코어).</summary>
        public int AirJumps { get; set; }

        /// <summary>착지하며 쌓인 낙하 피해(하트 수)를 꺼낸다. 한 번 꺼내면 비운다.</summary>
        public int TakeFallDamage()
        {
            int damage = _pendingFallDamage;
            _pendingFallDamage = 0;
            return damage;
        }

        /// <summary>시작 위치를 정하고 동작을 처음으로 돌린다.</summary>
        public void Reset(Vector3 position)
        {
            Position = position;
            Enabled = true;
            _motion = new PlayerMotion();
            _hasYaw = false;
            _pendingFallDamage = 0;
            _flinch.Clear();
            _flatAir.Reset(0f);
            _flatHeight = 0f;
            _flatPeak = 0f;
            _spriteLift = 0f;
            _groundGap = 0f;
            _airborne = false;
            _floating = false;
            _movingNow = false;
            _renderer.color = Color.white;
        }

        /// <summary>
        /// 한 프레임 진행: 동작 계산 → 이동량만큼 <paramref name="explorer"/> 를 걷게 함(막히면 미끄러짐) → 탐험자를 갱신 → 발 위치를 받아 그린다.
        /// </summary>
        public void Tick(PlayerInput input, float deltaTime, SlotExplorer explorer, Camera camera)
        {
            FollowCameraYaw(camera);
            _motion.Tick(Enabled ? input : default, deltaTime);
            var delta = new Vector2(_motion.DeltaX, _motion.DeltaY) * (MoveSpeedMultiplier * PreviewSpeedScale * ActionSpeedScale);

            // 빙판 관성: 미끄러운 노면에서는 입력이 바로 속도가 되지 않고 현재 속도가 천천히 목표로 수렴한다. 그 밖에서는 즉시 제동.
            GroundEffect zoneEffect = GroundEffects.Evaluate(_groundZone, _groundWeather);
            bool onPuddle = !_airborne && IsOnPuddle(explorer);
            if (onPuddle)
            {
                zoneEffect = GroundEffects.WithPuddle(zoneEffect);
            }

            if (deltaTime > 0f)
            {
                Vector2 targetVelocity = delta / deltaTime;
                if (zoneEffect.Slippery)
                {
                    _iceVelocity.x = IceMomentum.Step(_iceVelocity.x, targetVelocity.x, true, deltaTime);
                    _iceVelocity.y = IceMomentum.Step(_iceVelocity.y, targetVelocity.y, true, deltaTime);
                }
                else
                {
                    _iceVelocity = targetVelocity;
                }

                delta = _iceVelocity * deltaTime;
            }

            _groundEffect = zoneEffect;
            // 깊은 물 구역에 더해, 파낸 호수 바닥 위(수면)에서도 몸이 뜬다(디렉터 요청 2026-12-19).
            explorer.ToFaceCoords(Position, out float lakeU, out float lakeV);
            _floating = zoneEffect.Floating || explorer.TryLakeBedPoint(Mathf.FloorToInt(lakeU), Mathf.FloorToInt(lakeV), out _, out _, out _);
            float distance = delta.magnitude;
            _movingNow = distance > 0.00001f;
            if (distance > 0.00001f)
            {
                int steps = Mathf.CeilToInt(distance / MaxStep);
                // 화면 기준 입력을 현재 면의 접선 좌표(u, v)로 바꾼다. x/z 투영은 윗면에서만 맞다.
                Vector3 world = (camera.transform.right * delta.x) + (camera.transform.up * delta.y);
                world = Vector3.ProjectOnPlane(world, explorer.SurfaceNormal).normalized;
                Vector3 faceRight = explorer.FaceRightVector;
                Vector3 faceForward = explorer.FaceForwardVector;
                var direction = new Vector2(Vector3.Dot(world, faceRight), Vector3.Dot(world, faceForward)).normalized;

                // 노면 속도 배율(수레길 +12%, 신설 -15%, 사구 오르막/내리막)은 이동 방향 경사까지 읽어 정한다.
                _groundEffect = GroundEffects.Evaluate(_groundZone, _groundWeather, explorer.SlopeAhead(direction), false, false, _groundBeach);
                if (onPuddle)
                {
                    _groundEffect = GroundEffects.WithPuddle(_groundEffect);
                }

                float stepDistance = distance * _groundEffect.SpeedMultiplier / steps;
                for (int i = 0; i < steps; i++)
                {
                    Vector2 walk = direction;
                    float lead = stepDistance + 0.5f;
                    if (explorer.IsGroundBlockedAhead(walk, lead))
                    {
                        // 깊은 물·빙판 물틈은 직접 건너지 못한다. 한 축씩 미끄러져 가장자리를 따라간다.
                        if (!explorer.IsGroundBlockedAhead(new Vector2(walk.x, 0f), lead) && Mathf.Abs(walk.x) > 0.05f)
                        {
                            walk = new Vector2(walk.x, 0f);
                        }
                        else if (!explorer.IsGroundBlockedAhead(new Vector2(0f, walk.y), lead) && Mathf.Abs(walk.y) > 0.05f)
                        {
                            walk = new Vector2(0f, walk.y);
                        }
                        else
                        {
                            _iceVelocity = Vector2.zero;
                            break;
                        }
                    }

                    explorer.WalkWorld(walk, stepDistance);
                }
            }

            Vector3 push = ExternalPush;
            if (deltaTime > 0f)
            {
                CombatVector flinch = _flinch.Advance(deltaTime);

                // 탐험의 걷는 거리는 블록 단위라 월드 거리를 블록 크기로 나눈다.
                push += new Vector3(flinch.X, 0f, flinch.Z) / (deltaTime * SlotScale.BlockSize);
            }

            if (push.sqrMagnitude > 0.0001f && deltaTime > 0f)
            {
                Vector3 pushWorld = Vector3.ProjectOnPlane(push, explorer.SurfaceNormal);
                Vector3 right = explorer.FaceRightVector;
                Vector3 forward = explorer.FaceForwardVector;
                var pushDir = new Vector2(Vector3.Dot(pushWorld, right), Vector3.Dot(pushWorld, forward));
                float pushDistance = pushDir.magnitude * deltaTime;
                if (pushDistance > 0.0001f)
                {
                    pushDir.Normalize();
                    if (!explorer.IsGroundBlockedAhead(pushDir, pushDistance + 0.5f))
                    {
                        explorer.WalkWorld(pushDir, pushDistance);
                    }
                }
            }

            // 점프는 탐험자의 캡슐 물리가 받는다(실제 속도로 뛴다). 키보드를 넘기지 않아 입력은 여기서 전달한다.
            if (Enabled && input.Jump)
            {
                explorer.RequestJump();
            }

            _activeAir = explorer.Air;
            _activeAir.MaxAirJumps = AirJumps;
            explorer.Tick(deltaTime, null);
            Position = explorer.Focus;
            _up = explorer.SurfaceNormal;
            _airborne = !explorer.IsGrounded;
            _groundGap = explorer.AirHeight;
            _spriteLift = 0f;
            _pendingFallDamage += explorer.TakeFallDamage();
            TrackLanding();
            Render(camera);
        }

        // 카메라가 돈 만큼 몸 방향을 보정한다(월드의 같은 방향을 계속 보게).
        private void FollowCameraYaw(Camera camera)
        {
            float yaw = camera.transform.eulerAngles.y;
            if (_hasYaw)
            {
                _motion.RotateView(Mathf.DeltaAngle(_lastYaw, yaw));
            }

            _lastYaw = yaw;
            _hasYaw = true;
        }

        /// <summary>평평한 공간에서 <paramref name="height"/> 높이로 들어 올려 떨어뜨린다(낙하 피해 확인용).</summary>
        /// <summary>발이 땅에서 떠 있는가.</summary>
        public bool IsAirborne => _airborne;

        /// <summary>이번 틱에 공중에서 땅으로 내려앉았는가.</summary>
        public bool JustLanded { get; private set; }

        /// <summary>방금 내려앉기 전 가장 높이 떠 있던 높이(월드). 내리꽂기 폭발 크기에 쓴다.</summary>
        public float LastAirDrop { get; private set; }

        /// <summary>갓을 펴고 천천히 떨어진다(우산버섯 창). 오르는 동안은 상관없다.</summary>
        public bool Gliding
        {
            set
            {
                if (_activeAir != null)
                {
                    _activeAir.Gliding = value;
                }
            }
        }

        /// <summary>공중에서 곧장 내리꽂는다.</summary>
        public void Plunge() => _activeAir?.Plunge();

        /// <summary>땅에서 <paramref name="height"/> 만큼 다시 튀어 오른다.</summary>
        public void Bounce(float height) => _activeAir?.Bounce(height);

        /// <summary>위쪽 축 속도(양수 = 상승).</summary>
        public float VerticalSpeed => _activeAir != null ? _activeAir.VerticalSpeed : 0f;

        /// <summary>내리꽂는 중인가.</summary>
        public bool IsPlunging => _activeAir != null && _activeAir.Plunging;

        // 공중에 떠 있던 최고 높이를 재고 내려앉은 순간을 알린다(탐험·평평한 방 공통).
        private void TrackLanding()
        {
            JustLanded = _wasAirborne && !_airborne;
            LastAirDrop = JustLanded ? _airPeak : 0f;
            _airPeak = _airborne ? Mathf.Max(_airPeak, _groundGap) : 0f;
            _wasAirborne = _airborne;
        }

        public void DropFrom(float height)
        {
            _flatHeight = Mathf.Max(0f, height);
            _flatPeak = _flatHeight;
            _flatAir.Reset(_flatHeight);
        }

        /// <summary>평평한 공간에서 넘어갈 수 있는 윗면 높이(월드). 서 있으면 한 단을 걸어 오르고, 떠 있으면 발보다 낮은 곳만 넘는다.</summary>
        public float FlatReach => Position.y + _flatHeight + (_flatHeight <= 0.0001f ? AirbornePhysics.StepUpHeight : 0f);

        // 바닥이 달라져도 발의 실제 높이는 그대로다. 걸어서 넘는 한 단만 바로 붙는다.
        private void StandOn(float floor)
        {
            float change = floor - Position.y;
            if (Mathf.Approximately(change, 0f))
            {
                return;
            }

            bool walking = _flatHeight <= 0.0001f && AirbornePhysics.CanAutoStep(Mathf.Abs(change));
            Position += Vector3.up * change;
            _flatHeight = walking ? 0f : Mathf.Max(0f, _flatHeight - change);
            _flatPeak = walking ? 0f : Mathf.Max(0f, _flatPeak - change);
        }

        /// <summary>평평한 공간(코어 보스방·전투 작업장)에서의 이동·렌더.</summary>
        /// <param name="floorUnder">그 자리에서 딛는 바닥 높이(월드). 생략하면 바닥이 어디나 같은 높이다.</param>
        /// <param name="distanceScale">동작 거리에 곱하는 값. 탐험 지형과 같은 빠르기는 <c>SlotScale.BlockSize</c> 다.</param>
        public void TickFlatArena(PlayerInput input, float deltaTime, Camera camera, Func<Vector3, Vector3> clampPosition, float distanceScale = 1f, Func<Vector3, float> floorUnder = null)
        {
            FollowCameraYaw(camera);
            _motion.Tick(Enabled ? input : default, deltaTime);
            // 작업장은 평평한 방이라 지형이 없다. 패널에서 고른 노면(SetGroundContext)을 그대로 적용해 상태 줄·이동 배율을 시험한다.
            _groundEffect = GroundEffects.Evaluate(_groundZone, _groundWeather);
            var delta = new Vector2(_motion.DeltaX, _motion.DeltaY) * (MoveSpeedMultiplier * ActionSpeedScale * distanceScale * _groundEffect.SpeedMultiplier);
            if (delta.sqrMagnitude > 0.00001f)
            {
                Vector3 right = ViewBasis.Right(camera);
                Vector3 up = ViewBasis.Up(camera);
                Vector3 next = Position + (right * delta.x) + (up * delta.y);
                Position = clampPosition != null ? clampPosition(next) : next;
            }

            CombatVector flinch = _flinch.Advance(deltaTime);
            if (flinch.Length > 0f)
            {
                Vector3 pushed = Position + new Vector3(flinch.X, 0f, flinch.Z);
                Position = clampPosition != null ? clampPosition(pushed) : pushed;
            }

            if (floorUnder != null)
            {
                StandOn(floorUnder(Position));
            }

            // 평평한 방: 지형 충돌이 없으므로 같은 수직 물리를 발밑 바닥에서 뜬 높이 하나로 적분한다.
            _activeAir = _flatAir;
            _flatAir.MaxAirJumps = AirJumps;
            if (_flatAir.Gliding || _flatAir.Plunging)
            {
                // 갓을 펴고 내려오거나 내리꽂는 낙하는 다치지 않는다.
                _flatPeak = _flatHeight;
            }

            _flatHeight = Mathf.Max(0f, _flatHeight + _flatAir.Tick(deltaTime, _flatHeight <= 0.0001f, Enabled && input.Jump, false, _flatHeight));
            _flatPeak = Mathf.Max(_flatPeak, _flatHeight);
            if (_flatHeight <= 0.0001f && _flatAir.VerticalSpeed < 0f)
            {
                // 탐험의 착지와 같은 규칙으로 낙하 피해를 센다.
                int blocks = AirbornePhysics.DropToBlocks(_flatPeak, SlotScale.BlockSize);
                _pendingFallDamage += FallDamage.ForDrop(blocks, SlotScale.DetailRefine);
                _flatPeak = 0f;
                _flatAir.Reset(0f);
            }

            _up = Vector3.up;
            _airborne = _flatHeight > 0.1f;
            _groundGap = _flatHeight;
            _spriteLift = _flatHeight;
            TrackLanding();

            // 접지 그림자는 뿌리에 붙어 있으므로 뿌리도 발밑으로 옮긴다(나머지 자식은 그릴 때마다 월드 위치를 새로 정한다).
            _root.transform.position = Position;
            Render(camera);
        }

        /// <summary>보호막·젖음 큐브 시각 표시를 갱신한다.</summary>
        public void SetStatusIndicators(bool hasShield, bool isWet)
        {
            if (hasShield && _shieldRing == null)
            {
                _shieldRing = GameObject.CreatePrimitive(PrimitiveType.Cube);
                _shieldRing.name = "PlayerShieldRing";
                UnityEngine.Object.Destroy(_shieldRing.GetComponent<Collider>());
                _shieldRing.transform.SetParent(_root.transform, false);
                _shieldRing.transform.localScale = new Vector3(1.1f, 0.08f, 1.1f);
                Shader shader = PipelineShaders.Unlit;
                var mat = new Material(shader);
                mat.SetColor(ShaderIds.BaseColor, new Color(1.0f, 0.88f, 0.25f, 0.75f));
                _shieldRing.GetComponent<Renderer>().sharedMaterial = mat;
            }

            if (_shieldRing != null)
            {
                _shieldRing.SetActive(hasShield);
                if (hasShield)
                {
                    _shieldRing.transform.position = Position + (_up * 0.65f);
                    _shieldRing.transform.Rotate(0f, 90f * Time.deltaTime, 0f, Space.Self);
                }
            }

            if (isWet && _wetDrop == null)
            {
                _wetDrop = GameObject.CreatePrimitive(PrimitiveType.Cube);
                _wetDrop.name = "PlayerWetDrop";
                UnityEngine.Object.Destroy(_wetDrop.GetComponent<Collider>());
                _wetDrop.transform.SetParent(_root.transform, false);
                _wetDrop.transform.localScale = new Vector3(0.20f, 0.28f, 0.20f);
                Shader shader = PipelineShaders.Unlit;
                var mat = new Material(shader);
                mat.SetColor(ShaderIds.BaseColor, new Color(0.28f, 0.72f, 1.0f, 1f));
                _wetDrop.GetComponent<Renderer>().sharedMaterial = mat;
            }

            if (_wetDrop != null)
            {
                _wetDrop.SetActive(isWet);
                if (isWet)
                {
                    _wetDrop.transform.position = Position + (_up * 1.35f) + (Vector3.right * 0.35f);
                }
            }
        }

        /// <summary>현재 위치·동작을 스프라이트에 반영한다.</summary>
        public void Render(Camera camera)
        {
            int columns = _sprites.Length / PlayerSheet.Rows;
            bool tucked = columns > PlayerSheet.Columns && _airborne && _motion.Action <= PlayerAction.Walk;
            int column = tucked ? PlayerSheet.Columns : PlayerSheet.Column(_motion.Action, _motion.Frame);
            // 뛰는 그림이 따로 있는 시트만 바꿔 쓴다. 없는 시트는 걷기 그림을 빠르게 돌린다.
            if (!tucked && _motion.IsRunning && columns > PlayerSheet.RunColumn + _motion.Frame)
            {
                column = PlayerSheet.RunColumn + _motion.Frame;
            }

            int diagonalRow = tucked ? -1 : PlayerSheet.DiagonalRow(_motion.DiagonalOctant);
            _renderer.sprite = diagonalRow >= 0 && _diagonalSprites != null
                ? _diagonalSprites[(diagonalRow * columns) + column]
                : _sprites[((int)_motion.Facing * columns) + column];
            Quaternion view = camera.transform.rotation;
            _renderer.transform.rotation = view;
            _renderer.transform.localScale = new Vector3(_flinch.ScaleXZ * VisualScale, _flinch.ScaleY * VisualScale, 1f);
            // 직교 카메라라 화면 위치는 그대로이고, 기울인 스프라이트의 발 아래 픽셀이 바닥에 파묻히지 않는다.
            // 점프 높이는 캡슐의 실제 발 위치(Position)에 이미 들어 있다. 평평한 방만 _spriteLift 로 따로 든다.
            // 깊은 물에서는 몸이 살짝 가라앉아 출렁이고, 잠긴 아랫부분은 물빛 띠로 덮는다(PlayerFloatView).
            float sink = _float.Advance(_floating && !_airborne, _movingNow, Time.deltaTime);
            _renderer.transform.position = Position + _up * (_spriteLift - sink) + (view * (Vector3.back * DepthLift));
            _renderer.sortingOrder = GroundSorting.Order(Position, camera);
            _trail?.Tick(_renderer, _motion.Action, Position, _up, camera, Time.deltaTime);
            _float.Layout(sink, Position, _up, _renderer, _renderer.sortingOrder);
            if (_model != null)
            {
                RenderModel(camera, sink);
            }

        }

        private void DestroySprites()
        {
            foreach (Sprite sprite in _sprites)
            {
                UnityEngine.Object.Destroy(sprite);
            }

            foreach (Sprite sprite in _diagonalSprites ?? System.Array.Empty<Sprite>())
            {
                UnityEngine.Object.Destroy(sprite);
            }
        }

        public void Dispose()
        {
            DestroySprites();
            _trail?.Dispose();
            _model?.Dispose();
            _float.Dispose();
            UnityEngine.Object.Destroy(_root);
        }
    }
}
