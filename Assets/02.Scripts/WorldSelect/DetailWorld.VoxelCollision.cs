using System;
using System.Collections.Generic;
using CUBE.Shared;
using CUBE.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace CUBE.WorldSelect
{
    /// <summary>복셀 월드의 충돌 메시와 걷기 좌표계 판정.</summary>
    public sealed partial class DetailWorld
    {
        // ---- 복셀 충돌(복셀 2차): 렌더와 같은 고체 판정·담당 면 규칙으로 만든 노출면 메시 충돌. 절단 기둥은 화면 전용이라 여기서는 쓰지 않는다. ----

        private readonly Dictionary<Vector3Int, GameObject> _voxelCollision = new();
        private readonly List<Vector3Int> _voxelCollisionQueue = new();
        private readonly List<Vector3> _voxelColVerts = new();
        private readonly List<int> _voxelColTris = new();
        private readonly List<VoxelQuad> _voxelColQuads = new();
        private Func<int, int, int, bool> _voxelColSolidFn;
        private Func<int, int, int, VoxelFaceDirection, int> _voxelColKeyFn;
        private bool[] _voxelColRaw;
        private ushort[] _voxelColSkin;
        private readonly List<VoxelQuad> _voxelColFineQuads = new();
        private Func<int, int, int, int> _voxelColSkinFn;
        private Func<int, int, int, VoxelFaceDirection, int> _voxelColFineKeyFn;
        private Int3 _voxelColMin;
        private bool _voxelCollisionStarted;

        /// <summary>복셀 충돌 구획이 모두 만들어졌는가(꺼져 있으면 항상 true).</summary>
        public bool VoxelCollisionReady => !VoxelWorldSettings.Enabled || (_voxelCollisionStarted && !VoxelCollisionPendingNear());

        // 스트리밍 중에는 창 가장자리에서 계속 새 구획이 대기열에 들어온다. 대기열이 하나라도 남았다고 걷기를 멈추면 구획 경계를 넘을 때마다 멈춘다(2026-12-19 확인).
        // 그래서 플레이어(초점) 둘레 두 구획 안에 아직 안 만든 구획이 있을 때만 "준비 안 됨"으로 본다. 창이 아직 새 초점을 따라오지 못했을 때도 준비 안 됨이다.
        private bool VoxelCollisionPendingNear()
        {
            if (!VoxelWorldSettings.Streaming || !VoxelWorldSettings.HasFocus)
            {
                return _voxelCollisionQueue.Count > 0;
            }

            Vector3 f = VoxelWorldSettings.Focus;
            var chunk = new Vector3Int(Mathf.FloorToInt(f.x / VoxelChunkCells), Mathf.FloorToInt(f.y / VoxelChunkCells), Mathf.FloorToInt(f.z / VoxelChunkCells));
            if (_voxelWindowChunk != chunk || _voxelWindowVersion != VoxelWorldSettings.Version)
            {
                return true;
            }

            float limit = 2f * VoxelChunkCells;
            if (!VoxelWindowHasChunkNear(f, limit))
            {
                return true; // 초점 둘레에 요청된 구획이 하나도 없으면 충돌이 없는 것이지 준비된 것이 아니다(큐브를 뚫고 떨어지던 원인, 2026-12-19).
            }

            for (int i = 0; i < _voxelCollisionQueue.Count; i++)
            {
                if (VoxelChunkDistance(_voxelCollisionQueue[i], f) < limit * limit)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 플레이어(초점) 둘레 두 구획 안의 복셀 화면 메시가 모두 만들어졌는가(꺼져 있으면 항상 true).
        /// 충돌만 준비되고 메시가 아직이면 투명한 바닥 위에 선 채 허공에 뜬 것처럼 보인다(2026-12-19 디렉터 신고). 도착 로딩이 이것도 기다린다.
        /// </summary>
        public bool VoxelNearVisualReady
        {
            get
            {
                if (!VoxelWorldSettings.Enabled)
                {
                    return true;
                }

                if (!VoxelWorldSettings.Streaming || !VoxelWorldSettings.HasFocus)
                {
                    return _voxelQueue.Count == 0;
                }

                Vector3 f = VoxelWorldSettings.Focus;
                var chunk = new Vector3Int(Mathf.FloorToInt(f.x / VoxelChunkCells), Mathf.FloorToInt(f.y / VoxelChunkCells), Mathf.FloorToInt(f.z / VoxelChunkCells));
                if (_voxelWindowChunk != chunk || _voxelWindowVersion != VoxelWorldSettings.Version)
                {
                    return false;
                }

                float limit = 2f * VoxelChunkCells;
                if (!VoxelWindowHasChunkNear(f, limit))
                {
                    return false;
                }

                for (int i = 0; i < _voxelQueue.Count; i++)
                {
                    if (VoxelChunkDistance(_voxelQueue[i], f) < limit * limit)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        // 창이 요청한 구획(만들었거나 대기 중) 가운데 초점에서 limit 안에 드는 것이 하나라도 있는가.
        private bool VoxelWindowHasChunkNear(Vector3 focus, float limit)
        {
            foreach (Vector3Int key in _voxelRequested)
            {
                if (VoxelChunkDistance(key, focus) < limit * limit)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>복셀 충돌 구획 수(진단용).</summary>
        public int VoxelCollisionChunkCount => _voxelCollision.Count;

        // 이 기존 열 구획의 렌더·충돌을 복셀 월드가 대신하는가.
        private bool VoxelCoversChunk(Vector2Int key)
        {
            return VoxelHides(key);
        }

        private void ClearVoxelCollision()
        {
            foreach (GameObject go in _voxelCollision.Values)
            {
                if (go == null)
                {
                    continue;
                }

                MeshCollider collider = go.GetComponent<MeshCollider>();
                if (collider != null && collider.sharedMesh != null)
                {
                    UnityEngine.Object.Destroy(collider.sharedMesh);
                }

                UnityEngine.Object.Destroy(go);
            }

            _voxelCollision.Clear();
            _voxelCollisionStarted = false;
        }

        private void QueueVoxelCollisionAll()
        {
            VoxelRegion region = ActiveVoxelRegion;
            for (int x = region.Min.X / VoxelChunkCells; x <= region.Max.X / VoxelChunkCells; x++)
            {
                for (int y = region.Min.Y / VoxelChunkCells; y <= region.Max.Y / VoxelChunkCells; y++)
                {
                    for (int z = region.Min.Z / VoxelChunkCells; z <= region.Max.Z / VoxelChunkCells; z++)
                    {
                        _voxelCollisionQueue.Add(new Vector3Int(x, y, z));
                    }
                }
            }

            _voxelCollisionStarted = true;
        }

        private void ProcessVoxelCollisionQueue(float maxMilliseconds)
        {
            if (_voxelCollisionQueue.Count == 0)
            {
                return;
            }

            long deadline = System.Diagnostics.Stopwatch.GetTimestamp()
                + (long)(maxMilliseconds * System.Diagnostics.Stopwatch.Frequency / 1000f);
            bool any = false;
            while (_voxelCollisionQueue.Count > 0)
            {
                Vector3Int key = _voxelCollisionQueue[0];
                if (!AdvanceVoxelRaw(key, deadline))
                {
                    break; // 고체 판정이 아직 덜 끝났다: 다음 틱이 이어서 한다
                }

                _voxelCollisionQueue.RemoveAt(0);
                any |= BuildVoxelCollisionChunk(key);
                if (System.Diagnostics.Stopwatch.GetTimestamp() >= deadline)
                {
                    break;
                }
            }

            if (any)
            {
                Physics.SyncTransforms();
            }
        }

        private bool VoxelColCachedSolid(int x, int y, int z)
        {
            int i = x - _voxelColMin.X;
            int j = y - _voxelColMin.Y;
            int k = z - _voxelColMin.Z;
            if ((uint)i >= VoxelCacheSide || (uint)j >= VoxelCacheSide || (uint)k >= VoxelCacheSide)
            {
                return _surface.IsSolidWorldCell(new Int3(x, y, z));
            }

            return _voxelColRaw[(((i * VoxelCacheSide) + j) * VoxelCacheSide) + k];
        }

        // 충돌 캐시의 세분화 칸 하위칸 비트(없으면 -1). 절단 기둥은 화면 전용이라 여기서는 적용하지 않는다.
        private int VoxelColSkinAt(int x, int y, int z)
        {
            if (_voxelColSkin == null)
            {
                return -1;
            }

            int i = x - _voxelColMin.X;
            int j = y - _voxelColMin.Y;
            int k = z - _voxelColMin.Z;
            if ((uint)i >= VoxelCacheSide || (uint)j >= VoxelCacheSide || (uint)k >= VoxelCacheSide)
            {
                return -1;
            }

            ushort v = _voxelColSkin[(((i * VoxelCacheSide) + j) * VoxelCacheSide) + k];
            return v == 0 ? -1 : v & 0xFF;
        }

        // 충돌 하위칸 면: 큰 칸 충돌과 같이 담당 면이면 0.
        private int VoxelColFineKey(int fx, int fy, int fz, VoxelFaceDirection direction)
        {
            return VoxelRegion.OwnerNormal(new Int3(fx >> 1, fy >> 1, fz >> 1), _voxelKeyWorld).Equals(_voxelKeyMine) ? 0 : -1;
        }

        private bool BuildVoxelCollisionChunk(Vector3Int key)
        {
            VoxelRegion region = ActiveVoxelRegion;
            int minX = key.x * VoxelChunkCells;
            int minY = key.y * VoxelChunkCells;
            int minZ = key.z * VoxelChunkCells;
            int x0 = Mathf.Max(minX, region.Min.X);
            int y0 = Mathf.Max(minY, region.Min.Y);
            int z0 = Mathf.Max(minZ, region.Min.Z);
            int x1 = Mathf.Min(minX + VoxelChunkCells - 1, region.Max.X);
            int y1 = Mathf.Min(minY + VoxelChunkCells - 1, region.Max.Y);
            int z1 = Mathf.Min(minZ + VoxelChunkCells - 1, region.Max.Z);
            if (x1 < x0 || y1 < y0 || z1 < z0)
            {
                return false;
            }

            bool[] raw = EnsureVoxelRaw(key, out ushort[] skinRaw);
            if (raw == null)
            {
                return false;
            }

            _voxelColMin = new Int3(minX - 1, minY - 1, minZ - 1);
            _voxelColRaw = raw;
            _voxelColSkin = skinRaw;

            _voxelColQuads.Clear();
            _voxelKeyWorld = _surface.CoarseWidthInCells;
            _voxelKeyMine = _surface.FaceNormal;
            _voxelColSolidFn ??= VoxelColCachedSolid;
            _voxelColKeyFn ??= VoxelColKey;
            _voxelColSkinFn ??= VoxelColSkinAt;
            _voxelColFineKeyFn ??= VoxelColFineKey;
            _voxelColFineQuads.Clear();
            VoxelSkinMesher.Mesh(_voxelColSolidFn, _voxelColSkinFn, _voxelColKeyFn, _voxelColFineKeyFn, new Int3(x0, y0, z0), new Int3(x1 - x0 + 1, y1 - y0 + 1, z1 - z0 + 1), _voxelColQuads, _voxelColFineQuads);
            _voxelColVerts.Clear();
            _voxelColTris.Clear();
            float offset = (_voxelKeyWorld - 1) * 0.5f;
            for (int q = 0; q < _voxelColQuads.Count; q++)
            {
                AddVoxelCollisionQuad(_voxelColQuads[q], offset, 1f);
            }

            for (int q = 0; q < _voxelColFineQuads.Count; q++)
            {
                AddVoxelCollisionQuad(_voxelColFineQuads[q], offset, 0.5f);
            }

            if (_voxelColTris.Count == 0)
            {
                return false;
            }

            if (_collisionRoot == null)
            {
                _collisionRoot = new GameObject("Collision").transform;
                _collisionRoot.SetParent(_root, false);
                _collisionRoot.localRotation = Quaternion.Inverse(_viewRotation);
            }

            var go = new GameObject($"VoxelChunk Collision {key.x},{key.y},{key.z}") { layer = CollisionLayer };
            go.transform.SetParent(_collisionRoot, false);
            var mesh = new Mesh { name = "VoxelCollision", indexFormat = IndexFormat.UInt32 };
            mesh.SetVertices(_voxelColVerts);
            mesh.SetTriangles(_voxelColTris, 0);
            MeshCollider collider = go.AddComponent<MeshCollider>();
            collider.cookingOptions = MeshColliderCookingOptions.CookForFasterSimulation | MeshColliderCookingOptions.UseFastMidphase;
            collider.sharedMesh = mesh;
            _voxelCollision[key] = go;
            return true;
        }

        // 충돌은 색 구분이 필요 없다: 담당 면이면 0, 아니면 -1. 같은 방향의 이웃 노출면이 모두 한 사각형으로 합쳐진다.
        private int VoxelColKey(int x, int y, int z, VoxelFaceDirection direction)
        {
            return VoxelRegion.OwnerNormal(new Int3(x, y, z), _voxelKeyWorld).Equals(_voxelKeyMine) ? 0 : -1;
        }

        // 병합한 직사각형 하나 = 충돌 사각형 하나. 바깥(공기 쪽)을 보도록 감는다.
        private void AddVoxelCollisionQuad(VoxelQuad face, float offset, float unit)
        {
            Int3 n = VoxelFaceMesher.Normal(face.Direction);
            var normal = new Vector3(n.X, n.Y, n.Z);
            Vector3 a = n.X != 0 ? Vector3.up : Vector3.right;
            Vector3 b = n.Z != 0 ? Vector3.up : Vector3.forward;
            if (n.Y != 0)
            {
                a = Vector3.right;
                b = Vector3.forward;
            }

            float shift = (0.5f * unit) - 0.5f - offset;
            Vector3 center = new Vector3((face.Cell.X * unit) + shift, (face.Cell.Y * unit) + shift, (face.Cell.Z * unit) + shift)
                + (a * ((face.Width - 1) * 0.5f * unit)) + (b * ((face.Height - 1) * 0.5f * unit)) + (normal * (0.5f * unit));
            Vector3 ha = a * (face.Width * 0.5f * unit);
            Vector3 hb = b * (face.Height * 0.5f * unit);
            int start = _voxelColVerts.Count;
            _voxelColVerts.Add(center - ha - hb);
            _voxelColVerts.Add(center + ha - hb);
            _voxelColVerts.Add(center + ha + hb);
            _voxelColVerts.Add(center - ha + hb);
            bool flip = Vector3.Dot(Vector3.Cross(a, b), normal) > 0f; // 유니티 앞면은 시계 방향: 바깥 법선 = -cross(v1-v0, v2-v0)
            if (!flip)
            {
                _voxelColTris.Add(start);
                _voxelColTris.Add(start + 2);
                _voxelColTris.Add(start + 1);
                _voxelColTris.Add(start);
                _voxelColTris.Add(start + 3);
                _voxelColTris.Add(start + 2);
            }
            else
            {
                _voxelColTris.Add(start);
                _voxelColTris.Add(start + 1);
                _voxelColTris.Add(start + 2);
                _voxelColTris.Add(start);
                _voxelColTris.Add(start + 2);
                _voxelColTris.Add(start + 3);
            }
        }

        /// <summary>물리(정규) 위치의 둥근 몸체 바깥 법선(큐브 좌표). 선형 좌표계에서만 쓴다.</summary>
        public Vector3 BodyNormalAt(Vector3 canonical)
        {
            SurfaceVector3 n = _surface.BodyNormalAt(new SurfaceVector3(canonical.x / BlockSize, canonical.y / BlockSize, canonical.z / BlockSize));
            return new Vector3(n.X, n.Y, n.Z).normalized;
        }

        /// <summary>물리(정규) 위치를 담당하는 바깥 면의 법선(큐브 좌표). 선형 좌표계에서만 쓴다.</summary>
        public Int3 OwnerAt(Vector3 canonical)
        {
            return _surface.ChartOwner(new SurfaceVector3(canonical.x / BlockSize, canonical.y / BlockSize, canonical.z / BlockSize));
        }

        /// <summary>선형 좌표계가 켜져 있는가.</summary>
        public bool LinearChart => _surface.LinearChart;

        /// <summary>플레이어 면 좌표(세밀한 블록)를 알려 준다. 복셀 단면 기둥 위치에 쓴다.</summary>
        internal void SetVoxelPlayer(float u, float v)
        {
            _voxelPlayerU = u;
            _voxelPlayerV = v;
            _voxelPlayerValid = true;
        }
    }
}
