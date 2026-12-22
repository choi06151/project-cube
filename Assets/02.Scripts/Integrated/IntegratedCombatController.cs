using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Loot;
using CUBE.Player;
using CUBE.Shared;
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
    public sealed class IntegratedCombatController : MonoBehaviour, ISlotDetailExtension, ICombatSurroundings
    {
        // PROVISIONAL(확정 아님): 시작 자리로 찾는 평지 한 변.
        private const int FlatSpotSize = 12;

        // 투척물의 중복 타격을 막는 번호. 일반 적의 CombatId 와 겹치지 않게 음수를 쓴다.
        private const int CoreTargetId = -9999;
        private const int MinibossTargetId = -8888;
        private const float ArenaWallHeight = 10f;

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
        [SerializeField] private Texture2D _swingArcTexture;

        private readonly MinibossEncounterView _miniboss = new();
        private readonly CoreBossArenaView _coreArena = new();
        private readonly SignatureBuildingView _signatureBuildings = new();
        private readonly GroundGimmickView _gimmicks = new();
        private readonly List<Vector3> _actorPositions = new();
        private bool _strikeHandled;
        private readonly CaveExplorationView _caveExploration = new();
        private readonly ExplorationNightField _night = new();
        private float _mixingDegree;

        private WorldSelectView _worldView;
        private SlotExplorer _explorer;
        // 무기·아이템·적·피격 전투 본체. 전투 작업장과 같은 코드를 쓴다.
        private CombatSession _combat;
        // 외형 후보 시트(탐험가 후보 전환). null 이면 장면에 연결된 원래 시트를 쓴다. 다시 진입해 플레이어를 새로 만들 때도 유지한다.
        private Texture2D _appearanceOverride;
        private IReadOnlyList<ChestSpot> _chestPlan;
        private IReadOnlyList<WeaponSpawnSpot> _weaponPlan;
        private CoreEntrancePlan _coreEntrancePlan;
        private SignatureBuildingPlan _buildingPlan;
        private CaveRoomThemePlan _caveThemePlan;

        // 확대 연출 중 미리 계산한 진입 계획(PrepareEnter). 같은 지형·군계 객체용일 때만 Enter 가 쓴다.
        private object _preTerrain;
        private object _preBiomes;
        private IReadOnlyList<ChestSpot> _preChest;
        private IReadOnlyList<WeaponSpawnSpot> _preWeapon;
        private CoreEntrancePlan _preCore;
        private CaveRoomThemePlan _preCave;
        private int _preStep;
        private bool _preReady;
        private Texture2D _chestSheet;
        private ChestOpener _opener;
        private int _runSeed;
        private float _playerWetRemaining;
        private readonly BurnAccumulator _burn = new();
        private ExplorationAudio _audio;

        /// <summary>이번 판에 모은 누적 아이템 목록.</summary>
        public CUBE.Inventory.CollectedItems Items => Combat.Items;

        /// <summary>탐험의 낮과 밤 시계(한 판). 화면 연출(해·하늘·안개)이 읽는다.</summary>
        public DayClock Clock => _night.Clock;

        /// <summary>켜진 모닥불의 바닥 위치를 담는다(화면 연출의 국소 광원용).</summary>
        public void CollectLitCampfires(List<Vector3> into) => _night.CollectLitCampfires(into);

        /// <summary>지금 전투 본체(아직 만들기 전이면 null). 작업장이 실제 탐험 위에 붙을 때 쓴다.</summary>
        internal CombatSession ActiveCombat => _combat;

        private CombatSession Combat => _combat ??= new CombatSession(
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

        /// <summary>장면에 연결된 원래 플레이어 시트(탐험가 후보 전환 뒤 복원에 쓴다).</summary>
        public Texture2D OriginalPlayerSheet => _playerSheet;

        /// <summary>플레이어 외형(시트)만 바꾼다. null 이면 원래 시트로 복원한다. 이동·타격 범위 계산은 그대로다.</summary>
        public void SetPlayerAppearance(Texture2D sheet)
        {
            _appearanceOverride = sheet;
            Texture2D shown = sheet != null ? sheet : DefaultPlayerSheet;
            bool isDefault = shown == _defaultSheet;
            Combat.Player?.SetSheet(
                shown,
                isDefault ? Resources.Load<Texture2D>(DiagonalSheetResource) : null,
                isDefault ? Resources.Load<Texture2D>(DashDustResource) : null);
            if (Combat.WeaponView != null)
            {
                Combat.WeaponView.SetPlayerSheet(shown);
                // 새 주인공은 무기를 쥐지 않고 띄운다(부유 무기, 2026-12-18 결정).
                Combat.WeaponView.SetFloating(shown == _defaultSheet);
            }

            if (Combat.CoreView != null)
            {
                Combat.CoreView.SetVisible(shown == _defaultSheet);
            }
        }

        private const string AshenCandidatePath = "Assets/03.Art/Player/AshenCandidate/ashen_idle_sheet.png";
        private Texture2D _ashenCandidate;

        // PROVISIONAL(확정 아님): 본체 Idle 후보 A·B 화면 비교(F2 모드 4·5). 32 PPU 크기로 보이게 배율을 맞춘다.
        private const int IdleCandidateFirstMode = 4;
        private const string IdleCandidatePathFormat = "Assets/03.Art/Candidates/player-idle-v4/idle_{0}_sheet.png";
        private const float IdleCandidateVisualScale = (28f / 32f) / SlotExplorer.ExplorationScale;

        // 기본 주인공 시트(디렉터 지정 2026-12-21). 칸 크기는 시트가 정하며 화면 키는 이전 탐험가와 같다.
        private const string DefaultSheetResource = "Player/player_default";
        private const string DiagonalSheetResource = "Player/player_default_diagonal";
        private const string DashDustResource = "Player/dash_dust";
        private const int ExplorerMode = 6;
        private Texture2D _defaultSheet;

        private Texture2D DefaultPlayerSheet
        {
            get
            {
                if (_defaultSheet == null)
                {
                    _defaultSheet = Resources.Load<Texture2D>(DefaultSheetResource);
                }

                return _defaultSheet != null ? _defaultSheet : _playerSheet;
            }
        }

        // PROVISIONAL(확정 아님): 디렉터 평가 "플레이어가 조금 더 커도 됨" 에 따른 시험 배율.
        private const float AshenVisualScale = 1.3f;
        private const float ModelVisualScale = 1.0f;

        // PROVISIONAL(확정 아님): 외형 방식 비교 시험. F2 로 순환한다. 채택 뒤에는 이 블록·PlayerModel3D·AshenCandidate 폴더를 정리한다.
        // 0 원래 탐험가(2D) → 1 Ashen 도트(2D, 굵은 도트) → 2 복셀 3D → 3 로우폴리 툰 3D
        private static readonly string[] BodyModeNames =
        {
            "새 주인공(기본, 부유 무기)", "Ashen 후보(2D 도트, 굵게)", "복셀 3D 모델", "로우폴리 툰 3D 모델",
            "Idle 후보 A(원화 전신)", "Idle 후보 B(시트 인게임)", "원래 탐험가(2D 도트)",
        };

        private int _bodyMode;

        // PROVISIONAL(확정 아님): 카메라 구도 비교 시험. F1 로 순환한다. 피치(도)·화면 반높이(월드)·세로 시야각(도).
        // 반높이 기본은 SlotExplorer.DefaultViewHalfHeightValue(6.4). 가까운 구도는 줌 하한(ViewLimitScale)을 낮춰 허용한다.
        private readonly struct CameraPreset
        {
            public CameraPreset(string name, float pitch, float halfHeight, float fieldOfView)
            {
                Name = name;
                Pitch = pitch;
                HalfHeight = halfHeight;
                FieldOfView = fieldOfView;
            }

            public string Name { get; }

            public float Pitch { get; }

            public float HalfHeight { get; }

            public float FieldOfView { get; }
        }

        private static readonly CameraPreset[] CameraPresets =
        {
            new("기본 쿼터뷰", SlotExplorer.DetailPitch, 0f, 0f),
            new("낮은 추적형 3인칭", 14f, 3.2f, 50f),
            new("근접 어깨너머", 20f, 2.2f, 42f),
            new("높은 탑다운", 62f, 4.5f, 30f),
        };

        private int _cameraPreset;
        private SlotExplorer _cameraAppliedTo;

        private void ApplyCameraPreset(SlotExplorer explorer)
        {
            if (explorer == null)
            {
                return;
            }

            CameraPreset preset = CameraPresets[_cameraPreset];
            _cameraAppliedTo = explorer;
            explorer.PitchDegrees = preset.Pitch;
            explorer.FieldOfViewOverride = preset.FieldOfView;
            explorer.ViewLimitScale = preset.HalfHeight > 0f ? 0.3f : 1f;
            explorer.OverrideViewHalfHeight(preset.HalfHeight > 0f ? preset.HalfHeight : SlotExplorer.DefaultViewHalfHeightValue);
        }

        // 임시 시험(2026-12-18): 기본 구도가 아닐 때 마우스로 시점을 돌린다(좌우 = 방위각, 상하 = 피치). 커서는 잠기고 Esc 로 풀린다.
        // F1 로 다음 구도를 고르면 다시 잠긴다. PROVISIONAL(확정 아님).
        private const float MouseLookDegreesPerPixel = 0.12f;
        private const float MouseLookMinPitch = 6f;
        private const float MouseLookMaxPitch = 80f;
        private bool _mouseLookReleased;

        private bool TickMouseLook(SlotExplorer explorer, Keyboard keyboard)
        {
            bool wanted = _cameraPreset != 0
                && !_coreArena.IsInBossArena
                && !_mouseLookReleased
                && _worldView != null
                && !_worldView.MapOpen;
            Mouse mouse = Mouse.current;
            if (keyboard != null && keyboard.f1Key.wasPressedThisFrame)
            {
                _mouseLookReleased = false;
                wanted = _cameraPreset != 0 && !_coreArena.IsInBossArena && _worldView != null && !_worldView.MapOpen;
            }
            else if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                _mouseLookReleased = true;
                wanted = false;
            }

            Cursor.lockState = wanted ? CursorLockMode.Locked : CursorLockMode.None;
            if (!wanted || mouse == null)
            {
                return false;
            }

            Vector2 delta = mouse.delta.ReadValue();
            _worldView.AdjustCameraYaw(delta.x * MouseLookDegreesPerPixel);
            explorer.PitchDegrees = Mathf.Clamp(explorer.PitchDegrees - (delta.y * MouseLookDegreesPerPixel), MouseLookMinPitch, MouseLookMaxPitch);
            return true;
        }

        private void CycleBodyMode()
        {
            _bodyMode = (_bodyMode + 1) % BodyModeNames.Length;
            ApplyBodyMode();
            Debug.Log($"플레이어 외형 [{_bodyMode}]: {BodyModeNames[_bodyMode]} (F2 로 다음)");
        }

        private void ApplyBodyMode()
        {
            Texture2D sheet = null;
#if UNITY_EDITOR
            if (_bodyMode == 1)
            {
                _ashenCandidate ??= UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(AshenCandidatePath);
                sheet = _ashenCandidate;
            }
            else if (_bodyMode == ExplorerMode)
            {
                sheet = _playerSheet;
            }
            else if (_bodyMode >= IdleCandidateFirstMode)
            {
                string variant = _bodyMode == IdleCandidateFirstMode ? "A" : "B";
                sheet = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(string.Format(IdleCandidatePathFormat, variant));
            }
#endif
            SetPlayerAppearance(sheet);
            DetailPlayer player = Combat.Player;
            if (player == null)
            {
                return;
            }

            player.SetBodyStyle(_bodyMode switch
            {
                2 => PlayerBodyStyle.VoxelModel,
                3 => PlayerBodyStyle.LowPolyToon,
                _ => PlayerBodyStyle.Sprite,
            });
            player.VisualScale = _bodyMode switch
            {
                1 => AshenVisualScale,
                ExplorerMode => ModelVisualScale,
                >= IdleCandidateFirstMode => IdleCandidateVisualScale,
                _ => ModelVisualScale,
            };
        }

        /// <summary>큰 블록 시험 프리셋이 이동 속도 배율을 정한다(기본 1). 규칙에는 쓰이지 않는다. PROVISIONAL(확정 아님).</summary>
        public void SetPreviewSpeedScale(float scale)
        {
            if (Combat.Player != null)
            {
                Combat.Player.PreviewSpeedScale = scale;
            }
        }

        /// <summary>
        /// 시안 전환으로 지형 읽는 높이가 달라진 뒤 플레이어·적·바닥 무기·상자를 새 땅에 다시 앉힌다(체력·장비·모은 아이템은 그대로).
        /// </summary>
        public void ReseatOnTerrainChange()
        {
            if (_explorer == null || Combat.Player == null)
            {
                return;
            }

            _explorer.RestandAfterTerrainChange();
            Combat.Player.Reset(_explorer.Focus);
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
            _swingArcTexture = swingArcTexture;
        }

        /// <inheritdoc />
        public bool IsEntering => _enterStage >= 0 && !_enterNonBlocking;

        public void EnterSlot(SlotExplorer explorer, Camera camera)
        {
            Enter(explorer, keepState: false);
        }

        public void ChangeFace(SlotExplorer explorer, Camera camera)
        {
            StepEnterContent(0f);
            if (_explorer != explorer)
            {
                Enter(explorer, keepState: Combat.PlayerHealth != null);
                return;
            }

            // 면 전환의 내용 배치(적·건물 등 약 0.7초)는 한 프레임에 하지 않고 프레임당 한도 안에서 나눠 한다.
            // 구름 로딩 때와 달리 걷기는 멈추지 않는다(내용 갱신만 끝날 때까지 건너뜀). 새로 생긴 오브젝트는 생길 때마다 자라나기를 건다.
            _growFrom = transform.childCount;
            BeginEnterContent(explorer, false);
            _enterNonBlocking = true;
        }

        public void TickSlot(SlotExplorer explorer, Camera camera, float deltaTime)
        {
            if (Combat.Player == null || Combat.PlayerHealth == null)
            {
                return;
            }

            if (_enterStage >= 0 && _enterNonBlocking)
            {
                bool done = StepEnterContent(FaceChangeContentMilliseconds);
                FaceContentGrowIn.Apply(transform, _growFrom);
                _growFrom = transform.childCount;
                if (done)
                {
                    _enterNonBlocking = false;
                }
            }
            else if (_enterStage >= 0 && !StepEnterContent(EnterContentMilliseconds))
            {
                _combat.PresentPlayer(camera);
                return;
            }

            Keyboard keyboard = CombatInput.KeyboardCaptured != null && CombatInput.KeyboardCaptured() ? null : Keyboard.current;
            GameRun run = _worldView != null ? _worldView.Run : null;
            if (run != null && (run.Phase == RunPhase.Victory || run.Phase == RunPhase.Defeat))
            {
                Cursor.lockState = CursorLockMode.None;
                if (keyboard != null && keyboard.enterKey.wasPressedThisFrame)
                {
                    TriggerNewGame();
                }

                return;
            }

            // 개발·디렉터 빠른 확인용: F8 로 최종 코어 보스전 즉시 진입, F9 로 새 게임.
            if (keyboard != null && keyboard.f8Key.wasPressedThisFrame && !keyboard.shiftKey.isPressed && !_coreArena.IsInBossArena)
            {
                StartCoreBossBattle();
                return;
            }

            if (keyboard != null && keyboard.f9Key.wasPressedThisFrame)
            {
                TriggerNewGame();
                return;
            }

            // 임시 시험(2026-12-18): F1 로 카메라 구도를 순환한다. 새 슬롯 탐험기에는 현재 구도를 다시 적용한다.
            if (keyboard != null && keyboard.f1Key.wasPressedThisFrame)
            {
                _cameraPreset = (_cameraPreset + 1) % CameraPresets.Length;
                ApplyCameraPreset(explorer);
                Debug.Log($"카메라 구도 [{_cameraPreset}]: {CameraPresets[_cameraPreset].Name} (F1 로 다음)");
            }
            else if (_cameraPreset != 0 && !ReferenceEquals(_cameraAppliedTo, explorer))
            {
                ApplyCameraPreset(explorer);
            }

            // 임시 시험(2026-12-18): F2 로 플레이어 외형 방식을 순환한다(2D 도트 ×2, 3D 모델 ×2).
            if (keyboard != null && keyboard.f2Key.wasPressedThisFrame)
            {
                CycleBodyMode();
            }

            // 임시 시험(2026-12-21): T 로 만들어 둔 주무기를 차례로 바꿔 든다(Shift+T 는 이전). 기본 주인공 외형에서만 켠다.
            _combat.MotionBodyAllowed = _bodyMode == 0 && _appearanceOverride == null;
            if (keyboard != null && keyboard.tKey.wasPressedThisFrame)
            {
                _combat.CycleTestWeapon(keyboard.shiftKey.isPressed ? -1 : 1);
            }

            // 임시 시험(2026-12-22): U 로 유물 시험판을 여닫는다.
            if (keyboard != null && keyboard.uKey.wasPressedThisFrame)
            {
                _combat.RelicPanelOpen = !_combat.RelicPanelOpen;
            }

            bool mouseLook = TickMouseLook(explorer, keyboard);
            _combat.TickTimers(deltaTime);
            deltaTime = _combat.AdvanceFeel(deltaTime);
            Vector3 surfaceNormal = _coreArena.IsInBossArena ? Vector3.up : explorer.SurfaceNormal;
            PlayerInput input = CombatInput.Read(keyboard, Mouse.current, _combat.Player.Position, surfaceNormal, camera, out Vector3 worldAim, mouseLook);
            if (_worldView != null && _worldView.MapOpen)
            {
                // 큰 지도(M)를 연 동안의 클릭은 목적지 찍기다. 공격으로 쓰지 않는다.
                input.Attack = false;
                input.AttackHeld = false;
            }

            if (Mouse.current != null && _combat.RelicPanelCovers(Mouse.current.position.ReadValue()))
            {
                input.Attack = false;
                input.AttackHeld = false;
            }

            input = _combat.TickWeaponMotion(input, camera, deltaTime);
            input = _combat.FilterCharge(input, deltaTime);
            bool isWind = !_coreArena.IsInBossArena && explorer.StandingWeather == WeatherKind.WindStorm && !explorer.IsUnderRoof;
            _combat.ApplyInput(input, worldAim, isWind, deltaTime);
            if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
            {
                _combat.TryUseCoreSkill();
            }

            if (_coreArena.IsInBossArena)
            {
                TickCoreBossMode(input, camera, deltaTime);
                _combat.ShakeCamera(camera);
            }
            else
            {
                TickExplorationMode(explorer, input, keyboard, camera, deltaTime);
            }

            _combat.PresentPlayer(camera);
        }

        public void CameraPlaced(Camera camera) => _combat?.ShakeCamera(camera);

        public void ExitSlot()
        {
            // 나눠 하던 면 내용 배치가 남았으면 버린다(아래에서 전부 치운다).
            _enterStage = -1;
            _enterNonBlocking = false;
            _enterExplorer = null;
            if (_worldView != null && _worldView.WeatherFx != null)
            {
                _worldView.WeatherFx.LightningStruck -= OnLightningStruck;
            }

            if (_worldView != null)
            {
                _worldView.ExternalArenaActive = false;
            }

            Cursor.lockState = CursorLockMode.None;
            Combat.Leave();
            _miniboss.ClearFace();
            _coreArena.ClearGates();
            _coreArena.EndArena();
            _signatureBuildings.ClearFace();
            _gimmicks.ClearFace();
            _caveExploration.ClearFace();
            _night.ClearFace();

            if (_explorer != null)
            {
                _explorer.SetDefaultSpriteVisible(true);
                _explorer = null;
            }
        }

        private void Enter(SlotExplorer explorer, bool keepState)
        {
            if (_explorer != null)
            {
                ExitSlot();
            }

            _worldView = GetComponent<WorldSelectView>();
            _explorer = explorer;

            bool isNewSeedRun = _opener == null || _runSeed != explorer.Seed || !keepState;
            if (isNewSeedRun)
            {
                _runSeed = explorer.Seed;
                Combat.ResetRun();
                _miniboss.ResetRun();
                _playerWetRemaining = 0f;

                _opener = new ChestOpener(ThreeBiomeCatalogData.Catalog, _runSeed, Items);
                // 확대 연출 중 PrepareEnter 가 미리 계산해 둔 계획이 같은 지형·군계용이면 그대로 쓴다(한 프레임에 약 90ms 를 아낀다).
                bool prepared = _preReady && ReferenceEquals(_preTerrain, explorer.Terrain) && ReferenceEquals(_preBiomes, explorer.Biomes);
                _chestPlan = prepared ? _preChest : ChestPlanner.Plan(explorer.Terrain, explorer.Biomes);
                _weaponPlan = prepared ? _preWeapon : WeaponSpawnPlanner.Plan(explorer.Terrain, explorer.Biomes);
                _coreEntrancePlan = prepared ? _preCore : CoreEntrancePlan.ForTerrain(explorer.Terrain);
                _buildingPlan = _worldView != null && _worldView.Buildings != null
                    ? _worldView.Buildings
                    : SignatureBuildingPlan.ForTerrain(explorer.Terrain, explorer.Biomes);
                _caveThemePlan = prepared ? _preCave : CaveRoomThemePlan.ForTerrain(explorer.Terrain, _coreEntrancePlan);
                ClearPreparedPlans();

                // 혼합도 난이도(PRD 2026-12-14): 배치를 확정한 최종 배치로 한 번 정한다.
                _mixingDegree = explorer.Biomes != null ? MixingDegree.Of(explorer.Biomes, explorer.Placement) : 0f;
                _night.ResetRun(_runSeed);
            }

            Vector3 startSpot = keepState
                ? explorer.Focus
                : explorer.TryFindFlatSpot(FlatSpotSize, 48, out Vector3 flatSpot) ? flatSpot : explorer.Focus;
            if (!keepState && !explorer.TrySetPosition(startSpot))
            {
                explorer.TrySetPosition(explorer.Focus);
            }

            _combat.Enemies.Difficulty = MixingDifficulty.For(EnemyTier.Normal, _mixingDegree);
            _combat.Enemies.CanAppearAt = _night.CanAppearAt;
            _miniboss.Difficulty = MixingDifficulty.For(EnemyTier.Miniboss, _mixingDegree);

            explorer.SetDefaultSpriteVisible(false);
            Texture2D bodySheet = _appearanceOverride != null ? _appearanceOverride : DefaultPlayerSheet;
            Combat.CreatePlayer(explorer.Focus, bodySheet);
            SetPlayerAppearance(_appearanceOverride);
            if (_bodyMode != 0)
            {
                ApplyBodyMode();
            }

            if (_worldView != null && _worldView.WeatherFx != null)
            {
                _worldView.WeatherFx.LightningStruck += OnLightningStruck;
            }

            _chestSheet = Resources.Load<Texture2D>("Chest/chest_grass") ?? Resources.Load<Texture2D>("Chest/grass");
            BeginEnterContent(explorer, isNewSeedRun);
        }

        // 면 내용(적·픽업·상자·건물 등) 배치는 지형을 처음 읽어 한 프레임에 약 200ms 걸린다. 단계로 나눠 TickSlot 이 프레임당 시간 한도 안에서 이어 한다.
        // 끝날 때까지 TickSlot 은 전투·이동 갱신을 건너뛴다(아직 없는 내용을 갱신하지 않게). PROVISIONAL(확정 아님): 한도.
        // 구름 로딩이 화면을 가리는 동안만 쓰므로 한도를 넉넉히 둔다(구름이 계속 움직일 정도).
        private const float EnterContentMilliseconds = 12f;
        private const int EnterStageCount = 9;
        private SlotExplorer _enterExplorer;
        private bool _enterStarters;
        private int _enterStage = -1;

        // 면 전환 중 나눠 채우는 중인가(걷기는 계속). PROVISIONAL(확정 아님): 프레임당 한도(ms).
        private const float FaceChangeContentMilliseconds = 6f;
        private bool _enterNonBlocking;
        private int _growFrom;
        private bool _enterChestsBegun;
        private bool _enterEnemiesBegun;
        private bool _enterBuildingsBegun;
        private bool _enterNightBegun;

        private void BeginEnterContent(SlotExplorer explorer, bool placeStarters)
        {
            _enterExplorer = explorer;
            _enterStarters = placeStarters;
            _enterStage = 0;
            _enterChestsBegun = false;
            _enterEnemiesBegun = false;
            _enterBuildingsBegun = false;
            _enterNightBegun = false;
        }

        /// <summary>이번 단계 호출에 남은 시간(ms). 한도가 0 이하(끝까지)면 0, 아니면 최소 1ms.</summary>
        private static float RemainingMilliseconds(long start, float maxMilliseconds)
        {
            if (maxMilliseconds <= 0f)
            {
                return 0f;
            }

            float used = (System.Diagnostics.Stopwatch.GetTimestamp() - start) * 1000f / System.Diagnostics.Stopwatch.Frequency;
            return Mathf.Max(1f, maxMilliseconds - used);
        }

        /// <summary>대기 중인 면 내용 배치를 시간 한도 안에서 이어 한다. 한도가 0 이하면 끝까지 한다.</summary>
        /// <returns>모두 끝났으면 true.</returns>
        private bool StepEnterContent(float maxMilliseconds)
        {
            if (_enterStage < 0)
            {
                return true;
            }

            long start = System.Diagnostics.Stopwatch.GetTimestamp();
            long limit = (long)(maxMilliseconds * System.Diagnostics.Stopwatch.Frequency / 1000f);
            SlotExplorer explorer = _enterExplorer;
            while (_enterStage < EnterStageCount)
            {
                switch (_enterStage)
                {
                    case 0:
                        if (!_enterEnemiesBegun)
                        {
                            _combat.Enemies.BeginEnter(explorer, transform);
                            _enterEnemiesBegun = true;
                        }

                        if (!_combat.Enemies.StepEnter(RemainingMilliseconds(start, maxMilliseconds)))
                        {
                            return false;
                        }

                        break;
                    case 1:
                        _combat.Pickups.EnterFace(explorer, transform, _weaponPlan, _branchSprite, explorer.Focus, _enterStarters);
                        break;
                    case 2:
                        if (_chestSheet != null && _chestPlan != null && _opener != null)
                        {
                            if (!_enterChestsBegun)
                            {
                                _combat.Chests.BeginEnter(explorer, transform, _chestSheet, _chestPlan, _opener);
                                _enterChestsBegun = true;
                            }

                            if (!_combat.Chests.StepEnter(RemainingMilliseconds(start, maxMilliseconds)))
                            {
                                return false;
                            }
                        }

                        break;
                    case 3:
                        _miniboss.EnterFace(explorer, transform);
                        break;
                    case 4:
                        _coreArena.EnterFace(explorer, transform, _coreEntrancePlan);
                        break;
                    case 5:
                        if (!_enterBuildingsBegun)
                        {
                            _signatureBuildings.BeginEnter(transform);
                            _enterBuildingsBegun = true;
                        }

                        if (!_signatureBuildings.StepEnter(explorer, _buildingPlan, RemainingMilliseconds(start, maxMilliseconds)))
                        {
                            return false;
                        }

                        break;
                    case 6:
                        _gimmicks.EnterFace(transform);
                        break;
                    case 7:
                        _caveExploration.EnterFace(explorer, transform, _caveThemePlan);
                        break;
                    case 8:
                        if (!_enterNightBegun)
                        {
                            _night.BeginEnter(explorer, transform);
                            _enterNightBegun = true;
                        }

                        if (!_night.StepEnter(RemainingMilliseconds(start, maxMilliseconds)))
                        {
                            return false;
                        }

                        break;
                }

                _enterStage++;
                if (limit > 0 && System.Diagnostics.Stopwatch.GetTimestamp() - start >= limit)
                {
                    break;
                }
            }

            if (_enterStage < EnterStageCount)
            {
                return false;
            }

            _enterStage = -1;
            _enterExplorer = null;
            return true;
        }

        /// <summary>
        /// 확대 연출 중 프레임마다 한 단계씩 불러, 탐험 진입에 쓸 계획(상자·무기·코어 입구·동굴 방)을 미리 계산한다.
        /// 지형을 처음 읽는 계산이라 한 번에 하면 진입 프레임이 약 90ms 멈춘다.
        /// </summary>
        /// <returns>모두 끝났으면 true.</returns>
        public bool PrepareEnter(SlotExplorer explorer)
        {
            if (explorer == null)
            {
                return true;
            }

            if (!ReferenceEquals(_preTerrain, explorer.Terrain) || !ReferenceEquals(_preBiomes, explorer.Biomes))
            {
                ClearPreparedPlans();
                _preTerrain = explorer.Terrain;
                _preBiomes = explorer.Biomes;
            }

            switch (_preStep)
            {
                case 0:
                    _preChest = ChestPlanner.Plan(explorer.Terrain, explorer.Biomes);
                    break;
                case 1:
                    _preWeapon = WeaponSpawnPlanner.Plan(explorer.Terrain, explorer.Biomes);
                    break;
                case 2:
                    _preCore = CoreEntrancePlan.ForTerrain(explorer.Terrain);
                    break;
                case 3:
                    _preCave = CaveRoomThemePlan.ForTerrain(explorer.Terrain, _preCore);
                    _preReady = true;
                    break;
            }

            if (_preStep < 4)
            {
                _preStep++;
            }

            return _preReady;
        }

        private void ClearPreparedPlans()
        {
            _preReady = false;
            _preStep = 0;
            _preTerrain = null;
            _preBiomes = null;
            _preChest = null;
            _preWeapon = null;
            _preCore = null;
            _preCave = null;
        }

        private void RefreshFaceContent(SlotExplorer explorer, bool placeStarters)
        {
            long t = System.Diagnostics.Stopwatch.GetTimestamp();
            void Mark(string label)
            {
                long now = System.Diagnostics.Stopwatch.GetTimestamp();
                double ms = (now - t) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
                t = now;
                if (ms > 20.0)
                {
                    VoxelWorldNotes.Add($"[FaceContent] {label} {ms:F0} ms");
                }
            }

            _combat.Enemies.EnterFace(explorer, transform);
            Mark("Enemies");
            _combat.Pickups.EnterFace(explorer, transform, _weaponPlan, _branchSprite, explorer.Focus, placeStarters);
            Mark("Pickups");
            if (_chestSheet != null && _chestPlan != null && _opener != null)
            {
                _combat.Chests.Enter(explorer, transform, _chestSheet, _chestPlan, _opener);
            }

            Mark("Chests");
            _miniboss.EnterFace(explorer, transform);
            Mark("Miniboss");
            _coreArena.EnterFace(explorer, transform, _coreEntrancePlan);
            Mark("CoreArena");
            _signatureBuildings.EnterFace(explorer, transform, _buildingPlan);
            Mark("Buildings");
            _gimmicks.EnterFace(transform);
            Mark("Gimmicks");
            _caveExploration.EnterFace(explorer, transform, _caveThemePlan);
            Mark("Caves");
            _night.EnterFace(explorer, transform);
            Mark("Night");
        }

        private void TickExplorationMode(SlotExplorer explorer, PlayerInput input, Keyboard keyboard, Camera camera, float deltaTime)
        {
            DetailPlayer player = _combat.Player;
            explorer.SyncWeatherVisuals();
            player.SetGroundContext(explorer.StandingZone, explorer.StandingWeather, explorer.StandingOnBeach);
            player.ExternalPush = _gimmicks.PushAt(player.Position);
            player.Tick(input, deltaTime, explorer, camera);
            if (_audio == null)
            {
                _audio = ExplorationAudio.Create(transform, camera);
            }

            _audio.Tick(player, explorer, player.Enabled && input.Jump, Clock.Period, deltaTime);
            GroundEffect ground = player.GroundEffect;
            int burnHearts = _burn.Tick(_combat.PlayerHealth.IsDead || _combat.LavaImmune ? 0f : ground.BurnPerSecond, deltaTime);
            if (burnHearts > 0)
            {
                ApplyDirectDamage(burnHearts, "화상");
            }

            if (ground.Wet)
            {
                _playerWetRemaining = Mathf.Max(_playerWetRemaining, 3.0f);
            }

            TickGroundGimmicks(explorer, ground, deltaTime);
            _combat.ApplyFall(player.TakeFallDamage());
            CheckDefeat();

            WeatherView weather = _worldView != null ? _worldView.WeatherFx : null;
            bool rainExposed = weather != null && weather.IsExposedToRain && !ground.RainBlocked;
            _playerWetRemaining = rainExposed ? 3.0f : Mathf.Max(0f, _playerWetRemaining - deltaTime);
            _combat.SetWeather(_playerWetRemaining > 0f, rainExposed);

            if (_enterStage >= 0)
            {
                return; // 면 내용을 아직 채우는 중이면 내용 갱신(적·픽업·건물·밤)은 끝난 뒤에 한다.
            }

            Vector3 position = player.Position;
            if (keyboard != null && keyboard.fKey.wasPressedThisFrame && !_combat.PlayerHealth.IsDead)
            {
                HandleInteractKey();
            }

            if (keyboard != null && keyboard.gKey.wasPressedThisFrame && !_combat.PlayerHealth.IsDead)
            {
                _combat.TryAwakenWithPrice();
            }

            bool dead = _combat.PlayerHealth.IsDead;
            _combat.Pickups.Tick(position, dead);
            _combat.Chests.Tick(deltaTime, camera, position, dead);
            _combat.Enemies.Tick(deltaTime, position, rainExposed);
            _night.Tick(deltaTime, position, _combat);
            RefreshMarkers(explorer, position);
            if (keyboard != null && keyboard.f6Key.wasPressedThisFrame)
            {
                _night.SkipQuarterDay();
            }

            _miniboss.Tick(deltaTime, camera, position, dead, () => DamagePlayerFromBoss("중간보스"));
            _coreArena.TickGates(position, camera, _combat.PlayerHealth.IsDead);
            _signatureBuildings.Tick(position, deltaTime);
            _caveExploration.Tick(position);

            _combat.TickPlayerAttack(camera, explorer.StandingWeather == WeatherKind.WindStorm);
            _combat.TickPlayerShots(deltaTime, weather != null ? weather.CurrentWindDirection : Vector3.zero, camera);
            _combat.TickEnemyShots(deltaTime, camera);
            _combat.TickEnemies(deltaTime, camera);
            CheckDefeat();
        }

        // 미니맵·화면 가장자리 시설 표시. 숨은 코어 입구는 넣지 않는다.
        private void RefreshMarkers(SlotExplorer explorer, Vector3 playerPosition)
        {
            MapMarkerBoard board = explorer.Markers;
            board.Clear();
            _signatureBuildings.CollectMarkers(board);
            _night.CollectMarkers(board);
            _miniboss.CollectMarkers(board);
            _caveExploration.CollectMarkers(board, playerPosition);
        }

        private void TickCoreBossMode(PlayerInput input, Camera camera, float deltaTime)
        {
            _explorer?.Markers.Clear();
            DetailPlayer player = _combat.Player;
            player.TickFlatArena(input, deltaTime, camera, _coreArena.ClampPlayerToArena);
            _coreArena.TickArena(deltaTime, camera, player.Position, _combat.PlayerHealth.IsDead, () => DamagePlayerFromBoss("여섯잎 심장"));
            _combat.TickPlayerAttack(camera, isWindStorm: false);
            _combat.TickPlayerShots(deltaTime, Vector3.zero, camera);
            CheckDefeat();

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
                _combat.ShowBanner($"{_miniboss.ActiveEncounter.Brain.DisplayName} 출현!");
                return;
            }

            if (_night.TryInteract(_combat))
            {
                return;
            }

            // 직검 동작 그림은 기본 주인공 외형에만 맞춰 구워져 있다.
            if (_combat.Pickups.Reachable != null && _combat.Pickups.Reachable.IsSword && (_bodyMode != 0 || _appearanceOverride != null))
            {
                _combat.ShowBanner("직검은 기본 외형에서만 들 수 있다 (F2)");
                return;
            }

            if (!_combat.TryPickUpReachable())
            {
                _combat.TryOpenReachableChest();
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
            _combat.ClearShots();
            _coreArena.BeginCoreBoss(sixFaces, _runSeed, transform, MixingDifficulty.For(EnemyTier.CoreBoss, _mixingDegree));
            _combat.Player.Reset(_coreArena.ArenaPlayerStart);
            _combat.ShowBanner("최종 코어 보스 — 여섯잎 심장!");
        }

        bool ICombatSurroundings.ReplacesFieldEnemies => _coreArena.IsInBossArena;

        bool ICombatSurroundings.TryStrikeMelee(Vector3 worldOrigin, CombatVector origin, CombatVector facing, float range, int damage)
        {
            if (_coreArena.IsInBossArena)
            {
                Vector3 strikePoint = worldOrigin + (new Vector3(facing.X, 0f, facing.Z) * (range * 0.7f));
                return _coreArena.TryDamageHeart(strikePoint, range * 0.6f, damage);
            }

            return StrikeMiniboss(origin + (facing * (range * 0.7f)), range * 0.65f, damage);
        }

        void ICombatSurroundings.StrikeProjectile(PlayerProjectile projectile, float groundY)
        {
            // 뚫고 지나가거나 제자리에 머무는 투척물이 같은 보스를 프레임마다 다시 때리지 않게 먼저 확인한다.
            int bossId = _coreArena.IsInBossArena ? CoreTargetId : MinibossTargetId;
            if (projectile.HasHit(bossId))
            {
                return;
            }

            bool struck = _coreArena.IsInBossArena
                ? _coreArena.TryDamageHeart(
                    new Vector3(projectile.Position.X, groundY, projectile.Position.Z), projectile.Radius + 0.4f, projectile.Damage)
                : StrikeMiniboss(projectile.Position, projectile.Radius + 0.3f, projectile.Damage);
            if (struck)
            {
                projectile.TryRegisterTargetHit(bossId);
            }
        }

        bool ICombatSurroundings.BlocksEnemyShot(Projectile shot) => _gimmicks.FilterEnemyShot(shot);

        float ICombatSurroundings.GroundHeightAt(CombatVector point, float level)
        {
            var world = new Vector3(point.X, level, point.Z);
            if (_coreArena.IsInBossArena)
            {
                Vector3 inside = _coreArena.ClampPlayerToArena(world);
                return Mathf.Approximately(inside.x, world.x) && Mathf.Approximately(inside.z, world.z) ? level : level + ArenaWallHeight;
            }

            // 지붕 아래에서는 면의 높이가 머리 위 산의 높이라 벽 판정에 쓸 수 없다.
            return _explorer == null || _explorer.IsUnderRoof ? level : _explorer.SnapToGround(world).y;
        }

        // 탐험의 적은 평지에만 놓이고 지형 벽을 따로 보지 않는다.
        // 켜진 모닥불 구역에는 밖의 적이 추격 중에도 들어오지 못한다(PRD 2026-12-14).
        CombatVector ICombatSurroundings.StopAtWalls(CombatVector from, CombatVector to, float radius) => _night.KeepOut(to);

        private bool StrikeMiniboss(CombatVector point, float radius, int damage)
        {
            if (!_miniboss.TryDamageActive(point, radius, damage, out BiomeKind defeatedBiome))
            {
                return false;
            }

            if (_miniboss.ActiveEncounter == null)
            {
                GrantMinibossReward(defeatedBiome);
            }

            return true;
        }

        private void TickGroundGimmicks(SlotExplorer explorer, GroundEffect ground, float deltaTime)
        {
            _actorPositions.Clear();
            foreach (BiomeEnemyField.SpawnEntry entry in _combat.Enemies.Entries)
            {
                if (entry.Actor != null && !entry.Actor.Brain.Health.IsDead)
                {
                    _actorPositions.Add(new Vector3(entry.Actor.Brain.Position.X, entry.Ground.y, entry.Actor.Brain.Position.Z));
                }
            }

            _gimmicks.Tick(explorer, _combat.Player.Position, explorer.StandingWeather, _actorPositions, deltaTime);
            _gimmicks.TickPlayerFeedback(_combat.Player.Position, ground, deltaTime, _combat.Player.IsAirborne);

            PlayerMotion motion = _combat.Player.Motion;
            bool striking = !_combat.PlayerHealth.IsDead && motion.Action == PlayerAction.Attack && motion.Frame == CombatSession.StrikeFrame;
            if (striking && !_strikeHandled)
            {
                _gimmicks.OnPlayerStrike(_combat.Player.Position);
            }

            _strikeHandled = striking;
        }

        private void OnLightningStruck(Vector3 strikePos, float radius)
        {
            if (_combat == null || _combat.Player == null || _combat.PlayerHealth == null || _coreArena.IsInBossArena)
            {
                return;
            }

            _gimmicks.OnLightning(strikePos, radius);
            Vector3 offset = _combat.Player.Position - strikePos;
            offset.y = 0f;
            if (offset.magnitude <= radius)
            {
                ApplyDirectDamage(1, "낙뢰");
            }

            _combat.DamageEnemiesAround(new CombatVector(strikePos.x, strikePos.z), radius, 2, "낙뢰");
        }

        private void GrantMinibossReward(BiomeKind biome)
        {
            if (_opener == null)
            {
                return;
            }

            // 그 군계 전용 주무기와 누적 아이템 가운데 가치 높은 것 하나를 반반으로 준다(PRD "아이템·적 개편 결정").
            string biomeId = BiomeMap.IdOf(biome);
            var weaponIds = new List<string>();
            foreach (Weapon weapon in WeaponCatalog.All)
            {
                if (weapon.BiomeId == biomeId)
                {
                    weaponIds.Add(weapon.Id);
                }
            }

            var itemIds = new List<string>();
            foreach (ItemDefinition item in ThreeBiomeCatalogData.Catalog.ForBiome(biomeId))
            {
                if (item.BiomeId == biomeId)
                {
                    itemIds.Add(item.Id);
                }
            }

            MinibossReward reward = MinibossRewardPlan.Roll(
                _runSeed, biomeId, weaponIds, itemIds, WeaponGradeOf, ItemGradeOf, Items.Contains, _combat.Weapon.Current?.Id);
            switch (reward.Kind)
            {
                case MinibossRewardKind.Weapon:
                    Weapon dropped = WeaponCatalog.ById(reward.Id);
                    _combat.Pickups.DropWeapon(dropped, _combat.Player.Position);
                    _combat.ShowBanner($"중간보스 처치! {dropped.DisplayName} 을(를) 떨어뜨렸다");
                    break;
                case MinibossRewardKind.Item:
                    Items.Add(reward.Id);
                    _combat.ShowBanner($"중간보스 처치! {ThreeBiomeCatalogData.NameOf(reward.Id)} 획득");
                    break;
                default:
                    _combat.ShowBanner("중간보스 처치! 이 군계에서 더 얻을 것이 없다");
                    break;
            }
        }

        private static ItemGrade? WeaponGradeOf(string weaponId)
        {
            return ItemGradeCatalog.TryGetWeaponGrade(weaponId, out ItemGrade grade) ? grade : (ItemGrade?)null;
        }

        private static ItemGrade? ItemGradeOf(string itemId)
        {
            return ItemGradeCatalog.TryGetItemGrade(itemId, out ItemGrade grade) ? grade : (ItemGrade?)null;
        }

        private void DamagePlayerFromBoss(string source)
        {
            // 보스 공격력도 혼합도 배율을 따른다.
            int damage = _coreArena.IsInBossArena && _coreArena.Encounter != null ? _coreArena.Encounter.Scale.Damage(1)
                : _miniboss.ActiveEncounter != null ? _miniboss.ActiveEncounter.Brain.Scale.Damage(1)
                : 1;
            _combat.DamageFromAttacker(damage, -1, default, source);
            CheckDefeat();
        }

        private void ApplyDirectDamage(int amount, string source)
        {
            _combat.DamageDirect(amount, source);
            CheckDefeat();
        }

        // 전투 본체는 런 결과를 모르므로 체력이 0 이 된 것을 여기서 패배로 바꾼다(이미 끝난 런이면 아무 일도 없다).
        private void CheckDefeat()
        {
            if (_combat.PlayerHealth.IsDead && _worldView != null)
            {
                _worldView.Run.TryCompleteDefeat();
            }
        }

        private void TriggerNewGame()
        {
            _worldView?.StartNewGame();
        }

        private void OnGUI()
        {
            if (_combat == null || _combat.PlayerHealth == null)
            {
                return;
            }

            Camera cam = Camera.main;
            if (!_coreArena.IsInBossArena)
            {
                _night.DrawNightTint();
            }

            // 로딩 구름이 걷히는 동안 전투 HUD 가 스르륵 나타난다(디렉터 요청 2026-12-15).
            HudFade.Begin(_worldView != null ? _worldView.DetailHudAlpha : 1f);
            _combat.DrawStatus();
            if (_coreArena.IsInBossArena)
            {
                _coreArena.DrawHud();
            }
            else
            {
                _combat.Enemies.DrawHealthBars(cam);
                _miniboss.DrawHud(cam);

                if (_coreArena.ReachableGate != null)
                {
                    InteractPrompt.Draw(cam, _coreArena.ReachableGate.Ground + Vector3.up * 0.8f, "F - 코어 진입 (최종 보스전)");
                }
                else if (_miniboss.ReachableAltar != null)
                {
                    InteractPrompt.Draw(cam, _miniboss.ReachableAltar.Ground + Vector3.up * 0.8f, $"F - {_miniboss.ReachableAltar.Brain.DisplayName} 소환");
                }
                else
                {
                    _combat.DrawInteractPrompt(cam);
                }

                _night.DrawHud(cam, _combat);
                if (_explorer != null)
                {
                    MarkerIndicatorHud.Draw(cam, _explorer.Markers, _combat.Player.Position);
                }

                _combat.DrawReveal(cam);
                string locationTag = !string.IsNullOrEmpty(_caveExploration.CurrentRoomLabel)
                    ? _caveExploration.CurrentRoomLabel
                    : _signatureBuildings.NearbyBuildingName;
                if (!string.IsNullOrEmpty(locationTag))
                {
                    GUI.Label(new Rect((Screen.width * 0.5f) - 120f, 18f, 240f, 26f), $"<b>{locationTag}</b>");
                }
            }

            _combat.DrawMessages(cam);
            _combat.DrawCharge(cam);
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
                    _combat.Enemies.DefeatedCount,
                    _miniboss.DefeatedCount,
                    coreText,
                    TriggerNewGame);
            }

            HudFade.End();
        }
    }
}
