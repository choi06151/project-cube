using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 일섬 시험의 효과음(휘두름·타격·돌진). 클립은 <c>Assets/04.Audio/Resources/Audio/Combat/</c> 에서 읽는다.
    /// 음량·피치는 PROVISIONAL(확정 아님).
    /// </summary>
    internal sealed class IlseomAudio
    {
        private const string Root = "Audio/Combat/Sword_";
        private const float SwingVolume = 0.5f;
        private const float HeavyVolume = 0.65f;
        private const float HitVolume = 0.75f;
        private const float DashVolume = 0.7f;
        private const float PitchJitter = 0.05f;
        // 낮춰 틀수록 묵직하게 들린다.
        private const float SwingPitch = 0.94f;
        private const float HeavyPitch = 0.86f;
        private const float HitPitch = 0.85f;

        private readonly AudioClip _swing = Resources.Load<AudioClip>(Root + "Swing");
        private readonly AudioClip _heavy = Resources.Load<AudioClip>(Root + "Heavy");
        private readonly AudioClip _hit = Resources.Load<AudioClip>(Root + "Hit");
        private readonly AudioClip _dash = Resources.Load<AudioClip>(Root + "Dash");
        private readonly AudioSource _source;

        public IlseomAudio(Transform parent)
        {
            var child = new GameObject("IlseomAudio");
            child.transform.SetParent(parent, false);
            _source = child.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.spatialBlend = 0f;
        }

        public void Swing(bool heavy) => Play(heavy ? _heavy : _swing, heavy ? HeavyVolume : SwingVolume, heavy ? HeavyPitch : SwingPitch);

        public void Hit() => Play(_hit, HitVolume, HitPitch);

        public void Dash() => Play(_dash, DashVolume, 1f);

        private void Play(AudioClip clip, float volume, float pitch)
        {
            // 플레이어가 다시 만들어지면 소스도 함께 사라진다.
            if (clip == null || _source == null)
            {
                return;
            }

            _source.pitch = pitch + Random.Range(-PitchJitter, PitchJitter);
            _source.PlayOneShot(clip, volume);
        }
    }
}
