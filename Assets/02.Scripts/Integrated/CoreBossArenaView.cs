using System;
using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 지하 숨은 코어 입구 게이트 + 전용 사각 큐브 보스방 + 최종 보스 '여섯잎 심장' 연출.
    /// `Resources/Bosses/core_gate`와 `core_heart` 도트가 있으면 2D 스프라이트로 결합하고, 방·6껍질 판·예고는 큐브로 그린다.
    /// </summary>
    internal sealed class CoreBossArenaView
    {
        // PROVISIONAL(확정 아님): 보스방을 둥근 지형과 격리하는 오프셋 좌표.
        private static readonly Vector3 ArenaOrigin = new(0f, -500f, 0f);
        private const float GateInteractReach = 2.2f;

        private readonly List<GateNode> _gates = new();
        private readonly List<GameObject> _hazardVisuals = new();
        private Transform _arenaRoot;
        private GameObject _heartObject;
        private SpriteRenderer _heartSprite;
        private Sprite[] _heartFrames;
        private readonly GameObject[] _shellPlates = new GameObject[6];
        private Material _telegraphMat;
        private Material _activeMat;
        private Material _fakeMat;
        private Transform _parent;

        public sealed class GateNode
        {
            public CoreEntranceSpot Spot;
            public Vector3 Ground;
            public GameObject GateObject;
        }

        public GateNode ReachableGate { get; private set; }

        public CoreBossEncounter Encounter { get; private set; }

        public bool IsInBossArena => Encounter != null && _arenaRoot != null;

        public Vector3 ArenaPlayerStart => ArenaOrigin + new Vector3(0f, 0f, -5.0f);

        public Vector3 ArenaCenter => ArenaOrigin;

        public void EnterFace(SlotExplorer explorer, Transform parent, CoreEntrancePlan plan)
        {
            ClearGates();
            _parent = parent;
            if (explorer == null || plan == null)
            {
                return;
            }

            Texture2D gateTex = Resources.Load<Texture2D>("Bosses/core_gate");
            for (int i = 0; i < plan.Spots.Count; i++)
            {
                CoreEntranceSpot spot = plan.Spots[i];
                if (explorer.TryLocate(spot.SourceCell, out int u, out int feet, out int v, out _))
                {
                    Vector3 ground = explorer.GroundPoint(u, feet, v);
                    GameObject gateObj = BuildGateObject(spot.Id, ground, gateTex);
                    _gates.Add(new GateNode { Spot = spot, Ground = ground, GateObject = gateObj });
                }
            }
        }

        public void TickGates(Vector3 playerPos, Camera camera, bool playerDead)
        {
            ReachableGate = null;
            float nearest = float.MaxValue;
            for (int i = 0; i < _gates.Count; i++)
            {
                GateNode gate = _gates[i];
                if (gate.GateObject != null && camera != null)
                {
                    SpriteRenderer sr = gate.GateObject.GetComponent<SpriteRenderer>();
                    if (sr != null)
                    {
                        gate.GateObject.transform.rotation = camera.transform.rotation;
                    }
                }

                Vector3 flat = gate.Ground - playerPos;
                flat.y = 0f;
                float dist = flat.magnitude;
                if (!playerDead && dist <= GateInteractReach && Mathf.Abs(gate.Ground.y - playerPos.y) <= 2.2f && dist < nearest)
                {
                    nearest = dist;
                    ReachableGate = gate;
                }
            }
        }

        /// <summary>코어 인접 6면 군계를 읽어 최종 보스방을 생성하고 전투를 시작한다.</summary>
        public void BeginCoreBoss(BiomeKind[] sixAdjacentBiomes, int seed, Transform parent)
        {
            EndArena();
            _parent = parent;
            EnsureMaterials();
            Encounter = new CoreBossEncounter(sixAdjacentBiomes, seed);
            BuildArena(sixAdjacentBiomes);
        }

        public void TickArena(float deltaTime, Camera camera, Vector3 playerPos, bool playerDead, Action onHitPlayer)
        {
            if (Encounter == null || _arenaRoot == null)
            {
                return;
            }

            Vector3 rel = playerPos - ArenaOrigin;
            var localPos = new CombatVector(rel.x, rel.z);
            Encounter.Tick(deltaTime, localPos);
            SyncArenaVisuals(camera);
            SyncHazards();

            if (camera != null)
            {
                Vector3 camPos = ArenaOrigin + new Vector3(0f, 15.5f, -15.5f);
                camera.transform.position = camPos;
                camera.transform.LookAt(ArenaOrigin + new Vector3(0f, 0.5f, 0f), Vector3.up);
                camera.orthographic = false;
                camera.fieldOfView = 36f;
            }

            if (!playerDead && Encounter.TryHitPlayer(1, localPos, 0.35f))
            {
                onHitPlayer?.Invoke();
            }
        }

        public bool TryDamageHeart(Vector3 attackWorldPoint, float hitRadius, int damage)
        {
            if (Encounter == null || !Encounter.IsHeartVulnerable)
            {
                return false;
            }

            Vector3 rel = attackWorldPoint - ArenaOrigin;
            float dist = new CombatVector(rel.x, rel.z).Length;
            if (dist > CoreBossEncounter.HeartRadius + hitRadius)
            {
                return false;
            }

            return Encounter.TryDamageHeart(damage);
        }

        public Vector3 ClampPlayerToArena(Vector3 worldPos)
        {
            float lim = CoreBossEncounter.ArenaHalfExtent - 0.6f;
            Vector3 rel = worldPos - ArenaOrigin;
            return new Vector3(
                ArenaOrigin.x + Mathf.Clamp(rel.x, -lim, lim),
                ArenaOrigin.y,
                ArenaOrigin.z + Mathf.Clamp(rel.z, -lim, lim));
        }

        public void DrawHud()
        {
            if (Encounter == null || Encounter.IsDefeated)
            {
                return;
            }

            BossHud.Draw("여섯잎 심장", Encounter.Health.Current, Encounter.Health.Max, Encounter.IsHeartVulnerable, Encounter.SixBiomes, Encounter.ActiveFaceIndex);
        }

        public void ClearGates()
        {
            for (int i = 0; i < _gates.Count; i++)
            {
                if (_gates[i].GateObject != null)
                {
                    UnityEngine.Object.Destroy(_gates[i].GateObject);
                }
            }

            _gates.Clear();
            ReachableGate = null;
        }

        public void EndArena()
        {
            ClearHazards();
            if (_arenaRoot != null)
            {
                UnityEngine.Object.Destroy(_arenaRoot.gameObject);
                _arenaRoot = null;
            }

            _heartObject = null;
            _heartSprite = null;
            Encounter = null;
        }

        private GameObject BuildGateObject(string id, Vector3 ground, Texture2D gateTex)
        {
            if (gateTex != null)
            {
                gateTex.filterMode = FilterMode.Point;
                var go = new GameObject($"CoreGate_{id}");
                go.transform.SetParent(_parent, false);
                go.transform.position = ground + (Vector3.up * 0.1f);
                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = Sprite.Create(gateTex, new Rect(0f, 0f, gateTex.width, gateTex.height), new Vector2(0.5f, 0.08f), 24f);
                sr.sortingOrder = GroundSorting.GroundLayer + 6;
                return go;
            }

            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = $"CoreGate_{id}";
            UnityEngine.Object.Destroy(cube.GetComponent<Collider>());
            cube.transform.SetParent(_parent, false);
            cube.transform.position = ground + (Vector3.up * 1.1f);
            cube.transform.localScale = new Vector3(1.6f, 2.2f, 0.45f);
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Standard");
            var mat = new Material(shader);
            mat.SetColor("_BaseColor", new Color(1.0f, 0.86f, 0.34f, 1f));
            cube.GetComponent<Renderer>().sharedMaterial = mat;
            return cube;
        }

        private void BuildArena(BiomeKind[] sixBiomes)
        {
            _arenaRoot = new GameObject("CoreBossArena").transform;
            _arenaRoot.SetParent(_parent, false);
            _arenaRoot.position = ArenaOrigin;

            Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            float full = CoreBossEncounter.ArenaHalfExtent * 2f;

            // 바닥
            CreateArenaCube("Floor", new Vector3(0f, -0.5f, 0f), new Vector3(full, 1f, full), new Color(0.24f, 0.23f, 0.30f), lit);
            // 4면 낮은 벽
            CreateArenaCube("WallN", new Vector3(0f, 0.7f, CoreBossEncounter.ArenaHalfExtent + 0.5f), new Vector3(full + 1f, 1.8f, 1f), new Color(0.32f, 0.30f, 0.38f), lit);
            CreateArenaCube("WallS", new Vector3(0f, 0.7f, -CoreBossEncounter.ArenaHalfExtent - 0.5f), new Vector3(full + 1f, 1.8f, 1f), new Color(0.32f, 0.30f, 0.38f), lit);
            CreateArenaCube("WallE", new Vector3(CoreBossEncounter.ArenaHalfExtent + 0.5f, 0.7f, 0f), new Vector3(1f, 1.8f, full + 1f), new Color(0.32f, 0.30f, 0.38f), lit);
            CreateArenaCube("WallW", new Vector3(-CoreBossEncounter.ArenaHalfExtent - 0.5f, 0.7f, 0f), new Vector3(1f, 1.8f, full + 1f), new Color(0.32f, 0.30f, 0.38f), lit);

            // 6면 군계 껍질 판 큐브
            Vector3[] plateOffsets =
            {
                new(1.5f, 1.3f, 0f), new(-1.5f, 1.3f, 0f),
                new(0f, 1.3f, 1.5f), new(0f, 1.3f, -1.5f),
                new(0f, 2.6f, 0f), new(0f, 0.2f, 0f),
            };
            for (int i = 0; i < 6; i++)
            {
                _shellPlates[i] = CreateArenaCube($"ShellPlate_{i}", plateOffsets[i], new Vector3(1.1f, 1.1f, 0.3f), BiomePalette.AccentOf(sixBiomes[i]), lit);
            }

            // 중앙 심장(도트 시트 우선, 없으면 발광 큐브)
            Texture2D heartSheet = Resources.Load<Texture2D>("Bosses/core_heart");
            if (heartSheet != null && heartSheet.width >= 128 && heartSheet.height >= 64)
            {
                heartSheet.filterMode = FilterMode.Point;
                int w = heartSheet.width / 2;
                _heartFrames = new[]
                {
                    Sprite.Create(heartSheet, new Rect(0f, 0f, w, heartSheet.height), new Vector2(0.5f, 0.25f), 24f),
                    Sprite.Create(heartSheet, new Rect(w, 0f, w, heartSheet.height), new Vector2(0.5f, 0.25f), 24f),
                };
                _heartObject = new GameObject("CoreHeartSprite");
                _heartObject.transform.SetParent(_arenaRoot, false);
                _heartObject.transform.localPosition = new Vector3(0f, 1.1f, 0f);
                _heartSprite = _heartObject.AddComponent<SpriteRenderer>();
                _heartSprite.sprite = _heartFrames[0];
                _heartSprite.sortingOrder = GroundSorting.GroundLayer + 10;
            }
            else
            {
                _heartObject = CreateArenaCube("CoreHeartCube", new Vector3(0f, 1.3f, 0f), new Vector3(1.2f, 1.2f, 1.2f), new Color(1f, 0.80f, 0.30f), lit);
            }
        }

        private void SyncArenaVisuals(Camera camera)
        {
            bool exposed = Encounter.IsHeartVulnerable;
            if (_heartObject != null)
            {
                float y = exposed ? 0.55f : 1.45f;
                _heartObject.transform.localPosition = new Vector3(0f, y, 0f);
                if (_heartSprite != null && _heartFrames != null)
                {
                    _heartSprite.sprite = exposed ? _heartFrames[1] : _heartFrames[0];
                    _heartSprite.color = Encounter.HitFlashRemaining > 0f ? new Color(1f, 0.35f, 0.35f) : Color.white;
                    if (camera != null)
                    {
                        _heartObject.transform.rotation = camera.transform.rotation;
                    }
                }
            }

            float openScale = exposed ? 2.6f : 1.55f;
            Vector3[] dirs =
            {
                Vector3.right, Vector3.left, Vector3.forward, Vector3.back, Vector3.up, Vector3.down,
            };
            for (int i = 0; i < 6; i++)
            {
                if (_shellPlates[i] == null)
                {
                    continue;
                }

                float dist = i == Encounter.ActiveFaceIndex ? openScale + 0.5f : openScale;
                Vector3 basePos = new Vector3(0f, 1.35f, 0f) + (dirs[i] * dist);
                _shellPlates[i].transform.localPosition = basePos;
                _shellPlates[i].transform.localScale = i == Encounter.ActiveFaceIndex
                    ? new Vector3(1.35f, 1.35f, 0.35f)
                    : i == Encounter.PreviewFaceIndex
                        ? new Vector3(1.2f, 1.2f, 0.32f)
                        : new Vector3(1.0f, 1.0f, 0.28f);
            }
        }

        private void SyncHazards()
        {
            ClearHazards();
            IReadOnlyList<BossHazardShape> hazards = Encounter.ActiveHazards;
            bool active = Encounter.Phase == CoreBossPhase.Active;
            for (int i = 0; i < hazards.Count; i++)
            {
                BossHazardShape h = hazards[i];
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.name = $"CoreHazard_{i}";
                UnityEngine.Object.Destroy(cube.GetComponent<Collider>());
                cube.transform.SetParent(_arenaRoot, false);
                cube.GetComponent<Renderer>().sharedMaterial = h.IsFakePreview ? _fakeMat : active ? _activeMat : _telegraphMat;

                Vector3 localPos = new(h.Center.X, 0.08f, h.Center.Z);
                cube.transform.localPosition = localPos;
                if (h.Kind == BossHazardKind.Band)
                {
                    cube.transform.localRotation = Quaternion.LookRotation(new Vector3(h.Direction.X, 0f, h.Direction.Z), Vector3.up);
                    cube.transform.localScale = new Vector3(h.HalfWidthOrInnerRadius * 2f, 0.1f, h.LengthOrOuterRadius * 2f);
                }
                else
                {
                    float d = h.LengthOrOuterRadius * 2f;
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

        private GameObject CreateArenaCube(string name, Vector3 localPos, Vector3 scale, Color color, Shader shader)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            UnityEngine.Object.Destroy(cube.GetComponent<Collider>());
            cube.transform.SetParent(_arenaRoot, false);
            cube.transform.localPosition = localPos;
            cube.transform.localScale = scale;
            var mat = new Material(shader);
            mat.SetColor("_BaseColor", color);
            mat.color = color;
            cube.GetComponent<Renderer>().sharedMaterial = mat;
            return cube;
        }

        private void EnsureMaterials()
        {
            if (_telegraphMat != null)
            {
                return;
            }

            Shader shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Standard");
            _telegraphMat = new Material(shader);
            _telegraphMat.SetColor("_BaseColor", new Color(1.0f, 0.82f, 0.22f, 0.65f));
            _activeMat = new Material(shader);
            _activeMat.SetColor("_BaseColor", new Color(0.96f, 0.22f, 0.20f, 0.90f));
            _fakeMat = new Material(shader);
            _fakeMat.SetColor("_BaseColor", new Color(0.65f, 0.82f, 0.96f, 0.45f));
        }
    }
}
