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
        private const float Strength = 0.42f;
        private const float Pulse = 0.12f;
        private const float PeriodSeconds = 2.4f;

        // 빛 칸 중심에서 이 거리 안의 슬롯만 다시 그린다. 회전 중에 지나가는 슬롯까지 들어온다.
        private const float DrawRadius = 1.3f;

        private readonly Material _material;
        private readonly Transform[] _slots;
        private readonly Mesh[] _meshes = new Mesh[CubePlacement.SlotCount];
        private readonly MeshRenderer[] _renderers = new MeshRenderer[CubePlacement.SlotCount];
        private readonly int[] _materialCounts = new int[CubePlacement.SlotCount];
        private bool _active = true;

        public StartLightView(Transform[] slots, CubeTerrainRenderer terrain)
        {
            _slots = slots;
            _material = new Material(Resources.Load<Shader>("StartLight/StartGroundGlow"));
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
            if (!active)
            {
                foreach (MeshRenderer renderer in _renderers)
                {
                    renderer.enabled = false;
                }
            }
        }

        /// <summary>빛 칸의 위치를 셰이더에 알리고 밝기를 갱신한다.</summary>
        /// <param name="cell">빛이 있는 월드 칸.</param>
        /// <param name="cellCenter">그 칸 중심의 화면 월드 좌표.</param>
        public void Show(Int3 cell, Vector3 cellCenter)
        {
            if (!_active)
            {
                return;
            }

            // 위 > 앞 -Z > 앞 -X 순으로 보이는 면을 고른다.
            Vector3 normal;
            if (cell.Y == CubePlacement.AxisLength - 1)
            {
                normal = Vector3.up;
            }
            else if (cell.Z == 0)
            {
                normal = Vector3.back;
            }
            else
            {
                normal = Vector3.left;
            }

            _material.SetVector("_Center", cellCenter);
            _material.SetVector("_Normal", normal);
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

        public void Dispose()
        {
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
