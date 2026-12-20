using System;
using CUBE.Shared;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 프로토타입 큐브 기반 날씨 연출(비·바람 폭풍·번개 폭풍) 및 노출·낙뢰 이벤트.
    /// 아트가 없는 날씨 이펙트를 단순 큐브 풀(할당 0)로 표현한다.
    /// </summary>
    public sealed class WeatherView : IDisposable
    {
        // PROVISIONAL(확정 아님): 빗줄기·떠다니는 입자·바람 줄 수, 낙뢰 주기/반경.
        private const int RainCount = 360;
        private const int MoteCount = 160;
        private const int WindCount = 140;
        private const float AreaRadius = 13f;
        private const float LightningInterval = 4.5f;
        private const float LightningTelegraphSeconds = 1.2f;
        private const float LightningBoltSeconds = 0.25f;

        // PROVISIONAL(확정 아님): 비가 오면 바닥이 젖는 데 걸리는 시간, 그친 뒤 마르는 시간(초).
        private const float WetInSeconds = 3f;
        private const float DryOutSeconds = 8f;

        private static readonly int WetnessId = Shader.PropertyToID("_GtWetness");
        private static readonly int RainFallId = Shader.PropertyToID("_GtRainFall");
        private float _wetness;
        private float _rainFall;
        private const float LightningRadius = 1.35f;

        private readonly Transform _root;
        // 빗줄기와 군계별 떠다니는 입자(먼지·포자·꽃가루·반짝이·눈송이·불티). 셰이더가 움직인다.
        private readonly AmbientParticleField _rain;
        private readonly AmbientParticleField _motes;
        // 숲 전용 떨어지는 낙엽(맑은 날).
        private readonly AmbientParticleField _leaves;
        // 설원 전용 나무 눈가루(맑은 날).
        private readonly AmbientParticleField _snowPuffs;
        // 사막 전용 바람 모래(맑은 날).
        private readonly AmbientParticleField _sandDrift;
        // 바람 폭풍: 바람 방향으로 흐르는 가는 반투명 줄(셰이더 입자). 예전의 불투명 상자 줄은 화면을 긋고 가려서 바꿨다.
        private readonly AmbientParticleField _windField;
        private Vector3 _windLookDirection;
        private readonly GameObject _lightningWarning;
        private readonly Renderer _lightningWarningRenderer;
        private readonly GameObject _lightningBolt;
        private readonly Material _warningMaterial;
        private readonly Material _boltMaterial;

        private WeatherKind _activeWeather = WeatherKind.Clear;
        private float _lightningTimer = 2.0f;
        private float _lightningPhase;
        private bool _lightningTelegraphing;
        private bool _lightningStriking;
        private Vector3 _lightningTarget;
        private bool _visible;

        /// <summary>번개 폭풍에서 낙뢰가 실제로 떨어졌을 때(월드 위치, 반경) 알린다.</summary>
        public event Action<Vector3, float> LightningStruck;

        /// <summary>현재 플레이어 위치가 비에 직접 노출돼 있는가(지붕 아래면 false).</summary>
        public bool IsExposedToRain { get; private set; }

        /// <summary>현재 위치의 바람 방향(바람 폭풍이 아니면 zero).</summary>
        public Vector3 CurrentWindDirection { get; private set; }

        public WeatherView(Transform parent)
        {
            _root = new GameObject("WeatherView").transform;
            _root.SetParent(parent, false);

            Shader shader = PipelineShaders.Unlit;
            _warningMaterial = CreateMaterial(shader, new Color(1.0f, 0.82f, 0.18f, 0.85f));
            _boltMaterial = CreateMaterial(shader, new Color(1.0f, 0.96f, 0.45f, 1.0f));

            _rain = new AmbientParticleField(_root, "RainStreaks", RainCount, 7);
            _rain.SetLook(AmbientParticleLook.Rain);
            _motes = new AmbientParticleField(_root, "AmbientMotes", MoteCount, 11);
            _leaves = new AmbientParticleField(_root, "ForestLeaves", MoteCount, 17);
            _leaves.SetLook(AmbientParticleLook.ForestLeaves);
            _snowPuffs = new AmbientParticleField(_root, "SnowPuffs", MoteCount, 19);
            _snowPuffs.SetLook(AmbientParticleLook.SnowPuffs);
            _sandDrift = new AmbientParticleField(_root, "SandDrift", MoteCount, 23);
            _sandDrift.SetLook(AmbientParticleLook.SandDrift);

            _windField = new AmbientParticleField(_root, "WindStreaks", WindCount, 13);

            _lightningWarning = CreateCube("LightningWarning", new Vector3(LightningRadius * 2f, 0.08f, LightningRadius * 2f), _warningMaterial);
            _lightningWarningRenderer = _lightningWarning.GetComponent<Renderer>();
            _lightningWarning.SetActive(false);

            _lightningBolt = CreateCube("LightningBolt", new Vector3(0.35f, 14f, 0.35f), _boltMaterial);
            _lightningBolt.SetActive(false);
        }

        public void SetVisible(bool visible)
        {
            _visible = visible;
            _root.gameObject.SetActive(visible);
            if (!visible)
            {
                SetWetness(0f);
                SetRainFall(0f);
                IsExposedToRain = false;
                CurrentWindDirection = Vector3.zero;
                ResetLightning();
            }
        }

        /// <summary>현재 탐험자 위치·날씨·지붕 노출 여부에 따라 큐브 날씨를 갱신한다.</summary>
        public void Tick(SlotExplorer explorer, float deltaTime)
        {
            if (!_visible || explorer == null)
            {
                IsExposedToRain = false;
                CurrentWindDirection = Vector3.zero;
                return;
            }

            WeatherKind weather = explorer.StandingWeather;
            bool underRoof = explorer.IsUnderRoof;
            if (weather != _activeWeather)
            {
                _activeWeather = weather;
                if (weather != WeatherKind.LightningStorm)
                {
                    ResetLightning();
                }
            }

            // 점프 높이를 뺀 지면 기준: 비·바람 입자가 점프에 같이 뜨지 않게 한다(사용자 제보 2026-12-15).
            Vector3 center = explorer.GroundFocus;
            Vector3 up = explorer.SurfaceNormal;
            Quaternion basis = Quaternion.FromToRotation(Vector3.up, up);

            IsExposedToRain = weather == WeatherKind.Rain && !underRoof;

            // 지붕 아래에 있어도 둘레 바닥은 젖어 있다: 날씨만 본다.
            float wetTarget = weather == WeatherKind.Rain ? 1f : 0f;
            float wetRate = deltaTime / (wetTarget > _wetness ? WetInSeconds : DryOutSeconds);
            SetWetness(Mathf.MoveTowards(_wetness, wetTarget, wetRate));
            // 물 튀김은 비가 그치면 바로 멎는다(젖은 바닥은 천천히 마른다).
            SetRainFall(Mathf.MoveTowards(_rainFall, wetTarget, deltaTime * 2f));
            _rain.Tick(center, basis, weather == WeatherKind.Rain && !underRoof && !explorer.InCave);
            // 동굴 안에서는 지상 눈송이·꽃가루 대신 은은한 지하 부유 먼지를 띄우고, 지상에서는 맑은 날에만 군계 입자를 띄운다.
            bool inCave = explorer.InCave;
            _motes.SetLook(inCave ? AmbientParticleLook.CaveDust : AmbientParticleLook.ForBiome(explorer.StandingBiome));
            _motes.Tick(center, basis, inCave || (weather == WeatherKind.Clear && !underRoof));
            bool leavesFall = !inCave && !underRoof && weather == WeatherKind.Clear
                && ForestLookSwitch.Enabled && explorer.StandingBiome == BiomeKind.Forest;
            _leaves.Tick(center, basis, leavesFall);
            _sandDrift.Tick(center, basis, !inCave && !underRoof && weather == WeatherKind.Clear && explorer.StandingBiome == BiomeKind.Desert);
            _snowPuffs.Tick(center, basis, !inCave && !underRoof && weather == WeatherKind.Clear && SnowLookSwitch.Enabled && explorer.StandingBiome == BiomeKind.Snow);
            explorer.BillboardFocus.GustScale = inCave ? 0.2f : weather == WeatherKind.WindStorm ? 2.2f : weather == WeatherKind.Clear ? 1f : 1.4f;

            if (weather == WeatherKind.WindStorm && !underRoof)
            {
                SurfaceVector3 dir = WeatherMap.WindDirectionForSeed(explorer.Seed, explorer.StandingWorldGridCell);
                Vector3 localDir = new Vector3(dir.X, 0f, dir.Z).normalized;
                if (localDir.sqrMagnitude < 0.001f)
                {
                    localDir = Vector3.right;
                }

                CurrentWindDirection = (basis * localDir).normalized;
                if ((localDir - _windLookDirection).sqrMagnitude > 0.0001f)
                {
                    _windLookDirection = localDir;
                    _windField.SetLook(AmbientParticleLook.WindFor(localDir));
                }

                _windField.Tick(center, basis, true);
            }
            else
            {
                CurrentWindDirection = Vector3.zero;
                _windField.Tick(center, basis, false);
            }

            if (weather == WeatherKind.LightningStorm && !underRoof)
            {
                TickLightning(center, basis, deltaTime);
            }
            else
            {
                ResetLightning();
            }
        }

        // 셰이더 전역 젖음(0 마름 ~ 1 흠뻑). 바닥이 어두워지고 얼룩 속 웅덩이가 하늘을 비춘다.
        private void SetWetness(float value)
        {
            _wetness = value;
            Shader.SetGlobalFloat(WetnessId, value);
        }

        // 셰이더 전역 비 내림(0~1). 윗면에 빗방울 튀김이 생긴다.
        private void SetRainFall(float value)
        {
            _rainFall = value;
            Shader.SetGlobalFloat(RainFallId, value);
        }

        public void Dispose()
        {
            SetWetness(0f);
            SetRainFall(0f);
            _rain.Dispose();
            _motes.Dispose();
            _leaves.Dispose();
            _snowPuffs.Dispose();
            _sandDrift.Dispose();
            _windField.Dispose();
            UnityEngine.Object.Destroy(_warningMaterial);
            UnityEngine.Object.Destroy(_boltMaterial);
            if (_root != null)
            {
                UnityEngine.Object.Destroy(_root.gameObject);
            }
        }

        private void TickLightning(Vector3 center, Quaternion basis, float deltaTime)
        {
            if (_lightningStriking)
            {
                _lightningPhase += deltaTime;
                if (_lightningPhase >= LightningBoltSeconds)
                {
                    ResetLightning();
                    _lightningTimer = LightningInterval;
                }

                return;
            }

            if (_lightningTelegraphing)
            {
                _lightningPhase += deltaTime;
                float pulse = Mathf.PingPong(_lightningPhase * 6f, 1f);
                _warningMaterial.SetColor(ShaderIds.BaseColor, Color.Lerp(new Color(1f, 0.85f, 0.2f, 0.8f), new Color(1f, 0.25f, 0.15f, 0.95f), pulse));
                _lightningWarningRenderer.sharedMaterial = _warningMaterial;
                if (_lightningPhase >= LightningTelegraphSeconds)
                {
                    _lightningTelegraphing = false;
                    _lightningStriking = true;
                    _lightningPhase = 0f;
                    _lightningWarning.SetActive(false);
                    _lightningBolt.SetActive(true);
                    _lightningBolt.transform.SetPositionAndRotation(_lightningTarget + (basis * (Vector3.up * 7f)), basis);
                    LightningStruck?.Invoke(_lightningTarget, LightningRadius);
                }

                return;
            }

            _lightningTimer -= deltaTime;
            if (_lightningTimer <= 0f)
            {
                float angle = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                float dist = UnityEngine.Random.Range(1.8f, 6.2f);
                Vector3 localOffset = new Vector3(Mathf.Cos(angle) * dist, 0.06f, Mathf.Sin(angle) * dist);
                _lightningTarget = center + (basis * localOffset);
                _lightningTelegraphing = true;
                _lightningPhase = 0f;
                _lightningWarning.SetActive(true);
                _lightningWarning.transform.SetPositionAndRotation(_lightningTarget, basis);
            }
        }

        private void ResetLightning()
        {
            _lightningTelegraphing = false;
            _lightningStriking = false;
            _lightningPhase = 0f;
            if (_lightningWarning != null)
            {
                _lightningWarning.SetActive(false);
            }

            if (_lightningBolt != null)
            {
                _lightningBolt.SetActive(false);
            }
        }

        private GameObject CreateCube(string name, Vector3 scale, Material material)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            UnityEngine.Object.Destroy(cube.GetComponent<Collider>());
            cube.transform.SetParent(_root, false);
            cube.transform.localScale = scale;
            Renderer renderer = cube.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return cube;
        }

        private static Material CreateMaterial(Shader shader, Color color)
        {
            var mat = new Material(shader);
            mat.SetColor(ShaderIds.BaseColor, color);
            mat.color = color;
            return mat;
        }
    }
}
