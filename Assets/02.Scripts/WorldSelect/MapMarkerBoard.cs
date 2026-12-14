using System.Collections.Generic;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 지금 면의 표시할 시설 목록. 탐험 진행자(통합 전투)가 매 프레임 채우고, 미니맵·화면 가장자리 표시가 읽는다.
    /// 숨은 것(코어 입구)은 넣지 않는다(PRD: 탐험 전에는 어느 던전에 입구가 있는지 모른다).
    /// </summary>
    public sealed class MapMarkerBoard
    {
        private readonly List<MapMarker> _markers = new();

        public IReadOnlyList<MapMarker> Markers => _markers;

        public void Clear() => _markers.Clear();

        public void Add(Vector3 position, MapMarkerKind kind, string label) => _markers.Add(new MapMarker(position, kind, label));
    }
}
