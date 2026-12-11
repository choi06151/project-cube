using System.Collections.Generic;
using CUBE.Combat;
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
            public GameObject Root;
            public SteamVent Vent;
            public CoverLog Log;
            public Transform Column;
            public Renderer ColumnRenderer;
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

        /// <summary>지금 시야를 가리는 분출·연막 중 하나가 플레이어 가까이 있다(카메라 연출이 아니라 상태 확인용).</summary>
        public bool VisionObscured { get; private set; }

        public int ActiveSiteCount => _sites.Count;

        public void EnterFace(Transform parent)
        {
            ClearFace();
            _parent = parent;
            _litShader ??= Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            _unlitShader ??= Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color") ?? _litShader;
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
            if (Vector3.Dot(explorer.SurfaceNormal, Vector3.up) > 0.9f)
            {
                StreamSites(explorer, playerPos);
            }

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

            TickSparks(deltaTime);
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

                Vector3 away = playerPos - site.Ground;
                away.y = 0f;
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

        /// <summary>발자국(설원 깊은 눈)과 물보라(호수 여울). 플레이어가 움직일 때만 남긴다.</summary>
        public void TickPlayerFeedback(Vector3 playerPos, GroundEffect ground, float deltaTime)
        {
            if (!_hasLastFoot)
            {
                _lastFootPos = playerPos;
                _hasLastFoot = true;
                return;
            }

            Vector3 moved = playerPos - _lastFootPos;
            moved.y = 0f;
            float dist = moved.magnitude;
            if (dist > 3f)
            {
                _lastFootPos = playerPos;
                return;
            }

            _lastFootPos = playerPos;
            if (dist < 0.001f)
            {
                return;
            }

            if (ground.Footprints)
            {
                _stepDistance += dist;
                if (_stepDistance >= FootprintSpacing)
                {
                    _stepDistance = 0f;
                    SpawnFootprint(playerPos, moved);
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
                    SpawnBurst(playerPos + (Vector3.up * 0.15f), new Color(0.6f, 0.95f, 1f, 0.9f), 3);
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

                Vector3 d = site.Ground - at;
                d.y = 0f;
                if (site.Veins != null && d.magnitude <= radius)
                {
                    site.VeinTimer = 0f;
                }
            }
        }

        private void StreamSites(SlotExplorer explorer, Vector3 playerPos)
        {
            int cx = Mathf.FloorToInt(playerPos.x / GimmickLattice.Spacing);
            int cz = Mathf.FloorToInt(playerPos.z / GimmickLattice.Spacing);
            for (int dx = -LoadCells; dx <= LoadCells; dx++)
            {
                for (int dz = -LoadCells; dz <= LoadCells; dz++)
                {
                    long key = (((long)(cx + dx)) << 32) ^ (uint)(cz + dz);
                    if (!_checked.Add(key))
                    {
                        continue;
                    }

                    TryCreate(explorer, key, cx + dx, cz + dz, playerPos.y);
                }
            }

            _removeBuffer.Clear();
            foreach (KeyValuePair<long, Site> pair in _sites)
            {
                Vector3 d = pair.Value.Ground - playerPos;
                d.y = 0f;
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

        private void TryCreate(SlotExplorer explorer, long key, int cellX, int cellZ, float referenceY)
        {
            GimmickSite site = GimmickLattice.SiteInCell(explorer.Seed, cellX, cellZ);
            var probe = new Vector3(site.X, referenceY, site.Z);
            if (!explorer.TryColumnNear(probe, out int u, out int v) || !explorer.TrySurfaceGroundPoint(u, v, out Vector3 ground))
            {
                return;
            }

            SurfaceZone zone = explorer.ZoneNear(probe);
            ground.x = site.X;
            ground.z = site.Z;
            var root = new GameObject($"Gimmick_{cellX}_{cellZ}");
            root.transform.SetParent(_parent, false);
            root.transform.position = ground;
            var created = new Site { Ground = ground, Root = root };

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
            GameObject column = AddPart(site.Root.transform, "Steam", new Vector3(0f, 0.2f, 0f), new Vector3(0.1f, 0.1f, 0.1f), new Color(0.95f, 0.95f, 0.98f, 0.8f), false, true);
            site.Column = column.transform;
            site.ColumnRenderer = column.GetComponent<Renderer>();
            column.SetActive(false);
        }

        private void BuildLog(Site site, float angle)
        {
            GameObject log = AddPart(site.Root.transform, "Log", new Vector3(0f, 0.4f, 0f), new Vector3(3.0f, 0.8f, 0.7f), new Color(0.40f, 0.27f, 0.16f), true);
            log.transform.rotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f);
            AddPart(log.transform, "Ring", new Vector3(0.5f, 0f, 0f), new Vector3(0.02f, 0.8f, 0.8f), new Color(0.76f, 0.6f, 0.38f), true);
        }

        private void BuildPillar(Site site, float angle, bool mirror)
        {
            Color body = mirror ? new Color(0.85f, 0.92f, 1f) : new Color(0.62f, 0.45f, 0.86f);
            AddPart(site.Root.transform, "Pillar", new Vector3(0f, 1.3f, 0f), new Vector3(0.9f, 2.6f, 0.9f), body, true);
            AddPart(site.Root.transform, "Tip", new Vector3(0f, 2.9f, 0f), new Vector3(0.55f, 0.7f, 0.55f), body * 1.15f, true);
            site.Veins = new Transform[VeinCells];
            Vector3 dir = new(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            for (int i = 0; i < VeinCells; i++)
            {
                GameObject cell = AddPart(site.Root.transform, $"Vein{i}", (dir * (1.2f + (i * 0.7f))) + (Vector3.up * 0.04f),
                    new Vector3(0.55f, 0.05f, 0.35f), new Color(0.25f, 0.2f, 0.4f), false);
                cell.transform.rotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f);
                site.Veins[i] = cell.transform;
            }
        }

        private void BuildPuff(Site site)
        {
            AddPart(site.Root.transform, "Stalk", new Vector3(0f, 0.3f, 0f), new Vector3(0.28f, 0.6f, 0.28f), new Color(0.9f, 0.86f, 0.78f), true);
            AddPart(site.Root.transform, "Ball", new Vector3(0f, 0.8f, 0f), new Vector3(0.9f, 0.8f, 0.9f), new Color(0.82f, 0.74f, 0.55f), true);
            GameObject cloud = AddPart(site.Root.transform, "Spores", new Vector3(0f, 0.8f, 0f), Vector3.one, new Color(0.55f, 0.65f, 0.3f, 0.6f), false, true);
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
                site.Column.localScale = new Vector3(width, height, width);
                site.Column.localPosition = new Vector3(0f, 0.2f + (height * 0.5f), 0f);
                Vector3 d = playerPos - site.Ground;
                d.y = 0f;
                if (d.magnitude < SteamVent.PushRadius * 2f && site.Vent.BlocksVision(_time))
                {
                    VisionObscured = true;
                }
            }
            else if (phase == SteamPhase.Telegraph && Random.value < 0.25f)
            {
                SpawnBurst(site.Ground + (Vector3.up * 0.3f), new Color(0.95f, 0.95f, 1f, 0.7f), 1);
            }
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
                    Vector3 d = actors[i] - site.Ground;
                    d.y = 0f;
                    touched = d.sqrMagnitude <= PuffTouchRadius * PuffTouchRadius;
                }

                if (touched)
                {
                    site.SporeTimer = 0f;
                    site.Cloud.gameObject.SetActive(true);
                    Transform ball = site.Root.transform.Find("Ball");
                    if (ball != null)
                    {
                        ball.localScale = new Vector3(0.5f, 0.4f, 0.5f);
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
                    ball.localScale = new Vector3(0.9f, 0.8f, 0.9f);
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

        private void SpawnFootprint(Vector3 pos, Vector3 moved)
        {
            Spark s = TakeSpark();
            s.Flat = true;
            s.Life = s.MaxLife = FootprintSeconds;
            s.Velocity = Vector3.zero;
            s.Body.position = pos + (Vector3.up * 0.04f);
            s.Body.rotation = Quaternion.LookRotation(moved.normalized, Vector3.up);
            s.Body.localScale = new Vector3(0.28f, 0.02f, 0.4f);
            SetColor(s.BodyRenderer, new Color(0.55f, 0.62f, 0.75f, 0.7f));
            s.Body.gameObject.SetActive(true);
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

                Color c = s.BodyRenderer.sharedMaterial.GetColor("_BaseColor");
                c.a = Mathf.Clamp01(s.Life / s.MaxLife) * (s.Flat ? 0.7f : 0.9f);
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
                cube.GetComponent<Renderer>().sharedMaterial = MakeLit(color);
            }

            return cube;
        }

        private Material MakeLit(Color color)
        {
            var mat = new Material(_litShader);
            mat.SetColor("_BaseColor", color);
            mat.color = color;
            return mat;
        }

        private Material MakeMaterial(Color color, bool allowAlpha)
        {
            _unlitShader ??= Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
            var mat = new Material(_unlitShader);
            mat.SetColor("_BaseColor", color);
            mat.color = color;
            if (allowAlpha && mat.HasProperty("_Surface"))
            {
                mat.SetFloat("_Surface", 1f);
                mat.SetFloat("_Blend", 0f);
                mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetFloat("_ZWrite", 0f);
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
            mat.SetColor("_BaseColor", color);
            mat.color = color;
        }
    }
}
