using System;
using System.Collections.Generic;
using CUBE.Shared;
using CUBE.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 3차원 복셀 지형 PoC(2026-12-18, 시험 구현). 면과 무관한 큐브 칸(월드 칸) 고체·공기 판정(<see cref="DetailSurface.IsSolidWorldCell"/>)을
    /// 16칸 구획으로 읽어 노출면만 메시로 만든다(<see cref="VoxelFaceMesher"/>). 모든 정점이 같은 칸 격자 위라 면 모서리·높이 차에서 틈이 생길 수 없다.
    /// 기존 열 단위 메시는 지우지 않고 해당 구획의 렌더러만 끈다(<see cref="VoxelPocSettings"/> 를 끄면 되돌아온다). 충돌 메시는 건드리지 않는다.
    /// 칸 하나의 담당 면은 하나(<see cref="VoxelRegion.OwnerNormal"/>)라 면마다 월드가 자기 칸만 그린다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        // PROVISIONAL(확정 아님): 시험 수치.
        private const int PocChunkCells = 16;
        private const int PocCutRadius = 7;
        private const int PocCutHeadroom = 3;
        private const int PocCutReach = 64;
        private const int PocCutSnap = 3;
        private const int PocCaveMinDepth = 2;
        private const int PocCacheSide = PocChunkCells + 2;

        private readonly Dictionary<Vector3Int, GameObject> _pocChunks = new();
        private readonly List<Vector3Int> _pocQueue = new();
        private readonly HashSet<Vector3Int> _pocQueued = new();
        private readonly MeshBuilder _pocBuilder = new(ExtendedPaletteCount);
        private readonly List<VoxelQuad> _pocQuads = new();
        private Func<int, int, int, bool> _pocSolidFn;
        private Func<int, int, int, VoxelFaceDirection, int> _pocKeyFn;
        private int _pocKeyWorld;
        private int _pocKeyEdge;
        private Int3 _pocKeyMine;
        private bool _pocKeyPerBiome;
        private readonly List<int> _pocUsed = new();
        private readonly bool[] _pocSolid = new bool[PocCacheSide * PocCacheSide * PocCacheSide];
        private int _pocVersion = -1;
        private VoxelCutColumn _pocCut;
        private Int3 _pocCacheMin;
        private readonly Dictionary<Vector3Int, (int Faces, int Vertices, int Triangles)> _pocStats = new();
        private int _pocFaceCount;
        private int _pocVertexCount;
        private int _pocTriangleCount;
        private double _pocBuildMilliseconds;
        private int _pocBuiltChunks;

        /// <summary>PoC 가 만든 구획 수·면·정점·삼각형·누적 생성 시간(진단·비교표용).</summary>
        public (int Chunks, int Faces, int Vertices, int Triangles, double BuildMilliseconds, int Built, int Queued) PocDiagnostics()
        {
            int faces = 0;
            int vertices = 0;
            int triangles = 0;
            foreach ((int f, int v, int t) in _pocStats.Values)
            {
                faces += f;
                vertices += v;
                triangles += t;
            }

            return (_pocChunks.Count, faces, vertices, triangles, _pocBuildMilliseconds, _pocBuiltChunks, _pocQueue.Count);
        }

        /// <summary>PoC 영역 안의 구획이 모두 만들어졌는가.</summary>
        public bool PocIdle => _pocQueue.Count == 0;

        // 스트리밍 때마다 부른다. 꺼져 있고 만든 것도 없으면 아무 일도 하지 않는다.
        private void TickVoxelPoc(float maxMilliseconds)
        {
            if (_pocVersion != VoxelPocSettings.Version)
            {
                ResetVoxelPoc();
            }

            if (!VoxelPocSettings.Enabled)
            {
                return;
            }

            UpdatePocWindow();
            UpdatePocCut();
            ProcessPocCollisionQueue(maxMilliseconds > 0f ? maxMilliseconds : 8f);
            ProcessPocQueue(maxMilliseconds > 0f ? maxMilliseconds : 8f);
        }

        /// <summary>설정이 바뀐 것을 지금 이 월드에 적용한다(좌표계 전환·기존 구획 다시 만들기). 이미 적용했으면 아무 일도 하지 않는다.</summary>
        internal void ApplyVoxelPocSettings()
        {
            if (_pocVersion != VoxelPocSettings.Version)
            {
                ResetVoxelPoc();
            }
        }

        // 켜진 동안 면 좌표를 큐브 칸 선형 공간으로 읽는다(렌더·충돌·플레이어가 한 공간). 끄면 기존 둥근 펼침으로 돌아간다.
        // 좌표 규칙이 바뀌므로 기존 구획 메시·충돌을 모두 다시 만든다.
        private void ApplyChartMode()
        {
            bool linear = VoxelPocSettings.Enabled;
            if (_surface.LinearChart == linear)
            {
                return;
            }

            _surface.LinearChart = linear;
            foreach (Vector2Int key in new List<Vector2Int>(_signatures.Keys))
            {
                _signatures[key] = -1;
            }

            ClearCollision();
        }

        private void ResetVoxelPoc()
        {
            _pocDbgResets++;
            _pocVersion = VoxelPocSettings.Version;
            ApplyChartMode();
            foreach (GameObject chunk in _pocChunks.Values)
            {
                DestroyPocChunk(chunk);
            }

            ClearPocCollision();
            _pocCollisionQueue.Clear();

            _pocChunks.Clear();
            _pocQueue.Clear();
            _pocQueued.Clear();
            _pocRequested.Clear();
            _pocStats.Clear();
            foreach (bool[] raw in _pocRaw.Values)
            {
                _pocRawPool.Push(raw);
            }

            _pocRaw.Clear();
            foreach (ushort[] skinRaw in _pocSkinRaw.Values)
            {
                _pocSkinPool.Push(skinRaw);
            }

            _pocSkinRaw.Clear();
            foreach (PocRawJob job in _pocRawJobs.Values)
            {
                _pocRawPool.Push(job.Raw);
                if (job.Skin != null)
                {
                    _pocSkinPool.Push(job.Skin);
                }
            }

            _pocRawJobs.Clear();
            _pocUniform.Clear();
            _pocWindowChunk = null;
            _pocCut = null;
            _pocFaceCount = 0;
            _pocVertexCount = 0;
            _pocTriangleCount = 0;
            _pocBuildMilliseconds = 0;
            _pocBuiltChunks = 0;
            if (VoxelPocSettings.Enabled && !VoxelPocSettings.Streaming)
            {
                QueuePocCollisionAll();
                VoxelRegion region = PocRegion;
                for (int x = region.Min.X / PocChunkCells; x <= region.Max.X / PocChunkCells; x++)
                {
                    for (int y = region.Min.Y / PocChunkCells; y <= region.Max.Y / PocChunkCells; y++)
                    {
                        for (int z = region.Min.Z / PocChunkCells; z <= region.Max.Z / PocChunkCells; z++)
                        {
                            QueuePoc(new Vector3Int(x, y, z));
                        }
                    }
                }
            }

            RefreshOriginalChunkVisibility();
        }

        private static void DestroyPocChunk(GameObject chunk)
        {
            if (chunk == null)
            {
                return;
            }

            MeshFilter filter = chunk.GetComponent<MeshFilter>();
            if (filter != null && filter.sharedMesh != null)
            {
                UnityEngine.Object.Destroy(filter.sharedMesh);
            }

            foreach (MeshFilter child in chunk.GetComponentsInChildren<MeshFilter>())
            {
                if (child != filter && child.sharedMesh != null)
                {
                    UnityEngine.Object.Destroy(child.sharedMesh);
                }
            }

            UnityEngine.Object.Destroy(chunk);
        }

        private void QueuePoc(Vector3Int key)
        {
            if (VoxelPocSettings.Streaming && !_pocRequested.Contains(key))
            {
                return; // 창 밖 구획은 단면이 닿아도 만들지 않는다
            }

            _pocRequested.Add(key);
            if (_pocQueued.Add(key))
            {
                _pocQueue.Add(key);
            }
        }

        // 기존 구획 렌더러를 PoC 영역 안이면 끄고 밖이면 켠다(충돌·소품 빌보드는 그대로).
        private void RefreshOriginalChunkVisibility()
        {
            foreach (KeyValuePair<Vector2Int, GameObject> pair in _chunks)
            {
                if (pair.Value != null && pair.Value.TryGetComponent(out MeshRenderer renderer))
                {
                    renderer.enabled = !PocHides(pair.Key) || _pocPropsOnlyChunks.Contains(pair.Key);
                }
            }
        }

        // 지형 면 없이 소품만 담아 만든 옛 구획(복셀이 지형을 그린다). 이 구획은 렌더러를 켜 둔다.
        private readonly HashSet<Vector2Int> _pocPropsOnlyChunks = new();

        private int _pocRectVersion = -1;
        private VoxelRegion _pocEffective;

        // 이 면 월드가 실제로 만드는 영역: 시험 영역을 이 면의 구획 경계로 넓힌 직육면체(칸).
        private VoxelRegion PocRegion
        {
            get
            {
                EnsurePocRect();
                return _pocEffective;
            }
        }

        private int _pocRectU0;
        private int _pocRectU1;
        private int _pocRectV0;
        private int _pocRectV1;

        // PoC 영역을 이 면의 (u, v) 사각형으로 바꿔 둔다. 높이는 보지 않는다: 모서리 둥근 띠 열의 높이는 면 평면에 투영한 값이라
        // 큐브 칸 위치로 되돌리면 엉뚱한 곳이 된다(2026-12-18 확인). 사각형 안의 열은 높이와 상관없이 새 방식이 대신 그린다.
        private void EnsurePocRect()
        {
            if (_pocRectVersion == VoxelPocSettings.Version)
            {
                return;
            }

            _pocRectVersion = VoxelPocSettings.Version;
            VoxelRegion region = VoxelPocSettings.Region;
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
            _pocRectU0 = Mathf.Max(0, minU * Refine / ChunkSize * ChunkSize);
            _pocRectU1 = Mathf.Min(width - 1, ((((maxU + 1) * Refine) + ChunkSize - 1) / ChunkSize * ChunkSize) - 1);
            _pocRectV0 = Mathf.Max(0, minV * Refine / ChunkSize * ChunkSize);
            _pocRectV1 = Mathf.Min(width - 1, ((((maxV + 1) * Refine) + ChunkSize - 1) / ChunkSize * ChunkSize) - 1);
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

            Int3 a = _surface.FaceCellToWorldCell(new Int3(_pocRectU0 / Refine, lowH, _pocRectV0 / Refine));
            Int3 b = _surface.FaceCellToWorldCell(new Int3(_pocRectU1 / Refine, highH, _pocRectV1 / Refine));
            int top = _surface.CoarseWidthInCells - 1;
            // 스트리밍(전체 월드)은 상자 밖으로 솟은 능선·산도 만든다(MaxProtrusion 칸까지).
            int lo = VoxelPocSettings.Streaming ? -_surface.Terrain.MaxProtrusion : 0;
            int hi = VoxelPocSettings.Streaming ? top + _surface.Terrain.MaxProtrusion : top;
            _pocEffective = new VoxelRegion(
                new Int3(Mathf.Clamp(Mathf.Min(a.X, b.X), lo, hi), Mathf.Clamp(Mathf.Min(a.Y, b.Y), lo, hi), Mathf.Clamp(Mathf.Min(a.Z, b.Z), lo, hi)),
                new Int3(Mathf.Clamp(Mathf.Max(a.X, b.X), lo, hi), Mathf.Clamp(Mathf.Max(a.Y, b.Y), lo, hi), Mathf.Clamp(Mathf.Max(a.Z, b.Z), lo, hi)));
        }

        // 구획의 모든 열이 PoC 사각형 안이고, 영역이 이 면의 지표를 실제로 지나가면 기존 메시를 숨긴다(걸치면 숨기지 않는다: 구멍보다 겹침이 낫다).
        private bool PocHides(Vector2Int key)
        {
            if (!VoxelPocSettings.Enabled)
            {
                return false;
            }

            EnsurePocRect();
            int u0 = key.x * ChunkSize;
            int v0 = key.y * ChunkSize;
            return u0 >= _pocRectU0 && u0 + ChunkSize - 1 <= _pocRectU1 && v0 >= _pocRectV0 && v0 + ChunkSize - 1 <= _pocRectV1
                && PocRegionTouchesSurface();
        }

        // 사각형이 이 면 위에 있더라도 영역의 높이 범위가 이 면의 지표를 포함하지 않으면(반대편·깊은 곳) 숨기지 않는다.
        private bool PocRegionTouchesSurface()
        {
            VoxelRegion region = VoxelPocSettings.Region;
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
        private void UpdatePocCut()
        {
            VoxelCutColumn desired = null;
            if (VoxelPocSettings.CutEnabled && _cutaway != null && _pocPlayerValid)
            {
                int cu = Mathf.FloorToInt(_pocPlayerU / Refine);
                int cv = Mathf.FloorToInt(_pocPlayerV / Refine);
                cu = (cu / PocCutSnap) * PocCutSnap;
                cv = (cv / PocCutSnap) * PocCutSnap;
                int ch = Mathf.Max(0, _cutaway.Feet / Refine);
                Int3 origin = _surface.FaceCellToWorldCell(new Int3(cu, ch, cv));
                Vector3 toCamera = PocDirectionToCamera();
                desired = new VoxelCutColumn(origin, _faceFrame.Up, PocCutRadius, PocCutHeadroom, toCamera.x, toCamera.y, toCamera.z);
            }

            if (desired == null && _pocCut == null)
            {
                return;
            }

            if (desired != null && _pocCut != null && desired.SameAs(_pocCut))
            {
                return;
            }

            VoxelCutColumn old = _pocCut;
            _pocCut = desired;
            MarkCutChunks(old);
            MarkCutChunks(desired);
        }

        // 플레이어에서 카메라 쪽으로 향하는 큐브 좌표 방향. 걸을 때마다 단면이 바뀌지 않게 0.1 단위로 맞춘다. 카메라가 없으면 면의 위쪽.
        private Vector3 PocDirectionToCamera()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                return ToVector(_faceFrame.Up);
            }

            Vector3 cube = Quaternion.Inverse(_viewRotation) * (-camera.transform.forward);
            return new Vector3(Mathf.Round(cube.x * 10f) / 10f, Mathf.Round(cube.y * 10f) / 10f, Mathf.Round(cube.z * 10f) / 10f);
        }

        private float _pocPlayerU;
        private float _pocPlayerV;
        private bool _pocPlayerValid;

        private void MarkCutChunks(VoxelCutColumn cut)
        {
            if (cut == null)
            {
                return;
            }

            cut.GetBounds(PocCutReach, out Int3 min, out Int3 max);
            VoxelRegion region = PocRegion;
            for (int x = Mathf.Max(min.X, region.Min.X) / PocChunkCells; x <= Mathf.Min(max.X, region.Max.X) / PocChunkCells; x++)
            {
                for (int y = Mathf.Max(min.Y, region.Min.Y) / PocChunkCells; y <= Mathf.Min(max.Y, region.Max.Y) / PocChunkCells; y++)
                {
                    for (int z = Mathf.Max(min.Z, region.Min.Z) / PocChunkCells; z <= Mathf.Min(max.Z, region.Max.Z) / PocChunkCells; z++)
                    {
                        QueuePoc(new Vector3Int(x, y, z));
                    }
                }
            }
        }

        private void ProcessPocQueue(float maxMilliseconds)
        {
            long deadline = System.Diagnostics.Stopwatch.GetTimestamp()
                + (long)(maxMilliseconds * System.Diagnostics.Stopwatch.Frequency / 1000f);
            while (_pocQueue.Count > 0)
            {
                Vector3Int key = _pocQueue[0];
                if (!AdvancePocRaw(key, deadline))
                {
                    break; // 고체 판정이 아직 덜 끝났다: 다음 틱이 이어서 한다
                }

                _pocQueue.RemoveAt(0);
                _pocQueued.Remove(key);
                BuildPocChunk(key);
                if (System.Diagnostics.Stopwatch.GetTimestamp() >= deadline)
                {
                    break;
                }
            }
        }

        // ---- 원본 고체 캐시(구획당 18^3): 렌더와 충돌이 같은 판정 결과를 한 번만 계산해 나눠 쓴다. 절단 기둥은 렌더 복사본에만 적용한다. ----
        private readonly Dictionary<Vector3Int, bool[]> _pocRaw = new();
        private readonly Dictionary<Vector3Int, ushort[]> _pocSkinRaw = new();
        private readonly Stack<ushort[]> _pocSkinPool = new();
        private readonly ushort[] _pocSkinWork = new ushort[PocCacheSide * PocCacheSide * PocCacheSide];
        private readonly List<VoxelQuad> _pocFineQuads = new();
        private Func<int, int, int, int> _pocSkinFn;
        private Func<int, int, int, VoxelFaceDirection, int> _pocFineKeyFn;
        private readonly HashSet<Vector3Int> _pocUniform = new();
        private readonly Stack<bool[]> _pocRawPool = new();
        private readonly HashSet<Vector3Int> _pocRequested = new();
        private readonly List<Vector3Int> _pocStale = new();
        private readonly List<Int3> _pocSelect = new();
        private readonly HashSet<Vector3Int> _pocKeep = new();
        private Vector3Int? _pocWindowChunk;
        private int _pocWindowVersion = -1;

        // 한 구획의 고체 판정은 5832칸이라 한 번에 하면 수십 ms 가 걸린다. 층(i) 단위로 나눠 시간 한도 안에서 이어 한다(2026-12-19).
        private sealed class PocRawJob
        {
            public bool[] Raw;
            public ushort[] Skin;
            public int NextLayer;
            public bool AnySolid;
            public bool AnyAir;
        }

        private readonly Dictionary<Vector3Int, PocRawJob> _pocRawJobs = new();

        // 구획의 고체 판정(원본 캐시)을 deadline(Stopwatch 틱)까지 진행한다. 끝났으면(또는 이미 끝나 있으면) true. 호출마다 최소 한 층은 진행한다.
        private bool AdvancePocRaw(Vector3Int key, long deadline)
        {
            if (_pocRaw.ContainsKey(key) || _pocUniform.Contains(key))
            {
                return true;
            }

            if (!_pocRawJobs.TryGetValue(key, out PocRawJob job))
            {
                job = new PocRawJob { Raw = _pocRawPool.Count > 0 ? _pocRawPool.Pop() : new bool[PocCacheSide * PocCacheSide * PocCacheSide] };
                _pocRawJobs[key] = job;
            }

            int ox = (key.x * PocChunkCells) - 1;
            int oy = (key.y * PocChunkCells) - 1;
            int oz = (key.z * PocChunkCells) - 1;
            bool useSkin = VoxelPocSettings.SkinEnabled && _surface.SkinRefined;
            while (job.NextLayer < PocCacheSide)
            {
                int i = job.NextLayer;
                for (int j = 0; j < PocCacheSide; j++)
                {
                    for (int k = 0; k < PocCacheSide; k++)
                    {
                        var cell = new Int3(ox + i, oy + j, oz + k);
                        int index = (((i * PocCacheSide) + j) * PocCacheSide) + k;
                        bool solid = _surface.IsSolidWorldCell(cell);
                        job.Raw[index] = solid;
                        job.AnySolid |= solid;
                        job.AnyAir |= !solid;
                        if (useSkin && _surface.TrySkin(cell, out int mask))
                        {
                            if (job.Skin == null)
                            {
                                job.Skin = _pocSkinPool.Count > 0 ? _pocSkinPool.Pop() : new ushort[PocCacheSide * PocCacheSide * PocCacheSide];
                                Array.Clear(job.Skin, 0, job.Skin.Length);
                            }

                            job.Skin[index] = (ushort)(0x100 | mask);
                        }
                    }
                }

                job.NextLayer++;
                if (job.NextLayer < PocCacheSide && System.Diagnostics.Stopwatch.GetTimestamp() >= deadline)
                {
                    return false;
                }
            }

            _pocRawJobs.Remove(key);
            if (job.Skin != null)
            {
                _pocSkinRaw[key] = job.Skin;
            }

            if ((!job.AnySolid || !job.AnyAir) && job.Skin == null)
            {
                _pocUniform.Add(key);
                _pocRawPool.Push(job.Raw);
                return true;
            }

            _pocRaw[key] = job.Raw;
            return true;
        }

        // skin: 이 구획(둘레 1칸 포함)의 세분화 칸 하위칸 비트(0 = 세분화 아님, 0x100 | 비트). 세분화 칸이 없으면 null.
        // 판정이 덜 끝났으면 한 번에 끝까지 한다(대기열 밖 호출용).
        private bool[] EnsurePocRaw(Vector3Int key, out ushort[] skin)
        {
            AdvancePocRaw(key, long.MaxValue);
            _pocSkinRaw.TryGetValue(key, out skin);
            return _pocRaw.TryGetValue(key, out bool[] cached) ? cached : null;
        }

        // 렌더 캐시(_pocSolid, 구획 _pocCacheMin 기준)에서 절단 기둥이 자르는 칸을 뺀다.
        private void ApplyPocCutToCache()
        {
            if (_pocCut == null)
            {
                return;
            }

            _pocCut.GetBounds(PocCutReach, out Int3 cmin, out Int3 cmax);
            if (cmax.X < _pocCacheMin.X || cmin.X > _pocCacheMin.X + PocCacheSide - 1
                || cmax.Y < _pocCacheMin.Y || cmin.Y > _pocCacheMin.Y + PocCacheSide - 1
                || cmax.Z < _pocCacheMin.Z || cmin.Z > _pocCacheMin.Z + PocCacheSide - 1)
            {
                return;
            }

            for (int i = 0; i < PocCacheSide; i++)
            {
                for (int j = 0; j < PocCacheSide; j++)
                {
                    for (int k = 0; k < PocCacheSide; k++)
                    {
                        int index = (((i * PocCacheSide) + j) * PocCacheSide) + k;
                        if ((_pocSolid[index] || _pocSkinWork[index] != 0) && _pocCut.Contains(new Int3(_pocCacheMin.X + i, _pocCacheMin.Y + j, _pocCacheMin.Z + k)))
                        {
                            _pocSolid[index] = false;
                            _pocSkinWork[index] = 0;
                        }
                    }
                }
            }
        }

        // ---- 호수 깊이(2026-12-19, 디렉터 요청): 화면에서만 호수 바닥을 파내고 원래 수면 높이에 반투명 물 면을 얹는다. 충돌은 그대로라 몸은 수면에 뜬다. ----

        // PROVISIONAL(확정 아님): 물 면 투명도(얕음/깊음).
        private const float LakeWaterAlphaShallow = 0.50f;
        private const float LakeWaterAlphaDeep = 0.56f;
        private const float LakeBedDarken = 0.78f;

        private readonly MeshBuilder _pocWaterBuilder = new(ExtendedPaletteCount);
        private readonly List<int> _pocWaterUsed = new();
        private readonly Dictionary<Material, Material> _pocWaterMaterials = new();
        private readonly Dictionary<Material, Material> _pocBedMaterials = new();

        // 깊은 호수 바닥 재질: 깊은 물색 재질의 사본을 어둡게 해 깊이가 더 읽히게 한다.
        private Material LakeBedMaterial(Material source)
        {
            if (!_pocBedMaterials.TryGetValue(source, out Material copy) || copy == null)
            {
                copy = new Material(source) { hideFlags = HideFlags.HideAndDontSave };
                _pocBedMaterials[source] = copy;
            }

            copy.CopyPropertiesFromMaterial(source);
            Color tint = source.GetColor(ShaderIds.BaseColor);
            copy.SetColor(ShaderIds.BaseColor, new Color(tint.r * LakeBedDarken, tint.g * LakeBedDarken, tint.b * LakeBedDarken, tint.a));
            return copy;
        }

        // 이 구획 캐시(둘레 1칸 포함)에 호수 바닥을 파낼 칸이 있는가.
        private bool LakeCarveTouches()
        {
            for (int i = 0; i < PocCacheSide; i++)
            {
                for (int j = 0; j < PocCacheSide; j++)
                {
                    for (int k = 0; k < PocCacheSide; k++)
                    {
                        if (_surface.IsLakeCarvedCell(new Int3(_pocCacheMin.X + i, _pocCacheMin.Y + j, _pocCacheMin.Z + k), out _))
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        // 렌더 캐시에서 호수 바닥으로 파낼 칸을 비운다(충돌 캐시는 건드리지 않는다).
        private void ApplyLakeBedToCache()
        {
            for (int i = 0; i < PocCacheSide; i++)
            {
                for (int j = 0; j < PocCacheSide; j++)
                {
                    for (int k = 0; k < PocCacheSide; k++)
                    {
                        int index = (((i * PocCacheSide) + j) * PocCacheSide) + k;
                        if ((_pocSolid[index] || _pocSkinWork[index] != 0)
                            && _surface.IsLakeCarvedCell(new Int3(_pocCacheMin.X + i, _pocCacheMin.Y + j, _pocCacheMin.Z + k), out _))
                        {
                            _pocSolid[index] = false;
                            _pocSkinWork[index] = 0;
                        }
                    }
                }
            }
        }

        // 물 칸의 어느 가장자리가 마른 땅·징검돌과 맞닿았는가: 비트 1 = 면 오른쪽(+), 2 = 왼쪽(-), 4 = 앞쪽(+), 8 = 뒤쪽(-).
        // 셰이더가 이 비트로 해안선을 따라 이어지는 거품 띠를 그린다(셰이더의 faceR·faceF 와 같은 축).
        private int LakeShoreEdgeMask(Int3 face)
        {
            Vector3 right = ToVector(_faceFrame.Right);
            Vector3 forward = ToVector(_faceFrame.Forward);
            int mask = 0;
            for (int i = 0; i < 4; i++)
            {
                int du = i == 0 ? 1 : i == 1 ? -1 : 0;
                int dv = i == 2 ? 1 : i == 3 ? -1 : 0;
                if (_surface.LakeCarveAt(face.X + du, face.Z + dv) != 0)
                {
                    continue;
                }

                Int3 a = _surface.FaceCellToWorldCell(face);
                Int3 b = _surface.FaceCellToWorldCell(new Int3(face.X + du, face.Y, face.Z + dv));
                var step = new Vector3(b.X - a.X, b.Y - a.Y, b.Z - a.Z);
                float r = Vector3.Dot(step, right);
                float f = Vector3.Dot(step, forward);
                mask |= r > 0.5f ? 1 : r < -0.5f ? 2 : 0;
                mask |= f > 0.5f ? 4 : f < -0.5f ? 8 : 0;
            }

            return mask;
        }

        private static VoxelFaceDirection PocDirectionOf(Int3 n)
        {
            return n.X > 0 ? VoxelFaceDirection.PosX
                : n.X < 0 ? VoxelFaceDirection.NegX
                : n.Y > 0 ? VoxelFaceDirection.PosY
                : n.Y < 0 ? VoxelFaceDirection.NegY
                : n.Z > 0 ? VoxelFaceDirection.PosZ
                : VoxelFaceDirection.NegZ;
        }

        // 물 면 재질: 시안 수면 재질의 사본을 알파 블렌딩으로 바꾼다(바닥이 비쳐 보인다).
        private Material LakeWaterMaterial(Material source, bool deep)
        {
            if (!_pocWaterMaterials.TryGetValue(source, out Material copy) || copy == null)
            {
                copy = new Material(source) { hideFlags = HideFlags.HideAndDontSave };
                _pocWaterMaterials[source] = copy;
            }

            copy.CopyPropertiesFromMaterial(source);
            float alpha = deep ? LakeWaterAlphaDeep : LakeWaterAlphaShallow;
            copy.SetFloat(ShaderIds.SrcBlend, (float)BlendMode.SrcAlpha);
            copy.SetFloat(ShaderIds.DstBlend, (float)BlendMode.OneMinusSrcAlpha);
            copy.SetFloat(ShaderIds.ZWrite, 0f);
            if (copy.HasProperty("_FadeAlpha"))
            {
                copy.SetFloat("_FadeAlpha", alpha);
            }
            else
            {
                Color tint = copy.GetColor(ShaderIds.BaseColor);
                tint.a = alpha;
                copy.SetColor(ShaderIds.BaseColor, tint);
                copy.SetFloat(ShaderIds.Surface, 1f);
                copy.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            }

            copy.renderQueue = (int)RenderQueue.Transparent;
            return copy;
        }

        // 구획 안의 파낸 물 칸 맨 위(원래 수면 높이)마다 윗면 하나를 별도 메시로 만든다. 렌더 캐시가 이미 파낸 뒤라야 한다.
        private void BuildLakeWaterLayer(GameObject chunk, int x0, int y0, int z0, int x1, int y1, int z1, float offset, Vector3 frameRight, Vector3 frameUp, Vector3 frameForward)
        {
            MeshBuilder water = _pocWaterBuilder;
            water.Clear();
            water.UvScale = _pocBuilder.UvScale;
            water.BlockUvFirst = _pocBuilder.BlockUvFirst;
            water.BlockUvLast = _pocBuilder.BlockUvLast;
            water.UseSecondUv = _pocBuilder.UseSecondUv;
            water.UseVertexAo = false;
            VoxelFaceDirection up = PocDirectionOf(_pocKeyMine);
            int quads = 0;
            for (int x = x0; x <= x1; x++)
            {
                for (int y = y0; y <= y1; y++)
                {
                    for (int z = z0; z <= z1; z++)
                    {
                        var cell = new Int3(x, y, z);
                        if (!_surface.IsLakeCarvedCell(cell, out bool isSurface) || !isSurface)
                        {
                            continue;
                        }

                        int key = PocFaceKey(x, y, z, up);
                        if (key < 0)
                        {
                            continue;
                        }

                        int color = key & PocKeyColorMask;
                        int place = (key >> PocKeyPlaceShift) & PocKeyPlaceMask;
                        // 기포는 파지 않는 칸(마른 땅·물가·징검돌)과 맞닿은 물 칸 전부에 일정하게 단다.
                        Int3 face = _surface.WorldCellToFaceCell(cell);
                        int edgeMask = LakeShoreEdgeMask(face);
                        bool foam = edgeMask != 0;
                        int waterKind = _surface.WaterDepthAt(face.X * Refine, face.Z * Refine) > 2 ? 2 : 1;
                        float depth01 = (_surface.LakeCarveAt(face.X, face.Z) - 1) / (float)(DetailSurface.LakeCarveMaxCells - 1);
                        water.ColorOffset = ((key >> PocKeyColorBits) & PocKeyBiomeMask) * CompCount;
                        AddPocRect(water, new VoxelQuad(cell, up, 1, 1, key), color, place, 0, foam, true, offset, frameRight, frameUp, frameForward, 1f, waterKind, depth01, edgeMask);
                        quads++;
                    }
                }
            }

            water.ColorOffset = 0;
            if (quads == 0)
            {
                return;
            }

            var layer = new GameObject("LakeWater");
            layer.transform.SetParent(chunk.transform, false);
            var mesh = new Mesh { name = "LakeWaterLayer", indexFormat = IndexFormat.UInt32 };
            water.Build(mesh, _pocWaterUsed);
            layer.AddComponent<MeshFilter>().sharedMesh = mesh;
            var materials = new Material[_pocWaterUsed.Count];
            for (int i = 0; i < _pocWaterUsed.Count; i++)
            {
                int color = _pocWaterUsed[i];
                materials[i] = LakeWaterMaterial(ResolveMaterial(color), color == WaterDeep);
            }

            var renderer = layer.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = materials;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
        }

        // 스트리밍: 플레이어(큐브 칸 좌표) 둘레 구획을 가까운 순서로 요청하고, 멀어진 구획의 메시·충돌·캐시를 해제한다. 구획 경계를 넘을 때만 다시 계산한다.
        private void UpdatePocWindow()
        {
            if (!VoxelPocSettings.Streaming || !VoxelPocSettings.HasFocus)
            {
                return;
            }

            Vector3 f = VoxelPocSettings.Focus;
            var chunk = new Vector3Int(Mathf.FloorToInt(f.x / PocChunkCells), Mathf.FloorToInt(f.y / PocChunkCells), Mathf.FloorToInt(f.z / PocChunkCells));
            if (_pocWindowChunk == chunk && _pocWindowVersion == VoxelPocSettings.Version)
            {
                return;
            }

            _pocDbgWindows++;
            _pocWindowChunk = chunk;
            _pocWindowVersion = VoxelPocSettings.Version;
            int world = _surface.CoarseWidthInCells;
            float radius = VoxelPocSettings.RadiusCells;
            _pocCollisionStarted = true;

            _pocKeep.Clear();
            _pocSelect.Clear();
            VoxelStreamWindow.Select(f.x, f.y, f.z, radius + PocChunkCells, PocChunkCells, world, _surface.FaceNormal, _pocSelect, _surface.Terrain.MaxProtrusion);
            foreach (Int3 k in _pocSelect)
            {
                _pocKeep.Add(new Vector3Int(k.X, k.Y, k.Z));
            }

            _pocStale.Clear();
            foreach (Vector3Int key in _pocRequested)
            {
                if (!_pocKeep.Contains(key))
                {
                    _pocStale.Add(key);
                }
            }

            foreach (Vector3Int key in _pocStale)
            {
                ReleasePocChunk(key);
            }

            _pocSelect.Clear();
            VoxelStreamWindow.Select(f.x, f.y, f.z, radius, PocChunkCells, world, _surface.FaceNormal, _pocSelect, _surface.Terrain.MaxProtrusion);
            foreach (Int3 k in _pocSelect)
            {
                var key = new Vector3Int(k.X, k.Y, k.Z);
                if (_pocRequested.Add(key))
                {
                    _pocQueue.Add(key);
                    _pocQueued.Add(key);
                    _pocCollisionQueue.Add(key);
                }
            }

            // 새 초점 기준 가까운 순서로 다시 정렬한다(구획 경계를 넘을 때만 하므로 비교자 할당은 드물다).
            Comparison<Vector3Int> byDistance = (a, b) => PocChunkDistance(a, f).CompareTo(PocChunkDistance(b, f));
            _pocQueue.Sort(byDistance);
            _pocCollisionQueue.Sort(byDistance);
        }

        private static float PocChunkDistance(Vector3Int key, Vector3 focus)
        {
            float dx = ((key.x + 0.5f) * PocChunkCells) - focus.x;
            float dy = ((key.y + 0.5f) * PocChunkCells) - focus.y;
            float dz = ((key.z + 0.5f) * PocChunkCells) - focus.z;
            return (dx * dx) + (dy * dy) + (dz * dz);
        }

        // 구획 하나의 렌더 메시·충돌·원본 캐시를 모두 해제하고 요청 목록에서 뺀다.
        private void ReleasePocChunk(Vector3Int key)
        {
            _pocDbgReleases++;
            _pocRequested.Remove(key);
            _pocStats.Remove(key);
            if (_pocQueued.Remove(key))
            {
                _pocQueue.Remove(key);
            }

            _pocCollisionQueue.Remove(key);
            if (_pocChunks.TryGetValue(key, out GameObject render))
            {
                DestroyPocChunk(render);
                _pocChunks.Remove(key);
            }

            if (_pocCollision.TryGetValue(key, out GameObject collision))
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

                _pocCollision.Remove(key);
            }

            if (_pocRawJobs.TryGetValue(key, out PocRawJob job))
            {
                _pocRawJobs.Remove(key);
                _pocRawPool.Push(job.Raw);
                if (job.Skin != null)
                {
                    _pocSkinPool.Push(job.Skin);
                }
            }

            if (_pocRaw.TryGetValue(key, out bool[] raw))
            {
                _pocRaw.Remove(key);
                _pocRawPool.Push(raw);
            }

            if (_pocSkinRaw.TryGetValue(key, out ushort[] skinRaw))
            {
                _pocSkinRaw.Remove(key);
                _pocSkinPool.Push(skinRaw);
            }

            _pocUniform.Remove(key);
        }

        private bool PocCachedSolid(int x, int y, int z)
        {
            int i = x - _pocCacheMin.X;
            int j = y - _pocCacheMin.Y;
            int k = z - _pocCacheMin.Z;
            if ((uint)i >= PocCacheSide || (uint)j >= PocCacheSide || (uint)k >= PocCacheSide)
            {
                return PocQuerySolid(x, y, z);
            }

            return _pocSolid[(((i * PocCacheSide) + j) * PocCacheSide) + k];
        }

        // 화면용 고체 판정: 원본 지형에서 절단 기둥이 자른 칸을 뺀다. 충돌에는 쓰지 않는다.
        private bool PocQuerySolid(int x, int y, int z)
        {
            var cell = new Int3(x, y, z);
            if (_pocCut != null && _pocCut.Contains(cell))
            {
                return false;
            }

            return _surface.IsSolidWorldCell(cell);
        }

        private readonly Dictionary<Vector3Int, int> _pocBuildCounts = new();
        private int _pocDbgResets;
        private int _pocDbgWindows;
        private int _pocDbgReleases;

        /// <summary>진단: 복셀 대기열 상태 문자열.</summary>
        public string PocQueueState()
        {
            return $"pocQ={_pocQueue.Count} colQ={_pocCollisionQueue.Count} started={_pocCollisionStarted} covers={PocHides(new Vector2Int(0, 0))} face={_surface.FaceNormal}";
        }

        /// <summary>진단: (초기화 횟수, 창 재계산 횟수, 구획 해제 횟수).</summary>
        public (int Resets, int Windows, int Releases) PocCounters()
        {
            return (_pocDbgResets, _pocDbgWindows, _pocDbgReleases);
        }

        /// <summary>진단: 같은 구획이 가장 많이 다시 만들어진 횟수와 그 구획.</summary>
        public (int Count, Vector3Int Key) PocMostRebuilt()
        {
            int best = 0;
            Vector3Int bestKey = default;
            foreach (KeyValuePair<Vector3Int, int> pair in _pocBuildCounts)
            {
                if (pair.Value > best)
                {
                    best = pair.Value;
                    bestKey = pair.Key;
                }
            }

            return (best, bestKey);
        }

        private void BuildPocChunk(Vector3Int key)
        {
            _pocBuildCounts[key] = _pocBuildCounts.TryGetValue(key, out int n) ? n + 1 : 1;
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            VoxelRegion region = PocRegion;
            int minX = key.x * PocChunkCells;
            int minY = key.y * PocChunkCells;
            int minZ = key.z * PocChunkCells;
            int x0 = Mathf.Max(minX, region.Min.X);
            int y0 = Mathf.Max(minY, region.Min.Y);
            int z0 = Mathf.Max(minZ, region.Min.Z);
            int x1 = Mathf.Min(minX + PocChunkCells - 1, region.Max.X);
            int y1 = Mathf.Min(minY + PocChunkCells - 1, region.Max.Y);
            int z1 = Mathf.Min(minZ + PocChunkCells - 1, region.Max.Z);
            if (_pocChunks.TryGetValue(key, out GameObject previous))
            {
                DestroyPocChunk(previous);
                _pocChunks.Remove(key);
            }

            _pocStats.Remove(key);

            if (x1 < x0 || y1 < y0 || z1 < z0)
            {
                return;
            }

            bool[] raw = EnsurePocRaw(key, out ushort[] skinRaw);
            _pocCacheMin = new Int3(minX - 1, minY - 1, minZ - 1);
            if (raw == null)
            {
                // 통째로 속이 차거나 비었다. 속이 찬 구획이라도 호수 바닥을 파낸 칸이 있으면(수면 아래 구획) 메시를 만든다.
                if (!_surface.IsSolidWorldCell(new Int3(minX, minY, minZ)) || !LakeCarveTouches())
                {
                    return;
                }

                Array.Fill(_pocSolid, true);
            }
            else
            {
                Array.Copy(raw, _pocSolid, raw.Length);
            }

            if (skinRaw != null)
            {
                Array.Copy(skinRaw, _pocSkinWork, skinRaw.Length);
            }
            else
            {
                Array.Clear(_pocSkinWork, 0, _pocSkinWork.Length);
            }

            ApplyPocCutToCache();
            ApplyLakeBedToCache();

            _pocQuads.Clear();
            MeshBuilder builder = _pocBuilder;
            builder.Clear();
            builder.UvScale = 1f / Mathf.Max(0.25f, _lookProfile != null ? _lookProfile.TileWorldSize : 4f);
            builder.BlockUvFirst = _lookProfile != null && _lookProfile.Meadow ? CompDirt : -1;
            builder.BlockUvLast = CompGrassSide + 2;
            builder.UseSecondUv = _lookProfile != null && _lookProfile.Graytail;
            // 정점 AO 는 시안 v3(Graytail) 셰이더만 읽는다. 다른 셰이더에는 정점 색이 의미 없으니 키·메시를 건드리지 않는다.
            _pocKeyAo = _lookProfile != null && _lookProfile.Graytail;
            builder.UseVertexAo = _pocKeyAo;
            _pocKeyPerBiome = _lookProfile != null && _lookProfile.Graytail && _lookProfile.BiomeLooks != null;
            _pocKeyWorld = _surface.CoarseWidthInCells;
            _pocKeyEdge = _surface.Terrain.EdgeRadius;
            _pocKeyMine = _surface.FaceNormal;
            _pocSolidFn ??= PocCachedSolid;
            _pocKeyFn ??= PocFaceKey;
            _pocSkinFn ??= PocSkinAt;
            _pocFineKeyFn ??= PocFineKey;
            _pocFineQuads.Clear();
            VoxelSkinMesher.Mesh(_pocSolidFn, _pocSkinFn, _pocKeyFn, _pocFineKeyFn, new Int3(x0, y0, z0), new Int3(x1 - x0 + 1, y1 - y0 + 1, z1 - z0 + 1), _pocQuads, _pocFineQuads);
            float offset = (_pocKeyWorld - 1) * 0.5f;
            int faces = 0;
            // 메시 빌더는 방향을 "면 기준"(위 = 면 바깥)으로 받아 윗면 UV·색 처리를 정한다. 칸 면 방향(큐브 좌표)을 이 면의 기준으로 바꿔 넘긴다.
            // 그러지 않으면 이 면의 지면이 옆면 취급이 되어 텍스처 없이 회색으로 그려진다(2026-12-18 확인).
            Vector3 frameRight = ToVector(_faceFrame.Right);
            Vector3 frameUp = ToVector(_faceFrame.Up);
            Vector3 frameForward = Vector3.Cross(frameRight, frameUp).normalized;
            if (Vector3.Dot(frameForward, ToVector(_faceFrame.Forward)) < 0f)
            {
                frameRight = -frameRight;
                frameForward = -frameForward;
            }

            for (int q = 0; q < _pocQuads.Count; q++)
            {
                VoxelQuad quad = _pocQuads[q];
                int biomeIndex = (quad.Key >> PocKeyColorBits) & PocKeyBiomeMask;
                builder.ColorOffset = biomeIndex * CompCount;
                AddPocQuad(builder, quad, offset, frameRight, frameUp, frameForward, 1f);
                faces += quad.Width * quad.Height;
            }

            for (int q = 0; q < _pocFineQuads.Count; q++)
            {
                VoxelQuad quad = _pocFineQuads[q];
                builder.ColorOffset = ((quad.Key >> PocKeyColorBits) & PocKeyBiomeMask) * CompCount;
                AddPocQuad(builder, quad, offset, frameRight, frameUp, frameForward, 0.5f);
                faces += quad.Width * quad.Height;
            }

            builder.ColorOffset = 0;
            AddPocCaveProps(builder, offset, frameRight, frameUp, frameForward);
            AddPocLakeKelp(builder, offset, frameRight, frameUp, frameForward);
            var chunk = new GameObject($"VoxelPoc {key.x},{key.y},{key.z}");
            chunk.transform.SetParent(_root, false);
            BuildLakeWaterLayer(chunk, x0, y0, z0, x1, y1, z1, offset, frameRight, frameUp, frameForward);
            if (faces == 0)
            {
                if (chunk.transform.childCount == 0)
                {
                    UnityEngine.Object.Destroy(chunk);
                    return;
                }

                _pocChunks[key] = chunk; // 물 면만 있는 구획: 지형 메시는 없다
                return;
            }

            var mesh = new Mesh { name = "VoxelPocChunk", indexFormat = IndexFormat.UInt32 };
            builder.Build(mesh, _pocUsed);
            chunk.AddComponent<MeshFilter>().sharedMesh = mesh;
            var materials = new Material[_pocUsed.Count];
            for (int i = 0; i < _pocUsed.Count; i++)
            {
                materials[i] = _pocUsed[i] == WaterDeep ? LakeBedMaterial(ResolveMaterial(_pocUsed[i])) : ResolveMaterial(_pocUsed[i]);
            }

            chunk.AddComponent<MeshRenderer>().sharedMaterials = materials;
            _pocChunks[key] = chunk;
            int triangleCount = 0;
            for (int s = 0; s < mesh.subMeshCount; s++)
            {
                triangleCount += (int)(mesh.GetIndexCount(s) / 3);
            }

            _pocStats[key] = (faces, mesh.vertexCount, triangleCount);

            _pocBuiltChunks++;
            _pocBuildMilliseconds += (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
        }

        private const int PocKeyColorBits = 10;
        private const int PocKeyColorMask = (1 << PocKeyColorBits) - 1;

        // 병합 키 구성: 색(10비트) | 군계(4비트) | 장소 비중(6비트: 그늘·턱·빈터 각 0~3 단계). 장소 비중이 다른 칸은 합치지 않는다.
        private const int PocKeyBiomeBits = 4;
        private const int PocKeyBiomeMask = (1 << PocKeyBiomeBits) - 1;
        private const int PocKeyPlaceShift = PocKeyColorBits + PocKeyBiomeBits;
        private const int PocPlaceOpenDefault = 3 << 4; // 장소 없음 = 빈터 3단계(0, 0, 1). 키에는 이것과 XOR 해서 담아 0 이 기본이 되게 한다.

        // 정점 AO 서명(8비트)을 장소 비중 위에 싣는다(총 28비트, 키는 음수가 되지 않는다). 서명이 같은 이웃 면만 합쳐진다.
        private const int PocKeyPlaceMask = (1 << 6) - 1;
        // 수면 윗면의 물가 거품 비트(1비트): 마른 땅·징검돌과 맞닿은 물 칸. 합쳐도 물가 한 줄만 거품 표식을 받는다.
        private const int PocKeyFoamShift = PocKeyPlaceShift + 6;
        private const int PocKeyAoShift = PocKeyFoamShift + 1;

        // 이번 구획에서 키에 정점 AO 서명을 싣는지. 꺼져 있으면 서명은 항상 0 이라 병합이 예전과 같다.
        private bool _pocKeyAo;
        private Func<int, int, int, bool> _pocFineSolidFn;

        // 하위칸(칸 좌표 x 2 + 하위 번호) 고체 판정: 스킨 칸은 하위칸 비트, 아니면 굵은 칸 판정.
        private bool PocFineSolid(int fx, int fy, int fz)
        {
            int cx = fx >> 1;
            int cy = fy >> 1;
            int cz = fz >> 1;
            int mask = PocSkinAt(cx, cy, cz);
            if (mask >= 0)
            {
                return ((mask >> ((fx & 1) | ((fy & 1) << 1) | ((fz & 1) << 2))) & 1) != 0;
            }

            return PocCachedSolid(cx, cy, cz);
        }

        // 병합 사각형 하나를 메시에 더한다. 정점 AO 서명이 균일하지 않으면 합쳐진 면의 보간이 틀리므로 칸 하나씩 쪼개 서명을 그대로 준다.
        private void AddPocQuad(MeshBuilder builder, VoxelQuad quad, float offset, Vector3 frameRight, Vector3 frameUp, Vector3 frameForward, float unit)
        {
            int color = quad.Key & PocKeyColorMask;
            int place = (quad.Key >> PocKeyPlaceShift) & PocKeyPlaceMask;
            int ao = quad.Key >> PocKeyAoShift;
            bool foam = ((quad.Key >> PocKeyFoamShift) & 1) != 0;
            // 호수 바닥(위가 파낸 물 칸)은 수면이 아니므로 물결·반짝임·거품 표식을 달지 않는다. 수면은 별도 물 면 메시가 맡는다.
            Int3 upNormal = VoxelFaceMesher.Normal(quad.Direction);
            bool markWater = !_surface.IsLakeCarvedCell(new Int3(quad.Cell.X + upNormal.X, quad.Cell.Y + upNormal.Y, quad.Cell.Z + upNormal.Z), out _);
            if (!markWater)
            {
                foam = false;
            }

            if (_pocKeyAo && quad.Width * quad.Height > 1 && !VoxelAmbientOcclusion.IsUniform(ao))
            {
                VoxelAmbientOcclusion.Axes(quad.Direction, out Int3 a, out Int3 b);
                for (int i = 0; i < quad.Width; i++)
                {
                    for (int j = 0; j < quad.Height; j++)
                    {
                        var cell = new Int3(quad.Cell.X + (a.X * i) + (b.X * j), quad.Cell.Y + (a.Y * i) + (b.Y * j), quad.Cell.Z + (a.Z * i) + (b.Z * j));
                        AddPocRect(builder, new VoxelQuad(cell, quad.Direction, 1, 1, quad.Key), color, place, ao, foam, markWater, offset, frameRight, frameUp, frameForward, unit);
                    }
                }

                return;
            }

            AddPocRect(builder, quad, color, place, ao, foam, markWater, offset, frameRight, frameUp, frameForward, unit);
        }

        // 마지막 PocFaceColor 호출이 정한 윗면 장소 비중(키 형식). 장소를 쓰지 않으면 0.
        private int _pocPlace;

        // 마지막 PocFaceColor 호출이 정한 수면 물가 거품 여부. 수면 윗면이 아니면 false.
        private bool _pocFoam;

        // 렌더 캐시의 세분화 칸 하위칸 비트(없으면 -1). 구획 둘레 1칸 밖은 읽지 않는다(없음 취급).
        private int PocSkinAt(int x, int y, int z)
        {
            int i = x - _pocCacheMin.X;
            int j = y - _pocCacheMin.Y;
            int k = z - _pocCacheMin.Z;
            if ((uint)i >= PocCacheSide || (uint)j >= PocCacheSide || (uint)k >= PocCacheSide)
            {
                return -1;
            }

            ushort v = _pocSkinWork[(((i * PocCacheSide) + j) * PocCacheSide) + k];
            return v == 0 ? -1 : v & 0xFF;
        }

        // 하위칸 면의 병합 키. 하위칸 좌표 (fx, fy, fz) 의 고체 하위칸이 가진 면이며, 색은 그 하위칸이 속한 큰 칸(공기였던 칸이면 담당 방향 아래 칸)으로 정한다.
        private int PocFineKey(int fx, int fy, int fz, VoxelFaceDirection direction)
        {
            var parent = new Int3(fx >> 1, fy >> 1, fz >> 1);
            Int3 owner = VoxelRegion.OwnerNormal(parent, _pocKeyWorld);
            if (!owner.Equals(_pocKeyMine))
            {
                return -1;
            }

            Int3 n = VoxelFaceMesher.Normal(direction);
            Int3 solidForColor = PocCachedSolid(parent.X, parent.Y, parent.Z) ? parent : new Int3(parent.X - owner.X, parent.Y - owner.Y, parent.Z - owner.Z);
            var air = new Int3(parent.X + n.X, parent.Y + n.Y, parent.Z + n.Z);
            _surface.FineColumnOf(new Int3(fx, fy, fz), out int fineU, out int fineV);
            int color = PocFaceColor(solidForColor, air, n, _pocKeyEdge, _pocKeyWorld, out BiomeKind biome, fineU, fineV);
            int ao = _pocKeyAo ? VoxelAmbientOcclusion.Signature(_pocFineSolidFn ??= PocFineSolid, fx, fy, fz, direction) : 0;
            return (ao << PocKeyAoShift) | ((_pocFoam ? 1 : 0) << PocKeyFoamShift) | (_pocPlace << PocKeyPlaceShift) | ((_pocKeyPerBiome ? 1 + (int)biome : 0) << PocKeyColorBits) | color;
        }

        // 병합 키: 담당 면이 아니면 -1, 맞으면 (군계 번호 << 10) | 색 번호(색 번호는 10비트: 시안 재질 번호가 255를 넘는다). 같은 키의 이웃 노출면만 합쳐진다.
        private int PocFaceKey(int x, int y, int z, VoxelFaceDirection direction)
        {
            var cell = new Int3(x, y, z);
            if (!VoxelRegion.OwnerNormal(cell, _pocKeyWorld).Equals(_pocKeyMine))
            {
                return -1;
            }

            Int3 n = VoxelFaceMesher.Normal(direction);
            var air = new Int3(x + n.X, y + n.Y, z + n.Z);
            int color = PocFaceColor(cell, air, n, _pocKeyEdge, _pocKeyWorld, out BiomeKind biome);
            int ao = _pocKeyAo ? VoxelAmbientOcclusion.Signature(_pocSolidFn ??= PocCachedSolid, x, y, z, direction) : 0;
            return (ao << PocKeyAoShift) | ((_pocFoam ? 1 : 0) << PocKeyFoamShift) | (_pocPlace << PocKeyPlaceShift) | ((_pocKeyPerBiome ? 1 + (int)biome : 0) << PocKeyColorBits) | color;
        }

        // 병합한 직사각형 면 하나를 메시에 더한다. 면 크기는 칸(=Refine 블록) 단위이고 UV 는 월드 연속이라 도트 밀도는 그대로다.
        private static void AddPocRect(MeshBuilder builder, VoxelQuad quad, int color, int place, int ao, bool foam, bool markWater, float offset, Vector3 frameRight, Vector3 frameUp, Vector3 frameForward, float unit, int waterKind = 0, float waterDepth01 = 0f, int edgeMask = 0)
        {
            Int3 n = VoxelFaceMesher.Normal(quad.Direction);
            var normal = new Vector3(n.X, n.Y, n.Z);
            Vector3 a = n.X != 0 ? Vector3.up : Vector3.right;
            Vector3 b = n.Z != 0 ? Vector3.up : Vector3.forward;
            if (n.Y != 0)
            {
                a = Vector3.right;
                b = Vector3.forward;
            }

            // 칸 k 의 중심은 (k + 0.5) * unit - 0.5 - offset (굵은 칸 unit = 1 이면 k - offset, 하위칸 unit = 0.5 이면 칸의 절반 크기).
            float shift = (0.5f * unit) - 0.5f - offset;
            Vector3 min = new Vector3((quad.Cell.X * unit) + shift, (quad.Cell.Y * unit) + shift, (quad.Cell.Z * unit) + shift);
            Vector3 center = min + (a * ((quad.Width - 1) * 0.5f * unit)) + (b * ((quad.Height - 1) * 0.5f * unit)) + (normal * (0.5f * unit));
            bool horizontal = Mathf.Abs(Vector3.Dot(normal, frameUp)) > 0.5f;
            Vector3 side = horizontal ? frameRight : frameUp;
            bool sideIsA = Mathf.Abs(Vector3.Dot(side, a)) > 0.5f;
            float sideLen = (sideIsA ? quad.Width : quad.Height) * unit;
            float otherLen = (sideIsA ? quad.Height : quad.Width) * unit;
            if (horizontal)
            {
                // 기존 열 경로는 윗면마다 면 정보(벽·낭떠러지 마스크)와 장소 비중을 싣는다. 합쳐진 윗면은 평평한 빈터로 읽게 한다. PROVISIONAL(확정 아님): 턱·나무 그늘 비중은 아직 없다.
                // 수면은 셰이더가 물 반짝임·거품을 읽도록 깊이 표식(소수부)을 싣는다. 물가(거품) 칸은 열 경로(WaterInfoFraction)와 같이 +0.2 다. PROVISIONAL(확정 아님)
                // waterKind: 물 면 메시는 물결 얼룩 같은 다른 색을 받은 칸에도 같은 표식을 달도록 얕음(1)·깊음(2)을 직접 준다.
                float waterMark = !markWater ? 0f
                    : waterKind == 1 ? 0.15f
                    : waterKind == 2 ? 0.25f
                    : color == WaterShallow ? 0.15f : color == WaterDeep ? 0.25f : 0f;
                if (foam && waterMark > 0f)
                {
                    waterMark += 0.2f;
                }

                // info.y: 호수 바닥 = -0.3(셰이더가 푸른 기운·빛무늬), 물 면 = 수심 0~0.4, 그 밖 = 0. 반올림하면 0 이라 기존 해석에는 영향이 없다.
                builder.Info = new Vector2(100f + edgeMask + waterMark, !markWater ? -0.3f : waterKind > 0 ? waterDepth01 * 0.4f : 0f);
                int decoded = place ^ PocPlaceOpenDefault;
                var weights = new Vector3((decoded & 3) / 3f, ((decoded >> 2) & 3) / 3f, ((decoded >> 4) & 3) / 3f);
                builder.SetPlaces(weights, weights, weights, weights);
            }

            if (builder.UseVertexAo)
            {
                builder.SetAo(a, b, ao);
            }

            builder.AddRect(center, normal, side, sideLen, otherLen, horizontal, color, Mathf.RoundToInt(sideLen * Refine), Mathf.RoundToInt(otherLen * Refine));
        }

        // 면의 색: 바깥 공기에 닿은 윗면은 지표색, 바깥 공기에 닿은 옆면은 깊이에 따라 풀옆·흙·돌, 굴 속은 굴 바닥·벽, 잘린 곳은 단면색.
        private int PocFaceColor(Int3 solid, Int3 air, Int3 normal, int edge, int world, out BiomeKind biome, int fineU = -1, int fineV = -1)
        {
            biome = BiomeKind.Grass;
            _pocPlace = 0;
            _pocFoam = false;
            bool cutAir = _pocCut != null && _pocCut.Contains(air) && _surface.IsSolidWorldCell(air);
            if (cutAir)
            {
                return CutCap;
            }

            int airDepth = _surface.DepthBelowGround(air);
            // 호수 바닥을 파낸 물 칸은 지면 아래여도 굴이 아니라 지표 공기다(바닥·벽을 굴 색으로 칠하지 않는다).
            bool carvedAir = _surface.IsLakeCarvedCell(air, out _);
            // 둥근 모서리 비탈에서는 지면 깊이 식(DepthOf - ReliefAt)이 칸 계단과 1칸쯤 어긋나므로 0~1칸은 지표 공기로 친다.
            bool outer = airDepth < PocCaveMinDepth || carvedAir;
            bool top = PocIsTop(solid, normal, edge, world);
            if (!outer)
            {
                return CaveSurfaceColor(solid, air, top);
            }

            // 열 좌표를 먼저 정한다(하위칸 면은 호출자가 준 세밀 열, 큰 칸 면은 칸의 첫 세밀 열).
            if (fineU < 0)
            {
                Int3 columnFace = _surface.WorldCellToFaceCell(solid);
                fineU = columnFace.X * Refine;
                fineV = columnFace.Z * Refine;
            }

            // 옛 열 방식은 군계·지표색을 열 꼭대기 층의 원본 칸(SourceColumn)으로 읽는다. 같은 칸을 써야 옛 지역 얼룩(장소 구분)이 그대로다.
            Int3 source = _surface.SourceColumn(fineU, fineV);

            // 군계 경계는 옛 열 방식과 같이 섞는다(디렉터 2026-12-18): 슬롯 경계는 노이즈로 옮긴 이웃 열(BlendCoords)에서 색을 읽고,
            // 모서리 띠는 모서리 너머 이웃 면 군계로 확률적으로 칠한다(TryBandMix). 높이·충돌은 원래 열 그대로다.
            BlendCoords(fineU, fineV, out int blendU, out int blendV);
            Int3 look = blendU == fineU && blendV == fineV ? source : _surface.SourceColumn(blendU, blendV);
            bool bandMixed = TryBandMix(fineU, fineV, out BiomeKind bandBiome);
            biome = _biomes == null ? BiomeKind.Grass : bandMixed ? bandBiome : SlotBiomeAt(look);

            if (top && carvedAir)
            {
                // 호수 바닥: 모두 밝은 모래색. 위에 반투명 물 면이 얹혀 물색과 깊이가 비친다(짙은 바닥은 심연처럼 보여 뺐다, 2026-12-19). PROVISIONAL(확정 아님)
                return ShoreSand;
            }

            if (top && !bandMixed)
            {
                int zoneFirst = PocZoneTopColor(solid, fineU, fineV);
                if (zoneFirst >= 0)
                {
                    return zoneFirst; // 윗면은 구역·물·물가가 눈·바위보다 먼저다(옛 열 방식과 같은 순서). 섞인 띠 열은 옛 방식처럼 구역색을 건너뛴다.
                }
            }

            // 시안 재질은 옛 열 방식처럼 시안 영역·시안 군계 열에서만 쓴다. 그 밖(호수 등)은 군계 지층 색을 쓴다.
            bool comp = _lookProfile != null
                && _lookProfile.ContainsOnFace(_surface.FaceNormal, fineU, fineV)
                && IsLookBiome(look);
            int columnHeight = _surface.HeightAt(fineU, fineV);
            bool volcano = biome == BiomeKind.Volcano;
            // 화산 시안 열은 옛 열 방식처럼 눈·바위 대신 시안 재질을 쓰고, 눈 높이면 재 덮개(밝은 톤)만 얹는다.
            bool ashCap = false;
            if (_surface.IsSnowHeight(columnHeight))
            {
                if (!(volcano && comp))
                {
                    return (volcano ? PC(PropColor.AshCap) : Snow) + (top ? 0 : Hash(solid, 3) % 3);
                }

                ashCap = true;
            }
            else if (columnHeight > _surface.RockHeight && !(volcano && comp))
            {
                return Rock + (top ? 0 : Hash(solid, 3) % 3);
            }

            if (top)
            {
                if (comp)
                {
                    _pocPlace = PocPlaceClass(fineU, fineV, source);
                    return TexturedToneColor(fineU, fineV, _surface.ZoneAt(fineU, fineV), ashCap, CompGrass);
                }

                return SurfaceColorFor(look, _scatter.BiomeAt(look), InTreeShadow(fineU, fineV), bandMixed ? bandBiome : null);
            }

            int soil = _surface.DepthBelowGround(solid);
            if (!comp && _biomes != null)
            {
                return StratumColor(biome, Mathf.Max(0, soil) * Refine, solid.Y);
            }

            if (soil <= 0)
            {
                return comp ? CompGrassSide + (solid.Y % 3) : Dirt + (solid.Y % 3);
            }

            if (soil < SoilDepth / Refine)
            {
                return (comp ? CompDirt : Dirt) + (solid.Y % 3);
            }

            return comp ? CompStone : Stone;
        }

        // 윗면 장소 비중(그늘·턱·빈터)을 키 형식(6비트, 기본값과 XOR)으로. 옛 열 방식과 같은 함수(PlaceBlendAt)를 큰 칸의 첫 세밀 열 꼭짓점에서 읽어 3단계로 줄인다.
        // 초원은 전부, 그 밖 군계는 바닥 그늘(그늘·빈터)만 쓰는 옛 규칙을 따른다. PROVISIONAL(확정 아님): 3단계 양자화.
        private int PocPlaceClass(int fineU, int fineV, Int3 source)
        {
            if (_lookProfile == null || !_lookProfile.MeadowPlaces || !_lookProfile.Graytail)
            {
                return 0;
            }

            bool full = UsePlaces(fineU, fineV, source);
            if (!full && !UsePlaceGround(fineU, fineV, source))
            {
                return 0;
            }

            MeadowBlend blend = PlaceBlendAt(fineU, fineV);
            float shade = blend.Shade;
            float foot = full ? blend.Foot : 0f;
            float open = blend.Open;
            if (!full)
            {
                BiomeKind slotBiome = SlotBiomeAt(source);
                open *= slotBiome == BiomeKind.Snow || slotBiome == BiomeKind.Ice ? 0f : 1f;
            }

            int value = Quantize3(shade) | (Quantize3(foot) << 2) | (Quantize3(open) << 4);
            return value ^ PocPlaceOpenDefault;
        }

        private static int Quantize3(float weight)
        {
            return Mathf.Clamp(Mathf.RoundToInt(weight * 3f), 0, 3);
        }

        // 지표 윗면의 구역·물·물가 색(없으면 -1). fineU/fineV 가 음수면 큰 칸의 첫 세밀 열을 쓴다.
        private int PocZoneTopColor(Int3 solid, int fineU, int fineV)
        {
            bool coarse = fineU < 0;
            if (fineU < 0)
            {
                Int3 face = _surface.WorldCellToFaceCell(solid);
                fineU = face.X * Refine;
                fineV = face.Z * Refine;
            }

            fineU = Mathf.Clamp(fineU, 0, _surface.Width - 1);
            fineV = Mathf.Clamp(fineV, 0, _surface.Width - 1);
            int waterDepth = _surface.WaterDepthAt(fineU, fineV);
            int color = PocZoneTopColorRaw(fineU, fineV, waterDepth);

            // 수면이면(구역 색 경로로 나온 수면 포함) 물가 거품 여부를 정한다: 큰 칸은 칸 폭(Refine 열)만큼 떨어진 이웃을, 하위칸은 바로 옆 열을 본다.
            if (waterDepth > 0 && (color == WaterShallow || color == WaterDeep))
            {
                int reach = coarse ? Refine : 1;
                _pocFoam = IsWaterEdgeNeighbor(fineU + reach, fineV) || IsWaterEdgeNeighbor(fineU - 1, fineV)
                    || IsWaterEdgeNeighbor(fineU, fineV + reach) || IsWaterEdgeNeighbor(fineU, fineV - 1);
            }

            return color;
        }

        private int PocZoneTopColorRaw(int fineU, int fineV, int waterDepth)
        {
            int zone = ZoneTopColor(fineU, fineV, waterDepth);
            if (zone >= 0)
            {
                return zone;
            }

            if (waterDepth > 0)
            {
                return waterDepth <= 2 ? WaterShallow : WaterDeep;
            }

            bool lake = _biomes == null || SlotBiomeAt(_surface.SourceColumn(fineU, fineV)) == BiomeKind.Lake;
            return _surface.IsShoreAt(fineU, fineV) && lake ? ShoreSand : -1;
        }

        // 면이 큐브 바깥 방향(그 칸의 "위")을 향하는가: 바깥 벡터에서 가장 큰 성분 축과 같은 방향이면 윗면이다.
        private static bool PocIsTop(Int3 cell, Int3 normal, int edge, int world)
        {
            int lo = edge;
            int hi = world - 1 - edge;
            int ox = cell.X < lo ? cell.X - lo : cell.X > hi ? cell.X - hi : 0;
            int oy = cell.Y < lo ? cell.Y - lo : cell.Y > hi ? cell.Y - hi : 0;
            int oz = cell.Z < lo ? cell.Z - lo : cell.Z > hi ? cell.Z - hi : 0;
            if (ox == 0 && oy == 0 && oz == 0)
            {
                Int3 owner = VoxelRegion.OwnerNormal(cell, world);
                return owner.Equals(normal);
            }

            int ax = Math.Abs(ox);
            int ay = Math.Abs(oy);
            int az = Math.Abs(oz);
            int max = Math.Max(ax, Math.Max(ay, az));
            return (normal.X != 0 && ax == max && Math.Sign(ox) == normal.X)
                || (normal.Y != 0 && ay == max && Math.Sign(oy) == normal.Y)
                || (normal.Z != 0 && az == max && Math.Sign(oz) == normal.Z);
        }

        // ---- 복셀 충돌(2차 PoC): 렌더와 같은 고체 판정·담당 면 규칙으로 만든 노출면 메시 충돌. 절단 기둥은 화면 전용이라 여기서는 쓰지 않는다. ----

        private readonly Dictionary<Vector3Int, GameObject> _pocCollision = new();
        private readonly List<Vector3Int> _pocCollisionQueue = new();
        private readonly List<Vector3> _pocColVerts = new();
        private readonly List<int> _pocColTris = new();
        private readonly List<VoxelQuad> _pocColQuads = new();
        private Func<int, int, int, bool> _pocColSolidFn;
        private Func<int, int, int, VoxelFaceDirection, int> _pocColKeyFn;
        private bool[] _pocColRaw;
        private ushort[] _pocColSkin;
        private readonly List<VoxelQuad> _pocColFineQuads = new();
        private Func<int, int, int, int> _pocColSkinFn;
        private Func<int, int, int, VoxelFaceDirection, int> _pocColFineKeyFn;
        private Int3 _pocColMin;
        private bool _pocCollisionStarted;

        /// <summary>복셀 충돌 구획이 모두 만들어졌는가(꺼져 있으면 항상 true).</summary>
        public bool PocCollisionReady => !VoxelPocSettings.Enabled || (_pocCollisionStarted && !PocCollisionPendingNear());

        // 스트리밍 중에는 창 가장자리에서 계속 새 구획이 대기열에 들어온다. 대기열이 하나라도 남았다고 걷기를 멈추면 구획 경계를 넘을 때마다 멈춘다(2026-12-19 확인).
        // 그래서 플레이어(초점) 둘레 두 구획 안에 아직 안 만든 구획이 있을 때만 "준비 안 됨"으로 본다. 창이 아직 새 초점을 따라오지 못했을 때도 준비 안 됨이다.
        private bool PocCollisionPendingNear()
        {
            if (!VoxelPocSettings.Streaming || !VoxelPocSettings.HasFocus)
            {
                return _pocCollisionQueue.Count > 0;
            }

            Vector3 f = VoxelPocSettings.Focus;
            var chunk = new Vector3Int(Mathf.FloorToInt(f.x / PocChunkCells), Mathf.FloorToInt(f.y / PocChunkCells), Mathf.FloorToInt(f.z / PocChunkCells));
            if (_pocWindowChunk != chunk || _pocWindowVersion != VoxelPocSettings.Version)
            {
                return true;
            }

            float limit = 2f * PocChunkCells;
            if (!PocWindowHasChunkNear(f, limit))
            {
                return true; // 초점 둘레에 요청된 구획이 하나도 없으면 충돌이 없는 것이지 준비된 것이 아니다(큐브를 뚫고 떨어지던 원인, 2026-12-19).
            }

            for (int i = 0; i < _pocCollisionQueue.Count; i++)
            {
                if (PocChunkDistance(_pocCollisionQueue[i], f) < limit * limit)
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
        public bool PocNearVisualReady
        {
            get
            {
                if (!VoxelPocSettings.Enabled)
                {
                    return true;
                }

                if (!VoxelPocSettings.Streaming || !VoxelPocSettings.HasFocus)
                {
                    return _pocQueue.Count == 0;
                }

                Vector3 f = VoxelPocSettings.Focus;
                var chunk = new Vector3Int(Mathf.FloorToInt(f.x / PocChunkCells), Mathf.FloorToInt(f.y / PocChunkCells), Mathf.FloorToInt(f.z / PocChunkCells));
                if (_pocWindowChunk != chunk || _pocWindowVersion != VoxelPocSettings.Version)
                {
                    return false;
                }

                float limit = 2f * PocChunkCells;
                if (!PocWindowHasChunkNear(f, limit))
                {
                    return false;
                }

                for (int i = 0; i < _pocQueue.Count; i++)
                {
                    if (PocChunkDistance(_pocQueue[i], f) < limit * limit)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        // 창이 요청한 구획(만들었거나 대기 중) 가운데 초점에서 limit 안에 드는 것이 하나라도 있는가.
        private bool PocWindowHasChunkNear(Vector3 focus, float limit)
        {
            foreach (Vector3Int key in _pocRequested)
            {
                if (PocChunkDistance(key, focus) < limit * limit)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>복셀 충돌 구획 수(진단용).</summary>
        public int PocCollisionChunkCount => _pocCollision.Count;

        // 이 기존 열 구획의 렌더·충돌을 복셀 PoC 가 대신하는가.
        private bool PocCoversChunk(Vector2Int key)
        {
            return PocHides(key);
        }

        private void ClearPocCollision()
        {
            foreach (GameObject go in _pocCollision.Values)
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

            _pocCollision.Clear();
            _pocCollisionStarted = false;
        }

        private void QueuePocCollisionAll()
        {
            VoxelRegion region = PocRegion;
            for (int x = region.Min.X / PocChunkCells; x <= region.Max.X / PocChunkCells; x++)
            {
                for (int y = region.Min.Y / PocChunkCells; y <= region.Max.Y / PocChunkCells; y++)
                {
                    for (int z = region.Min.Z / PocChunkCells; z <= region.Max.Z / PocChunkCells; z++)
                    {
                        _pocCollisionQueue.Add(new Vector3Int(x, y, z));
                    }
                }
            }

            _pocCollisionStarted = true;
        }

        private void ProcessPocCollisionQueue(float maxMilliseconds)
        {
            if (_pocCollisionQueue.Count == 0)
            {
                return;
            }

            long deadline = System.Diagnostics.Stopwatch.GetTimestamp()
                + (long)(maxMilliseconds * System.Diagnostics.Stopwatch.Frequency / 1000f);
            bool any = false;
            while (_pocCollisionQueue.Count > 0)
            {
                Vector3Int key = _pocCollisionQueue[0];
                if (!AdvancePocRaw(key, deadline))
                {
                    break; // 고체 판정이 아직 덜 끝났다: 다음 틱이 이어서 한다
                }

                _pocCollisionQueue.RemoveAt(0);
                any |= BuildPocCollisionChunk(key);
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

        private bool PocColCachedSolid(int x, int y, int z)
        {
            int i = x - _pocColMin.X;
            int j = y - _pocColMin.Y;
            int k = z - _pocColMin.Z;
            if ((uint)i >= PocCacheSide || (uint)j >= PocCacheSide || (uint)k >= PocCacheSide)
            {
                return _surface.IsSolidWorldCell(new Int3(x, y, z));
            }

            return _pocColRaw[(((i * PocCacheSide) + j) * PocCacheSide) + k];
        }

        // 충돌 캐시의 세분화 칸 하위칸 비트(없으면 -1). 절단 기둥은 화면 전용이라 여기서는 적용하지 않는다.
        private int PocColSkinAt(int x, int y, int z)
        {
            if (_pocColSkin == null)
            {
                return -1;
            }

            int i = x - _pocColMin.X;
            int j = y - _pocColMin.Y;
            int k = z - _pocColMin.Z;
            if ((uint)i >= PocCacheSide || (uint)j >= PocCacheSide || (uint)k >= PocCacheSide)
            {
                return -1;
            }

            ushort v = _pocColSkin[(((i * PocCacheSide) + j) * PocCacheSide) + k];
            return v == 0 ? -1 : v & 0xFF;
        }

        // 충돌 하위칸 면: 큰 칸 충돌과 같이 담당 면이면 0.
        private int PocColFineKey(int fx, int fy, int fz, VoxelFaceDirection direction)
        {
            return VoxelRegion.OwnerNormal(new Int3(fx >> 1, fy >> 1, fz >> 1), _pocKeyWorld).Equals(_pocKeyMine) ? 0 : -1;
        }

        private bool BuildPocCollisionChunk(Vector3Int key)
        {
            VoxelRegion region = PocRegion;
            int minX = key.x * PocChunkCells;
            int minY = key.y * PocChunkCells;
            int minZ = key.z * PocChunkCells;
            int x0 = Mathf.Max(minX, region.Min.X);
            int y0 = Mathf.Max(minY, region.Min.Y);
            int z0 = Mathf.Max(minZ, region.Min.Z);
            int x1 = Mathf.Min(minX + PocChunkCells - 1, region.Max.X);
            int y1 = Mathf.Min(minY + PocChunkCells - 1, region.Max.Y);
            int z1 = Mathf.Min(minZ + PocChunkCells - 1, region.Max.Z);
            if (x1 < x0 || y1 < y0 || z1 < z0)
            {
                return false;
            }

            bool[] raw = EnsurePocRaw(key, out ushort[] skinRaw);
            if (raw == null)
            {
                return false;
            }

            _pocColMin = new Int3(minX - 1, minY - 1, minZ - 1);
            _pocColRaw = raw;
            _pocColSkin = skinRaw;

            _pocColQuads.Clear();
            _pocKeyWorld = _surface.CoarseWidthInCells;
            _pocKeyMine = _surface.FaceNormal;
            _pocColSolidFn ??= PocColCachedSolid;
            _pocColKeyFn ??= PocColKey;
            _pocColSkinFn ??= PocColSkinAt;
            _pocColFineKeyFn ??= PocColFineKey;
            _pocColFineQuads.Clear();
            VoxelSkinMesher.Mesh(_pocColSolidFn, _pocColSkinFn, _pocColKeyFn, _pocColFineKeyFn, new Int3(x0, y0, z0), new Int3(x1 - x0 + 1, y1 - y0 + 1, z1 - z0 + 1), _pocColQuads, _pocColFineQuads);
            _pocColVerts.Clear();
            _pocColTris.Clear();
            float offset = (_pocKeyWorld - 1) * 0.5f;
            for (int q = 0; q < _pocColQuads.Count; q++)
            {
                AddPocCollisionQuad(_pocColQuads[q], offset, 1f);
            }

            for (int q = 0; q < _pocColFineQuads.Count; q++)
            {
                AddPocCollisionQuad(_pocColFineQuads[q], offset, 0.5f);
            }

            if (_pocColTris.Count == 0)
            {
                return false;
            }

            if (_collisionRoot == null)
            {
                _collisionRoot = new GameObject("Collision").transform;
                _collisionRoot.SetParent(_root, false);
                _collisionRoot.localRotation = Quaternion.Inverse(_viewRotation);
            }

            var go = new GameObject($"VoxelPoc Collision {key.x},{key.y},{key.z}") { layer = CollisionLayer };
            go.transform.SetParent(_collisionRoot, false);
            var mesh = new Mesh { name = "VoxelPocCollision", indexFormat = IndexFormat.UInt32 };
            mesh.SetVertices(_pocColVerts);
            mesh.SetTriangles(_pocColTris, 0);
            MeshCollider collider = go.AddComponent<MeshCollider>();
            collider.cookingOptions = MeshColliderCookingOptions.CookForFasterSimulation | MeshColliderCookingOptions.UseFastMidphase;
            collider.sharedMesh = mesh;
            _pocCollision[key] = go;
            return true;
        }

        // 충돌은 색 구분이 필요 없다: 담당 면이면 0, 아니면 -1. 같은 방향의 이웃 노출면이 모두 한 사각형으로 합쳐진다.
        private int PocColKey(int x, int y, int z, VoxelFaceDirection direction)
        {
            return VoxelRegion.OwnerNormal(new Int3(x, y, z), _pocKeyWorld).Equals(_pocKeyMine) ? 0 : -1;
        }

        // 병합한 직사각형 하나 = 충돌 사각형 하나. 바깥(공기 쪽)을 보도록 감는다.
        private void AddPocCollisionQuad(VoxelQuad face, float offset, float unit)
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
            int start = _pocColVerts.Count;
            _pocColVerts.Add(center - ha - hb);
            _pocColVerts.Add(center + ha - hb);
            _pocColVerts.Add(center + ha + hb);
            _pocColVerts.Add(center - ha + hb);
            bool flip = Vector3.Dot(Vector3.Cross(a, b), normal) > 0f; // 유니티 앞면은 시계 방향: 바깥 법선 = -cross(v1-v0, v2-v0)
            if (!flip)
            {
                _pocColTris.Add(start);
                _pocColTris.Add(start + 2);
                _pocColTris.Add(start + 1);
                _pocColTris.Add(start);
                _pocColTris.Add(start + 3);
                _pocColTris.Add(start + 2);
            }
            else
            {
                _pocColTris.Add(start);
                _pocColTris.Add(start + 1);
                _pocColTris.Add(start + 2);
                _pocColTris.Add(start);
                _pocColTris.Add(start + 2);
                _pocColTris.Add(start + 3);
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

        /// <summary>플레이어 면 좌표(세밀한 블록)를 알려 준다. PoC 의 단면 기둥 위치에 쓴다.</summary>
        internal void SetPocPlayer(float u, float v)
        {
            _pocPlayerU = u;
            _pocPlayerV = v;
            _pocPlayerValid = true;
        }
    }
}
