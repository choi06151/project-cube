using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>표시할 시설 하나: 바닥 위치(화면 좌표), 종류, 이름.</summary>
    public readonly struct MapMarker
    {
        public MapMarker(Vector3 position, MapMarkerKind kind, string label)
        {
            Position = position;
            Kind = kind;
            Label = label;
        }

        /// <summary>시설 바닥 위치(확대 화면 좌표).</summary>
        public Vector3 Position { get; }

        public MapMarkerKind Kind { get; }

        /// <summary>표시 이름(예: "풍차 마을").</summary>
        public string Label { get; }

        /// <summary>종류별 표시 색. 미니맵과 화면 가장자리 표시가 같이 쓴다. PROVISIONAL(확정 아님).</summary>
        public static Color ColorOf(MapMarkerKind kind)
        {
            switch (kind)
            {
                case MapMarkerKind.Signature: return new Color(1.00f, 0.86f, 0.30f);
                case MapMarkerKind.Smithy: return new Color(0.70f, 0.86f, 1.00f);
                case MapMarkerKind.CampfireLit: return new Color(1.00f, 0.55f, 0.20f);
                case MapMarkerKind.Altar: return new Color(0.86f, 0.50f, 1.00f);
                case MapMarkerKind.Cave: return new Color(0.45f, 0.86f, 0.80f);
                default: return new Color(0.80f, 0.62f, 0.46f);
            }
        }
    }
}
