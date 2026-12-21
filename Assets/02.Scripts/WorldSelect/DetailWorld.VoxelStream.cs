using System;
using System.Collections.Generic;
using CUBE.Shared;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>복셀 월드의 구획 스트리밍: 플레이어 둘레 창, 생성 대기열, 고체 판정 캐시, 단면 갱신.</summary>
    public sealed partial class DetailWorld
    {
        // 지형 면 없이 소품만 담아 만든 옛 구획(복셀이 지형을 그린다). 이 구획은 렌더러를 켜 둔다.
        private readonly HashSet<Vector2Int> _voxelPropsOnlyChunks = new();

        private int _voxelRectVersion = -1;
        private VoxelRegion _voxelEffective;

        // 이 면 월드가 실제로 만드는 영역: 시험 영역을 이 면의 구획 경계로 넓힌 직육면체(칸).
        private VoxelRegion ActiveVoxelRegion
        {
            get
            {
                EnsureVoxelRect();
                return _voxelEffective;
            }
        }

        private int _voxelRectU0;
        private int _voxelRectU1;
        private int _voxelRectV0;
        private int _voxelRectV1;

        // 복셀 영역을 이 면의 (u, v) 사각형으로 바꿔 둔다. 높이는 보지 않는다: 모서리 둥근 띠 열의 높이는 면 평면에 투영한 값이라
        // 큐브 칸 위치로 되돌리면 엉뚱한 곳이 된다(2026-12-18 확인). 사각형 안의 열은 높이와 상관없이 새 방식이 대신 그린다.
        private void EnsureVoxelRect()
        {
            if (_voxelRectVersion == VoxelWorldSettings.Version)
            {
                return;
            }

            _voxelRectVersion = VoxelWorldSettings.Version;
            VoxelRegion region = VoxelWorldSettings.Region;
            int minU = int.MaxValue;
            int maxU = int.MinValue;
            int minV = int.MaxValue;
            int maxV = int.MinValue;
            for (int i = 0; i < 8; i++)
            {
                var corner = new Int3(
                    (i & 1) == 0 ? region.Min.X : region.Max.X,
                    (i & 2) == 0 ? region.Min.Y : region.Max.Y,
                    (i & 4) == 0 ? region.Min.Z : region.Max.Z);
                Int3 face = _surface.WorldCellToFaceCell(corner);
                minU = Mathf.Min(minU, face.X);
                maxU = Mathf.Max(maxU, face.X);
                minV = Mathf.Min(minV, face.Z);
                maxV = Mathf.Max(maxV, face.Z);
            }

            // 기존 열 구획(ChunkSize 격자)을 일부만 덮으면 같은 자리에 옛 열 충돌·렌더와 복셀이 겹쳐 걷기가 막힌다. 구획 경계로 넓혀 한 구획은 한쪽만 맡게 한다.
            int width = _surface.Width;
            _voxelRectU0 = Mathf.Max(0, minU * Refine / ChunkSize * ChunkSize);
            _voxelRectU1 = Mathf.Min(width - 1, ((((maxU + 1) * Refine) + ChunkSize - 1) / ChunkSize * ChunkSize) - 1);
            _voxelRectV0 = Mathf.Max(0, minV * Refine / ChunkSize * ChunkSize);
            _voxelRectV1 = Mathf.Min(width - 1, ((((maxV + 1) * Refine) + ChunkSize - 1) / ChunkSize * ChunkSize) - 1);
            int lowH = int.MaxValue;
            int highH = int.MinValue;
            for (int i = 0; i < 8; i++)
            {
                var corner = new Int3(
                    (i & 1) == 0 ? region.Min.X : region.Max.X,
                    (i & 2) == 0 ? region.Min.Y : region.Max.Y,
                    (i & 4) == 0 ? region.Min.Z : region.Max.Z);
                int h = _surface.WorldCellToFaceCell(corner).Y;
                lowH = Mathf.Min(lowH, h);
                highH = Mathf.Max(highH, h);
            }

            Int3 a = _surface.FaceCellToWorldCell(new Int3(_voxelRectU0 / Refine, lowH, _voxelRectV0 / Refine));
            Int3 b = _surface.FaceCellToWorldCell(new Int3(_voxelRectU1 / Refine, highH, _voxelRectV1 / Refine));
            int top = _surface.CoarseWidthInCells - 1;
            // 스트리밍(전체 월드)은 상자 밖으로 솟은 능선·산도 만든다(MaxProtrusion 칸까지).
            int lo = VoxelWorldSettings.Streaming ? -_surface.Terrain.MaxProtrusion : 0;
            int hi = VoxelWorldSettings.Streaming ? top + _surface.Terrain.MaxProtrusion : top;
            _voxelEffective = new VoxelRegion(
                new Int3(Mathf.Clamp(Mathf.Min(a.X, b.X), lo, hi), Mathf.Clamp(Mathf.Min(a.Y, b.Y), lo, hi), Mathf.Clamp(Mathf.Min(a.Z, b.Z), lo, hi)),
                new Int3(Mathf.Clamp(Mathf.Max(a.X, b.X), lo, hi), Mathf.Clamp(Mathf.Max(a.Y, b.Y), lo, hi), Mathf.Clamp(Mathf.Max(a.Z, b.Z), lo, hi)));
        }

        // 구획의 모든 열이 복셀 사각형 안이고, 영역이 이 면의 지표를 실제로 지나가면 기존 메시를 숨긴다(걸치면 숨기지 않는다: 구멍보다 겹침이 낫다).
        private bool VoxelHides(Vector2Int key)
        {
            if (!VoxelWorldSettings.Enabled)
            {
                return false;
            }

            EnsureVoxelRect();
            int u0 = key.x * ChunkSize;
            int v0 = key.y * ChunkSize;
            return u0 >= _voxelRectU0 && u0 + ChunkSize - 1 <= _voxelRectU1 && v0 >= _voxelRectV0 && v0 + ChunkSize - 1 <= _voxelRectV1
                && VoxelRegionTouchesSurface();
        }

        // 사각형이 이 면 위에 있더라도 영역의 높이 범위가 이 면의 지표를 포함하지 않으면(반대편·깊은 곳) 숨기지 않는다.
        private bool VoxelRegionTouchesSurface()
        {
            VoxelRegion region = VoxelWorldSettings.Region;
            int top = _surface.CoarseWidthInCells - 1;
            int lowH = int.MaxValue;
            int highH = int.MinValue;
            for (int i = 0; i < 8; i++)
            {
                var corner = new Int3(
                    (i & 1) == 0 ? region.Min.X : region.Max.X,
                    (i & 2) == 0 ? region.Min.Y : region.Max.Y,
                    (i & 4) == 0 ? region.Min.Z : region.Max.Z);
                int h = _surface.WorldCellToFaceCell(corner).Y;
                lowH = Mathf.Min(lowH, h);
                highH = Mathf.Max(highH, h);
            }

            // 지표(큰 칸 높이 top - 최대 기복 ~ top)가 영역 높이 범위와 겹치는가.
            return highH >= top - _surface.Terrain.MaxRelief - 2;
        }

        // 굴 안이면 머리 위를 자르는 기둥을 정한다(원점은 걸을 때마다 흔들리지 않게 격자에 붙인다). 바뀐 곳과 닿는 구획만 다시 만든다.
        private void UpdateVoxelCut()
        {
            VoxelCutColumn desired = null;
            if (VoxelWorldSettings.CutEnabled && _cutaway != null && _voxelPlayerValid)
            {
                int cu = Mathf.FloorToInt(_voxelPlayerU / Refine);
                int cv = Mathf.FloorToInt(_voxelPlayerV / Refine);
                cu = (cu / VoxelCutSnap) * VoxelCutSnap;
                cv = (cv / VoxelCutSnap) * VoxelCutSnap;
                int ch = Mathf.Max(0, _cutaway.Feet / Refine);
                Int3 origin = _surface.FaceCellToWorldCell(new Int3(cu, ch, cv));
                Vector3 toCamera = VoxelDirectionToCamera();
                desired = new VoxelCutColumn(origin, _faceFrame.Up, VoxelCutRadius, VoxelCutHeadroom, toCamera.x, toCamera.y, toCamera.z);
            }

            if (desired == null && _voxelCut == null)
            {
                return;
            }

            if (desired != null && _voxelCut != null && desired.SameAs(_voxelCut))
            {
                return;
            }

            VoxelCutColumn old = _voxelCut;
            _voxelCut = desired;
            MarkCutChunks(old);
            MarkCutChunks(desired);
        }

        // 플레이어에서 카메라 쪽으로 향하는 큐브 좌표 방향. 걸을 때마다 단면이 바뀌지 않게 0.1 단위로 맞춘다. 카메라가 없으면 면의 위쪽.
        private Vector3 VoxelDirectionToCamera()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                return ToVector(_faceFrame.Up);
            }

            Vector3 cube = Quaternion.Inverse(_viewRotation) * (-camera.transform.forward);
            return new Vector3(Mathf.Round(cube.x * 10f) / 10f, Mathf.Round(cube.y * 10f) / 10f, Mathf.Round(cube.z * 10f) / 10f);
        }

        private float _voxelPlayerU;
        private float _voxelPlayerV;
        private bool _voxelPlayerValid;

        private void MarkCutChunks(VoxelCutColumn cut)
        {
            if (cut == null)
            {
                return;
            }

            cut.GetBounds(VoxelCutReach, out Int3 min, out Int3 max);
            VoxelRegion region = ActiveVoxelRegion;
            for (int x = Mathf.Max(min.X, region.Min.X) / VoxelChunkCells; x <= Mathf.Min(max.X, region.Max.X) / VoxelChunkCells; x++)
            {
                for (int y = Mathf.Max(min.Y, region.Min.Y) / VoxelChunkCells; y <= Mathf.Min(max.Y, region.Max.Y) / VoxelChunkCells; y++)
                {
                    for (int z = Mathf.Max(min.Z, region.Min.Z) / VoxelChunkCells; z <= Mathf.Min(max.Z, region.Max.Z) / VoxelChunkCells; z++)
                    {
                        QueueVoxel(new Vector3Int(x, y, z));
                    }
                }
            }
        }

        private void ProcessVoxelQueue(float maxMilliseconds)
        {
            long deadline = System.Diagnostics.Stopwatch.GetTimestamp()
                + (long)(maxMilliseconds * System.Diagnostics.Stopwatch.Frequency / 1000f);
            while (_voxelQueue.Count > 0)
            {
                Vector3Int key = _voxelQueue[0];
                if (!AdvanceVoxelRaw(key, deadline))
                {
                    break; // 고체 판정이 아직 덜 끝났다: 다음 틱이 이어서 한다
                }

                _voxelQueue.RemoveAt(0);
                _voxelQueued.Remove(key);
                BuildVoxelChunk(key);
                if (System.Diagnostics.Stopwatch.GetTimestamp() >= deadline)
                {
                    break;
                }
            }
        }

        // ---- 원본 고체 캐시(구획당 18^3): 렌더와 충돌이 같은 판정 결과를 한 번만 계산해 나눠 쓴다. 절단 기둥은 렌더 복사본에만 적용한다. ----
        private readonly Dictionary<Vector3Int, bool[]> _voxelRaw = new();
        private readonly Dictionary<Vector3Int, ushort[]> _voxelSkinRaw = new();
        private readonly Stack<ushort[]> _voxelSkinPool = new();
        private readonly ushort[] _voxelSkinWork = new ushort[VoxelCacheSide * VoxelCacheSide * VoxelCacheSide];
        private readonly List<VoxelQuad> _voxelFineQuads = new();
        private Func<int, int, int, int> _voxelSkinFn;
        private Func<int, int, int, VoxelFaceDirection, int> _voxelFineKeyFn;
        private readonly HashSet<Vector3Int> _voxelUniform = new();
        private readonly Stack<bool[]> _voxelRawPool = new();
        private readonly HashSet<Vector3Int> _voxelRequested = new();
        private readonly List<Vector3Int> _voxelStale = new();
        private readonly List<Int3> _voxelSelect = new();
        private readonly HashSet<Vector3Int> _voxelKeep = new();
        private Vector3Int? _voxelWindowChunk;
        private int _voxelWindowVersion = -1;

        // 한 구획의 고체 판정은 5832칸이라 한 번에 하면 수십 ms 가 걸린다. 층(i) 단위로 나눠 시간 한도 안에서 이어 한다(2026-12-19).
        private sealed class VoxelRawJob
        {
            public bool[] Raw;
            public ushort[] Skin;
            public int NextLayer;
            public bool AnySolid;
            public bool AnyAir;
        }

        private readonly Dictionary<Vector3Int, VoxelRawJob> _voxelRawJobs = new();

        // 구획의 고체 판정(원본 캐시)을 deadline(Stopwatch 틱)까지 진행한다. 끝났으면(또는 이미 끝나 있으면) true. 호출마다 최소 한 층은 진행한다.
        private bool AdvanceVoxelRaw(Vector3Int key, long deadline)
        {
            if (_voxelRaw.ContainsKey(key) || _voxelUniform.Contains(key))
            {
                return true;
            }

            if (!_voxelRawJobs.TryGetValue(key, out VoxelRawJob job))
            {
                job = new VoxelRawJob { Raw = _voxelRawPool.Count > 0 ? _voxelRawPool.Pop() : new bool[VoxelCacheSide * VoxelCacheSide * VoxelCacheSide] };
                _voxelRawJobs[key] = job;
            }

            int ox = (key.x * VoxelChunkCells) - 1;
            int oy = (key.y * VoxelChunkCells) - 1;
            int oz = (key.z * VoxelChunkCells) - 1;
            bool useSkin = VoxelWorldSettings.SkinEnabled && _surface.SkinRefined;
            while (job.NextLayer < VoxelCacheSide)
            {
                int i = job.NextLayer;
                for (int j = 0; j < VoxelCacheSide; j++)
                {
                    for (int k = 0; k < VoxelCacheSide; k++)
                    {
                        var cell = new Int3(ox + i, oy + j, oz + k);
                        int index = (((i * VoxelCacheSide) + j) * VoxelCacheSide) + k;
                        bool solid = _surface.IsSolidWorldCell(cell);
                        job.Raw[index] = solid;
                        job.AnySolid |= solid;
                        job.AnyAir |= !solid;
                        if (useSkin && _surface.TrySkin(cell, out int mask))
                        {
                            if (job.Skin == null)
                            {
                                job.Skin = _voxelSkinPool.Count > 0 ? _voxelSkinPool.Pop() : new ushort[VoxelCacheSide * VoxelCacheSide * VoxelCacheSide];
                                Array.Clear(job.Skin, 0, job.Skin.Length);
                            }

                            job.Skin[index] = (ushort)(0x100 | mask);
                        }
                    }
                }

                job.NextLayer++;
                if (job.NextLayer < VoxelCacheSide && System.Diagnostics.Stopwatch.GetTimestamp() >= deadline)
                {
                    return false;
                }
            }

            _voxelRawJobs.Remove(key);
            if (job.Skin != null)
            {
                _voxelSkinRaw[key] = job.Skin;
            }

            if ((!job.AnySolid || !job.AnyAir) && job.Skin == null)
            {
                _voxelUniform.Add(key);
                _voxelRawPool.Push(job.Raw);
                return true;
            }

            _voxelRaw[key] = job.Raw;
            return true;
        }

        // skin: 이 구획(둘레 1칸 포함)의 세분화 칸 하위칸 비트(0 = 세분화 아님, 0x100 | 비트). 세분화 칸이 없으면 null.
        // 판정이 덜 끝났으면 한 번에 끝까지 한다(대기열 밖 호출용).
        private bool[] EnsureVoxelRaw(Vector3Int key, out ushort[] skin)
        {
            AdvanceVoxelRaw(key, long.MaxValue);
            _voxelSkinRaw.TryGetValue(key, out skin);
            return _voxelRaw.TryGetValue(key, out bool[] cached) ? cached : null;
        }

        // 렌더 캐시(_voxelSolid, 구획 _voxelCacheMin 기준)에서 절단 기둥이 자르는 칸을 뺀다.
        private void ApplyVoxelCutToCache()
        {
            if (_voxelCut == null)
            {
                return;
            }

            _voxelCut.GetBounds(VoxelCutReach, out Int3 cmin, out Int3 cmax);
            if (cmax.X < _voxelCacheMin.X || cmin.X > _voxelCacheMin.X + VoxelCacheSide - 1
                || cmax.Y < _voxelCacheMin.Y || cmin.Y > _voxelCacheMin.Y + VoxelCacheSide - 1
                || cmax.Z < _voxelCacheMin.Z || cmin.Z > _voxelCacheMin.Z + VoxelCacheSide - 1)
            {
                return;
            }

            for (int i = 0; i < VoxelCacheSide; i++)
            {
                for (int j = 0; j < VoxelCacheSide; j++)
                {
                    for (int k = 0; k < VoxelCacheSide; k++)
                    {
                        int index = (((i * VoxelCacheSide) + j) * VoxelCacheSide) + k;
                        if ((_voxelSolid[index] || _voxelSkinWork[index] != 0) && _voxelCut.Contains(new Int3(_voxelCacheMin.X + i, _voxelCacheMin.Y + j, _voxelCacheMin.Z + k)))
                        {
                            _voxelSolid[index] = false;
                            _voxelSkinWork[index] = 0;
                        }
                    }
                }
            }
        }

        // 스트리밍: 플레이어(큐브 칸 좌표) 둘레 구획을 가까운 순서로 요청하고, 멀어진 구획의 메시·충돌·캐시를 해제한다. 구획 경계를 넘을 때만 다시 계산한다.
        private void UpdateVoxelWindow()
        {
            if (!VoxelWorldSettings.Streaming || !VoxelWorldSettings.HasFocus)
            {
                return;
            }

            Vector3 f = VoxelWorldSettings.Focus;
            var chunk = new Vector3Int(Mathf.FloorToInt(f.x / VoxelChunkCells), Mathf.FloorToInt(f.y / VoxelChunkCells), Mathf.FloorToInt(f.z / VoxelChunkCells));
            if (_voxelWindowChunk == chunk && _voxelWindowVersion == VoxelWorldSettings.Version)
            {
                return;
            }

            _voxelDbgWindows++;
            _voxelWindowChunk = chunk;
            _voxelWindowVersion = VoxelWorldSettings.Version;
            int world = _surface.CoarseWidthInCells;
            float radius = VoxelWorldSettings.RadiusCells;
            _voxelCollisionStarted = true;

            _voxelKeep.Clear();
            _voxelSelect.Clear();
            VoxelStreamWindow.Select(f.x, f.y, f.z, radius + VoxelChunkCells, VoxelChunkCells, world, _surface.FaceNormal, _voxelSelect, _surface.Terrain.MaxProtrusion);
            foreach (Int3 k in _voxelSelect)
            {
                _voxelKeep.Add(new Vector3Int(k.X, k.Y, k.Z));
            }

            _voxelStale.Clear();
            foreach (Vector3Int key in _voxelRequested)
            {
                if (!_voxelKeep.Contains(key))
                {
                    _voxelStale.Add(key);
                }
            }

            foreach (Vector3Int key in _voxelStale)
            {
                ReleaseVoxelChunk(key);
            }

            _voxelSelect.Clear();
            VoxelStreamWindow.Select(f.x, f.y, f.z, radius, VoxelChunkCells, world, _surface.FaceNormal, _voxelSelect, _surface.Terrain.MaxProtrusion);
            foreach (Int3 k in _voxelSelect)
            {
                var key = new Vector3Int(k.X, k.Y, k.Z);
                if (_voxelRequested.Add(key))
                {
                    _voxelQueue.Add(key);
                    _voxelQueued.Add(key);
                    _voxelCollisionQueue.Add(key);
                }
            }

            // 새 초점 기준 가까운 순서로 다시 정렬한다(구획 경계를 넘을 때만 하므로 비교자 할당은 드물다).
            Comparison<Vector3Int> byDistance = (a, b) => VoxelChunkDistance(a, f).CompareTo(VoxelChunkDistance(b, f));
            _voxelQueue.Sort(byDistance);
            _voxelCollisionQueue.Sort(byDistance);
        }

        private static float VoxelChunkDistance(Vector3Int key, Vector3 focus)
        {
            float dx = ((key.x + 0.5f) * VoxelChunkCells) - focus.x;
            float dy = ((key.y + 0.5f) * VoxelChunkCells) - focus.y;
            float dz = ((key.z + 0.5f) * VoxelChunkCells) - focus.z;
            return (dx * dx) + (dy * dy) + (dz * dz);
        }

        // 구획 하나의 렌더 메시·충돌·원본 캐시를 모두 해제하고 요청 목록에서 뺀다.
        private void ReleaseVoxelChunk(Vector3Int key)
        {
            _voxelDbgReleases++;
            _voxelRequested.Remove(key);
            _voxelStats.Remove(key);
            if (_voxelQueued.Remove(key))
            {
                _voxelQueue.Remove(key);
            }

            _voxelCollisionQueue.Remove(key);
            if (_voxelChunks.TryGetValue(key, out GameObject render))
            {
                DestroyVoxelChunk(render);
                _voxelChunks.Remove(key);
            }

            if (_voxelCollision.TryGetValue(key, out GameObject collision))
            {
                if (collision != null)
                {
                    MeshCollider collider = collision.GetComponent<MeshCollider>();
                    if (collider != null && collider.sharedMesh != null)
                    {
                        UnityEngine.Object.Destroy(collider.sharedMesh);
                    }

                    UnityEngine.Object.Destroy(collision);
                }

                _voxelCollision.Remove(key);
            }

            if (_voxelRawJobs.TryGetValue(key, out VoxelRawJob job))
            {
                _voxelRawJobs.Remove(key);
                _voxelRawPool.Push(job.Raw);
                if (job.Skin != null)
                {
                    _voxelSkinPool.Push(job.Skin);
                }
            }

            if (_voxelRaw.TryGetValue(key, out bool[] raw))
            {
                _voxelRaw.Remove(key);
                _voxelRawPool.Push(raw);
            }

            if (_voxelSkinRaw.TryGetValue(key, out ushort[] skinRaw))
            {
                _voxelSkinRaw.Remove(key);
                _voxelSkinPool.Push(skinRaw);
            }

            _voxelUniform.Remove(key);
        }

        private bool VoxelCachedSolid(int x, int y, int z)
        {
            int i = x - _voxelCacheMin.X;
            int j = y - _voxelCacheMin.Y;
            int k = z - _voxelCacheMin.Z;
            if ((uint)i >= VoxelCacheSide || (uint)j >= VoxelCacheSide || (uint)k >= VoxelCacheSide)
            {
                return VoxelQuerySolid(x, y, z);
            }

            return _voxelSolid[(((i * VoxelCacheSide) + j) * VoxelCacheSide) + k];
        }

        // 화면용 고체 판정: 원본 지형에서 절단 기둥이 자른 칸을 뺀다. 충돌에는 쓰지 않는다.
        private bool VoxelQuerySolid(int x, int y, int z)
        {
            var cell = new Int3(x, y, z);
            if (_voxelCut != null && _voxelCut.Contains(cell))
            {
                return false;
            }

            return _surface.IsSolidWorldCell(cell);
        }

        private readonly Dictionary<Vector3Int, int> _voxelBuildCounts = new();
        private int _voxelDbgResets;
        private int _voxelDbgWindows;
        private int _voxelDbgReleases;

        /// <summary>진단: 복셀 대기열 상태 문자열.</summary>
        public string VoxelQueueState()
        {
            return $"voxelQ={_voxelQueue.Count} colQ={_voxelCollisionQueue.Count} started={_voxelCollisionStarted} covers={VoxelHides(new Vector2Int(0, 0))} face={_surface.FaceNormal}";
        }

        /// <summary>진단: (초기화 횟수, 창 재계산 횟수, 구획 해제 횟수).</summary>
        public (int Resets, int Windows, int Releases) VoxelCounters()
        {
            return (_voxelDbgResets, _voxelDbgWindows, _voxelDbgReleases);
        }

        /// <summary>진단: 같은 구획이 가장 많이 다시 만들어진 횟수와 그 구획.</summary>
        public (int Count, Vector3Int Key) VoxelMostRebuilt()
        {
            int best = 0;
            Vector3Int bestKey = default;
            foreach (KeyValuePair<Vector3Int, int> pair in _voxelBuildCounts)
            {
                if (pair.Value > best)
                {
                    best = pair.Value;
                    bestKey = pair.Key;
                }
            }

            return (best, bestKey);
        }
    }
}
