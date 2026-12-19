using System.Collections.Generic;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>구획 메시를 쌓는 정점·면 버퍼와 곡면 기저.</summary>
    public sealed partial class DetailWorld
    {
        private sealed class MeshBuilder
        {
            private readonly List<Vector3> _vertices = new();
            private readonly List<Vector3> _normals = new();
            private readonly List<Vector2> _uvs = new();
            private readonly List<Vector2> _infos = new();
            private readonly List<Vector3> _places = new();
            private readonly Vector3[] _nextPlaces = new Vector3[4];
            private bool _hasPlaces;
            private readonly List<Vector3> _ledges = new();
            private readonly Vector3[] _nextLedges = new Vector3[4];
            private bool _hasLedges;
            private readonly List<int>[] _triangles;

            // 정점 AO: 켜면 정점마다 색 r 에 밝기(1 = 열림)를 싣는다. 단계(0~3)별 밝기. PROVISIONAL(확정 아님).
            private static readonly float[] AoBrightness = { 1f, 0.66f, 0.46f, 0.30f };
            private readonly List<Color> _aoColors = new();
            private readonly Vector3[] _aoCorners = new Vector3[4];
            private Vector3 _aoAxisA;
            private Vector3 _aoAxisB;
            private int _aoSignature = -1;

            /// <summary>true 면 면마다 정점 색(AO 밝기)을 함께 쓴다. 서명을 주지 않은 면은 열림(흰색)이다.</summary>
            public bool UseVertexAo { get; set; }

            /// <summary>
            /// 다음 면 한 장의 정점 AO. 서명은 <see cref="VoxelAmbientOcclusion.Signature"/> 형식이고, 축 a·b 는 서명이 쓴 접선 축(면과 같은 공간)이다.
            /// 쓰고 나면 해제된다.
            /// </summary>
            public void SetAo(Vector3 axisA, Vector3 axisB, int signature)
            {
                _aoAxisA = axisA;
                _aoAxisB = axisB;
                _aoSignature = signature;
            }

            /// <summary>지금까지 쌓은 정점 수.</summary>
            public int VertexCount => _vertices.Count;

            public float UvScale { get; set; } = 0.25f;

            /// <summary>이 번호 범위의 색(옆면)은 면 하나가 타일 한 장이 되는 UV 를 쓴다(칸 단위 도트 정렬). -1 이면 끈다.</summary>
            public int BlockUvFirst { get; set; } = -1;

            public int BlockUvLast { get; set; } = -1;

            /// <summary>true 면 면마다 두 번째 UV(면 정보)를 함께 쓴다. 시안 v3 셰이더가 절벽 윗선·접촉 음영에 읽는다.</summary>
            public bool UseSecondUv { get; set; }

            /// <summary>시안 재질 색(CompGrass 이후)에 더하는 번호. 열의 군계마다 다른 재질 벌을 고른다. 0 이면 끈다.</summary>
            public int ColorOffset { get; set; }

            /// <summary>다음 한 면에만 쓰는 면 정보. 쓰고 나면 (-1, -1)(정보 없음)으로 돌아간다.</summary>
            public Vector2 Info { get; set; } = NoInfo;

            private static readonly Vector2 NoInfo = new(-1f, -1f);

            /// <summary>다음 윗면 한 장의 초원 장소 비중(x = 나무 그늘, y = 턱 아래, z = 빈터). 이름은 (u, v) 쪽 꼭짓점이다.</summary>
            public void SetPlaces(Vector3 lowLow, Vector3 highLow, Vector3 lowHigh, Vector3 highHigh)
            {
                // AddFace 윗면의 꼭짓점 순서(v0..v3)와 같다: (u0, v1), (u1, v1), (u1, v0), (u0, v0).
                _nextPlaces[0] = lowHigh;
                _nextPlaces[1] = highHigh;
                _nextPlaces[2] = highLow;
                _nextPlaces[3] = lowLow;
                _hasPlaces = true;
            }

            /// <summary>다음 면 한 장의 초원 턱 값. 윗면은 (계단 비중, 구간, 변화 세기), 옆면은 (2 + 깊이 칸, 구간, 변화 세기)다.</summary>
            public void SetLedges(Vector3 lowLow, Vector3 highLow, Vector3 lowHigh, Vector3 highHigh)
            {
                _nextLedges[0] = lowHigh;
                _nextLedges[1] = highHigh;
                _nextLedges[2] = highLow;
                _nextLedges[3] = lowLow;
                _hasLedges = true;
            }

            public MeshBuilder(int colorCount)
            {
                _triangles = new List<int>[colorCount];
            }

            /// <summary>쌓은 면을 비운다. 목록 용량은 남겨 두어 다음 구획에서 다시 할당하지 않는다.</summary>
            public void Clear()
            {
                _vertices.Clear();
                _normals.Clear();
                _uvs.Clear();
                _infos.Clear();
                _places.Clear();
                _hasPlaces = false;
                _ledges.Clear();
                _hasLedges = false;
                _aoColors.Clear();
                _aoSignature = -1;
                Info = NoInfo;
                foreach (List<int> triangles in _triangles)
                {
                    triangles?.Clear();
                }
            }

            /// <summary>쌓인 면을 한 변 cell 인 칸으로 묶어, 칸마다 면을 감싸는 구를 가림 판정용으로 등록한다.</summary>
            public void AddSpheresTo(TreeFadeGroup group, float cell)
            {
                var buckets = new Dictionary<Vector3Int, Bounds>();
                for (int i = 0; i + 3 < _vertices.Count; i += 4)
                {
                    Vector3 center = (_vertices[i] + _vertices[i + 1] + _vertices[i + 2] + _vertices[i + 3]) * 0.25f;
                    Vector3Int key = Vector3Int.FloorToInt(center / cell);
                    if (!buckets.TryGetValue(key, out Bounds bounds))
                    {
                        bounds = new Bounds(center, Vector3.zero);
                    }

                    for (int corner = 0; corner < 4; corner++)
                    {
                        bounds.Encapsulate(_vertices[i + corner]);
                    }

                    buckets[key] = bounds;
                }

                foreach (Bounds bounds in buckets.Values)
                {
                    group.AddSphere(bounds.center, bounds.extents.magnitude);
                }
            }

            public void AddBox(Vector3 center, Vector3 size, int color, MeshBasis basis)
            {
                foreach (Vector3Int direction in Directions)
                {
                    if (direction != Vector3Int.down)
                    {
                        AddFace(center, size, direction, color, basis);
                    }
                }
            }

            public void AddBox(Vector3 center, float size, int color, MeshBasis basis)
            {
                foreach (Vector3Int direction in Directions)
                {
                    if (direction != Vector3Int.down)
                    {
                        AddFace(center, Vector3.one * size, direction, color, basis);
                    }
                }
            }

            public void AddFace(Vector3 boxCenter, Vector3 boxSize, Vector3Int direction, int color, MeshBasis basis)
            {
                boxSize *= BlockSize;
                Vector3 normal = basis.Transform(direction);
                Vector3 sideLocal = direction.y != 0 ? Vector3.right : Vector3.up;
                Vector3 side = basis.Transform(sideLocal);
                float normalSize = direction.x != 0 ? boxSize.x : direction.y != 0 ? boxSize.y : boxSize.z;
                float sideSize = sideLocal.x != 0f ? boxSize.x : sideLocal.y != 0f ? boxSize.y : boxSize.z;
                float otherSize = direction.y != 0 || direction.x != 0 ? boxSize.z : boxSize.x;
                Vector3 center = boxCenter + (normal * normalSize * 0.5f);
                AddRect(center, normal, side, sideSize, otherSize, direction.y != 0, color, 1, 1);
            }

            /// <summary>
            /// 면 하나(직사각형)를 더한다. <paramref name="faceCenter"/> 는 면 한가운데, side 는 면의 한 축(단위), other 는 법선×side 다.
            /// 병합한 큰 면은 sideTiles × otherTiles 장의 타일 UV 를 쓴다(칸 단위 타일 UV 색에서만 의미가 있다).
            /// </summary>
            public void AddRect(Vector3 faceCenter, Vector3 normal, Vector3 side, float sideSize, float otherSize, bool horizontal, int color, int sideTiles, int otherTiles)
            {
                Vector3 other = Vector3.Cross(normal, side).normalized;
                Vector3 halfSide = side * (sideSize * 0.5f);
                Vector3 halfOther = other * (otherSize * 0.5f);

                int start = _vertices.Count;
                Vector3 v0 = faceCenter - halfSide - halfOther;
                Vector3 v1 = faceCenter + halfSide - halfOther;
                Vector3 v2 = faceCenter + halfSide + halfOther;
                Vector3 v3 = faceCenter - halfSide + halfOther;
                _vertices.Add(v0);
                _vertices.Add(v1);
                _vertices.Add(v2);
                _vertices.Add(v3);

                // 월드 좌표 기준 연속 UV: 단차를 반으로 쪼개도 표면 픽셀 크기와 색 얼룩 배치가 동일하게 유지된다.
                Vector3 uAxis = horizontal ? side : other;
                Vector3 vAxis = horizontal ? other : side;
                float scale = UvScale;
                if (BlockUvFirst >= 0 && !horizontal && color >= BlockUvFirst && color <= BlockUvLast)
                {
                    // 면 하나 = 타일 한 장: 단차가 반 칸·한 칸이어도 풀 처마와 흙 층이 항상 같은 자리에서 시작한다.
                    _uvs.Add(new Vector2(0f, 0f));
                    _uvs.Add(new Vector2(0f, sideTiles));
                    _uvs.Add(new Vector2(otherTiles, sideTiles));
                    _uvs.Add(new Vector2(otherTiles, 0f));
                }
                else
                {
                    _uvs.Add(new Vector2(Vector3.Dot(v0, uAxis) * scale, Vector3.Dot(v0, vAxis) * scale));
                    _uvs.Add(new Vector2(Vector3.Dot(v1, uAxis) * scale, Vector3.Dot(v1, vAxis) * scale));
                    _uvs.Add(new Vector2(Vector3.Dot(v2, uAxis) * scale, Vector3.Dot(v2, vAxis) * scale));
                    _uvs.Add(new Vector2(Vector3.Dot(v3, uAxis) * scale, Vector3.Dot(v3, vAxis) * scale));
                }

                for (int i = 0; i < 4; i++)
                {
                    _normals.Add(normal);
                    if (UseSecondUv)
                    {
                        _infos.Add(Info);
                        _places.Add(_hasPlaces ? _nextPlaces[i] : Vector3.zero);
                        _ledges.Add(_hasLedges ? _nextLedges[i] : Vector3.zero);
                    }
                }

                Info = NoInfo;
                _hasPlaces = false;
                _hasLedges = false;

                if (UseVertexAo)
                {
                    _aoCorners[0] = v0;
                    _aoCorners[1] = v1;
                    _aoCorners[2] = v2;
                    _aoCorners[3] = v3;
                    for (int i = 0; i < 4; i++)
                    {
                        float brightness = 1f;
                        if (_aoSignature >= 0)
                        {
                            Vector3 offset = _aoCorners[i] - faceCenter;
                            int level = VoxelAmbientOcclusion.CornerOf(_aoSignature, Vector3.Dot(offset, _aoAxisA) >= 0f, Vector3.Dot(offset, _aoAxisB) >= 0f);
                            brightness = AoBrightness[level];
                        }

                        _aoColors.Add(new Color(brightness, brightness, brightness, 1f));
                    }

                    _aoSignature = -1;
                }

                int slot = ColorOffset != 0 && color >= CompGrass ? color + ColorOffset : color;
                List<int> triangles = _triangles[slot] ??= new List<int>();
                triangles.Add(start);
                triangles.Add(start + 1);
                triangles.Add(start + 2);
                triangles.Add(start);
                triangles.Add(start + 2);
                triangles.Add(start + 3);
            }

            /// <summary>쌓은 면으로 mesh 를 다시 채운다. usedColors 에는 쓴 색 번호(서브메시 순서)를 담는다.</summary>
            public void Build(Mesh mesh, List<int> usedColors)
            {
                mesh.Clear();
                mesh.SetVertices(_vertices);
                mesh.SetNormals(_normals);
                mesh.SetUVs(0, _uvs);
                if (UseSecondUv && _infos.Count == _vertices.Count)
                {
                    mesh.SetUVs(1, _infos);
                    mesh.SetUVs(2, _places);
                    mesh.SetUVs(3, _ledges);
                }

                if (UseVertexAo && _aoColors.Count == _vertices.Count)
                {
                    mesh.SetColors(_aoColors);
                }

                usedColors.Clear();
                for (int i = 0; i < _triangles.Length; i++)
                {
                    if (_triangles[i] != null && _triangles[i].Count > 0)
                    {
                        usedColors.Add(i);
                    }
                }

                mesh.subMeshCount = usedColors.Count;
                for (int i = 0; i < usedColors.Count; i++)
                {
                    mesh.SetTriangles(_triangles[usedColors[i]], i);
                }

                mesh.RecalculateBounds();
            }
        }

        private readonly struct MeshBasis
        {
            public MeshBasis(Vector3 right, Vector3 up, Vector3 forward)
            {
                Right = right;
                Up = up;
                Forward = forward;
            }

            private Vector3 Right { get; }
            public Vector3 Up { get; }
            private Vector3 Forward { get; }

            public Vector3 Transform(Vector3 local)
            {
                return (Right * local.x) + (Up * local.y) + (Forward * local.z);
            }
        }
    }
}
