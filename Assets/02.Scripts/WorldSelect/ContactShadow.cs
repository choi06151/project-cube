using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 상자(소품·건물 부품)가 바닥에 닿는 곳에 까는 접지 그림자 판. 구름 그늘 속에서도 상자가 바닥에 붙어 보이게 한다.
    /// 판은 부모의 위쪽 축(면 위쪽)에 눕혀 놓는다. PROVISIONAL(확정 아님): 여유 폭과 진하기는 시험값이다.
    /// </summary>
    public static class ContactShadow
    {
        /// <summary>상자 바닥보다 바깥으로 넓히는 폭(월드).</summary>
        public const float Margin = 0.7f;

        // 바닥에 닿았다고 보는 상자 밑면 높이(부모 로컬, 월드 단위).
        private const float GroundTolerance = 0.2f;

        // 바닥과 겹쳐 깜빡이지 않게 띄우는 높이.
        private const float Lift = 0.02f;

        private static Mesh _quad;
        private static Material _material;
        private static Material _footMaterial;

        // PROVISIONAL(확정 아님): 주인공 발밑 그림자는 햇빛 그림자와 이어져 하나로 보이게 옅게 둔다.
        private const float FootStrength = 0.45f;
        private const float FootSoftness = 0.45f;

        /// <summary>
        /// 부모 로컬 좌표의 상자(가운데 <paramref name="localCenter"/>, 크기 <paramref name="localSize"/>)가 부모 바닥(y = 0)에 닿아 있으면 밑에 그림자 판을 붙인다.
        /// 셰이더가 없거나 상자가 떠 있으면 아무것도 하지 않는다.
        /// </summary>
        public static GameObject AttachUnder(Transform parent, Vector3 localCenter, Vector3 localSize)
        {
            float bottom = localCenter.y - (localSize.y * 0.5f);
            if (Mathf.Abs(bottom) > GroundTolerance || !EnsureResources())
            {
                return null;
            }

            var shadow = new GameObject("ContactShadow");
            shadow.transform.SetParent(parent, false);
            shadow.transform.localPosition = new Vector3(localCenter.x, Lift, localCenter.z);
            shadow.transform.localRotation = Quaternion.identity;
            shadow.transform.localScale = new Vector3(localSize.x + (Margin * 2f), 1f, localSize.z + (Margin * 2f));
            shadow.AddComponent<MeshFilter>().sharedMesh = _quad;
            MeshRenderer renderer = shadow.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = _material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return shadow;
        }

        /// <summary>
        /// 움직이는 대상(주인공)이 직접 위치를 옮기는 접지 그림자 판. 위쪽 축에 눕혀 쓴다. 셰이더가 없으면 null.
        /// </summary>
        public static MeshRenderer CreateFree(string name)
        {
            if (!EnsureResources())
            {
                return null;
            }

            var shadow = new GameObject(name);
            shadow.AddComponent<MeshFilter>().sharedMesh = _quad;
            MeshRenderer renderer = shadow.AddComponent<MeshRenderer>();
            if (_footMaterial == null)
            {
                _footMaterial = new Material(_material) { name = "ContactShadowFoot" };
                _footMaterial.SetFloat("_Strength", FootStrength);
                _footMaterial.SetFloat("_Softness", FootSoftness);
            }

            renderer.sharedMaterial = _footMaterial;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return renderer;
        }

        private static bool EnsureResources()
        {
            if (_material == null)
            {
                Shader shader = Resources.Load<Shader>("Graytail/ContactShadow");
                if (shader == null || !shader.isSupported)
                {
                    return false;
                }

                _material = new Material(shader) { name = "ContactShadow" };
            }

            if (_quad == null)
            {
                _quad = new Mesh { name = "ContactShadowQuad" };
                _quad.SetVertices(new[] { new Vector3(-0.5f, 0f, -0.5f), new Vector3(0.5f, 0f, -0.5f), new Vector3(0.5f, 0f, 0.5f), new Vector3(-0.5f, 0f, 0.5f) });
                _quad.SetUVs(0, new[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f) });
                _quad.SetNormals(new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up });
                _quad.SetTriangles(new[] { 0, 2, 1, 0, 3, 2 }, 0);
                _quad.RecalculateBounds();
            }

            return true;
        }
    }
}
