using UnityEngine;

namespace PixelPipeline
{
    /// <summary>Plays a pixelfx sprite sheet (frames sliced by the importer) on a SpriteRenderer.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class PixelSpriteAnimator : MonoBehaviour
    {
        public Sprite[] frames;
        public float fps = 30f;
        public bool loop = true;
        public bool playOnAwake = true;
        SpriteRenderer sr;
        float time;
        bool playing;

        void Awake() { sr = GetComponent<SpriteRenderer>(); playing = playOnAwake; Apply(0); }
        public void Play() { time = 0; playing = true; }

        void Update()
        {
            if (!playing || frames == null || frames.Length == 0) return;
            time += Time.deltaTime;
            int i = Mathf.FloorToInt(time * fps);
            if (i >= frames.Length) { if (loop) { i %= frames.Length; } else { i = frames.Length - 1; playing = false; } }
            Apply(i);
        }

        void Apply(int i) { if (frames != null && frames.Length > 0 && sr != null) sr.sprite = frames[Mathf.Clamp(i, 0, frames.Length - 1)]; }
    }
}
