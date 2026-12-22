using System.Collections.Generic;
using CUBE.Art;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Integrated;
using CUBE.Inventory;
using CUBE.Loot;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;
using UnityEngine.InputSystem;
using PlayerInput = CUBE.Player.PlayerInput;

namespace CUBE.Workshop
{
    /// <summary>
    /// 전투 작업장 진행자. 월드 생성·큐브 회전 없이 평지에서 바로 싸운다.
    /// 공격·피격·아이템·적 규칙은 모두 탐험과 같은 <see cref="CombatSession"/> 이 하고, 여기서는 시작 조건과 소환·재시작만 다룬다.
    /// </summary>
    public sealed class CombatWorkshop : MonoBehaviour, ICombatSurroundings
    {
        // PROVISIONAL(확정 아님): 벽 여유, 여럿을 놓을 때의 간격, 기록 줄 수, 카메라 화면 반높이에 맞춘 시험값.
        private const float ArenaMargin = 0.6f;
        private const float ArenaWallHeight = 10f;
        private const float PlayerBodyRadius = 0.3f;
        private const float PlayerFootRadius = 0.15f;
        private const float PlacedBodyRadius = 0.6f;
        private const float EnemyShotAltitude = 0.55f;
        private const float PlayerViewHeight = 1.2f;
        private const float HiddenSampleSpacing = 0.25f;
        private const float HiddenSearchDistance = 6f;
        private const float FloorWeaponSpacing = 1.3f;
        private const float EnemySpacing = 1.8f;
        private const int EnemiesPerRing = 6;
        private const int MaxEvents = 80;
        private const float GradeSampleSpacing = 2.0f;
        private const float GradeSampleDistance = 2.5f;
        private const float GradeSampleLabelDrop = 1.0f;
        private const float WetSecondsAfterRain = 3f;
        private const float WetEnemySeconds = 10f;
        private const string DefaultSheetResource = "Player/player_default";
        private const string DiagonalSheetResource = "Player/player_default_diagonal";
        private const string DashDustResource = "Player/dash_dust";

        [Header("시작 조건 (씬을 저장하면 유지된다)")]
        [Tooltip("손에 들고 시작할 무기. 맨손(W000)이면 바닥에서 주워 시작한다.")]
        [CatalogId(CatalogKind.Weapon)]
        [SerializeField] private string _startWeapon = "W000";

        [Tooltip("아이템 드롭 지점에 놓아 둘 무기.")]
        [CatalogId(CatalogKind.Weapon)]
        [SerializeField] private List<string> _floorWeapons = new() { "W002", "W005" };

        [Tooltip("가지고 시작할 누적 아이템.")]
        [CatalogId(CatalogKind.Item)]
        [SerializeField] private List<string> _startItems = new();

        [Tooltip("적 종류·수량·스폰 지점.")]
        [SerializeField] private List<WorkshopEnemyGroup> _enemies = new();

        [Tooltip("군계 상자 추첨 번호. 같은 번호면 같은 순서로 같은 아이템이 나온다.")]
        [SerializeField] private int _lootSeed = 12345;

        [Header("지점 (Scene 뷰에서 옮긴다)")]
        [SerializeField] private Transform _playerStart;
        [SerializeField] private Transform _itemDrop;
        [SerializeField] private List<Transform> _enemySpawns = new();

        [Tooltip("벽·기둥·턱. 이 아래의 상자를 옮기고 늘리고 복제하면 Play 때 0.5 칸 블록으로 바뀐다. 윗면 높이만 쓰므로 떠 있는 상자는 바닥까지 채워진다.")]
        [SerializeField] private Transform _blockRoot;

        [Header("연결 (보통 바꾸지 않는다)")]
        [SerializeField] private Renderer _floor;
        [SerializeField] private Texture2D _playerSheet;
        [SerializeField] private Texture2D _shadowTexture;
        [SerializeField] private Texture2D _arrowHeadTexture;
        [SerializeField] private Texture2D _arrowShaftTexture;
        [SerializeField] private Texture2D _seedTexture;
        [SerializeField] private Sprite _branchSprite;
        [SerializeField] private Texture2D _swingArcTexture;

        private IntegratedCombatController _host;
        private readonly List<CombatEvent> _events = new();
        private readonly List<WorkshopEnemyGroup> _enemyPlan = new();
        private readonly List<int> _usedAtPoint = new();
        private readonly List<WeaponPickup> _gradeSamples = new();

        private CombatSession _session;
        private WorldSelectCamera _cameraRig;
        private FlatCameraTarget _cameraTarget;
        private FlatArenaLook _look;
        private WorkshopPanel _panel;
        private Camera _camera;
        private Texture2D _chestSheet;
        private Bounds _arena;
        private ArenaBlocks _blocks;
        private ChestOpener _biomeOpener;
        private WorkshopSetup _setupOverride;
        private int _serial;
        private float _wetRemaining;

        /// <summary>실제 탐험 화면 위에 붙어 있는가(평지 판·벽·날씨·노면 도구는 쓰지 않는다).</summary>
        public bool Attached => _host != null;

        /// <summary>작업장 패널을 접고 펴는 키 이름.</summary>
        public string ToggleKeyName => Attached ? "`" : "F1";

        /// <summary>
        /// 실제 탐험(IntegratedCombatController) 위에 작업장 패널을 붙인다. 평지 판을 따로 만들지 않고
        /// 탐험의 지형·소품·셰이더·카메라 그대로 쓴다. 전투 본체는 탐험의 것을 공유한다.
        /// </summary>
        public static CombatWorkshop Attach(IntegratedCombatController host)
        {
            var go = new GameObject("CombatWorkshop (탐험에 붙임)");
            CombatWorkshop workshop = go.AddComponent<CombatWorkshop>();
            workshop._host = host;
            return workshop;
        }

        /// <summary>최근 전투 이벤트(오래된 것부터).</summary>
        public IReadOnlyList<CombatEvent> Events => _events;

        /// <summary>지금 소환 구성. "적만 다시 소환"이 이 구성을 쓴다.</summary>
        public IReadOnlyList<WorkshopEnemyGroup> EnemyPlan => _enemyPlan;

        /// <summary>스폰 지점 수.</summary>
        public int SpawnPointCount => _host != null ? 1 : _enemySpawns.Count;

        /// <summary>바람 폭풍 조건(종이 풍차·바람개비 방패)을 켰는가.</summary>
        public bool WindStorm { get; private set; }

        /// <summary>벽·기둥·턱이 서 있는가.</summary>
        public bool BlocksOn { get; private set; }

        /// <summary>비 조건을 켰는가. 켜면 플레이어가 젖고, 끄면 잠시 뒤 마른다.</summary>
        public bool Rain { get; private set; }

        /// <summary>패널에서 정한 시작 조건을 쓰는 중인가(아니면 Inspector 값).</summary>
        public bool UsesPanelSetup => _setupOverride != null;

        /// <summary>작업장 패널이 펼쳐져 있는가.</summary>
        public bool PanelOpen
        {
            get => _panel != null && _panel.Open;
            set => _panel.Open = value;
        }

        internal CombatSession Session => _session;

        /// <summary>에디터의 씬 생성기가 지점과 그림을 연결한다.</summary>
        public void Configure(Renderer floor, Transform playerStart, Transform itemDrop, List<Transform> enemySpawns, List<WorkshopEnemyGroup> enemies)
        {
            _floor = floor;
            _playerStart = playerStart;
            _itemDrop = itemDrop;
            _enemySpawns = enemySpawns;
            _enemies = enemies;
        }

        /// <summary>에디터의 씬 생성기가 벽·기둥·턱 묶음을 연결한다.</summary>
        public void ConfigureBlocks(Transform blockRoot)
        {
            _blockRoot = blockRoot;
        }

        /// <summary>벽·기둥·턱 묶음이 연결돼 있는가.</summary>
        public bool HasBlockRoot => _blockRoot != null;

        /// <summary>에디터의 씬 생성기가 통합 장면과 같은 그림을 연결한다.</summary>
        public void ConfigureArt(
            Texture2D playerSheet,
            Texture2D shadow,
            Texture2D arrowHead,
            Texture2D arrowShaft,
            Texture2D seed,
            Sprite branch,
            Texture2D swingArc)
        {
            _playerSheet = playerSheet;
            _shadowTexture = shadow;
            _arrowHeadTexture = arrowHead;
            _arrowShaftTexture = arrowShaft;
            _seedTexture = seed;
            _branchSprite = branch;
            _swingArcTexture = swingArc;
        }

        private void Start()
        {
            if (_host != null)
            {
                _camera = Camera.main;
                return;
            }

            _camera = Camera.main;
            _arena = _floor.bounds;
            _chestSheet = Resources.Load<Texture2D>("Chest/chest_grass");
            _session = new CombatSession(
                transform,
                new CombatSpriteSet
                {
                    Shadow = _shadowTexture,
                    ArrowHead = _arrowHeadTexture,
                    ArrowShaft = _arrowShaftTexture,
                    Seed = _seedTexture,
                    Branch = _branchSprite,
                    SwingArc = _swingArcTexture,
                },
                this);
            _session.Logged += Remember;
            _session.ResetRun();
            // 탐험과 같은 현재 주인공(기본 시트 + 대각 시트 + 대시 먼지, 부유 무기, 삼면 코어)으로 맞춘다.
            Texture2D bodySheet = Resources.Load<Texture2D>(DefaultSheetResource) ?? _playerSheet;
            _session.CreatePlayer(StartPosition, bodySheet);
            if (bodySheet != _playerSheet)
            {
                _session.Player.SetSheet(
                    bodySheet,
                    Resources.Load<Texture2D>(DiagonalSheetResource),
                    Resources.Load<Texture2D>(DashDustResource));
                _session.WeaponView.SetFloating(true);
                _session.CoreView.SetVisible(true);
            }

            _cameraTarget = new FlatCameraTarget(_session.Player);
            _cameraRig = new WorldSelectCamera(_camera);
            _cameraRig.ApplyDetailLook();
            _look = new FlatArenaLook(transform, _floor);
            _look.Enable(_camera);
            BuildBlocks();
            _panel = new WorkshopPanel(this);
            RestartBattle();
        }

        private void OnDestroy()
        {
            if (_host != null)
            {
                CombatInput.PointerCaptured = null;
                CombatInput.KeyboardCaptured = null;
                if (_session != null)
                {
                    _session.Logged -= Remember;
                }

                return;
            }

            _look?.Dispose();
            _session?.Leave();
        }

        // 탐험 위에서는 전투 본체를 탐험이 돌린다. 여기서는 패널·단축키만 다루고, 플레이어가 생기면 연결한다.
        private void UpdateAttached()
        {
            if (_session == null)
            {
                CombatSession combat = _host != null ? _host.ActiveCombat : null;
                if (combat == null || combat.Player == null)
                {
                    return;
                }

                _session = combat;
                _session.Logged += Remember;
                _chestSheet = Resources.Load<Texture2D>("Chest/chest_grass");
                _biomeOpener = new ChestOpener(ThreeBiomeCatalogData.Catalog, _lootSeed, _session.Items);
                _panel = new WorkshopPanel(this) { Open = false };
                CombatInput.PointerCaptured = pointer => _panel != null && _panel.Open && _panel.Contains(pointer);
                CombatInput.KeyboardCaptured = () => _panel != null && _panel.IsTyping;
                _session.Log(CombatEventKind.Workshop, "작업장이 탐험 화면에 붙음 (` 키로 접기·펴기)");
            }

            if (_camera == null)
            {
                _camera = Camera.main;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.backquoteKey.wasPressedThisFrame)
            {
                _panel.Open = !_panel.Open;
            }
        }

        private void Update()
        {
            if (_host != null)
            {
                UpdateAttached();
                return;
            }

            Keyboard keyboard = Keyboard.current;
            bool typing = _panel.IsTyping;
            HandleShortcuts(keyboard);

            float deltaTime = Time.deltaTime;
            Keyboard playKeys = typing ? null : keyboard;
            Mouse mouse = Mouse.current;
            PlayerInput input = CombatInput.Read(playKeys, mouse, _session.Player.Position, Vector3.up, _camera, out Vector3 aim);
            if (mouse != null && _panel.Contains(mouse.position.ReadValue()))
            {
                // 패널을 누르는 클릭이 공격·대시로 새지 않게 한다. 이동은 그대로 된다.
                input.Attack = false;
                input.AttackHeld = false;
                input.Dash = false;
            }

            input = _session.FilterCharge(input, deltaTime);

            _session.TickTimers(deltaTime);
            deltaTime = _session.AdvanceFeel(deltaTime);
            _wetRemaining = Rain ? WetSecondsAfterRain : Mathf.Max(0f, _wetRemaining - deltaTime);
            _session.SetWeather(_wetRemaining > 0f, Rain);
            _session.ApplyInput(input, aim, WindStorm, deltaTime);
            _session.Player.TickFlatArena(input, deltaTime, _camera, MovePlayer, SlotScale.BlockSize, PlayerFloorAt);
            _session.ApplyFall(_session.Player.TakeFallDamage());

            if (playKeys != null && playKeys.rKey.wasPressedThisFrame)
            {
                _session.TryUseCoreSkill();
            }

            bool dead = _session.PlayerHealth.IsDead;
            if (playKeys != null && playKeys.fKey.wasPressedThisFrame && !dead && !_session.TryPickUpReachable())
            {
                _session.TryOpenReachableChest();
            }

            if (playKeys != null && playKeys.gKey.wasPressedThisFrame && !dead)
            {
                _session.TryAwakenWithPrice();
            }

            Vector3 position = _session.Player.Position;
            _session.Pickups.Tick(position, dead);
            _session.Chests.Tick(deltaTime, _camera, position, dead);
            _session.Enemies.Tick(deltaTime, position, rainExposed: false);
            _session.TickPlayerAttack(_camera, WindStorm);
            _session.TickPlayerShots(deltaTime, WindStorm ? Vector3.right : Vector3.zero, _camera);
            _session.TickEnemyShots(deltaTime, _camera);
            _session.TickEnemies(deltaTime, _camera);
            _session.PresentPlayer(_camera);

            float orbit = playKeys == null ? 0f : (playKeys.qKey.isPressed ? 1f : 0f) - (playKeys.eKey.isPressed ? 1f : 0f);
            _cameraRig.AdvanceDetail(Time.deltaTime, orbit, _cameraTarget);
            _cameraRig.ShowDetail(1f, _cameraTarget);
            _session.ShakeCamera(_camera);
            _look.Tick(_camera, position, IsPlayerHidden());
        }

        private void LateUpdate()
        {
            if (_look == null)
            {
                return;
            }

            _look.SyncScreen();
        }

        private void OnGUI()
        {
            if (_session == null || _panel == null)
            {
                return;
            }

            if (_host != null)
            {
                DrawGradeSampleLabels();
                _panel.Draw();
                return;
            }

            _session.DrawStatus();
            _session.Enemies.DrawHealthBars(_camera);
            _session.DrawInteractPrompt(_camera);
            _session.DrawReveal(_camera);
            _session.DrawMessages(_camera);
            _session.DrawCharge(_camera);
            DrawGradeSampleLabels();
            _panel.Draw();
        }

        // ── 작업장 조작(패널·단축키가 부른다) ──

        /// <summary>시작 조건으로 되돌린다. 장비·아이템·적·체력·발사체·드롭·상태·재사용 시간이 모두 처음 값이 된다.</summary>
        public void RestartBattle()
        {
            if (_host != null)
            {
                // 탐험 위: 진행(장비·아이템·시드)은 그대로 두고 체력·대기 시간·내가 소환한 적만 처음으로.
                RemoveEnemies();
                _session.RestoreHealth();
                _session.ResetSkillCooldown();
                SummonPlan();
                _session.Log(CombatEventKind.Workshop, $"체력 회복·적 다시 소환 · {PlanSummary()}");
                return;
            }

            WorkshopSetup setup = _setupOverride ?? WorkshopSetup.From(_startWeapon, _floorWeapons, _startItems, _enemies);
            _events.Clear();
            _serial = 0;
            WindStorm = false;
            Rain = false;
            _wetRemaining = 0f;
            _groundZone = SurfaceZone.Plain;
            ClearGradeSamples();
            _session.ResetRun();
            _session.Player.Reset(StartPosition);
            _session.Player.SetGroundContext(_groundZone, WeatherKind.Clear);
            _session.Enemies.EnterFlatArena(transform);
            _session.Pickups.EnterFace(null, transform, null, _branchSprite, StartPosition, placeStarters: false);
            _session.Chests.EnterFlatArena(transform, _chestSheet);
            _biomeOpener = new ChestOpener(ThreeBiomeCatalogData.Catalog, _lootSeed, _session.Items);
            _cameraRig.ResetDetailYaw();

            _session.Log(CombatEventKind.Workshop, _setupOverride != null ? "전투 시작 (패널에서 정한 조건)" : "전투 시작 (Inspector 조건)");
            Weapon weapon = WeaponCatalog.ById(setup.WeaponId);
            if (weapon != null && weapon != Weapon.BareHands)
            {
                _session.EquipNow(weapon);
            }

            for (int i = 0; i < setup.FloorWeapons.Count; i++)
            {
                DropWeapon(setup.FloorWeapons[i], DropPosition + (ViewBasis.Right(_camera) * (FloorWeaponSpacing * i)));
            }

            foreach (string itemId in setup.Items)
            {
                AcquireItem(itemId);
            }

            SetPlan(setup.Enemies);
            SummonPlan();
        }

        /// <summary>적만 지금 구성으로 다시 소환한다. 체력·장비·아이템은 그대로다.</summary>
        public void RespawnEnemies()
        {
            RemoveEnemies();
            SummonPlan();
            _session.Log(CombatEventKind.Workshop, $"적 다시 소환 · {PlanSummary()}");
        }

        /// <summary>적과 적 탄을 모두 치운다. 구성은 남아 다시 소환할 수 있다.</summary>
        public void ClearEnemies()
        {
            RemoveEnemies();
            _session.Log(CombatEventKind.Workshop, "적 모두 정리");
        }

        /// <summary>구성에 적을 더하고 바로 소환한다.</summary>
        public void AddEnemies(string slug, int count, int pointIndex, EnemyMutation mutation = EnemyMutation.None)
        {
            var group = new WorkshopEnemyGroup(slug, count, pointIndex, mutation);
            _enemyPlan.Add(group);
            Summon(group);
            _session.Log(CombatEventKind.Workshop, $"적 추가 · {Describe(group)}");
        }

        /// <summary>구성을 이 적으로 바꾸고 소환한다.</summary>
        public void ReplaceEnemies(string slug, int count, int pointIndex, EnemyMutation mutation = EnemyMutation.None)
        {
            RemoveEnemies();
            _enemyPlan.Clear();
            AddEnemies(slug, count, pointIndex, mutation);
        }

        /// <summary>체력을 가득 채운다. 쓰러졌으면 그 자리에서 일어난다.</summary>
        public void Heal()
        {
            _session.RestoreHealth();
        }

        /// <summary>무기를 바로 든다.</summary>
        public void EquipNow(string weaponId)
        {
            _session.EquipNow(WeaponCatalog.ById(weaponId));
        }

        /// <summary>코어 파츠 하나를 그 면에 바로 낀다.</summary>
        public void EquipCorePart(BiomeKind biome, TriCoreFace face) => _session.EquipCoreNow(biome, face);

        /// <summary>한 군계 파츠를 세 면 모두에 낀다(같은 군계 3면 시험).</summary>
        public void EquipCoreBiome(BiomeKind biome)
        {
            foreach (TriCoreFace face in new[] { TriCoreFace.Mobility, TriCoreFace.Skill, TriCoreFace.Fate })
            {
                _session.EquipCoreNow(biome, face);
            }
        }

        /// <summary>코어 파츠를 발밑에 떨어뜨린다. F 로 줍는다.</summary>
        public void DropCorePartAtFeet(BiomeKind biome, TriCoreFace face)
        {
            _session.Pickups.DropCorePart(face, biome, PlaceOnFloor(_session.Player.Position));
            _session.Log(CombatEventKind.Workshop, $"{CorePartCatalog.NameOf(biome, face)} 발밑에 드롭");
        }

        /// <summary>코어 세 면을 비운다.</summary>
        public void ClearCore() => _session.ClearCoreParts();

        /// <summary>R 스킬 대기를 없앤다.</summary>
        public void ResetSkillCooldown() => _session.ResetSkillCooldown();

        /// <summary>무기를 발밑에 떨어뜨린다. F 로 줍는다.</summary>
        public void DropWeaponAtFeet(string weaponId)
        {
            DropWeapon(weaponId, _session.Player.Position);
            _session.Log(CombatEventKind.Workshop, $"{WeaponCatalog.ById(weaponId)?.DisplayName} 발밑에 드롭");
        }

        /// <summary>
        /// 같은 원화에 다섯 등급선을 차례로 입힌 견본을 드롭 지점 위쪽에 한 줄로 놓는다(보기 전용, 주울 수 없다).
        /// 다시 부르면 앞의 견본을 치운다. 그림이 없는 무기는 큐브 대체 표시라 등급선이 없다.
        /// </summary>
        public void PlaceGradeSamples(string weaponId)
        {
            Weapon weapon = WeaponCatalog.ById(weaponId);
            if (weapon == null || weapon == Weapon.BareHands)
            {
                return;
            }

            ClearGradeSamples();
            Vector3 right = ViewBasis.Right(_camera);
            Vector3 center = DropPosition + (ViewBasis.Up(_camera) * GradeSampleDistance);
            for (int i = 0; i <= (int)ItemGrade.Mythic; i++)
            {
                var grade = (ItemGrade)i;
                var sample = new GameObject($"GradeSample_{weapon.Id}_{grade}").AddComponent<WeaponPickup>();
                sample.transform.SetParent(transform, false);
                sample.transform.position = PlaceOnFloor(center + (right * (GradeSampleSpacing * (i - 2))));
                sample.Configure(weapon, _branchSprite);
                sample.PreviewGrade(grade);
                sample.Place();
                _gradeSamples.Add(sample);
            }

            bool hasArt = Resources.Load<Texture2D>($"Weapons/{weapon.Id}") != null || weapon.Id == Weapon.Branch.Id;
            _session.Log(CombatEventKind.Workshop, hasArt
                ? $"{weapon.DisplayName} 등급 견본 5종 배치"
                : $"{weapon.DisplayName} 등급 견본: 원화 PNG 없음(큐브 대체 표시, 등급선 없음)");
        }

        /// <summary>고른 아이템 하나만 든 상자를 연 것과 같은 절차로 얻는다. 이미 가졌으면 본게임처럼 나오지 않는다.</summary>
        public bool AcquireItem(string itemId)
        {
            ItemDefinition item = ThreeBiomeCatalogData.Catalog.Find(itemId);
            if (item == null)
            {
                Debug.LogWarning($"[CombatWorkshop] 카탈로그에 없는 아이템: {itemId}", this);
                return false;
            }

            ChestOpenResult result = _session.Acquire(OpenerFor(item), $"pick-{++_serial}", BiomeOf(item), "선택 획득");
            return result.Status == ChestOpenStatus.Opened;
        }

        /// <summary>고른 아이템이 든 상자를 드롭 지점에 놓는다.</summary>
        public void PlaceItemChest(string itemId)
        {
            ItemDefinition item = ThreeBiomeCatalogData.Catalog.Find(itemId);
            if (item != null)
            {
                PlaceChest(BiomeOf(item), OpenerFor(item));
                _session.Log(CombatEventKind.Workshop, $"[{item.Id} {ThreeBiomeCatalogData.NameOf(item.Id)}] 상자를 드롭 지점에 놓음");
            }
        }

        /// <summary>본게임과 같은 확률로 추첨하는 군계 상자를 드롭 지점에 놓는다.</summary>
        public void PlaceBiomeChest(string biomeId)
        {
            PlaceChest(biomeId, _biomeOpener);
            _session.Log(CombatEventKind.Workshop, $"{CombatSession.BiomeDisplayName(biomeId)} 추첨 상자를 드롭 지점에 놓음");
        }

        /// <summary>바람 폭풍 조건을 켜고 끈다.</summary>
        public void SetWindStorm(bool on)
        {
            WindStorm = on;
            _session.Log(CombatEventKind.Workshop, on ? "바람 폭풍 켬" : "바람 폭풍 끔");
        }

        /// <summary>벽·기둥·턱을 세우고 치운다.</summary>
        public void SetBlocks(bool on)
        {
            ShowBlocks(on);
            Vector3 position = _session.Player.Position;
            var standing = new CombatVector(position.x, position.z);
            if (BlocksOn && !_blocks.IsOpen(standing, PlayerBodyRadius, _session.Player.FlatReach - _arena.max.y))
            {
                // 서 있던 자리에 벽이 생기면 벽 속에 갇히므로 옆으로 옮긴다.
                _session.Player.Reset(PlaceOnFloor(position));
            }

            _session.Log(CombatEventKind.Workshop, on ? "벽·기둥·턱 세움" : "벽·기둥·턱 치움 (빈 평지)");
        }

        /// <summary>비 조건을 켜고 끈다.</summary>
        public void SetRain(bool on)
        {
            Rain = on;
            _session.Log(CombatEventKind.Workshop, on ? "비 켬 · 플레이어 젖음" : $"비 끔 · {WetSecondsAfterRain:0}초 뒤 마름");
        }

        /// <summary>지금 있는 적을 모두 적신다.</summary>
        public void WetEnemies()
        {
            foreach (BiomeEnemyField.SpawnEntry entry in _session.Enemies.Entries)
            {
                if (entry.Actor != null && !entry.Actor.Brain.Health.IsDead)
                {
                    entry.Actor.Brain.Status.ApplyWet(WetEnemySeconds);
                }
            }

            _session.Log(CombatEventKind.Workshop, $"적 모두 젖음 {WetEnemySeconds:0}초");
        }

        /// <summary>체력을 <paramref name="health"/> 로 깎는다. 체력이 낮아야 켜지는 아이템을 바로 시험한다.</summary>
        public void LowerHealthTo(int health)
        {
            _session.RestoreHealth();
            _session.DamageDirect(_session.PlayerHealth.Max - health, "작업장 설정");
        }

        private SurfaceZone _groundZone = SurfaceZone.Plain;

        /// <summary>작업장 바닥에 깔아 둔 노면(화상·둔화·미끄러짐 상태 시험).</summary>
        public SurfaceZone GroundZone => _groundZone;

        /// <summary>바닥·블록·하늘·햇빛에 입힌 군계.</summary>
        public BiomeKind LookBiome => _look != null ? _look.Biome : BiomeKind.Grass;

        /// <summary>배경(바닥·블록·하늘·햇빛) 색을 군계에 맞춘다. 노면 효과와는 따로다.</summary>
        public void SetLookBiome(BiomeKind biome)
        {
            _look.SetBiome(biome);
            _session.Log(CombatEventKind.Workshop, $"배경 군계: {BiomeMap.DisplayName(biome)}");
        }

        /// <summary>바닥 노면을 정한다. 플레이어 상태 줄과 이동 배율이 그 노면대로 바뀐다.</summary>
        public void SetGround(SurfaceZone zone)
        {
            _groundZone = zone;
            _session.Player.SetGroundContext(zone, WeatherKind.Clear);
            _session.Log(CombatEventKind.Workshop, $"바닥 노면: {GroundName(zone)}");
        }

        /// <summary>시험용 노면의 이름과 거기서 보이는 상태.</summary>
        public static string GroundName(SurfaceZone zone)
        {
            return zone switch
            {
                SurfaceZone.LavaGroove => "용암 홈 (화상)",
                SurfaceZone.DeepSnow => "두꺼운 신설 (둔화)",
                SurfaceZone.SmoothIce => "매끈한 얼음 (미끄러짐)",
                SurfaceZone.ShallowWater => "얕은 물 (젖음)",
                _ => "보통 바닥",
            };
        }

        /// <summary>지금 든 무기의 진화 재료(열쇠 + 계열 아이템)를 한꺼번에 얻는다.</summary>
        public void GiveEvolutionMaterials()
        {
            string id = _session.Weapon.Current.Id;
            IReadOnlyList<string> keys = WeaponEvolution.KeysOf(id);
            if (keys.Count == 0)
            {
                _session.Log(CombatEventKind.Workshop, "이 무기는 진화 조건이 없음");
                return;
            }

            GiveIfMissing(keys[0]);
            GiveFamilyItems(id, WeaponEvolution.FamilyItemsNeeded);
            _session.Log(CombatEventKind.Workshop, $"{id} 진화 재료 지급");
        }

        /// <summary>진화형 무기의 각성 재료(열쇠·계열·행동·운)를 갖춘다. 대가 재료는 직접 골라야 하므로 주지 않는다. 진화 전이면 진화 재료부터 준다.</summary>
        public void GiveAwakeningMaterials()
        {
            string id = _session.Weapon.Current.Id;
            if (WeaponEvolution.StageOf(id, _session.Items, _session.Progress.Of(id)) == WeaponStage.Base)
            {
                GiveEvolutionMaterials();
            }

            WeaponProgress progress = _session.Progress.Of(id);
            foreach (AwakeningRequirement requirement in WeaponAwakening.RecipeOf(id))
            {
                switch (requirement.Kind)
                {
                    case AwakeningRequirementKind.Key:
                        GiveIfMissing(requirement.ItemId);
                        break;
                    case AwakeningRequirementKind.Family:
                        GiveFamilyItems(id, requirement.Count);
                        break;
                    case AwakeningRequirementKind.Deed:
                        WeaponAwakening.Record(id, progress, requirement.Deed, requirement.Count);
                        break;
                    case AwakeningRequirementKind.Luck:
                        WeaponAwakening.Record(id, progress, requirement.Deed, requirement.Count, () => 0.0);
                        break;
                }
            }

            _session.Log(CombatEventKind.Workshop, $"{id} 각성 재료 지급 (대가 재료 제외)");
        }

        private void GiveIfMissing(string itemId)
        {
            if (!_session.Items.Contains(itemId))
            {
                AcquireItem(itemId);
            }
        }

        // 도감에서 이 무기 계열로 세어지는 아이템을 필요한 수만큼 찾아 얻는다.
        private void GiveFamilyItems(string weaponId, int needed)
        {
            var probe = new CollectedItems();
            foreach (ItemDefinition item in ThreeBiomeCatalogData.Catalog.All)
            {
                if (WeaponEvolution.FamilyItemCount(weaponId, _session.Items) >= needed)
                {
                    return;
                }

                probe.Clear();
                probe.Add(item.Id);
                if (WeaponEvolution.FamilyItemCount(weaponId, probe) > 0 && !_session.Items.Contains(item.Id))
                {
                    AcquireItem(item.Id);
                }
            }
        }

        /// <summary>그 군계 전용 아이템을 아직 없는 것부터 <paramref name="count"/> 개 얻는다(군계 시너지 열 확인용).</summary>
        public void GiveBiomeItems(string biomeId, int count)
        {
            int given = 0;
            foreach (ItemDefinition item in ThreeBiomeCatalogData.Catalog.All)
            {
                if (given >= count)
                {
                    break;
                }

                if (item.BiomeId == biomeId && !_session.Items.Contains(item.Id) && AcquireItem(item.Id))
                {
                    given++;
                }
            }

            _session.Log(CombatEventKind.Workshop, $"{CombatSession.BiomeDisplayName(biomeId)} 아이템 {given}개 지급");
        }

        /// <summary>효과 표가 있는 누적 아이템 몇 개를 주고 발동 칸을 모두 한 번 켠다(발동 아이템 열 확인용).</summary>
        public void GiveActivityItems()
        {
            int given = 0;
            foreach (string id in ItemChainTerms.Ids)
            {
                if (given >= ActivityDemoCount)
                {
                    break;
                }

                _session.Items.Add(id);
                _session.Activity.Mark(id, Time.timeSinceLevelLoad);
                given++;
            }

            _session.Log(CombatEventKind.Workshop, $"효과 표 아이템 {given}개 지급·발동 표시");
        }

        /// <summary>가진 아이템의 발동 칸을 모두 다시 켠다.</summary>
        public void FireAllActivity()
        {
            for (int i = 0; i < _session.Items.Count; i++)
            {
                _session.Activity.Mark(_session.Items[i].Id, Time.timeSinceLevelLoad);
            }
        }

        private const int ActivityDemoCount = 12;

        /// <summary>보호막이 없으면 한 겹 준다.</summary>
        public void GiveShield()
        {
            _session.Log(CombatEventKind.Workshop, _session.Effects.GrantShield() ? "보호막 1겹 부여" : "보호막이 이미 있음");
        }

        /// <summary>플레이어를 <paramref name="height"/> 칸 위에서 떨어뜨린다.</summary>
        public void DropPlayer(float height)
        {
            _session.Log(CombatEventKind.Workshop, $"{height:0}칸 높이에서 낙하");
            _session.Player.DropFrom(height);
        }

        /// <summary>지금 장비·아이템·적 구성을 다음 재시작부터 시작 조건으로 쓴다(Play 를 끝내면 사라진다).</summary>
        public void UseCurrentAsSetup()
        {
            var items = new List<string>();
            for (int i = 0; i < _session.Items.Count; i++)
            {
                items.Add(_session.Items[i].Id);
            }

            _setupOverride = WorkshopSetup.From(_session.Weapon.Current.Id, new List<string>(), items, _enemyPlan);
            _session.Log(CombatEventKind.Workshop, $"현재 상태를 시작 조건으로 지정 · {_session.Weapon.Current.DisplayName} · 아이템 {items.Count}종 · {PlanSummary()}");
        }

        /// <summary>시작 조건을 Inspector 값으로 되돌린다.</summary>
        public void UseInspectorSetup()
        {
            _setupOverride = null;
            _session.Log(CombatEventKind.Workshop, "시작 조건을 Inspector 값으로 되돌림");
        }

        /// <summary>지금 소환 구성의 한 줄 설명.</summary>
        public string PlanSummary()
        {
            if (_enemyPlan.Count == 0)
            {
                return "적 없음";
            }

            var parts = new List<string>();
            foreach (WorkshopEnemyGroup group in _enemyPlan)
            {
                parts.Add(Describe(group));
            }

            return string.Join(", ", parts);
        }

        /// <summary>스폰 지점 이름.</summary>
        public string SpawnPointName(int index)
        {
            if (_host != null)
            {
                return "플레이어 앞";
            }

            return index >= 0 && index < _enemySpawns.Count && _enemySpawns[index] != null ? _enemySpawns[index].name : "-";
        }

        private Vector3 StartPosition => PlaceOnFloor(_playerStart.position);

        // 탐험 위에서는 플레이어 앞(화면 위쪽)으로 조금 떨어진 자리.
        private Vector3 DropPosition => _host != null
            ? _session.Player.Position + (ViewBasis.Up(_camera) * AttachedDropDistance)
            : OnFloor(_itemDrop.position);

        private const float AttachedDropDistance = 3f;

        private void HandleShortcuts(Keyboard keyboard)
        {
            if (keyboard == null)
            {
                return;
            }

            if (keyboard.f1Key.wasPressedThisFrame)
            {
                _panel.Open = !_panel.Open;
            }
            else if (keyboard.f2Key.wasPressedThisFrame)
            {
                Heal();
            }
            else if (keyboard.f3Key.wasPressedThisFrame)
            {
                RespawnEnemies();
            }
            else if (keyboard.f4Key.wasPressedThisFrame)
            {
                ClearEnemies();
            }
            else if (keyboard.f5Key.wasPressedThisFrame)
            {
                RestartBattle();
            }
        }

        private void Remember(CombatEvent entry)
        {
            _events.Add(entry);
            if (_events.Count > MaxEvents)
            {
                _events.RemoveAt(0);
            }
        }

        private void RemoveEnemies()
        {
            if (_host != null)
            {
                // 탐험의 적은 건드리지 않고 작업장이 소환한 것만 치운다.
                _session.Enemies.RemoveWhere(entry => entry.Id.StartsWith("workshop-", System.StringComparison.Ordinal));
                _session.ClearEnemyShots();
                return;
            }

            // 처치 기록까지 비워야 같은 구성이 다시 나온다.
            _session.Enemies.ResetRun();
            _session.Enemies.EnterFlatArena(transform);
            _session.ClearEnemyShots();
        }

        private void SetPlan(IReadOnlyList<WorkshopEnemyGroup> groups)
        {
            _enemyPlan.Clear();
            foreach (WorkshopEnemyGroup group in groups)
            {
                _enemyPlan.Add(new WorkshopEnemyGroup(group.Slug, group.Count, group.SpawnPoint));
            }
        }

        private void SummonPlan()
        {
            _usedAtPoint.Clear();
            foreach (WorkshopEnemyGroup group in _enemyPlan)
            {
                Summon(group);
            }
        }

        private void Summon(WorkshopEnemyGroup group)
        {
            EnemyKind spec = WorkshopCatalog.EnemyBySlug(group.Slug);
            if (spec == null || (_host == null && _enemySpawns.Count == 0))
            {
                Debug.LogWarning($"[CombatWorkshop] 소환할 수 없는 적: {group.Slug}", this);
                return;
            }

            int point = _host != null ? 0 : Mathf.Clamp(group.SpawnPoint, 0, _enemySpawns.Count - 1);
            while (_usedAtPoint.Count <= point)
            {
                _usedAtPoint.Add(0);
            }

            for (int i = 0; i < group.Count; i++)
            {
                Vector3 ground = _host != null
                    ? DropPosition + RingOffset(_usedAtPoint[point]++)
                    : OnFloor(_enemySpawns[point].position + RingOffset(_usedAtPoint[point]++));
                int number = CountOf(spec) + 1;
                var mutations = new EnemyMutationSet(group.Mutation);
                string name = mutations.Label(spec.Name);
                _session.Enemies.AddAt($"workshop-{++_serial}", spec, PlaceOnFloor(ground), number > 1 ? $"{name} {number}" : name, mutations);
            }
        }

        private int CountOf(EnemyKind spec)
        {
            int count = 0;
            foreach (BiomeEnemyField.SpawnEntry entry in _session.Enemies.Entries)
            {
                if (entry.Spec == spec)
                {
                    count++;
                }
            }

            return count;
        }

        private void DropWeapon(string weaponId, Vector3 position)
        {
            Weapon weapon = WeaponCatalog.ById(weaponId);
            if (weapon == null)
            {
                Debug.LogWarning($"[CombatWorkshop] 카탈로그에 없는 무기: {weaponId}", this);
                return;
            }

            _session.Pickups.DropWeapon(weapon, PlaceOnFloor(position));
        }

        private void ClearGradeSamples()
        {
            foreach (WeaponPickup sample in _gradeSamples)
            {
                if (sample != null)
                {
                    Destroy(sample.gameObject);
                }
            }

            _gradeSamples.Clear();
        }

        private void DrawGradeSampleLabels()
        {
            for (int i = 0; i < _gradeSamples.Count; i++)
            {
                if (_gradeSamples[i] != null)
                {
                    // 그림 끝(날)이 가리지 않게 견본 아래쪽에 적는다.
                    Vector3 below = _gradeSamples[i].transform.position - (ViewBasis.Up(_camera) * GradeSampleLabelDrop);
                    InteractPrompt.Draw(_camera, below, ItemGradeCatalog.DisplayName((ItemGrade)i));
                }
            }
        }

        private void PlaceChest(string biomeId, ChestOpener opener)
        {
            // 같은 자리에 겹치지 않게 앞서 놓은 상자는 치운다(탐험 위에서는 탐험의 상자를 지우지 않는다).
            if (_host == null)
            {
                _session.Chests.EnterFlatArena(transform, _chestSheet);
            }

            Vector3 ground = DropPosition + (ViewBasis.Right(_camera) * -2f);
            var spot = new ChestSpot($"workshop-chest-{++_serial}", default, ChestPlace.Surface, "workshop", biomeId);
            _session.Chests.AddAt(spot, PlaceOnFloor(ground), opener);
        }

        private ChestOpener OpenerFor(ItemDefinition item)
        {
            return new ChestOpener(new ItemCatalog(new[] { item }), _lootSeed, _session.Items);
        }

        private static string BiomeOf(ItemDefinition item) => item.BiomeId ?? BiomeMap.IdOf(BiomeKind.Grass);

        bool ICombatSurroundings.ReplacesFieldEnemies => false;

        bool ICombatSurroundings.TryStrikeMelee(Vector3 worldOrigin, CombatVector origin, CombatVector facing, float range, int damage) => false;

        void ICombatSurroundings.StrikeProjectile(PlayerProjectile projectile, float groundY)
        {
        }

        bool ICombatSurroundings.BlocksEnemyShot(Projectile shot)
        {
            return BlocksOn && shot.HasSweep && _blocks.BlocksFlight(shot.SweepFrom, shot.Position, EnemyShotAltitude);
        }

        // 바닥 가장자리도 벽으로 친다.
        float ICombatSurroundings.GroundHeightAt(CombatVector point, float level)
        {
            return point.X > _arena.min.x && point.X < _arena.max.x && point.Z > _arena.min.z && point.Z < _arena.max.z
                ? _arena.max.y + BlockHeightAt(point)
                : level + ArenaWallHeight;
        }

        // 적 그림은 서 있는 높이가 고정이라 턱에도 올라가지 않는다.
        CombatVector ICombatSurroundings.StopAtWalls(CombatVector from, CombatVector to, float radius)
        {
            return BlocksOn ? _blocks.Slide(from, to, Mathf.Min(radius, PlacedBodyRadius), 0f) : to;
        }

        // 씬의 상자를 탐험 지형과 같은 크기의 칸으로 바꾼다.
        private void BuildBlocks()
        {
            const float Cell = SlotScale.BlockSize;
            _blocks = new ArenaBlocks(
                _arena.min.x, _arena.min.z, Mathf.CeilToInt(_arena.size.x / Cell), Mathf.CeilToInt(_arena.size.z / Cell), Cell);
            if (_blockRoot == null)
            {
                return;
            }

            foreach (Renderer box in _blockRoot.GetComponentsInChildren<Renderer>())
            {
                Bounds bounds = box.bounds;
                _blocks.Raise(new CombatVector(bounds.min.x, bounds.min.z), new CombatVector(bounds.max.x, bounds.max.z), bounds.max.y - _arena.max.y);
                box.enabled = false;
            }

            _look.BuildBlocks(_blocks);
            ShowBlocks(true);
        }

        private void ShowBlocks(bool on)
        {
            BlocksOn = on && _blockRoot != null;
            _look.ShowBlocks(BlocksOn);
        }

        // 탐험처럼 늘 비우면 얇은 벽은 앞에 서기만 해도 속이 뚫려 보인다. 몸의 어느 쪽이든 실제로 가려질 때만 비운다.
        private bool IsPlayerHidden()
        {
            if (!BlocksOn)
            {
                return false;
            }

            Transform view = _camera.transform;
            Vector3 feet = _session.Player.Position;
            for (int side = -1; side <= 1; side++)
            {
                for (float up = HiddenSampleSpacing; up <= PlayerViewHeight; up += HiddenSampleSpacing)
                {
                    if (IsBehindBlock(feet + (view.right * (side * PlayerBodyRadius)) + (Vector3.up * up), -view.forward))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private bool IsBehindBlock(Vector3 point, Vector3 towardCamera)
        {
            for (float distance = HiddenSampleSpacing; distance <= HiddenSearchDistance; distance += HiddenSampleSpacing)
            {
                Vector3 at = point + (towardCamera * distance);
                if (_arena.max.y + _blocks.HeightAt(new CombatVector(at.x, at.z)) > at.y)
                {
                    return true;
                }
            }

            return false;
        }

        private float BlockHeightAt(CombatVector point) => BlocksOn ? _blocks.HeightAt(point) : 0f;

        private Vector3 MovePlayer(Vector3 wanted)
        {
            Vector3 from = _session.Player.Position;
            Vector3 inside = ClampToArena(wanted);
            if (BlocksOn)
            {
                CombatVector reached = _blocks.Slide(
                    new CombatVector(from.x, from.z), new CombatVector(inside.x, inside.z), PlayerBodyRadius, _session.Player.FlatReach - _arena.max.y);
                inside = new Vector3(reached.X, inside.y, reached.Z);
            }

            return new Vector3(inside.x, from.y, inside.z);
        }

        private float PlayerFloorAt(Vector3 position)
        {
            float reach = _session.Player.FlatReach - _arena.max.y;
            return _arena.max.y + (BlocksOn ? _blocks.FloorUnder(new CombatVector(position.x, position.z), PlayerFootRadius, reach) : 0f);
        }

        // 새로 놓는 것이 벽 속에 들어가지 않게 가장 가까운 빈 바닥에 놓는다.
        private Vector3 PlaceOnFloor(Vector3 position)
        {
            if (_host != null)
            {
                return position;
            }

            Vector3 inside = ClampToArena(position);
            if (!BlocksOn)
            {
                return inside;
            }

            CombatVector open = _blocks.NearestOpen(new CombatVector(inside.x, inside.z), PlacedBodyRadius, 0f);
            return new Vector3(open.X, inside.y, open.Z);
        }

        private string Describe(WorkshopEnemyGroup group)
        {
            EnemyKind spec = WorkshopCatalog.EnemyBySlug(group.Slug);
            string name = spec != null ? new EnemyMutationSet(group.Mutation).Label(spec.Name) : group.Slug;
            return $"{name} ×{group.Count}";
        }

        private static Vector3 RingOffset(int index)
        {
            if (index == 0)
            {
                return Vector3.zero;
            }

            int ring = 1 + ((index - 1) / EnemiesPerRing);
            float angle = (index - 1) % EnemiesPerRing * (Mathf.PI * 2f / EnemiesPerRing);
            return new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * (EnemySpacing * ring);
        }

        // 바닥 윗면 높이에 맞춘다. 지점을 Scene 뷰에서 위아래로 움직여도 평지에 선다.
        private Vector3 OnFloor(Vector3 position) => _host != null ? position : new(position.x, _arena.max.y, position.z);

        private Vector3 ClampToArena(Vector3 position)
        {
            return new Vector3(
                Mathf.Clamp(position.x, _arena.min.x + ArenaMargin, _arena.max.x - ArenaMargin),
                _arena.max.y,
                Mathf.Clamp(position.z, _arena.min.z + ArenaMargin, _arena.max.z - ArenaMargin));
        }
    }
}
