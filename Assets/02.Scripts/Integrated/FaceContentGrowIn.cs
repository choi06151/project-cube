using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 면을 넘으면서 새로 만들어진 오브젝트(건물·상자·모닥불 등)를 팟 하고 나타내지 않고 제자리에서 서서히 키운다.
    /// 이웃 면 내용을 미리 만들어 두는 구조가 아니라서, 생기는 순간의 어색함을 줄이는 완충이다.
    /// PROVISIONAL(확정 아님): 시간은 시험값이다.
    /// </summary>
    internal sealed class FaceContentGrowIn : MonoBehaviour
    {
        private const float Seconds = 0.8f;
        private Vector3 _target;
        private float _elapsed;

        /// <summary><paramref name="parent"/> 의 자식 중 <paramref name="firstIndex"/> 번째부터 새로 생긴 것에 붙인다.</summary>
        public static void Apply(Transform parent, int firstIndex)
        {
            for (int i = firstIndex; i < parent.childCount; i++)
            {
                Transform child = parent.GetChild(i);
                if (child != null && child.GetComponent<FaceContentGrowIn>() == null)
                {
                    child.gameObject.AddComponent<FaceContentGrowIn>();
                }
            }
        }

        private void Awake()
        {
            _target = transform.localScale;
            transform.localScale = _target * 0.001f;
        }

        private void Update()
        {
            _elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(_elapsed / Seconds);
            float eased = t * t * (3f - (2f * t));
            transform.localScale = _target * Mathf.Max(0.001f, eased);
            if (t >= 1f)
            {
                transform.localScale = _target;
                Destroy(this);
            }
        }
    }
}
