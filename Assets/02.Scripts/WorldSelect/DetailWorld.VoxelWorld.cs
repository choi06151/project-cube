using System;
using System.Collections.Generic;
using CUBE.Shared;
using CUBE.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 3차원 복셀 지형(2026-12-18 시험으로 시작해 기본 지형이 됨). 면과 무관한 큐브 칸(월드 칸) 고체·공기 판정(<see cref="DetailSurface.IsSolidWorldCell"/>)을
    /// 16칸 구획으로 읽어 노출면만 메시로 만든다(<see cref="VoxelFaceMesher"/>). 모든 정점이 같은 칸 격자 위라 면 모서리·높이 차에서 틈이 생길 수 없다.
    /// 기존 열 단위 메시는 지우지 않고 해당 구획의 렌더러만 끈다(<see cref="VoxelWorldSettings"/> 를 끄면 되돌아온다). 충돌 메시는 건드리지 않는다.
    /// 칸 하나의 담당 면은 하나(<see cref="VoxelRegion.OwnerNormal"/>)라 면마다 월드가 자기 칸만 그린다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        // PROVISIONAL(확정 아님): 시험 수치.
        private const int VoxelChunkCells = 16;
        private const int VoxelCutRadius = 7;
        private const int VoxelCutHeadroom = 3;
        private const int VoxelCutReach = 64;
        private const int VoxelCutSnap = 3;
        private const int VoxelCaveMinDepth = 2;
        private const int VoxelCacheSide = VoxelChunkCells + 2;

        private readonly Dictionary<Vector3Int, GameObject> _voxelChunks = new();
        private readonly List<Vector3Int> _voxelQueue = new();
        private readonly HashSet<Vector3Int> _voxelQueued = new();
        private readonly MeshBuilder _voxelBuilder = new(ExtendedPaletteCount);
        private readonly List<VoxelQuad> _voxelQuads = new();
        private Func<int, int, int, bool> _voxelSolidFn;
        private Func<int, int, int, VoxelFaceDirection, int> _voxelKeyFn;
        private int _voxelKeyWorld;
        private int _voxelKeyEdge;
        private Int3 _voxelKeyMine;
        private bool _voxelKeyPerBiome;
        private readonly List<int> _voxelUsed = new();
        private readonly bool[] _voxelSolid = new bool[VoxelCacheSide * VoxelCacheSide * VoxelCacheSide];
        private int _voxelVersion = -1;
        private VoxelCutColumn _voxelCut;
        private Int3 _voxelCacheMin;
        private readonly Dictionary<Vector3Int, (int Faces, int Vertices, int Triangles)> _voxelStats = new();
        private int _voxelFaceCount;
        private int _voxelVertexCount;
        private int _voxelTriangleCount;
        private double _voxelBuildMilliseconds;
        private int _voxelBuiltChunks;

        /// <summary>복셀 월드가 만든 구획 수·면·정점·삼각형·누적 생성 시간(진단·비교표용).</summary>
        public (int Chunks, int Faces, int Vertices, int Triangles, double BuildMilliseconds, int Built, int Queued) VoxelDiagnostics()
        {
            int faces = 0;
            int vertices = 0;
            int triangles = 0;
            foreach ((int f, int v, int t) in _voxelStats.Values)
            {
                faces += f;
                vertices += v;
                triangles += t;
            }

            return (_voxelChunks.Count, faces, vertices, triangles, _voxelBuildMilliseconds, _voxelBuiltChunks, _voxelQueue.Count);
        }

        /// <summary>복셀 영역 안의 구획이 모두 만들어졌는가.</summary>
        public bool VoxelIdle => _voxelQueue.Count == 0;

        // 스트리밍 때마다 부른다. 꺼져 있고 만든 것도 없으면 아무 일도 하지 않는다.
        private void TickVoxelWorld(float maxMilliseconds)
        {
            if (_voxelVersion != VoxelWorldSettings.Version)
            {
                ResetVoxelWorld();
            }

            if (!VoxelWorldSettings.Enabled)
            {
                return;
            }

            UpdateVoxelWindow();
            UpdateVoxelCut();
            ProcessVoxelCollisionQueue(maxMilliseconds > 0f ? maxMilliseconds : 8f);
            ProcessVoxelQueue(maxMilliseconds > 0f ? maxMilliseconds : 8f);
        }

        /// <summary>설정이 바뀐 것을 지금 이 월드에 적용한다(좌표계 전환·기존 구획 다시 만들기). 이미 적용했으면 아무 일도 하지 않는다.</summary>
        internal void ApplyVoxelWorldSettings()
        {
            if (_voxelVersion != VoxelWorldSettings.Version)
            {
                ResetVoxelWorld();
            }
        }

        // 켜진 동안 면 좌표를 큐브 칸 선형 공간으로 읽는다(렌더·충돌·플레이어가 한 공간). 끄면 기존 둥근 펼침으로 돌아간다.
        // 좌표 규칙이 바뀌므로 기존 구획 메시·충돌을 모두 다시 만든다.
        private void ApplyChartMode()
        {
            bool linear = VoxelWorldSettings.Enabled;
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

        private void ResetVoxelWorld()
        {
            _voxelDbgResets++;
            _voxelVersion = VoxelWorldSettings.Version;
            ApplyChartMode();
            foreach (GameObject chunk in _voxelChunks.Values)
            {
                DestroyVoxelChunk(chunk);
            }

            ClearVoxelCollision();
            _voxelCollisionQueue.Clear();

            _voxelChunks.Clear();
            _voxelQueue.Clear();
            _voxelQueued.Clear();
            _voxelRequested.Clear();
            _voxelStats.Clear();
            foreach (bool[] raw in _voxelRaw.Values)
            {
                _voxelRawPool.Push(raw);
            }

            _voxelRaw.Clear();
            foreach (ushort[] skinRaw in _voxelSkinRaw.Values)
            {
                _voxelSkinPool.Push(skinRaw);
            }

            _voxelSkinRaw.Clear();
            foreach (VoxelRawJob job in _voxelRawJobs.Values)
            {
                _voxelRawPool.Push(job.Raw);
                if (job.Skin != null)
                {
                    _voxelSkinPool.Push(job.Skin);
                }
            }

            _voxelRawJobs.Clear();
            _voxelUniform.Clear();
            _voxelWindowChunk = null;
            _voxelCut = null;
            _voxelFaceCount = 0;
            _voxelVertexCount = 0;
            _voxelTriangleCount = 0;
            _voxelBuildMilliseconds = 0;
            _voxelBuiltChunks = 0;
            if (VoxelWorldSettings.Enabled && !VoxelWorldSettings.Streaming)
            {
                QueueVoxelCollisionAll();
                VoxelRegion region = ActiveVoxelRegion;
                for (int x = region.Min.X / VoxelChunkCells; x <= region.Max.X / VoxelChunkCells; x++)
                {
                    for (int y = region.Min.Y / VoxelChunkCells; y <= region.Max.Y / VoxelChunkCells; y++)
                    {
                        for (int z = region.Min.Z / VoxelChunkCells; z <= region.Max.Z / VoxelChunkCells; z++)
                        {
                            QueueVoxel(new Vector3Int(x, y, z));
                        }
                    }
                }
            }

            RefreshOriginalChunkVisibility();
        }

        private static void DestroyVoxelChunk(GameObject chunk)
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

        private void QueueVoxel(Vector3Int key)
        {
            if (VoxelWorldSettings.Streaming && !_voxelRequested.Contains(key))
            {
                return; // 창 밖 구획은 단면이 닿아도 만들지 않는다
            }

            _voxelRequested.Add(key);
            if (_voxelQueued.Add(key))
            {
                _voxelQueue.Add(key);
            }
        }

        // 기존 구획 렌더러를 복셀 영역 안이면 끄고 밖이면 켠다(충돌·소품 빌보드는 그대로).
        private void RefreshOriginalChunkVisibility()
        {
            foreach (KeyValuePair<Vector2Int, GameObject> pair in _chunks)
            {
                if (pair.Value != null && pair.Value.TryGetComponent(out MeshRenderer renderer))
                {
                    renderer.enabled = !VoxelHides(pair.Key) || _voxelPropsOnlyChunks.Contains(pair.Key);
                }
            }
        }
    }
}
