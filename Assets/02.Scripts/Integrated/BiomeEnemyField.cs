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
    /// 현재 활성 면의 각 슬롯 군계에 맞춰 그 군계의 순찰 조우(떼 + 돌격·사수 + 가끔 중장)를 자동 배치·스트리밍한다.
    /// 처치된 적 ID는 런 동안 유지되어 다시 스폰되지 않으며, 피격 후 머리 위 HP 바 표시 타이머를 추적한다.
    /// </summary>
    internal sealed class BiomeEnemyField
    {
        // PROVISIONAL(확정 아님): 활성화 거리·전투 배회 반경·시작 지점 근처 떼의 수. 슬롯당 구성은 EnemyPackPlan 이 정한다.
        private const int StartSwarm = 4;

        // 도감의 크기는 플레이어 키를 1 로 본 값이다. 플레이어 도트는 약 30px(28px = 1m)이다.
        private const float PlayerHeight = 1.07f;
        private const float SpawnDistance = 42f;
        private const float DespawnDistance = 54f;
        private const float ConfineRadius = 9f;

        // PROVISIONAL(확정 아님): 달아나는 적이 이만큼 멀어지면 화면 밖으로 사라진 것으로 본다.
        private const float FleeVanishDistance = 24f;

        private readonly List<SpawnEntry> _entries = new();
        private readonly HashSet<string> _defeated = new();
        private readonly HashSet<string> _fled = new();
        private Transform _parent;
        private SlotExplorer _explorer;
        private bool _active;
        private Texture2D _shadowTexture;
        private Texture2D _arrowHeadTexture;
        private Texture2D _arrowShaftTexture;
        private Texture2D _seedTexture;

        public sealed class SpawnEntry
        {
            public string Id;
            public EnemyKind Spec;
            public EnemyMutationSet Mutations;
            public Vector3 Ground;
            public EnemyActor Actor;
            public float HpBarRemaining;
            public GameObject WetIndicator;
            public readonly ConcealmentTracker Concealment = new();
            public SpriteRenderer[] Renderers;
            public float[] BaseAlpha;
            public bool Hidden;

            /// <summary>자연 생성으로 나온 적인가(동시 상한을 셀 때 쓴다).</summary>
            public bool Natural;

            /// <summary>모닥불 점화로 달아나는 중인가. 달아나는 동안은 공격하지 않고 <see cref="FleeTarget"/> 로 뛴다.</summary>
            public bool Fleeing;

            public Vector3 FleeTarget;

            private string _label;

            /// <summary>전투 판정에서 이 적을 가리키는 번호. 음수는 "공격자 모름"이라 쓰지 않는다.</summary>
            public int CombatId => Id.GetHashCode() & int.MaxValue;

            /// <summary>기록에 쓰는 이름. 따로 정하지 않으면 종 이름이다.</summary>
            public string Label
            {
                get => _label ?? Mutations.Label(Spec.Name);
                set => _label = value;
            }
        }

        // PROVISIONAL(확정 아님): 몸집이 이 반경 이하인 적만 키 큰 풀에 숨는다. 은신 중 스프라이트 투명도.
        private const float SmallBodyRadius = 0.6f;
        private const float HiddenAlpha = 0.35f;

        public IReadOnlyList<SpawnEntry> Entries => _entries;

        /// <summary>혼합도 난이도 배율. 이후 화면에 나오는 적에 적용된다.</summary>
        public CombatStatScale Difficulty { get; set; } = CombatStatScale.Identity;

        /// <summary>계획된 적이 이 자리에 새로 나와도 되는가(어둠·켜진 모닥불). null 이면 언제나 나온다.</summary>
        public System.Func<Vector3, bool> CanAppearAt { get; set; }

        /// <summary>적이 처음 쓰러졌다(처치 보상).</summary>
        public event System.Action<SpawnEntry> Defeated;

        /// <summary>살아 있는 자연 생성 적 수.</summary>
        public int LiveNaturalCount
        {
            get
            {
                int count = 0;
                foreach (SpawnEntry entry in _entries)
                {
                    if (entry.Natural && entry.Actor != null && !_defeated.Contains(entry.Id))
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        public int DefeatedCount => _defeated.Count;

        public void ConfigureTextures(Texture2D shadow, Texture2D arrowHead, Texture2D arrowShaft, Texture2D seed)
        {
            _shadowTexture = shadow;
            _arrowHeadTexture = arrowHead;
            _arrowShaftTexture = arrowShaft;
            _seedTexture = seed;
        }

        public void ResetRun()
        {
            ClearFace();
            _defeated.Clear();
        }

        /// <summary>현재 활성 면의 9개 바깥 슬롯에 각 슬롯 군계에 맞는 적 스폰 지점을 계획한다.</summary>
        public void EnterFace(SlotExplorer explorer, Transform parent)
        {
            BeginEnter(explorer, parent);
            StepEnter(0f);
        }

        private int _enterSlotCursor;

        /// <summary>
        /// <see cref="EnterFace"/> 의 첫 단계(시작 무리 배치). 슬롯별 순찰 계획은 <see cref="StepEnter"/> 가 시간 한도 안에서 이어 한다.
        /// 슬롯마다 지형을 처음 읽어 한 번에 하면 에디터에서 약 400ms 멈추기 때문이다.
        /// </summary>
        public void BeginEnter(SlotExplorer explorer, Transform parent)
        {
            ClearFace();
            _explorer = explorer;
            _fled.Clear();
            _parent = parent;
            _active = explorer != null;
            _enterSlotCursor = 0;
            if (explorer == null)
            {
                return;
            }

            // 플레이어 시작 주변에 즉시 만날 수 있는 현재 군계의 떼 몇 마리와 돌격 하나를 보장 배치한다.
            BiomeKind startBiome = explorer.StandingBiome;
            var nearCenter = new Vector3(5.5f, 0f, -3.5f);
            for (int n = 0; n <= StartSwarm; n++)
            {
                string nearId = $"enemy-start-{explorer.StandingFaceSlotId}-{n}";
                if (_defeated.Contains(nearId))
                {
                    continue;
                }

                bool charger = n == StartSwarm;
                Vector3 offset = charger
                    ? new Vector3(-5.0f, 0f, 4.5f)
                    : nearCenter + Quaternion.Euler(0f, n * 90f, 0f) * new Vector3(0.9f, 0f, 0f);
                _entries.Add(new SpawnEntry
                {
                    Id = nearId,
                    Spec = EnemyCatalog.Of(startBiome, charger ? EnemyRole.Charger : EnemyRole.Swarm),
                    Ground = explorer.SnapToGround(explorer.Focus + offset),
                });
            }

        }

        /// <summary>슬롯별 순찰 계획을 시간 한도(ms) 안에서 이어 한다. 한도가 0 이하면 끝까지 한다.</summary>
        /// <returns>모두 끝났으면 true.</returns>
        public bool StepEnter(float maxMilliseconds)
        {
            SlotExplorer explorer = _explorer;
            if (explorer == null)
            {
                return true;
            }

            long start = System.Diagnostics.Stopwatch.GetTimestamp();
            long limit = (long)(maxMilliseconds * System.Diagnostics.Stopwatch.Frequency / 1000f);
            int slotWidth = explorer.SlotWidth;
            int seed = explorer.Seed;
            int perSide = explorer.SlotsPerSide;
            int total = perSide * perSide;
            while (_enterSlotCursor < total)
            {
                int su = _enterSlotCursor / perSide;
                int sv = _enterSlotCursor % perSide;
                _enterSlotCursor++;

                // 슬롯(노출 면) 번호로 군계·적 id·해시를 정한다: 같은 작은 큐브의 다른 면 슬롯과 구분된다.
                int slotId = explorer.FaceSlotIdAtFace(su, sv);
                BiomeKind biome = explorer.Biomes != null ? explorer.Biomes.OfFaceSlot(slotId) : BiomeKind.Grass;
                PlanPatrol(explorer, seed, slotId, biome, su * slotWidth, sv * slotWidth, slotWidth);
                if (limit > 0 && System.Diagnostics.Stopwatch.GetTimestamp() - start >= limit)
                {
                    break;
                }
            }

            return _enterSlotCursor >= total;
        }

        // 순찰 조우 하나를 슬롯 안에 놓는다. 무리(0)와 따로 다니는 중장(1)은 슬롯 안의 서로 다른 자리에 선다.
        private void PlanPatrol(SlotExplorer explorer, int seed, int slotId, BiomeKind biome, int originU, int originV, int slotWidth)
        {
            int span = Mathf.Max(1, slotWidth / 2);

            // 변이는 안정도가 낮은 슬롯에서만 나온다(완전·안정 슬롯에는 없다).
            WorldStability stability = explorer.Biomes != null
                ? StabilityJudge.Judge(explorer.Biomes, explorer.Placement, slotId)
                : WorldStability.Stable;
            foreach (EnemyPackMember member in EnemyPackPlan.Patrol(seed, slotId))
            {
                string id = $"enemy-{slotId}-{member.Index}";
                if (_defeated.Contains(id))
                {
                    continue;
                }

                uint h = Hash(seed, slotId, member.Group);
                int centerU = originU + (slotWidth / 4) + (int)(h % (uint)span);
                int centerV = originV + (slotWidth / 4) + (int)((h >> 12) % (uint)span);

                // 자리는 m 단위다. 칸으로 옮기고 남은 만큼은 칸 안에서 비켜 세워 떼가 한 점에 포개지지 않게 한다.
                float cellsU = member.Offset.X / DetailWorld.BlockSize;
                float cellsV = member.Offset.Z / DetailWorld.BlockSize;
                int stepU = Mathf.RoundToInt(cellsU);
                int stepV = Mathf.RoundToInt(cellsV);
                int u = Mathf.Clamp(centerU + stepU, originU + 1, originU + slotWidth - 2);
                int v = Mathf.Clamp(centerV + stepV, originV + 1, originV + slotWidth - 2);
                if (!explorer.TrySurfaceGroundPoint(u, v, out Vector3 ground))
                {
                    continue;
                }

                ground += new Vector3((cellsU - stepU) * DetailWorld.BlockSize, 0f, (cellsV - stepV) * DetailWorld.BlockSize);

                _entries.Add(new SpawnEntry
                {
                    Id = id,
                    Spec = EnemyCatalog.Of(biome, member.Role),
                    Mutations = EnemyMutationPlan.Roll(seed, (slotId * 64) + member.Index, stability),
                    Ground = ground,
                });
            }
        }

        /// <summary>지형 없는 평지에서 쓴다. 적은 <see cref="AddAt"/> 으로 직접 놓는다.</summary>
        public void EnterFlatArena(Transform parent)
        {
            ClearFace();
            _parent = parent;
            _active = true;
        }

        /// <summary>정한 자리에 적 하나를 바로 만든다. 이후 진행·사망 처리는 탐험의 적과 같다.</summary>
        public SpawnEntry AddAt(string id, EnemyKind spec, Vector3 ground, string label, EnemyMutationSet mutations = default)
        {
            var entry = new SpawnEntry { Id = id, Spec = spec, Mutations = mutations, Ground = ground, Label = label };
            _entries.Add(entry);
            Spawn(entry);
            return entry;
        }

        /// <summary>자연 생성: 어두운 후보 위치에 적 하나를 바로 만든다. 멀어지거나 달아나면 목록에서 빠진다.</summary>
        public SpawnEntry AddNatural(string id, EnemyKind spec, Vector3 ground)
        {
            var entry = new SpawnEntry { Id = id, Spec = spec, Ground = ground, Natural = true };
            _entries.Add(entry);
            Spawn(entry);
            return entry;
        }

        /// <summary>모닥불 점화: 이 적을 <paramref name="target"/> 쪽으로 달아나게 한다.</summary>
        public void StartFleeing(SpawnEntry entry, Vector3 target)
        {
            if (entry == null || entry.Actor == null || _defeated.Contains(entry.Id))
            {
                return;
            }

            entry.Fleeing = true;
            entry.FleeTarget = target;
            entry.HpBarRemaining = 0f;
        }

        /// <summary>조건에 맞는 적만 치운다(작업장이 자기가 소환한 적만 정리할 때 쓴다).</summary>
        public void RemoveWhere(System.Predicate<SpawnEntry> match)
        {
            for (int i = _entries.Count - 1; i >= 0; i--)
            {
                if (match(_entries[i]))
                {
                    Despawn(_entries[i]);
                    _entries.RemoveAt(i);
                }
            }
        }

        public void ClearFace()
        {
            foreach (SpawnEntry entry in _entries)
            {
                Despawn(entry);
            }

            _entries.Clear();
            _explorer = null;
            _active = false;
        }

        /// <summary>플레이어 주변 적을 스트리밍·갱신한다.</summary>
        public void Tick(float deltaTime, Vector3 playerPosition, bool rainExposed)
        {
            if (!_active)
            {
                return;
            }

            RemoveGone(playerPosition);
            for (int i = 0; i < _entries.Count; i++)
            {
                SpawnEntry entry = _entries[i];
                if (_defeated.Contains(entry.Id) || _fled.Contains(entry.Id))
                {
                    if (entry.Actor != null && entry.Actor.Brain.Phase == EnemyPhase.Dead && entry.Actor.Brain.PhaseTime > 2.5f)
                    {
                        Despawn(entry);
                    }

                    continue;
                }

                Vector3 flat = entry.Ground - playerPosition;
                flat.y = 0f;
                float dist = flat.magnitude;
                if (entry.Actor == null)
                {
                    if (dist <= SpawnDistance && (CanAppearAt == null || CanAppearAt(entry.Ground)))
                    {
                        Spawn(entry);
                    }
                }
                else if (dist > DespawnDistance)
                {
                    Despawn(entry);
                }

                if (entry.Actor != null)
                {
                    GroundEffect ground = GroundUnder(entry);
                    if ((rainExposed && !ground.RainBlocked) || ground.Wet)
                    {
                        entry.Actor.Brain.Status.ApplyWet(1.5f);
                    }

                    UpdateConcealment(entry, ground, deltaTime);

                    entry.HpBarRemaining = Mathf.Max(0f, entry.HpBarRemaining - deltaTime);
                    SyncWetIndicator(entry);
                }
            }
        }

        // 달아나 화면 밖으로 사라진 적과, 멀어져 내려간 자연 생성 적을 목록에서 뺀다.
        private void RemoveGone(Vector3 playerPosition)
        {
            for (int i = _entries.Count - 1; i >= 0; i--)
            {
                SpawnEntry entry = _entries[i];
                bool gone = false;
                if (entry.Fleeing && entry.Actor != null)
                {
                    var at = new Vector3(entry.Actor.Brain.Position.X, playerPosition.y, entry.Actor.Brain.Position.Z);
                    var reached = new Vector2(entry.FleeTarget.x - at.x, entry.FleeTarget.z - at.z);
                    gone = reached.sqrMagnitude < 0.25f || (at - playerPosition).magnitude > FleeVanishDistance;
                }
                else if (entry.Natural && entry.Actor != null && !_defeated.Contains(entry.Id))
                {
                    Vector3 flat = entry.Actor.transform.position - playerPosition;
                    flat.y = 0f;
                    gone = flat.magnitude > DespawnDistance;
                }

                if (!gone)
                {
                    continue;
                }

                _fled.Add(entry.Id);
                Despawn(entry);
                if (entry.Natural)
                {
                    _entries.RemoveAt(i);
                }
                else
                {
                    entry.Fleeing = false;
                }
            }
        }

        private GroundEffect GroundUnder(SpawnEntry entry)
        {
            if (_explorer == null)
            {
                return GroundEffects.Evaluate(SurfaceZone.Plain, WeatherKind.Clear);
            }

            Vector3 at = new(entry.Actor.Brain.Position.X, entry.Ground.y, entry.Actor.Brain.Position.Z);
            return GroundEffects.Evaluate(_explorer.ZoneNear(at), _explorer.StandingWeather, 0f, false, _explorer.IsTallGrassNear(at));
        }

        private static void UpdateConcealment(SpawnEntry entry, GroundEffect ground, float deltaTime)
        {
            EnemyPhase phase = entry.Actor.Brain.Phase;
            if (phase == EnemyPhase.Telegraph || phase == EnemyPhase.Attack)
            {
                entry.Concealment.NotifyAttack();
            }

            entry.Concealment.Tick(deltaTime);
            bool hidden = entry.Actor.BodyRadius <= SmallBodyRadius && entry.Concealment.IsHidden(ground)
                && !entry.Actor.Brain.Health.IsDead;
            if (entry.Renderers == null || entry.Renderers.Length == 0 || entry.Renderers[0] == null)
            {
                entry.Renderers = entry.Actor.GetComponentsInChildren<SpriteRenderer>(true);
                entry.BaseAlpha = new float[entry.Renderers.Length];
                for (int i = 0; i < entry.Renderers.Length; i++)
                {
                    entry.BaseAlpha[i] = entry.Renderers[i].color.a;
                }

                entry.Hidden = false;
            }

            if (hidden == entry.Hidden)
            {
                return;
            }

            entry.Hidden = hidden;
            for (int i = 0; i < entry.Renderers.Length; i++)
            {
                Color c = entry.Renderers[i].color;
                c.a = hidden ? entry.BaseAlpha[i] * HiddenAlpha : entry.BaseAlpha[i];
                entry.Renderers[i].color = c;
            }
        }

        public void NotifyDamaged(SpawnEntry entry)
        {
            entry?.Concealment.NotifyAttack();
            if (entry == null || entry.Actor == null)
            {
                return;
            }

            if (entry.Actor.Brain.Health.IsDead)
            {
                entry.HpBarRemaining = 0f;
                entry.Fleeing = false;
                if (_defeated.Add(entry.Id))
                {
                    Defeated?.Invoke(entry);
                }
            }
            else
            {
                entry.HpBarRemaining = OverheadHealthBarHud.ShowSeconds;
            }
        }

        public void DrawHealthBars(Camera camera)
        {
            for (int i = 0; i < _entries.Count; i++)
            {
                SpawnEntry entry = _entries[i];
                if (entry.Actor == null || entry.HpBarRemaining <= 0f || entry.Actor.Brain.Health.IsDead)
                {
                    continue;
                }

                Vector3 pos = new(entry.Actor.Brain.Position.X, entry.Ground.y + Mathf.Max(1.1f, (entry.Spec.Size * EnemyMutations.SizeScale(entry.Mutations)) + 0.5f), entry.Actor.Brain.Position.Z);
                OverheadHealthBarHud.Draw(camera, pos, entry.Actor.Brain.Health.Current, entry.Actor.Brain.Health.Max, false);
            }
        }

        private void Spawn(SpawnEntry entry)
        {
            Texture2D sheet = Resources.Load<Texture2D>($"Enemies/{entry.Spec.Slug}");
            if (sheet == null)
            {
                return;
            }

            var root = new GameObject($"Enemy_{entry.Spec.Slug}_{entry.Id}");
            root.transform.SetParent(_parent, false);
            root.transform.position = entry.Ground;
            var appearanceObject = new GameObject("Look2D");
            appearanceObject.transform.SetParent(root.transform, false);
            BiomeEnemyAppearance appearance = appearanceObject.AddComponent<BiomeEnemyAppearance>();
            appearance.Configure(sheet, _shadowTexture, _arrowHeadTexture, _arrowShaftTexture);
            appearance.ShadowScale = Mathf.Max(0.6f, entry.Spec.BodyRadius / 0.5f);
            appearance.SizeScale = EnemyMutations.SizeScale(entry.Mutations);
            appearance.BodyHeight = entry.Spec.Size * PlayerHeight;
            appearance.Tint = MutationTint(entry.Mutations);
            BiomeEnemyActor actor = root.AddComponent<BiomeEnemyActor>();
            actor.Apply(entry.Spec, entry.Mutations);
            actor.ApplyDifficulty(Difficulty);
            actor.Configure(appearance, entry.Spec.Ranged ? _seedTexture : null, entry.Spec.Ranged ? _shadowTexture : null);
            actor.SetWanderSeed(entry.CombatId);
            actor.Relocate(entry.Ground);
            actor.Respawn();
            entry.Actor = actor;
        }

        private static void SyncWetIndicator(SpawnEntry entry)
        {
            bool wet = entry.Actor != null && !entry.Actor.Brain.Health.IsDead && entry.Actor.Brain.Status.IsWet;
            if (wet && entry.WetIndicator == null)
            {
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.name = "WetDrop";
                Object.Destroy(cube.GetComponent<Collider>());
                cube.transform.SetParent(entry.Actor.transform, false);
                cube.transform.localScale = new Vector3(0.18f, 0.24f, 0.18f);
                Shader shader = PipelineShaders.Unlit;
                var mat = new Material(shader);
                mat.SetColor(ShaderIds.BaseColor, new Color(0.28f, 0.68f, 1f, 1f));
                cube.GetComponent<Renderer>().sharedMaterial = mat;
                entry.WetIndicator = cube;
            }

            if (entry.WetIndicator != null)
            {
                entry.WetIndicator.SetActive(wet);
                if (wet)
                {
                    entry.WetIndicator.transform.position = new Vector3(entry.Actor.Brain.Position.X + 0.4f, entry.Ground.y + 1.15f, entry.Actor.Brain.Position.Z);
                }
            }
        }

        private static void Despawn(SpawnEntry entry)
        {
            if (entry.WetIndicator != null)
            {
                Object.Destroy(entry.WetIndicator);
                entry.WetIndicator = null;
            }

            if (entry.Actor != null)
            {
                Object.Destroy(entry.Actor.gameObject);
                entry.Actor = null;
            }
        }

        public static float DefaultConfineRadius => ConfineRadius;

        // PROVISIONAL(확정 아님): 변이 색. 쾌속은 희게, 방패는 푸르게 물든다. 거대는 크기로만 구별한다.
        private static Color MutationTint(EnemyMutationSet mutations)
        {
            if (mutations.Has(EnemyMutation.Swift))
            {
                return new Color(0.82f, 1f, 1f, 1f);
            }

            return mutations.Has(EnemyMutation.Shielded) ? new Color(0.8f, 0.9f, 1f, 1f) : Color.white;
        }

        private static uint Hash(int seed, int slotId, int index)
        {
            unchecked
            {
                uint x = ((uint)seed * 2654435761u) ^ ((uint)(slotId + 1) * 73856093u) ^ ((uint)(index + 1) * 19349663u);
                x ^= x >> 16;
                x *= 0x85EBCA6Bu;
                x ^= x >> 13;
                return x;
            }
        }
    }
}
