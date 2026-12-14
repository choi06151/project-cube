using System;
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
    /// 3군계 선택 중간보스(볏단지기 허수왕·세 줄 재봉거미·흰숨 엄니고래) 제단·보스·패턴 예고 뷰.
    /// `Resources/Bosses/<slug>` 256×64 4열 시트가 있으면 2D 도트로, 없으면 군계색 대형 큐브로 표시한다.
    /// </summary>
    internal sealed class MinibossEncounterView
    {
        private const float InteractReach = 2.0f;
        private const float BossBodyRadius = 1.15f;

        private readonly List<EncounterNode> _nodes = new();
        private readonly HashSet<MinibossKind> _defeated = new();
        private readonly List<GameObject> _hazardVisuals = new();
        private Material _telegraphMat;
        private Material _activeMat;
        private Material _fakeMat;
        private Transform _parent;

        public sealed class EncounterNode
        {
            public MinibossKind Kind;
            public MinibossBrain Brain;
            public Vector3 Ground;
            public GameObject AltarObject;
            public GameObject BossObject;
            public SpriteRenderer BossSprite;
            public Sprite[] Frames;
            public float HpBarRemaining;
        }

        public EncounterNode ReachableAltar { get; private set; }

        public EncounterNode ActiveEncounter { get; private set; }

        public int DefeatedCount => _defeated.Count;

        public void ResetRun()
        {
            ClearFace();
            _defeated.Clear();
        }

        public void EnterFace(SlotExplorer explorer, Transform parent)
        {
            ClearFace();
            _parent = parent;
            EnsureMaterials();
            if (explorer == null || explorer.Biomes == null)
            {
                return;
            }

            var placedKinds = new HashSet<MinibossKind>();
            int slotWidth = explorer.SlotWidth;
            for (int su = 0; su < explorer.SlotsPerSide; su++)
            {
                for (int sv = 0; sv < explorer.SlotsPerSide; sv++)
                {
                    BiomeKind biome = explorer.Biomes.OfFaceSlot(explorer.FaceSlotIdAtFace(su, sv));
                    MinibossKind kind = (MinibossKind)(int)biome;
                    if (_defeated.Contains(kind) || !placedKinds.Add(kind))
                    {
                        continue;
                    }

                    int u = (su * slotWidth) + (slotWidth / 2);
                    int v = (sv * slotWidth) + (slotWidth / 2);
                    if (!explorer.TrySurfaceGroundPoint(u, v, out Vector3 ground))
                    {
                        continue;
                    }

                    var brain = new MinibossBrain(kind, new CombatVector(ground.x, ground.z), Difficulty);
                    var node = new EncounterNode { Kind = kind, Brain = brain, Ground = ground };
                    BuildAltar(node);
                    _nodes.Add(node);
                }
            }
        }

        /// <summary>혼합도 난이도 배율(배치 확정 시 정해진다). 다음 <see cref="EnterFace"/> 부터 새 제단의 보스에 적용된다.</summary>
        public CombatStatScale Difficulty { get; set; } = CombatStatScale.Identity;

        /// <summary>아직 쓰러뜨리지 않은 중간보스 제단을 표시 목록에 넣는다.</summary>
        public void CollectMarkers(MapMarkerBoard board)
        {
            foreach (EncounterNode node in _nodes)
            {
                if (node.Brain != null && !node.Brain.Health.IsDead)
                {
                    board.Add(node.Ground, MapMarkerKind.Altar, $"{node.Brain.DisplayName} 제단");
                }
            }
        }

        public void ClearFace()
        {
            ClearHazards();
            foreach (EncounterNode node in _nodes)
            {
                if (node.AltarObject != null)
                {
                    UnityEngine.Object.Destroy(node.AltarObject);
                }

                if (node.BossObject != null)
                {
                    UnityEngine.Object.Destroy(node.BossObject);
                }
            }

            _nodes.Clear();
            ReachableAltar = null;
            ActiveEncounter = null;
        }

        public bool TrySummonReachable()
        {
            if (ReachableAltar == null || ActiveEncounter != null)
            {
                return false;
            }

            EncounterNode node = ReachableAltar;
            node.Brain.Summon();
            if (node.AltarObject != null)
            {
                node.AltarObject.SetActive(false);
            }

            BuildBossVisual(node);
            ActiveEncounter = node;
            ReachableAltar = null;
            return true;
        }

        public void Tick(float deltaTime, Camera camera, Vector3 playerPos, bool playerDead, Action onHitPlayer)
        {
            ReachableAltar = null;
            if (ActiveEncounter == null)
            {
                float nearest = float.MaxValue;
                for (int i = 0; i < _nodes.Count; i++)
                {
                    EncounterNode node = _nodes[i];
                    if (node.Brain.Phase != MinibossPhase.Dormant || _defeated.Contains(node.Kind))
                    {
                        continue;
                    }

                    if (node.AltarObject != null)
                    {
                        node.AltarObject.transform.Rotate(0f, 35f * deltaTime, 0f, Space.Self);
                    }

                    Vector3 flat = node.Ground - playerPos;
                    flat.y = 0f;
                    float dist = flat.magnitude;
                    if (!playerDead && dist <= InteractReach && Mathf.Abs(node.Ground.y - playerPos.y) <= 1.8f && dist < nearest)
                    {
                        nearest = dist;
                        ReachableAltar = node;
                    }
                }

                return;
            }

            EncounterNode active = ActiveEncounter;
            active.HpBarRemaining = Mathf.Max(0f, active.HpBarRemaining - deltaTime);
            active.Brain.Tick(deltaTime, new CombatVector(playerPos.x, playerPos.z));
            SyncBossVisual(active, camera);
            SyncHazards(active.Brain.ActiveHazards, active.Brain.Phase == MinibossPhase.Active, active.Ground.y);

            if (!playerDead && active.Brain.TryHit(1, new CombatVector(playerPos.x, playerPos.z), 0.35f))
            {
                onHitPlayer?.Invoke();
            }
        }

        public bool TryDamageActive(CombatVector point, float hitRadius, int damage, out BiomeKind defeatedBiome)
        {
            defeatedBiome = BiomeKind.Grass;
            if (ActiveEncounter == null || ActiveEncounter.Brain.Phase == MinibossPhase.Defeated)
            {
                return false;
            }

            float dist = (ActiveEncounter.Brain.Position - point).Length;
            if (dist > BossBodyRadius + hitRadius)
            {
                return false;
            }

            if (!ActiveEncounter.Brain.TakeDamage(damage))
            {
                return false;
            }

            ActiveEncounter.HpBarRemaining = OverheadHealthBarHud.ShowSeconds;
            if (ActiveEncounter.Brain.Phase == MinibossPhase.Defeated)
            {
                defeatedBiome = ActiveEncounter.Brain.Biome;
                _defeated.Add(ActiveEncounter.Kind);
                ClearHazards();
                if (ActiveEncounter.BossObject != null)
                {
                    UnityEngine.Object.Destroy(ActiveEncounter.BossObject);
                    ActiveEncounter.BossObject = null;
                }

                ActiveEncounter = null;
                return true;
            }

            return true;
        }

        public void DrawHud(Camera camera)
        {
            if (ActiveEncounter != null && ActiveEncounter.HpBarRemaining > 0f && !ActiveEncounter.Brain.Health.IsDead)
            {
                Vector3 head = new(ActiveEncounter.Brain.Position.X, ActiveEncounter.Ground.y + 2.2f, ActiveEncounter.Brain.Position.Z);
                OverheadHealthBarHud.Draw(camera, head, ActiveEncounter.Brain.Health.Current, ActiveEncounter.Brain.Health.Max, isMiniboss: true);
            }
        }

        private void BuildAltar(EncounterNode node)
        {
            GameObject altar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            altar.name = $"MinibossAltar_{node.Kind}";
            UnityEngine.Object.Destroy(altar.GetComponent<Collider>());
            altar.transform.SetParent(_parent, false);
            altar.transform.position = node.Ground + (Vector3.up * 0.75f);
            altar.transform.localScale = new Vector3(0.85f, 1.35f, 0.85f);
            Color col = Color.Lerp(BiomePalette.AccentOf(node.Brain.Biome), new Color(1f, 0.85f, 0.25f), 0.35f);
            altar.GetComponent<Renderer>().sharedMaterial = PropSurfaceMaterial.Create(col, PropSurfaceMaterial.PrimitiveEdgeLine);
            node.AltarObject = altar;
        }

        private void BuildBossVisual(EncounterNode node)
        {
            Texture2D sheet = Resources.Load<Texture2D>($"Bosses/{node.Brain.ResourceSlug}");
            if (sheet != null && sheet.width >= 256 && sheet.height >= 64)
            {
                sheet.filterMode = FilterMode.Point;
                node.Frames = new Sprite[4];
                int cellW = sheet.width / 4;
                for (int i = 0; i < 4; i++)
                {
                    node.Frames[i] = Sprite.Create(sheet, new Rect(i * cellW, 0f, cellW, sheet.height), new Vector2(0.5f, 0.1f), 24f);
                }

                var go = new GameObject($"Miniboss_{node.Kind}");
                go.transform.SetParent(_parent, false);
                go.transform.position = node.Ground;
                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = node.Frames[0];
                sr.sortingOrder = GroundSorting.GroundLayer + 8;
                node.BossObject = go;
                node.BossSprite = sr;
                return;
            }

            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = $"Miniboss_{node.Kind}";
            UnityEngine.Object.Destroy(cube.GetComponent<Collider>());
            cube.transform.SetParent(_parent, false);
            cube.transform.position = node.Ground + (Vector3.up * 1.1f);
            cube.transform.localScale = new Vector3(1.8f, 2.2f, 1.8f);
            cube.GetComponent<Renderer>().sharedMaterial = PropSurfaceMaterial.Create(BiomePalette.AccentOf(node.Brain.Biome), PropSurfaceMaterial.PrimitiveEdgeLine);
            node.BossObject = cube;
        }

        private static void SyncBossVisual(EncounterNode node, Camera camera)
        {
            if (node.BossObject == null)
            {
                return;
            }

            if (node.BossSprite != null && node.Frames != null)
            {
                int frame = node.Brain.Phase switch
                {
                    MinibossPhase.Telegraph => 1,
                    MinibossPhase.Active => 2,
                    MinibossPhase.Recover => 3,
                    _ => 0,
                };
                node.BossSprite.sprite = node.Frames[frame];
                node.BossSprite.color = node.Brain.HitFlashRemaining > 0f ? new Color(1f, 0.45f, 0.45f) : Color.white;
                node.BossObject.transform.position = new Vector3(node.Brain.Position.X, node.Ground.y, node.Brain.Position.Z);
                if (camera != null)
                {
                    node.BossObject.transform.rotation = camera.transform.rotation;
                }
            }
            else
            {
                node.BossObject.transform.position = new Vector3(node.Brain.Position.X, node.Ground.y + 1.1f, node.Brain.Position.Z);
            }
        }

        private void SyncHazards(IReadOnlyList<BossHazardShape> hazards, bool active, float groundY)
        {
            ClearHazards();
            for (int i = 0; i < hazards.Count; i++)
            {
                BossHazardShape h = hazards[i];
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.name = $"BossHazard_{i}";
                UnityEngine.Object.Destroy(cube.GetComponent<Collider>());
                cube.transform.SetParent(_parent, false);

                Material mat = h.IsFakePreview ? _fakeMat : active ? _activeMat : _telegraphMat;
                cube.GetComponent<Renderer>().sharedMaterial = mat;

                Vector3 pos = new(h.Center.X, groundY + 0.08f, h.Center.Z);
                if (h.Kind == BossHazardKind.Band)
                {
                    cube.transform.position = pos;
                    cube.transform.rotation = Quaternion.LookRotation(new Vector3(h.Direction.X, 0f, h.Direction.Z), Vector3.up);
                    cube.transform.localScale = new Vector3(h.HalfWidthOrInnerRadius * 2f, 0.1f, h.LengthOrOuterRadius * 2f);
                }
                else
                {
                    float d = h.LengthOrOuterRadius * 2f;
                    cube.transform.position = pos;
                    cube.transform.localScale = new Vector3(d, 0.1f, d);
                }

                _hazardVisuals.Add(cube);
            }
        }

        private void ClearHazards()
        {
            for (int i = 0; i < _hazardVisuals.Count; i++)
            {
                if (_hazardVisuals[i] != null)
                {
                    UnityEngine.Object.Destroy(_hazardVisuals[i]);
                }
            }

            _hazardVisuals.Clear();
        }

        private void EnsureMaterials()
        {
            if (_telegraphMat != null)
            {
                return;
            }

            Shader shader = PipelineShaders.Unlit;
            _telegraphMat = new Material(shader);
            _telegraphMat.SetColor(ShaderIds.BaseColor, new Color(1.0f, 0.80f, 0.22f, 0.65f));
            _activeMat = new Material(shader);
            _activeMat.SetColor(ShaderIds.BaseColor, new Color(0.96f, 0.22f, 0.20f, 0.90f));
            _fakeMat = new Material(shader);
            _fakeMat.SetColor(ShaderIds.BaseColor, new Color(0.65f, 0.82f, 0.96f, 0.45f));
        }
    }
}
