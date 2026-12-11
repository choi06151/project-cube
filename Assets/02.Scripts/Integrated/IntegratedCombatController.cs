using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Loot;
using CUBE.Player;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;
using UnityEngine.InputSystem;
using PlayerInput = CUBE.Player.PlayerInput;

namespace CUBE.Integrated
{
    /// <summary>
    /// 3군계 전체 플레이 루프 진행자.
    /// 탐험 적(<see cref="BiomeEnemyField"/>), 주무기 픽업(<see cref="WorldPickupField"/>), 보물상자(<see cref="ChestField"/>),
    /// 누적 아이템 효과(<see cref="ItemEffectEngine"/>), 선택 중간보스(<see cref="MinibossEncounterView"/>),
    /// 지하 코어 입구·최종 보스('여섯잎 심장', <see cref="CoreBossArenaView"/>)를 한 흐름으로 조합한다.
    /// </summary>
    public sealed class IntegratedCombatController : MonoBehaviour, ISlotDetailExtension
    {
        // PROVISIONAL(확정 아님): 기본 체력·전투 판정 프레임·반지름.
        private const int PlayerMaxHealth = PlayerStats.DefaultMaxHealth;
        private const int StrikeFrame = 2;
        private const int DeflectLastFrame = 3;
        private const float PlayerRadius = 0.35f;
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
        private readonly List<ProjectileView> _enemyShots = new();
        private readonly List<ProjectileView> _knockedShots = new();
        private readonly List<PlayerProjectileView> _playerShots = new();

        private readonly BiomeEnemyField _enemyField = new();
        private readonly WorldPickupField _pickupField = new();
        private readonly ChestField _chests = new();
        private readonly MinibossEncounterView _miniboss = new();
        private readonly CoreBossArenaView _coreArena = new();
        private readonly SignatureBuildingView _signatureBuildings = new();
        private readonly GroundGimmickView _gimmicks = new();
        private readonly List<Vector3> _actorPositions = new();
        private bool _strikeHandled;
        private readonly CaveExplorationView _caveExploration = new();

        private WorldSelectView _worldView;
        private SlotExplorer _explorer;
        private DetailPlayer _player;
        private PlayerWeaponView _weaponView;
        // 외형 후보 시트(탐험가 후보 전환). null 이면 장면에 연결된 원래 시트를 쓴다. 다시 진입해 플레이어를 새로 만들 때도 유지한다.
        private Texture2D _appearanceOverride;
        private ItemEffectEngine _itemEffects;
        private IReadOnlyList<ChestSpot> _chestPlan;
        private IReadOnlyList<WeaponSpawnSpot> _weaponPlan;
        private CoreEntrancePlan _coreEntrancePlan;
        private SignatureBuildingPlan _buildingPlan;
        private CaveRoomThemePlan _caveThemePlan;
        private Texture2D _chestSheet;
        private ChestOpener _opener;
        private int _runSeed;
        private ChestActor _revealChest;
        private string _revealName = string.Empty;
        private float _bannerTimer;
        private string _bannerText = string.Empty;
        private float _playerWetRemaining;
        private readonly BurnAccumulator _burn = new();

        /// <summary>이번 판에 모은 누적 아이템 목록.</summary>
        public CUBE.Inventory.CollectedItems Items { get; } = new();

        private Health _playerHealth;
        private float _playerFlash;
        private float _breakMessage;
        private bool _wasSwinging;
        private Vector3 _worldAimDirection = Vector3.forward;

        /// <summary>장면에 연결된 원래 플레이어 시트(탐험가 후보 전환 뒤 복원에 쓴다).</summary>
        public Texture2D OriginalPlayerSheet => _playerSheet;

        /// <summary>플레이어 외형(시트)만 바꾼다. null 이면 원래 시트로 복원한다. 이동·타격 범위 계산은 그대로다.</summary>
        public void SetPlayerAppearance(Texture2D sheet)
        {
            _appearanceOverride = sheet;
            Texture2D shown = sheet != null ? sheet : _playerSheet;
            _player?.SetSheet(shown);
            _weaponView?.SetPlayerSheet(shown);
        }

        /// <summary>큰 블록 시험 프리셋이 이동 속도 배율을 정한다(기본 1). 규칙에는 쓰이지 않는다. PROVISIONAL(확정 아님).</summary>
        public void SetPreviewSpeedScale(float scale)
        {
            if (_player != null)
            {
                _player.PreviewSpeedScale = scale;
            }
        }

        /// <summary>
        /// 시안 전환으로 지형 읽는 높이가 달라진 뒤 플레이어·적·바닥 무기·상자를 새 땅에 다시 앉힌다(체력·장비·모은 아이템은 그대로).
        /// </summary>
        public void ReseatOnTerrainChange()
        {
            if (_explorer == null || _player == null)
            {
                return;
            }

            _explorer.RestandAfterTerrainChange();
            _player.Reset(_explorer.Focus);
            RefreshFaceContent(_explorer, placeStarters: true);
        }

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
            Enter(explorer, keepState: false);
        }

        public void ChangeFace(SlotExplorer explorer, Camera camera)
        {
            if (_explorer != explorer)
            {
                Enter(explorer, keepState: _playerHealth != null);
                return;
            }

            RefreshFaceContent(explorer, placeStarters: false);
        }

        public void TickSlot(SlotExplorer explorer, Camera camera, float deltaTime)
        {
            if (_player == null || _playerHealth == null)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            GameRun run = _worldView != null ? _worldView.Run : null;
            if (run != null && (run.Phase == RunPhase.Victory || run.Phase == RunPhase.Defeat))
            {
                if (keyboard != null && keyboard.enterKey.wasPressedThisFrame)
                {
                    TriggerNewGame();
                }

                return;
            }

            // 개발·디렉터 빠른 확인용: F8 로 최종 코어 보스전 즉시 진입, F9 로 새 게임.
            if (keyboard != null && keyboard.f8Key.wasPressedThisFrame && !_coreArena.IsInBossArena)
            {
                StartCoreBossBattle();
                return;
            }

            if (keyboard != null && keyboard.f9Key.wasPressedThisFrame)
            {
                TriggerNewGame();
                return;
            }

            _bannerTimer = Mathf.Max(0f, _bannerTimer - deltaTime);
            _breakMessage = Mathf.Max(0f, _breakMessage - deltaTime);
            _playerFlash = Mathf.Max(0f, _playerFlash - deltaTime);

            Vector3 surfaceNormal = _coreArena.IsInBossArena ? Vector3.up : explorer.SurfaceNormal;
            PlayerInput input = ReadInput(keyboard, Mouse.current, _player.Position, surfaceNormal, camera, out Vector3 worldAimDir);
            if (worldAimDir.sqrMagnitude > 0.0001f)
            {
                _worldAimDirection = worldAimDir;
                _player.SetAimDirection(_worldAimDirection);
            }

            bool isMoving = Mathf.Abs(input.MoveX) > 0.01f || Mathf.Abs(input.MoveY) > 0.01f;
            bool isWind = !_coreArena.IsInBossArena && explorer.StandingWeather == WeatherKind.WindStorm && !explorer.IsUnderRoof;
            _itemEffects.TickMovement(deltaTime, isMoving, isWind);
            _player.MoveSpeedMultiplier = _itemEffects.CurrentStats.MoveSpeed;

            if (_coreArena.IsInBossArena)
            {
                TickCoreBossMode(input, keyboard, camera, deltaTime);
            }
            else
            {
                TickExplorationMode(explorer, input, keyboard, camera, deltaTime);
            }

            bool isWet = _playerWetRemaining > 0f;
            _player.SetStatusIndicators(_itemEffects.ShieldLayers > 0, isWet);
            _player.Body.color = _playerHealth.IsDead ? Color.gray
                : _playerFlash > 0f ? new Color(1f, 0.35f, 0.35f)
                : _player.GroundEffect.BurnPerSecond > 0f ? new Color(1f, 0.55f + (0.15f * Mathf.Sin(Time.time * 18f)), 0.4f)
                : Color.white;
            _weaponView.Render(_player.Motion, _player.Body, camera, _weapon.IsArmed && _weapon.Current.Id == "W002");
        }

        public void ExitSlot()
        {
            if (_worldView != null && _worldView.WeatherFx != null)
            {
                _worldView.WeatherFx.LightningStruck -= OnLightningStruck;
            }

            if (_worldView != null)
            {
                _worldView.ExternalArenaActive = false;
            }

            ClearEnemyShots(_enemyShots);
            ClearEnemyShots(_knockedShots);
            ClearPlayerShots();
            _enemyField.ClearFace();
            _pickupField.ClearFace();
            _chests.Clear();
            _miniboss.ClearFace();
            _coreArena.ClearGates();
            _coreArena.EndArena();
            _signatureBuildings.ClearFace();
            _gimmicks.ClearFace();
            _caveExploration.ClearFace();
            _revealChest = null;

            if (_player != null)
            {
                _player.Dispose();
                _player = null;
            }

            if (_explorer != null)
            {
                _explorer.SetDefaultSpriteVisible(true);
                _explorer = null;
            }

            _weaponView = null;
        }

        private void Enter(SlotExplorer explorer, bool keepState)
        {
            if (_explorer != null)
            {
                ExitSlot();
            }

            _worldView = GetComponent<WorldSelectView>();
            _explorer = explorer;
            _enemyField.ConfigureTextures(_shadowTexture, _arrowHeadTexture, _arrowShaftTexture, _seedTexture);
            _itemEffects ??= new ItemEffectEngine(Items);

            bool isNewSeedRun = _opener == null || _runSeed != explorer.Seed || !keepState;
            if (isNewSeedRun)
            {
                _runSeed = explorer.Seed;
                Items.Clear();
                _itemEffects.ResetRun();
                _enemyField.ResetRun();
                _pickupField.ResetRun();
                _miniboss.ResetRun();
                _weapon.Clear();
                _playerHealth = new Health(PlayerMaxHealth);
                _playerWetRemaining = 0f;

                _opener = new ChestOpener(ThreeBiomeCatalogData.Catalog, _runSeed, Items);
                _chestPlan = ChestPlanner.Plan(explorer.Terrain, explorer.Biomes);
                _weaponPlan = WeaponSpawnPlanner.Plan(explorer.Terrain, explorer.Biomes);
                _coreEntrancePlan = CoreEntrancePlan.ForTerrain(explorer.Terrain);
                _buildingPlan = _worldView != null && _worldView.Buildings != null
                    ? _worldView.Buildings
                    : SignatureBuildingPlan.ForTerrain(explorer.Terrain, explorer.Biomes);
                _caveThemePlan = CaveRoomThemePlan.ForTerrain(explorer.Terrain, _coreEntrancePlan);
            }

            Vector3 startSpot = keepState
                ? explorer.Focus
                : explorer.TryFindFlatSpot(FlatSpotSize, 48, out Vector3 flatSpot) ? flatSpot : explorer.Focus;
            if (!keepState && !explorer.TrySetPosition(startSpot))
            {
                explorer.TrySetPosition(explorer.Focus);
            }

            explorer.SetDefaultSpriteVisible(false);
            Texture2D bodySheet = _appearanceOverride != null ? _appearanceOverride : _playerSheet;
            _player = new DetailPlayer(transform, bodySheet);
            _player.Reset(explorer.Focus);
            _weaponView = _player.Body.transform.parent.gameObject.AddComponent<PlayerWeaponView>();
            _weaponView.Configure(_branchSwingSheet, _swingArcTexture, bodySheet);

            if (_worldView != null && _worldView.WeatherFx != null)
            {
                _worldView.WeatherFx.LightningStruck += OnLightningStruck;
            }

            _chestSheet = Resources.Load<Texture2D>("Chest/chest_grass") ?? Resources.Load<Texture2D>("Chest/grass");
            RefreshFaceContent(explorer, placeStarters: isNewSeedRun);
        }

        private void RefreshFaceContent(SlotExplorer explorer, bool placeStarters)
        {
            _enemyField.EnterFace(explorer, transform);
            _pickupField.EnterFace(explorer, transform, _weaponPlan, _branchSprite, explorer.Focus, placeStarters);
            if (_chestSheet != null && _chestPlan != null && _opener != null)
            {
                _chests.Enter(explorer, transform, _chestSheet, _chestPlan, _opener);
            }

            _miniboss.EnterFace(explorer, transform);
            _coreArena.EnterFace(explorer, transform, _coreEntrancePlan);
            _signatureBuildings.EnterFace(explorer, transform, _buildingPlan);
            _gimmicks.EnterFace(transform);
            _caveExploration.EnterFace(explorer, transform, _caveThemePlan);
        }

        private void TickExplorationMode(SlotExplorer explorer, PlayerInput input, Keyboard keyboard, Camera camera, float deltaTime)
        {
            explorer.SyncWeatherVisuals();
            _player.SetGroundContext(explorer.StandingZone, explorer.StandingWeather);
            _player.ExternalPush = _gimmicks.PushAt(_player.Position);
            _player.Tick(input, deltaTime, explorer, camera);
            GroundEffect ground = _player.GroundEffect;
            int burnHearts = _burn.Tick(_playerHealth.IsDead ? 0f : ground.BurnPerSecond, deltaTime);
            if (burnHearts > 0)
            {
                ApplyDirectDamage(burnHearts);
            }

            if (ground.Wet)
            {
                _playerWetRemaining = Mathf.Max(_playerWetRemaining, 3.0f);
            }

            TickGroundGimmicks(explorer, ground, deltaTime);
            int rawFall = _player.TakeFallDamage();
            if (rawFall > 0)
            {
                int fallDamage = _itemEffects.AdjustFallDamage(rawFall);
                if (fallDamage > 0)
                {
                    ApplyDirectDamage(fallDamage);
                }
            }

            bool rainExposed = _worldView != null && _worldView.WeatherFx != null && _worldView.WeatherFx.IsExposedToRain
                && !ground.RainBlocked;
            if (rainExposed)
            {
                _playerWetRemaining = 3.0f;
            }
            else
            {
                _playerWetRemaining = Mathf.Max(0f, _playerWetRemaining - deltaTime);
            }

            Vector3 pos = _player.Position;
            var playerPos2D = new CombatVector(pos.x, pos.z);

            if (keyboard != null && keyboard.fKey.wasPressedThisFrame && !_playerHealth.IsDead)
            {
                HandleInteractKey();
            }

            _pickupField.Tick(pos, _playerHealth.IsDead);
            _chests.Tick(deltaTime, camera, pos, _playerHealth.IsDead);
            _enemyField.Tick(deltaTime, pos, rainExposed);
            _miniboss.Tick(deltaTime, camera, pos, _playerHealth.IsDead, () => DamagePlayerFromAttacker(1, -1, default));
            _coreArena.TickGates(pos, camera, _playerHealth.IsDead);
            _signatureBuildings.Tick(pos, deltaTime);
            _caveExploration.Tick(pos);

            HandlePlayerAttack(camera, pos, playerPos2D);
            UpdatePlayerProjectiles(deltaTime, pos, playerPos2D, inBossArena: false);
            UpdateEnemyShots(deltaTime, playerPos2D, camera);
            TickFieldEnemies(deltaTime, playerPos2D, camera);
        }

        private void TickCoreBossMode(PlayerInput input, Keyboard keyboard, Camera camera, float deltaTime)
        {
            _player.TickFlatArena(input, deltaTime, camera, _coreArena.ClampPlayerToArena);
            Vector3 pos = _player.Position;
            var playerPos2D = new CombatVector(pos.x, pos.z);

            _coreArena.TickArena(deltaTime, camera, pos, _playerHealth.IsDead, () => DamagePlayerFromAttacker(1, -1, default));
            HandlePlayerAttack(camera, pos, playerPos2D);
            UpdatePlayerProjectiles(deltaTime, pos, playerPos2D, inBossArena: true);

            if (_coreArena.Encounter != null && _coreArena.Encounter.IsDefeated && _worldView != null)
            {
                _worldView.Run.TryCompleteVictory();
            }
        }

        private void HandleInteractKey()
        {
            if (_coreArena.ReachableGate != null)
            {
                StartCoreBossBattle();
                return;
            }

            if (_miniboss.ReachableAltar != null && _miniboss.TrySummonReachable())
            {
                ShowBanner($"{_miniboss.ActiveEncounter.Brain.DisplayName} 출현!");
                return;
            }

            if (_pickupField.Reachable != null)
            {
                WorldPickupField.PickupEntry entry = _pickupField.Reachable;
                Vector3 delta = entry.Ground - _player.Position;
                delta.y = 0f;
                if (_weapon.TryPickUp(entry.Weapon, delta.magnitude, entry.Durability, out Weapon dropped, out int droppedDurability))
                {
                    _pickupField.MarkTaken(entry);
                    if (dropped != null)
                    {
                        _pickupField.DropWeapon(dropped, droppedDurability, _player.Position);
                    }

                    ShowBanner($"{entry.Weapon.DisplayName} 장착");
                    return;
                }
            }

            if (_chests.Reachable != null)
            {
                TryOpenChest();
            }
        }

        private void StartCoreBossBattle()
        {
            if (_worldView == null || _explorer == null)
            {
                return;
            }

            if (!_worldView.Run.TryEnterCoreBoss())
            {
                return;
            }

            BiomeKind[] sixFaces = _explorer.Biomes != null
                ? _explorer.Biomes.CoreAdjacentBiomes(_explorer.Placement)
                : new[] { BiomeKind.Grass, BiomeKind.Forest, BiomeKind.Snow, BiomeKind.Grass, BiomeKind.Forest, BiomeKind.Snow };

            _worldView.ExternalArenaActive = true;
            _explorer.Visible = false;
            _worldView.WeatherFx?.SetVisible(false);
            ClearEnemyShots(_enemyShots);
            ClearEnemyShots(_knockedShots);
            ClearPlayerShots();

            _coreArena.BeginCoreBoss(sixFaces, _runSeed, transform);
            _player.Reset(_coreArena.ArenaPlayerStart);
            ShowBanner("최종 코어 보스 — 여섯잎 심장!");
        }

        private void HandlePlayerAttack(Camera camera, Vector3 pos, CombatVector playerPos2D)
        {
            PlayerMotion motion = _player.Motion;
            bool swinging = !_playerHealth.IsDead && motion.Action == PlayerAction.Attack;
            if (swinging && !_wasSwinging)
            {
                _weapon.BeginSwing();
            }

            _wasSwinging = swinging;
            if (!_strike.Update(swinging, motion.Frame, StrikeFrame))
            {
                return;
            }

            CombatVector facing = AimOrFacingDirection(motion.Facing, camera);
            Weapon current = _weapon.Current;
            if (current.AttackKind == WeaponAttackKind.Throw)
            {
                if (_weapon.TryConsumeThrow(out Weapon thrown, out int gen))
                {
                    int dmg = thrown.Damage + _itemEffects.CurrentStats.AttackPower;
                    int innatePierce = thrown.EffectKind == WeaponEffectKind.Pierce ? 2 : 0;
                    var proj = new PlayerProjectile(
                        thrown,
                        playerPos2D,
                        facing,
                        dmg,
                        _itemEffects.ExtraThrowBounces(),
                        _itemEffects.ExtraThrowPierces() + innatePierce,
                        gen);
                    _playerShots.Add(new PlayerProjectileView(proj, transform, pos.y));
                }

                return;
            }

            ResolveMeleeAttack(current, pos, playerPos2D, facing);
        }

        private void ResolveMeleeAttack(Weapon weapon, Vector3 worldOrigin, CombatVector origin, CombatVector facing)
        {
            bool landed = false;
            int baseDamage = weapon.Damage + _itemEffects.CurrentStats.AttackPower;

            if (_coreArena.IsInBossArena)
            {
                Vector3 strikePoint = worldOrigin + new Vector3(facing.X, 0f, facing.Z) * (weapon.Range * 0.7f);
                if (_coreArena.TryDamageHeart(strikePoint, weapon.Range * 0.6f, baseDamage))
                {
                    landed = true;
                }
            }
            else
            {
                foreach (BiomeEnemyField.SpawnEntry entry in _enemyField.Entries)
                {
                    if (entry.Actor == null || entry.Actor.Brain.Health.IsDead)
                    {
                        continue;
                    }

                    if (!MeleeStrike.InArc(origin, facing, weapon.Range, weapon.HalfAngleDegrees, entry.Actor.Brain.Position, entry.Actor.BodyRadius))
                    {
                        continue;
                    }

                    bool wasStaggered = entry.Actor.Brain.Status.IsStaggered;
                    int enemyId = entry.Id.GetHashCode();
                    MeleeItemBonus bonus = _itemEffects.EvaluateMeleeHit(wasStaggered, enemyId);
                    if (entry.Actor.Brain.TakeDamage(baseDamage + bonus.ExtraDamage, origin))
                    {
                        landed = true;
                        ApplyMeleeEffectsToEnemy(weapon, bonus, entry.Actor.Brain, origin, facing);
                        _enemyField.NotifyDamaged(entry);
                        if (bonus.HealAmount > 0)
                        {
                            _playerHealth.TryHeal(bonus.HealAmount);
                        }
                    }
                }

                CombatVector strikeCenter = origin + (facing * (weapon.Range * 0.7f));
                if (_miniboss.TryDamageActive(strikeCenter, weapon.Range * 0.65f, baseDamage, out BiomeKind defeatedBiome))
                {
                    landed = true;
                    if (_miniboss.ActiveEncounter == null)
                    {
                        GrantMinibossReward(defeatedBiome);
                    }
                }
            }

            if (landed && _weapon.RegisterHit())
            {
                _breakMessage = 1.2f;
                _weaponView.Break();
            }
        }

        private static void ApplyMeleeEffectsToEnemy(Weapon weapon, MeleeItemBonus bonus, EnemyBrain brain, CombatVector origin, CombatVector facing)
        {
            CombatVector away = (brain.Position - origin).Normalized;
            if (away.Length < 0.01f)
            {
                away = facing;
            }

            if (weapon.EffectKind == WeaponEffectKind.Knockback)
            {
                brain.ApplyPush(away * weapon.EffectStrength);
            }
            else if (weapon.EffectKind == WeaponEffectKind.SidePush)
            {
                var side = new CombatVector(-facing.Z, facing.X);
                brain.ApplyPush(side * weapon.EffectStrength);
            }
            else if (weapon.EffectKind == WeaponEffectKind.Pull)
            {
                brain.ApplyPush(away * (-weapon.EffectStrength));
            }
            else if (weapon.EffectKind == WeaponEffectKind.Stagger || weapon.EffectKind == WeaponEffectKind.RippleStagger)
            {
                brain.Status.ApplyStagger(weapon.EffectStrength);
            }
            else if (weapon.EffectKind == WeaponEffectKind.Root)
            {
                brain.Status.ApplyRoot(weapon.EffectStrength);
            }
            else if (weapon.EffectKind == WeaponEffectKind.RippleSlow)
            {
                brain.Status.ApplySlow(weapon.EffectStrength);
            }

            if (bonus.ExtraKnockback > 0f)
            {
                brain.ApplyPush(away * bonus.ExtraKnockback);
            }

            if (bonus.RootSeconds > 0f)
            {
                brain.Status.ApplyRoot(bonus.RootSeconds);
            }
        }

        private void UpdatePlayerProjectiles(float deltaTime, Vector3 ownerWorld, CombatVector owner2D, bool inBossArena)
        {
            CombatVector wind = default;
            if (!inBossArena && _itemEffects.UsesWindCurve() && _worldView != null && _worldView.WeatherFx != null)
            {
                Vector3 w = _worldView.WeatherFx.CurrentWindDirection;
                wind = new CombatVector(w.x, w.z) * 2.5f;
            }

            for (int i = _playerShots.Count - 1; i >= 0; i--)
            {
                PlayerProjectileView view = _playerShots[i];
                PlayerProjectile proj = view.Projectile;
                proj.Tick(deltaTime, owner2D, wind);
                view.Sync(ownerWorld, deltaTime);

                if (proj.Alive)
                {
                    if (inBossArena)
                    {
                        Vector3 hitWorld = new(proj.Position.X, ownerWorld.y, proj.Position.Z);
                        if (_coreArena.TryDamageHeart(hitWorld, proj.Radius + 0.4f, proj.Damage))
                        {
                            proj.TryRegisterTargetHit(9999);
                        }
                    }
                    else
                    {
                        ResolveProjectileFieldHits(proj, ownerWorld.y);
                    }
                }

                if (!proj.Alive)
                {
                    if (proj.ReturnedToOwner)
                    {
                        _weapon.CompleteReturn(proj.ThrowGeneration);
                    }

                    if (!proj.IsShard && (proj.Weapon.EffectKind == WeaponEffectKind.WetSplash))
                    {
                        ApplyWetSplash(proj.Position, proj.Weapon.EffectRadius, proj.Weapon.EffectStrength);
                    }

                    if (!proj.IsShard && (proj.Weapon.EffectKind == WeaponEffectKind.RicochetShards || proj.Weapon.EffectKind == WeaponEffectKind.Shards || _itemEffects.ThrowImpactShardCount() > 0))
                    {
                        SpawnShards(proj.Weapon, proj.Position, ownerWorld.y);
                    }

                    view.Destroy();
                    _playerShots.RemoveAt(i);
                }
            }
        }

        private void ResolveProjectileFieldHits(PlayerProjectile proj, float groundY)
        {
            foreach (BiomeEnemyField.SpawnEntry entry in _enemyField.Entries)
            {
                if (entry.Actor == null || entry.Actor.Brain.Health.IsDead)
                {
                    continue;
                }

                float dist = (entry.Actor.Brain.Position - proj.Position).Length;
                if (dist > entry.Actor.BodyRadius + proj.Radius)
                {
                    continue;
                }

                if (!proj.TryRegisterTargetHit(entry.Id.GetHashCode()))
                {
                    continue;
                }

                if (entry.Actor.Brain.TakeDamage(proj.Damage, proj.Position))
                {
                    if (proj.Weapon.EffectKind == WeaponEffectKind.Slow)
                    {
                        entry.Actor.Brain.Status.ApplySlow(proj.Weapon.EffectStrength);
                    }
                    else if (proj.Weapon.EffectKind == WeaponEffectKind.WetSplash)
                    {
                        entry.Actor.Brain.Status.ApplyWet(proj.Weapon.EffectStrength);
                    }
                    else if (proj.Weapon.EffectKind == WeaponEffectKind.Root)
                    {
                        entry.Actor.Brain.Status.ApplyRoot(proj.Weapon.EffectStrength);
                    }

                    _enemyField.NotifyDamaged(entry);
                }

                if (!proj.Alive)
                {
                    return;
                }
            }

            if (_miniboss.TryDamageActive(proj.Position, proj.Radius + 0.3f, proj.Damage, out BiomeKind defeatedBiome))
            {
                proj.TryRegisterTargetHit(8888);
                if (_miniboss.ActiveEncounter == null)
                {
                    GrantMinibossReward(defeatedBiome);
                }
            }
        }

        private void ApplyWetSplash(CombatVector center, float radius, float duration)
        {
            foreach (BiomeEnemyField.SpawnEntry entry in _enemyField.Entries)
            {
                if (entry.Actor != null && !entry.Actor.Brain.Health.IsDead && (entry.Actor.Brain.Position - center).Length <= radius)
                {
                    entry.Actor.Brain.Status.ApplyWet(duration);
                }
            }
        }

        private void SpawnShards(Weapon sourceWeapon, CombatVector origin, float groundY)
        {
            for (int k = 0; k < 3; k++)
            {
                float rad = k * (Mathf.PI * 2f / 3f);
                var shard = new PlayerProjectile(
                    sourceWeapon,
                    origin,
                    new CombatVector(Mathf.Cos(rad), Mathf.Sin(rad)),
                    damage: 1,
                    isShard: true,
                    overrideRange: 2.8f,
                    overrideSpeed: 9f);
                _playerShots.Add(new PlayerProjectileView(shard, transform, groundY));
            }
        }

        private void TickGroundGimmicks(SlotExplorer explorer, GroundEffect ground, float deltaTime)
        {
            _actorPositions.Clear();
            foreach (BiomeEnemyField.SpawnEntry entry in _enemyField.Entries)
            {
                if (entry.Actor != null && !entry.Actor.Brain.Health.IsDead)
                {
                    _actorPositions.Add(new Vector3(entry.Actor.Brain.Position.X, entry.Ground.y, entry.Actor.Brain.Position.Z));
                }
            }

            _gimmicks.Tick(explorer, _player.Position, explorer.StandingWeather, _actorPositions, deltaTime);
            _gimmicks.TickPlayerFeedback(_player.Position, ground, deltaTime);

            PlayerMotion motion = _player.Motion;
            bool striking = !_playerHealth.IsDead && motion.Action == PlayerAction.Attack && motion.Frame == StrikeFrame;
            if (striking && !_strikeHandled)
            {
                _gimmicks.OnPlayerStrike(_player.Position);
            }

            _strikeHandled = striking;
        }

        private void TickFieldEnemies(float deltaTime, CombatVector playerPos, Camera camera)
        {
            foreach (BiomeEnemyField.SpawnEntry entry in _enemyField.Entries)
            {
                if (entry.Actor == null)
                {
                    continue;
                }

                EnemyActor enemy = entry.Actor;
                enemy.Brain.Tick(deltaTime, _playerHealth.IsDead ? null : playerPos);
                enemy.Brain.Confine(new CombatVector(entry.Ground.x, entry.Ground.z), BiomeEnemyField.DefaultConfineRadius);
                if (enemy.Brain.TryTakeShot(out Projectile shot))
                {
                    _enemyShots.Add(new ProjectileView(shot, enemy.ShotTexture, enemy.ShotShadowTexture, camera, entry.Ground.y));
                }

                if (!_playerHealth.IsDead && enemy.Brain.TryHit(PlayerId, playerPos, PlayerRadius))
                {
                    DamagePlayerFromAttacker(1, entry.Id.GetHashCode(), enemy.Brain.Position - playerPos);
                }

                enemy.Present(deltaTime);
            }
        }

        private void UpdateEnemyShots(float deltaTime, CombatVector playerPosition, Camera camera)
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
            CombatVector facing = AimOrFacingDirection(motion.Facing, camera);
            Weapon weapon = _weapon.Current;
            for (int i = _enemyShots.Count - 1; i >= 0; i--)
            {
                ProjectileView shot = _enemyShots[i];
                shot.Projectile.Tick(deltaTime);
                if (_gimmicks.FilterEnemyShot(shot.Projectile))
                {
                    shot.Destroy();
                    _enemyShots.RemoveAt(i);
                    continue;
                }

                if (deflecting && weapon.AttackKind == WeaponAttackKind.Melee
                    && shot.Projectile.TryDeflect(playerPosition, facing, weapon.Range, weapon.HalfAngleDegrees))
                {
                    if (_weapon.RegisterHit())
                    {
                        _breakMessage = 1.2f;
                        _weaponView.Break();
                    }

                    shot.Knock(facing);
                    _knockedShots.Add(shot);
                    _enemyShots.RemoveAt(i);
                    continue;
                }

                if (!_playerHealth.IsDead && shot.Projectile.TryHit(playerPosition, PlayerRadius))
                {
                    DamagePlayerFromAttacker(1, -1, default);
                }

                if (shot.Projectile.Expired)
                {
                    shot.Destroy();
                    _enemyShots.RemoveAt(i);
                }
                else
                {
                    shot.Render();
                }
            }
        }

        private void OnLightningStruck(Vector3 strikePos, float radius)
        {
            if (_player == null || _playerHealth == null || _coreArena.IsInBossArena)
            {
                return;
            }

            _gimmicks.OnLightning(strikePos, radius);
            Vector3 pDiff = _player.Position - strikePos;
            pDiff.y = 0f;
            if (!_playerHealth.IsDead && pDiff.magnitude <= radius)
            {
                ApplyDirectDamage(1);
            }

            var strike2D = new CombatVector(strikePos.x, strikePos.z);
            foreach (BiomeEnemyField.SpawnEntry entry in _enemyField.Entries)
            {
                if (entry.Actor != null && !entry.Actor.Brain.Health.IsDead && (entry.Actor.Brain.Position - strike2D).Length <= radius + entry.Actor.BodyRadius)
                {
                    if (entry.Actor.Brain.TakeDamage(2, strike2D))
                    {
                        _enemyField.NotifyDamaged(entry);
                    }
                }
            }
        }

        private void TryOpenChest()
        {
            ChestField.Entry entry = _chests.Reachable;
            if (entry == null || _opener == null)
            {
                return;
            }

            ChestOpenResult result = _opener.Open(entry.Spot.Id, entry.Spot.BiomeId);
            if (result.Status == ChestOpenStatus.AlreadyOpened)
            {
                return;
            }

            _revealChest = entry.Actor;
            if (result.Item == null)
            {
                _revealName = string.Empty;
                entry.Actor.BeginOpen(null);
                return;
            }

            _revealName = $"{ThreeBiomeCatalogData.NameOf(result.Item.Id)} 획득!\n{ThreeBiomeCatalogData.DescriptionOf(result.Item.Id)}";
            entry.Actor.BeginOpen(Resources.Load<Texture2D>($"Items/{result.Item.Id}"));
        }

        private void GrantMinibossReward(BiomeKind biome)
        {
            if (_opener == null)
            {
                return;
            }

            string biomeId = BiomeMap.IdOf(biome);
            ChestOpenResult reward = _opener.Open($"miniboss-reward-{biomeId}", biomeId);
            string itemName = reward.Item != null ? ThreeBiomeCatalogData.NameOf(reward.Item.Id) : "보상 없음";
            ShowBanner($"중간보스 처치! {itemName} 획득");
        }

        private void DamagePlayerFromAttacker(int amount, int attackerId, CombatVector toAttacker)
        {
            DamageMitigationResult mitigation = _itemEffects.BeforePlayerDamaged(amount, attackerId, toAttacker);
            if (mitigation.AbsorbedByShield)
            {
                ShowBanner("보호막으로 피해 흡수!");
                return;
            }

            if (mitigation.SpawnRetaliationShard && mitigation.RetaliationDirection.Length > 0.01f)
            {
                var shard = new PlayerProjectile(
                    WeaponCatalog.ById("W001"),
                    new CombatVector(_player.Position.x, _player.Position.z),
                    mitigation.RetaliationDirection,
                    damage: 1,
                    isShard: true,
                    overrideRange: 3.5f,
                    overrideSpeed: 10f);
                _playerShots.Add(new PlayerProjectileView(shard, transform, _player.Position.y));
            }

            ApplyDirectDamage(mitigation.FinalDamage);
        }

        private void ApplyDirectDamage(int amount)
        {
            if (!_playerHealth.TryDamage(amount))
            {
                return;
            }

            _playerFlash = 0.25f;
            if (_playerHealth.IsDead)
            {
                _player.Enabled = false;
                _worldView?.Run.TryCompleteDefeat();
            }
        }

        private void ShowBanner(string text)
        {
            _bannerText = text;
            _bannerTimer = 2.4f;
        }

        private void TriggerNewGame()
        {
            _worldView?.StartNewGame();
        }

        private static PlayerInput ReadInput(
            Keyboard keyboard,
            Mouse mouse,
            Vector3 playerPosition,
            Vector3 surfaceNormal,
            Camera camera,
            out Vector3 worldAimDirection)
        {
            worldAimDirection = Vector3.zero;
            var input = new PlayerInput();
            if (keyboard != null)
            {
                input.MoveX = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
                input.MoveY = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
                input.Run = keyboard.shiftKey.isPressed;
                input.Jump = keyboard.spaceKey.wasPressedThisFrame;
            }

            if (mouse == null || camera == null)
            {
                return input;
            }

            input.Attack = mouse.leftButton.wasPressedThisFrame;
            input.Dash = mouse.rightButton.wasPressedThisFrame;

            // 공격 여부와 관계없이 매 프레임 마우스 월드 좌표를 계산해 플레이어가 항상 마우스 쪽을 바라보게 한다.
            Ray ray = camera.ScreenPointToRay(mouse.position.ReadValue());
            Vector3 normal = surfaceNormal.sqrMagnitude > 0.001f ? surfaceNormal.normalized : Vector3.up;
            var ground = new Plane(normal, playerPosition);
            if (ground.Raycast(ray, out float distance))
            {
                Vector3 toCursor = ray.GetPoint(distance) - playerPosition;
                Vector3 flat = Vector3.ProjectOnPlane(toCursor, normal);
                if (flat.sqrMagnitude > 0.0001f)
                {
                    worldAimDirection = flat.normalized;
                    input.AimX = Vector3.Dot(flat, ViewBasis.Right(camera));
                    input.AimY = Vector3.Dot(flat, ViewBasis.Up(camera));
                }
            }

            return input;
        }

        private CombatVector AimOrFacingDirection(PlayerFacing facing, Camera camera)
        {
            var aim2D = new CombatVector(_worldAimDirection.x, _worldAimDirection.z);
            if (aim2D.Length > 0.01f)
            {
                return aim2D.Normalized;
            }

            return FacingDirection(facing, camera);
        }

        private static string BiomeDisplayNameFromId(string biomeId)
        {
            for (int i = 0; i < BiomeMap.BiomeCount; i++)
            {
                var kind = (BiomeKind)i;
                if (BiomeMap.IdOf(kind) == biomeId)
                {
                    return BiomeMap.DisplayName(kind);
                }
            }

            return biomeId;
        }

        private static CombatVector FacingDirection(PlayerFacing facing, Camera camera)
        {
            Vector3 r = ViewBasis.Right(camera);
            Vector3 u = ViewBasis.Up(camera);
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

        private static void ClearEnemyShots(List<ProjectileView> shots)
        {
            for (int i = 0; i < shots.Count; i++)
            {
                shots[i].Destroy();
            }

            shots.Clear();
        }

        private void ClearPlayerShots()
        {
            for (int i = 0; i < _playerShots.Count; i++)
            {
                _playerShots[i].Destroy();
            }

            _playerShots.Clear();
        }

        private void OnGUI()
        {
            if (_playerHealth == null)
            {
                return;
            }

            Camera cam = Camera.main;
            HeartHud.Draw(_playerHealth.Current, _playerHealth.Max);
            ItemStackHud.Draw(Items);
            PlayerStats stats = _itemEffects != null ? _itemEffects.CurrentStats : PlayerStats.Default;
            int totalAttack = _weapon.Current.Damage + stats.AttackPower;
            string shieldPart = _itemEffects != null && _itemEffects.ShieldLayers > 0
                ? $"  보호막 {_itemEffects.ShieldLayers}"
                : string.Empty;
            string statsText = $"체력 {_playerHealth.Current}/{_playerHealth.Max}{shieldPart}\n공격력 {totalAttack}  이속 {stats.MoveSpeed:0.00}x  공속 {stats.AttackSpeed:0.00}x";

            EquipSlotHud.Draw(
                _weapon.IsArmed ? WeaponVisualCatalog.IconOf(_weapon.Current, _branchSprite) : null,
                _weapon.DurabilityFraction,
                _weapon.IsArmed ? _weapon.Current.DisplayName : "맨손",
                statsText);

            if (_coreArena.IsInBossArena)
            {
                _coreArena.DrawHud();
            }
            else
            {
                _enemyField.DrawHealthBars(cam);
                _miniboss.DrawHud(cam);

                if (_coreArena.ReachableGate != null)
                {
                    InteractPrompt.Draw(cam, _coreArena.ReachableGate.Ground + Vector3.up * 0.8f, "F - 코어 진입 (최종 보스전)");
                }
                else if (_miniboss.ReachableAltar != null)
                {
                    InteractPrompt.Draw(cam, _miniboss.ReachableAltar.Ground + Vector3.up * 0.8f, $"F - {_miniboss.ReachableAltar.Brain.DisplayName} 소환");
                }
                else if (_pickupField.Reachable != null)
                {
                    Weapon reachableWeapon = _pickupField.Reachable.Weapon;
                    string weaponPrompt = $"F - {reachableWeapon.DisplayName} 장착\n{WeaponCatalog.DescriptionOf(reachableWeapon)}";
                    InteractPrompt.Draw(cam, _pickupField.Reachable.Ground, weaponPrompt);
                }
                else if (_chests.Reachable != null)
                {
                    string biomeName = BiomeDisplayNameFromId(_chests.Reachable.Spot.BiomeId);
                    string chestPrompt = $"F - 보물상자 열기\n[{biomeName} 전용 · 공용 누적 아이템 1종 획득]";
                    InteractPrompt.Draw(cam, _chests.Reachable.Actor.GroundPosition + Vector3.up * 0.4f, chestPrompt);
                }

                if (_revealChest != null && _revealChest.RevealRemaining > 0f && _revealName.Length > 0)
                {
                    InteractPrompt.Draw(cam, _revealChest.IconWorldPosition, _revealName);
                }

                string locationTag = !string.IsNullOrEmpty(_caveExploration.CurrentRoomLabel)
                    ? _caveExploration.CurrentRoomLabel
                    : _signatureBuildings.NearbyBuildingName;
                if (!string.IsNullOrEmpty(locationTag))
                {
                    GUI.Label(new Rect((Screen.width * 0.5f) - 120f, 18f, 240f, 26f), $"<b>{locationTag}</b>");
                }
            }

            if (_bannerTimer > 0f && _player != null && !string.IsNullOrEmpty(_bannerText))
            {
                InteractPrompt.Draw(cam, _player.Position + Vector3.up * 2.0f, _bannerText);
            }

            if (_breakMessage > 0f)
            {
                GUI.Label(new Rect(Screen.width * 0.5f - 70f, Screen.height * 0.68f, 220f, 30f), "무기가 부러졌습니다!");
            }

            GameRun run = _worldView != null ? _worldView.Run : null;
            if (run != null && (run.Phase == RunPhase.Victory || run.Phase == RunPhase.Defeat))
            {
                string coreText = string.Empty;
                if (_explorer != null && _explorer.Biomes != null)
                {
                    BiomeKind[] adj = _explorer.Biomes.CoreAdjacentBiomes(_explorer.Placement);
                    coreText = $"{BiomeMap.DisplayName(adj[0])}/{BiomeMap.DisplayName(adj[1])}/{BiomeMap.DisplayName(adj[2])}/{BiomeMap.DisplayName(adj[3])}/{BiomeMap.DisplayName(adj[4])}/{BiomeMap.DisplayName(adj[5])}";
                }

                RunResultHud.Draw(
                    run.Phase == RunPhase.Victory,
                    _runSeed,
                    Items.Count,
                    _enemyField.DefeatedCount,
                    _miniboss.DefeatedCount,
                    coreText,
                    TriggerNewGame);
            }
        }
    }
}
