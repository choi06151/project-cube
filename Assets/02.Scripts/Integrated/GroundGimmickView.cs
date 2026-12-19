using System.Collections.Generic;
using CUBE.Combat;
using CUBE.Shared;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 3단계 발밑 기믹의 탐험 뷰 쪽: 화산 증기 분기공, 숲 통나무 엄폐물, 수정 기둥(광맥 점등)·거울 수정, 버섯 숲 말불 연막,
    /// 설원 발자국, 호수 물보라. 자리는 <see cref="GimmickLattice"/> 로 씨앗과 칸 번호만 보고 정하고, 구역(<see cref="SurfaceZone"/>)이 맞는 자리에만 놓는다.
    /// 규칙 계산(<see cref="SteamVent"/>, <see cref="ProjectileCover"/>, <see cref="VeinChain"/>, <see cref="SporeCloud"/>)은 순수 클래스가 하고 여기는 그리고 이어 준다.
    /// PROVISIONAL(확정 아님): 모든 수치와 모양은 시험값이다.
    /// </summary>
    internal sealed class GroundGimmickView
    {
        private const int LoadCells = 4;
        private const float UnloadDistance = 70f;
        private const int VeinCells = 12;
        private const float VeinGlowSeconds = 6f;
        private const float SporeSeconds = 5f;
        private const float PuffTouchRadius = 1.2f;
        private const float PillarStrikeRadius = 3.2f;
        private const float MirrorRadius = 1.1f;
        private const float FootprintSeconds = 4f;
        private const float FootprintSpacing = 0.55f;
        private const float SplashInterval = 0.18f;
        // 잔상(2026-12-15 디렉터 요청). PROVISIONAL(확정 아님): 크기·색·시간은 시험값이다.
        private const float SandPrintSeconds = 7f;
        private const float RippleSpacing = 0.5f;
        private const float RippleSeconds = 1.1f;
        private const float RippleSpeed = 0.75f;
        private const float RippleAlpha = 0.38f;
        private static readonly Color SnowPrintColor = new(0.55f, 0.62f, 0.75f, 0.7f);
        private static readonly Vector3 SnowPrintSize = new(0.28f, 0.02f, 0.4f);
        // 모래는 바닥과 색이 비슷해 안 보이던 문제(사용자 제보 2026-12-15)로 더 어둡고 크게, 뒤꿈치에 밝은 모래 둔덕을 더한다.
        private static readonly Color SandPrintColor = new(0.36f, 0.24f, 0.13f, 0.40f);
        private static readonly Vector3 SandHeelSize = new(0.15f, 0.015f, 0.13f);
        private static readonly Vector3 SandBallSize = new(0.21f, 0.015f, 0.18f);
        private const float SandDampAlpha = 0.75f;
        private static readonly Color SandDustColor = new(0.86f, 0.74f, 0.52f, 0.8f);
        private static readonly Color RippleColor = new(0.78f, 0.92f, 0.98f, 0.38f);
        private float _stepSide = 1f;
        private const int SteamPuffs = 60;
        private const float SteamVoxel = 0.0625f;

        private enum Kind
        {
            Vent,
            Log,
            Pillar,
            Mirror,
            Puff,
        }

        private sealed class Site
        {
            public Kind Kind;
            public Vector3 Ground;
            public Vector3 Up = Vector3.up;
            public bool OnTop = true;
            public GameObject Root;
            public SteamVent Vent;
            public CoverLog Log;
            public Transform Column;
            public Renderer ColumnRenderer;
            public Transform[] Puffs;
            public Vector3[] PuffSeeds;
            public Transform[] Veins;
            public float VeinTimer = -1f;
            public float SporeTimer = -1f;
            public Transform Cloud;
            public Renderer CloudRenderer;
        }

        private sealed class Spark
        {
            public Transform Body;
            public Renderer BodyRenderer;
            public Vector3 Velocity;
            public float Life;
            public float MaxLife;
            public bool Flat;
            // 납작한 흔적이 퍼지는 속도(월드/초)와 크기 변화(로컬 스케일/초). 물결 고리용이다.
            public Vector3 Drift;
            public Vector3 ScaleRate;
            public float PeakAlpha = 0.7f;
            public System.Action OnEnd;
        }

        private readonly Dictionary<long, Site> _sites = new();
        private readonly HashSet<long> _checked = new();
        private readonly List<long> _removeBuffer = new();
        private readonly List<Spark> _sparks = new();
        private readonly List<Spark> _sparkPool = new();
        private Transform _parent;
        private Shader _litShader;
        private Shader _unlitShader;
        private float _time;
        private Vector3 _lastFootPos;
        private bool _hasLastFoot;
        private float _stepDistance;
        private float _splashClock;
        private Vector3 _faceUp = Vector3.up;
        private static Mesh _crystalMesh;

        /// <summary>지금 시야를 가리는 분출·연막 중 하나가 플레이어 가까이 있다(카메라 연출이 아니라 상태 확인용).</summary>
        public bool VisionObscured { get; private set; }

        public int ActiveSiteCount => _sites.Count;

        public void EnterFace(Transform parent)
        {
            ClearFace();
            _parent = parent;
            _litShader ??= PipelineShaders.Lit;
            _unlitShader ??= PipelineShaders.Unlit;
        }

        public void ClearFace()
        {
            foreach (Site site in _sites.Values)
            {
                if (site.Root != null)
                {
                    Object.Destroy(site.Root);
                }
            }

            _sites.Clear();
            _checked.Clear();
            for (int i = 0; i < _sparks.Count; i++)
            {
                if (_sparks[i].Body != null)
                {
                    Object.Destroy(_sparks[i].Body.gameObject);
                }
            }

            _sparks.Clear();
            for (int i = 0; i < _sparkPool.Count; i++)
            {
                if (_sparkPool[i].Body != null)
                {
                    Object.Destroy(_sparkPool[i].Body.gameObject);
                }
            }

            _sparkPool.Clear();
            _hasLastFoot = false;
            VisionObscured = false;
        }

        /// <summary>한 프레임 진행. 플레이어 주변 격자를 채우고, 분출·점등·연막 타이머를 돌린다.</summary>
        public void Tick(SlotExplorer explorer, Vector3 playerPos, WeatherKind weather, IReadOnlyList<Vector3> otherActors, float deltaTime)
        {
            if (_parent == null || explorer == null)
            {
                return;
            }

            _time += deltaTime;
            _faceUp = explorer.SurfaceNormal;
            // 윗면뿐 아니라 모서리를 넘어간 다른 바깥 면에서도 면 좌표·면 법선 기준으로 기믹을 놓는다.
            StreamSites(explorer, playerPos);

            VisionObscured = false;
            foreach (Site site in _sites.Values)
            {
                switch (site.Kind)
                {
                    case Kind.Vent:
                        TickVent(site, playerPos);
                        break;
                    case Kind.Pillar:
                        TickPillar(site, deltaTime);
                        break;
                    case Kind.Puff:
                        TickPuff(site, playerPos, otherActors, weather, deltaTime);
                        break;
                }
            }

            TickLakeLife(explorer, playerPos, deltaTime);
            TickSparks(deltaTime);
        }

        // 수중 연출(2026-12-19, 디렉터 요청): 호수 바닥에서 올라오는 기포와 바닥을 천천히 지나가는 물고기 그림자. 플레이어가 호수 위에 있을 때만 둘레에 만든다.
        // PROVISIONAL(확정 아님): 간격·개수·크기·투명도는 시험값.
        private const float BubbleInterval = 0.45f;
        private const float FishInterval = 3.2f;
        private const int FishMax = 4;
        private const float LakeLifeRadiusBlocks = 14f;
        private float _bubbleClock;
        private float _fishClock;
        private int _fishAlive;

        private void TickLakeLife(SlotExplorer explorer, Vector3 playerPos, float deltaTime)
        {
            explorer.ToFaceCoords(playerPos, out float faceU, out float faceV);
            if (!explorer.TryLakeBedPoint(Mathf.FloorToInt(faceU), Mathf.FloorToInt(faceV), out _, out _, out _))
            {
                return;
            }

            _bubbleClock += deltaTime;
            if (_bubbleClock >= BubbleInterval)
            {
                _bubbleClock = 0f;
                if (TryRandomLakeColumn(explorer, faceU, faceV, out Vector3 bed, out Vector3 water, out int carve) && carve >= 2)
                {
                    float rise = Vector3.Distance(bed, water);
                    Spark s = TakeSpark();
                    s.Flat = true;
                    s.Life = s.MaxLife = Mathf.Clamp(rise / 0.5f, 0.8f, 2.2f);
                    s.Velocity = Vector3.zero;
                    s.Drift = _faceUp * (rise / s.MaxLife);
                    s.ScaleRate = Vector3.zero;
                    s.PeakAlpha = 0.55f;
                    s.Body.position = bed + (_faceUp * 0.05f);
                    s.Body.rotation = Quaternion.identity;
                    s.Body.localScale = Vector3.one * Random.Range(0.06f, 0.11f);
                    SetColor(s.BodyRenderer, new Color(0.85f, 0.97f, 1f, 0.55f));
                    s.Body.gameObject.SetActive(true);
                }
            }

            _fishClock += deltaTime;
            if (_fishClock >= FishInterval && _fishAlive < FishMax)
            {
                _fishClock = 0f;
                if (TryRandomLakeColumn(explorer, faceU, faceV, out Vector3 bed, out _, out int carve) && carve >= 2)
                {
                    Vector3 heading = Vector3.ProjectOnPlane(Random.onUnitSphere, _faceUp).normalized;
                    if (heading.sqrMagnitude > 0.01f)
                    {
                        Spark s = TakeSpark();
                        s.Flat = true;
                        s.Life = s.MaxLife = Random.Range(5f, 8f);
                        s.Velocity = Vector3.zero;
                        s.Drift = heading * 0.5f;
                        s.ScaleRate = Vector3.zero;
                        s.PeakAlpha = 0.32f;
                        s.Body.position = bed + (_faceUp * 0.06f);
                        s.Body.rotation = Quaternion.LookRotation(heading, _faceUp);
                        s.Body.localScale = new Vector3(0.20f, 0.02f, 0.50f);
                        SetColor(s.BodyRenderer, new Color(0.04f, 0.14f, 0.2f, 0.32f));
                        s.Body.gameObject.SetActive(true);
                        _fishAlive++;
                        s.OnEnd = () => _fishAlive = Mathf.Max(0, _fishAlive - 1);
                    }
                }
            }
        }

        private static bool TryRandomLakeColumn(SlotExplorer explorer, float faceU, float faceV, out Vector3 bed, out Vector3 water, out int carve)
        {
            int u = Mathf.FloorToInt(faceU + Random.Range(-LakeLifeRadiusBlocks, LakeLifeRadiusBlocks));
            int v = Mathf.FloorToInt(faceV + Random.Range(-LakeLifeRadiusBlocks, LakeLifeRadiusBlocks));
            return explorer.TryLakeBedPoint(u, v, out bed, out water, out carve);
        }

        /// <summary>증기 분기공 분출이 플레이어를 미는 속도(상세 공간 월드 방향·속도). 분출 중이 아니면 0.</summary>
        public Vector3 PushAt(Vector3 playerPos)
        {
            Vector3 push = Vector3.zero;
            foreach (Site site in _sites.Values)
            {
                if (site.Kind != Kind.Vent)
                {
                    continue;
                }

                Vector3 away = Vector3.ProjectOnPlane(playerPos - site.Ground, site.Up);
                float strength = site.Vent.PushStrength(_time, away.magnitude);
                if (strength > 0f)
                {
                    push += (away.sqrMagnitude > 0.0001f ? away.normalized : Vector3.forward) * strength;
                }
            }

            return push;
        }

        /// <summary>플레이어 근접 공격이 닿는 순간에 부른다: 가까운 수정 기둥이 광맥을 점등한다.</summary>
        public void OnPlayerStrike(Vector3 playerPos)
        {
            TriggerPillars(playerPos, PillarStrikeRadius);
        }

        /// <summary>낙뢰가 친 자리에 부른다.</summary>
        public void OnLightning(Vector3 strikePos, float radius)
        {
            TriggerPillars(strikePos, radius + PillarStrikeRadius);
        }

        /// <summary>
        /// 적 투사체가 이번 프레임에 지나간 구간을 엄폐물·거울과 견준다. 통나무 등에 닿으면 막고(true), 거울 수정에 닿으면 튕긴다.
        /// </summary>
        public bool FilterEnemyShot(Projectile shot)
        {
            if (shot == null || !shot.HasSweep || shot.Expired)
            {
                return false;
            }

            CombatVector from = shot.SweepFrom;
            CombatVector to = shot.Position;
            foreach (Site site in _sites.Values)
            {
                // 엄폐·반사 판정은 윗면 평면(월드 x·z) 전투 좌표를 쓰므로 윗면 사이트만 본다.
                if (!site.OnTop)
                {
                    continue;
                }

                if (site.Kind == Kind.Log && ProjectileCover.Blocks(from.X, from.Z, to.X, to.Z, site.Log))
                {
                    shot.Stop();
                    SpawnBurst(new Vector3(to.X, site.Ground.y + 0.6f, to.Z), new Color(0.5f, 0.36f, 0.2f), 4);
                    return true;
                }

                if (site.Kind == Kind.Mirror)
                {
                    var center = new CombatVector(site.Ground.x, site.Ground.z);
                    if (CombatVector.DistanceToSegment(center, from, to) <= MirrorRadius)
                    {
                        CombatVector normal = (to - center).Normalized;
                        (float rx, float rz) = VeinChain.Reflect(shot.Direction.X, shot.Direction.Z, normal.X, normal.Z);
                        shot.Reflect(new CombatVector(rx, rz));
                        SpawnBurst(new Vector3(to.X, site.Ground.y + 1.4f, to.Z), new Color(0.8f, 0.9f, 1f), 5);
                        return false;
                    }
                }
            }

            return false;
        }

        // 물 상호작용(2026-12-19): 착지 물방울 개수, 서 있을 때 잔물결 간격(초).
        private const int LandingSplashCount = 9;
        private const float IdleRippleInterval = 1.6f;
        private bool _wasAirborneFeedback;
        private float _idleRippleClock;
        private Vector3 _lastMoveDir;

        /// <summary>발자국(설원 깊은 눈)과 물보라(호수 여울). 플레이어가 움직일 때만 남긴다.</summary>
        public void TickPlayerFeedback(Vector3 playerPos, GroundEffect ground, float deltaTime, bool airborne = false)
        {
            // 물 위에 내려앉는 순간: 물방울이 튀고 고리가 한 번 퍼진다(디렉터 요청 2026-12-19). PROVISIONAL(확정 아님): 개수·크기는 시험값.
            bool landed = _wasAirborneFeedback && !airborne;
            _wasAirborneFeedback = airborne;
            if (landed && ground.Wet && _lastMoveDir.sqrMagnitude > 0.0001f)
            {
                SpawnBurst(playerPos + (_faceUp * 0.12f), new Color(0.75f, 0.97f, 1f, 0.95f), LandingSplashCount);
                SpawnRipple(playerPos, _lastMoveDir, true);
            }

            // 점프 중에는 발이 땅에 닿지 않으니 발자국·물결·물보라를 남기지 않는다(공중에 떠 보이던 문제).
            if (airborne)
            {
                _lastFootPos = playerPos;
                _hasLastFoot = true;
                return;
            }

            if (!_hasLastFoot)
            {
                _lastFootPos = playerPos;
                _hasLastFoot = true;
                return;
            }

            Vector3 moved = Vector3.ProjectOnPlane(playerPos - _lastFootPos, _faceUp);
            float dist = moved.magnitude;
            if (dist > 3f)
            {
                _lastFootPos = playerPos;
                return;
            }

            _lastFootPos = playerPos;
            if (dist < 0.001f)
            {
                // 물 위에 서 있어도 몸이 일렁이는 만큼 잔물결이 천천히 퍼진다.
                if (ground.Wet && ground.Trail == TrailKind.Water && _lastMoveDir.sqrMagnitude > 0.0001f)
                {
                    _idleRippleClock += deltaTime;
                    if (_idleRippleClock >= IdleRippleInterval)
                    {
                        _idleRippleClock = 0f;
                        SpawnRipple(playerPos, _lastMoveDir, ground.Floating);
                    }
                }

                return;
            }

            _idleRippleClock = 0f;
            _lastMoveDir = moved / dist;
            TrailKind trail = ground.Trail;
            if (trail != TrailKind.None)
            {
                _stepDistance += dist;
                float spacing = trail == TrailKind.Water ? RippleSpacing : FootprintSpacing;
                if (_stepDistance >= spacing)
                {
                    _stepDistance = 0f;
                    _stepSide = -_stepSide;
                    switch (trail)
                    {
                        case TrailKind.Snow:
                            SpawnFootprint(playerPos, moved, SnowPrintColor, SnowPrintSize, FootprintSeconds);
                            break;
                        case TrailKind.Sand:
                            SpawnSandPrint(playerPos, moved, ground.Wet);
                            break;
                        case TrailKind.Water:
                            SpawnRipple(playerPos, moved, ground.Floating);
                            break;
                    }
                }
            }
            else
            {
                _stepDistance = 0f;
            }

            if (ground.Wet)
            {
                _splashClock += deltaTime;
                if (_splashClock >= SplashInterval)
                {
                    _splashClock = 0f;
                    SpawnBurst(playerPos + (_faceUp * 0.15f), new Color(0.6f, 0.95f, 1f, 0.9f), 3);
                }
            }
        }

        private void TriggerPillars(Vector3 at, float radius)
        {
            foreach (Site site in _sites.Values)
            {
                if (site.Kind != Kind.Pillar && site.Kind != Kind.Mirror)
                {
                    continue;
                }

                Vector3 d = Vector3.ProjectOnPlane(site.Ground - at, site.Up);
                if (site.Veins != null && d.magnitude <= radius)
                {
                    site.VeinTimer = 0f;
                }
            }
        }

        private void StreamSites(SlotExplorer explorer, Vector3 playerPos)
        {
            explorer.ToFaceCoords(playerPos, out float faceU, out float faceV);
            int cx = Mathf.FloorToInt(faceU * DetailWorld.BlockSize / GimmickLattice.Spacing);
            int cz = Mathf.FloorToInt(faceV * DetailWorld.BlockSize / GimmickLattice.Spacing);
            for (int dx = -LoadCells; dx <= LoadCells; dx++)
            {
                for (int dz = -LoadCells; dz <= LoadCells; dz++)
                {
                    long key = (((long)(cx + dx)) << 32) ^ (uint)(cz + dz);
                    if (!_checked.Add(key))
                    {
                        continue;
                    }

                    TryCreate(explorer, key, cx + dx, cz + dz);
                }
            }

            _removeBuffer.Clear();
            foreach (KeyValuePair<long, Site> pair in _sites)
            {
                Vector3 d = Vector3.ProjectOnPlane(pair.Value.Ground - playerPos, pair.Value.Up);
                if (d.magnitude > UnloadDistance)
                {
                    _removeBuffer.Add(pair.Key);
                }
            }

            for (int i = 0; i < _removeBuffer.Count; i++)
            {
                Site site = _sites[_removeBuffer[i]];
                if (site.Root != null)
                {
                    Object.Destroy(site.Root);
                }

                _sites.Remove(_removeBuffer[i]);
                _checked.Remove(_removeBuffer[i]);
            }
        }

        // 격자 자리(cellX, cellZ)는 면 좌표(월드 길이 단위)라 어느 면에서든 같은 시드·같은 자리다. 오브젝트는 그 열의 면 법선을 위로 세운다.
        private void TryCreate(SlotExplorer explorer, long key, int cellX, int cellZ)
        {
            GimmickSite site = GimmickLattice.SiteInCell(explorer.Seed, cellX, cellZ);
            int u = Mathf.FloorToInt(site.X / DetailWorld.BlockSize);
            int v = Mathf.FloorToInt(site.Z / DetailWorld.BlockSize);
            if ((uint)u >= explorer.FaceWidth || (uint)v >= explorer.FaceWidth || !explorer.TrySurfaceGroundPoint(u, v, out Vector3 ground))
            {
                return;
            }

            SurfaceZone zone = explorer.ZoneAtColumn(u, v);
            Vector3 normal = explorer.GroundNormalAt(u, v);
            var root = new GameObject($"Gimmick_{cellX}_{cellZ}");
            root.transform.SetParent(_parent, false);
            root.transform.position = ground;
            root.transform.rotation = Quaternion.FromToRotation(Vector3.up, normal);
            var created = new Site { Ground = ground, Root = root, Up = normal, OnTop = Vector3.Dot(normal, Vector3.up) > 0.9f };

            switch (zone)
            {
                case SurfaceZone.Basalt when site.Roll < 0.45f:
                    created.Kind = Kind.Vent;
                    created.Vent = new SteamVent(6f + (site.Roll * 8f), site.Roll * 20f);
                    BuildVent(created);
                    break;
                case SurfaceZone.Grove when site.Roll < 0.6f:
                case SurfaceZone.Clearing when site.Roll < 0.35f:
                    created.Kind = Kind.Log;
                    created.Log = new CoverLog(ground.x, ground.z, 1.5f, 0.35f, site.AngleRadians);
                    BuildLog(created, site.AngleRadians);
                    break;
                case SurfaceZone.HostRock when site.Roll < 0.5f:
                case SurfaceZone.CrystalVein when site.Roll < 0.7f:
                    created.Kind = site.Roll < 0.18f ? Kind.Mirror : Kind.Pillar;
                    BuildPillar(created, site.AngleRadians, created.Kind == Kind.Mirror);
                    break;
                case SurfaceZone.MyceliumFloor when site.Roll < 0.5f:
                    created.Kind = Kind.Puff;
                    BuildPuff(created);
                    break;
                default:
                    Object.Destroy(root);
                    return;
            }

            _sites[key] = created;
        }

        private void BuildVent(Site site)
        {
            AddPart(site.Root.transform, "Mouth", new Vector3(0f, 0.12f, 0f), new Vector3(1.0f, 0.24f, 1.0f), new Color(0.12f, 0.11f, 0.13f), true);
            AddPart(site.Root.transform, "Glow", new Vector3(0f, 0.26f, 0f), new Vector3(0.5f, 0.05f, 0.5f), new Color(1f, 0.5f, 0.15f), false);
            // 증기: 매끈한 상자 하나 대신 각진 복셀 뭉치 여러 개가 피어올라 흩어진다(밝은 회백색 + 짙은 회색 두 톤, 블룸에 하얗게 날지 않게 조금 어둡게).
            var column = new GameObject("Steam");
            column.transform.SetParent(site.Root.transform, false);
            Material bright = MakeMaterial(new Color(0.80f, 0.79f, 0.82f, 0.78f), true);
            Material dim = MakeMaterial(new Color(0.64f, 0.63f, 0.67f, 0.70f), true);
            site.Puffs = new Transform[SteamPuffs];
            site.PuffSeeds = new Vector3[SteamPuffs];
            var random = new System.Random(site.Root.name.GetHashCode());
            for (int i = 0; i < SteamPuffs; i++)
            {
                GameObject puff = AddPart(column.transform, $"Puff{i}", Vector3.zero, Vector3.one, Color.white, false, true);
                puff.GetComponent<Renderer>().sharedMaterial = i % 3 == 0 ? dim : bright;
                site.Puffs[i] = puff.transform;
                // x, z: 옆 흔들림 방향(-1~1), y: 오르는 위상(0~1).
                site.PuffSeeds[i] = new Vector3(((float)random.NextDouble() * 2f) - 1f, (i + (float)random.NextDouble()) / SteamPuffs, ((float)random.NextDouble() * 2f) - 1f);
            }

            site.Column = column.transform;
            site.ColumnRenderer = site.Puffs[0].GetComponent<Renderer>();
            column.SetActive(false);
        }

        private void BuildLog(Site site, float angle)
        {
            GameObject log = AddPart(site.Root.transform, "Log", new Vector3(0f, 0.4f, 0f), new Vector3(3.0f, 0.8f, 0.7f), new Color(0.40f, 0.27f, 0.16f), true);
            log.transform.localRotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f);
            AddPart(log.transform, "Ring", new Vector3(0.5f, 0f, 0f), new Vector3(0.02f, 0.8f, 0.8f), new Color(0.76f, 0.6f, 0.38f), true);
        }

        // 수정 기둥: 육각 프리즘 + 뾰족한 끝(다면체) 여러 개를 서로 다른 높이·기울기로 묶은 다발. 거울 수정은 얇고 평평한 거울면 판이다.
        private void BuildPillar(Site site, float angle, bool mirror)
        {
            Transform root = site.Root.transform;
            if (mirror)
            {
                // 평평한 거울면: 납작하게 펴 세운 큰 프리즘 + 밑동의 작은 결정. 매끈하고 하얗게 반짝인다.
                AddCrystal(root, "Mirror", Vector3.zero, new Vector3(1.0f, 2.6f, 0.34f), Quaternion.Euler(0f, 35f, 0f), new Color(0.88f, 0.95f, 1f), true);
                AddCrystal(root, "MirrorSide", new Vector3(0.7f, 0f, 0.3f), new Vector3(0.38f, 0.9f, 0.38f), Quaternion.Euler(8f, 0f, -14f), new Color(0.70f, 0.86f, 0.98f), true);
            }
            else
            {
                // 서로 다른 각도로 묶인 라일락·자수정·민트 프리즘 다발.
                AddCrystal(root, "Spire0", Vector3.zero, new Vector3(0.62f, 2.7f, 0.62f), Quaternion.Euler(6f, 0f, -5f), new Color(0.62f, 0.44f, 0.90f), false);
                AddCrystal(root, "Spire1", new Vector3(0.42f, 0f, 0.12f), new Vector3(0.46f, 1.7f, 0.46f), Quaternion.Euler(-10f, 40f, 24f), new Color(0.78f, 0.66f, 0.96f), false);
                AddCrystal(root, "Spire2", new Vector3(-0.38f, 0f, 0.2f), new Vector3(0.42f, 1.3f, 0.42f), Quaternion.Euler(14f, 80f, -26f), new Color(0.52f, 0.86f, 0.76f), false);
                AddCrystal(root, "Spire3", new Vector3(0.05f, 0f, -0.42f), new Vector3(0.36f, 0.9f, 0.36f), Quaternion.Euler(-24f, 10f, 6f), new Color(0.70f, 0.50f, 0.94f), false);
                AddCrystal(root, "Spire4", new Vector3(-0.2f, 0f, -0.3f), new Vector3(0.28f, 0.6f, 0.28f), Quaternion.Euler(20f, 60f, 32f), new Color(0.58f, 0.82f, 0.9f), false);
            }

            // 기둥 옆으로 뻗던 맥 줄무늬 타일은 없앴다(디렉터 요청 2026-12-15). Veins 가 null 이면 점등 처리도 건너뛴다.
        }

        // 육각 프리즘 + 뾰족한 끝 한 개. size 는 (지름, 전체 높이, 지름)이다. 밑이 땅(local y = 0)에 닿는다.
        private void AddCrystal(Transform parent, string name, Vector3 localPos, Vector3 size, Quaternion tilt, Color color, bool glossy)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = tilt;
            go.transform.localScale = size;
            go.AddComponent<MeshFilter>().sharedMesh = CrystalMesh();
            // 결정 메시는 면 uv 가 없어 모서리선 없이 잔무늬·해 그림자·광택을 받는다. 거울 결정은 더 반짝인다.
            go.AddComponent<MeshRenderer>().sharedMaterial = PropSurfaceMaterial.Create(color, 0f, glossy ? 0.95f : PropSurfaceMaterial.CrystalGloss);
        }

        // 단위 크기 결정 메시(지름 1, 높이 1): 아래 70% 는 육각 기둥, 위 30% 는 여섯 면 뾰족 끝. 면마다 따로 음영이 지도록 꼭짓점을 나눈다.
        private static Mesh CrystalMesh()
        {
            if (_crystalMesh != null)
            {
                return _crystalMesh;
            }

            const float Shoulder = 0.7f;
            const float Radius = 0.5f;
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            for (int i = 0; i < 6; i++)
            {
                float a0 = i * Mathf.PI / 3f;
                float a1 = (i + 1) * Mathf.PI / 3f;
                var b0 = new Vector3(Mathf.Cos(a0) * Radius, 0f, Mathf.Sin(a0) * Radius);
                var b1 = new Vector3(Mathf.Cos(a1) * Radius, 0f, Mathf.Sin(a1) * Radius);
                var t0 = new Vector3(b0.x, Shoulder, b0.z);
                var t1 = new Vector3(b1.x, Shoulder, b1.z);
                int start = vertices.Count;
                vertices.AddRange(new[] { b0, b1, t1, t0 });
                triangles.AddRange(new[] { start, start + 3, start + 2, start, start + 2, start + 1 });
                int tip = vertices.Count;
                vertices.AddRange(new[] { t0, t1, new Vector3(0f, 1f, 0f) });
                triangles.AddRange(new[] { tip, tip + 2, tip + 1 });
            }

            var mesh = new Mesh { name = "CrystalPrism" };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            _crystalMesh = mesh;
            return mesh;
        }

        // 말불버섯: 단을 쌓은 둥근 흰 덩어리(복셀 느낌) + 짧은 자루 + 윗면 점. "Ball" 부모를 줄이면 포자를 터뜨린 모양이 된다.
        private void BuildPuff(Site site)
        {
            Transform root = site.Root.transform;
            AddPart(root, "Stalk", new Vector3(0f, 0.18f, 0f), new Vector3(0.24f, 0.36f, 0.24f), new Color(0.93f, 0.90f, 0.82f), true);
            var ball = new GameObject("Ball");
            ball.transform.SetParent(root, false);
            ball.transform.localPosition = new Vector3(0f, 0.36f, 0f);
            Color cream = new(0.97f, 0.96f, 0.92f);
            Color shade = new(0.88f, 0.86f, 0.80f);
            float[] widths = { 0.50f, 0.78f, 0.90f, 0.82f, 0.56f, 0.30f };
            for (int i = 0; i < widths.Length; i++)
            {
                AddPart(ball.transform, $"Layer{i}", new Vector3(0f, 0.11f + (i * 0.17f), 0f), new Vector3(widths[i], 0.18f, widths[i]), i < 2 ? shade : cream, true);
            }

            AddPart(ball.transform, "Dot0", new Vector3(0.16f, 0.62f, 0.14f), new Vector3(0.1f, 0.06f, 0.1f), shade, true);
            AddPart(ball.transform, "Dot1", new Vector3(-0.2f, 0.5f, -0.1f), new Vector3(0.09f, 0.06f, 0.09f), shade, true);
            GameObject cloud = AddPart(root, "Spores", new Vector3(0f, 0.8f, 0f), Vector3.one, new Color(0.55f, 0.65f, 0.3f, 0.6f), false, true);
            site.Cloud = cloud.transform;
            site.CloudRenderer = cloud.GetComponent<Renderer>();
            cloud.GetComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
            cloud.SetActive(false);
        }

        private void TickVent(Site site, Vector3 playerPos)
        {
            SteamPhase phase = site.Vent.PhaseAt(_time);
            float progress = site.Vent.PhaseProgress(_time);
            Transform glow = site.Root.transform.Find("Glow");
            if (glow != null)
            {
                float flicker = phase == SteamPhase.Telegraph ? 1.6f + (Mathf.Sin(_time * 30f) * 0.4f) : 1f;
                glow.localScale = new Vector3(0.5f * flicker, 0.05f, 0.5f * flicker);
            }

            bool erupt = phase == SteamPhase.Eruption;
            site.Column.gameObject.SetActive(erupt);
            if (erupt)
            {
                float rise = Mathf.Clamp01(progress * 4f);
                float height = 6f * rise;
                float width = SteamVent.PushRadius * (0.7f + (0.5f * rise));
                TickSteamPuffs(site, height, width);
                Vector3 d = Vector3.ProjectOnPlane(playerPos - site.Ground, site.Up);
                if (d.magnitude < SteamVent.PushRadius * 2f && site.Vent.BlocksVision(_time))
                {
                    VisionObscured = true;
                }
            }
            else if (phase == SteamPhase.Telegraph && Random.value < 0.25f)
            {
                SpawnBurst(site.Ground + (site.Up * 0.3f), new Color(0.95f, 0.95f, 1f, 0.7f), 1);
            }
        }

        // 증기 뭉치: 각자 위상대로 분기공에서 기둥 높이까지 오르며 중간에 가장 크고 위로 갈수록 작아진다.
        // 위치·크기를 도트 칸(SteamVoxel)에 맞춰 끊어 매끈하게 흐르지 않고 복셀처럼 읽힌다. 아직 다 솟지 않은 높이 위의 뭉치는 숨긴다.
        private void TickSteamPuffs(Site site, float height, float width)
        {
            for (int i = 0; i < site.Puffs.Length; i++)
            {
                Vector3 seed = site.PuffSeeds[i];
                float phase = Mathf.Repeat(seed.y + (_time * 0.55f), 1f);
                float y = 0.25f + (phase * 6f);
                Transform puff = site.Puffs[i];
                bool visible = y < 0.25f + height + 0.3f;
                puff.gameObject.SetActive(visible);
                if (!visible)
                {
                    continue;
                }

                float swell = Mathf.Sin(phase * Mathf.PI);
                float size = Snap(width * (0.06f + (0.07f * swell)) * (1f - (0.4f * phase)));
                float sway = width * (0.18f + (0.22f * phase));
                float wobble = Mathf.Sin((_time * 1.3f) + (i * 2.1f)) * 0.12f;
                var offset = new Vector3(SnapPosition((seed.x + wobble) * sway), SnapPosition(y), SnapPosition((seed.z - wobble) * sway));
                puff.localPosition = offset;
                puff.localScale = new Vector3(size, Snap(size * 0.8f), size);
            }
        }

        private static float Snap(float value)
        {
            return Mathf.Max(SteamVoxel, SnapPosition(value));
        }

        private static float SnapPosition(float value)
        {
            return Mathf.Round(value / SteamVoxel) * SteamVoxel;
        }

        private void TickPillar(Site site, float deltaTime)
        {
            if (site.Veins == null || site.VeinTimer < 0f)
            {
                return;
            }

            site.VeinTimer += deltaTime;
            int lit = VeinChain.LitCount(site.Veins.Length, site.VeinTimer);
            bool fade = site.VeinTimer > VeinGlowSeconds;
            for (int i = 0; i < site.Veins.Length; i++)
            {
                if (site.Veins[i] == null)
                {
                    continue;
                }

                bool on = !fade && i < lit;
                SetColor(site.Veins[i].GetComponent<Renderer>(), on ? new Color(0.7f, 1f, 1f) : new Color(0.25f, 0.2f, 0.4f));
                Vector3 s = site.Veins[i].localScale;
                site.Veins[i].localScale = new Vector3(s.x, on ? 0.12f : 0.05f, s.z);
            }

            if (site.VeinTimer > VeinGlowSeconds + 0.5f)
            {
                site.VeinTimer = -1f;
            }
        }

        private void TickPuff(Site site, Vector3 playerPos, IReadOnlyList<Vector3> actors, WeatherKind weather, float deltaTime)
        {
            if (site.SporeTimer < 0f)
            {
                if (SporeCloud.Radius(weather) <= 0f)
                {
                    return;
                }

                bool touched = (playerPos - site.Ground).sqrMagnitude <= PuffTouchRadius * PuffTouchRadius;
                for (int i = 0; !touched && actors != null && i < actors.Count; i++)
                {
                    Vector3 d = Vector3.ProjectOnPlane(actors[i] - site.Ground, site.Up);
                    touched = d.sqrMagnitude <= PuffTouchRadius * PuffTouchRadius;
                }

                if (touched)
                {
                    site.SporeTimer = 0f;
                    site.Cloud.gameObject.SetActive(true);
                    Transform ball = site.Root.transform.Find("Ball");
                    if (ball != null)
                    {
                        ball.localScale = new Vector3(0.55f, 0.45f, 0.55f);
                    }
                }

                return;
            }

            site.SporeTimer += deltaTime;
            float radius = SporeCloud.Radius(weather);
            if (radius <= 0f || site.SporeTimer > SporeSeconds)
            {
                // 비가 오면 포자는 바로 가라앉는다. 맑은 날엔 시간이 지나 흩어진다.
                site.SporeTimer = -1f;
                site.Cloud.gameObject.SetActive(false);
                Transform ball = site.Root.transform.Find("Ball");
                if (ball != null)
                {
                    ball.localScale = Vector3.one;
                }

                return;
            }

            float grow = Mathf.Clamp01(site.SporeTimer / 0.5f);
            float fadeOut = Mathf.Clamp01((SporeSeconds - site.SporeTimer) / 1.5f);
            float diameter = radius * 2f * grow;
            site.Cloud.localScale = new Vector3(diameter, diameter * 0.55f, diameter);
            SetColor(site.CloudRenderer, new Color(0.55f, 0.65f, 0.3f, 0.55f * fadeOut));
            if (SporeCloud.Density((playerPos - site.Ground).magnitude, weather) > 0.1f)
            {
                VisionObscured = true;
            }
        }

        // 발자국: 걷는 방향으로 놓고 좌우 발이 번갈아 한쪽으로 살짝 벌어진다.
        private void SpawnFootprint(Vector3 pos, Vector3 moved, Color color, Vector3 size, float seconds)
        {
            Vector3 forward = moved.normalized;
            Vector3 side = Vector3.Cross(_faceUp, forward);
            Spark s = TakeSpark();
            s.Flat = true;
            s.Life = s.MaxLife = seconds;
            s.Velocity = Vector3.zero;
            s.Drift = Vector3.zero;
            s.ScaleRate = Vector3.zero;
            s.PeakAlpha = color.a;
            s.Body.position = pos + (_faceUp * 0.04f) + (side * (_stepSide * 0.09f));
            s.Body.rotation = Quaternion.LookRotation(forward, _faceUp);
            s.Body.localScale = size;
            SetColor(s.BodyRenderer, color);
            s.Body.gameObject.SetActive(true);
        }

        // 모래 발자국: 뒤꿈치와 앞꿈치 두 조각으로 발 모양을 내고, 바닥색을 살짝 누르는 옅은 톤으로 얹는다(너무 진하고 네모나다는 사용자 제보 2026-12-15).
        // 비에 젖어 굳은 모래(damp)는 더 옅고 짧게 남고 먼지도 없다.
        private void SpawnSandPrint(Vector3 pos, Vector3 moved, bool damp)
        {
            Vector3 forward = moved.normalized;
            Color color = SandPrintColor;
            if (damp)
            {
                color.a *= SandDampAlpha;
            }

            float seconds = damp ? SandPrintSeconds * 0.6f : SandPrintSeconds;
            SpawnFootprint(pos - (forward * 0.10f), moved, color, SandHeelSize, seconds);
            SpawnFootprint(pos + (forward * 0.10f), moved, color, SandBallSize, seconds);
            if (!damp)
            {
                SpawnBurst(pos + (_faceUp * 0.05f), SandDustColor, 2);
            }
        }

        // 물결: 발 둘레에서 사각 고리가 퍼지며 옅어진다(막대 네 개). 깊은 물에서는 더 크게 퍼진다.
        private void SpawnRipple(Vector3 pos, Vector3 moved, bool floating)
        {
            Vector3 forward = moved.normalized;
            Vector3 side = Vector3.Cross(_faceUp, forward);
            Quaternion rotation = Quaternion.LookRotation(forward, _faceUp);
            float reach = floating ? 1.35f : 1f;
            for (int i = 0; i < 4; i++)
            {
                bool alongForward = i < 2;
                Vector3 dir = i % 2 == 0 ? 1f * (alongForward ? forward : side) : -1f * (alongForward ? forward : side);
                Spark s = TakeSpark();
                s.Flat = true;
                s.Life = s.MaxLife = RippleSeconds * reach;
                s.Velocity = Vector3.zero;
                s.Drift = dir * RippleSpeed * reach;
                s.PeakAlpha = RippleAlpha;
                s.Body.position = pos + (_faceUp * 0.06f) + (dir * 0.22f);
                s.Body.rotation = rotation;
                // 앞뒤 막대는 옆으로(x) 길고, 좌우 막대는 앞뒤로(z) 길다.
                s.Body.localScale = alongForward ? new Vector3(0.30f, 0.02f, 0.045f) : new Vector3(0.045f, 0.02f, 0.30f);
                s.ScaleRate = (alongForward ? new Vector3(1f, 0f, 0f) : new Vector3(0f, 0f, 1f)) * RippleSpeed * 1.6f * reach;
                SetColor(s.BodyRenderer, RippleColor);
                s.Body.gameObject.SetActive(true);
            }
        }

        private void SpawnBurst(Vector3 pos, Color color, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Spark s = TakeSpark();
                s.Flat = false;
                s.Life = s.MaxLife = 0.5f;
                s.Velocity = new Vector3(Random.Range(-1.2f, 1.2f), Random.Range(1.5f, 3.2f), Random.Range(-1.2f, 1.2f));
                s.Body.position = pos;
                s.Body.rotation = Quaternion.identity;
                s.Body.localScale = Vector3.one * 0.14f;
                SetColor(s.BodyRenderer, color);
                s.Body.gameObject.SetActive(true);
            }
        }

        private Spark TakeSpark()
        {
            Spark spark;
            if (_sparkPool.Count > 0)
            {
                spark = _sparkPool[_sparkPool.Count - 1];
                _sparkPool.RemoveAt(_sparkPool.Count - 1);
            }
            else
            {
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.Destroy(cube.GetComponent<Collider>());
                cube.transform.SetParent(_parent, false);
                Renderer renderer = cube.GetComponent<Renderer>();
                renderer.sharedMaterial = MakeMaterial(Color.white, true);
                spark = new Spark { Body = cube.transform, BodyRenderer = renderer };
            }

            _sparks.Add(spark);
            return spark;
        }

        private void TickSparks(float deltaTime)
        {
            for (int i = _sparks.Count - 1; i >= 0; i--)
            {
                Spark s = _sparks[i];
                s.Life -= deltaTime;
                if (s.Life <= 0f)
                {
                    s.OnEnd?.Invoke();
                    s.OnEnd = null;
                    s.Body.gameObject.SetActive(false);
                    _sparks.RemoveAt(i);
                    _sparkPool.Add(s);
                    continue;
                }

                if (!s.Flat)
                {
                    s.Velocity += Vector3.down * 7f * deltaTime;
                    s.Body.position += s.Velocity * deltaTime;
                }
                else if (s.Drift != Vector3.zero || s.ScaleRate != Vector3.zero)
                {
                    s.Body.position += s.Drift * deltaTime;
                    s.Body.localScale += s.ScaleRate * deltaTime;
                }

                Color c = s.BodyRenderer.sharedMaterial.GetColor(ShaderIds.BaseColor);
                float fade = Mathf.Clamp01(s.Life / s.MaxLife);
                // 물결은 제곱으로 꺼져서 끝이 부드럽게 사라진다.
                c.a = (s.ScaleRate != Vector3.zero ? fade * fade : fade) * (s.Flat ? s.PeakAlpha : 0.9f);
                SetColor(s.BodyRenderer, c);
            }
        }

        private GameObject AddPart(Transform parent, string name, Vector3 localPos, Vector3 scale, Color color, bool lit, bool transparent = false)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            Object.Destroy(cube.GetComponent<Collider>());
            cube.transform.SetParent(parent, false);
            cube.transform.localPosition = localPos;
            cube.transform.localScale = scale;
            cube.GetComponent<Renderer>().sharedMaterial = MakeMaterial(color, transparent || !lit);
            if (lit && !transparent)
            {
                cube.GetComponent<Renderer>().sharedMaterial = PropSurfaceMaterial.Create(color, PropSurfaceMaterial.PrimitiveEdgeLine);
                ContactShadow.AttachUnder(parent, localPos, scale);
            }

            return cube;
        }

        private Material MakeMaterial(Color color, bool allowAlpha)
        {
            _unlitShader ??= Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
            var mat = new Material(_unlitShader);
            mat.SetColor(ShaderIds.BaseColor, color);
            mat.color = color;
            if (allowAlpha && mat.HasProperty(ShaderIds.Surface))
            {
                mat.SetFloat(ShaderIds.Surface, 1f);
                mat.SetFloat("_Blend", 0f);
                mat.SetFloat(ShaderIds.SrcBlend, (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetFloat(ShaderIds.DstBlend, (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetFloat(ShaderIds.ZWrite, 0f);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = 3000;
                mat.SetOverrideTag("RenderType", "Transparent");
            }

            return mat;
        }

        private static void SetColor(Renderer renderer, Color color)
        {
            if (renderer == null)
            {
                return;
            }

            Material mat = renderer.sharedMaterial;
            mat.SetColor(ShaderIds.BaseColor, color);
            mat.color = color;
        }
    }
}
