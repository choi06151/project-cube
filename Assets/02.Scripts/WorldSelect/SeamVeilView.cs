using System;
using System.Collections.Generic;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 슬롯 사이 틈 깊은 곳에서 올라오는 흰 빛기둥. 지형 모양을 따라 선이 그려지지 않도록 지형을 읽지 않고
    /// 높이가 일정한 곧은 판을 세운다. 슬롯의 자식이라 층을 돌리면 함께 움직이고,
    /// 코너·모서리 조각은 돌려도 같은 종류라 다시 만들 필요가 없다.
    /// 시트는 tools/pixelfx/seam-veil.js 를 내보낸 것이다.
    /// </summary>
    public sealed class SeamVeilView : IDisposable
    {
        // PROVISIONAL(확정 아님): 상자 겉에서 아래로 박는 깊이와 위로 올라오는 높이, 큐브 모서리 쪽 끝을 줄이는 길이(슬롯 한 변 = 1).
        // Depth·Rise 는 시작 오라(StartLightView)가 같은 높이로 맞추려고 함께 쓴다.
        internal const float Depth = 0.3f;
        internal const float Rise = 0.06f;
        internal const float EdgeInset = 0.08f;

        /// <summary>격자 판이 서 있는 틈 가운데까지의 거리(슬롯 한 변 = 1, 슬롯 중심 기준). 시작 오라도 같은 선을 쓴다.</summary>
        internal static readonly float MaskHalf = 0.5f + ((CubeRig.AssembledSpacing - 1f) * 0.5f);

        // PROVISIONAL(확정 아님): 격자 빛의 세기(1 = 시트 그대로).
        // 2026-12-13 큐브 전체 화면 3차: 0.55 → 0.25(틈 빛이 지형 위 테이프처럼 보여 낮춤).
        private const float Strength = 0.45f; // 2026-12-15 디렉터 요청: 0.25 → 0.45(더 또렷하게)

        // 매 프레임 불리는 설정이라 속성 이름을 미리 번호로 바꿔 둔다.
        private static readonly int MaskCenterId = Shader.PropertyToID("_MaskCenter");
        private static readonly int MaskNormalId = Shader.PropertyToID("_MaskNormal");
        private static readonly int MaskHalfId = Shader.PropertyToID("_MaskHalf");

        // 시트 배치는 pixelfx 내보내기 JSON(meta.pixelfx)과 같아야 한다.
        private const int Columns = 4;
        private const int Rows = 6;
        private const int FrameCount = 24;
        private const float FramesPerSecond = 12f;

        private readonly Material _material;
        private readonly Mesh[] _meshes = new Mesh[CubePlacement.SlotCount];
        private readonly MeshRenderer[] _renderers = new MeshRenderer[CubePlacement.SlotCount];

        public SeamVeilView(Transform[] slots)
        {
            var shader = Resources.Load<Shader>("StartLight/StartLightGlow");
            _material = new Material(shader) { mainTexture = Resources.Load<Texture2D>("StartLight/seam-veil") };
            _material.mainTextureScale = new Vector2(1f / Columns, 1f / Rows);
            _material.SetFloat("_Intensity", Strength);
            _material.SetFloat("_Cover", Strength);
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                _meshes[id] = BuildSlot(id);
                var child = new GameObject("SeamVeil");
                child.transform.SetParent(slots[id], false);
                child.AddComponent<MeshFilter>().sharedMesh = _meshes[id];
                _renderers[id] = child.AddComponent<MeshRenderer>();
                _renderers[id].sharedMaterial = _material;
            }
        }

        /// <summary>
        /// 시작 칸 테두리 자리의 흰 빛을 지운다(그 자리는 노란 시작 오라가 같은 모양으로 대신한다).
        /// 슬롯 단위로 숨기면 이웃 슬롯이 같은 자리에 세운 판이 남으므로 셰이더가 화면에서 지운다.
        /// </summary>
        /// <param name="cellCenter">시작 칸 중심의 월드 좌표.</param>
        /// <param name="faceNormal">시작 칸이 빛나는 면의 방향.</param>
        public void SetStartCell(Vector3 cellCenter, Vector3 faceNormal)
        {
            _material.SetVector(MaskCenterId, cellCenter);
            _material.SetVector(MaskNormalId, faceNormal);
            _material.SetFloat(MaskHalfId, MaskHalf);
        }

        /// <summary>시작 칸 테두리를 켜 두지 않는다(벌려 보기·확대 중 등).</summary>
        public void ClearStartCell()
        {
            _material.SetFloat(MaskHalfId, 0f);
        }

        /// <summary>시트 프레임을 넘긴다.</summary>
        public void Tick()
        {
            int frame = (int)(Time.time * FramesPerSecond) % FrameCount;
            _material.mainTextureOffset = new Vector2(
                (frame % Columns) / (float)Columns,
                1f - (((frame / Columns) + 1) / (float)Rows));
        }

        public void Dispose()
        {
            foreach (Mesh mesh in _meshes)
            {
                UnityEngine.Object.Destroy(mesh);
            }

            UnityEngine.Object.Destroy(_material);
        }

        private static Vector3 Point(int a, float va, int b, float vb, int c, float vc)
        {
            Vector3 point = Vector3.zero;
            point[a] = va;
            point[b] = vb;
            point[c] = vc;
            return point;
        }

        // 슬롯의 바깥면마다, 이웃 슬롯이 있는 가장자리의 틈 가운데에 판 하나를 세운다.
        private static Mesh BuildSlot(int slotId)
        {
            Int3 origin = CubePlacement.OriginalPositionOf(slotId);
            var position = new[] { origin.X, origin.Y, origin.Z };
            int last = CubePlacement.AxisLength - 1;
            float halfGap = MaskHalf - 0.5f;

            var vertices = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();
            for (int a = 0; a < 3; a++)
            {
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    if (position[a] != (sign > 0 ? last : 0))
                    {
                        continue;
                    }

                    for (int b = 0; b < 3; b++)
                    {
                        for (int side = -1; side <= 1; side += 2)
                        {
                            int neighbour = position[b] + side;
                            if (b == a || neighbour < 0 || neighbour > last)
                            {
                                continue;
                            }

                            // 이웃 쪽 끝은 틈 가운데까지 늘려 교차점을 잇고, 큐브 모서리 쪽 끝은 깎인 겉껍질 밖으로 나가지 않게 줄인다.
                            int c = 3 - a - b;
                            float from = position[c] > 0 ? -0.5f - halfGap : -0.5f + EdgeInset;
                            float to = position[c] < last ? 0.5f + halfGap : 0.5f - EdgeInset;
                            float across = side * (0.5f + halfGap);
                            float bottom = sign * (0.5f - Depth);
                            float top = sign * (0.5f + Rise);

                            int first = vertices.Count;
                            vertices.Add(Point(a, bottom, b, across, c, from));
                            vertices.Add(Point(a, top, b, across, c, from));
                            vertices.Add(Point(a, top, b, across, c, to));
                            vertices.Add(Point(a, bottom, b, across, c, to));
                            uvs.Add(new Vector2(0f, 0f));
                            uvs.Add(new Vector2(0f, 1f));
                            uvs.Add(new Vector2(1f, 1f));
                            uvs.Add(new Vector2(1f, 0f));
                            triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
                        }
                    }
                }
            }

            var mesh = new Mesh { name = $"SeamVeil {slotId}" };
            mesh.SetVertices(vertices);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
