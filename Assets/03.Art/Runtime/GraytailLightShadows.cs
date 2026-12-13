using UnityEngine;

namespace CUBE.Art
{
    /// <summary>
    /// 무드 조명(F12)의 가상 광원 중 주인공 가까운 몇 개에 그림자를 준다. 같은 자리에 그림자만 맡는 실제 URP 점광원을 두고,
    /// 지형 셰이더는 위치가 같은 URP 광원의 그림자 감쇠만 가져다 가상 광원 빛에 곱한다(빛 색·세기는 가상 광원 그대로).
    /// 그래서 줄기·수관·벽이 광원 빛을 가려 빛 웅덩이 안에 그림자가 진다. PROVISIONAL(확정 아님): 개수·편향은 시험값이다.
    /// </summary>
    internal sealed class GraytailLightShadows
    {
        /// <summary>그림자를 주는 광원 수(URP 점광원 그림자는 광원당 6면을 아틀라스에 그린다).</summary>
        /// <remarks>PROVISIONAL(확정 아님): 4개→2개(2026-12-13 최적화, 디렉터 승인). 가장 가까운 둘만 그림자를 주고 나머지는 빛만 준다.</remarks>
        public const int Count = 2;

        // 다른 URP Lit 재질을 거의 밝히지 않을 만큼만 둔다. 지형 셰이더는 이 빛을 쓰지 않고 그림자만 읽는다.
        private const float CarrierIntensity = 0.02f;
        private const float ShadowBias = 0.06f;
        private const float ShadowNormalBias = 0.5f;

        private readonly Light[] _lights = new Light[Count];
        private readonly Transform _host;

        public GraytailLightShadows(Transform host)
        {
            _host = host;
        }

        /// <summary>
        /// 가상 광원 목록에서 first 번째부터 Count 개(무드 조명은 주인공 광원 다음 가까운 순으로 이미 정렬돼 있다)를 실제 광원으로 옮긴다.
        /// </summary>
        /// <param name="positions">가상 광원 위치(xyz)와 반경(w).</param>
        /// <param name="first">무드 광원이 시작하는 칸.</param>
        /// <param name="count">무드 광원 수. 0 이면 모두 끈다.</param>
        public void Sync(Vector4[] positions, int first, int count)
        {
            for (int i = 0; i < Count; i++)
            {
                bool on = i < count;
                if (!on)
                {
                    if (_lights[i] != null && _lights[i].enabled)
                    {
                        _lights[i].enabled = false;
                    }

                    continue;
                }

                Light light = _lights[i] != null ? _lights[i] : Create(i);
                Vector4 p = positions[first + i];
                light.transform.position = new Vector3(p.x, p.y, p.z);
                light.range = Mathf.Max(0.5f, p.w);
                light.enabled = true;
            }
        }

        /// <summary>만든 광원을 지운다.</summary>
        public void Dispose()
        {
            for (int i = 0; i < Count; i++)
            {
                if (_lights[i] != null)
                {
                    Object.Destroy(_lights[i].gameObject);
                    _lights[i] = null;
                }
            }
        }

        private Light Create(int index)
        {
            var go = new GameObject($"MoodShadowLight{index}");
            go.transform.SetParent(_host, false);
            Light light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = Color.white;
            light.intensity = CarrierIntensity;
            // 파이프라인이 부드러운 그림자를 지원하지 않게 설정돼 있어 Soft 를 줘도 Hard 로 그려진다. 의도를 코드에 맞춘다.
            light.shadows = LightShadows.Hard;
            light.shadowStrength = 1f;
            light.shadowBias = ShadowBias;
            light.shadowNormalBias = ShadowNormalBias;
            light.renderMode = LightRenderMode.ForcePixel;
            _lights[index] = light;
            return light;
        }
    }
}
