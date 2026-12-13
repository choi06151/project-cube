using System.Collections.Generic;
using CUBE.Combat;
using CUBE.Player;
using CUBE.PlayerView;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CUBE.CombatView
{
    /// <summary>
    /// 독립 전투 시험 장면의 진행자. 기존 <see cref="PlayerController"/> 는 그대로 두고, 그 뒤(LateUpdate)에
    /// ① 플레이어 타격 → ② 날아가는 발사체(휘두르면 쳐낸다) → ③ 적 진행·타격 순서로 판정한다. 같은 프레임에 처치하면 적의 공격은 나오지 않는다.
    /// 한 번 나간 발사체는 여기서 관리해 쏜 적이 죽어도 계속 날아간다.
    /// </summary>
    public sealed class CombatArena : MonoBehaviour
    {
        // PROVISIONAL(확정 아님): 플레이어 체력·타격 프레임은 시험값이다. 사거리·각도·피해는 Weapon 에 있다.
        private const int PlayerMaxHealth = 5;
        private const float PlayerRadius = 0.35f;
        private const int StrikeFrame = 2;
        // 발사체를 쳐내는 동안: 타격 프레임과 바로 다음 프레임(약 0.11초).
        private const int DeflectLastFrame = 3;
        private const float ArenaHalfExtent = 12f;
        private const float PlayerFlashSeconds = 0.25f;
        private const int PlayerId = 1;
        private const int LowDurability = 2;
        private const float BreakMessageSeconds = 1.2f;
        private const float SpriteDepthLift = 0.4f;

        [SerializeField] private PlayerController _player;
        [SerializeField] private Camera _camera;
        [SerializeField] private EnemyActor[] _enemies;
        [SerializeField] private WeaponPickup _branch;
        [SerializeField] private PlayerWeaponView _weaponView;

        private readonly MeleeStrike _strike = new();
        private readonly WeaponSlot _weapon = new();
        private readonly List<ProjectileView> _shots = new();
        private readonly List<ProjectileView> _knocked = new();
        private SpriteRenderer _playerSprite;
        private Vector3 _playerStart;
        private float _playerFlash;
        private int _swing;
        private float _breakMessage;

        /// <summary>플레이어 체력.</summary>
        public Health PlayerHealth { get; private set; }

        /// <summary>시작한 뒤 플레이어가 맞은 횟수.</summary>
        public int HitsTaken { get; private set; }

        /// <summary>지금 날아가는 발사체 수.</summary>
        public int ShotsInFlight => _shots.Count;

        /// <summary>시작한 뒤 플레이어가 쳐낸 발사체 수.</summary>
        public int ShotsDeflected { get; private set; }

        /// <summary>들고 있는 주무기.</summary>
        public Weapon CurrentWeapon => _weapon.Current;

        /// <summary>들고 있는 주무기의 남은 내구도(맨손은 0).</summary>
        public int WeaponDurability => _weapon.Durability;

        private void Start()
        {
            _playerStart = _player.transform.position;
            _playerSprite = _player.GetComponentInChildren<SpriteRenderer>();
            ResetArena();
        }

        private void LateUpdate()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
            {
                ResetArena();
                return;
            }

            float deltaTime = Time.deltaTime;
            KeepPlayerInside();
            if (keyboard != null && keyboard.eKey.wasPressedThisFrame)
            {
                TryPickUp();
            }

            bool swinging = _player.Motion.Action == PlayerAction.Attack;
            if (swinging && _player.Motion.AttackCount != _swing)
            {
                _weapon.BeginSwing();
            }

            _swing = swinging ? _player.Motion.AttackCount : 0;

            _breakMessage = Mathf.Max(0f, _breakMessage - deltaTime);
            ResolvePlayerStrike();

            Vector3 position = _player.transform.position;
            var playerPosition = new CombatVector(position.x, position.z);
            UpdateShots(deltaTime, playerPosition);
            foreach (EnemyActor enemy in _enemies)
            {
                enemy.Brain.Tick(deltaTime, PlayerHealth.IsDead ? null : playerPosition);
                enemy.Brain.Confine(ArenaHalfExtent);
                while (enemy.Brain.TryTakeShot(out Projectile shot))
                {
                    _shots.Add(new ProjectileView(shot, enemy.ShotTexture, enemy.ShotShadowTexture, _camera));
                }

                if (!PlayerHealth.IsDead && enemy.Brain.TryHit(PlayerId, playerPosition, PlayerRadius))
                {
                    DamagePlayer();
                }

                enemy.Present(deltaTime);
            }

            // PlayerController 는 스프라이트를 카메라 쪽으로 1.5m 당겨, 앞에 선 적까지 가린다.
            // 발이 바닥에 묻히지 않을 만큼만 당겨 이 장면에서는 앞뒤가 맞게 그린다(직교 카메라라 화면 위치는 같다).
            _playerSprite.sortingOrder = GroundSorting.Order(_player.transform.position, _camera);
            _playerSprite.transform.position =
                _player.transform.position + _camera.transform.rotation * (Vector3.back * SpriteDepthLift);

            _playerFlash = Mathf.Max(0f, _playerFlash - deltaTime);
            _playerSprite.color = PlayerHealth.IsDead ? Color.gray
                : _playerFlash > 0f ? new Color(1f, 0.35f, 0.35f)
                : Color.white;
            _weaponView.Render(_player.Motion, _playerSprite, _camera, _weapon.IsArmed ? _weapon.Current : null);
        }

        /// <summary>플레이어와 적을 처음 상태로 되돌린다.</summary>
        public void ResetArena()
        {
            PlayerHealth = new Health(PlayerMaxHealth);
            HitsTaken = 0;
            _playerFlash = 0f;
            _player.transform.position = _playerStart;
            _player.enabled = true;
            _player.Simulate(default, 0f);
            _playerSprite.color = Color.white;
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
            ShotsDeflected = 0;
            _weapon.Clear();
            _swing = 0;
            _breakMessage = 0f;
            _weaponView.Clear();
            _branch.Place();
            foreach (EnemyActor enemy in _enemies)
            {
                enemy.Respawn();
            }
        }

        private static CombatVector FacingDirection(PlayerFacing facing)
        {
            // 화면 기준 4방향을 아이소메트릭 지면 좌표로 바꾼다(PlayerController 의 화면 축과 같다).
            const float Diagonal = 0.70710677f;
            var right = new CombatVector(Diagonal, -Diagonal);
            var up = new CombatVector(Diagonal, Diagonal);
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

            Vector3 position = _player.transform.position;
            var origin = new CombatVector(position.x, position.z);
            CombatVector facing = FacingDirection(motion.Facing);
            // 첫 대상에서 부러져도 이번 휘두름의 판정은 들고 있던 무기로 끝낸다.
            Weapon weapon = _weapon.Current;
            bool landed = false;
            foreach (EnemyActor enemy in _enemies)
            {
                if (MeleeStrike.InArc(origin, facing, weapon.Range, weapon.HalfAngleDegrees, enemy.Brain.Position, enemy.BodyRadius))
                {
                    landed |= enemy.Brain.TakeDamage(weapon.Damage, origin);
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
            Vector3 offset = _branch.transform.position - _player.transform.position;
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
                _player.enabled = false;
            }
        }

        private void KeepPlayerInside()
        {
            Vector3 position = _player.transform.position;
            var clamped = new Vector3(
                Mathf.Clamp(position.x, -ArenaHalfExtent, ArenaHalfExtent),
                position.y,
                Mathf.Clamp(position.z, -ArenaHalfExtent, ArenaHalfExtent));
            _player.transform.position = clamped;
            _camera.transform.position += clamped - position;
        }

        private void OnGUI()
        {
            if (PlayerHealth == null)
            {
                return;
            }

            // 밝은 바닥 위에서도 읽히게 어두운 바탕을 깐다. 첫 줄은 PlayerController 의 안내다.
            if (_branch.Available && DistanceToBranch() <= WeaponSlot.PickUpDistance)
            {
                _branch.SetHighlighted(true);
                InteractPrompt.Draw(_camera, _branch.transform.position, "E - 나뭇가지 장착");
            }
            else
            {
                _branch.SetHighlighted(false);
            }

            DrawDurability();
            HeartHud.Draw(PlayerHealth.Current, PlayerHealth.Max);
            float hud = HeartHud.Height;
            DrawBox(new Rect(4f, 30f + hud, 720f, PlayerHealth.IsDead ? 48f : 24f), new Color(0f, 0f, 0f, 0.55f));
            GUI.Label(new Rect(10f, 30f + hud, 700f, 24f),
                $"Player HP {PlayerHealth.Current}/{PlayerHealth.Max}   hits taken {HitsTaken}   seeds knocked {ShotsDeflected}   weapon {_weapon.Current.Name}{(_weapon.IsArmed ? $" {_weapon.Durability}/{_weapon.Current.MaxDurability}" : string.Empty)}   R reset   V 2D/3D");
            if (PlayerHealth.IsDead)
            {
                GUI.Label(new Rect(10f, 52f + hud, 300f, 24f), "DOWN - press R");
            }

            foreach (EnemyActor enemy in _enemies)
            {
                if (enemy.Brain.Phase != EnemyPhase.Dead || enemy.Brain.PhaseTime < 0.5f)
                {
                    DrawEnemyBar(enemy);
                }
            }
        }

        // 발밑의 칸 수가 남은 내구도다. 얼마 안 남으면 빨갛게 바뀐다.
        private void DrawDurability()
        {
            Vector3 screen = _camera.WorldToScreenPoint(_player.transform.position);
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
            float left = screen.x - max * Pip * 0.5f;
            DrawBox(new Rect(left - 3f, top - 3f, max * Pip + 3f, Height + 6f), new Color(0f, 0f, 0f, 0.75f));
            for (int i = 0; i < max; i++)
            {
                DrawBox(new Rect(left + i * Pip, top, Pip - 3f, Height), new Color(1f, 1f, 1f, 0.18f));
            }

            Color full = _weapon.Durability <= LowDurability ? new Color(1f, 0.32f, 0.25f) : new Color(0.95f, 0.72f, 0.38f);
            for (int i = 0; i < _weapon.Durability; i++)
            {
                DrawBox(new Rect(left + i * Pip, top, Pip - 3f, Height), full);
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
            Vector3 screen = _camera.WorldToScreenPoint(enemy.transform.position + Vector3.up * 1.9f);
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
