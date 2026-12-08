using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace CUBE.DioramaTest
{
    /// <summary>
    /// 아트 느낌 시험용 장면(확인용 도구, 아트 시안·게임 규칙 아님). 큐브만으로 산·동굴·나무를 만들고
    /// 캡슐 캐릭터를 아이소메트릭 쿼터뷰로 걷게 한다. 두 가지를 비교한다:
    /// A = 일반 해상도 렌더, B = 저해상도 렌더를 확대(Tab). 동굴·산에 들어가면 카메라 앞을 가리는 큐브를 걷어낸다(컷어웨이).
    /// 월드는 Play 때 코드로 만든다(씬 파일에는 카메라·조명·이 컴포넌트만 저장).
    /// </summary>
    public sealed class DioramaTestView : MonoBehaviour
    {
        private enum VoxelClass
        {
            Ground,
            Mountain,
            Wood,
            Leaf,
        }

        // PROVISIONAL(확정 아님): 아래 수치는 모두 시험용이다.
        private const int GroundMin = -10;
        private const int GroundMax = 28;
        private const int CaveMinX = 9;
        private const int CaveMaxX = 11;
        private const int CaveMaxZ = 11;
        private const int CaveHeight = 3;
        private const float MountainCenter = 10.5f;
        private const float PlayerHeight = 1.8f;
        private const float CameraDistance = 30f;

        [SerializeField] private Camera _camera;
        [SerializeField] private Light _sun;
        [SerializeField] private float _orthoSize = 6f;
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private int _lowResHeight = 240;
        [SerializeField] private float _cutawayRadius = 2.2f;

        private readonly Dictionary<Vector3Int, VoxelClass> _solid = new();
        private readonly Dictionary<Color, Material> _materials = new();
        private readonly List<Renderer> _voxelRenderers = new();
        private readonly List<Vector3> _voxelCenters = new();
        private readonly List<float> _voxelTops = new();

        private Renderer[] _renderers;
        private Vector3[] _centers;
        private float[] _tops;
        private bool[] _hidden;

        private readonly HashSet<Vector3Int> _carved = new();

        private Transform _player;
        private SpriteRenderer _playerSprite;
        private float _walkClock;
        private Light _playerLight;
        private Vector3 _feet;
        private float _displayFeetY;
        private Vector3 _cameraFocus;
        private float _darkness;
        private bool _lowRes;
        private RenderTexture _lowResTexture;
        private Mesh _cubeMesh;
        private Color _daylightAmbient;

        /// <summary>true 면 저해상도 렌더(B), false 면 일반 해상도(A).</summary>
        public bool IsLowRes => _lowRes;

        /// <summary>캐릭터 발 위치(월드 좌표).</summary>
        public Vector3 PlayerFeet => _feet;

        /// <summary>
        /// 다른 장면(월드 선택)이 이 컴포넌트를 코드로 만들어 쓸 때 카메라와 태양을 넘긴다.
        /// 오브젝트를 비활성 상태로 만들어 <c>AddComponent</c> 한 뒤, 활성화하기 전에 호출한다(<c>Awake</c> 가 월드를 만든다).
        /// </summary>
        public void Initialize(Camera camera, Light sun)
        {
            _camera = camera;
            _sun = sun;
        }

        private void Awake()
        {
            if (_camera == null)
            {
                _camera = Camera.main;
            }

            _daylightAmbient = new Color(0.78f, 0.78f, 0.86f);
            BuildWorld();
            CreatePlayer();
            Teleport(10.5f, -5f);
        }

        private void Update()
        {
            ReadInput(Time.deltaTime);
            Step(Time.deltaTime);
        }

        private void OnDestroy()
        {
            if (_lowResTexture != null)
            {
                // 카메라를 다른 장면과 나눠 쓸 때 해제된 텍스처가 카메라에 남지 않게 한다.
                if (_camera != null && _camera.targetTexture == _lowResTexture)
                {
                    _camera.targetTexture = null;
                }

                _lowResTexture.Release();
                Destroy(_lowResTexture);
            }

            foreach (Material material in _materials.Values)
            {
                Destroy(material);
            }
        }

        /// <summary>캐릭터를 그 칸의 바닥 위로 옮기고 카메라를 즉시 맞춘다.</summary>
        public void Teleport(float x, float z)
        {
            int cellX = Mathf.FloorToInt(x);
            int cellZ = Mathf.FloorToInt(z);
            for (int y = 40; y >= -3; y--)
            {
                if (_solid.ContainsKey(new Vector3Int(cellX, y, cellZ))
                    && !_solid.ContainsKey(new Vector3Int(cellX, y + 1, cellZ))
                    && !_solid.ContainsKey(new Vector3Int(cellX, y + 2, cellZ)))
                {
                    _feet = new Vector3(x, y + 1f, z);
                    _displayFeetY = _feet.y;
                    _cameraFocus = _feet;
                    Step(0f);
                    return;
                }
            }
        }

        /// <summary>일반 해상도(A) / 저해상도(B) 전환.</summary>
        public void SetLowRes(bool lowRes)
        {
            _lowRes = lowRes;
            ApplyRenderMode();
        }

        /// <summary>카메라 확대 정도(직교 크기)를 정한다. 값이 작을수록 크게 보인다.</summary>
        public void SetOrthoSize(float size)
        {
            _orthoSize = Mathf.Clamp(size, 3f, 12f);
        }

        /// <summary>한 프레임 갱신: 바닥 높이 보간, 카메라, 컷어웨이, 동굴 어둡기. 캡처 때 직접 호출할 수 있다.</summary>
        public void Step(float deltaTime)
        {
            if (_player == null || _camera == null)
            {
                return;
            }

            float blend = deltaTime <= 0f ? 1f : 1f - Mathf.Exp(-18f * deltaTime);
            _displayFeetY = Mathf.Lerp(_displayFeetY, _feet.y, blend);
            Vector3 shown = new(_feet.x, _displayFeetY, _feet.z);
            _player.position = shown;
            _player.rotation = Quaternion.Euler(0f, 45f, 0f);
            if (_playerSprite != null)
            {
                // 걷는 동안 살짝 통통 튄다. 세운 스프라이트는 쿼터뷰에서 세로가 cos(35.264°)로 줄어 보이므로 그만큼 늘려 맞춘다.
                float bob = _walkClock > 0f ? Mathf.Abs(Mathf.Sin(Time.time * 12f)) * 0.06f : 0f;
                _playerSprite.transform.localPosition = new Vector3(0f, bob, 0f);
                _playerSprite.transform.localScale = new Vector3(1f, 1f / 0.8165f, 1f);
            }

            _cameraFocus = Vector3.Lerp(_cameraFocus, shown, deltaTime <= 0f ? 1f : 1f - Mathf.Exp(-8f * deltaTime));
            _camera.orthographicSize = _orthoSize;
            Quaternion rotation = Quaternion.Euler(35.264f, 45f, 0f);
            _camera.transform.rotation = rotation;
            _camera.transform.position = _cameraFocus + rotation * (Vector3.back * CameraDistance);

            UpdateDarkness(deltaTime);
            UpdateCutaway();
            ApplyRenderMode();
        }

        /// <summary>현재 장면을 PNG 로 저장한다(1920x1080). 저해상도면 낮은 해상도로 그린 뒤 최근접으로 확대한다.</summary>
        public void CaptureToPng(string path, bool lowRes)
        {
            const int OutputWidth = 1920;
            const int OutputHeight = 1080;
            int renderHeight = lowRes ? _lowResHeight : OutputHeight;
            int renderWidth = Mathf.RoundToInt(renderHeight * (float)OutputWidth / OutputHeight);

            var small = new RenderTexture(renderWidth, renderHeight, 24) { filterMode = FilterMode.Point, antiAliasing = 1 };
            var big = new RenderTexture(OutputWidth, OutputHeight, 0);
            RenderTexture previousTarget = _camera.targetTexture;
            RenderTexture previousActive = RenderTexture.active;
            float previousAspect = _camera.aspect;

            // 일반 모드에서도 같은 구도로 맞추기 위해 비율을 16:9 로 고정한다.
            _camera.aspect = (float)OutputWidth / OutputHeight;
            _camera.targetTexture = small;
            _camera.Render();
            _camera.Render();
            Graphics.Blit(small, big);

            RenderTexture.active = big;
            var texture = new Texture2D(OutputWidth, OutputHeight, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, OutputWidth, OutputHeight), 0, 0);
            texture.Apply();
            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? ".");
            File.WriteAllBytes(path, texture.EncodeToPNG());

            RenderTexture.active = previousActive;
            _camera.targetTexture = previousTarget;
            _camera.ResetAspect();
            if (previousAspect > 0f)
            {
                _camera.aspect = previousAspect;
            }

            small.Release();
            big.Release();
            Destroy(small);
            Destroy(big);
            Destroy(texture);
        }

        private void ReadInput(float deltaTime)
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            if (keyboard.tabKey.wasPressedThisFrame)
            {
                SetLowRes(!_lowRes);
            }

            if (keyboard.qKey.isPressed)
            {
                SetOrthoSize(_orthoSize - 4f * deltaTime);
            }

            if (keyboard.eKey.isPressed)
            {
                SetOrthoSize(_orthoSize + 4f * deltaTime);
            }

            float horizontal = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f)
                - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f);
            float vertical = (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f)
                - (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1f : 0f);
            _walkClock = horizontal != 0f || vertical != 0f ? 1f : 0f;
            if (horizontal == 0f && vertical == 0f)
            {
                return;
            }

            if (_playerSprite != null && horizontal != 0f)
            {
                _playerSprite.flipX = horizontal < 0f;
            }

            // 화면 위쪽 = 월드 (+x,+z) 대각선, 화면 오른쪽 = (+x,-z).
            Vector3 forward = new Vector3(1f, 0f, 1f).normalized;
            Vector3 right = new Vector3(1f, 0f, -1f).normalized;
            Vector3 move = (forward * vertical + right * horizontal).normalized * (_moveSpeed * deltaTime);
            MoveBy(move);
        }

        private void MoveBy(Vector3 move)
        {
            if (TryStand(_feet.x + move.x, _feet.z + move.z, _feet.y, out float feetY))
            {
                _feet = new Vector3(_feet.x + move.x, feetY, _feet.z + move.z);
            }
            else if (TryStand(_feet.x + move.x, _feet.z, _feet.y, out feetY))
            {
                _feet = new Vector3(_feet.x + move.x, feetY, _feet.z);
            }
            else if (TryStand(_feet.x, _feet.z + move.z, _feet.y, out feetY))
            {
                _feet = new Vector3(_feet.x, feetY, _feet.z + move.z);
            }
        }

        // 캡슐 반지름 0.35 의 네 모서리가 모두 설 수 있어야 한다. 한 칸 오르기 가능, 세 칸까지 내려가기 가능.
        private bool TryStand(float x, float z, float feetY, out float newFeetY)
        {
            const float Margin = 0.35f;
            newFeetY = float.MinValue;
            for (int i = 0; i < 4; i++)
            {
                float px = x + (i % 2 == 0 ? -Margin : Margin);
                float pz = z + (i < 2 ? -Margin : Margin);
                if (!TryFindFloor(Mathf.FloorToInt(px), Mathf.FloorToInt(pz), feetY, out float floorY))
                {
                    return false;
                }

                newFeetY = Mathf.Max(newFeetY, floorY);
            }

            return true;
        }

        private bool TryFindFloor(int cellX, int cellZ, float feetY, out float floorY)
        {
            int standing = Mathf.RoundToInt(feetY) - 1;
            for (int k = standing + 1; k >= standing - 3; k--)
            {
                if (_solid.ContainsKey(new Vector3Int(cellX, k, cellZ))
                    && !_solid.ContainsKey(new Vector3Int(cellX, k + 1, cellZ))
                    && !_solid.ContainsKey(new Vector3Int(cellX, k + 2, cellZ)))
                {
                    floorY = k + 1f;
                    return true;
                }
            }

            floorY = 0f;
            return false;
        }

        private void UpdateDarkness(float deltaTime)
        {
            bool inCave = _feet.x >= CaveMinX && _feet.x <= CaveMaxX + 1 && _feet.z >= 3.5f && _feet.z <= CaveMaxZ + 1
                && _feet.y < CaveHeight + 0.5f;
            float target = inCave ? 1f : 0f;
            _darkness = deltaTime <= 0f ? target : Mathf.MoveTowards(_darkness, target, deltaTime * 2.5f);

            if (_sun != null)
            {
                _sun.intensity = Mathf.Lerp(1.1f, 0.85f, _darkness);
            }

            // 동굴 안의 어두움은 대부분 지붕 그림자와 어두운 암벽 색이 맡는다. 전역 광원은 살짝만 낮춘다.
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Color.Lerp(_daylightAmbient, new Color(0.5f, 0.5f, 0.66f), _darkness);
            if (_playerLight != null)
            {
                _playerLight.intensity = _darkness * 2.2f;
            }
        }

        // 캐릭터에서 카메라 쪽으로 뻗은 통로에 걸리는 큐브를 그림자만 남기고 숨긴다. 발보다 낮은 큐브는 가리지 않으므로 바닥은 그대로다.
        private void UpdateCutaway()
        {
            if (_renderers == null)
            {
                return;
            }

            Vector3 center = _feet + Vector3.up * (PlayerHeight * 0.5f);
            Vector3 toCamera = -_camera.transform.forward;
            float radiusSquared = _cutawayRadius * _cutawayRadius;
            float minTop = _feet.y + 0.6f;
            for (int i = 0; i < _renderers.Length; i++)
            {
                bool hide = false;
                if (_tops[i] > minTop)
                {
                    Vector3 offset = _centers[i] - center;
                    float along = Vector3.Dot(offset, toCamera);
                    if (along > 0.8f)
                    {
                        hide = (offset - toCamera * along).sqrMagnitude < radiusSquared;
                    }
                }

                if (hide != _hidden[i])
                {
                    _hidden[i] = hide;
                    _renderers[i].shadowCastingMode = hide ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
                }
            }
        }

        private void ApplyRenderMode()
        {
            if (_camera == null)
            {
                return;
            }

            if (!_lowRes)
            {
                if (_camera.targetTexture != null && _camera.targetTexture == _lowResTexture)
                {
                    _camera.targetTexture = null;
                }

                return;
            }

            int height = _lowResHeight;
            int width = Mathf.Max(1, Mathf.RoundToInt(height * (float)Screen.width / Mathf.Max(1, Screen.height)));
            if (_lowResTexture == null || _lowResTexture.width != width || _lowResTexture.height != height)
            {
                if (_lowResTexture != null)
                {
                    _camera.targetTexture = null;
                    _lowResTexture.Release();
                    Destroy(_lowResTexture);
                }

                _lowResTexture = new RenderTexture(width, height, 24)
                {
                    name = "DioramaLowRes",
                    filterMode = FilterMode.Point,
                    antiAliasing = 1,
                };
            }

            _camera.targetTexture = _lowResTexture;
        }

        private void OnGUI()
        {
            if (_lowRes && _lowResTexture != null && Event.current.type == EventType.Repaint)
            {
                GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), _lowResTexture, ScaleMode.StretchToFill, false);
            }

            float renderHeight = _lowRes ? _lowResHeight : Screen.height;
            float pixelsPerMeter = renderHeight / (_orthoSize * 2f);
            string text = $"Mode {(_lowRes ? "B low-res" : "A full-res")}   render {renderHeight:0}px tall   {pixelsPerMeter:0.0} px/m   "
                + $"sprite 21px tall = {1.05f * pixelsPerMeter:0}px on screen\n"
                + "WASD/arrows move   Tab A/B   Q/E zoom   (test scene: cubes + capsule, not final art)";
            var style = new GUIStyle(GUI.skin.label) { fontSize = 14 };
            style.normal.textColor = Color.black;
            GUI.Label(new Rect(11f, 9f, 1400f, 50f), text, style);
            style.normal.textColor = Color.white;
            GUI.Label(new Rect(10f, 8f, 1400f, 50f), text, style);
        }

        private void CreatePlayer()
        {
            // 루트는 발 위치. 그림자는 보이지 않는 캡슐이 만들고(ShadowsOnly), 화면에 보이는 것은 도트 스프라이트 빌보드다.
            _player = new GameObject("Player").transform;
            _player.SetParent(transform, false);

            GameObject shadowCaster = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            shadowCaster.name = "ShadowCaster";
            Destroy(shadowCaster.GetComponent<Collider>());
            shadowCaster.transform.SetParent(_player, false);
            shadowCaster.transform.localPosition = new Vector3(0f, 0.5f, 0f);
            shadowCaster.transform.localScale = new Vector3(0.6f, 0.5f, 0.6f);
            shadowCaster.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.ShadowsOnly;

            var spriteObject = new GameObject("Sprite (pixel placeholder)");
            spriteObject.transform.SetParent(_player, false);
            _playerSprite = spriteObject.AddComponent<SpriteRenderer>();
            _playerSprite.sprite = CreateHeroSprite();

            var lightObject = new GameObject("Torch");
            lightObject.transform.SetParent(_player, false);
            lightObject.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            _playerLight = lightObject.AddComponent<Light>();
            _playerLight.type = LightType.Point;
            _playerLight.color = new Color(1f, 0.82f, 0.58f);
            _playerLight.range = 6f;
            _playerLight.intensity = 0f;
            _playerLight.shadows = LightShadows.None;
        }

        // 임시 도트 도안(16x21, 팔레트 시험용): 이 장면 안에서 쓰는 자리표시자이며 채택된 캐릭터 아트가 아니다.
        // 1 스프라이트 픽셀 = 월드 0.05m = 저해상도(B) 렌더의 1 픽셀(240px 높이, 줌 6 기준 20px/m)이다.
        /// <summary>시험용 도트 캐릭터 스프라이트(자리표시자). 월드 선택 장면의 탐험 화면도 같이 쓴다.</summary>
        public static Sprite CreateHeroSprite()
        {
            string[] rows =
            {
                "................",
                ".....OOOOOO.....",
                "....OGGGGGGO....",
                "...OGGGhGGGGO...",
                "..OGGGGGGGGGGO..",
                "..OOOOOOOOOOOO..",
                "...OSSSSSSSSO...",
                "...OSESSSSESO...",
                "...OSESSSSESO...",
                "...OPSSSSSSPO...",
                "...OSSSMMSSSO...",
                "....OOSSSSOO....",
                "....OCCCCCCO....",
                "...OTTTTTTTTO...",
                "...OTTTttTTTO...",
                "...OSTTttTTSO...",
                "....OTTTTTTO....",
                "....OLLLLLLO....",
                "....OLLOOLLO....",
                "....OBBOOBBO....",
                "....OOOOOOOO....",
            };
            var palette = new Dictionary<char, Color32>
            {
                ['O'] = new Color32(0x4a, 0x3b, 0x5c, 255),
                ['G'] = new Color32(0x8f, 0xd9, 0xa8, 255),
                ['h'] = new Color32(0xc4, 0xf0, 0xd2, 255),
                ['S'] = new Color32(0xff, 0xdc, 0xbf, 255),
                ['E'] = new Color32(0x3a, 0x2f, 0x4a, 255),
                ['P'] = new Color32(0xff, 0xaa, 0xb4, 255),
                ['M'] = new Color32(0xd9, 0x7a, 0x7a, 255),
                ['C'] = new Color32(0xff, 0x9a, 0x8c, 255),
                ['T'] = new Color32(0xff, 0xf3, 0xd6, 255),
                ['t'] = new Color32(0xe8, 0xd5, 0xb8, 255),
                ['L'] = new Color32(0xc9, 0xa6, 0x7e, 255),
                ['B'] = new Color32(0x8a, 0x62, 0x55, 255),
            };

            int height = rows.Length;
            int width = rows[0].Length;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                name = "HeroPlaceholder",
            };
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    char key = rows[height - 1 - y][x];
                    pixels[y * width + x] = palette.TryGetValue(key, out Color32 color) ? color : new Color32(0, 0, 0, 0);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0f), 20f);
        }

        private void BuildWorld()
        {
            GameObject primitive = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _cubeMesh = primitive.GetComponent<MeshFilter>().sharedMesh;
            Destroy(primitive);

            // 바닥: 두 겹 + 완만한 둔덕.
            for (int x = GroundMin; x < GroundMax; x++)
            {
                for (int z = GroundMin; z < GroundMax; z++)
                {
                    float bump = Mathf.PerlinNoise((x + 100f) * 0.17f, (z + 100f) * 0.17f);
                    int top = bump > 0.64f ? 0 : -1;
                    for (int y = -2; y <= top; y++)
                    {
                        _solid[new Vector3Int(x, y, z)] = VoxelClass.Ground;
                    }
                }
            }

            // 섬 아랫부분: 층마다 두 칸씩 줄어들어 허공에 뜬 디오라마 조각처럼 보이게 한다.
            for (int y = -3; y >= -9; y--)
            {
                int inset = (-2 - y) * 2;
                for (int x = GroundMin + inset; x < GroundMax - inset; x++)
                {
                    for (int z = GroundMin + inset; z < GroundMax - inset; z++)
                    {
                        _solid[new Vector3Int(x, y, z)] = VoxelClass.Ground;
                    }
                }
            }

            // 산: 가운데가 높은 원뿔에 잡음을 섞는다.
            for (int x = -4; x < 25; x++)
            {
                for (int z = -4; z < 25; z++)
                {
                    float dx = x + 0.5f - MountainCenter;
                    float dz = z + 0.5f - MountainCenter;
                    float distance = Mathf.Sqrt(dx * dx + dz * dz) * 0.7f + Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dz)) * 0.3f;
                    distance += (Mathf.PerlinNoise(x * 0.33f + 50f, z * 0.33f + 50f) - 0.5f) * 2.4f;
                    int height = Mathf.RoundToInt(14f - 0.95f * distance);
                    for (int y = 0; y < height; y++)
                    {
                        _solid[new Vector3Int(x, y, z)] = VoxelClass.Mountain;
                    }
                }
            }

            // 동굴: 산 앞쪽에서 안쪽으로 뚫린 터널(폭 3, 높이 3).
            for (int x = CaveMinX; x <= CaveMaxX; x++)
            {
                for (int z = GroundMin; z <= CaveMaxZ; z++)
                {
                    for (int y = 0; y < CaveHeight; y++)
                    {
                        var carvedCell = new Vector3Int(x, y, z);
                        _solid.Remove(carvedCell);
                        _carved.Add(carvedCell);
                    }
                }
            }

            PlaceTree(-3, 2);
            PlaceTree(1, -6);
            PlaceTree(5, -4);
            PlaceTree(16, -4);
            PlaceTree(21, -2);
            PlaceTree(-5, 9);
            PlaceTree(0, -2);

            var root = new GameObject("Voxels").transform;
            root.SetParent(transform, false);
            foreach (KeyValuePair<Vector3Int, VoxelClass> pair in _solid)
            {
                Vector3Int cell = pair.Key;
                bool airAbove = !_solid.ContainsKey(cell + Vector3Int.up);
                if (!IsExposed(cell, airAbove))
                {
                    continue;
                }

                var cube = new GameObject("v");
                cube.transform.SetParent(root, false);
                Vector3 center = new(cell.x + 0.5f, cell.y + 0.5f, cell.z + 0.5f);
                cube.transform.position = center;
                cube.AddComponent<MeshFilter>().sharedMesh = _cubeMesh;
                var meshRenderer = cube.AddComponent<MeshRenderer>();
                meshRenderer.sharedMaterial = GetMaterial(IsCaveWall(cell) ? CaveColor(cell) : ColorFor(cell, pair.Value, airAbove));
                _voxelRenderers.Add(meshRenderer);
                _voxelCenters.Add(center);
                _voxelTops.Add(center.y + 0.5f);
            }

            _renderers = _voxelRenderers.ToArray();
            _centers = _voxelCenters.ToArray();
            _tops = _voxelTops.ToArray();
            _hidden = new bool[_renderers.Length];

            BuildDecorations();
        }

        // 꽃·작은 바위·동굴 수정·구름. 컷어웨이 대상이 아니며 걷는 데 영향이 없다.
        private void BuildDecorations()
        {
            var root = new GameObject("Decor").transform;
            root.SetParent(transform, false);
            Color[] flowers =
            {
                new(1f, 0.72f, 0.82f), new(1f, 0.93f, 0.62f), new(0.98f, 0.98f, 1f), new(0.8f, 0.74f, 1f),
            };

            foreach (KeyValuePair<Vector3Int, VoxelClass> pair in _solid)
            {
                Vector3Int cell = pair.Key;
                if (pair.Value != VoxelClass.Ground || _solid.ContainsKey(cell + Vector3Int.up) || cell.y < -1)
                {
                    continue;
                }

                if (cell.x >= CaveMinX - 1 && cell.x <= CaveMaxX + 1 && cell.z >= -2 && cell.z <= 4)
                {
                    continue;
                }

                int hash = (cell.x * 92837111 ^ cell.z * 689287499) & 0x7fffffff;
                float top = cell.y + 1f;
                if (hash % 17 == 0)
                {
                    float jitterX = (hash >> 4) % 100 / 100f * 0.6f + 0.2f;
                    float jitterZ = (hash >> 11) % 100 / 100f * 0.6f + 0.2f;
                    AddDecoCube(root, new Vector3(cell.x + jitterX, top + 0.14f, cell.z + jitterZ), 0.28f, flowers[(hash >> 7) % flowers.Length]);
                }
                else if (hash % 61 == 1)
                {
                    AddDecoCube(root, new Vector3(cell.x + 0.5f, top + 0.22f, cell.z + 0.5f), 0.55f, new Color(0.74f, 0.72f, 0.8f));
                }
            }

            // 동굴 수정(자체 발광 + 작은 점 광원).
            Vector3[] crystals = { new(9.4f, 0.35f, 5.5f), new(11.6f, 0.35f, 8.5f), new(9.5f, 0.35f, 10.4f) };
            Color[] crystalColors = { new(0.5f, 0.95f, 1f), new(1f, 0.6f, 0.9f), new(0.6f, 1f, 0.8f) };
            for (int i = 0; i < crystals.Length; i++)
            {
                Material glow = GetMaterial(crystalColors[i]);
                glow.EnableKeyword("_EMISSION");
                glow.SetColor("_EmissionColor", crystalColors[i] * 2.5f);
                GameObject crystal = AddDecoCube(root, crystals[i], 0.5f, crystalColors[i]);
                crystal.transform.rotation = Quaternion.Euler(0f, 30f, 0f);
                var crystalLight = new GameObject("CrystalLight").AddComponent<Light>();
                crystalLight.transform.SetParent(crystal.transform, false);
                crystalLight.type = LightType.Point;
                crystalLight.color = crystalColors[i];
                crystalLight.range = 4.5f;
                crystalLight.intensity = 1.6f;
                crystalLight.shadows = LightShadows.None;
            }

            // 섬 주위 구름.
            Vector2[] clouds =
            {
                new(-26f, 10f), new(-22f, -24f), new(8f, -30f), new(40f, -20f), new(46f, 10f), new(38f, 44f), new(10f, 48f), new(-24f, 38f),
            };
            for (int i = 0; i < clouds.Length; i++)
            {
                // 겹쳐 쌓은 납작한 큐브 6개로 뭉게구름 한 덩이.
                for (int part = 0; part < 6; part++)
                {
                    int seed = i * 7 + part * 13;
                    float offsetX = (seed % 7 - 3) * 1.8f;
                    float offsetZ = (seed % 5 - 2) * 1.8f;
                    var scale = new Vector3(4f + seed % 3 * 1.5f, 1.4f + (seed % 2) * 0.8f, 3.4f + seed % 3);
                    AddDecoCube(root, new Vector3(clouds[i].x + offsetX, -8f + (part % 3) * 0.6f, clouds[i].y + offsetZ), scale, Color.white);
                }
            }
        }

        private GameObject AddDecoCube(Transform parent, Vector3 position, float size, Color color)
        {
            return AddDecoCube(parent, position, new Vector3(size, size, size), color);
        }

        private GameObject AddDecoCube(Transform parent, Vector3 position, Vector3 scale, Color color)
        {
            var cube = new GameObject("deco");
            cube.transform.SetParent(parent, false);
            cube.transform.position = position;
            cube.transform.localScale = scale;
            cube.AddComponent<MeshFilter>().sharedMesh = _cubeMesh;
            cube.AddComponent<MeshRenderer>().sharedMaterial = GetMaterial(color);
            return cube;
        }

        private void PlaceTree(int x, int z)
        {
            int ground = -3;
            for (int y = 3; y >= -2; y--)
            {
                if (_solid.ContainsKey(new Vector3Int(x, y, z)))
                {
                    ground = y;
                    break;
                }
            }

            if (ground < -2)
            {
                return;
            }

            for (int i = 1; i <= 3; i++)
            {
                _solid[new Vector3Int(x, ground + i, z)] = VoxelClass.Wood;
            }

            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dz = -1; dz <= 1; dz++)
                {
                    for (int dy = 3; dy <= 4; dy++)
                    {
                        _solid[new Vector3Int(x + dx, ground + dy, z + dz)] = VoxelClass.Leaf;
                    }
                }
            }

            _solid[new Vector3Int(x, ground + 5, z)] = VoxelClass.Leaf;
        }

        // 터널 안쪽(z>=3)에서 뚫린 칸과 맞닿은 벽·바닥·천장은 어두운 청보라로 칠해 입구가 어두운 구멍으로 읽히게 한다.
        private bool IsCaveWall(Vector3Int cell)
        {
            if (cell.z < 2)
            {
                return false;
            }

            return _carved.Contains(cell + Vector3Int.up) || _carved.Contains(cell + Vector3Int.down)
                || _carved.Contains(cell + Vector3Int.left) || _carved.Contains(cell + Vector3Int.right)
                || _carved.Contains(cell + new Vector3Int(0, 0, 1)) || _carved.Contains(cell + new Vector3Int(0, 0, -1));
        }

        private static Color CaveColor(Vector3Int cell)
        {
            int shade = (cell.x * 73856093 ^ cell.y * 19349663 ^ cell.z * 83492791) & 0x7fffffff;
            return (shade % 3) switch
            {
                0 => new Color(0.17f, 0.15f, 0.3f),
                1 => new Color(0.13f, 0.12f, 0.25f),
                _ => new Color(0.2f, 0.18f, 0.34f),
            };
        }

        private bool IsExposed(Vector3Int cell, bool airAbove)
        {
            return airAbove
                || !_solid.ContainsKey(cell + Vector3Int.down)
                || !_solid.ContainsKey(cell + Vector3Int.left)
                || !_solid.ContainsKey(cell + Vector3Int.right)
                || !_solid.ContainsKey(cell + new Vector3Int(0, 0, 1))
                || !_solid.ContainsKey(cell + new Vector3Int(0, 0, -1));
        }

        // 파스텔·저채도 시험 팔레트(PROVISIONAL). 같은 종류 안에서 세 가지 명도를 섞어 단조로움을 줄인다.
        private static Color ColorFor(Vector3Int cell, VoxelClass kind, bool airAbove)
        {
            int shade = (cell.x * 73856093 ^ cell.y * 19349663 ^ cell.z * 83492791) & 0x7fffffff;
            shade %= 3;
            switch (kind)
            {
                case VoxelClass.Wood:
                    return shade == 0 ? new Color(0.66f, 0.5f, 0.4f) : new Color(0.6f, 0.45f, 0.36f);
                case VoxelClass.Leaf:
                    return shade switch
                    {
                        0 => new Color(0.45f, 0.74f, 0.5f),
                        1 => new Color(0.5f, 0.78f, 0.54f),
                        _ => new Color(0.42f, 0.7f, 0.48f),
                    };
                case VoxelClass.Mountain:
                    if (airAbove && cell.y <= 1)
                    {
                        return GrassColor(shade);
                    }

                    if (cell.y >= 12)
                    {
                        return shade switch
                        {
                            0 => new Color(0.97f, 0.98f, 1f),
                            1 => new Color(0.93f, 0.95f, 0.99f),
                            _ => new Color(0.99f, 0.99f, 1f),
                        };
                    }

                    if (cell.y >= 7)
                    {
                        return shade switch
                        {
                            0 => new Color(0.82f, 0.8f, 0.88f),
                            1 => new Color(0.78f, 0.77f, 0.86f),
                            _ => new Color(0.86f, 0.84f, 0.92f),
                        };
                    }

                    return shade switch
                    {
                        0 => new Color(0.72f, 0.7f, 0.78f),
                        1 => new Color(0.68f, 0.66f, 0.75f),
                        _ => new Color(0.76f, 0.74f, 0.82f),
                    };
                default:
                    if (airAbove)
                    {
                        return GrassColor(shade);
                    }

                    if (cell.y <= -4)
                    {
                        return shade switch
                        {
                            0 => new Color(0.72f, 0.62f, 0.6f),
                            1 => new Color(0.66f, 0.57f, 0.57f),
                            _ => new Color(0.77f, 0.67f, 0.64f),
                        };
                    }

                    return shade switch
                    {
                        0 => new Color(0.8f, 0.66f, 0.52f),
                        1 => new Color(0.75f, 0.61f, 0.48f),
                        _ => new Color(0.84f, 0.7f, 0.56f),
                    };
            }
        }

        private static Color GrassColor(int shade)
        {
            return shade switch
            {
                0 => new Color(0.66f, 0.84f, 0.52f),
                1 => new Color(0.6f, 0.8f, 0.5f),
                _ => new Color(0.7f, 0.86f, 0.56f),
            };
        }

        private Material GetMaterial(Color color)
        {
            if (_materials.TryGetValue(color, out Material material))
            {
                return material;
            }

            material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = $"Diorama {color}" };
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", 0f);
            material.SetFloat("_Metallic", 0f);
            _materials[color] = material;
            return material;
        }
    }
}
