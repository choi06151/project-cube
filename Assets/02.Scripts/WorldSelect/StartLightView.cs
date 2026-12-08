using System;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 시작 빛 표시: 월드 칸에 고정된 발광 구와 점광원. 슬롯의 자식이 아니라서 층을 돌려도 제자리에 있다(PRD §1 3항).
    /// 어느 칸인지는 <see cref="StartLight"/> 가 정하고 이 클래스는 그리기만 한다.
    /// </summary>
    public sealed class StartLightView : IDisposable
    {
        // 슬롯 반 변 0.5 보다 조금 띄워 지형 위에 얹힌 모양으로 둔다.
        private const float Lift = 0.62f;

        private readonly Transform _transform;
        private readonly Material _material;
        private readonly Light _source;

        public StartLightView()
        {
            GameObject lightObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            lightObject.name = "StartLight";
            UnityEngine.Object.Destroy(lightObject.GetComponent<Collider>());
            _material = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { color = new Color(1f, 0.85f, 0.35f) };
            lightObject.GetComponent<Renderer>().sharedMaterial = _material;
            _transform = lightObject.transform;

            // 주변 큐브 윗면을 따뜻하게 비추는 점광원.
            var sourceObject = new GameObject("StartLightSource");
            sourceObject.transform.SetParent(_transform, false);
            _source = sourceObject.AddComponent<Light>();
            _source.type = LightType.Point;
            _source.color = new Color(1f, 0.8f, 0.4f);
            _source.range = 3.5f;
            _source.intensity = 3f;
        }

        public void SetActive(bool active)
        {
            _transform.gameObject.SetActive(active);
        }

        /// <summary>구를 빛 칸의 보이는 면 한 장 중심에 붙이고 은은히 깜빡이게 한다.</summary>
        /// <param name="cell">빛이 있는 월드 칸.</param>
        /// <param name="cellCenter">그 칸 중심의 화면 월드 좌표.</param>
        public void Show(Int3 cell, Vector3 cellCenter)
        {
            // 위 > 앞 -Z > 앞 -X 순으로 보이는 면을 고른다. 어느 칸의 빛인지 분명하게 한다.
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

            _transform.position = cellCenter + (normal * Lift);
            float pulse = 1f + (0.18f * Mathf.Sin(Time.time * 3f));
            _transform.localScale = Vector3.one * 0.38f * pulse;
            _source.intensity = 1.5f * pulse;
        }

        public void Dispose()
        {
            if (_material != null)
            {
                UnityEngine.Object.Destroy(_material);
            }

            if (_transform != null)
            {
                UnityEngine.Object.Destroy(_transform.gameObject);
            }
        }
    }
}
