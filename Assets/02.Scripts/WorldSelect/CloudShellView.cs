using System;
using System.Collections.Generic;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 세부 지형을 가리는 구름: 큐브 전체를 감싸는 이어진 한 겹(모서리가 둥근 상자)이며 시작 칸만 뚫린다(PRD §1 2항).
    /// 슬롯의 자식이 아니라 월드에 고정되어 층을 돌려도 제자리에 있다. 충돌체가 없어 클릭·끌기를 막지 않는다.
    /// </summary>
    public sealed class CloudShellView : IDisposable
    {
        // PROVISIONAL(확정 아님): 상자 겉에서 구름 바닥까지의 높이, 모서리 둥글기, 면당 분할 수.
        private const float Height = 0.05f;
        private const float Roundness = 0.28f;
        private const int Segments = 48;
        // 셰이더의 _Layers / _Grain 이상이어야 블록 윗부분이 잘리지 않는다.
        private const float Depth = 0.23f;

        private readonly GameObject _shell;
        private readonly Mesh _mesh;
        private readonly Material _material;
        private bool _active = true;

        /// <param name="parent">구름 오브젝트를 붙일 부모(큐브 중심).</param>
        public CloudShellView(Transform parent)
        {
            _material = new Material(Resources.Load<Shader>("Clouds/CloudShell"));
            float floorHalf = CubeRig.AssembledSpacing + 0.5f + Height;
            _material.SetFloat("_Core", floorHalf - Roundness);
            _material.SetFloat("_Radius", Roundness);
            _mesh = BuildShell(floorHalf + Depth, Roundness + Depth);
            _shell = new GameObject("CloudShell");
            _shell.transform.SetParent(parent, false);
            _shell.AddComponent<MeshFilter>().sharedMesh = _mesh;
            _shell.AddComponent<MeshRenderer>().sharedMaterial = _material;
        }

        /// <summary>슬롯 칸마다 날씨를 알려 구름이 날씨대로 보이게 한다(셰이더 번호: 칸 x + 3y + 9z).</summary>
        public void SetWeather(WeatherMap weather)
        {
            if (weather == null)
            {
                return;
            }

            var values = new float[CubePlacement.SlotCount];
            int length = CubePlacement.AxisLength;
            for (int z = 0; z < length; z++)
            {
                for (int y = 0; y < length; y++)
                {
                    for (int x = 0; x < length; x++)
                    {
                        values[x + (length * y) + (length * length * z)] = (float)weather.AtWorldCell(new Int3(x, y, z));
                    }
                }
            }

            _material.SetFloatArray("_Weather", values);
            _material.SetFloat("_Spacing", CubeRig.AssembledSpacing);
        }

        public void SetActive(bool active)
        {
            _active = active;
            _shell.SetActive(active);
        }

        /// <summary>구름을 뚫을 칸을 알린다.</summary>
        /// <param name="cellCenter">시작 칸 중심의 화면 월드 좌표.</param>
        /// <param name="faceNormal">뚫을 면의 방향.</param>
        /// <param name="assembled">큐브가 맞붙어 있는가. 벌려 보기에서는 구름을 숨긴다.</param>
        public void Show(Vector3 cellCenter, Vector3 faceNormal, bool assembled)
        {
            _shell.SetActive(_active && assembled);
            _material.SetVector("_Center", cellCenter);
            _material.SetVector("_Normal", faceNormal);
        }

        public void Dispose()
        {
            UnityEngine.Object.Destroy(_mesh);
            UnityEngine.Object.Destroy(_material);
        }

        // 여섯 면의 격자를 둥근 상자에 붙인다. 이웃 면의 가장자리는 위치와 법선이 같아 부풀려도 벌어지지 않는다.
        private static Mesh BuildShell(float half, float roundness)
        {
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>();
            float inner = half - roundness;
            for (int axis = 0; axis < 3; axis++)
            {
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    int first = vertices.Count;
                    for (int row = 0; row <= Segments; row++)
                    {
                        for (int column = 0; column <= Segments; column++)
                        {
                            Vector3 flat = Vector3.zero;
                            flat[axis] = sign * half;
                            flat[(axis + 1) % 3] = Mathf.Lerp(-half, half, column / (float)Segments);
                            flat[(axis + 2) % 3] = Mathf.Lerp(-half, half, row / (float)Segments);

                            var core = new Vector3(
                                Mathf.Clamp(flat.x, -inner, inner),
                                Mathf.Clamp(flat.y, -inner, inner),
                                Mathf.Clamp(flat.z, -inner, inner));
                            Vector3 normal = (flat - core).normalized;
                            vertices.Add(core + (normal * roundness));
                            normals.Add(normal);
                        }
                    }

                    for (int row = 0; row < Segments; row++)
                    {
                        for (int column = 0; column < Segments; column++)
                        {
                            int a = first + (row * (Segments + 1)) + column;
                            int b = a + 1;
                            int c = a + Segments + 2;
                            int d = a + Segments + 1;
                            if (sign > 0)
                            {
                                triangles.AddRange(new[] { a, b, c, a, c, d });
                            }
                            else
                            {
                                triangles.AddRange(new[] { a, c, b, a, d, c });
                            }
                        }
                    }
                }
            }

            var mesh = new Mesh { name = "CloudShell" };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();

            // 떠다니는 동안 잘려 사라지지 않게 컬링 경계를 넉넉히 둔다.
            Bounds bounds = mesh.bounds;
            bounds.Expand(0.5f);
            mesh.bounds = bounds;
            return mesh;
        }
    }
}
