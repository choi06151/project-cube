using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Player;
using CUBE.Relics;
using CUBE.WorldSelect;
using UnityEngine;
using PlayerInput = CUBE.Player.PlayerInput;

namespace CUBE.Integrated
{
    /// <summary>
    /// 콤보 무기의 동작(근접·원거리 공통): 좌클릭 한 번에 한 단계씩 콤보, 길게 눌렀다 떼면 돌진 특수기, 대시·타격 뒤 점프로 끊는다.
    /// 무기마다 다른 값(판정·돌진 거리·프레임 시간)은 자원의 <see cref="WeaponMotionData"/> 가 정하고,
    /// 여기 상수는 이 방식의 무기에 공통인 값이다. PROVISIONAL(확정 아님).
    /// </summary>
    internal sealed partial class ComboWeaponMotion : IWeaponMotion
    {
        private const string IdleClip = "Idle";
        private const string AttackClip = "Attack";
        private const string SpecialClip = "Special";
        // 휘두름이 끝난 뒤 이 시간 안에 다시 누르면 다음 단계로 이어진다.
        private const float ComboWindowSeconds = 0.45f;
        private const float HoldSeconds = 0.3f;
        private const float ShowChargeSeconds = 0.14f;
        private const float StepSeconds = 0.03f;
        private const float IdleFrameSeconds = 0.11f;
        // 휘두르며 걷는 빠르기(평소 대비).
        private const float SlideSpeedScale = 0.35f;
        // 돌진 시간과 지나가며 베는 판정(도트).
        private const float DashSeconds = 0.14f;
        private const float SweepSlackSeconds = 0.08f;
        private const float SweepStartPixels = -10f;
        private const float SweepReachPixels = 40f;
        private const float SweepHalfPixels = 34f;
        private const float SweepDamage = 2f;

        private readonly IWeaponMotionHost _host;
        private readonly string _key;
        private readonly HashSet<EnemyBrain> _passed = new();
        private readonly List<WeaponTarget> _targets = new();
        // 이번 판정에서 벤 적. 무기 고유의 뒤따르는 효과가 다시 때리지 않게 넘긴다.
        private readonly List<WeaponTarget> _struck = new();
        // 판정 하나에 맞은 적(상태·번짐을 거는 대상).
        private readonly List<WeaponTarget> _landed = new();

        private FloatingWeaponView _view;
        private SheetFxView _fx;
        private WeaponMotionData _data;
        private ComboChain _combo;
        private FloatingWeaponView.Clip _clip;
        private int _stage;
        private bool _specialQueued;
        private int _aim;
        // 8방향(EightWay). 대기 때 무기 위치, 누르는 중 겨눈 쪽, 지금 휘두르는 쪽.
        private int _heading = 6;
        private int _facing;
        private int _frame;
        private float _time;
        private float _held;
        private bool _charging;
        private float _dashTime;
        private Vector3 _origin;
        private CombatVector _forward;
        private Camera _camera;
        // 내려놓았다가 다시 들면 검이 날아와 자리를 잡는다.
        private bool _arriving = true;
        // 마지막 타격 프레임 뒤 지난 시간.
        private float _sinceStrike = 1f;

        public ComboWeaponMotion(IWeaponMotionHost host, string key)
        {
            _host = host;
            _key = key;
        }

        public Sprite Icon => _view != null ? _view.Icon : null;

        public string DisplayName => _data?.name;

        public string Summary => _data?.summary;

        public string Help => _data?.help;

        private DetailPlayer Player => _host.Player;

        // 유물은 싸우는 중에 늘고 줄어드니 쓸 때마다 읽는다.
        private RelicShotRules Relics => _host.Relics;

        private bool Swinging => _clip != null && SwingRules.IsSwinging(_frame, _clip.frames.Length, _data.returnFrames);

        // 길게 눌러 쓰는 특수기가 없는 무기는 누르는 즉시 콤보를 넣는다.
        private bool HasSpecial => _data.chargeFrames > 0;

        // 공격하면서 걷는 무기(원거리)인가.
        private bool Mobile => _data.walkScale > 0f;

        private WeaponMotionData.Step CurrentStep => Special ? _data.special : _data.combo[_stage];

        private bool ShowsCharge => _charging && _held >= ShowChargeSeconds && !Swinging;

        private bool Special => _clip != null && _clip.name == SpecialClip;

        // 특수기의 전진이 한 번의 돌진인가(dashPixels), 프레임마다 나뉘어 있는가(rootX).
        private bool Dashes => _data.dashPixels > 0f;

        private float HoldTime => _data.holdSeconds > 0f ? _data.holdSeconds : HoldSeconds;

        // 프레임마다 전진하는 특수기는 마지막 판정만 무겁게 친다(앞 판정이 적을 멀리 날리면 다음 바퀴가 빗나간다).
        private bool Finisher => Special
            ? Dashes || _frame >= LastActFrame(_data.special)
            : _stage == _data.combo.Length - 1;

        private float Unit => Player.Body.transform.lossyScale.x / FloatingWeaponView.PixelsPerUnit;

        public bool Load()
        {
            if (_view == null)
            {
                _view = Player.Body.transform.parent.gameObject.AddComponent<FloatingWeaponView>();
            }

            if (!_view.Load(_key))
            {
                return false;
            }

            _data = _view.Motion;
            if (_data.hitSpark && _fx == null)
            {
                _fx = Player.Body.transform.parent.gameObject.AddComponent<SheetFxView>();
            }

            _combo ??= new ComboChain(_data.combo.Length, ComboWindowSeconds);
            return true;
        }

        public PlayerInput Tick(PlayerInput input, Camera camera, float deltaTime)
        {
            TickLaunches(deltaTime);
            TickEchoes(deltaTime);
            TickShots(deltaTime);
            PlayerMotion motion = Player.Motion;
            Player.ActionSpeedScale = 1f;
            if (_host.IsDead || input.Dash || motion.Action >= PlayerAction.DashStart)
            {
                _dashBuffered = !_host.IsDead && (_dashBuffered || input.Attack);
                _sinceDash = 0f;
                // 대시는 휘두름만 끊는다. 콤보 단계는 남겨 대시 뒤에 다음 타로 잇는다.
                Cancel();
                if (_host.IsDead)
                {
                    _combo.Reset();
                }
                else
                {
                    _combo.Interrupt();
                }

                input.Attack = false;
                input.AttackHeld = false;
                return input;
            }

            input = TryDashStrike(input, deltaTime);
            bool moving = Mathf.Abs(input.MoveX) > 0.01f || Mathf.Abs(input.MoveY) > 0.01f;
            if (moving && !Swinging)
            {
                _heading = EightWay.Index(input.MoveX, input.MoveY, _heading);
            }

            ReadButton(input, deltaTime);
            // 쏘는 방향은 여덟 방향으로 끊지 않고 겨눈 그대로 쓴다.
            _aimAt = (_host.ScreenDirection(0, camera) * input.AimX) + (_host.ScreenDirection(2, camera) * input.AimY);
            // 예약해 둔 다음 타는 누른 때가 아니라 시작할 때 겨눈 쪽으로 낸다.
            if (Mathf.Abs(input.AimX) > 0.01f || Mathf.Abs(input.AimY) > 0.01f)
            {
                _aim = EightWay.Index(input.AimX, input.AimY, _heading);
            }
            else if (moving)
            {
                _aim = EightWay.Index(input.MoveX, input.MoveY, _aim);
            }

            if (_clip != null)
            {
                Advance(deltaTime);
            }

            // 마지막 타격 다음 프레임부터는 걸어서 끊을 수 있다. 예약해 둔 다음 타가 있으면 바로 이어진다.
            if (moving && !Mobile && _clip != null && !Special && SwingRules.CanWalkCut(_frame, LastActFrame(_data.combo[_stage])))
            {
                _clip = null;
            }

            if (Special && Dashes && _dashTime < DashSeconds + SweepSlackSeconds)
            {
                _dashTime += deltaTime;
                Sweep();
            }

            // 타격이 끝난 휘두름은 점프로도 끊는다. 예약해 둔 다음 타는 이번 틱에 시작하지 않아야 점프가 나간다.
            bool jumpCut = input.Jump && _clip != null && !Special
                && SwingRules.CanJumpCut(_frame, LastActFrame(_data.combo[_stage]));
            if (jumpCut)
            {
                _clip = null;
            }

            if (!jumpCut && _specialQueued && !Swinging)
            {
                _specialQueued = false;
                _combo.Reset();
                Begin(SpecialClip, camera);
            }
            else if (!jumpCut)
            {
                // 누르고 있는 동안에는 콤보를 이을 시간이 줄지 않는다.
                int stage = _combo.Tick(Swinging, _charging ? 0f : deltaTime);
                if (stage >= 0)
                {
                    _stage = stage;
                    Begin(AttackClip + (stage + 1), camera);
                }
            }

            input.Attack = false;
            input.AttackHeld = false;
            bool charging = _charging && _held >= ShowChargeSeconds;
            if (_clip != null && !Swinging && moving)
            {
                _clip = null;
            }

            if (_clip != null || charging)
            {
                _heading = Swinging || !charging ? _facing : _aim;
                // 콤보를 휘두르는 동안은 천천히 미끄러진다. 모으기·특수기·끝자락은 선다.
                float walk = !Swinging ? 0f : Special ? _data.specialWalkScale : Mobile ? _data.walkScale : SlideSpeedScale;
                if (walk > 0f)
                {
                    Player.ActionSpeedScale = walk;
                }
                else
                {
                    input.MoveX = 0f;
                    input.MoveY = 0f;
                }

                input.Jump = false;
                FaceBody(motion, _heading);
            }

            return input;
        }

        public void Present(Camera camera)
        {
            _view.Grow = Relics.Size;
            PresentShots(camera);
            PresentEcho(camera);
            if (_arriving)
            {
                _view.Arrive();
                _arriving = false;
            }

            PlayerMotion motion = Player.Motion;
            if (_host.IsDead || motion.Action > PlayerAction.Attack)
            {
                _view.Hide();
                return;
            }

            FloatingWeaponView.Frame frame;
            FloatingWeaponView.Frame next = null;
            float blend = 0f;
            int idleIndex = -1;
            if (ShowsCharge)
            {
                FloatingWeaponView.Clip special = _view.Find(SpecialClip, _aim);
                float progress = (_held - ShowChargeSeconds) / (HoldTime - ShowChargeSeconds);
                frame = special.frames[Mathf.Clamp((int)(progress * _data.chargeFrames), 0, _data.chargeFrames - 1)];
            }
            else if (_clip != null)
            {
                frame = _clip.frames[_frame];
                // 타격 프레임은 멈춰 보여야 하므로 다음 그림으로 흘러가지 않는다.
                if (_frame + 1 < _clip.frames.Length && !IsHitFrame(_frame))
                {
                    next = _clip.frames[_frame + 1];
                    blend = Mathf.Clamp01(_time / (frame.ms / 1000f));
                }
            }
            else
            {
                // 대기 무기 위치는 지금 몸이 그려지는 방향을 따른다(대시·카메라로 돌아간 경우 포함).
                _heading = motion.DiagonalOctant >= 0 ? motion.DiagonalOctant : OctantOf(motion.Facing);
                FloatingWeaponView.Clip idle = _view.Find(IdleClip, _heading);
                idleIndex = (int)(Time.time / IdleFrameSeconds) % idle.frames.Length;
                frame = idle.frames[idleIndex];
            }

            _view.Render(frame, Player.Body, camera, idleIndex, PowerNow(), next, blend);
            RememberForEcho(frame, idleIndex >= 0 || ShowsCharge);
        }

        public void Stop()
        {
            _launches.Clear();
            ClearShots();
            ClearEchoes();
            _arriving = true;
            _dashBuffered = false;
            Cancel();
            _combo?.Reset();
            if (Player != null)
            {
                Player.ActionSpeedScale = 1f;
            }

            if (_view != null)
            {
                _view.Hide();
            }
        }

        public void Release()
        {
            Stop();
            if (_view != null)
            {
                UnityEngine.Object.Destroy(_view);
                _view = null;
            }

            _data = null;
        }

        // 마지막으로 치거나 쏘는 프레임.
        private static int LastActFrame(WeaponMotionData.Step step)
        {
            int last = 0;
            foreach (WeaponMotionData.Hit hit in step.hits)
            {
                last = Mathf.Max(last, hit.frame);
            }

            foreach (WeaponMotionData.Shot shot in step.shots ?? System.Array.Empty<WeaponMotionData.Shot>())
            {
                last = Mathf.Max(last, shot.frame);
            }

            return last;
        }

        private static int FirstActFrame(WeaponMotionData.Step step)
        {
            int first = int.MaxValue;
            foreach (WeaponMotionData.Hit hit in step.hits)
            {
                first = Mathf.Min(first, hit.frame);
            }

            foreach (WeaponMotionData.Shot shot in step.shots ?? System.Array.Empty<WeaponMotionData.Shot>())
            {
                first = Mathf.Min(first, shot.frame);
            }

            return first;
        }

        private static int OctantOf(PlayerFacing facing) => facing switch
        {
            PlayerFacing.East => 0,
            PlayerFacing.North => 2,
            PlayerFacing.West => 4,
            _ => 6,
        };

        // 대각선이면 몸도 대각선 그림을 고른다(PlayerMotion.DiagonalOctant).
        private static void FaceBody(PlayerMotion motion, int octant)
        {
            (float x, float y) = EightWay.Vector(octant);
            motion.FaceToward(x, y);
        }

        private static CombatVector Flat(Vector3 world) => new(world.x, world.z);

        // 진행 중인 휘두름·모으기를 버린다(밀려나는 적은 계속 밀린다).
        private void Cancel()
        {
            _clip = null;
            _charging = false;
            _specialQueued = false;
            _frame = 0;
            _time = 0f;
        }

        // 짧게 눌렀다 떼면 콤보 한 타, 길게 눌렀다 떼면 특수기다. 휘두르는 중에 누른 것도 받아 둔다.
        private void ReadButton(PlayerInput input, float deltaTime)
        {
            if (!HasSpecial)
            {
                if (input.Attack)
                {
                    _aim = EightWay.Index(input.AimX, input.AimY, _heading);
                    _combo.Press();
                }

                return;
            }

            if (input.Attack)
            {
                _charging = true;
                _held = 0f;
            }

            if (!_charging)
            {
                return;
            }

            _held += deltaTime;
            _aim = EightWay.Index(input.AimX, input.AimY, _heading);
            if (input.AttackHeld)
            {
                return;
            }

            _charging = false;
            if (_held >= HoldTime)
            {
                _specialQueued = true;
            }
            else
            {
                _combo.Press();
            }
        }

        private void Begin(string clipName, Camera camera)
        {
            _camera = camera;
            _facing = _aim;
            _origin = Player.Position;
            _forward = _host.ScreenDirection(_facing, camera);
            _reach = 0f;
            _assisted = false;
            // 파고들 적이 있으면 몸과 검 그림도 그쪽을 본다.
            if (clipName != SpecialClip && !Mobile)
            {
                CloseIn();
            }

            _heading = _facing;
            FaceBody(Player.Motion, _facing);
            _clip = _view.Find(clipName, _facing);
            _time = 0f;
            PlayStart();
            _host.AttackStarted(_forward);

            // 특수기는 누르는 동안 이미 모았으므로 돌진부터 잇는다.
            int first = Special ? _data.chargeFrames : 0;
            _frame = first;
            Enter(first);
            if (Special)
            {
                _host.SpecialUsed();
            }

            // 특수기의 전진은 프레임에 나누지 않고 여기서 한 번에 건다. 벽에서는 밀림과 같이 멈춘다.
            if (Special && Dashes)
            {
                _passed.Clear();
                _dashTime = 0f;
                Player.Lunge(_forward, _data.dashPixels * Unit, DashSeconds);
                EchoDash();
                if (CurrentStep.hits.Length == 0)
                {
                    FireWave(SweepDamage);
                }
            }
        }

        private void Advance(float deltaTime)
        {
            _time += deltaTime * _host.Tempo;
            while (_clip != null && _time >= _clip.frames[_frame].ms / 1000f)
            {
                _time -= _clip.frames[_frame].ms / 1000f;
                if (_frame + 1 >= _clip.frames.Length)
                {
                    _clip = null;
                }
                else
                {
                    Enter(_frame + 1);
                }
            }
        }
    }
}
