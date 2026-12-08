using System;
using UnityEngine;

namespace PixelPipeline
{
    /// <summary>
    /// Scrolls pixelcore layers (layers.json) with the camera. Same math as the pixelcore engine:
    /// a layer of width w and parallax p is drawn at view px (i - floor(cam * p)), so its left edge sits at
    /// -cam*p relative to the left edge of the view when the camera has moved cam from its origin.
    /// </summary>
    [ExecuteAlways]
    public class ParallaxBackground : MonoBehaviour
    {
        [Serializable]
        public class Layer
        {
            public Transform transform;
            public float parallax = 1f;
            public int widthPx;
        }

        public Camera targetCamera;
        [Tooltip("Pixels per Unity unit used when the sprites were imported.")]
        public float pixelsPerUnit = 30f;
        [Tooltip("Width of the pixelcore frame in px (the view the layers were rendered for).")]
        public int frameWidthPx = 480;
        [Tooltip("World position of the camera at which the layers show the left end of the scene.")]
        public Vector2 origin;
        public Layer[] layers = Array.Empty<Layer>();

        /// <summary>How far the camera can travel (world units) before the layers run out.</summary>
        public float ScrollRange
        {
            get { return (SceneWidthPx - frameWidthPx) / pixelsPerUnit; }
        }

        /// <summary>Scene width in px = the width of the play layer (parallax 1), or the widest layer.</summary>
        public int SceneWidthPx
        {
            get
            {
                int w = frameWidthPx;
                foreach (var l in layers) if (Mathf.Approximately(l.parallax, 1f)) w = Mathf.Max(w, l.widthPx);
                return w;
            }
        }

        void LateUpdate()
        {
            var cam = targetCamera != null ? targetCamera : Camera.main;
            if (cam == null) return;
            float ppu = Mathf.Max(0.0001f, pixelsPerUnit);
            float halfW = frameWidthPx * 0.5f / ppu;
            float moved = cam.transform.position.x - origin.x;
            foreach (var l in layers)
            {
                if (l.transform == null) continue;
                float w = l.widthPx / ppu;
                float x = origin.x - halfW + w * 0.5f + moved * (1f - l.parallax);  // view left edge moves by `moved`; the layer's left edge sits moved*p left of it
                // snap to whole art pixels so the pixel grid never shimmers
                x = Mathf.Round(x * ppu) / ppu;
                var p = l.transform.position;
                l.transform.position = new Vector3(x, origin.y, p.z);
            }
        }
    }
}
