using UnityEngine;

namespace PixelPipeline
{
    /// <summary>Ping-pongs the camera across a ParallaxBackground's scroll range (for checking the layers).</summary>
    public class ParallaxDemoPan : MonoBehaviour
    {
        public ParallaxBackground background;
        public float speed = 2f;      // world units per second
        public float? fixedX;         // set to freeze at a position (testing)
        float t;

        void LateUpdate()
        {
            if (background == null) return;
            float range = background.ScrollRange;
            float x;
            if (fixedX.HasValue) x = fixedX.Value;
            else { t += Time.deltaTime * speed; x = Mathf.PingPong(t, range); }
            var p = transform.position;
            transform.position = new Vector3(background.origin.x + x, p.y, p.z);
        }
    }
}
