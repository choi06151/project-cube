using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Player;
using CUBE.WorldSelect;
using UnityEngine;
using PlayerInput = CUBE.Player.PlayerInput;

namespace CUBE.Integrated
{
    /// <summary>
    /// 여행자의 직검 "X 일섬" 을 써 보는 시험 모드(T). 좌클릭 한 번에 한 단계씩 3단 콤보, 길게 눌렀다 떼면 돌진 특수기, 대시로 끊는다.
    /// 무기 카탈로그에는 아직 없으므로 피해는 지금 든 무기의 값을 기준으로 한다. PROVISIONAL(확정 아님).
    /// </summary>
    internal sealed partial class CombatSession
    {
        private const string IdleClip = "Idle";
        private const string AttackClip = "Attack";
        private const int ComboStages = 3;
        // 휘두름이 끝난 뒤 이 시간 안에 다시 누르면 다음 단계로 이어진다.
        private const float ComboWindowSeconds = 0.45f;
        // 클립 끝에 붙은 검 복귀 프레임 수. 여기부터는 다음 타나 이동으로 끊을 수 있다.
        private const int ReturnFrames = 3;
        private const string SpecialClip = "Special";
        private const float IlseomHoldSeconds = 0.3f;
        private const float IlseomShowChargeSeconds = 0.14f;
        // 특수기 앞부분(모으기) 프레임 수. 누르고 있는 동안은 여기서 멈춘다.
        private const int SpecialChargeFrames = 4;
        private const float IlseomArtPixelsPerUnit = 33f;
        private const float IlseomStepSeconds = 0.03f;
        // PROVISIONAL(확정 아님): 삼면 코어 반응의 크기(56칸 도트)와 시간.
        private const float CoreKickPixels = 7f;
        private const float CoreFinisherKickPixels = 12f;
        private const float CoreKickSeconds = 0.22f;
        private const float CoreFlashSeconds = 0.12f;
        private const float CoreChargePull = 0.45f;
        private const float CoreOrbitPixels = 2.5f;
        private const float CoreOrbitSpeed = 16f;
        private const float CoreDashFollowSeconds = 0.2f;
        // PROVISIONAL(확정 아님): 부유력 표현. 친 뒤 검의 출렁임(도트)·감쇠·빠르기와 돌이 더 떠오르는 시간.
        private const float PowerWobblePixels = 4f;
        private const float PowerFinisherWobblePixels = 7f;
        private const float PowerWobbleSeconds = 0.5f;
        private const float PowerWobbleFadeSeconds = 0.11f;
        private const float PowerWobbleSpeed = 14f;
        private const float PowerRubbleSeconds = 0.25f;
        private const float PowerSnapSeconds = 0.14f;
        // 대기 중에는 줄도 기운도 없다.
        private const float IdleThread = 0f;

        // 판정: 프레임 번호, 동작을 시작한 자리에서 바라보는 쪽으로 잰 구간(도트), 반폭(도트), 피해 배율.
        private static readonly (int Frame, float From, float To, float Half, float Damage)[][] AttackHits =
        {
            new[] { (2, -10f, 100f, 56f, 1f) },
            new[] { (1, -10f, 100f, 56f, 1f) },
            new[] { (1, 0f, 160f, 26f, 1.5f), (3, 60f, 160f, 40f, 0.5f) },
        };

        private static readonly (int Frame, float From, float To, float Half, float Damage)[] SpecialHits =
        {
            // 지나가며 베는 첫 타는 SweepIlseom 이 맡는다. 아래는 지나온 길에 뒤늦게 터지는 두 번의 베임이다.
            (6, -10f, IlseomDashPixels + 40f, 46f, 0.75f),
            (8, -10f, IlseomDashPixels + 40f, 46f, 0.75f),
        };

        // PROVISIONAL(확정 아님): 돌진 거리(도트, export_game.py 의 DASH 와 같아야 한다)·시간과 지나가며 베는 판정.
        private const float IlseomDashPixels = 220f;
        private const float IlseomDashSeconds = 0.14f;
        private const float IlseomSweepSlackSeconds = 0.08f;
        private const float IlseomSweepReachPixels = 40f;
        private const float IlseomSweepHalfPixels = 34f;
        private const float IlseomSweepDamage = 2f;

        private readonly HashSet<EnemyBrain> _ilseomPassed = new();
        private float _ilseomDashTime;

        private readonly List<WeaponTarget> _ilseomTargets = new();
        private readonly ComboChain _ilseomCombo = new(ComboStages, ComboWindowSeconds);
        private IlseomView _ilseom;
        private int _ilseomStage;
        private bool _ilseomSpecialQueued;
        private int _ilseomAim;
        private IlseomView.Clip _ilseomClip;
        // 8방향(EightWay). 대기 때 검 위치, 누르는 중 겨눈 쪽, 지금 휘두르는 쪽.
        private int _ilseomHeading = 6;
        private int _ilseomFacing;
        private int _ilseomFrame;
        private float _ilseomTime;
        private float _ilseomHeld;
        private bool _ilseomCharging;
        private Vector3 _ilseomOrigin;
        // 마지막 타격 프레임 뒤 지난 시간.
        private float _ilseomSinceStrike = 1f;
        private CombatVector _ilseomForward;

        /// <summary>시험 모드가 켜졌는가.</summary>
        public bool IlseomTrial { get; private set; }

        private bool IlseomSwinging => _ilseomClip != null && _ilseomFrame < _ilseomClip.frames.Length - ReturnFrames;

        // 큐브 화면에 다녀와 플레이어를 다시 만들어도 주운 직검은 남는다.
        private bool _swordHeld;

        // 직검 그림. 플레이어가 아직 없거나 자원이 없으면 null.
        private Sprite TravelerSwordIcon() => LoadIlseomView() ? _ilseom.Icon : null;

        private bool LoadIlseomView()
        {
            if (Player == null)
            {
                return false;
            }

            if (_ilseom == null)
            {
                _ilseom = Player.Body.transform.parent.gameObject.AddComponent<IlseomView>();
            }

            return _ilseom.Load();
        }

        // 시작 지점·바닥의 직검을 줍는다. 들고 있던 무기는 발밑에 내려놓는다.
        private bool PickUpSword(WorldPickupField.PickupEntry entry)
        {
            SetIlseomTrial(true);
            if (!IlseomTrial)
            {
                return false;
            }

            Pickups.MarkTaken(entry);
            if (Weapon.IsArmed)
            {
                CUBE.Combat.Weapon held = Weapon.Current;
                _arts.Cancel(held);
                Weapon.Clear();
                Pickups.DropWeapon(held, Player.Position);
                _reactions.Equipped(Weapon.Current);
            }

            ShowBanner("여행자의 직검 장착");
            return true;
        }

        /// <summary>시험 모드를 켜고 끈다.</summary>
        public void SetIlseomTrial(bool on)
        {
            IlseomTrial = on && LoadIlseomView();
            _swordHeld = IlseomTrial;
            _ilseomLaunches.Clear();
            _ilseomDashBuffered = false;
            StopIlseom();
            if (!IlseomTrial && _ilseom != null)
            {
                _ilseom.Hide();
            }
        }

        /// <summary>시험 모드면 좌클릭을 가로채 진행한다. 휘두르는 동안에는 제자리에서 공격한 쪽을 본다.</summary>
        public PlayerInput TickIlseom(PlayerInput input, Camera camera, float deltaTime)
        {
            if (!IlseomTrial || _ilseom == null)
            {
                return input;
            }

            TickIlseomLaunches(deltaTime);
            PlayerMotion motion = Player.Motion;
            if (PlayerHealth.IsDead || input.Dash || motion.Action >= PlayerAction.DashStart)
            {
                _ilseomDashBuffered = !PlayerHealth.IsDead && (_ilseomDashBuffered || input.Attack);
                _ilseomSinceDash = 0f;
                StopIlseom();
                input.Attack = false;
                input.AttackHeld = false;
                return input;
            }

            input = TryIlseomDashStrike(input, deltaTime);
            bool moving = Mathf.Abs(input.MoveX) > 0.01f || Mathf.Abs(input.MoveY) > 0.01f;
            if (moving && !IlseomSwinging)
            {
                _ilseomHeading = EightWay.Index(input.MoveX, input.MoveY, _ilseomHeading);
            }

            ReadIlseomButton(input, deltaTime);
            if (_ilseomClip != null)
            {
                AdvanceIlseom(deltaTime);
            }

            // 마지막 타격 다음 프레임부터는 걸어서 끊을 수 있다. 예약해 둔 다음 타가 있으면 바로 이어진다.
            if (moving && _ilseomClip != null && _ilseomClip.name != SpecialClip
                && _ilseomFrame > AttackHits[_ilseomStage][AttackHits[_ilseomStage].Length - 1].Frame + 1)
            {
                _ilseomClip = null;
            }

            if (_ilseomClip != null && _ilseomClip.name == SpecialClip && _ilseomDashTime < IlseomDashSeconds + IlseomSweepSlackSeconds)
            {
                _ilseomDashTime += deltaTime;
                SweepIlseom();
            }

            if (_ilseomSpecialQueued && !IlseomSwinging)
            {
                _ilseomSpecialQueued = false;
                _ilseomCombo.Reset();
                StartIlseom(SpecialClip, camera);
            }
            else
            {
                // 누르고 있는 동안에는 콤보를 이을 시간이 줄지 않는다.
                int stage = _ilseomCombo.Tick(IlseomSwinging, _ilseomCharging ? 0f : deltaTime);
                if (stage >= 0)
                {
                    _ilseomStage = stage;
                    StartIlseom(AttackClip + (stage + 1), camera);
                }
            }

            input.Attack = false;
            input.AttackHeld = false;
            bool charging = _ilseomCharging && _ilseomHeld >= IlseomShowChargeSeconds;
            if (_ilseomClip != null && !IlseomSwinging && moving)
            {
                _ilseomClip = null;
            }

            if (_ilseomClip != null || charging)
            {
                _ilseomHeading = IlseomSwinging || !charging ? _ilseomFacing : _ilseomAim;
                input.MoveX = 0f;
                input.MoveY = 0f;
                input.Jump = false;
                FaceBody(motion, _ilseomHeading);
            }

            return input;
        }

        // 짧게 눌렀다 떼면 콤보 한 타, 길게 눌렀다 떼면 특수기다. 휘두르는 중에 누른 것도 받아 둔다.
        private void ReadIlseomButton(PlayerInput input, float deltaTime)
        {
            if (input.Attack)
            {
                _ilseomCharging = true;
                _ilseomHeld = 0f;
            }

            if (!_ilseomCharging)
            {
                return;
            }

            _ilseomHeld += deltaTime;
            _ilseomAim = EightWay.Index(input.AimX, input.AimY, _ilseomHeading);
            if (input.AttackHeld)
            {
                return;
            }

            _ilseomCharging = false;
            if (_ilseomHeld >= IlseomHoldSeconds)
            {
                _ilseomSpecialQueued = true;
            }
            else
            {
                _ilseomCombo.Press();
            }
        }

        // 대각선이면 몸도 대각선 그림을 고른다(PlayerMotion.DiagonalOctant).
        private static void FaceBody(PlayerMotion motion, int octant)
        {
            (float x, float y) = EightWay.Vector(octant);
            motion.FaceToward(x, y);
        }

        // 화면 8방향을 면 위의 방향으로 바꾼다.
        private static CombatVector OctantDirection(int octant, Camera camera)
        {
            (float x, float y) = EightWay.Vector(octant);
            return (FacingDirection(PlayerFacing.East, camera) * x) + (FacingDirection(PlayerFacing.North, camera) * y);
        }

        private void StartIlseom(string clipName, Camera camera)
        {
            _ilseomFacing = _ilseomAim;
            _ilseomHeading = _ilseomFacing;
            FaceBody(Player.Motion, _ilseomFacing);
            _ilseomClip = _ilseom.Find(clipName, _ilseomFacing);
            _ilseomTime = 0f;
            _ilseomOrigin = Player.Position;
            _ilseomForward = OctantDirection(_ilseomFacing, camera).Normalized;
            _ilseomReach = 0f;
            _ilseomAssisted = false;
            if (clipName != SpecialClip)
            {
                CloseInIlseom();
            }

            PlayIlseomStart(clipName == SpecialClip, _ilseomStage == ComboStages - 1);

            // 특수기는 누르는 동안 이미 모았으므로 돌진부터 잇는다.
            int first = clipName == SpecialClip ? SpecialChargeFrames : 0;
            _ilseomFrame = first;
            EnterIlseomFrame(first);

            // 특수기의 전진은 프레임에 나누지 않고 여기서 한 번에 건다. 벽에서는 밀림과 같이 멈춘다.
            if (clipName == SpecialClip)
            {
                _ilseomPassed.Clear();
                _ilseomDashTime = 0f;
                Player.Lunge(_ilseomForward, IlseomDashPixels * IlseomUnit, IlseomDashSeconds);
            }
        }

        private float IlseomUnit => Player.Body.transform.lossyScale.x / IlseomArtPixelsPerUnit;

        // 실제로 지나온 거리까지의 적을 한 번씩 벤다. 벽에 막히면 막힌 곳까지만 닿는다.
        private void SweepIlseom()
        {
            CombatVector moved = Flat(Player.Position) - Flat(_ilseomOrigin);
            float travelled = Mathf.Max(0f, (moved.X * _ilseomForward.X) + (moved.Z * _ilseomForward.Z));
            float unit = IlseomUnit;
            if (CutIlseom(-10f * unit, travelled + (IlseomSweepReachPixels * unit), IlseomSweepHalfPixels * unit, IlseomSweepDamage, _ilseomPassed))
            {
                _ilseomSinceStrike = 0f;
                FlushHits();
            }
        }

        private void AdvanceIlseom(float deltaTime)
        {
            _ilseomTime += deltaTime;
            while (_ilseomClip != null && _ilseomTime >= _ilseomClip.frames[_ilseomFrame].ms / 1000f)
            {
                _ilseomTime -= _ilseomClip.frames[_ilseomFrame].ms / 1000f;
                if (_ilseomFrame + 1 >= _ilseomClip.frames.Length)
                {
                    _ilseomClip = null;
                }
                else
                {
                    EnterIlseomFrame(_ilseomFrame + 1);
                }
            }
        }

        // 새 프레임에 들어갈 때 한 번: 앞으로 옮기고 판정한다.
        private void EnterIlseomFrame(int index)
        {
            IlseomView.Frame previous = _ilseomClip.frames[_ilseomFrame];
            IlseomView.Frame frame = _ilseomClip.frames[index];
            _ilseomFrame = index;
            float unit = IlseomUnit;
            float step = new Vector2(frame.rootX - previous.rootX, frame.rootY - previous.rootY).magnitude;
            if (step > 0.5f && !_ilseomAssisted && _ilseomClip.name != SpecialClip)
            {
                Player.Lunge(_ilseomForward, step * unit, IlseomStepSeconds);
            }

            (int Frame, float From, float To, float Half, float Damage)[] hits =
                _ilseomClip.name == SpecialClip ? SpecialHits : AttackHits[_ilseomStage];
            foreach ((int hitFrame, float from, float to, float half, float scale) in hits)
            {
                if (hitFrame == index)
                {
                    _ilseomSinceStrike = 0f;
                    StrikeIlseom(from * unit, (to * unit) + _ilseomReach, half * unit, scale);
                }
            }
        }

        private void StrikeIlseom(float from, float to, float half, float scale)
        {
            if (!CutIlseom(from, to, half, scale, null))
            {
                MissIlseom(_ilseomStage == ComboStages - 1 || _ilseomClip.name == SpecialClip);
            }

            int damage = IlseomDamage(Weapon.Current, scale);
            ((IWeaponField)this).StrikeOthers(Weapon.Current, Flat(_ilseomOrigin), _ilseomForward, to, damage);
            FlushHits();
        }

        private int IlseomDamage(Weapon weapon, float scale) =>
            Mathf.Max(1, Mathf.RoundToInt((StagedDamage(weapon) + Effects.CurrentStats.AttackPower) * scale));

        // 시작 자리에서 잰 직사각형 안의 적을 벤다. once 가 있으면 거기 든 적은 건너뛰고 벤 적을 담는다.
        private bool CutIlseom(float from, float to, float half, float scale, HashSet<EnemyBrain> once)
        {
            bool hit = false;
            bool heavy = _ilseomClip != null && (_ilseomClip.name == SpecialClip || _ilseomStage == ComboStages - 1);
            Weapon weapon = Weapon.Current;
            int damage = IlseomDamage(weapon, scale);
            CombatVector origin = Flat(_ilseomOrigin);
            var field = (IWeaponField)this;
            _ilseomTargets.Clear();
            _ilseomTargets.AddRange(field.Targets);
            foreach (WeaponTarget target in _ilseomTargets)
            {
                CombatVector offset = target.Brain.Position - origin;
                float along = (offset.X * _ilseomForward.X) + (offset.Z * _ilseomForward.Z);
                float side = Mathf.Abs((offset.X * _ilseomForward.Z) - (offset.Z * _ilseomForward.X));
                if (along >= from - target.Radius && along <= to + target.Radius && side <= half + target.Radius
                    && (once == null || once.Add(target.Brain)))
                {
                    if (field.Strike(weapon, target, damage, origin, melee: true))
                    {
                        hit = true;
                        LaunchEnemy(target.Brain, heavy);
                    }
                }
            }

            if (hit)
            {
                LandIlseom(heavy);
            }

            return hit;
        }

        private void StopIlseom()
        {
            _ilseomClip = null;
            _ilseomCharging = false;
            _ilseomSpecialQueued = false;
            _ilseomCombo.Reset();
            _ilseomFrame = 0;
            _ilseomTime = 0f;
        }

        private static int OctantOf(PlayerFacing facing) => facing switch
        {
            PlayerFacing.East => 0,
            PlayerFacing.North => 2,
            PlayerFacing.West => 4,
            _ => 6,
        };

        // 삼면 코어의 반응: 베면 반대로 밀리고, 모으면 몸 쪽으로 당겨져 돌고, 돌진은 늦게 따라오며, 마지막 타에 번쩍인다.
        private void ReactIlseomCore()
        {
            // 검은 E·NE·SE·S 를 볼 때 화면 왼쪽, N·NW·W·SW 를 볼 때 오른쪽에 뜬다(내보낸 대기 검 자리). 큐브는 반대쪽이다.
            CoreView.KeepOffSide(_ilseomHeading >= 2 && _ilseomHeading <= 5 ? 1 : -1);
            _ilseomSinceStrike += Time.deltaTime;
            if (_ilseomCharging && _ilseomHeld >= IlseomShowChargeSeconds && !IlseomSwinging)
            {
                float progress = Mathf.InverseLerp(IlseomShowChargeSeconds, IlseomHoldSeconds, _ilseomHeld);
                float angle = Time.time * CoreOrbitSpeed;
                var orbit = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (CoreOrbitPixels * progress);
                CoreView.React(orbit, CoreChargePull * progress, 1f + (3f * progress), 0f, progress >= 1f);
                return;
            }

            if (_ilseomClip == null)
            {
                return;
            }

            bool special = _ilseomClip.name == SpecialClip;
            bool finisher = special || _ilseomStage == ComboStages - 1;
            (float x, float y) = EightWay.Vector(_ilseomFacing);
            float kick = Mathf.Clamp01(1f - (_ilseomSinceStrike / CoreKickSeconds));
            Vector2 recoil = new Vector2(x, y) * (-(finisher ? CoreFinisherKickPixels : CoreKickPixels) * kick * kick);
            bool flash = finisher && _ilseomSinceStrike < CoreFlashSeconds;
            CoreView.React(recoil, 0f, 2f, special ? CoreDashFollowSeconds : 0f, flash);
        }

        private void PresentIlseom(Camera camera)
        {
            PlayerMotion motion = Player.Motion;
            if (PlayerHealth.IsDead || motion.Action > PlayerAction.Attack)
            {
                _ilseom.Hide();
                return;
            }

            IlseomView.Frame frame;
            int idleIndex = -1;
            if (_ilseomCharging && _ilseomHeld >= IlseomShowChargeSeconds && !IlseomSwinging)
            {
                IlseomView.Clip special = _ilseom.Find(SpecialClip, _ilseomAim);
                float progress = (_ilseomHeld - IlseomShowChargeSeconds) / (IlseomHoldSeconds - IlseomShowChargeSeconds);
                frame = special.frames[Mathf.Clamp((int)(progress * SpecialChargeFrames), 0, SpecialChargeFrames - 1)];
            }
            else if (_ilseomClip != null)
            {
                frame = _ilseomClip.frames[_ilseomFrame];
            }
            else
            {
                // 대기 검 위치는 지금 몸이 그려지는 방향을 따른다(대시·카메라로 돌아간 경우 포함).
                _ilseomHeading = motion.DiagonalOctant >= 0 ? motion.DiagonalOctant : OctantOf(motion.Facing);

                IlseomView.Clip idle = _ilseom.Find(IdleClip, _ilseomHeading);
                idleIndex = (int)(Time.time / 0.11f) % idle.frames.Length;
                frame = idle.frames[idleIndex];
            }

            _ilseom.Render(frame, Player.Body, camera, idleIndex, IlseomPowerNow());
        }

        // 부유력이 드러나는 정도. 1·2타는 힘줄기와 출렁임, 3타 직전과 모으기에는 떨림·고리·돌까지.
        private IlseomPower IlseomPowerNow()
        {
            bool charging = _ilseomCharging && _ilseomHeld >= IlseomShowChargeSeconds && !IlseomSwinging;
            (float x, float y) = EightWay.Vector(charging ? _ilseomAim : _ilseomClip != null ? _ilseomFacing : _ilseomHeading);
            var power = new IlseomPower
            {
                Aim = new Vector2(x, y),
                Dark = CoreView.Glow(0),
                Mid = CoreView.Glow(1),
                Light = CoreView.Glow(2),
            };

            if (charging)
            {
                float progress = Mathf.InverseLerp(IlseomShowChargeSeconds, IlseomHoldSeconds, _ilseomHeld);
                power.Thread = 0.4f + (0.6f * progress);
                power.Tension = progress;
                power.Rubble = progress;
                return power;
            }

            bool special = _ilseomClip != null && _ilseomClip.name == SpecialClip;
            bool finisher = _ilseomClip != null && !special && _ilseomStage == ComboStages - 1;
            if (_ilseomClip != null)
            {
                power.Thread = IlseomSwinging ? 1f : 0.4f;
                if (finisher && _ilseomFrame < AttackHits[_ilseomStage][0].Frame)
                {
                    power.Tension = Mathf.Clamp01(_ilseomTime / (_ilseomClip.frames[_ilseomFrame].ms / 1000f));
                    power.Rubble = 1f;
                }
                else if ((finisher || special) && _ilseomSinceStrike < PowerRubbleSeconds)
                {
                    power.Rubble = 1f;
                }
            }

            power.Snap = Mathf.Clamp01(1f - (_ilseomSinceStrike / PowerSnapSeconds));
            if (_ilseomClip == null)
            {
                // 대기 중에도 가는 줄 하나로 이어져 있다.
                power.Thread = IdleThread;
            }

            if (_ilseomSinceStrike < PowerWobbleSeconds)
            {
                float size = _ilseomStage == ComboStages - 1 || special ? PowerFinisherWobblePixels : PowerWobblePixels;
                float fade = Mathf.Exp(-_ilseomSinceStrike / PowerWobbleFadeSeconds);
                power.Wobble = size * fade * Mathf.Sin(_ilseomSinceStrike * PowerWobbleSpeed);
            }

            return power;
        }
    }
}
