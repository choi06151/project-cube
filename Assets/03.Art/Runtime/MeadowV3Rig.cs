using System.Collections.Generic;
using CUBE.Shared;
using CUBE.WorldSelect;
using UnityEngine;
using UnityEngine.Rendering;

namespace CUBE.Art
{
    /// <summary>
    /// 초원 시안 v3(Graytail 분위기)의 화면 쪽 연출을 한곳에서 켜고 끈다: 틸트시프트 피사계 심도·비네트 볼륨, 구름 그림자·랜턴 점광원 전역값,
    /// 캐릭터·적·바닥 무기 스프라이트의 조명 반응과 접지 그림자, 전경 수관 빌보드, HUD 뮤트 톤.
    /// 끄면 모든 것이 원래대로 돌아온다. PROVISIONAL(확정 아님): 모든 수치는 시험값이다.
    /// </summary>
    internal sealed class MeadowV3Rig
    {
        // 매 프레임 넣는 셰이더 값의 속성 번호.
        private static readonly int FocusYId = Shader.PropertyToID("_FocusY");
        private static readonly int GtCloudParamsId = Shader.PropertyToID("_GtCloudParams");
        private static readonly int GtCloudDirId = Shader.PropertyToID("_GtCloudDir");
        private static readonly int GtCloudAxisUId = Shader.PropertyToID("_GtCloudAxisU");
        private static readonly int GtCloudAxisVId = Shader.PropertyToID("_GtCloudAxisV");
        private static readonly int GtCloudShadeId = Shader.PropertyToID("_GtCloudShade");
        private static readonly int GtShadeLiftId = Shader.PropertyToID("_GtShadeLift");
        private static readonly int GtLightPos12Id = Shader.PropertyToID("_GtLightPos12");
        private static readonly int GtLightCol12Id = Shader.PropertyToID("_GtLightCol12");
        private static readonly int GtLightCountId = Shader.PropertyToID("_GtLightCount");

        private const float ScanSeconds = 0.5f;
        private const int MaxLights = 4;
        // 셰이더 광원 배열 크기(GraytailAtmosphere.hlsl). 랜턴 뒤 남는 칸은 무드 조명(F12)이 쓴다.
        private const int ShaderLights = GraytailMoodLights.ShaderLightCount;

        private static readonly Color SpriteSun = new(1.00f, 0.97f, 0.90f);
        private static readonly Color SpriteShade = new(0.58f, 0.64f, 0.76f);

        // 그늘 조정(LightingTuned) 때 캐릭터·적·드롭이 그늘에서 받는 빛. 지형 그늘보다 한 단 밝게 두어 몸이 땅에서 떨어져 보이게 한다. PROVISIONAL(확정 아님).
        private static readonly Color SpriteShadeTuned = new(0.74f, 0.77f, 0.84f);

        // 동굴 안에서 캐릭터·적·드롭이 받는 서늘한 지하 기본광(국소 점광원이 더해져 색온도 대비를 만든다). PROVISIONAL(확정 아님).
        private static readonly Color SpriteCaveShade = new(0.62f, 0.67f, 0.78f);

        // 그늘 조정 때 구름 그림자 안의 햇빛 비율. PROVISIONAL(확정 아님).
        private const float CloudShadeTuned = 0.20f;

        private readonly Transform _host;
        private readonly Transform _worldRoot;
        private readonly List<Light> _lights = new();
        private readonly Vector4[] _lightPositions = new Vector4[ShaderLights];
        private readonly Vector4[] _lightColors = new Vector4[ShaderLights];
        private readonly Dictionary<SpriteRenderer, SpriteTint> _sprites = new();
        private readonly Dictionary<Transform, GameObject> _blobs = new();
        private readonly List<SpriteRenderer> _removeBuffer = new();

        private readonly List<Transform> _glows = new();
        private Sprite _glowSprite;
        private Material _billboardMaterial;
        private Material _decalMaterial;
        private GameObject _overhangRoot;
        private MeadowBillboardField _overhangField;
        // 플레이어 발 위치를 넣어 주는 빌보드 상태. 탐험 화면이 바뀌면 지난 화면의 값을 지운다.
        private BillboardFocus _focus;
        private float _overhangDue = -1f;
        private float _nextScan;
        private bool _active;

        public MeadowV3Rig(Transform host, Transform worldRoot)
        {
            _host = host;
            _worldRoot = worldRoot;
        }

        /// <summary>2D 도트 빌보드용 컷아웃 재질(지형 셰이더와 같은 구름 그림자·광원을 받는다).</summary>
        public Material BillboardMaterial
        {
            get
            {
                if (_billboardMaterial == null)
                {
                    Shader shader = Resources.Load<Shader>("Graytail/GraytailBillboard");
                    _billboardMaterial = shader != null ? new Material(shader) { name = "Graytail_Billboard", hideFlags = HideFlags.HideAndDontSave } : null;
                }

                return _billboardMaterial;
            }
        }

        /// <summary>접지 그림자용 알파 재질.</summary>
        public Material DecalMaterial
        {
            get
            {
                if (_decalMaterial == null)
                {
                    _decalMaterial = new Material(Shader.Find("Sprites/Default")) { name = "Graytail_Decal", hideFlags = HideFlags.HideAndDontSave };
                }

                return _decalMaterial;
            }
        }

        /// <summary>화면 후처리 재질(컨트롤러가 풀스크린 블릿에 쓴다). 틸트시프트 초점선 값을 매 프레임 갱신받는다.</summary>
        public Material PostMaterial { get; set; }

        /// <summary>켜져 있는가.</summary>
        public bool Active => _active;

        /// <summary>v3 연출을 켜거나 끈다. 끄면 볼륨·광원·스프라이트 색·그림자·전경 수관·HUD 톤이 모두 원래대로 돌아온다.</summary>
        public void SetActive(bool on, Camera camera)
        {
            if (on == _active)
            {
                return;
            }

            _active = on;
            HudTone.Muted = on;
            if (on)
            {
                PushGlobals();
                return;
            }

            DestroyLights();
            _moths.Clear();
            RestoreSprites();
            DestroyOverhang();
            PushGlobals();
        }

        /// <summary>랜턴 위치마다 따뜻한 점광원을 둔다(실제 Light + 셰이더 전역값). 지형 높이가 정해진 뒤에 부른다.</summary>
        public void PlaceLanterns(SlotExplorer explorer, Vector2Int[] lanterns)
        {
            DestroyLights();
            if (explorer == null || lanterns == null)
            {
                return;
            }

            for (int i = 0; i < lanterns.Length && _lights.Count < MaxLights; i++)
            {
                if (!explorer.TrySurfaceGroundPoint(lanterns[i].x, lanterns[i].y, out Vector3 ground))
                {
                    continue;
                }

                var go = new GameObject($"LanternLight{i}");
                go.transform.SetParent(_host, false);
                go.transform.position = ground + (Vector3.up * 2.9f);
                var light = go.AddComponent<Light>();
                light.type = LightType.Point;
                light.color = MeadowCandidateSpec.LanternColor;
                light.intensity = MeadowCandidateSpec.LanternIntensity;
                light.range = MeadowCandidateSpec.LanternRange;
                light.shadows = LightShadows.None;
                _lights.Add(light);
                AddGlow(go.transform);
            }

            PushGlobals();
        }

        /// <summary>구도가 바뀐 뒤 잠시 있다가(카메라가 자리를 잡은 뒤) 전경 수관을 다시 건다.</summary>
        /// <summary>전경 수관 크기 배율. 큰 블록 시험(F11)이 카메라를 당긴 만큼 줄인다(기본 1). PROVISIONAL(확정 아님).</summary>
        // 구름 평면의 두 축(월드). 기본은 +Y 면(x, z).
        private Vector3 _cloudU = Vector3.right;
        private Vector3 _cloudV = Vector3.forward;

        public float OverhangScale { get; set; } = 1f;

        /// <summary>그늘 가독성 조정(그늘 바닥 밝기·캐릭터 그늘 빛). 끄면 원래 조명이다.</summary>
        public bool LightingTuned { get; set; } = true;

        /// <summary>무드 조명(F12)의 국소 광원. null 이면 랜턴만 넘긴다.</summary>
        public GraytailMoodLights MoodLights { get; set; }

        /// <summary>동굴 내부 진입 전환 정도(0 = 지상, 1 = 동굴 안). 스프라이트의 지상 구름 그림자를 줄이고 전경 나뭇잎을 숨긴다.</summary>
        public float CaveAmount { get; set; }

        /// <summary>켜진 랜턴 둘레 날벌레.</summary>
        public bool MothsEnabled { get; set; } = true;

        private readonly LanternMoths _moths = new();
        private GraytailLightShadows _shadowLights;

        /// <summary>무드 조명 광원 중 가까운 몇 개에 실제 그림자를 줄지(전후 비교용). PROVISIONAL(확정 아님).</summary>
        public bool MoodShadows { get; set; } = true;

        private float CloudShade => LightingTuned ? CloudShadeTuned : MeadowCandidateSpec.CloudShadeShare;

        public void RequestOverhang()
        {
            _overhangDue = Time.unscaledTime + 0.9f;
        }

        /// <summary>한 프레임: 전역값·DoF 초점·스프라이트 조명을 갱신한다.</summary>
        public void Tick(Camera camera, SlotExplorer explorer)
        {
            if (!_active || camera == null || explorer == null)
            {
                return;
            }

            Tick(
                camera,
                explorer.ViewRotation * new Vector3(explorer.FaceRight.X, explorer.FaceRight.Y, explorer.FaceRight.Z),
                explorer.ViewRotation * new Vector3(explorer.FaceForward.X, explorer.FaceForward.Y, explorer.FaceForward.Z),
                explorer.GroundFocus);
            if (_focus != explorer.BillboardFocus)
            {
                ClearFadeTarget();
                _focus = explorer.BillboardFocus;
            }

            // 점프 높이를 뺀 지면 기준: 점프할 때 초점 띠·나무 페이드가 따라 오르내리면 지형이 보였다 사라진다(사용자 제보 2026-12-15).
            _focus.FadeTarget = explorer.GroundFocus;
            _focus.AirLift = explorer.Focus - explorer.GroundFocus;
            if (_overhangDue > 0f && Time.unscaledTime >= _overhangDue)
            {
                _overhangDue = -1f;
                PlaceOverhang(camera, explorer);
            }

            if (_overhangRoot != null)
            {
                bool showOverhang = CaveAmount < 0.45f;
                if (_overhangRoot.activeSelf != showOverhang)
                {
                    _overhangRoot.SetActive(showOverhang);
                }
            }
        }

        /// <summary>지형 없이 쓰는 한 프레임(전투 작업장): 전경 수관을 뺀 나머지 연출을 갱신한다.</summary>
        /// <param name="groundRight">구름이 깔리는 지면의 오른쪽(월드).</param>
        /// <param name="groundForward">구름이 깔리는 지면의 앞쪽(월드).</param>
        /// <param name="focus">초점선을 맞출 플레이어 발 위치.</param>
        public void Tick(Camera camera, Vector3 groundRight, Vector3 groundForward, Vector3 focus)
        {
            if (!_active || camera == null)
            {
                return;
            }

            // 구름은 서 있는 큐브 면의 접선 평면에 깔린다(어느 면에서도 같은 모양으로 흐른다).
            _cloudU = groundRight;
            _cloudV = groundForward;
            PushGlobals();
            foreach (Transform glow in _glows)
            {
                if (glow != null)
                {
                    glow.rotation = camera.transform.rotation;
                }
            }

            if (PostMaterial != null)
            {
                // 틸트시프트 초점선 = 플레이어의 화면 세로 위치.
                PostMaterial.SetFloat(FocusYId, Mathf.Clamp(camera.WorldToViewportPoint(focus).y + 0.04f, 0.1f, 0.9f));
            }

            if (Time.unscaledTime >= _nextScan)
            {
                _nextScan = Time.unscaledTime + ScanSeconds;
                ScanSprites();
            }

            ApplySpriteLighting();
            _moths.Tick(_lights, MothsEnabled, camera, _host, DecalMaterial, Time.deltaTime);
        }

        /// <summary>정리: 만든 재질·볼륨 프로필을 지운다.</summary>
        public void Dispose()
        {
            SetActive(false, null);
            if (_billboardMaterial != null)
            {
                Object.Destroy(_billboardMaterial);
            }

            if (_decalMaterial != null)
            {
                Object.Destroy(_decalMaterial);
            }

            _shadowLights?.Dispose();
            _shadowLights = null;
        }

        // ── 전역 셰이더 값 ──

        private void PushGlobals()
        {
            Shader.SetGlobalVector(GtCloudParamsId, new Vector4(MeadowCandidateSpec.CloudScale, MeadowCandidateSpec.CloudSpeed, MeadowCandidateSpec.CloudLow, MeadowCandidateSpec.CloudHigh));
            Shader.SetGlobalVector(GtCloudDirId, new Vector4(0.8f, 0.6f, 0f, 0f));
            Shader.SetGlobalVector(GtCloudAxisUId, _cloudU);
            Shader.SetGlobalVector(GtCloudAxisVId, _cloudV);
            Shader.SetGlobalFloat(GtCloudShadeId, _active ? CloudShade : 1f);
            Shader.SetGlobalFloat(GtShadeLiftId, _active && LightingTuned ? 1f : 0f);
            int count = _active ? _lights.Count : 0;
            int mood = _active && MoodLights != null ? Mathf.Min(MoodLights.Count, ShaderLights - count) : 0;
            for (int i = 0; i < ShaderLights; i++)
            {
                if (i >= count && i < count + mood)
                {
                    _lightPositions[i] = MoodLights.Positions[i - count];
                    _lightColors[i] = MoodLights.Colors[i - count];
                }
                else if (i < count && _lights[i] != null)
                {
                    Vector3 p = _lights[i].transform.position;
                    _lightPositions[i] = new Vector4(p.x, p.y, p.z, _lights[i].range);
                    Color c = _lights[i].color * _lights[i].intensity;
                    _lightColors[i] = new Vector4(c.r, c.g, c.b, 1f);
                }
                else
                {
                    _lightPositions[i] = Vector4.zero;
                    _lightColors[i] = Vector4.zero;
                }
            }

            Shader.SetGlobalVectorArray(GtLightPos12Id, _lightPositions);
            Shader.SetGlobalVectorArray(GtLightCol12Id, _lightColors);
            Shader.SetGlobalFloat(GtLightCountId, count + mood);
            if (_shadowLights == null && mood > 0 && MoodShadows)
            {
                _shadowLights = new GraytailLightShadows(_host);
            }

            // 주인공을 따라다니는 광원(무드 첫 칸)은 머리 위 수관에 가려 발밑 빛 웅덩이가 통째로 꺼지므로 그림자를 주지 않는다.
            int shadowed = MoodShadows ? Mathf.Clamp(mood - 1, 0, GraytailLightShadows.Count) : 0;
            _shadowLights?.Sync(_lightPositions, count + 1, shadowed);
        }

        private void DestroyLights()
        {
            foreach (Light light in _lights)
            {
                if (light != null)
                {
                    Object.Destroy(light.gameObject);
                }
            }

            _lights.Clear();
            _glows.Clear();
            _moths.Clear();
        }

        // 랜턴 불꽃 둘레의 따뜻한 번짐(빌보드). 알파 블렌드로 그려 어두운 곳에서 더 도드라진다. PROVISIONAL(확정 아님): 크기·세기.
        private void AddGlow(Transform lightHolder)
        {
            if (_glowSprite == null)
            {
                const int Size = 64;
                var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, name = "LanternGlow" };
                var pixels = new Color[Size * Size];
                for (int y = 0; y < Size; y++)
                {
                    for (int x = 0; x < Size; x++)
                    {
                        float dx = (x - ((Size - 1) * 0.5f)) / (Size * 0.5f);
                        float dy = (y - ((Size - 1) * 0.5f)) / (Size * 0.5f);
                        float fall = Mathf.Clamp01(1f - Mathf.Sqrt((dx * dx) + (dy * dy)));
                        pixels[(y * Size) + x] = new Color(1f, 0.66f, 0.30f, fall * fall * 0.85f);
                    }
                }

                texture.SetPixels(pixels);
                texture.Apply(false, true);
                _glowSprite = Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), Size / 4.2f, 0, SpriteMeshType.FullRect);
            }

            var go = new GameObject("LanternGlow");
            go.transform.SetParent(lightHolder, false);
            go.transform.localPosition = new Vector3(0f, -0.25f, 0f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = _glowSprite;
            renderer.sharedMaterial = DecalMaterial;
            renderer.sortingOrder = 6;
            _glows.Add(go.transform);
        }

        // ── 스프라이트(캐릭터·적·바닥 무기) 조명 반응 + 접지 그림자 ──

        private struct SpriteTint
        {
            public Color Original;
            public Color Written;
        }

        private readonly List<SpriteRenderer> _keyBuffer = new();

        private void ScanSprites()
        {
            foreach (SpriteRenderer sprite in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
            {
                if (sprite == null || _sprites.ContainsKey(sprite) || sprite.sharedMaterial == _billboardMaterial || sprite.sharedMaterial == _decalMaterial
                    || sprite.name == "Bb" || sprite.name == "GraytailItemMarker")
                {
                    continue;
                }

                _sprites[sprite] = new SpriteTint { Original = sprite.color, Written = sprite.color };
                Transform parent = sprite.transform.parent;
                if (parent == null)
                {
                    continue;
                }

                // 접지 그림자: 적(Look2D)은 몸 뿌리, 플레이어(DetailPlayer/Sprite)는 그 뿌리 밑에 깐다.
                Transform root = parent.name == "Look2D" ? parent.parent : parent.name == "DetailPlayer" ? parent : null;
                if (root != null && !_blobs.ContainsKey(root))
                {
                    var blob = new GameObject("GraytailContactShadow");
                    blob.transform.SetParent(root, false);
                    blob.transform.localPosition = new Vector3(0f, 0.04f, 0f);
                    blob.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                    blob.transform.localScale = Vector3.one * (parent.name == "DetailPlayer" ? 1.7f : 2.0f);
                    var renderer = blob.AddComponent<SpriteRenderer>();
                    renderer.sprite = MeadowBillboardSprites.ShadowBlob;
                    renderer.sharedMaterial = DecalMaterial;
                    renderer.color = new Color(1f, 1f, 1f, 0.75f);
                    renderer.sortingOrder = -3;
                    _blobs[root] = blob;
                }
            }
        }

        private void ApplySpriteLighting()
        {
            float time = Time.timeSinceLevelLoad;
            _removeBuffer.Clear();
            // 매 프레임 새 목록을 만들지 않게 키 버퍼를 재사용한다(순회 중 사전 값을 바꾸므로 키를 먼저 복사).
            _keyBuffer.Clear();
            _keyBuffer.AddRange(_sprites.Keys);
            foreach (SpriteRenderer sprite in _keyBuffer)
            {
                if (sprite == null)
                {
                    _removeBuffer.Add(sprite);
                    continue;
                }

                SpriteTint state = _sprites[sprite];
                // 게임 코드가 색을 바꿨다면(피격 번쩍임 등) 그 값을 새 원본으로 본다.
                Color current = sprite.color;
                if (current != state.Written)
                {
                    state.Original = current;
                }

                Color tint = LightAt(sprite.transform.position, time);
                Color written = new(state.Original.r * tint.r, state.Original.g * tint.g, state.Original.b * tint.b, state.Original.a);
                if (written != current)
                {
                    sprite.color = written;
                }

                state.Written = written;
                _sprites[sprite] = state;
            }

            foreach (SpriteRenderer dead in _removeBuffer)
            {
                _sprites.Remove(dead);
            }
        }

        private void RestoreSprites()
        {
            foreach (KeyValuePair<SpriteRenderer, SpriteTint> entry in _sprites)
            {
                if (entry.Key != null)
                {
                    // 우리가 쓴 색이 그대로면 원본으로, 게임 코드가 바꿨으면 그대로 둔다.
                    if (entry.Key.color == entry.Value.Written)
                    {
                        entry.Key.color = entry.Value.Original;
                    }
                }
            }

            _sprites.Clear();
            foreach (GameObject blob in _blobs.Values)
            {
                if (blob != null)
                {
                    Object.Destroy(blob);
                }
            }

            _blobs.Clear();
        }

        // 셰이더(GraytailBillboard)와 같은 식: 구름 그림자로 햇빛·그늘을 섞고, 랜턴이 가까우면 따뜻하게 밝힌다.
        private Color LightAt(Vector3 position, float time)
        {
            float cave = Mathf.Clamp01(CaveAmount);
            float cloud = CloudMask(position, time);
            float share = Mathf.Lerp(CloudShade, 1f, cloud);
            Color outdoorLight = Color.Lerp(LightingTuned ? SpriteShadeTuned : SpriteShade, SpriteSun, share);
            Color light = Color.Lerp(outdoorLight, SpriteCaveShade, cave);
            for (int i = 0; i < _lights.Count && i < MaxLights; i++)
            {
                if (_lights[i] == null)
                {
                    continue;
                }

                float distance = Vector3.Distance(position, _lights[i].transform.position);
                float falloff = Mathf.Clamp01(1f - (distance / _lights[i].range));
                falloff *= falloff;
                Color warm = _lights[i].color * (_lights[i].intensity * falloff * 0.55f);
                light.r += warm.r;
                light.g += warm.g;
                light.b += warm.b;
            }

            if (MoodLights != null)
            {
                // 무드 조명: 머리 위 빛(0번)은 몸을 따라다니므로 빼고, 둘레 발광 구역 빛만 몸에 번지게 한다.
                for (int i = 1; i < MoodLights.Count; i++)
                {
                    Vector4 p = MoodLights.Positions[i];
                    float distance = Vector3.Distance(position, new Vector3(p.x, p.y, p.z));
                    float falloff = Mathf.Clamp01(1f - (distance / Mathf.Max(0.01f, p.w)));
                    falloff *= falloff * 0.45f;
                    light.r += MoodLights.Colors[i].x * falloff;
                    light.g += MoodLights.Colors[i].y * falloff;
                    light.b += MoodLights.Colors[i].z * falloff;
                }
            }

            light.r = Mathf.Min(light.r, 1.15f);
            light.g = Mathf.Min(light.g, 1.15f);
            light.b = Mathf.Min(light.b, 1.15f);
            return light;
        }

        // GraytailAtmosphere.hlsl 의 GtCloudMask 와 같다(1 = 햇빛, 0 = 구름 그림자).
        private float CloudMask(Vector3 position, float time)
        {
            float snappedX = Mathf.Floor(Vector3.Dot(position, _cloudU) * 16f) / 16f;
            float snappedZ = Mathf.Floor(Vector3.Dot(position, _cloudV) * 16f) / 16f;
            float qx = (snappedX * MeadowCandidateSpec.CloudScale) + (0.8f * time * MeadowCandidateSpec.CloudSpeed);
            float qz = (snappedZ * MeadowCandidateSpec.CloudScale) + (0.6f * time * MeadowCandidateSpec.CloudSpeed);
            float n = (ValueNoise(qx, qz) * 0.65f) + (ValueNoise((qx * 2.13f) + 7.3f, (qz * 2.13f) + 7.3f) * 0.35f);
            float t = Mathf.Clamp01((n - MeadowCandidateSpec.CloudLow) / (MeadowCandidateSpec.CloudHigh - MeadowCandidateSpec.CloudLow));
            return t * t * (3f - (2f * t));
        }

        private static float Frac(float value)
        {
            return value - Mathf.Floor(value);
        }

        private static float Hash21(float x, float y)
        {
            float px = Frac(x * 123.34f);
            float py = Frac(y * 456.21f);
            float d = (px * (px + 45.32f)) + (py * (py + 45.32f));
            px += d;
            py += d;
            return Frac(px * py);
        }

        private static float ValueNoise(float x, float y)
        {
            float ix = Mathf.Floor(x);
            float iy = Mathf.Floor(y);
            float fx = x - ix;
            float fy = y - iy;
            fx = fx * fx * (3f - (2f * fx));
            fy = fy * fy * (3f - (2f * fy));
            float a = Hash21(ix, iy);
            float b = Hash21(ix + 1f, iy);
            float c = Hash21(ix, iy + 1f);
            float d = Hash21(ix + 1f, iy + 1f);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }

        // ── 전경 수관 ──

        // 카메라 앞쪽 프레임 가장자리에 큰 잎 층을 월드에 건다(월드 좌표라 걸으면 시차로 흘러간다). 플레이어를 가릴 때는 디더로 비운다.
        private void PlaceOverhang(Camera camera, SlotExplorer explorer)
        {
            DestroyOverhang();
            if (BillboardMaterial == null)
            {
                return;
            }

            _overhangRoot = new GameObject("GraytailForegroundOverhang");
            _overhangRoot.transform.SetParent(_host, false);
            _overhangField = _overhangRoot.AddComponent<MeadowBillboardField>();
            _overhangField.Focus = explorer.BillboardFocus;
            float depth = Vector3.Distance(camera.transform.position, explorer.Focus) * 0.74f;
            Sprite[] leaves = MeadowBillboardSprites.LeafClusters;
            // 뷰포트 위치(x, y)와 크기. 위쪽 두 모서리에 걸친다.
            Vector3[] anchors = { new(0.02f, 1.00f, 1f), new(0.24f, 1.07f, 0.65f), new(0.99f, 0.98f, 1f), new(0.80f, 1.07f, 0.62f) };
            for (int i = 0; i < anchors.Length; i++)
            {
                Vector3 world = camera.ViewportToWorldPoint(new Vector3(anchors[i].x, anchors[i].y, depth));
                var go = new GameObject("OverhangLeaf");
                go.transform.SetParent(_overhangRoot.transform, false);
                go.transform.position = world;
                go.transform.localScale = Vector3.one * (2.0f * anchors[i].z * OverhangScale);
                var renderer = go.AddComponent<SpriteRenderer>();
                renderer.sprite = leaves[i % leaves.Length];
                renderer.sharedMaterial = BillboardMaterial;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                _overhangField.Register(renderer, true, true, new Color(0.62f, 0.68f, 0.64f, 1f));
            }
        }

        private void DestroyOverhang()
        {
            if (_overhangRoot != null)
            {
                Object.Destroy(_overhangRoot);
                _overhangRoot = null;
            }

            _overhangField = null;
            ClearFadeTarget();
        }

        private void ClearFadeTarget()
        {
            if (_focus != null)
            {
                _focus.FadeTarget = null;
                _focus = null;
            }
        }
    }
}
