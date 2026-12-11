using UnityEngine;

namespace CUBE.Workshop
{
    /// <summary>Scene 뷰에서 알아보고 옮길 수 있는 작업장 지점. 게임 화면에는 나오지 않는다.</summary>
    public sealed class WorkshopMarker : MonoBehaviour
    {
        private const float Radius = 0.7f;

        [SerializeField] private WorkshopMarkerKind _kind;

        public WorkshopMarkerKind Kind
        {
            get => _kind;
            set => _kind = value;
        }

        private void OnDrawGizmos()
        {
            Color color = _kind switch
            {
                WorkshopMarkerKind.PlayerStart => new Color(0.3f, 0.85f, 1f),
                WorkshopMarkerKind.ItemDrop => new Color(1f, 0.85f, 0.25f),
                _ => new Color(1f, 0.35f, 0.3f),
            };
            Vector3 position = transform.position;
            Gizmos.color = new Color(color.r, color.g, color.b, 0.35f);
            Gizmos.DrawSphere(position, Radius);
            Gizmos.color = color;
            Gizmos.DrawWireSphere(position, Radius);
            Gizmos.DrawLine(position, position + (Vector3.up * 2f));
#if UNITY_EDITOR
            var style = new GUIStyle { fontSize = 13, fontStyle = FontStyle.Bold, normal = { textColor = color } };
            UnityEditor.Handles.Label(position + (Vector3.up * 2.2f), name, style);
#endif
        }
    }
}
