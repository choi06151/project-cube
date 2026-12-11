using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 현재 활성 면의 각 슬롯 군계(초원·숲·설원)에 맞춰 기존 3군계 적 9종을 자동 배치·스트리밍한다.
    /// 처치된 적 ID는 런 동안 유지되어 다시 스폰되지 않으며, 피격 후 머리 위 HP 바 표시 타이머를 추적한다.
    /// </summary>
    internal sealed class BiomeEnemyField
    {
        // PROVISIONAL(확정 아님): 슬롯당 적 수·활성화 거리·전투 배회 반경.
        private const int EnemiesPerSlot = 4;
        private const float SpawnDistance = 42f;
        private const float DespawnDistance = 54f;
        private const float ConfineRadius = 9f;

        private readonly List<SpawnEntry> _entries = new();
        private readonly HashSet<string> _defeated = new();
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
            public BiomeEnemySpec Spec;
            public Vector3 Ground;
            public EnemyActor Actor;
            public float HpBarRemaining;
            public GameObject WetIndicator;
            public readonly ConcealmentTracker Concealment = new();
            public SpriteRenderer[] Renderers;
            public float[] BaseAlpha;
            public bool Hidden;

            private string _label;

            /// <summary>전투 판정에서 이 적을 가리키는 번호. 음수는 "공격자 모름"이라 쓰지 않는다.</summary>
            public int CombatId => Id.GetHashCode() & int.MaxValue;

            /// <summary>기록에 쓰는 이름. 따로 정하지 않으면 종 이름이다.</summary>
            public string Label
            {
                get => _label ?? Spec.Name;
                set => _label = value;
            }
        }

        // PROVISIONAL(확정 아님): 몸집이 이 반경 이하인 적만 키 큰 풀에 숨는다. 은신 중 스프라이트 투명도.
        private const float SmallBodyRadius = 0.6f;
        private const float HiddenAlpha = 0.35f;

        public IReadOnlyList<SpawnEntry> Entries => _entries;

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
            ClearFace();
            _explorer = explorer;
            _parent = parent;
            _active = explorer != null;
            if (explorer == null)
            {
                return;
            }

            // 플레이어 시작 주변에 즉시 만날 수 있는 현재 군계 적 2마리를 보장 배치한다.
            BiomeKind startBiome = explorer.StandingBiome;
            BiomeEnemySpec[] startRoster = BiomeEnemySpec.Rosters[(int)startBiome];
            Vector3[] nearOffsets =
            {
                new Vector3(5.5f, 0f, -3.5f),
                new Vector3(-5.0f, 0f, 4.5f),
            };
            for (int n = 0; n < nearOffsets.Length; n++)
            {
                string nearId = $"enemy-start-{explorer.StandingFaceSlotId}-{n}";
                if (!_defeated.Contains(nearId))
                {
                    _entries.Add(new SpawnEntry
                    {
                        Id = nearId,
                        Spec = startRoster[n % startRoster.Length],
                        Ground = explorer.SnapToGround(explorer.Focus + nearOffsets[n]),
                    });
                }
            }

            int slotWidth = explorer.SlotWidth;
            int seed = explorer.Seed;
            for (int su = 0; su < explorer.SlotsPerSide; su++)
            {
                for (int sv = 0; sv < explorer.SlotsPerSide; sv++)
                {
                    // 슬롯(노출 면) 번호로 군계·적 id·해시를 정한다: 같은 작은 큐브의 다른 면 슬롯과 구분된다.
                    int slotId = explorer.FaceSlotIdAtFace(su, sv);
                    BiomeKind biome = explorer.Biomes != null ? explorer.Biomes.OfFaceSlot(slotId) : BiomeKind.Grass;
                    BiomeEnemySpec[] roster = BiomeEnemySpec.Rosters[(int)biome];
                    for (int k = 0; k < EnemiesPerSlot; k++)
                    {
                        string id = $"enemy-{slotId}-{k}";
                        if (_defeated.Contains(id))
                        {
                            continue;
                        }

                        uint h = Hash(seed, slotId, k);
                        int u = (su * slotWidth) + (slotWidth / 6) + (int)(h % (uint)Mathf.Max(1, (slotWidth * 2) / 3));
                        int v = (sv * slotWidth) + (slotWidth / 6) + (int)((h >> 12) % (uint)Mathf.Max(1, (slotWidth * 2) / 3));
                        if (!explorer.TrySurfaceGroundPoint(u, v, out Vector3 ground))
                        {
                            continue;
                        }

                        BiomeEnemySpec spec = roster[(int)((h >> 20) % (uint)roster.Length)];
                        _entries.Add(new SpawnEntry { Id = id, Spec = spec, Ground = ground });
                    }
                }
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
        public SpawnEntry AddAt(string id, BiomeEnemySpec spec, Vector3 ground, string label)
        {
            var entry = new SpawnEntry { Id = id, Spec = spec, Ground = ground, Label = label };
            _entries.Add(entry);
            Spawn(entry);
            return entry;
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

            for (int i = 0; i < _entries.Count; i++)
            {
                SpawnEntry entry = _entries[i];
                if (_defeated.Contains(entry.Id))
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
                    if (dist <= SpawnDistance)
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
                _defeated.Add(entry.Id);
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

                Vector3 pos = new(entry.Actor.Brain.Position.X, entry.Ground.y + 1.5f, entry.Actor.Brain.Position.Z);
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
            BiomeEnemyActor actor = root.AddComponent<BiomeEnemyActor>();
            actor.Apply(entry.Spec);
            actor.Configure(appearance, entry.Spec.Ranged ? _seedTexture : null, entry.Spec.Ranged ? _shadowTexture : null);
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
                Shader shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Standard");
                var mat = new Material(shader);
                mat.SetColor("_BaseColor", new Color(0.28f, 0.68f, 1f, 1f));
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
