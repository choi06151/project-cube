using System.Collections.Generic;
using CUBE.Combat;
using UnityEngine;
using UnityEngine.Rendering;

namespace CUBE.Art
{
    /// <summary>
    /// <see cref="ArenaBlocks"/> 를 탐험 지형 셰이더(<c>VoxelDioramaGraytail</c>)가 읽는 메시로 바꾼다. 0번 = 윗면, 1번 = 옆면.
    /// 옆면에는 탐험의 턱과 같은 값을 넣어 풀이 넘어온 흙·돌 벽으로 그려진다.
    /// </summary>
    internal static class ArenaBlockMesh
    {
        // PROVISIONAL(확정 아님): 흙·돌이 섞이는 구간의 폭(월드 단위). 벽 전체가 한 무늬로 보이지 않게 한다.
        private const float PatchSize = 2.5f;
        private const float TopInfo = 100f;
        private const float WallLedge = 2f;

        private static readonly (int Column, int Row)[] Sides = { (1, 0), (-1, 0), (0, 1), (0, -1) };

        /// <summary>높이가 있는 칸만 만든다. <paramref name="baseY"/> 는 바닥 윗면 높이다.</summary>
        public static Mesh Build(ArenaBlocks blocks, float baseY)
        {
            var part = new Part();
            float cell = blocks.CellSize;
            for (int row = 0; row < blocks.Rows; row++)
            {
                for (int column = 0; column < blocks.Columns; column++)
                {
                    float height = blocks.HeightOf(column, row);
                    if (height <= 0f)
                    {
                        continue;
                    }

                    var corner = new Vector3(blocks.MinX + (column * cell), baseY, blocks.MinZ + (row * cell));
                    AddTop(part, blocks, column, row, corner + (Vector3.up * height));
                    foreach ((int dc, int dr) in Sides)
                    {
                        AddSide(part, corner, cell, height, blocks.HeightOf(column + dc, row + dr), new Vector3(dc, 0f, dr));
                    }
                }
            }

            return part.ToMesh();
        }

        private static void AddTop(Part part, ArenaBlocks blocks, int column, int row, Vector3 corner)
        {
            // 셰이더가 벽 밑 그늘과 낭떠러지 쪽 풀 처마를 그릴 수 있게 네 이웃의 높낮이를 비트로 준다.
            int higher = 0;
            int lower = 0;
            float height = blocks.HeightOf(column, row);
            for (int i = 0; i < Sides.Length; i++)
            {
                float side = blocks.HeightOf(column + Sides[i].Column, row + Sides[i].Row);
                higher |= side > height ? 1 << i : 0;
                lower |= side < height ? 1 << i : 0;
            }

            float cell = blocks.CellSize;
            part.Quad(0, corner, Vector3.right * cell, Vector3.forward * cell, Vector3.up,
                new Vector2(corner.x, corner.z), new Vector2(cell, cell), new Vector2(TopInfo + higher, lower), Vector3.zero);
        }

        private static void AddSide(Part part, Vector3 corner, float cell, float height, float neighbor, Vector3 normal)
        {
            // 바깥에서 봤을 때 오른쪽 방향. 보이는 면의 정점 순서가 윗면과 같아진다.
            Vector3 right = Vector3.Cross(Vector3.up, -normal);
            Vector3 center = corner + (new Vector3(cell, 0f, cell) * 0.5f);
            Vector3 origin = center + (normal * (cell * 0.5f)) - (right * (cell * 0.5f));
            int top = Mathf.RoundToInt(height / cell);
            for (int level = Mathf.RoundToInt(neighbor / cell); level < top; level++)
            {
                int below = top - 1 - level;
                float segment = Mathf.PerlinNoise((center.x / PatchSize) + 31.7f, (center.z / PatchSize) + 11.3f);
                float above = level - Mathf.RoundToInt(neighbor / cell);
                part.Quad(1, origin + (Vector3.up * (level * cell)), right * cell, Vector3.up * cell, normal,
                    Vector2.zero, Vector2.one, new Vector2(below, above), new Vector3(WallLedge + below, segment, 1f));
            }
        }

        private sealed class Part
        {
            private readonly List<Vector3> _vertices = new();
            private readonly List<Vector3> _normals = new();
            private readonly List<Vector2> _uvs = new();
            private readonly List<Vector2> _infos = new();
            private readonly List<Vector3> _ledges = new();
            private readonly List<int>[] _triangles = { new(), new() };

            public void Quad(int subMesh, Vector3 origin, Vector3 right, Vector3 up, Vector3 normal, Vector2 uv, Vector2 uvSize, Vector2 info, Vector3 ledge)
            {
                int start = _vertices.Count;
                _vertices.Add(origin);
                _vertices.Add(origin + up);
                _vertices.Add(origin + right + up);
                _vertices.Add(origin + right);
                _uvs.Add(uv);
                _uvs.Add(uv + new Vector2(0f, uvSize.y));
                _uvs.Add(uv + uvSize);
                _uvs.Add(uv + new Vector2(uvSize.x, 0f));
                for (int i = 0; i < 4; i++)
                {
                    _normals.Add(normal);
                    _infos.Add(info);
                    _ledges.Add(ledge);
                }

                foreach (int corner in new[] { 0, 1, 2, 0, 2, 3 })
                {
                    _triangles[subMesh].Add(start + corner);
                }
            }

            public Mesh ToMesh()
            {
                // 색인 형식을 바꾸면 서브메시 수가 처음으로 돌아가서 먼저 정한다.
                var mesh = new Mesh { name = "ArenaBlocks", indexFormat = IndexFormat.UInt32, subMeshCount = 2 };
                mesh.SetVertices(_vertices);
                mesh.SetNormals(_normals);
                mesh.SetUVs(0, _uvs);
                mesh.SetUVs(1, _infos);
                mesh.SetUVs(2, new List<Vector3>(new Vector3[_vertices.Count]));
                mesh.SetUVs(3, _ledges);
                mesh.SetTriangles(_triangles[0], 0);
                mesh.SetTriangles(_triangles[1], 1);
                mesh.RecalculateBounds();
                return mesh;
            }
        }
    }
}
