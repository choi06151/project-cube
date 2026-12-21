using System.Collections.Generic;
using CUBE.Integrated;
using CUBE.Shared;
using CUBE.WorldSelect;
using CUBE.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CUBE.Art
{
    /// <summary>
    /// 탐험 화면에 채택된 시안 v3 룩(군계별 재질·빛·후처리·분리 픽셀 패스)을 입히고, 비교용 단축키(F5·F7·F10·F11·F12·Shift+F8)를 처리한다.
    /// 이전 시안(픽셀 배경 2x·3x, 차분한 디오라마, Graytail 비율, 초원 v2)과 F6 순환은 2026-12-13 정리에서 지웠다.
    /// </summary>
    public sealed class DioramaPreviewController : MonoBehaviour
    {
        // 군계 경계를 넘을 때 하늘·해 색이 따라가는 속도(1/초). PROVISIONAL(확정 아님).
        private const float AtmosphereBlendRate = 0.5f;
        // 슬롯 경계에서 이만큼(슬롯 폭 비율) 떨어진 곳부터 이웃 군계 분위기가 섞이기 시작한다. PROVISIONAL(확정 아님).
        private const float NeighborBlendReachRatio = 1.6f;
        private float _blendTimer;
        private BiomeKind _blendFor;
        private BiomeKind _neighborBiome;
        private float _neighborWeight;

        [SerializeField] private WorldSelectView _worldView;

        private SlotExplorer _appliedExplorer;
        private WorldSelectMode _lastMode = WorldSelectMode.Overview;

        private Texture2D _explorerSheetV3;
        private Shader _gtShader;
        private Shader _roofGhostShader;
        private Shader _gtPostShader;
        private Material _gtPostMat;
        // 거리 안개·군계 색 보정(시안 v3). F5 로 화면 후처리를 켜고 끈다(비교용).
        private readonly GraytailAtmosphereDriver _atmosphere = new();
        private bool _postBypass;

        // 무드 조명(F12, Graytail 비교 시안): 주변을 누르고 발광 구역 광원·모서리 하이라이트·강한 피사계 심도를 켠다.
        // PROVISIONAL(확정 아님): 채택은 디렉터 결정이다. 켜고 끌 때 MoodBlendRate 로 서서히 옮긴다.
        private bool _mood = true;
        private TimeOfDayLook _timeOfDay = TimeOfDayLook.At(0.25f);
        private IntegratedCombatController _timeSource;
        private readonly List<Vector3> _litCampfires = new();
        private readonly List<Vector3> _caveTorches = new();
        private readonly List<Vector3> _faceEntrances = new();
        private SlotExplorer _entranceExplorer;
        private int _entranceViewVersion = -1;
        private float _moodAmount;
        private float _caveBlend;
        private const float MoodBlendRate = 4f;
        // 지상 ↔ 동굴 조명 전환 속도와 지하 태양광·주변광 목표치. PROVISIONAL(확정 아님).
        private const float CaveBlendRate = 3.2f;
        private const float CaveSunScale = 0.20f;
        private static readonly Color CaveAmbientColor = new(0.16f, 0.18f, 0.25f);
        private static readonly Color CaveSunCoolTint = new(0.76f, 0.84f, 0.98f);
        private readonly GraytailMoodLights _moodLights = new();
        private static readonly int PostBypassId = Shader.PropertyToID("_Bypass");
        private static readonly int HeroSunTintId = Shader.PropertyToID("_CubeHeroSunTint");
        private static readonly int HeroShadeTintId = Shader.PropertyToID("_CubeHeroShadeTint");
        private MeadowV3Rig _v3Rig;
        private bool _terraceWasActive;
        private bool _explorerSheetOff;
        private MeadowCandidateSpec.CameraShot _shot = MeadowCandidateSpec.CameraShot.Current;
        private Light _sun;
        private bool _sunSaved;
        private Color _savedSunColor;
        private float _savedSunIntensity;
        private Color _savedAmbient;
        private bool _characterIsCandidate;

        // 배경 전용 풀스크린 픽셀화 + 원본 선명도 2D 캐릭터 분리 패스.
        private GraytailPixelPass _pixelPass;
        private HeroDepthOcclusion _heroOcclusion;
        private DistantBackdropView _distant;
        private OverviewPostLook _overviewLook;
        private Shader _heroShader;
        private readonly EntityDotScaler _dotScaler = new();


        // 시안 v3 가 입힌 군계(서 있는 슬롯의 군계). 군계가 바뀌면 재질·빌보드·빛·하늘을 그 군계 색으로 다시 입힌다.
        private BiomeKind _lookBiome = BiomeKind.Grass;
        private readonly Dictionary<BiomeKind, Texture2D[]> _gtTextureSets = new();
        // 초원 풀·흙 재질 후보(F8): false = 기존 v3(A), true = 후보 B. 초원 군계의 풀 윗면·풀 옆면·흙 텍스처 세 장만 바뀐다.
        private bool _meadowMaterialB;

        private Color _sunSetColor;
        private float _sunSetIntensity;
        private bool _sunSetByUs;
        private Quaternion _savedSunRotation;
        // 큰 블록 시험(F11): 시안 v3 위에서만 적용된다. 시험 전용이라 규칙에는 쓰이지 않는다.
        private bool _bigBlock;
        private bool _bigBlockApplied;

        private void Awake()
        {
            if (_worldView == null)
            {
                _worldView = FindFirstObjectByType<WorldSelectView>();
            }

            LoadAssets();
            _pixelPass = new GraytailPixelPass(transform);
        }

        private void OnEnable()
        {
            // 전역 셰이더 값은 플레이 종료 뒤에도 남으므로 큰 블록 격자를 꺼진 상태로 초기화한다.
            Shader.SetGlobalFloat("_GtBlockGrid", 0f);
        }

        private void OnDisable()
        {
            SetPixelPassActive(false);
            _atmosphere.Disable();
        }

        private void OnDestroy()
        {
            _pixelPass?.Dispose();
            _dotScaler.Dispose();
            _v3Rig?.Dispose();
            _heroOcclusion?.Dispose();
            _distant?.Dispose();
            _overviewLook?.Dispose();
            if (_gtPostMat != null)
            {
                Destroy(_gtPostMat);
                _gtPostMat = null;
            }
        }

        private void Update()
        {
            if (_worldView == null)
            {
                return;
            }

            WorldSelectMode mode = _worldView.Mode;
            SlotExplorer explorer = _worldView.ActiveExplorer;
            bool inSlot = mode == WorldSelectMode.InSlot && explorer != null;
            _overviewLook ??= new OverviewPostLook(transform);
            _overviewLook.Tick(Camera.main, mode != WorldSelectMode.InSlot);

            if (inSlot)
            {
                _timeOfDay = TimeOfDayLook.At(CurrentTimeOfDay());
                Keyboard keyboard = Keyboard.current;
                if (keyboard != null && keyboard.f7Key.wasPressedThisFrame)
                {
                    ApplyCameraShot((MeadowCandidateSpec.CameraShot)(((int)_shot + 1) % MeadowCandidateSpec.CameraShotCount), explorer);
                }

                // F8 단독은 IntegratedCombatController 의 코어 보스 바로가기다(같은 장면). 재질 A/B 비교는 Shift+F8 로 옮겨 한 번에 둘이 일어나지 않게 한다.
                if (keyboard != null && keyboard.f8Key.wasPressedThisFrame && keyboard.shiftKey.isPressed)
                {
                    SetMeadowMaterialCandidate(!_meadowMaterialB);
                }

                if (keyboard != null && keyboard.f11Key.wasPressedThisFrame)
                {
                    _bigBlock = !_bigBlock;
                }

                if (keyboard != null && keyboard.f5Key.wasPressedThisFrame)
                {
                    SetPostBypass(!_postBypass);
                }

                if (keyboard != null && keyboard.f12Key.wasPressedThisFrame)
                {
                    SetMood(!_mood);
                }

                if (keyboard != null && keyboard.f10Key.wasPressedThisFrame)
                {
                    _explorerSheetOff = !_explorerSheetOff;
                    ApplyCharacter();
                }

                float prevCave = _caveBlend;
                _caveBlend = Mathf.MoveTowards(_caveBlend, explorer.InCave ? 1f : 0f, CaveBlendRate * Time.unscaledDeltaTime);
                bool caveTransitioning = !Mathf.Approximately(prevCave, _caveBlend);

                if (_appliedExplorer != explorer || _lastMode != WorldSelectMode.InSlot)
                {
                    ApplyToExplorer(explorer);
                    ApplyLook(true);
                }
                else
                {
                    BlendAtmosphere(explorer, caveTransitioning);
                }

                if (_pixelPass.IsActive)
                {
                    // 플레이어는 메인 패스(깊이 포함)에 그려 앞 물체에 가려지고, 동굴 안에서는 플레이어+조준 캡슐 주변을 넓게 비운다.
                    _heroOcclusion ??= new HeroDepthOcclusion(_worldView.transform, _heroShader);
                    _heroOcclusion.Tick(
                        Camera.main,
                        explorer.FaceUpVector,
                        true,
                        explorer.InCave,
                        explorer.BillboardFocus,
                        explorer.CaveSeeThrough && !explorer.InCave,
                        explorer.GroundFocus);
                }

                if (_sun != null && _sunSetByUs)
                {
                    // 햇빛은 서 있는 큐브 면의 "위"에서 비스듬히 온다. 모서리 가까이서는 이웃 면 기준 방향과 큐브 좌표에서 섞어,
                    // 면이 바뀌는 순간에도 지형에 대한 빛의 방위가 끊기지 않게 한다(SlotExplorer.SunDirection).
                    Vector3 sunDirection = explorer.SunDirection(_timeOfDay.SunElevation, TimeOfDayLook.SunAzimuthAt(CurrentTimeOfDay()), explorer.SlotWidth * 0.45f);
                    _sun.transform.rotation = Quaternion.LookRotation(sunDirection);
                }

                ApplyBigBlock(explorer, _bigBlock);
                _dotScaler.Sync(_bigBlockApplied ? MeadowCandidateSpec.BigBlockScale : 0f);
                TickMood(explorer);
                _v3Rig?.Tick(Camera.main, explorer);
                TickDistantBackdrop(explorer);
            }
            else if (_lastMode == WorldSelectMode.InSlot)
            {
                _distant?.SetActive(false);
                ApplyBigBlock(_worldView.ActiveExplorer, false);
                _dotScaler.Sync(0f);
                _v3Rig?.SetActive(false, Camera.main);
                _appliedExplorer = null;
                ApplyLook(false);
                _atmosphere.Disable();
                _moodLights.Clear();
                _moodAmount = 0f;
                _caveBlend = 0f;
                _entranceExplorer = null;
                _faceEntrances.Clear();
                RestoreLighting();
                _characterIsCandidate = false;
                if (_worldView.ActiveExplorer != null)
                {
                    ApplyCameraShot(MeadowCandidateSpec.CameraShot.Current, _worldView.ActiveExplorer);
                }
            }

            _lastMode = mode;
        }

        // 패럴랙스 원경(산 능선·구름 띠). 하늘색·해 색·비 정도는 이미 맞춘 값을 읽는다. 동굴 깊숙이 들어가면 지상 산 능선을 숨긴다.
        private void TickDistantBackdrop(SlotExplorer explorer)
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                return;
            }

            _distant ??= new DistantBackdropView(transform);
            if (_caveBlend > 0.65f)
            {
                _distant.SetActive(false);
                return;
            }

            _distant.SetActive(true);
            float wet = Mathf.Clamp01(Shader.GetGlobalFloat("_GtWetness"));
            Color sun = _sun != null ? _sun.color : Color.white;
            _distant.Tick(cam, explorer.GroundFocus, explorer.FaceUpVector, explorer.SlotWidth * 0.6f, cam.backgroundColor, _lookBiome, _neighborBiome, _neighborWeight, sun, wet);
        }

        // 큰 블록 시험을 켜거나 끈다. 켜면 주인공·적·드롭 도트, 카메라 반높이, 이동 속도를 BigBlockScale 만큼 줄여 블록이 커 보이게 한다.
        private void ApplyBigBlock(SlotExplorer explorer, bool want)
        {
            if (want == _bigBlockApplied)
            {
                return;
            }

            _bigBlockApplied = want;
            Shader.SetGlobalFloat("_GtBlockGrid", want ? 1f : 0f);
            if (_v3Rig != null)
            {
                _v3Rig.OverhangScale = want ? MeadowCandidateSpec.BigBlockScale : 1f;
            }
            FindFirstObjectByType<IntegratedCombatController>()?.SetPreviewSpeedScale(want ? MeadowCandidateSpec.BigBlockScale : 1f);
            if (explorer != null)
            {
                explorer.ViewLimitScale = want ? MeadowCandidateSpec.BigBlockScale : 1f;
                ApplyCameraShot(_shot, explorer);
            }
        }

        private void LateUpdate()
        {
            _pixelPass?.LateTick();
        }

        // 디렉터 요청 2026-12-15: 화면 위의 개발자용 단축키 안내 글자("초원 시안 v3 · [F7] 구도 …")는 지웠다. 단축키 동작은 그대로다.

        private void LoadAssets()
        {
            _gtShader = Resources.Load<Shader>("Graytail/VoxelDioramaGraytail");
            _roofGhostShader = Resources.Load<Shader>("Graytail/GraytailRoofGhost");
            _gtPostShader = Resources.Load<Shader>("Graytail/GraytailScreenPost");
            _heroShader = Resources.Load<Shader>("Graytail/GraytailHeroSprite");
        }

        private void ApplyToExplorer(SlotExplorer explorer)
        {
            _appliedExplorer = explorer;
            int maxCoord = Mathf.Max(1, explorer.SurfaceWidth - 1);

            if (_gtShader != null && _gtShader.isSupported)
            {
                // 고도 틴트 기준: 서 있는 면의 위쪽 축 높이(+Y 면에서는 월드 y).
                float faceBase = Vector3.Dot(explorer.Focus, explorer.FaceUpVector);
                DetailLookProfile v3 = BuildMeadowV3Override(explorer, maxCoord, faceBase);
                explorer.SetLookProfile(v3);
                _v3Rig.PlaceLanterns(explorer, v3.Lanterns);
            }
            else
            {
                explorer.SetLookProfile(null);
            }

            bool terraceNow = explorer.HasTerrace;
            if (terraceNow != _terraceWasActive)
            {
                _terraceWasActive = terraceNow;
                FindFirstObjectByType<IntegratedCombatController>()?.ReseatOnTerrainChange();
            }
        }

        private DetailLookProfile BuildMeadowOverride(SlotExplorer explorer, int maxCoord, float baseHeight)
        {
            int width = explorer.SurfaceWidth;
            bool fixedZone = _worldView.Run != null && _worldView.Run.Seed == MeadowCandidateSpec.Seed;
            int heroU = MeadowCandidateSpec.HeroU;
            int heroV = MeadowCandidateSpec.HeroV;
            int minU = MeadowCandidateSpec.ZoneMinU;
            int maxU = MeadowCandidateSpec.ZoneMaxU;
            int minV = MeadowCandidateSpec.ZoneMinV;
            int maxV = MeadowCandidateSpec.ZoneMaxV;
            if (!fixedZone)
            {
                // 다른 시드에서는 지금 서 있는 자리 둘레를 같은 크기로 구역으로 삼는다.
                heroU = Mathf.FloorToInt(explorer.FaceFraction.x * width);
                heroV = Mathf.FloorToInt(explorer.FaceFraction.y * width);
                int half = (MeadowCandidateSpec.ZoneMaxU - MeadowCandidateSpec.ZoneMinU) / 2;
                minU = Mathf.Max(0, heroU - half);
                maxU = Mathf.Min(maxCoord, heroU + half);
                minV = Mathf.Max(0, heroV - half);
                maxV = Mathf.Min(maxCoord, heroV + half);
            }

            return new DetailLookProfile
            {
                MinU = minU,
                MaxU = maxU,
                MinV = minV,
                MaxV = maxV,
                // 한 타일 = 큐브 한 변 = 월드 1.0. 칸(데이터)은 0.5, 소품은 원래 크기. PROVISIONAL(확정 아님). 재질·셰이더는 v3 가 채운다.
                TileWorldSize = 1.0f,
                BaseWorldHeight = baseHeight,
                Meadow = true,
                FaceNormal = fixedZone ? new CUBE.World.Int3(0, 1, 0) : explorer.FaceNormal,
                TopEdgeHighlight = 0.08f,
                ClearU = heroU,
                ClearV = heroV,
                ClearRadius = MeadowCandidateSpec.ClearRadius,
                HighlightTint = MeadowCandidateSpec.HighlightTint,
                ShadowTint = MeadowCandidateSpec.ShadowTint,
            };
        }

        private DetailLookProfile BuildMeadowV3Override(SlotExplorer explorer, int maxCoord, float baseHeight)
        {
            BiomeKind biome = explorer.StandingBiome;
            _lookBiome = biome;
            GraytailBiomeLook look = GraytailBiomeLook.For(biome);
            MeadowBillboardSprites.Look = biome;

            // 모든 군계의 재질 묶음을 미리 만든다. 지형은 열마다 자기 군계의 묶음을 쓰므로 슬롯 경계를 넘어 이웃이 보여도 같은 룩이다.
            var biomeLooks = new BiomeLookSet[BiomeMap.BiomeCount];
            for (int b = 0; b < biomeLooks.Length; b++)
            {
                biomeLooks[b] = BuildBiomeLookSet((BiomeKind)b);
            }

            _v3Rig ??= new MeadowV3Rig(transform, _worldView.transform);

            DetailLookProfile o = BuildMeadowOverride(explorer, maxCoord, baseHeight);
            BiomeLookSet standing = biomeLooks[(int)biome];
            o.GrassTexture = standing.Grass;
            o.GrassSideTexture = standing.GrassSide;
            o.DirtTexture = standing.Dirt;
            o.StoneTexture = standing.Stone;
            o.BarkTexture = standing.Bark;
            o.LeafTexture = standing.Leaf;
            o.BiomeLooks = biomeLooks;
            o.CustomShader = _gtShader;
            o.RoofGhostShader = _roofGhostShader;
            o.Graytail = true;
            o.LookBiome = biome;
            o.MeadowPlaces = true;
            o.MeadowLedges = true;
            o.ShapedLandmarks = true;
            o.VoxelCrowns = true;
            o.PatchStrength = 0.55f;
            o.LipStrength = 0.85f;
            o.HighlightTint = look.Highlight;
            o.ShadowTint = look.Shade;
            ApplyHeroTone(look);
            o.BillboardMaterial = _v3Rig.BillboardMaterial;
            o.ShadowDecalMaterial = _v3Rig.DecalMaterial;

            // 시드 12345 의 초원 +Y 면 비교 구역만 기존 고정 구역·테라스·랜턴을 쓴다. 그 밖의 모든 군계·면은 면 전체에 같은 룩을 입힌다.
            bool fixedZone = _worldView.Run != null && _worldView.Run.Seed == MeadowCandidateSpec.Seed
                && biome == BiomeKind.Grass && explorer.FaceNormal.Equals(new CUBE.World.Int3(0, 1, 0));
            if (fixedZone)
            {
                o.Lanterns = MeadowCandidateSpec.Lanterns;
                // 지형 높이 데이터는 그대로 두고, 읽는 높이만 두꺼운 단으로 양자화한다(통로 한 곳은 1블록 계단).
                int baseBlocks = explorer.SurfaceHeightAt(MeadowCandidateSpec.HeroU, MeadowCandidateSpec.HeroV);
                var ramp = new TerraceRamp(MeadowCandidateSpec.RampMinU, MeadowCandidateSpec.RampMaxU, MeadowCandidateSpec.RampMinV, MeadowCandidateSpec.RampMaxV, true, true, baseBlocks, baseBlocks + MeadowCandidateSpec.RampRawRise);
                o.Terrace = new TerraceHeights(baseBlocks, MeadowCandidateSpec.TerraceStepBlocks, new[] { ramp });
            }
            else
            {
                o.MinU = 0;
                o.MaxU = maxCoord;
                o.MinV = 0;
                o.MaxV = maxCoord;
                o.FaceNormal = null;
                int heroU = Mathf.FloorToInt(explorer.FaceFraction.x * explorer.SurfaceWidth);
                int heroV = Mathf.FloorToInt(explorer.FaceFraction.y * explorer.SurfaceWidth);
                o.ClearU = heroU;
                o.ClearV = heroV;
                // 서 있는 자리 둘레에 랜턴 둘(국소 광원): 시작 지점 정리 반경 밖.
                // 사람 손이 닿은 느낌이 맞는 초원·숲·호수에만 둔다. 사막·화산·빙판까지 같은 가로등이 서면 군계가 같아 보인다.
                int clear = MeadowCandidateSpec.ClearRadius;
                bool lanternBiome = biome == BiomeKind.Grass || biome == BiomeKind.Forest || biome == BiomeKind.Lake;
                o.Lanterns = lanternBiome
                    ? new[]
                    {
                        new Vector2Int(Mathf.Clamp(heroU + clear + 8, 0, maxCoord), Mathf.Clamp(heroV + 6, 0, maxCoord)),
                        new Vector2Int(Mathf.Clamp(heroU - clear - 10, 0, maxCoord), Mathf.Clamp(heroV + clear + 4, 0, maxCoord)),
                    }
                    : System.Array.Empty<Vector2Int>();
            }

            return o;
        }

        // 플레이어 도트가 지형과 같은 햇빛색·그늘색을 받게 한다(GraytailHeroSprite). PROVISIONAL(확정 아님).
        private static void ApplyHeroTone(GraytailBiomeLook look)
        {
            Shader.SetGlobalColor(HeroSunTintId, look.Highlight);
            Shader.SetGlobalColor(HeroShadeTintId, look.Shade);
        }

        private BiomeLookSet BuildBiomeLookSet(BiomeKind biome)
        {
            GraytailBiomeLook look = GraytailBiomeLook.For(biome);
            if (!_gtTextureSets.TryGetValue(biome, out Texture2D[] set) || set == null || set[0] == null)
            {
                set = new[]
                {
                    GraytailMeadowTextures.Grass(look),
                    GraytailMeadowTextures.GrassSide(look),
                    GraytailMeadowTextures.Dirt(look),
                    GraytailMeadowTextures.Stone(look),
                    GraytailMeadowTextures.Bark(look),
                    GraytailMeadowTextures.Leaf(look),
                };
                _gtTextureSets[biome] = set;
            }

            return new BiomeLookSet
            {
                Grass = set[0],
                GrassSide = set[1],
                Dirt = set[2],
                Stone = set[3],
                Bark = set[4],
                Leaf = set[5],
                HighlightTint = look.Highlight,
                ShadowTint = look.Shade,
            };
        }

        /// <summary>초원 군계의 풀·흙 재질을 A(기존 v3)/B(후보)로 전환한다. 지형·소품·빛·카메라는 그대로다.</summary>
        public void SetMeadowMaterialCandidate(bool candidateB)
        {
            _meadowMaterialB = candidateB;
            if (_gtTextureSets.TryGetValue(BiomeKind.Grass, out Texture2D[] set) && set != null && set[0] != null)
            {
                GraytailMeadowTextures.WriteGrassMaterial(set[0], set[1], set[2], GraytailBiomeLook.For(BiomeKind.Grass), candidateB);
            }
        }

        // 서 있는 군계가 바뀌어도 지형은 다시 만들지 않는다(열마다 군계 재질을 이미 쓴다). 하늘·해·동굴 암부만 서서히 새 상태로 옮긴다.
        private void BlendAtmosphere(SlotExplorer explorer, bool caveTransitioning = false)
        {
            BiomeKind biome = explorer.StandingBiome;
            if (biome != _lookBiome)
            {
                _lookBiome = biome;
                MeadowBillboardSprites.Look = biome;
                ApplyHeroTone(GraytailBiomeLook.For(biome));
            }

            GraytailBiomeLook look = GraytailBiomeLook.For(_lookBiome);
            // 슬롯 경계 가까이서는 이웃 군계의 하늘·해·후처리를 위치에 따라 섞는다(0.1초마다 갱신).
            _blendTimer -= Time.unscaledDeltaTime;
            // 서 있는 군계가 바뀐 프레임에는 바로 다시 잰다: 옛 군계 기준 값을 새 군계에 쓰면 경계에서 한 번 튄다.
            if (_blendTimer <= 0f || _blendFor != _lookBiome)
            {
                _blendTimer = 0.1f;
                _blendFor = _lookBiome;
                explorer.BiomeBlendNearby(explorer.SlotWidth * NeighborBlendReachRatio, out _neighborBiome, out _neighborWeight);
            }

            GraytailBiomeLook other = GraytailBiomeLook.For(_neighborBiome);
            Color skyColor = Color.Lerp(look.Sky, other.Sky, _neighborWeight);
            Color sunColor = Color.Lerp(look.Sun, other.Sun, _neighborWeight);
            float sunIntensity = Mathf.Lerp(look.SunIntensity, other.SunIntensity, _neighborWeight);
            float rate = caveTransitioning ? Mathf.Max(AtmosphereBlendRate, CaveBlendRate) : AtmosphereBlendRate;
            float t = 1f - Mathf.Exp(-rate * Time.unscaledDeltaTime);

            Color outdoorSky = skyColor * _timeOfDay.SkyTint;
            Color caveVoid = Color.Lerp(GraytailAtmosphereDriver.CaveVoidColor(_lookBiome), GraytailAtmosphereDriver.CaveVoidColor(_neighborBiome), _neighborWeight);
            Color targetBackground = Color.Lerp(outdoorSky, caveVoid, _caveBlend);

            Camera cam = Camera.main;
            if (cam != null)
            {
                cam.backgroundColor = Color.Lerp(cam.backgroundColor, targetBackground, t);
            }

            if (_sunSaved)
            {
                Color outdoorAmbient = _savedAmbient * _timeOfDay.AmbientTint;
                Color targetAmbient = Color.Lerp(outdoorAmbient, CaveAmbientColor, _caveBlend);
                RenderSettings.ambientLight = Color.Lerp(RenderSettings.ambientLight, targetAmbient, t);
            }

            _atmosphere.CaveAmount = _caveBlend;
            _atmosphere.ExposureScale = _timeOfDay.Exposure;
            _atmosphere.SaturationScale = _timeOfDay.Saturation;
            _atmosphere.Tick(explorer, _lookBiome, outdoorSky, _gtPostMat, t, _neighborBiome, _neighborWeight);
            if (_sun != null && _sunSetByUs)
            {
                Color outdoorSun = sunColor * _timeOfDay.SunTint;
                Color targetSunColor = Color.Lerp(outdoorSun, outdoorSun * CaveSunCoolTint, _caveBlend * 0.6f);
                float targetSunScale = _timeOfDay.SunScale * Mathf.Lerp(1f, CaveSunScale, _caveBlend);
                // 하늘 그라데이션·태양 광선: 지금 해(방향은 조명이 오는 반대쪽)와 시간대의 해 색·세기·높이.
                _atmosphere.SetSun(cam, -_sun.transform.forward, targetSunColor, targetSunScale, _timeOfDay.SunElevation, _gtPostMat);
                _sun.color = Color.Lerp(_sun.color, targetSunColor, t);
                _sun.intensity = Mathf.Lerp(_sun.intensity, sunIntensity * targetSunScale, t);
                _sunSetColor = _sun.color;
                _sunSetIntensity = _sun.intensity;
            }
        }

        /// <summary>화면 후처리를 끄고(원본 화면) 켠다. 비교용이며 시안 v3 에서만 의미가 있다.</summary>
        public void SetPostBypass(bool bypass)
        {
            _postBypass = bypass;
            if (_gtPostMat != null)
            {
                _gtPostMat.SetFloat(PostBypassId, bypass ? 1f : 0f);
            }
        }

        /// <summary>무드 조명(Graytail 비교 시안)을 켜고 끈다. 시안 v3 탐험 화면에서만 적용된다.</summary>
        public void SetMood(bool enabled)
        {
            _mood = enabled;
        }

        // 무드 세기를 목표로 옮기고, 켜져 있거나 동굴 안이면 발광 구역·벽 횃불·입구 채광 광원을 골라 v3 연출에 넘긴다.
        private void TickMood(SlotExplorer explorer)
        {
            bool want = _mood;
            float target = want ? 1f : 0f;
            _moodAmount = Mathf.MoveTowards(_moodAmount, target, MoodBlendRate * Time.unscaledDeltaTime);
            _atmosphere.Mood = _moodAmount;
            _atmosphere.BaseVignette = MeadowCandidateSpec.V3Vignette;
            _moodLights.CaveAmount = _caveBlend;

            float activeLights = Mathf.Max(_moodAmount * _timeOfDay.LocalLight, _caveBlend);
            if (activeLights > 0.001f)
            {
                _moodLights.Tick(explorer, 0);
                AddCampfireLights(explorer);
                if (_caveBlend > 0.01f)
                {
                    AddCaveLights(explorer);
                }

                ScaleMoodLights(activeLights);
            }
            else
            {
                _moodLights.Clear();
            }

            if (_v3Rig != null)
            {
                _v3Rig.CaveAmount = _caveBlend;
                _v3Rig.MoodLights = activeLights > 0.001f ? _moodLights : null;
            }
        }

        // 동굴 벽 횃불(따뜻한 주황 점광원)과 가까운 동굴 입구의 바깥 채광(Tunic / Octopath 어귀 번짐)을 시안 셰이더 국소 광원으로 더한다.
        // PROVISIONAL(확정 아님): 탐색 반경·색·세기.
        private void AddCaveLights(SlotExplorer explorer)
        {
            Vector3 focus = explorer.GroundFocus;
            Vector3 up = explorer.SurfaceNormal;

            // 1) 동굴 입구 어귀 바깥 채광: 가까운 입구 한 곳에서 지상 하늘·햇빛이 어귀 바닥으로 부드럽게 스며든다.
            EnsureFaceEntrances(explorer);
            float bestDistSq = 20f * 20f;
            int bestIndex = -1;
            for (int i = 0; i < _faceEntrances.Count; i++)
            {
                Vector3 planar = Vector3.ProjectOnPlane(_faceEntrances[i] - focus, up);
                float dSq = planar.sqrMagnitude;
                if (dSq < bestDistSq)
                {
                    bestDistSq = dSq;
                    bestIndex = i;
                }
            }

            if (bestIndex >= 0)
            {
                GraytailBiomeLook look = GraytailBiomeLook.For(_lookBiome);
                Color daylight = Color.Lerp(look.Sky * _timeOfDay.SkyTint, look.Sun * _timeOfDay.SunTint, 0.48f);
                float spillStrength = Mathf.Lerp(0.65f, 2.25f, _timeOfDay.SunScale) * _caveBlend;
                Vector3 mouthPlanar = focus + Vector3.ProjectOnPlane(_faceEntrances[bestIndex] - focus, up);
                _moodLights.AddLight(mouthPlanar + (up * 2.1f), daylight * spillStrength, 14.5f);
            }

            // 2) 동굴 벽 횃불: DetailWorld 가 벽에 꽂은 횃불 중 가까운 최대 4개에 실제 시안 셰이더 따뜻한 빛을 건다.
            explorer.CollectNearbyTorches(24f, 4, _caveTorches);
            for (int i = 0; i < _caveTorches.Count; i++)
            {
                Vector3 torch = _caveTorches[i];
                float phase = (torch.x * 1.7f) + (torch.z * 2.3f);
                float flicker = 0.91f + (0.09f * Mathf.Sin((Time.time * 9.5f) + phase));
                _moodLights.AddLight(torch, new Color(1.00f, 0.62f, 0.26f) * (2.25f * flicker * _caveBlend), 8.2f);
            }
        }

        private void EnsureFaceEntrances(SlotExplorer explorer)
        {
            if (_entranceExplorer == explorer && _entranceViewVersion == explorer.ViewVersion)
            {
                return;
            }

            _entranceExplorer = explorer;
            _entranceViewVersion = explorer.ViewVersion;
            _faceEntrances.Clear();
            TerrainField terrain = explorer.Terrain;
            if (terrain == null)
            {
                return;
            }

            IReadOnlyList<Int3> entrances = terrain.CaveEntrances;
            int surfaceFloor = terrain.WorldSize - terrain.MaxRelief - 4;
            for (int i = 0; i < entrances.Count; i++)
            {
                if (explorer.TryLocateColumn(entrances[i], out int u, out int v, out int feet)
                    && (feet / DetailWorld.Refine) >= surfaceFloor)
                {
                    _faceEntrances.Add(explorer.ColumnPoint(u, v));
                }
            }
        }

        // 켜고 끄는 사이에는 광원 세기도 같이 옮긴다.
        private void ScaleMoodLights(float amount)
        {
            if (Mathf.Approximately(amount, 1f))
            {
                return;
            }

            Vector4[] colors = _moodLights.Colors;
            for (int i = 0; i < _moodLights.Count; i++)
            {
                colors[i] *= amount;
            }
        }

        // 켜진 모닥불은 지형 셰이더의 국소 광원으로 둘레 바닥을 따뜻하게 밝힌다(유니티 점광원은 시안 셰이더 바닥에 거의 안 닿는다).
        // PROVISIONAL(확정 아님): 색·세기·반경.
        private void AddCampfireLights(SlotExplorer explorer)
        {
            if (_timeSource == null)
            {
                return;
            }

            _litCampfires.Clear();
            _timeSource.CollectLitCampfires(_litCampfires);
            Vector3 up = explorer.SurfaceNormal;
            float flicker = 0.9f + (0.1f * Mathf.Sin(Time.time * 11f));
            foreach (Vector3 ground in _litCampfires)
            {
                _moodLights.AddLight(ground + (up * 1.2f), new Color(1.0f, 0.55f, 0.24f) * (2.4f * flicker), 7.5f);
            }
        }

        // 탐험 진행자의 낮과 밤 시계. 진행자가 없는 장면(작업장 등)은 한낮으로 본다.
        private float CurrentTimeOfDay()
        {
            if (_timeSource == null)
            {
                _timeSource = FindFirstObjectByType<IntegratedCombatController>();
            }

            return _timeSource != null && _timeSource.Clock != null ? _timeSource.Clock.TimeOfDay : 0.25f;
        }

        private static string ShotLabel(MeadowCandidateSpec.CameraShot shot)
        {
            return shot switch
            {
                MeadowCandidateSpec.CameraShot.Current => "A 현재",
                MeadowCandidateSpec.CameraShot.Wide => "B 넓게",
                MeadowCandidateSpec.CameraShot.Open => "C 열린",
                MeadowCandidateSpec.CameraShot.Level => "D 수평",
                _ => "E 비스듬",
            };
        }

        /// <summary>구도 후보를 적용한다(피치·화면 반높이). 규칙·이동 계산에는 영향이 없다.</summary>
        private void ApplyCameraShot(MeadowCandidateSpec.CameraShot shot, SlotExplorer explorer)
        {
            _shot = shot;
            explorer.PitchDegrees = MeadowCandidateSpec.PitchOf(shot);
            explorer.OverrideViewHalfHeight(MeadowCandidateSpec.HalfHeightOf(shot) * (_bigBlockApplied ? MeadowCandidateSpec.BigBlockScale : 1f));
            if (_worldView != null)
            {
                _worldView.DetailCameraYaw = MeadowCandidateSpec.YawOf(shot);
            }

            _v3Rig?.RequestOverhang();
        }

        // F10 으로 탐험가 후보 시트(v3 색)와 기존 캐릭터를 번갈아 본다. 탐험을 나가면 기존 캐릭터로 복원한다.
        private void ApplyCharacter()
        {
            bool inSlot = _worldView != null && _worldView.Mode == WorldSelectMode.InSlot;
            bool wantCandidate = inSlot && _explorerSheetOff;
            IntegratedCombatController combat = FindFirstObjectByType<IntegratedCombatController>();
            if (combat == null)
            {
                return;
            }

            if (wantCandidate)
            {
                _explorerSheetV3 ??= ExplorerCandidateSheet.Build(true);
                combat.SetPlayerAppearance(_explorerSheetV3);
            }
            else
            {
                combat.SetPlayerAppearance(null);
            }

            _characterIsCandidate = wantCandidate;
        }

        // 따뜻한 햇빛과 서늘한 그늘. 그늘색은 재질(ShadowTint)이 맡고, 여기서는 해의 색과 세기만 건드려 나갈 때 복원한다.
        private void ApplyMeadowLighting(bool on)
        {
            if (!on)
            {
                RestoreLighting();
                return;
            }

            if (_sun == null)
            {
                foreach (Light candidate in FindObjectsByType<Light>(FindObjectsSortMode.None))
                {
                    if (candidate.type == LightType.Directional)
                    {
                        _sun = candidate;
                        break;
                    }
                }
            }

            if (_sun == null)
            {
                return;
            }

            if (!_sunSaved)
            {
                _savedSunColor = _sun.color;
                _savedSunIntensity = _sun.intensity;
                _savedSunRotation = _sun.transform.rotation;
                _savedAmbient = RenderSettings.ambientLight;
                _sunSaved = true;
            }

            GraytailBiomeLook look = GraytailBiomeLook.For(_lookBiome);
            _sun.color = look.Sun;
            _sun.intensity = look.SunIntensity;
            _sunSetColor = _sun.color;
            _sunSetIntensity = _sun.intensity;
            _sunSetByUs = true;
        }

        // 다른 곳이 이미 바꿨으면(예: 큐브 화면 조명 복원) 그 값을 덮어쓰지 않는다.
        private void RestoreLighting()
        {
            if (!_sunSaved || _sun == null)
            {
                _sunSaved = false;
                return;
            }

            if (_sunSetByUs && _sun.color == _sunSetColor)
            {
                _sun.color = _savedSunColor;
            }

            if (_sunSetByUs && Mathf.Approximately(_sun.intensity, _sunSetIntensity))
            {
                _sun.intensity = _savedSunIntensity;
            }

            RenderSettings.ambientLight = _savedAmbient;
            if (_sunSetByUs)
            {
                _sun.transform.rotation = _savedSunRotation;
            }

            _sunSetByUs = false;
            _sunSaved = false;
        }

        private void ApplyLook(bool active)
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                return;
            }

            if (!active)
            {
                _atmosphere.Disable();
            }

            ApplyMeadowLighting(active);
            if (_v3Rig != null)
            {
                _v3Rig.SetActive(active, cam);
                if (active)
                {
                    _v3Rig.RequestOverhang();
                }
            }

            ApplyCharacter();
            SetPixelPassActive(active);
            if (active)
            {
                cam.backgroundColor = GraytailBiomeLook.For(_lookBiome).Sky;
                if (_v3Rig != null)
                {
                    _v3Rig.PostMaterial = _gtPostMat;
                }
            }
        }

        private void SetPixelPassActive(bool active)
        {
            if (_pixelPass == null)
            {
                return;
            }

            if (active)
            {
                EnsurePostMaterial();
                _pixelPass.PostMaterial = _gtPostMat;
            }
            else
            {
                _heroOcclusion?.Release();
            }

            _pixelPass.SetActive(active);
        }

        private void EnsurePostMaterial()
        {
            if (_gtPostMat != null || _gtPostShader == null || !_gtPostShader.isSupported)
            {
                return;
            }

            _gtPostMat = new Material(_gtPostShader) { name = "Graytail_ScreenPost" };
            _gtPostMat.SetFloat("_Vignette", MeadowCandidateSpec.V3Vignette);
            _gtPostMat.SetFloat(PostBypassId, _postBypass ? 1f : 0f);
        }
    }
}
