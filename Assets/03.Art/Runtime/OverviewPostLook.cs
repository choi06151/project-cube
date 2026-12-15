using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace CUBE.Art
{
    /// <summary>
    /// 큐브 전체 화면 전용 후처리: 용암·결정이 번지는 블룸, 약한 대비·채도, 그늘은 차갑게·빛은 따뜻하게, 가장자리 어둡힘.
    /// 슬롯 안(상세 지면)에서는 가중치를 0 으로 내려 탐험 화면 후처리와 겹치지 않는다.
    /// 2026-12-13 큐브 전체 화면 4차. PROVISIONAL(확정 아님): 모든 값은 시험값이다.
    /// </summary>
    public sealed class OverviewPostLook : IDisposable
    {
        private readonly GameObject _holder;
        private readonly Volume _volume;
        private readonly VolumeProfile _profile;

        /// <summary>후처리 볼륨을 만든다. 처음에는 꺼져 있고 <see cref="Tick"/> 이 켠다.</summary>
        public OverviewPostLook(Transform parent)
        {
            _profile = ScriptableObject.CreateInstance<VolumeProfile>();

            Bloom bloom = _profile.Add<Bloom>(true);
            bloom.threshold.value = 1.05f;
            bloom.intensity.value = 0.8f;
            bloom.scatter.value = 0.6f;

            ColorAdjustments color = _profile.Add<ColorAdjustments>(true);
            color.contrast.value = 10f;
            color.saturation.value = 8f;

            ShadowsMidtonesHighlights tones = _profile.Add<ShadowsMidtonesHighlights>(true);
            tones.shadows.value = new Vector4(0.94f, 0.97f, 1.08f, 0f);
            tones.highlights.value = new Vector4(1.04f, 1.01f, 0.96f, 0f);

            Vignette vignette = _profile.Add<Vignette>(true);
            vignette.intensity.value = 0.2f;
            vignette.smoothness.value = 0.5f;

            _holder = new GameObject("OverviewPostVolume");
            _holder.transform.SetParent(parent, false);
            _volume = _holder.AddComponent<Volume>();
            _volume.isGlobal = true;
            _volume.priority = 15f;
            _volume.weight = 0f;
            _volume.sharedProfile = _profile;
        }

        /// <summary>큐브 화면(확대 전환 포함)이면 켜고, 슬롯 안이면 끈다. 켤 때 카메라 후처리도 켠다.</summary>
        public void Tick(Camera camera, bool overview)
        {
            _volume.weight = overview ? 1f : 0f;
            if (!overview || camera == null)
            {
                return;
            }

            UniversalAdditionalCameraData data = camera.GetUniversalAdditionalCameraData();
            if (data != null && !data.renderPostProcessing)
            {
                data.renderPostProcessing = true;
            }
        }

        public void Dispose()
        {
            if (_holder != null)
            {
                Object.Destroy(_holder);
            }

            if (_profile != null)
            {
                Object.Destroy(_profile);
            }
        }
    }
}
