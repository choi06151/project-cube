using System;
using System.Collections.Generic;
using CUBE.Shared;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 플레이어 외형 시험용 3D 모델(코드로 조립). Ashen Manifestation 원화를 단순화한 형태: 후드 머리·찢긴 망토·떠 있는 대도·삼면 코어.
    /// 로컬 기준: +Y 위, +Z 앞, +X 오른쪽(대도), -X 왼쪽(코어), 키 약 1.7. 발이 원점이다.
    /// PROVISIONAL(확정 아님): 비교 시험용이며 채택 전에는 지우기 쉽게 한 파일에 둔다.
    /// </summary>
    public sealed class PlayerModel3D : IDisposable
    {
        private static readonly Color[] Ramp =
        {
            Hex("17131f"), Hex("241e33"), Hex("352d4b"), Hex("4d4468"), Hex("6a6089"), Hex("8d84ae"),
        };

        private static readonly Color Metal = Hex("b4aed0");
        private static readonly Color EyeWhite = Hex("f4f0ff");
        private static readonly Color CoreGreen = Hex("86dd74");
        private static readonly Color CoreOrange = Hex("f2a84c");
        private static readonly Color CoreBlue = Hex("6fa3f4");

        private readonly GameObject _root;
        private readonly PlayerBodyStyle _style;
        private readonly List<Material> _materials = new();
        private readonly List<Mesh> _meshes = new();
        private readonly List<Transform> _tails = new();
        private Material _outlineMaterial;
        private Transform _body;
        private Transform _sword;
        private Transform _core;
        private float _swordBaseY;
        private float _coreBaseY;

        private PlayerModel3D(Transform parent, PlayerBodyStyle style)
        {
            _style = style;
            _root = new GameObject(style == PlayerBodyStyle.VoxelModel ? "PlayerModelVoxel" : "PlayerModelLowPoly");
            _root.transform.SetParent(parent, false);
        }

        /// <summary>모델의 루트. 월드 위치·방향은 호출한 쪽이 정한다.</summary>
        public Transform Root => _root.transform;

        /// <summary>시험용 모델을 만든다. <paramref name="style"/> 이 <see cref="PlayerBodyStyle.Sprite"/> 면 null.</summary>
        public static PlayerModel3D Create(Transform parent, PlayerBodyStyle style)
        {
            if (style == PlayerBodyStyle.Sprite)
            {
                return null;
            }

            var model = new PlayerModel3D(parent, style);
            if (style == PlayerBodyStyle.VoxelModel)
            {
                model.BuildVoxel();
            }
            else
            {
                model.BuildLowPoly();
            }

            return model;
        }

        /// <summary>대기 호흡·부유·코어 회전. 이동 중이면 더 빠르고 크게 흔들린다.</summary>
        public void Tick(float time, bool moving)
        {
            float speed = moving ? 9f : 2.2f;
            float amplitude = moving ? 0.05f : 0.025f;
            _body.localPosition = new Vector3(0f, Mathf.Sin(time * speed) * amplitude, 0f);
            _sword.localPosition = new Vector3(_sword.localPosition.x, _swordBaseY + (Mathf.Sin((time * 1.8f) + 1f) * 0.05f), _sword.localPosition.z);
            _core.localPosition = new Vector3(_core.localPosition.x, _coreBaseY + (Mathf.Sin((time * 2.4f) + 2f) * 0.04f), _core.localPosition.z);
            _core.localRotation = Quaternion.Euler(0f, time * 70f, 0f);
            for (int i = 0; i < _tails.Count; i++)
            {
                float sway = Mathf.Sin((time * (moving ? 7f : 2f)) + i) * (moving ? 14f : 6f);
                _tails[i].localRotation = Quaternion.Euler(_tails[i].localEulerAngles.x, sway, _tails[i].localEulerAngles.z);
            }
        }

        public void Dispose()
        {
            foreach (Material material in _materials)
            {
                UnityEngine.Object.Destroy(material);
            }

            foreach (Mesh mesh in _meshes)
            {
                UnityEngine.Object.Destroy(mesh);
            }

            UnityEngine.Object.Destroy(_root);
        }

        // ---------- 복셀형: 블록 1칸 = 0.1 ----------
        private void BuildVoxel()
        {
            const float V = 0.1f;
            _body = NewGroup("body", _root.transform);

            Box(_body, "footL", new Vector3(-1.5f, 0.5f, 0.5f) * V, new Vector3(2f, 1f, 3f) * V, Ramp[2]);
            Box(_body, "footR", new Vector3(1.5f, 0.5f, 0.5f) * V, new Vector3(2f, 1f, 3f) * V, Ramp[3]);
            Box(_body, "cloakLow", new Vector3(0f, 3.5f, 0f) * V, new Vector3(7f, 5f, 5f) * V, Ramp[3]);
            Box(_body, "cloakMid", new Vector3(0f, 7.5f, 0f) * V, new Vector3(6f, 3f, 4.5f) * V, Ramp[3]);
            Box(_body, "collar", new Vector3(0f, 9.5f, 0.2f) * V, new Vector3(7f, 1.2f, 5.4f) * V, Ramp[4]);
            Box(_body, "head", new Vector3(0f, 12.5f, 0.3f) * V, new Vector3(6f, 5f, 5f) * V, Ramp[3]);
            Box(_body, "face", new Vector3(0f, 12.3f, 2.9f) * V, new Vector3(4f, 3f, 0.4f) * V, Ramp[0]);
            Box(_body, "eyeL", new Vector3(-1f, 12.4f, 3.15f) * V, new Vector3(1f, 1f, 0.3f) * V, EyeWhite, true);
            Box(_body, "eyeR", new Vector3(1f, 12.4f, 3.15f) * V, new Vector3(1f, 1f, 0.3f) * V, EyeWhite, true);
            Box(_body, "horn1", new Vector3(0f, 15.6f, -1.6f) * V, new Vector3(1.6f, 3.2f, 1.6f) * V, Ramp[3], false, new Vector3(-28f, 0f, 0f));
            Box(_body, "horn2", new Vector3(-1.6f, 14.9f, -2.3f) * V, new Vector3(1f, 2.6f, 1f) * V, Ramp[4], false, new Vector3(-38f, 0f, 12f));
            Box(_body, "horn3", new Vector3(1.6f, 14.9f, -2.3f) * V, new Vector3(1f, 2.6f, 1f) * V, Ramp[4], false, new Vector3(-38f, 0f, -12f));

            Transform tail1 = NewGroup("tail1", _body);
            Box(tail1, "t1", new Vector3(0f, 3f, -3.6f) * V, new Vector3(5f, 5f, 2f) * V, Ramp[2]);
            Transform tail2 = NewGroup("tail2", _body);
            Box(tail2, "t2", new Vector3(0f, 2f, -5.2f) * V, new Vector3(3f, 3f, 2f) * V, Ramp[1]);
            _tails.Add(tail1);
            _tails.Add(tail2);

            _sword = NewGroup("sword", _root.transform);
            _sword.localPosition = new Vector3(5.8f, 9f, 0.6f) * V;
            _sword.localRotation = Quaternion.Euler(0f, 0f, -8f);
            _swordBaseY = _sword.localPosition.y;
            Box(_sword, "blade", new Vector3(0f, 2.5f, 0f) * V, new Vector3(1.2f, 11f, 0.6f) * V, Metal);
            Box(_sword, "bladeShade", new Vector3(0.45f, 2.5f, 0f) * V, new Vector3(0.5f, 10.5f, 0.7f) * V, Ramp[4]);
            Box(_sword, "guard", new Vector3(0f, -3.4f, 0f) * V, new Vector3(3.6f, 0.8f, 1.3f) * V, Ramp[2]);
            Box(_sword, "hilt", new Vector3(0f, -5.4f, 0f) * V, new Vector3(0.9f, 2.8f, 0.9f) * V, Ramp[1]);
            Box(_sword, "pommel", new Vector3(0f, -7f, 0f) * V, new Vector3(1.5f, 1f, 1.5f) * V, Ramp[3]);

            BuildCore(V);
        }

        // ---------- 로우폴리·툰형: 실제 단위(키 1.7) ----------
        private void BuildLowPoly()
        {
            _body = NewGroup("body", _root.transform);

            Part(_body, "footL", Scaled(MakeBoxMesh(), new Vector3(0.14f, 0.1f, 0.26f)), new Vector3(-0.15f, 0.05f, 0.04f), Quaternion.identity, Ramp[2]);
            Part(_body, "footR", Scaled(MakeBoxMesh(), new Vector3(0.14f, 0.1f, 0.26f)), new Vector3(0.15f, 0.05f, 0.04f), Quaternion.identity, Ramp[3]);
            Part(_body, "cloak", MakeFrustum(7, 0.5f, 0.2f, 1.0f), new Vector3(0f, 0.1f, 0f), Quaternion.identity, Ramp[3]);
            Part(_body, "collar", MakeFrustum(7, 0.3f, 0.24f, 0.16f), new Vector3(0f, 1.02f, 0f), Quaternion.identity, Ramp[4]);
            Part(_body, "head", MakeIcosphere(0.3f), new Vector3(0f, 1.32f, 0.02f), Quaternion.identity, Ramp[3]);
            Part(_body, "face", Scaled(MakeBoxMesh(), new Vector3(0.3f, 0.2f, 0.06f)), new Vector3(0f, 1.3f, 0.26f), Quaternion.identity, Ramp[0], false);
            Part(_body, "eyeL", Scaled(MakeBoxMesh(), new Vector3(0.05f, 0.05f, 0.03f)), new Vector3(-0.07f, 1.32f, 0.3f), Quaternion.identity, EyeWhite, false, true);
            Part(_body, "eyeR", Scaled(MakeBoxMesh(), new Vector3(0.05f, 0.05f, 0.03f)), new Vector3(0.07f, 1.32f, 0.3f), Quaternion.identity, EyeWhite, false, true);
            Part(_body, "hood", MakeFrustum(5, 0.24f, 0f, 0.62f), new Vector3(0f, 1.46f, -0.12f), Quaternion.Euler(-72f, 0f, 0f), Ramp[3]);
            Part(_body, "horn2", MakeFrustum(4, 0.09f, 0f, 0.42f), new Vector3(-0.12f, 1.5f, -0.12f), Quaternion.Euler(-62f, 0f, 14f), Ramp[4]);
            Part(_body, "horn3", MakeFrustum(4, 0.09f, 0f, 0.42f), new Vector3(0.12f, 1.5f, -0.12f), Quaternion.Euler(-62f, 0f, -14f), Ramp[4]);

            for (int i = 0; i < 3; i++)
            {
                Transform tail = NewGroup($"tail{i}", _body);
                tail.localPosition = new Vector3((i - 1) * 0.2f, 0.12f, -0.28f);
                tail.localRotation = Quaternion.Euler(-100f + (i * 6f), 0f, 0f);
                Part(tail, $"tailMesh{i}", MakeFrustum(4, 0.1f, 0f, 0.55f), Vector3.zero, Quaternion.identity, Ramp[2]);
                _tails.Add(tail);
            }

            _sword = NewGroup("sword", _root.transform);
            _sword.localPosition = new Vector3(0.62f, 0.95f, 0.06f);
            _sword.localRotation = Quaternion.Euler(0f, 0f, -8f);
            _swordBaseY = _sword.localPosition.y;
            Part(_sword, "blade", Scaled(MakeBoxMesh(), new Vector3(0.13f, 0.92f, 0.045f)), new Vector3(0f, 0.2f, 0f), Quaternion.identity, Metal);
            Part(_sword, "tip", MakeFrustum(4, 0.09f, 0f, 0.22f), new Vector3(0f, 0.66f, 0f), Quaternion.Euler(0f, 45f, 0f), Metal);
            Part(_sword, "guard", Scaled(MakeBoxMesh(), new Vector3(0.38f, 0.07f, 0.12f)), new Vector3(0f, -0.28f, 0f), Quaternion.identity, Ramp[2]);
            Part(_sword, "hilt", Scaled(MakeBoxMesh(), new Vector3(0.08f, 0.26f, 0.08f)), new Vector3(0f, -0.46f, 0f), Quaternion.identity, Ramp[1]);

            BuildCore(0.1f);
        }

        private void BuildCore(float unit)
        {
            _core = NewGroup("core", _root.transform);
            _core.localPosition = new Vector3(-0.5f, 1.4f, 0f);
            _coreBaseY = _core.localPosition.y;
            float s = 2.4f * unit;
            float t = 0.3f * unit;
            Box(_core, "coreInner", Vector3.zero, new Vector3(s, s, s), Ramp[1]);
            Box(_core, "coreTop", new Vector3(0f, (s * 0.5f) + (t * 0.3f), 0f), new Vector3(s, t, s), CoreGreen);
            Box(_core, "coreFront", new Vector3(0f, 0f, (s * 0.5f) + (t * 0.3f)), new Vector3(s, s, t), CoreOrange);
            Box(_core, "coreRight", new Vector3((s * 0.5f) + (t * 0.3f), 0f, 0f), new Vector3(t, s, s), CoreBlue);
        }

        // ---------- 부품 ----------
        private static Transform NewGroup(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        private void Box(Transform parent, string name, Vector3 center, Vector3 size, Color color, bool glow = false, Vector3 euler = default)
        {
            Part(parent, name, Scaled(MakeBoxMesh(), size), center, Quaternion.Euler(euler), color, false, glow);
        }

        private static Mesh Scaled(Mesh mesh, Vector3 scale)
        {
            // 크기를 메쉬에 굽는다(자식 스케일로 두면 외곽선 복제본의 배율이 어긋난다).
            Vector3[] vertices = mesh.vertices;
            for (int i = 0; i < vertices.Length; i++)
            {
                vertices[i] = Vector3.Scale(vertices[i], scale);
            }

            mesh.vertices = vertices;
            mesh.RecalculateBounds();
            return mesh;
        }

        private void Part(Transform parent, string name, Mesh mesh, Vector3 position, Quaternion rotation, Color color, bool outline = true, bool glow = false)
        {
            _meshes.Add(mesh);
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localRotation = rotation;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = NewMaterial(color, glow);

            if (outline && _style == PlayerBodyStyle.LowPolyToon)
            {
                var shell = new GameObject(name + "Outline");
                shell.transform.SetParent(go.transform, false);
                shell.transform.localScale = Vector3.one * 1.1f;
                shell.AddComponent<MeshFilter>().sharedMesh = mesh;
                var shellRenderer = shell.AddComponent<MeshRenderer>();
                shellRenderer.sharedMaterial = OutlineMaterial();
                shellRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }

        private Material NewMaterial(Color color, bool glow)
        {
            var material = new Material(PipelineShaders.Lit);
            material.SetColor(ShaderIds.BaseColor, color);
            material.SetFloat(ShaderIds.Smoothness, 0.08f);
            material.SetFloat(ShaderIds.Metallic, 0f);
            if (glow)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor(ShaderIds.EmissionColor, color * 1.6f);
            }

            _materials.Add(material);
            return material;
        }

        private Material OutlineMaterial()
        {
            if (_outlineMaterial == null)
            {
                _outlineMaterial = new Material(PipelineShaders.Unlit);
                _outlineMaterial.SetColor(ShaderIds.BaseColor, Ramp[0]);
                _outlineMaterial.SetFloat("_Cull", 1f); // 앞면 제거 → 뒷면만 그려 외곽선이 된다.
                _materials.Add(_outlineMaterial);
            }

            return _outlineMaterial;
        }

        // ---------- 메쉬 ----------
        private static Mesh MakeBoxMesh()
        {
            // 한 변 1 의 면별 분리 상자(평면 음영).
            var tris = new List<Vector3>();
            void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
            {
                tris.Add(a);
                tris.Add(b);
                tris.Add(c);
                tris.Add(a);
                tris.Add(c);
                tris.Add(d);
            }

            Vector3 p000 = new(-0.5f, -0.5f, -0.5f), p100 = new(0.5f, -0.5f, -0.5f), p110 = new(0.5f, 0.5f, -0.5f), p010 = new(-0.5f, 0.5f, -0.5f);
            Vector3 p001 = new(-0.5f, -0.5f, 0.5f), p101 = new(0.5f, -0.5f, 0.5f), p111 = new(0.5f, 0.5f, 0.5f), p011 = new(-0.5f, 0.5f, 0.5f);
            Quad(p001, p011, p111, p101); // +Z 앞
            Quad(p100, p110, p010, p000); // -Z 뒤
            Quad(p101, p111, p110, p100); // +X
            Quad(p000, p010, p011, p001); // -X
            Quad(p011, p010, p110, p111); // +Y
            Quad(p000, p001, p101, p100); // -Y
            return FlatMesh(tris);
        }

        private static Mesh MakeFrustum(int sides, float bottomRadius, float topRadius, float height)
        {
            var tris = new List<Vector3>();
            for (int i = 0; i < sides; i++)
            {
                float a0 = i * Mathf.PI * 2f / sides;
                float a1 = (i + 1) * Mathf.PI * 2f / sides;
                var b0 = new Vector3(Mathf.Cos(a0) * bottomRadius, 0f, Mathf.Sin(a0) * bottomRadius);
                var b1 = new Vector3(Mathf.Cos(a1) * bottomRadius, 0f, Mathf.Sin(a1) * bottomRadius);
                var t0 = new Vector3(Mathf.Cos(a0) * topRadius, height, Mathf.Sin(a0) * topRadius);
                var t1 = new Vector3(Mathf.Cos(a1) * topRadius, height, Mathf.Sin(a1) * topRadius);
                tris.Add(b0);
                tris.Add(t0);
                tris.Add(b1);
                if (topRadius > 0f)
                {
                    tris.Add(b1);
                    tris.Add(t0);
                    tris.Add(t1);
                    tris.Add(new Vector3(0f, height, 0f));
                    tris.Add(t1);
                    tris.Add(t0);
                }

                tris.Add(Vector3.zero);
                tris.Add(b0);
                tris.Add(b1);
            }

            return FlatMesh(tris);
        }

        private static Mesh MakeIcosphere(float radius)
        {
            float t = (1f + Mathf.Sqrt(5f)) * 0.5f;
            Vector3[] v =
            {
                new(-1, t, 0), new(1, t, 0), new(-1, -t, 0), new(1, -t, 0),
                new(0, -1, t), new(0, 1, t), new(0, -1, -t), new(0, 1, -t),
                new(t, 0, -1), new(t, 0, 1), new(-t, 0, -1), new(-t, 0, 1),
            };
            int[] f =
            {
                0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8,
                3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1,
            };
            var tris = new List<Vector3>();
            for (int i = 0; i < f.Length; i += 3)
            {
                Vector3 a = v[f[i]].normalized * radius, b = v[f[i + 1]].normalized * radius, c = v[f[i + 2]].normalized * radius;
                if (Vector3.Dot(Vector3.Cross(b - a, c - a), a + b + c) < 0f)
                {
                    (b, c) = (c, b);
                }

                tris.Add(a);
                tris.Add(b);
                tris.Add(c);
            }

            return FlatMesh(tris);
        }

        private static Mesh FlatMesh(List<Vector3> triangleVertices)
        {
            var mesh = new Mesh { name = "PlayerModelPart" };
            var indices = new int[triangleVertices.Count];
            for (int i = 0; i < indices.Length; i++)
            {
                indices[i] = i;
            }

            mesh.SetVertices(triangleVertices);
            mesh.SetTriangles(indices, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Color Hex(string rgb)
        {
            return new Color(
                Convert.ToInt32(rgb.Substring(0, 2), 16) / 255f,
                Convert.ToInt32(rgb.Substring(2, 2), 16) / 255f,
                Convert.ToInt32(rgb.Substring(4, 2), 16) / 255f);
        }
    }
}
