using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Player;
using CUBE.WorldSelect;
using UnityEngine;
using UnityEngine.InputSystem;
using PlayerInput = CUBE.Player.PlayerInput;

namespace CUBE.Integrated
{
    /// <summary>
    /// 지형 위 평지에서 벌이는 전투. <see cref="CombatArena"/> 와 같은 판정 순서(플레이어 타격 → 발사체 → 적)를 쓰지만
    /// 플레이어는 <see cref="DetailPlayer"/>, 바닥은 평지의 높이, 싸움터 중심은 원점이 아니라 찾아낸 평지다.
    /// 적·무기 규칙은 <c>CUBE.Combat</c> 에 있고 여기는 연결만 한다.
    /// </summary>
    public sealed class DetailCombat
    {
        // PROVISIONAL(확정 아님): CombatArena 와 같은 시험값.
        private const int PlayerMaxHealth = 5;
        private const float PlayerRadius = 0.35f;
        private const int StrikeFrame = 2;
        private const int DeflectLastFrame = 3;
        private const float PlayerFlashSeconds = 0.25f;
        private const int PlayerId = 1;
        private const int LowDurability = 2;
        private const float BreakMessageSeconds = 1.2f;

        /// <summary>적이 머무는 정사각형의 반 변(블록). 평지 한 변(12)의 절반이다.</summary>
        public const float ArenaHalfExtent = 6f;

        private static readonly Vector3 SlimeOffset = new Vector3(1f, 0f, -1f).normalized * 5.3f;
        private static readonly Vector3 FlowerOffset = new Vector3(-1f, 0f, 1f).normalized * 7.2f;
        private static readonly Vector3 BranchOffset = new Vector3(-1f, 0f, -1f).normalized * 2f;

        private readonly DetailPlayer _player;
        private readonly Camera _camera;
        private readonly EnemyActor[] _enemies;
        private readonly WeaponPickup _branch;
        private readonly PlayerWeaponView _weaponView;
        private readonly MeleeStrike _strike = new();
        private readonly WeaponSlot _weapon = new();
        private readonly List<ProjectileView> _shots = new();
        private readonly List<ProjectileView> _knocked = new();
        private Vector3 _center;
        private float _playerFlash;
        private bool _wasSwinging;
        private float _breakMessage;

        public DetailCombat(DetailPlayer player, Camera camera, EnemyActor[] enemies, WeaponPickup branch, PlayerWeaponView weaponView)
        {
            _player = player;
            _camera = camera;
            _enemies = enemies;
            _branch = branch;
            _weaponView = weaponView;
        }

        /// <summary>플레이어 체력.</summary>
        public Health PlayerHealth { get; private set; }

        /// <summary>싸움터 가운데(상세 공간, y = 평지 높이).</summary>
        public Vector3 Center => _center;

        /// <summary>시작한 뒤 플레이어가 맞은 횟수.</summary>
        public int HitsTaken { get; private set; }

        /// <summary>시작한 뒤 플레이어가 쳐낸 발사체 수.</summary>
        public int ShotsDeflected { get; private set; }

        /// <summary>싸움터를 <paramref name="center"/> 에 만들고 처음 상태로 시작한다.</summary>
        public void Begin(Vector3 center)
        {
            _center = center;
            _branch.transform.position = center + BranchOffset;
            _enemies[0].Relocate(center + SlimeOffset);
            _enemies[1].Relocate(center + FlowerOffset);
            Reset();
        }

        /// <summary>적·무기·체력을 처음으로 돌린다. 플레이어 위치는 그대로다.</summary>
        public void Reset()
        {
            PlayerHealth = new Health(PlayerMaxHealth);
            HitsTaken = 0;
            ShotsDeflected = 0;
            _playerFlash = 0f;
            _player.Enabled = true;
            _player.Body.color = Color.white;
            foreach (ProjectileView shot in _shots)
            {
                shot.Destroy();
            }

            _shots.Clear();
            foreach (ProjectileView shot in _knocked)
            {
                shot.Destroy();
            }

            _knocked.Clear();
            _weapon.Clear();
            _wasSwinging = false;
            _breakMessage = 0f;
            _weaponView.Clear();
            _branch.Place();
            foreach (EnemyActor enemy in _enemies)
            {
                enemy.Respawn();
            }
        }

        /// <summary>싸움터를 비운다(슬롯을 떠날 때).</summary>
        public void End()
        {
            foreach (ProjectileView shot in _shots)
            {
                shot.Destroy();
            }

            _shots.Clear();
            foreach (ProjectileView shot in _knocked)
            {
                shot.Destroy();
            }

            _knocked.Clear();
            _weaponView.Clear();
        }

        /// <summary>WASD·좌클릭·우클릭을 읽는다(PlayerController 와 같은 규칙: 공격은 커서 쪽, 대시는 WASD 방향).</summary>
        public PlayerInput ReadInput()
        {
            var input = new PlayerInput();
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                input.MoveX = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
                input.MoveY = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
                input.Run = keyboard.shiftKey.isPressed;
            }

            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return input;
            }

            input.Attack = mouse.leftButton.wasPressedThisFrame;
            input.Dash = mouse.rightButton.wasPressedThisFrame;
            if (input.Attack)
            {
                Ray ray = _camera.ScreenPointToRay(mouse.position.ReadValue());
                var ground = new Plane(Vector3.up, _player.Position);
                if (ground.Raycast(ray, out float distance))
                {
                    Vector3 toCursor = ray.GetPoint(distance) - _player.Position;
                    input.AimX = Vector3.Dot(toCursor, ViewBasis.Right(_camera));
                    input.AimY = Vector3.Dot(toCursor, ViewBasis.Up(_camera));
                }
            }

            return input;
        }

        /// <summary>플레이어를 갱신한 뒤(발 위치가 정해진 뒤) 한 프레임의 전투를 진행한다.</summary>
        public void Tick(float deltaTime)
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
            {
                Reset();
            }

            if (keyboard != null && keyboard.fKey.wasPressedThisFrame)
            {
                TryPickUp();
            }

            PlayerMotion motion = _player.Motion;
            bool swinging = motion.Action == PlayerAction.Attack;
            if (swinging && !_wasSwinging)
            {
                _weapon.BeginSwing();
            }

            _wasSwinging = swinging;
            _breakMessage = Mathf.Max(0f, _breakMessage - deltaTime);
            ResolvePlayerStrike();

            Vector3 position = _player.Position;
            var playerPosition = new CombatVector(position.x, position.z);
            var center = new CombatVector(_center.x, _center.z);
            UpdateShots(deltaTime, playerPosition);
            foreach (EnemyActor enemy in _enemies)
            {
                enemy.Brain.Tick(deltaTime, PlayerHealth.IsDead ? null : playerPosition);
                enemy.Brain.Confine(center, ArenaHalfExtent);
                if (enemy.Brain.TryTakeShot(out Projectile shot))
                {
                    _shots.Add(new ProjectileView(shot, enemy.ShotTexture, enemy.ShotShadowTexture, _camera, _center.y));
                }

                if (!PlayerHealth.IsDead && enemy.Brain.TryHit(PlayerId, playerPosition, PlayerRadius))
                {
                    DamagePlayer();
                }

                enemy.Present(deltaTime);
            }

            _playerFlash = Mathf.Max(0f, _playerFlash - deltaTime);
            _player.Body.color = PlayerHealth.IsDead ? Color.gray
                : _playerFlash > 0f ? new Color(1f, 0.35f, 0.35f)
                : Color.white;
            _weaponView.Render(_player.Motion, _player.Body, _camera, _weapon.IsArmed);
        }

        /// <summary>전투 안내·체력·내구도·적 체력 막대를 그린다(OnGUI 안에서 호출).</summary>
        public void DrawGui()
        {
            if (PlayerHealth == null)
            {
                return;
            }

            if (_branch.Available && DistanceToBranch() <= WeaponSlot.PickUpDistance)
            {
                Vector3 prompt = _camera.WorldToScreenPoint(_branch.transform.position);
                var label = new Rect(prompt.x - 40f, Screen.height - prompt.y + 14f, 80f, 22f);
                DrawBox(label, new Color(0f, 0f, 0f, 0.65f));
                GUI.Label(new Rect(label.x + 8f, label.y + 1f, 80f, 22f), "F pick up");
            }

            DrawDurability();
            DrawBox(new Rect(4f, 30f, 760f, PlayerHealth.IsDead ? 48f : 24f), new Color(0f, 0f, 0f, 0.55f));
            GUI.Label(new Rect(10f, 30f, 740f, 24f),
                $"Player HP {PlayerHealth.Current}/{PlayerHealth.Max}   hits taken {HitsTaken}   seeds knocked {ShotsDeflected}   weapon {_weapon.Current.Name}{(_weapon.IsArmed ? $" {_weapon.Durability}/{_weapon.Current.MaxDurability}" : string.Empty)}   R reset fight   V 2D/3D");
            if (PlayerHealth.IsDead)
            {
                GUI.Label(new Rect(10f, 52f, 300f, 24f), "DOWN - press R");
            }

            foreach (EnemyActor enemy in _enemies)
            {
                if (enemy.Brain.Phase != EnemyPhase.Dead || enemy.Brain.PhaseTime < 0.5f)
                {
                    DrawEnemyBar(enemy);
                }
            }
        }

        // 화면 기준 방향을 지금 카메라가 보는 지면 방향으로 바꾼다(카메라가 돌아도 몸이 향한 쪽이 맞게).
        private CombatVector FacingDirection(PlayerFacing facing)
        {
            Vector3 r = ViewBasis.Right(_camera);
            Vector3 u = ViewBasis.Up(_camera);
            var right = new CombatVector(r.x, r.z);
            var up = new CombatVector(u.x, u.z);
            return facing switch
            {
                PlayerFacing.East => right,
                PlayerFacing.West => right * -1f,
                PlayerFacing.North => up,
                _ => up * -1f,
            };
        }

        private void ResolvePlayerStrike()
        {
            PlayerMotion motion = _player.Motion;
            bool swinging = !PlayerHealth.IsDead && motion.Action == PlayerAction.Attack;
            if (!_strike.Update(swinging, motion.Frame, StrikeFrame))
            {
                return;
            }

            Vector3 position = _player.Position;
            var origin = new CombatVector(position.x, position.z);
            CombatVector facing = FacingDirection(motion.Facing);
            Weapon weapon = _weapon.Current;
            bool landed = false;
            foreach (EnemyActor enemy in _enemies)
            {
                if (MeleeStrike.InArc(origin, facing, weapon.Range, weapon.HalfAngleDegrees, enemy.Brain.Position, enemy.BodyRadius))
                {
                    landed |= enemy.Brain.TakeDamage(weapon.Damage);
                }
            }

            if (landed)
            {
                WearWeapon();
            }
        }

        private void WearWeapon()
        {
            if (_weapon.RegisterHit())
            {
                _breakMessage = BreakMessageSeconds;
                _weaponView.Break();
            }
        }

        private void UpdateShots(float deltaTime, CombatVector playerPosition)
        {
            for (int i = _knocked.Count - 1; i >= 0; i--)
            {
                if (!_knocked[i].Fly(deltaTime))
                {
                    _knocked[i].Destroy();
                    _knocked.RemoveAt(i);
                }
            }

            PlayerMotion motion = _player.Motion;
            bool deflecting = !PlayerHealth.IsDead && motion.Action == PlayerAction.Attack
                && motion.Frame >= StrikeFrame && motion.Frame <= DeflectLastFrame;
            CombatVector facing = FacingDirection(motion.Facing);
            Weapon weapon = _weapon.Current;

            for (int i = _shots.Count - 1; i >= 0; i--)
            {
                ProjectileView shot = _shots[i];
                shot.Projectile.Tick(deltaTime);
                if (deflecting && shot.Projectile.TryDeflect(playerPosition, facing, weapon.Range, weapon.HalfAngleDegrees))
                {
                    ShotsDeflected++;
                    WearWeapon();
                    shot.Knock(facing);
                    _knocked.Add(shot);
                    _shots.RemoveAt(i);
                    continue;
                }

                if (!PlayerHealth.IsDead && shot.Projectile.TryHit(playerPosition, PlayerRadius))
                {
                    DamagePlayer();
                }

                if (shot.Projectile.Expired)
                {
                    shot.Destroy();
                    _shots.RemoveAt(i);
                    continue;
                }

                shot.Render();
            }
        }

        private float DistanceToBranch()
        {
            Vector3 offset = _branch.transform.position - _player.Position;
            offset.y = 0f;
            return offset.magnitude;
        }

        private void TryPickUp()
        {
            if (!PlayerHealth.IsDead && _branch.Available && _weapon.TryPickUp(Weapon.Branch, DistanceToBranch(), out _))
            {
                _branch.Take();
            }
        }

        private void DamagePlayer()
        {
            if (!PlayerHealth.TryDamage(1))
            {
                return;
            }

            HitsTaken++;
            _playerFlash = PlayerFlashSeconds;
            if (PlayerHealth.IsDead)
            {
                _player.Enabled = false;
            }
        }

        private void DrawDurability()
        {
            Vector3 screen = _camera.WorldToScreenPoint(_player.Position);
            float top = Screen.height - screen.y + 40f;
            if (_breakMessage > 0f)
            {
                var message = new Rect(screen.x - 52f, top - 4f, 104f, 22f);
                DrawBox(message, new Color(0.45f, 0.05f, 0.05f, 0.85f));
                GUI.Label(new Rect(message.x + 8f, message.y + 1f, 100f, 22f), "Branch broke!");
            }

            int max = _weapon.Current.MaxDurability;
            if (max <= 0)
            {
                return;
            }

            const float Pip = 18f;
            const float Height = 12f;
            float left = screen.x - (max * Pip * 0.5f);
            DrawBox(new Rect(left - 3f, top - 3f, (max * Pip) + 3f, Height + 6f), new Color(0f, 0f, 0f, 0.75f));
            for (int i = 0; i < max; i++)
            {
                DrawBox(new Rect(left + (i * Pip), top, Pip - 3f, Height), new Color(1f, 1f, 1f, 0.18f));
            }

            Color full = _weapon.Durability <= LowDurability ? new Color(1f, 0.32f, 0.25f) : new Color(0.95f, 0.72f, 0.38f);
            for (int i = 0; i < _weapon.Durability; i++)
            {
                DrawBox(new Rect(left + (i * Pip), top, Pip - 3f, Height), full);
            }
        }

        private static void DrawBox(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }

        private void DrawEnemyBar(EnemyActor enemy)
        {
            Vector3 screen = _camera.WorldToScreenPoint(enemy.transform.position + (Vector3.up * 1.9f));
            Health health = enemy.Brain.Health;
            var back = new Rect(screen.x - 32f, Screen.height - screen.y, 64f, 8f);
            DrawBox(new Rect(back.x - 22f, back.y - 19f, 108f, 28f), new Color(0f, 0f, 0f, 0.55f));
            DrawBox(
                new Rect(back.x + 1f, back.y + 1f, 62f * health.Current / health.Max, 6f),
                enemy.Brain.HitFlashRemaining > 0f ? Color.white : new Color(1f, 0.35f, 0.4f));
            GUI.Label(new Rect(back.x - 20f, back.y - 20f, 140f, 20f), $"{enemy.Brain.Phase} {health.Current}/{health.Max}");
        }
    }
}
