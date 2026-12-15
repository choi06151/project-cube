using System.Collections.Generic;
using CUBE.Audio;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 탐험 화면의 소리: 환경음 두 층(바탕 + 군계, 층마다 소스 두 개로 교차 페이드)과 발소리·점프·착지음.
    /// 무엇을 낼지는 Runtime 의 <see cref="AmbienceMix"/>, <see cref="FootstepSurface"/>, <see cref="FootstepCadence"/> 가 정한다.
    /// 클립은 <c>Assets/04.Audio/Resources/Audio/</c> 에서 읽는다.
    /// </summary>
    public sealed class ExplorationAudio : MonoBehaviour
    {
        private const string Root = "Audio/";
        private const int StepVariants = 3;

        // PROVISIONAL(확정 아님): 보폭·음량·페이드 시간은 2026-12-15 시험값.
        // 클립은 파일에서 크기를 맞춰 두었다(환경음 RMS -30dB, 발소리 50ms 최대 -20, 착지 -16, 점프 -22). 여기 음량은 그 위의 상대 비율.
        private const float StrideBlocks = 3.2f;
        private const float FadeSeconds = 1.5f;
        private const float StepVolume = 0.6f;
        private const float JumpVolume = 0.5f;
        private const float LandVolumeMin = 0.45f;
        private const float LandVolumeMax = 0.85f;
        private const float LandFullDrop = 3f;
        private const float MinLandDrop = 0.25f;
        private const float PitchJitter = 0.06f;

        // 면을 넘거나 순간이동하면 위치가 크게 튄다. 그 틱은 걸음으로 세지 않는다.
        private const float MaxBlocksPerTick = 4f;

        private readonly Dictionary<FootstepMaterial, AudioClip[]> _steps = new();
        private readonly Dictionary<FootstepMaterial, AudioClip> _lands = new();
        private readonly Dictionary<BiomeKind, AudioClip> _biomeLoops = new();
        private readonly Dictionary<AmbienceBase, AudioClip> _baseLoops = new();
        private readonly FootstepCadence _cadence = new(StrideBlocks);

        private AudioClip[] _jumps;
        private AudioSource _oneShots;
        private AmbienceLayer _baseLayer;
        private AmbienceLayer _biomeLayer;
        private Vector3 _lastPosition;
        private bool _hasLastPosition;
        private bool _wasGrounded = true;
        private int _lastStep = -1;
        private int _lastJump = -1;

        /// <summary><paramref name="parent"/> 아래에 소리 오브젝트를 만들고 클립을 읽는다. 장면에 귀가 없으면 <paramref name="camera"/> 에 단다.</summary>
        public static ExplorationAudio Create(Transform parent, Camera camera)
        {
            if (camera != null && FindAnyObjectByType<AudioListener>() == null)
            {
                camera.gameObject.AddComponent<AudioListener>();
            }

            var host = new GameObject("ExplorationAudio");
            host.transform.SetParent(parent, false);
            ExplorationAudio audio = host.AddComponent<ExplorationAudio>();
            audio.Load();
            return audio;
        }

        /// <summary>
        /// 한 프레임: 환경음 목표를 정해 페이드하고, 플레이어가 디딘 순간·뛴 순간·내려앉은 순간에 소리를 낸다.
        /// <paramref name="jumpPressed"/> 는 이번 프레임 점프 입력.
        /// </summary>
        public void Tick(DetailPlayer player, SlotExplorer explorer, bool jumpPressed, DayPeriod period, float deltaTime)
        {
            bool inCave = explorer.InCave;
            AmbienceMix mix = AmbienceMix.Evaluate(period, explorer.StandingWeather, inCave);
            _baseLayer.Set(Lookup(_baseLoops, mix.Base), mix.BaseVolume);
            _biomeLayer.Set(Lookup(_biomeLoops, explorer.StandingBiome), mix.BiomeVolume);
            _baseLayer.Fade(deltaTime / FadeSeconds);
            _biomeLayer.Fade(deltaTime / FadeSeconds);

            // 동굴 바닥은 지표 구역이 없다. 돌로 친다.
            FootstepMaterial material = inCave ? FootstepMaterial.Stone : FootstepSurface.Of(explorer.StandingBiome, explorer.StandingZone);
            bool grounded = !player.IsAirborne;

            if (jumpPressed && _wasGrounded)
            {
                _lastJump = PlayRandom(_jumps, _lastJump, JumpVolume);
            }

            if (player.JustLanded && player.LastAirDrop >= MinLandDrop)
            {
                float t = Mathf.Clamp01(player.LastAirDrop / LandFullDrop);
                PlayOne(Lookup(_lands, material), Mathf.Lerp(LandVolumeMin, LandVolumeMax, t));
            }

            float blocks = 0f;
            if (_hasLastPosition)
            {
                blocks = Vector3.Distance(player.Position, _lastPosition) / SlotScale.BlockSize;
                if (blocks > MaxBlocksPerTick)
                {
                    blocks = 0f;
                }
            }

            // 막 내려앉은 틱은 착지음이 대신한다.
            if (_cadence.Advance(blocks, grounded && !player.JustLanded) && _steps.TryGetValue(material, out AudioClip[] steps))
            {
                _lastStep = PlayRandom(steps, _lastStep, StepVolume);
            }

            _lastPosition = player.Position;
            _hasLastPosition = true;
            _wasGrounded = grounded;
        }

        private void Load()
        {
            foreach (FootstepMaterial material in System.Enum.GetValues(typeof(FootstepMaterial)))
            {
                var clips = new List<AudioClip>(StepVariants);
                for (int i = 1; i <= StepVariants; i++)
                {
                    AddIfFound(clips, $"{Root}Footsteps/{material}/Step_{material}_{i:00}");
                }

                _steps[material] = clips.ToArray();
                AudioClip land = Resources.Load<AudioClip>($"{Root}Footsteps/{material}/Land_{material}");
                if (land != null)
                {
                    _lands[material] = land;
                }
            }

            foreach (BiomeKind biome in System.Enum.GetValues(typeof(BiomeKind)))
            {
                AudioClip loop = Resources.Load<AudioClip>($"{Root}Ambience/Biome/Amb_Biome_{biome}");
                if (loop != null)
                {
                    _biomeLoops[biome] = loop;
                }
            }

            foreach (AmbienceBase layer in System.Enum.GetValues(typeof(AmbienceBase)))
            {
                AudioClip loop = Resources.Load<AudioClip>($"{Root}Ambience/Base/Amb_Base_{layer}");
                if (loop != null)
                {
                    _baseLoops[layer] = loop;
                }
            }

            var jumps = new List<AudioClip>(2);
            AddIfFound(jumps, $"{Root}Jump/Jump_01");
            AddIfFound(jumps, $"{Root}Jump/Jump_02");
            _jumps = jumps.ToArray();

            // PlayOneShot 의 음량은 소스 음량에 곱해진다. 원샷 소스는 1로 두고 소리마다 음량을 준다.
            _oneShots = NewSource("OneShots", false);
            _oneShots.volume = 1f;
            _baseLayer = new AmbienceLayer(NewSource("BaseA", true), NewSource("BaseB", true));
            _biomeLayer = new AmbienceLayer(NewSource("BiomeA", true), NewSource("BiomeB", true));
        }

        private static void AddIfFound(List<AudioClip> into, string path)
        {
            AudioClip clip = Resources.Load<AudioClip>(path);
            if (clip != null)
            {
                into.Add(clip);
            }
        }

        private static TValue Lookup<TKey, TValue>(Dictionary<TKey, TValue> table, TKey key)
            where TValue : class
        {
            return table.TryGetValue(key, out TValue value) ? value : null;
        }

        private AudioSource NewSource(string name, bool loop)
        {
            var child = new GameObject(name);
            child.transform.SetParent(transform, false);
            AudioSource source = child.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            source.volume = 0f;
            return source;
        }

        private int PlayRandom(AudioClip[] clips, int previous, float volume)
        {
            int pick = FootstepVariant.Pick(previous, clips != null ? clips.Length : 0, Random.value);
            if (pick >= 0)
            {
                PlayOne(clips[pick], volume);
            }

            return pick;
        }

        private void PlayOne(AudioClip clip, float volume)
        {
            if (clip == null)
            {
                return;
            }

            // PlayOneShot 은 소스의 피치를 따른다. 매번 살짝 바꿔 같은 클립이 덜 반복되게 들린다.
            _oneShots.pitch = 1f + Random.Range(-PitchJitter, PitchJitter);
            _oneShots.PlayOneShot(clip, volume);
        }

        /// <summary>환경음 한 층. 클립이 바뀌면 다른 소스에서 새 클립을 틀고 예전 소스를 줄인다.</summary>
        private sealed class AmbienceLayer
        {
            private readonly AudioSource _a;
            private readonly AudioSource _b;
            private AudioSource _active;
            private float _target;

            public AmbienceLayer(AudioSource a, AudioSource b)
            {
                _a = a;
                _b = b;
                _active = a;
            }

            public void Set(AudioClip clip, float volume)
            {
                _target = clip != null ? volume : 0f;
                if (clip == null || _active.clip == clip)
                {
                    return;
                }

                AudioSource next = _active == _a ? _b : _a;
                next.clip = clip;
                next.volume = 0f;

                // 시작 위치를 흩어 층마다 같은 마디가 겹쳐 들리지 않게 한다.
                next.time = Random.Range(0f, clip.length * 0.9f);
                next.Play();
                _active = next;
            }

            public void Fade(float step)
            {
                FadeSource(_active, _target, step);
                AudioSource idle = _active == _a ? _b : _a;
                FadeSource(idle, 0f, step);
                if (idle.isPlaying && idle.volume <= 0f)
                {
                    idle.Stop();
                    idle.clip = null;
                }
            }

            private static void FadeSource(AudioSource source, float target, float step)
            {
                source.volume = Mathf.MoveTowards(source.volume, target, step);
            }
        }
    }
}
