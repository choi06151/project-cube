using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Shared;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 탐험 화면의 낮과 밤·자연 생성·모닥불·강화 시설(PRD 2026-12-14). 규칙은 Runtime 의 <see cref="DayClock"/>, <see cref="Darkness"/>,
    /// <see cref="NaturalSpawner"/>, <see cref="Campfire"/> 에 있고 여기서는 지형에서 후보 위치를 읽고 화면에 놓는다.
    /// </summary>
    internal sealed class ExplorationNightField
    {
        // PROVISIONAL(확정 아님): 하루 길이, 자연 생성 간격·거리·상한, 모닥불 구역·점화 시간, 시설 상호작용 거리.
        private const float DayLengthSeconds = 360f;
        private const float SpawnIntervalSeconds = 2.5f;
        private const float SpawnMinDistance = 14f;
        private const float SpawnMaxDistance = 26f;
        private const int SpawnCap = 10;
        private const float CampfireRadius = 5f;
        private const float CampfireIgniteSeconds = 3f;
        private const float CampfireChancePerSlot = 0.45f;
        private const float SmithyReach = 3f;
        private const float FleeScreenRadius = 16f;
        private const float CaveDepthBlocks = 2f;
        private const float NightTintAlpha = 0.55f;
        private const float MaxSpawnRise = 12f;

        private readonly Dictionary<string, Campfire> _campfires = new();
        private readonly List<CampfireSpot> _shownFires = new();
        private readonly List<SmithySpot> _smithies = new();
        private readonly List<GameObject> _objects = new();
        private NaturalSpawner _spawner;
        private System.Random _random = new(1);
        private SlotExplorer _explorer;
        private Transform _parent;
        private Material _stoneMat;
        private Material _logMat;
        private Material _flameMat;
        private Material _wallMat;
        private Material _roofMat;
        private int _naturalCount;

        /// <summary>낮과 밤 시계(한 판).</summary>
        public DayClock Clock { get; private set; } = new(DayLengthSeconds);

        /// <summary>점화가 진행 중인 모닥불(안내용). 없으면 null.</summary>
        public Campfire IgnitingFire { get; private set; }

        /// <summary>플레이어가 구역 안에 있는 켜진 모닥불. 없으면 null.</summary>
        public Campfire RestableFire { get; private set; }

        /// <summary>손이 닿는 강화 시설. 없으면 null.</summary>
        public Vector3? ReachableSmithy { get; private set; }

        public void ResetRun(int seed)
        {
            Clock = new DayClock(DayLengthSeconds);
            _spawner = new NaturalSpawner(SpawnIntervalSeconds, SpawnMinDistance, SpawnMaxDistance, SpawnCap);
            _random = new System.Random(seed);
            _campfires.Clear();
            _naturalCount = 0;
        }

        /// <summary>면에 들어오면 이 면의 모닥불·강화 시설을 놓는다. 켜진 불은 판 동안 켜진 채로 남는다.</summary>
        public void EnterFace(SlotExplorer explorer, Transform parent)
        {
            ClearFace();
            _explorer = explorer;
            _parent = parent;
            _spawner ??= new NaturalSpawner(SpawnIntervalSeconds, SpawnMinDistance, SpawnMaxDistance, SpawnCap);
            EnsureMaterials();

            int width = explorer.SlotWidth;
            int smithySlot = (int)(Hash(explorer.Seed, explorer.StandingFace, 77) % 9u);
            for (int su = 0; su < explorer.SlotsPerSide; su++)
            {
                for (int sv = 0; sv < explorer.SlotsPerSide; sv++)
                {
                    int slotId = explorer.FaceSlotIdAtFace(su, sv);
                    uint h = Hash(explorer.Seed, slotId, 31);
                    if ((su * explorer.SlotsPerSide) + sv == smithySlot)
                    {
                        PlaceSmithy(explorer, (su * width) + (width / 3), (sv * width) + (width * 2 / 3));
                    }

                    if ((h % 1000u) / 1000f >= CampfireChancePerSlot)
                    {
                        continue;
                    }

                    int u = (su * width) + (width / 4) + (int)((h >> 10) % (uint)Mathf.Max(1, width / 2));
                    int v = (sv * width) + (width / 4) + (int)((h >> 20) % (uint)Mathf.Max(1, width / 2));
                    if (explorer.TrySurfaceGroundPoint(u, v, out Vector3 ground))
                    {
                        PlaceCampfire($"fire-{slotId}", ground);
                    }
                }
            }
        }

        public void ClearFace()
        {
            foreach (GameObject go in _objects)
            {
                if (go != null)
                {
                    Object.Destroy(go);
                }
            }

            _objects.Clear();
            _shownFires.Clear();
            _smithies.Clear();
            _explorer = null;
            IgnitingFire = null;
            RestableFire = null;
            ReachableSmithy = null;
        }

        /// <summary>시간을 흘리고, 모닥불 점화·도주와 자연 생성을 진행한다.</summary>
        public void Tick(float deltaTime, Vector3 playerPosition, CombatSession combat)
        {
            Clock.Advance(deltaTime);
            if (_explorer == null)
            {
                return;
            }

            CombatVector player = Flat(playerPosition);
            IgnitingFire = null;
            RestableFire = null;
            foreach (CampfireSpot spot in _shownFires)
            {
                bool inside = spot.Fire.Contains(player);
                if (spot.Fire.Tick(deltaTime, inside))
                {
                    combat.ShowBanner("모닥불이 화르륵 타오른다!");
                    ScatterEnemies(spot.Fire, combat);
                }

                if (inside && !spot.Fire.IsLit)
                {
                    IgnitingFire = spot.Fire;
                }

                if (inside && spot.Fire.IsLit)
                {
                    RestableFire = spot.Fire;
                }

                spot.Flame.SetActive(spot.Fire.IsLit);
                if (spot.Fire.IsLit)
                {
                    float flicker = 1f + (0.12f * Mathf.Sin((Time.time * 13f) + spot.Ground.x));
                    spot.Flame.transform.localScale = new Vector3(0.45f, 0.8f * flicker, 0.45f);
                }
            }

            ReachableSmithy = null;
            foreach (SmithySpot smithy in _smithies)
            {
                if ((Flat(smithy.Door) - player).Length <= SmithyReach)
                {
                    ReachableSmithy = smithy.Door;
                }
            }

            if (_spawner.Tick(deltaTime) && !combat.PlayerHealth.IsDead)
            {
                TrySpawnNatural(playerPosition, combat);
            }
        }

        /// <summary>계획된 적이 이 자리에 새로 나와도 되는가: 어둡고, 켜진 모닥불 구역 밖.</summary>
        public bool CanAppearAt(Vector3 ground)
        {
            return Darkness.IsDark(Clock.Daylight, CoverAt(ground)) && !IsSafe(Flat(ground));
        }

        /// <summary>켜진 모닥불 구역 안으로 들어오려는 적을 경계에 세운다.</summary>
        public CombatVector KeepOut(CombatVector to)
        {
            foreach (CampfireSpot spot in _shownFires)
            {
                to = spot.Fire.KeepOut(to);
            }

            return to;
        }

        /// <summary>F 키: 켜진 모닥불에서 쉬거나 강화 시설에서 강화한다. 처리했으면 true.</summary>
        public bool TryInteract(CombatSession combat)
        {
            if (RestableFire != null && RestableFire.TryRest(Clock, playerInside: true))
            {
                combat.ShowBanner($"푹 쉬었다. {Clock.Day}일째 아침");
                return true;
            }

            if (ReachableSmithy != null)
            {
                combat.TryEnhanceCurrent();
                return true;
            }

            return false;
        }

        /// <summary>개발용: 하루의 1/4 만큼 시간을 넘긴다.</summary>
        public void SkipQuarterDay() => Clock.Advance(DayLengthSeconds * 0.25f);

        /// <summary>밤 어둠(화면 덮개). HUD 보다 먼저 그린다.</summary>
        public void DrawNightTint()
        {
            float dark = 1f - Clock.Daylight;
            if (dark <= 0.01f)
            {
                return;
            }

            Color old = GUI.color;
            GUI.color = new Color(0.04f, 0.06f, 0.18f, dark * NightTintAlpha);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = old;
        }

        /// <summary>시계 표시와 모닥불·시설 안내.</summary>
        public void DrawHud(Camera camera, CombatSession combat)
        {
            string period = Clock.Period switch
            {
                DayPeriod.Evening => "저녁",
                DayPeriod.Night => "밤",
                DayPeriod.Dawn => "새벽",
                _ => "낮",
            };
            GUI.Label(new Rect((Screen.width * 0.5f) - 140f, 44f, 280f, 24f), $"<b>{Clock.Day}일째 · {period}</b>  (F6 시간 넘기기)");

            if (IgnitingFire != null)
            {
                InteractPrompt.Draw(camera, ToWorld(IgnitingFire.Center) + (Vector3.up * 1.2f), $"모닥불 점화 중 {IgnitingFire.IgniteProgress * 100f:0}%");
            }
            else if (RestableFire != null)
            {
                InteractPrompt.Draw(camera, ToWorld(RestableFire.Center) + (Vector3.up * 1.2f), "F - 쉬기 (다음 날 아침)");
            }
            else if (ReachableSmithy != null)
            {
                InteractPrompt.Draw(camera, ReachableSmithy.Value + (Vector3.up * 1.6f), $"F - 무기 강화 (경험치 {combat.Experience.Amount}/{WeaponEnhancements.Cost})");
            }
        }

        private void ScatterEnemies(Campfire fire, CombatSession combat)
        {
            foreach (BiomeEnemyField.SpawnEntry entry in combat.Enemies.Entries)
            {
                if (entry.Actor == null || entry.Actor.Brain.Health.IsDead || !fire.Contains(entry.Actor.Brain.Position))
                {
                    continue;
                }

                CombatVector target = fire.FleeTarget(entry.Actor.Brain.Position, FleeScreenRadius);
                combat.Enemies.StartFleeing(entry, new Vector3(target.X, entry.Ground.y, target.Z));
            }
        }

        private void TrySpawnNatural(Vector3 playerPosition, CombatSession combat)
        {
            float angle = (float)(_random.NextDouble() * Mathf.PI * 2f);
            float distance = Mathf.Lerp(SpawnMinDistance, SpawnMaxDistance, (float)_random.NextDouble());
            Vector3 probe = playerPosition + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * distance;
            if (!TryCandidateGround(probe, out Vector3 ground, out int u, out int v, out PlaceCover cover))
            {
                return;
            }

            var candidate = new SpawnCandidate(cover, (Flat(ground) - Flat(playerPosition)).Length, IsSafe(Flat(ground)));
            if (_spawner.Judge(candidate, Clock.Daylight, combat.Enemies.LiveNaturalCount) != SpawnVerdict.Allowed)
            {
                return;
            }

            int width = _explorer.SlotWidth;
            int slotId = _explorer.FaceSlotIdAtFace(Mathf.Clamp(u / width, 0, 2), Mathf.Clamp(v / width, 0, 2));
            BiomeKind biome = _explorer.Biomes != null ? _explorer.Biomes.OfFaceSlot(slotId) : BiomeKind.Grass;
            double roll = _random.NextDouble();

            // PROVISIONAL(확정 아님): 자연 생성 역할 비중(떼 60%, 돌격 20%, 사수 20%).
            EnemyRole role = roll < 0.6 ? EnemyRole.Swarm : roll < 0.8 ? EnemyRole.Charger : EnemyRole.Shooter;
            combat.Enemies.AddNatural($"natural-{_naturalCount++}", EnemyCatalog.Of(biome, role), ground);
        }

        // 후보 위치: 플레이어가 굴 안이면 굴 바닥, 아니면 지상 표면.
        private bool TryCandidateGround(Vector3 probe, out Vector3 ground, out int u, out int v, out PlaceCover cover)
        {
            ToColumn(probe, out u, out v);
            ground = default;
            cover = PlaceCover.OpenGround;
            if ((uint)u >= _explorer.FaceWidth || (uint)v >= _explorer.FaceWidth)
            {
                return false;
            }

            if (_explorer.InCave)
            {
                int? floor = _explorer.CaveFloorAt(u, v);
                if (floor == null)
                {
                    return false;
                }

                ground = _explorer.GroundPoint(u, floor.Value, v);
                cover = PlaceCover.Cave;
                return true;
            }

            if (!_explorer.TrySurfaceGroundPoint(u, v, out ground))
            {
                return false;
            }

            // 면 가장자리 너머(둥근 모서리)로 넘어간 자리는 쓰지 않는다.
            if (Mathf.Abs(ground.y - probe.y) > MaxSpawnRise)
            {
                return false;
            }

            cover = CoverAt(ground);
            return true;
        }

        // 장소 가림: 지상보다 깊으면 동굴, 울창한 숲 군계(숲·버섯 숲)의 지상은 수관 아래, 그 밖은 트인 지상.
        // PROVISIONAL(확정 아님): 나무 하나하나의 수관 대신 군계로 가른다. 어둠 판정 기준은 디렉터 결정 대기.
        private PlaceCover CoverAt(Vector3 ground)
        {
            if (_explorer == null)
            {
                return PlaceCover.OpenGround;
            }

            ToColumn(ground, out int u, out int v);
            if ((uint)u >= _explorer.FaceWidth || (uint)v >= _explorer.FaceWidth)
            {
                return PlaceCover.OpenGround;
            }

            if (_explorer.TrySurfaceGroundPoint(u, v, out Vector3 surface)
                && ground.y < surface.y - (CaveDepthBlocks * DetailWorld.BlockSize))
            {
                return PlaceCover.Cave;
            }

            int width = _explorer.SlotWidth;
            int slotId = _explorer.FaceSlotIdAtFace(Mathf.Clamp(u / width, 0, 2), Mathf.Clamp(v / width, 0, 2));
            BiomeKind biome = _explorer.Biomes != null ? _explorer.Biomes.OfFaceSlot(slotId) : BiomeKind.Grass;
            return biome == BiomeKind.Forest || biome == BiomeKind.Mushroom ? PlaceCover.DenseCanopy : PlaceCover.OpenGround;
        }

        private bool IsSafe(CombatVector point)
        {
            foreach (CampfireSpot spot in _shownFires)
            {
                if (spot.Fire.BlocksSpawnAt(point))
                {
                    return true;
                }
            }

            return false;
        }

        // 캐릭터를 기준으로 면 열을 읽는다. x·z 를 면 너비로 바로 나누는 변환(SnapToGround)은 옆면에서 열이 어긋난다.
        private void ToColumn(Vector3 position, out int u, out int v)
        {
            if (!_explorer.TryColumnNear(position, out u, out v))
            {
                u = -1;
                v = -1;
            }
        }

        private void PlaceCampfire(string id, Vector3 ground)
        {
            if (!_campfires.TryGetValue(id, out Campfire fire))
            {
                fire = new Campfire(Flat(ground), CampfireRadius, CampfireIgniteSeconds);
                _campfires[id] = fire;
            }

            var root = new GameObject($"Campfire_{id}");
            root.transform.SetParent(_parent, false);
            root.transform.position = ground;
            _objects.Add(root);
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3f;
                AddBox(root.transform, new Vector3(Mathf.Cos(a) * 0.55f, 0.1f, Mathf.Sin(a) * 0.55f), new Vector3(0.28f, 0.2f, 0.28f), _stoneMat);
            }

            AddBox(root.transform, new Vector3(0f, 0.12f, 0f), new Vector3(0.7f, 0.14f, 0.16f), _logMat).transform.localRotation = Quaternion.Euler(0f, 35f, 0f);
            AddBox(root.transform, new Vector3(0f, 0.12f, 0f), new Vector3(0.7f, 0.14f, 0.16f), _logMat).transform.localRotation = Quaternion.Euler(0f, -35f, 0f);
            GameObject flame = AddBox(root.transform, new Vector3(0f, 0.55f, 0f), new Vector3(0.45f, 0.8f, 0.45f), _flameMat);
            flame.SetActive(fire.IsLit);
            _shownFires.Add(new CampfireSpot { Fire = fire, Ground = ground, Flame = flame });
        }

        // 강화 시설(대장장이의 집, 시안): 벽 상자와 지붕, 앞의 모루. 상호작용은 문 앞에서 한다.
        private void PlaceSmithy(SlotExplorer explorer, int u, int v)
        {
            if (!explorer.TrySurfaceGroundPoint(u, v, out Vector3 ground))
            {
                return;
            }

            var root = new GameObject("Smithy");
            root.transform.SetParent(_parent, false);
            root.transform.position = ground;
            _objects.Add(root);
            AddBox(root.transform, new Vector3(0f, 1.1f, 0f), new Vector3(3.2f, 2.2f, 2.6f), _wallMat);
            AddBox(root.transform, new Vector3(0f, 2.5f, 0f), new Vector3(3.6f, 0.6f, 3.0f), _roofMat);
            AddBox(root.transform, new Vector3(0f, 0.3f, -2.0f), new Vector3(0.7f, 0.6f, 0.4f), _stoneMat);
            _smithies.Add(new SmithySpot { Door = ground + new Vector3(0f, 0f, -2.0f) });
        }

        private static GameObject AddBox(Transform parent, Vector3 localPosition, Vector3 size, Material material)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(box.GetComponent<Collider>());
            box.transform.SetParent(parent, false);
            box.transform.localPosition = localPosition;
            box.transform.localScale = size;
            box.GetComponent<Renderer>().sharedMaterial = material;
            return box;
        }

        private void EnsureMaterials()
        {
            if (_stoneMat != null)
            {
                return;
            }

            _stoneMat = Solid(new Color(0.42f, 0.42f, 0.45f));
            _logMat = Solid(new Color(0.42f, 0.27f, 0.15f));
            _flameMat = Solid(new Color(1f, 0.62f, 0.18f));
            _wallMat = Solid(new Color(0.62f, 0.5f, 0.38f));
            _roofMat = Solid(new Color(0.36f, 0.2f, 0.16f));
        }

        private static Material Solid(Color color)
        {
            var material = new Material(PipelineShaders.Unlit);
            material.SetColor(ShaderIds.BaseColor, color);
            return material;
        }

        private static CombatVector Flat(Vector3 v) => new(v.x, v.z);

        private Vector3 ToWorld(CombatVector p)
        {
            float y = 0f;
            foreach (CampfireSpot spot in _shownFires)
            {
                if (spot.Fire.Center.X == p.X && spot.Fire.Center.Z == p.Z)
                {
                    y = spot.Ground.y;
                }
            }

            return new Vector3(p.X, y, p.Z);
        }

        private static uint Hash(int seed, int a, int b)
        {
            unchecked
            {
                uint x = ((uint)seed * 2654435761u) ^ ((uint)(a + 1) * 73856093u) ^ ((uint)(b + 1) * 19349663u);
                x ^= x >> 16;
                x *= 0x85EBCA6Bu;
                x ^= x >> 13;
                return x;
            }
        }

        private sealed class CampfireSpot
        {
            public Campfire Fire;
            public Vector3 Ground;
            public GameObject Flame;
        }

        private sealed class SmithySpot
        {
            public Vector3 Door;
        }
    }
}
