using System;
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
        // PROVISIONAL(확정 아님): 날씨 큐브 풀 크기·속도·낙뢰 주기/반경.
        private const int RainCount = 36;
        private const int WindCount = 22;
        private const float AreaRadius = 13f;
        private const float RainTop = 12f;
        private const float RainSpeed = 18f;
        private const float WindSpeed = 16f;
        private const float LightningInterval = 4.5f;
        private const float LightningTelegraphSeconds = 1.2f;
        private const float LightningBoltSeconds = 0.25f;
        private const float LightningRadius = 1.35f;

        private readonly Transform _root;
        private readonly Transform[] _rain = new Transform[RainCount];
        private readonly Vector3[] _rainOffsets = new Vector3[RainCount];
        private readonly Transform[] _wind = new Transform[WindCount];
        private readonly Vector3[] _windOffsets = new Vector3[WindCount];
        private readonly GameObject _lightningWarning;
        private readonly Renderer _lightningWarningRenderer;
        private readonly GameObject _lightningBolt;
        private readonly Material _rainMaterial;
        private readonly Material _windMaterial;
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

            Shader shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color") ?? Shader.Find("Standard");
            _rainMaterial = CreateMaterial(shader, new Color(0.45f, 0.72f, 1.0f, 0.85f));
            _windMaterial = CreateMaterial(shader, new Color(0.92f, 0.96f, 1.0f, 0.75f));
            _warningMaterial = CreateMaterial(shader, new Color(1.0f, 0.82f, 0.18f, 0.85f));
            _boltMaterial = CreateMaterial(shader, new Color(1.0f, 0.96f, 0.45f, 1.0f));

            for (int i = 0; i < RainCount; i++)
            {
                GameObject drop = CreateCube($"RainDrop_{i}", new Vector3(0.05f, 0.65f, 0.05f), _rainMaterial);
                _rain[i] = drop.transform;
                float angle = (i * 2.39996f);
                float dist = Mathf.Sqrt((i + 0.5f) / RainCount) * AreaRadius;
                _rainOffsets[i] = new Vector3(Mathf.Cos(angle) * dist, (i % 12) * (RainTop / 12f), Mathf.Sin(angle) * dist);
                drop.SetActive(false);
            }

            for (int i = 0; i < WindCount; i++)
            {
                GameObject streak = CreateCube($"WindStreak_{i}", new Vector3(1.1f, 0.05f, 0.06f), _windMaterial);
                _wind[i] = streak.transform;
                float side = (((i * 7) % WindCount) / (float)WindCount - 0.5f) * AreaRadius * 1.8f;
                float along = (((i * 13) % WindCount) / (float)WindCount - 0.5f) * AreaRadius * 2f;
                float height = 0.6f + ((i % 5) * 1.3f);
                _windOffsets[i] = new Vector3(along, height, side);
                streak.SetActive(false);
            }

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
                SetPoolActive(_rain, weather == WeatherKind.Rain && !underRoof);
                SetPoolActive(_wind, weather == WeatherKind.WindStorm && !underRoof);
                if (weather != WeatherKind.LightningStorm)
                {
                    ResetLightning();
                }
            }

            Vector3 center = explorer.Focus;
            Vector3 up = explorer.SurfaceNormal;
            Quaternion basis = Quaternion.FromToRotation(Vector3.up, up);

            IsExposedToRain = weather == WeatherKind.Rain && !underRoof;
            if (weather == WeatherKind.Rain)
            {
                bool showRain = !underRoof;
                SetPoolActive(_rain, showRain);
                if (showRain)
                {
                    for (int i = 0; i < RainCount; i++)
                    {
                        Vector3 o = _rainOffsets[i];
                        o.y -= RainSpeed * deltaTime;
                        if (o.y < 0f)
                        {
                            o.y += RainTop;
                        }

                        _rainOffsets[i] = o;
                        _rain[i].SetPositionAndRotation(center + (basis * o), basis);
                    }
                }
            }

            if (weather == WeatherKind.WindStorm && !underRoof)
            {
                SurfaceVector3 dir = WeatherMap.WindDirectionForSeed(explorer.Seed, explorer.StandingWorldGridCell);
                Vector3 localDir = new Vector3(dir.X, 0f, dir.Z).normalized;
                if (localDir.sqrMagnitude < 0.001f)
                {
                    localDir = Vector3.right;
                }

                CurrentWindDirection = (basis * localDir).normalized;
                Quaternion windRot = basis * Quaternion.LookRotation(localDir, Vector3.up) * Quaternion.Euler(0f, 90f, 0f);
                SetPoolActive(_wind, true);
                for (int i = 0; i < WindCount; i++)
                {
                    Vector3 o = _windOffsets[i];
                    o.x += WindSpeed * deltaTime;
                    if (o.x > AreaRadius)
                    {
                        o.x -= AreaRadius * 2f;
                    }

                    _windOffsets[i] = o;
                    Vector3 rotatedOffset = (localDir * o.x) + (Vector3.Cross(Vector3.up, localDir) * o.z) + (Vector3.up * o.y);
                    _wind[i].SetPositionAndRotation(center + (basis * rotatedOffset), windRot);
                }
            }
            else
            {
                CurrentWindDirection = Vector3.zero;
                if (weather == WeatherKind.WindStorm)
                {
                    SetPoolActive(_wind, false);
                }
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

        public void Dispose()
        {
            UnityEngine.Object.Destroy(_rainMaterial);
            UnityEngine.Object.Destroy(_windMaterial);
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
                _warningMaterial.SetColor("_BaseColor", Color.Lerp(new Color(1f, 0.85f, 0.2f, 0.8f), new Color(1f, 0.25f, 0.15f, 0.95f), pulse));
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

        private static void SetPoolActive(Transform[] pool, bool active)
        {
            for (int i = 0; i < pool.Length; i++)
            {
                if (pool[i].gameObject.activeSelf != active)
                {
                    pool[i].gameObject.SetActive(active);
                }
            }
        }

        private static Material CreateMaterial(Shader shader, Color color)
        {
            var mat = new Material(shader);
            mat.SetColor("_BaseColor", color);
            mat.color = color;
            return mat;
        }
    }
}
