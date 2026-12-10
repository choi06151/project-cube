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
    /// <summary>상세 지면 안에서 기존 플레이어·무기·평원 적 전투를 실행한다.</summary>
    public sealed class IntegratedCombatController : MonoBehaviour, ISlotDetailExtension
    {
        // PROVISIONAL(확정 아님): 시험 전투의 체력·평지 크기·배치.
        private const int PlayerMaxHealth = 5;
        private const int StrikeFrame = 2;
        private const int DeflectLastFrame = 3;
        private const float PlayerRadius = 0.35f;
        // PROVISIONAL: offsets match the standalone combat test scene.
        private static readonly Vector3 PlayerStartOffset = Vector3.zero;
        private static readonly Vector3 SlimeStartOffset = new Vector3(1f, 0f, -1f).normalized * 5.3f;
        private static readonly Vector3 FlowerStartOffset = new Vector3(-1f, 0f, 1f).normalized * 7.2f;
        private static readonly Vector3 BranchStartOffset = new Vector3(-1f, 0f, -1f).normalized * 2f;
        private const float ArenaHalfExtent = 6f;
        private const int FlatSpotSize = 12;
        private const int PlayerId = 1;

        [SerializeField] private Texture2D _playerSheet;
        [SerializeField] private Texture2D _slimeSheet;
        [SerializeField] private Texture2D _slimeFlashSheet;
        [SerializeField] private Texture2D _flowerSheet;
        [SerializeField] private Texture2D _flowerFlashSheet;
        [SerializeField] private Texture2D _shadowTexture;
        [SerializeField] private Texture2D _arrowHeadTexture;
        [SerializeField] private Texture2D _arrowShaftTexture;
        [SerializeField] private Texture2D _seedTexture;
        [SerializeField] private Sprite _branchSprite;
        [SerializeField] private Texture2D _branchSwingSheet;
        [SerializeField] private Texture2D _swingArcTexture;

        private readonly MeleeStrike _strike = new();
        private readonly WeaponSlot _weapon = new();
        private readonly List<EnemyActor> _enemies = new();
        private readonly List<ProjectileView> _shots = new();
        private readonly List<ProjectileView> _knockedShots = new();

        private SlotExplorer _explorer;
        private DetailPlayer _player;
        private PlayerWeaponView _weaponView;
        private WeaponPickup _branch;
        private bool _branchInReach;

        /// <summary>모은 아이템 목록. 아이템을 먹는 코드가 <c>Items.Add(id)</c> 로 넣으면 좌측 누적 줄에 나타난다.</summary>
        public CUBE.Inventory.CollectedItems Items { get; } = new();
        private Vector3 _arenaCenter;
        private Health _playerHealth;
        private float _playerFlash;
        private float _breakMessage;
        private bool _wasSwinging;
        private int _hitsTaken;
        private int _shotsDeflected;

        /// <summary>에디터 씬 생성기가 통합 장면의 시각 에셋을 연결한다.</summary>
        public void ConfigureAssets(
            Texture2D playerSheet,
            Texture2D slimeSheet,
            Texture2D slimeFlashSheet,
            Texture2D flowerSheet,
            Texture2D flowerFlashSheet,
            Texture2D shadowTexture,
            Texture2D arrowHeadTexture,
            Texture2D arrowShaftTexture,
            Texture2D seedTexture,
            Sprite branchSprite,
            Texture2D branchSwingSheet,
            Texture2D swingArcTexture)
        {
            _playerSheet = playerSheet;
            _slimeSheet = slimeSheet;
            _slimeFlashSheet = slimeFlashSheet;
            _flowerSheet = flowerSheet;
            _flowerFlashSheet = flowerFlashSheet;
            _shadowTexture = shadowTexture;
            _arrowHeadTexture = arrowHeadTexture;
            _arrowShaftTexture = arrowShaftTexture;
            _seedTexture = seedTexture;
            _branchSprite = branchSprite;
            _branchSwingSheet = branchSwingSheet;
            _swingArcTexture = swingArcTexture;
        }

        public void EnterSlot(SlotExplorer explorer, Camera camera)
        {
            Enter(explorer, false);
        }

        /// <summary>모서리를 넘어 새 면으로 간다: 체력·무기·캐릭터 자리는 그대로, 적과 가지는 새 자리 둘레에 다시 놓는다.</summary>
        public void ChangeFace(SlotExplorer explorer, Camera camera)
        {
            // 경계 이동은 기존 SlotExplorer의 좌표계만 바뀐다. 전투 캐릭터를 다시 만들면 경계에서 팝 한다.
            if (_explorer != explorer)
            {
                Enter(explorer, _playerHealth != null);
            }
        }

        private void Enter(SlotExplorer explorer, bool keepState)
        {
            if (_explorer != null)
            {
                ExitSlot();
            }

            _explorer = explorer;
            _arenaCenter = keepState
                ? explorer.Focus
                : explorer.TryFindFlatSpot(FlatSpotSize, 48, out Vector3 flatSpot) ? flatSpot : explorer.Focus;

            if (!keepState)
            {
                Vector3 playerStart = _arenaCenter + PlayerStartOffset;
                if (!explorer.TrySetPosition(playerStart))
                {
                    playerStart = _arenaCenter;
                    explorer.TrySetPosition(playerStart);
                }
            }

            explorer.SetDefaultSpriteVisible(false);
            _player = new DetailPlayer(transform, _playerSheet);
            _player.Reset(explorer.Focus);
            _weaponView = _player.Body.transform.parent.gameObject.AddComponent<PlayerWeaponView>();
            _weaponView.Configure(_branchSwingSheet, _swingArcTexture, _playerSheet);
            _branch = new GameObject("BranchPickup").AddComponent<WeaponPickup>();
            _branch.transform.SetParent(transform, false);
            _branch.Configure(_branchSprite);
            _branch.transform.position = _arenaCenter + BranchStartOffset;

            CreateEnemy<SlimeActor>("PlainsSlime", _arenaCenter + SlimeStartOffset, _slimeSheet, _slimeFlashSheet, false, false);
            CreateEnemy<FlowerActor>("PlainsSeedFlower", _arenaCenter + FlowerStartOffset, _flowerSheet, _flowerFlashSheet, true, true);
            ResetCombat(keepState);
        }

        public void TickSlot(SlotExplorer explorer, Camera camera, float deltaTime)
        {
            if (_player == null)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
            {
                ResetCombat();
                return;
            }

            PlayerInput input = ReadInput(keyboard, Mouse.current, _player.Position);
            _player.Tick(input, deltaTime, explorer, camera);
            Vector3 position = _player.Position;
            var playerPosition = new CombatVector(position.x, position.z);

            if (keyboard != null && keyboard.fKey.wasPressedThisFrame)
            {
                TryPickUp();
            }

            bool swinging = _player.Motion.Action == PlayerAction.Attack;
            if (swinging && !_wasSwinging)
            {
                _weapon.BeginSwing();
            }

            _branchInReach = !_playerHealth.IsDead && _branch.Available && BranchDistance() <= WeaponSlot.PickUpDistance;
            _branch.SetHighlighted(_branchInReach);
            _wasSwinging = swinging;
            _breakMessage = Mathf.Max(0f, _breakMessage - deltaTime);
            ResolvePlayerStrike();
            UpdateShots(deltaTime, playerPosition);

            foreach (EnemyActor enemy in _enemies)
            {
                enemy.Brain.Tick(deltaTime, _playerHealth.IsDead ? null : playerPosition);
                enemy.Brain.Confine(new CombatVector(_arenaCenter.x, _arenaCenter.z), ArenaHalfExtent);
                if (enemy.Brain.TryTakeShot(out Projectile shot))
                {
                    _shots.Add(new ProjectileView(shot, enemy.ShotTexture, enemy.ShotShadowTexture, camera, _arenaCenter.y));
                }

                if (!_playerHealth.IsDead && enemy.Brain.TryHit(PlayerId, playerPosition, PlayerRadius))
                {
                    DamagePlayer();
                }

                enemy.Present(deltaTime);
            }

            _playerFlash = Mathf.Max(0f, _playerFlash - deltaTime);
            _player.Body.color = _playerHealth.IsDead ? Color.gray
                : _playerFlash > 0f ? new Color(1f, 0.35f, 0.35f)
                : Color.white;
            _weaponView.Render(_player.Motion, _player.Body, camera, _weapon.IsArmed);
        }

        public void ExitSlot()
        {
            if (_explorer == null)
            {
                return;
            }

            ClearShots(_shots);
            ClearShots(_knockedShots);
            foreach (EnemyActor enemy in _enemies)
            {
                Destroy(enemy.gameObject);
            }

            _enemies.Clear();
            if (_branch != null)
            {
                Destroy(_branch.gameObject);
            }

            if (_player != null)
            {
                _player.Dispose();
            }

            _explorer.SetDefaultSpriteVisible(true);
            _explorer = null;
            _player = null;
            _branch = null;
            _weaponView = null;
        }

        private void CreateEnemy<T>(string name, Vector3 position, Texture2D sheet, Texture2D flashSheet, bool walks, bool ranged)
            where T : EnemyActor
        {
            var root = new GameObject(name);
            root.transform.SetParent(transform, false);
            root.transform.position = position;
            var appearanceObject = new GameObject("Look2D");
            appearanceObject.transform.SetParent(root.transform, false);
            SpriteSheetAppearance appearance = appearanceObject.AddComponent<SpriteSheetAppearance>();
            appearance.Configure(sheet, flashSheet, _shadowTexture, _arrowHeadTexture, _arrowShaftTexture, walks);
            EnemyActor enemy = root.AddComponent<T>();
            enemy.Configure(appearance, ranged ? _seedTexture : null, ranged ? _shadowTexture : null);
            _enemies.Add(enemy);
        }

        private void ResetCombat(bool keepPlayerState = false)
        {
            if (_player == null)
            {
                return;
            }

            ClearShots(_shots);
            ClearShots(_knockedShots);
            _wasSwinging = false;
            _playerFlash = 0f;
            _breakMessage = 0f;
            if (!keepPlayerState)
            {
                _hitsTaken = 0;
                _shotsDeflected = 0;
                _weapon.Clear();
                _weaponView.Clear();
                _explorer.TrySetPosition(_arenaCenter + PlayerStartOffset);
                _playerHealth = new Health(PlayerMaxHealth);
            }

            _branch.transform.position = _arenaCenter + BranchStartOffset;
            _branch.Place();
            _player.Reset(_explorer.Focus);
            foreach (EnemyActor enemy in _enemies)
            {
                enemy.Respawn();
            }
        }

        private static PlayerInput ReadInput(Keyboard keyboard, Mouse mouse, Vector3 playerPosition)
        {
            var input = new PlayerInput();
            if (keyboard != null)
            {
                input.MoveX = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
                input.MoveY = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
                input.Run = keyboard.shiftKey.isPressed;
                input.Jump = keyboard.spaceKey.wasPressedThisFrame;
            }

            if (mouse == null)
            {
                return input;
            }

            input.Attack = mouse.leftButton.wasPressedThisFrame;
            input.Dash = mouse.rightButton.wasPressedThisFrame;
            if (input.Attack)
            {
                Ray ray = Camera.main.ScreenPointToRay(mouse.position.ReadValue());
                var ground = new Plane(Vector3.up, playerPosition);
                if (ground.Raycast(ray, out float distance))
                {
                    Vector3 toCursor = ray.GetPoint(distance) - playerPosition;
                    input.AimX = Vector3.Dot(toCursor, ViewBasis.Right(Camera.main));
                    input.AimY = Vector3.Dot(toCursor, ViewBasis.Up(Camera.main));
                }
            }

            return input;
        }

        // 화면 기준 방향을 지금 카메라가 보는 지면 방향으로 바꾼다(카메라가 돌아도 몸이 향한 쪽이 맞게).
        private static CombatVector FacingDirection(PlayerFacing facing)
        {
            Vector3 r = ViewBasis.Right(Camera.main);
            Vector3 u = ViewBasis.Up(Camera.main);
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
            bool swinging = !_playerHealth.IsDead && motion.Action == PlayerAction.Attack;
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
                    landed |= enemy.Brain.TakeDamage(weapon.Damage, origin);
                }
            }

            if (landed && _weapon.RegisterHit())
            {
                _breakMessage = 1.2f;
                _weaponView.Break();
            }
        }

        private void UpdateShots(float deltaTime, CombatVector playerPosition)
        {
            for (int i = _knockedShots.Count - 1; i >= 0; i--)
            {
                if (!_knockedShots[i].Fly(deltaTime))
                {
                    _knockedShots[i].Destroy();
                    _knockedShots.RemoveAt(i);
                }
            }

            PlayerMotion motion = _player.Motion;
            bool deflecting = !_playerHealth.IsDead && motion.Action == PlayerAction.Attack
                && motion.Frame >= StrikeFrame && motion.Frame <= DeflectLastFrame;
            CombatVector facing = FacingDirection(motion.Facing);
            Weapon weapon = _weapon.Current;
            for (int i = _shots.Count - 1; i >= 0; i--)
            {
                ProjectileView shot = _shots[i];
                shot.Projectile.Tick(deltaTime);
                if (deflecting && shot.Projectile.TryDeflect(playerPosition, facing, weapon.Range, weapon.HalfAngleDegrees))
                {
                    _shotsDeflected++;
                    if (_weapon.RegisterHit())
                    {
                        _breakMessage = 1.2f;
                        _weaponView.Break();
                    }

                    shot.Knock(facing);
                    _knockedShots.Add(shot);
                    _shots.RemoveAt(i);
                    continue;
                }

                if (!_playerHealth.IsDead && shot.Projectile.TryHit(playerPosition, PlayerRadius))
                {
                    DamagePlayer();
                }

                if (shot.Projectile.Expired)
                {
                    shot.Destroy();
                    _shots.RemoveAt(i);
                }
                else
                {
                    shot.Render();
                }
            }
        }

        private float BranchDistance()
        {
            Vector3 delta = _branch.transform.position - _player.Position;
            delta.y = 0f;
            return delta.magnitude;
        }

        private void TryPickUp()
        {
            if (!_playerHealth.IsDead && _branch.Available
                && _weapon.TryPickUp(Weapon.Branch, BranchDistance(), out _))
            {
                _branch.Take();
            }
        }

        private void DamagePlayer()
        {
            if (!_playerHealth.TryDamage(1))
            {
                return;
            }

            _hitsTaken++;
            _playerFlash = 0.25f;
            if (_playerHealth.IsDead)
            {
                _player.Enabled = false;
            }
        }

        private static void ClearShots(List<ProjectileView> shots)
        {
            foreach (ProjectileView shot in shots)
            {
                shot.Destroy();
            }

            shots.Clear();
        }

        private void OnGUI()
        {
            if (_playerHealth == null)
            {
                return;
            }

            HeartHud.Draw(_playerHealth.Current, _playerHealth.Max);
            ItemStackHud.Draw(Items);
            EquipSlotHud.Draw(
                _weapon.IsArmed && _weapon.Current == Weapon.Branch ? _branchSprite : null,
                _weapon.IsArmed && _weapon.Current.MaxDurability > 0 ? (float)_weapon.Durability / _weapon.Current.MaxDurability : -1f);
            float hud = HeartHud.Height;
            if (_branchInReach && _branch != null && _branch.Available)
            {
                InteractPrompt.Draw(Camera.main, _branch.transform.position, "F - 나뭇가지 장착");
            }

            // 디렉터 요청(2026-12-10): 좌측 안내·수치 글자는 지웠다. 쓰러졌을 때 R 안내만 남긴다.
            if (_playerHealth.IsDead)
            {
                GUI.Label(new Rect(18f, hud, 280f, 24f), "DOWN - press R");
            }

            if (_breakMessage > 0f)
            {
                GUI.Label(new Rect(Screen.width * 0.5f - 50f, Screen.height * 0.68f, 220f, 30f), "Branch broke!");
            }
        }
    }
}
