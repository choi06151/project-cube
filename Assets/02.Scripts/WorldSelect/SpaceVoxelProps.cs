using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 큐브 화면 우주 배경을 천천히 떠다니는 복셀 운석·우주 쓰레기(디렉터 요청 2026-12-15).
    /// 작은 블록 덩어리들이 굴러가며 화면을 가로지르고, 화면 밖으로 나가면 반대편 가장자리에서 다시 들어온다.
    /// 월드 축에 맞춘 블록 메시라 큐브와 같은 쿼터뷰로 윗면·옆면이 보이고, 큐브 뒤(깊이 멀리)에서 남색 안개로 가라앉아 눈에 덜 띈다.
    /// 화면 위쪽 띠(HUD 자리)는 비워 둔다. PROVISIONAL(확정 아님): 개수·속도·크기·색·모양.
    /// </summary>
    public sealed class SpaceVoxelProps : IDisposable
    {
        // 아주 먼 배경이라 큐브의 블록(약 0.03)보다 훨씬 잘게 그린다(화면 반높이 = 1 기준). 먼 층일수록 더 작고 느리다.
        // 디렉터 요청 2026-12-15: "훨씬 더 멀리". 배경 소품은 큐브 도트 밀도 기준의 예외로 두고 적용 범위를 여기에 한정한다. PROVISIONAL(확정 아님).
        private const float FarVoxelSize = 0.0072f;
        private const float MidVoxelSize = 0.0115f;
        private const float DustVoxelSize = 0.0042f;
        private const float StreakVoxelSize = 0.010f;

        // 카메라 앞쪽 거리(원거리 평면의 비율). 큐브(카메라에서 약 30 단위)보다 훨씬 뒤.
        private const float DepthFraction = 0.62f;

        private const int RockCount = 16;
        private const int DebrisCount = 8;
        private const int DustCount = 40;

        // 떠다니는 영역(화면 반높이 단위). 위쪽 띠(HUD·안정도 글자)는 비운다.
        private const float LaneMinY = -0.94f;
        private const float LaneMaxY = 0.34f;
        private const float EdgeMargin = 0.35f;

        private sealed class Piece
        {
            public GameObject Object;
            public float X;
            public float Y;
            public float VelocityX;
            public float VelocityY;
            public Vector3 SpinAxis;
            public float SpinDegreesPerSecond;
            public Quaternion Rotation;
            public float VoxelSize;
            public bool Far;
            public bool Dust;
        }

        private readonly GameObject _root;
        private readonly Camera _camera;
        private readonly Random _random = new(20261215);
        private readonly List<Mesh> _rockMeshes = new();
        private readonly List<Mesh> _debrisMeshes = new();
        private readonly List<Piece> _pieces = new();
        private readonly List<Material> _materials = new();
        private float _lastTime;
        private Mesh _dustMesh;
        private Mesh _streakMesh;
        private GameObject _streak;
        private float _streakTimer;
        private float _streakAge;
        private bool _streakFlying;
        private Vector2 _streakStart;
        private Vector2 _streakDirection;

        public SpaceVoxelProps(Transform parent, Camera camera)
        {
            _camera = camera;
            _root = new GameObject("SpaceVoxelProps");
            _root.transform.SetParent(parent, false);
            Shader shader = Resources.Load<Shader>("Space/SpaceVoxel");
            if (shader == null)
            {
                Debug.LogError("Space/SpaceVoxel 셰이더를 찾지 못해 우주 복셀 조각을 그리지 않는다.");
                return;
            }

            // 멀수록(안개 짙음) 더 흐리다. 두 단계의 재질을 나눠 쓴다.
            Material far = CreateMaterial(shader, 0.84f, 0.5f);
            Material mid = CreateMaterial(shader, 0.70f, 0.7f);

            for (int i = 0; i < 6; i++)
            {
                _rockMeshes.Add(BuildRock(1 + (i % 3), 100 + i));
            }

            _debrisMeshes.Add(BuildSolarPanel());
            _debrisMeshes.Add(BuildStrut());
            _debrisMeshes.Add(BuildSatellite());
            _debrisMeshes.Add(BuildPlate());
            _debrisMeshes.Add(BuildCrystals());
            _debrisMeshes.Add(BuildPod());
            _dustMesh = BuildDust();
            _streakMesh = BuildStreak();

            float aspect = Mathf.Max(0.1f, camera != null ? camera.aspect : 1.78f);
            for (int i = 0; i < RockCount; i++)
            {
                Mesh mesh = _rockMeshes[_random.Next(_rockMeshes.Count)];
                bool farTier = _random.NextDouble() < 0.6;
                AddPiece("Rock", mesh, farTier ? far : mid, farTier, aspect);
            }

            for (int i = 0; i < DebrisCount; i++)
            {
                Mesh mesh = _debrisMeshes[_random.Next(_debrisMeshes.Count)];
                bool farTier = _random.NextDouble() < 0.7;
                AddPiece("Debris", mesh, farTier ? far : mid, farTier, aspect);
            }

            for (int i = 0; i < DustCount; i++)
            {
                AddPiece("Dust", _dustMesh, far, true, aspect, true);
            }

            _streak = new GameObject("ShootingStar");
            _streak.transform.SetParent(_root.transform, false);
            _streak.AddComponent<MeshFilter>().sharedMesh = _streakMesh;
            var streakRenderer = _streak.AddComponent<MeshRenderer>();
            streakRenderer.sharedMaterial = CreateMaterial(shader, 0.15f, 1f);
            streakRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            streakRenderer.receiveShadows = false;
            _streak.SetActive(false);
            _streakTimer = Range(6f, 12f);
        }

        public void SetActive(bool active)
        {
            if (_root != null)
            {
                _root.SetActive(active);
            }
        }

        /// <summary>카메라를 옮긴 뒤(LateUpdate)에 부른다. 조각을 한 프레임 움직이고 현재 직교 카메라에 맞춘다.</summary>
        public void Sync()
        {
            if (_camera == null || !_camera.orthographic || _root == null || !_root.activeSelf)
            {
                return;
            }

            float now = Time.unscaledTime;
            float dt = Mathf.Clamp(now - _lastTime, 0f, 0.1f);
            _lastTime = now;

            float half = _camera.orthographicSize;
            float aspect = Mathf.Max(0.1f, _camera.aspect);
            Transform cam = _camera.transform;
            float depth = _camera.farClipPlane * DepthFraction;
            float limit = aspect + EdgeMargin;
            UpdateStreak(dt, half, aspect, cam, depth);
            foreach (Piece piece in _pieces)
            {
                piece.X += piece.VelocityX * dt;
                piece.Y += piece.VelocityY * dt;
                piece.Rotation = Quaternion.AngleAxis(piece.SpinDegreesPerSecond * dt, piece.SpinAxis) * piece.Rotation;
                if (Mathf.Abs(piece.X) > limit && Mathf.Sign(piece.X) == Mathf.Sign(piece.VelocityX))
                {
                    Respawn(piece, limit);
                }
                else if (piece.Y < LaneMinY - 0.2f || piece.Y > LaneMaxY + 0.2f)
                {
                    piece.VelocityY = -piece.VelocityY;
                }

                Vector3 position = cam.position + (cam.forward * depth) + (cam.right * (piece.X * half)) + (cam.up * (piece.Y * half));
                piece.Object.transform.SetPositionAndRotation(position, piece.Rotation);
                piece.Object.transform.localScale = Vector3.one * (piece.VoxelSize * half);
            }
        }

        public void Dispose()
        {
            foreach (Mesh mesh in _rockMeshes)
            {
                DestroyObject(mesh);
            }

            foreach (Mesh mesh in _debrisMeshes)
            {
                DestroyObject(mesh);
            }

            foreach (Material material in _materials)
            {
                DestroyObject(material);
            }

            DestroyObject(_dustMesh);
            DestroyObject(_streakMesh);
            _rockMeshes.Clear();
            _debrisMeshes.Clear();
            _materials.Clear();
            _pieces.Clear();
            if (_root != null)
            {
                UnityEngine.Object.Destroy(_root);
            }
        }

        private static void DestroyObject(UnityEngine.Object target)
        {
            if (target != null)
            {
                UnityEngine.Object.Destroy(target);
            }
        }

        private Material CreateMaterial(Shader shader, float haze, float dim)
        {
            var material = new Material(shader);
            material.SetFloat("_HazeAmount", haze);
            material.SetFloat("_Dim", dim);
            material.SetFloat("_RimStrength", 0.15f);
            _materials.Add(material);
            return material;
        }

        private float Range(float min, float max)
        {
            return min + ((float)_random.NextDouble() * (max - min));
        }

        private void AddPiece(string name, Mesh mesh, Material material, bool far, float aspect, bool dust = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_root.transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var meshRenderer = go.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = material;
            meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;
            var piece = new Piece { Object = go, Far = far, Dust = dust, VoxelSize = dust ? DustVoxelSize : far ? FarVoxelSize : MidVoxelSize };
            Randomize(piece);
            piece.X = Range(-aspect, aspect);
            piece.Rotation = UnityEngine.Random.rotationUniform;
            _pieces.Add(piece);
        }

        // 속도·방향·구르는 축을 새로 뽑는다. 천천히 가로질러 멀리 있는 느낌을 준다.
        private void Randomize(Piece piece)
        {
            float speed = piece.Dust ? Range(0.004f, 0.014f) : piece.Far ? Range(0.008f, 0.030f) : Range(0.016f, 0.052f);
            float direction = _random.NextDouble() < 0.5 ? -1f : 1f;
            piece.VelocityX = speed * direction;
            piece.VelocityY = Range(-0.012f, 0.012f);
            piece.Y = Range(LaneMinY, LaneMaxY);
            piece.SpinAxis = new Vector3(Range(-1f, 1f), Range(-1f, 1f), Range(-1f, 1f)).normalized;
            piece.SpinDegreesPerSecond = piece.Dust ? 0f : Range(4f, 20f);
        }

        private void Respawn(Piece piece, float limit)
        {
            Randomize(piece);
            piece.X = -Mathf.Sign(piece.VelocityX) * limit;
        }

        // 가끔 가로지르는 별똥별: 꼬리가 있는 빛줄기가 화면 아래쪽으로 비스듬히 빠르게 지나간다. 위쪽 띠(HUD)로는 들어가지 않는다.
        private void UpdateStreak(float dt, float half, float aspect, Transform cam, float depth)
        {
            if (!_streakFlying)
            {
                _streakTimer -= dt;
                if (_streakTimer > 0f)
                {
                    return;
                }

                _streakFlying = true;
                _streakAge = 0f;
                bool leftward = _random.NextDouble() < 0.5;
                float angle = Range(-0.55f, -0.25f);
                _streakDirection = new Vector2(leftward ? -Mathf.Cos(angle) : Mathf.Cos(angle), leftward ? -Mathf.Sin(angle) * -1f : Mathf.Sin(angle));
                _streakDirection.y = -Mathf.Abs(_streakDirection.y);
                _streakDirection.Normalize();
                _streakStart = new Vector2(leftward ? aspect + EdgeMargin : -aspect - EdgeMargin, Range(-0.1f, LaneMaxY + 0.15f));
                _streak.SetActive(true);
            }

            _streakAge += dt;
            const float Speed = 1.25f;
            Vector2 position = _streakStart + (_streakDirection * (Speed * _streakAge));
            float roll = Mathf.Atan2(_streakDirection.y, _streakDirection.x) * Mathf.Rad2Deg;
            // 꼬리(메시의 -x 쪽)가 진행 반대쪽을 향하도록 화면 평면에서 돌린다.
            Quaternion rotation = cam.rotation * Quaternion.Euler(0f, 0f, roll);
            _streak.transform.SetPositionAndRotation(
                cam.position + (cam.forward * depth) + (cam.right * (position.x * half)) + (cam.up * (position.y * half)),
                rotation);
            _streak.transform.localScale = Vector3.one * (StreakVoxelSize * half);
            if (Mathf.Abs(position.x) > aspect + EdgeMargin + 0.3f || position.y < LaneMinY - 0.3f)
            {
                _streakFlying = false;
                _streak.SetActive(false);
                _streakTimer = Range(14f, 32f);
            }
        }

        // ---- 복셀 메시 ----

        private static readonly Vector3Int[] Directions =
        {
            new(1, 0, 0), new(-1, 0, 0), new(0, 1, 0), new(0, -1, 0), new(0, 0, 1), new(0, 0, -1),
        };

        private static float Hash(int x, int y, int z, int seed)
        {
            unchecked
            {
                uint h = (uint)((x * 374761393) + (y * 668265263) + (z * 2147483647) + (seed * 362437));
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xFFFFu) / 65535f;
            }
        }

        // 블록마다 조금씩 다른 밝기(큐브 지형 블록처럼 질감이 생긴다).
        private static Color Jitter(Color color, Vector3Int c, int seed)
        {
            float k = 0.9f + (Hash(c.x, c.y, c.z, seed) * 0.2f);
            return new Color(color.r * k, color.g * k, color.b * k, 1f);
        }

        // 울퉁불퉁한 운석: 반지름을 칸마다 흔들어 모서리가 들쭉날쭉하다. 회갈색 바탕에 가끔 푸른 얼음·붉은 광물 점.
        private static Mesh BuildRock(int radius, int seed)
        {
            var voxels = new Dictionary<Vector3Int, Color>();
            int extent = radius + 1;
            for (int x = -extent; x <= extent; x++)
            {
                for (int y = -extent; y <= extent; y++)
                {
                    for (int z = -extent; z <= extent; z++)
                    {
                        var c = new Vector3Int(x, y, z);
                        float reach = radius * (0.72f + (Hash(x, y, z, seed) * 0.62f));
                        if (c.sqrMagnitude > reach * reach)
                        {
                            continue;
                        }

                        float pick = Hash(x, y, z, seed + 9);
                        Color tone = pick > 0.965f ? Glow(new Color(0.45f, 0.95f, 0.90f))
                            : pick > 0.93f ? new Color(0.55f, 0.72f, 0.85f)
                            : pick < 0.06f ? new Color(0.72f, 0.40f, 0.28f)
                            : Color.Lerp(new Color(0.40f, 0.37f, 0.38f), new Color(0.58f, 0.53f, 0.50f), Hash(x, y, z, seed + 3));
                        voxels[c] = Jitter(tone, c, seed);
                    }
                }
            }

            return BuildMesh("Rock", voxels);
        }

        // 알파 0.4 = 은은히 빛남, 0.1 = 깜빡이는 신호등(셰이더 규칙).
        private static Color Glow(Color color)
        {
            return new Color(color.r, color.g, color.b, 0.4f);
        }

        private static Color Beacon(Color color)
        {
            return new Color(color.r, color.g, color.b, 0.1f);
        }

        // 빛나는 수정 무리: 세로 기둥 몇 개가 비스듬히 모여 있다.
        private static Mesh BuildCrystals()
        {
            var voxels = new Dictionary<Vector3Int, Color>();
            int[] heights = { 4, 3, 2, 3 };
            int[,] spots = { { 0, 0 }, { 1, 0 }, { 0, 1 }, { -1, 0 } };
            for (int i = 0; i < heights.Length; i++)
            {
                for (int y = 0; y < heights[i]; y++)
                {
                    Color tone = y == heights[i] - 1 ? Glow(new Color(0.78f, 0.60f, 1.0f)) : Glow(new Color(0.40f, 0.62f, 1.0f));
                    voxels[new Vector3Int(spots[i, 0], y, spots[i, 1])] = tone;
                }
            }

            voxels[new Vector3Int(0, -1, 0)] = new Color(0.34f, 0.32f, 0.38f);
            voxels[new Vector3Int(1, -1, 0)] = new Color(0.30f, 0.29f, 0.34f);
            voxels[new Vector3Int(-1, -1, 0)] = new Color(0.30f, 0.29f, 0.34f);
            return BuildMesh("Crystals", voxels);
        }

        // 탈출 캡슐: 흰 선체에 주황 줄과 푸르게 빛나는 창, 꼭대기에 깜빡이는 붉은 신호등.
        private static Mesh BuildPod()
        {
            var voxels = new Dictionary<Vector3Int, Color>();
            for (int z = -2; z <= 2; z++)
            {
                for (int x = 0; x <= 1; x++)
                {
                    for (int y = 0; y <= 1; y++)
                    {
                        var c = new Vector3Int(x, y, z);
                        voxels[c] = z == 0 ? new Color(0.88f, 0.52f, 0.24f) : Jitter(new Color(0.86f, 0.88f, 0.92f), c, 41);
                    }
                }
            }

            voxels[new Vector3Int(0, 0, -3)] = new Color(0.56f, 0.58f, 0.64f);
            voxels[new Vector3Int(1, 1, 1)] = Glow(new Color(0.45f, 0.80f, 1.0f));
            voxels[new Vector3Int(1, 1, -1)] = Glow(new Color(0.45f, 0.80f, 1.0f));
            voxels[new Vector3Int(0, 2, 0)] = Beacon(new Color(1.0f, 0.25f, 0.20f));
            return BuildMesh("Pod", voxels);
        }

        private static Mesh BuildDust()
        {
            var voxels = new Dictionary<Vector3Int, Color> { [Vector3Int.zero] = Glow(new Color(0.70f, 0.82f, 1.0f)) };
            return BuildMesh("Dust", voxels);
        }

        // 별똥별: 머리(+x 끝)는 밝고 뒤로 갈수록 푸르게 사그라드는 꼬리.
        private static Mesh BuildStreak()
        {
            var voxels = new Dictionary<Vector3Int, Color>();
            for (int i = 0; i < 12; i++)
            {
                float t = i / 11f; // 0 = 꼬리 끝, 1 = 머리
                Color tone = Color.Lerp(new Color(0.30f, 0.45f, 0.95f), new Color(1.0f, 0.95f, 0.80f), t * t);
                voxels[new Vector3Int(i, 0, 0)] = Glow(tone);
                if (i > 7)
                {
                    voxels[new Vector3Int(i, 1, 0)] = Glow(Color.Lerp(tone, new Color(0.5f, 0.6f, 1f), 0.4f));
                }
            }

            return BuildMesh("Streak", voxels);
        }

        private static Mesh BuildSolarPanel()
        {
            var voxels = new Dictionary<Vector3Int, Color>();
            for (int x = -3; x <= 3; x++)
            {
                for (int z = -1; z <= 1; z++)
                {
                    bool frame = Mathf.Abs(x) == 3 || Mathf.Abs(z) == 1 || x == 0;
                    voxels[new Vector3Int(x, 0, z)] = frame ? new Color(0.66f, 0.68f, 0.72f) : new Color(0.20f, 0.30f, 0.58f);
                }
            }

            return BuildMesh("SolarPanel", voxels);
        }

        private static Mesh BuildStrut()
        {
            var voxels = new Dictionary<Vector3Int, Color>();
            for (int x = -4; x <= 4; x++)
            {
                voxels[new Vector3Int(x, 0, 0)] = x % 2 == 0 ? new Color(0.62f, 0.64f, 0.68f) : new Color(0.46f, 0.48f, 0.52f);
            }

            voxels[new Vector3Int(-4, 1, 0)] = Beacon(new Color(1.0f, 0.30f, 0.22f));
            voxels[new Vector3Int(4, -1, 0)] = new Color(0.62f, 0.64f, 0.68f);
            return BuildMesh("Strut", voxels);
        }

        // 작은 인공위성 잔해: 회색 본체 + 금색 한 칸 + 부러진 날개.
        private static Mesh BuildSatellite()
        {
            var voxels = new Dictionary<Vector3Int, Color>();
            for (int x = -1; x <= 0; x++)
            {
                for (int y = -1; y <= 0; y++)
                {
                    for (int z = -1; z <= 0; z++)
                    {
                        voxels[new Vector3Int(x, y, z)] = Jitter(new Color(0.58f, 0.60f, 0.64f), new Vector3Int(x, y, z), 21);
                    }
                }
            }

            voxels[new Vector3Int(0, 1, 0)] = new Color(0.90f, 0.72f, 0.30f);
            voxels[new Vector3Int(-1, 2, -1)] = Beacon(new Color(0.35f, 1.0f, 0.55f));
            voxels[new Vector3Int(-1, 1, -1)] = new Color(0.46f, 0.48f, 0.52f);
            for (int x = 1; x <= 3; x++)
            {
                voxels[new Vector3Int(x, 0, 0)] = new Color(0.20f, 0.30f, 0.58f);
            }

            voxels[new Vector3Int(2, 0, 1)] = new Color(0.20f, 0.30f, 0.58f);
            return BuildMesh("Satellite", voxels);
        }

        // 녹슨 선체 파편: 얇고 모서리가 빠진 판.
        private static Mesh BuildPlate()
        {
            var voxels = new Dictionary<Vector3Int, Color>();
            for (int x = -2; x <= 1; x++)
            {
                for (int z = -2; z <= 1; z++)
                {
                    if ((x == -2 && z == -2) || (x == 1 && z == 1))
                    {
                        continue;
                    }

                    var c = new Vector3Int(x, 0, z);
                    Color tone = Hash(x, 0, z, 31) > 0.7f ? new Color(0.62f, 0.34f, 0.24f) : new Color(0.48f, 0.46f, 0.48f);
                    voxels[c] = Jitter(tone, c, 31);
                }
            }

            voxels[new Vector3Int(0, 1, 0)] = new Color(0.56f, 0.54f, 0.56f);
            return BuildMesh("Plate", voxels);
        }

        private static Mesh BuildMesh(string name, Dictionary<Vector3Int, Color> voxels)
        {
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var colors = new List<Color32>();
            var triangles = new List<int>();
            Vector3 sum = Vector3.zero;
            foreach (Vector3Int c in voxels.Keys)
            {
                sum += new Vector3(c.x, c.y, c.z);
            }

            // 질량 중심이 원점에 오도록 옮겨 굴러갈 때 제자리에서 돈다.
            Vector3 offset = voxels.Count > 0 ? sum / voxels.Count : Vector3.zero;
            foreach (KeyValuePair<Vector3Int, Color> pair in voxels)
            {
                Vector3 center = new Vector3(pair.Key.x, pair.Key.y, pair.Key.z) - offset;
                foreach (Vector3Int d in Directions)
                {
                    if (!voxels.ContainsKey(pair.Key + d))
                    {
                        AddFace(vertices, normals, colors, triangles, center, d, pair.Value);
                    }
                }
            }

            var mesh = new Mesh { name = $"SpaceVoxel_{name}" };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 24f);
            return mesh;
        }

        private static void AddFace(List<Vector3> vertices, List<Vector3> normals, List<Color32> colors, List<int> triangles, Vector3 center, Vector3Int dir, Color color)
        {
            Vector3 normal = new(dir.x, dir.y, dir.z);
            Vector3 up = Mathf.Abs(dir.y) > 0 ? Vector3.forward : Vector3.up;
            Vector3 right = Vector3.Cross(up, normal);
            Vector3 faceCenter = center + (normal * 0.5f);
            int start = vertices.Count;
            vertices.Add(faceCenter - (right * 0.5f) - (up * 0.5f));
            vertices.Add(faceCenter - (right * 0.5f) + (up * 0.5f));
            vertices.Add(faceCenter + (right * 0.5f) + (up * 0.5f));
            vertices.Add(faceCenter + (right * 0.5f) - (up * 0.5f));
            for (int i = 0; i < 4; i++)
            {
                normals.Add(normal);
                colors.Add(color);
            }

            // 바깥에서 봤을 때 시계 방향이 앞면이다.
            Vector3 winding = Vector3.Cross(vertices[start + 1] - vertices[start], vertices[start + 2] - vertices[start]);
            if (Vector3.Dot(winding, normal) > 0f)
            {
                triangles.AddRange(new[] { start, start + 1, start + 2, start, start + 2, start + 3 });
            }
            else
            {
                triangles.AddRange(new[] { start, start + 2, start + 1, start, start + 3, start + 2 });
            }
        }
    }
}
