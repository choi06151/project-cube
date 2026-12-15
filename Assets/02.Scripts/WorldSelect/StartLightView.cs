using System;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 시작 빛 표시: 월드 칸의 보이는 면 땅이 은은하게 빛난다. 지형 메시를 한 번 더 그리고
    /// 셰이더가 그 칸 안만 남기므로, 층을 돌려도 빛은 제자리에 있다(PRD §1 3항).
    /// 어느 칸인지는 <see cref="StartLight"/> 가 정하고 이 클래스는 그리기만 한다.
    /// </summary>
    public sealed class StartLightView : IDisposable
    {
        // PROVISIONAL(확정 아님): 밝기의 가운데값·숨쉬는 폭·주기(초).
        private const float Strength = 0.1f;
        private const float Pulse = 0.04f;
        private const float PeriodSeconds = 2.4f;

        // PROVISIONAL(확정 아님): 흰 빛은 구름과 구분되지 않아 따뜻한 색을 쓴다.
        private static readonly Color GlowColor = new Color(1f, 0.82f, 0.25f);

        // 빛 칸 중심에서 이 거리 안의 슬롯만 다시 그린다. 회전 중에 지나가는 슬롯까지 들어온다.
        private const float DrawRadius = 1.3f;

        // CloudShell 은 Transparent+10(3010). 그 뒤에 그린다.
        private const int AboveCloudQueue = 3020;

        private readonly Material _material;
        private readonly Transform[] _slots;
        private readonly Mesh[] _meshes = new Mesh[CubePlacement.SlotCount];
        private readonly MeshRenderer[] _renderers = new MeshRenderer[CubePlacement.SlotCount];
        private readonly int[] _materialCounts = new int[CubePlacement.SlotCount];
        private bool _active = true;

        // PROVISIONAL(확정 아님): 오로라 = 시작 칸 네 변에 세운 노란 빛 커튼(슬롯 한 변 = 1). 시트는 틈 빛줄기(seam-veil)를 재사용한다.
        private static readonly Color AuraColor = new Color(1f, 0.78f, 0.22f);
        // 격자(SeamVeilView)와 완전히 같은 자리·깊이·높이: 슬롯 틈 가운데 선 위의 판이다. 그 자리의 흰 격자는 지우고 이 노란 판이 대신한다.
        private static readonly float AuraHalf = SeamVeilView.MaskHalf;
        private const float AuraBottom = 0.5f - SeamVeilView.Depth;
        private const float AuraTop = 0.5f + SeamVeilView.Rise;
        // PROVISIONAL(확정 아님): 노란 색조는 흰 빛(격자 0.55)보다 어둡게 읽혀서 시작 자리가 눈에 띄도록 높게 둔다.
        private const float AuraIntensity = 2.6f; // 2026-12-15 디렉터 요청: 1.7 → 2.6
        private const int SheetColumns = 4;
        private const int SheetRows = 6;
        private const int SheetFrames = 24;
        private const float SheetFps = 12f;

        private readonly Material _auraMaterial;
        private readonly Mesh _auraMesh;
        private readonly GameObject _aura;
        private Int3 _auraCell;
        private Vector3 _auraNormal;
        private bool _auraBuilt;

        public StartLightView(Transform[] slots, CubeTerrainRenderer terrain)
        {
            _auraMaterial = new Material(Resources.Load<Shader>("StartLight/StartLightGlow"))
            {
                mainTexture = Resources.Load<Texture2D>("StartLight/seam-veil"),
                mainTextureScale = new Vector2(1f / SheetColumns, 1f / SheetRows),
            };
            _auraMaterial.SetColor("_Tint", AuraColor);
            _auraMaterial.SetFloat("_Intensity", AuraIntensity);
            _auraMaterial.SetFloat("_Rim", 1f); // 오로라는 바닥 쪽이 옅어져 테두리 선에서 솟는다.
            // 날씨 구름(CloudShell, Transparent+10)보다 나중에 그려 구름이 덮인 지역에서도 시작 위치 오라가 보이게 한다.
            _auraMaterial.renderQueue = AboveCloudQueue;
            _auraMesh = new Mesh { name = "StartAura" };
            _aura = new GameObject("StartAura");
            _aura.AddComponent<MeshFilter>().sharedMesh = _auraMesh;
            _aura.AddComponent<MeshRenderer>().sharedMaterial = _auraMaterial;

            _slots = slots;
            _material = new Material(Resources.Load<Shader>("StartLight/StartGroundGlow"));
            _material.SetColor("_Color", GlowColor);
            _material.renderQueue = AboveCloudQueue;
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                var child = new GameObject("StartGroundGlow");
                child.transform.SetParent(slots[id], false);
                _meshes[id] = terrain.MeshOf(id);
                child.AddComponent<MeshFilter>().sharedMesh = _meshes[id];
                _renderers[id] = child.AddComponent<MeshRenderer>();
                _renderers[id].enabled = false;
            }
        }

        public void SetActive(bool active)
        {
            _active = active;
            _aura.SetActive(active);
            if (!active)
            {
                foreach (MeshRenderer renderer in _renderers)
                {
                    renderer.enabled = false;
                }
            }
        }

        /// <summary>시작 위치 표시가 아직 없을 때: 빛과 오로라를 모두 끈다(마우스가 슬롯에 올라오면 <see cref="Show"/> 가 다시 켠다).</summary>
        public void Clear()
        {
            _aura.SetActive(false);
            foreach (MeshRenderer renderer in _renderers)
            {
                renderer.enabled = false;
            }
        }

        /// <summary>빛 칸의 위치를 셰이더에 알리고 밝기를 갱신한다.</summary>
        /// <param name="cell">빛이 있는 월드 칸.</param>
        /// <param name="cellCenter">그 칸 중심의 화면 월드 좌표.</param>
        /// <param name="normal">빛나는 면의 방향(마우스가 올라온 면).</param>
        public void Show(Int3 cell, Vector3 cellCenter, Vector3 normal)
        {
            if (!_active)
            {
                return;
            }

            _aura.SetActive(true);
            _material.SetVector("_Center", cellCenter);
            _material.SetVector("_Normal", normal);

            // 오로라는 월드에 고정: 칸 중심에 놓는다(메시가 이미 월드 축·면 방향에 맞춰져 있다). 칸이 바뀌면(새 게임) 메시를 다시 만든다.
            if (!_auraBuilt || _auraCell.X != cell.X || _auraCell.Y != cell.Y || _auraCell.Z != cell.Z || _auraNormal != normal)
            {
                BuildAuraMesh(cell, normal);
                _auraBuilt = true;
            }

            _aura.transform.SetPositionAndRotation(cellCenter, Quaternion.identity);
            int frame = (int)(Time.time * SheetFps) % SheetFrames;
            _auraMaterial.mainTextureOffset = new Vector2(
                (frame % SheetColumns) / (float)SheetColumns,
                1f - (((frame / SheetColumns) + 1) / (float)SheetRows));
            _material.SetFloat("_Strength", Strength + (Pulse * Mathf.Sin(Time.time * 2f * Mathf.PI / PeriodSeconds)));

            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                bool near = (_slots[id].position - cellCenter).sqrMagnitude < DrawRadius * DrawRadius;
                _renderers[id].enabled = near;
                if (near)
                {
                    MatchSubMeshes(id);
                }
            }
        }

        /// <summary>시작 칸에서 빛나는 면의 방향: 위 > 앞 -Z > 앞 -X 순으로 보이는 면을 고른다.</summary>
        public static Vector3 FaceOf(Int3 cell)
        {
            if (cell.Y == CubePlacement.AxisLength - 1)
            {
                return Vector3.up;
            }

            return cell.Z == 0 ? Vector3.back : Vector3.left;
        }

        private static Vector3 AuraPoint(int a, float va, int b, float vb, int c, float vc)
        {
            Vector3 point = Vector3.zero;
            point[a] = va;
            point[b] = vb;
            point[c] = vc;
            return point;
        }

        // 격자(SeamVeilView.BuildSlot)와 같은 규칙으로 칸 테두리에 판을 세운다: 이웃 칸이 있는 변에만, 큐브 모서리 쪽 끝은 같은 길이로 줄여서.
        // 월드 축에 맞춘 좌표(칸 중심이 원점)라 오브젝트는 회전하지 않는다.
        private void BuildAuraMesh(Int3 cell, Vector3 normal)
        {
            var position = new[] { cell.X, cell.Y, cell.Z };
            int a = normal.x != 0f ? 0 : (normal.y != 0f ? 1 : 2);
            float faceSign = normal[a] > 0f ? 1f : -1f;
            int last = CubePlacement.AxisLength - 1;
            float halfGap = AuraHalf - 0.5f;

            var vertices = new System.Collections.Generic.List<Vector3>();
            var uvs = new System.Collections.Generic.List<Vector2>();
            var triangles = new System.Collections.Generic.List<int>();
            for (int b = 0; b < 3; b++)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    int neighbour = position[b] + side;
                    if (b == a || neighbour < 0 || neighbour > last)
                    {
                        continue;
                    }

                    int c = 3 - a - b;
                    float from = position[c] > 0 ? -0.5f - halfGap : -0.5f + SeamVeilView.EdgeInset;
                    float to = position[c] < last ? 0.5f + halfGap : 0.5f - SeamVeilView.EdgeInset;
                    float across = side * AuraHalf;
                    float bottom = faceSign * AuraBottom;
                    float top = faceSign * AuraTop;

                    int first = vertices.Count;
                    vertices.Add(AuraPoint(a, bottom, b, across, c, from));
                    vertices.Add(AuraPoint(a, top, b, across, c, from));
                    vertices.Add(AuraPoint(a, top, b, across, c, to));
                    vertices.Add(AuraPoint(a, bottom, b, across, c, to));
                    uvs.Add(new Vector2(0f, 0f));
                    uvs.Add(new Vector2(0f, 1f));
                    uvs.Add(new Vector2(1f, 1f));
                    uvs.Add(new Vector2(1f, 0f));
                    triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
                }
            }

            _auraMesh.Clear();
            _auraMesh.SetVertices(vertices);
            _auraMesh.SetUVs(0, uvs);
            _auraMesh.SetTriangles(triangles, 0);
            _auraMesh.RecalculateBounds();
            _auraCell = cell;
            _auraNormal = normal;
        }

        public void Dispose()
        {
            UnityEngine.Object.Destroy(_aura);
            UnityEngine.Object.Destroy(_auraMesh);
            UnityEngine.Object.Destroy(_auraMaterial);
            if (_material != null)
            {
                UnityEngine.Object.Destroy(_material);
            }
        }

        // 지형 메시의 서브메시 수는 시드마다 다르다. 수가 바뀔 때만 재질 배열을 새로 만든다.
        private void MatchSubMeshes(int id)
        {
            int count = _meshes[id].subMeshCount;
            if (_materialCounts[id] == count)
            {
                return;
            }

            var materials = new Material[count];
            for (int i = 0; i < count; i++)
            {
                materials[i] = _material;
            }

            _renderers[id].sharedMaterials = materials;
            _materialCounts[id] = count;
        }
    }
}
