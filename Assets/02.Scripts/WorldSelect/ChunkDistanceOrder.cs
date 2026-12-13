using System.Collections.Generic;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>청크 번호를 <see cref="Center"/> 에서 가까운 순서로 정렬한다. 정렬마다 클로저를 만들지 않으려고 재사용한다.</summary>
    internal sealed class ChunkDistanceOrder : IComparer<Vector2Int>
    {
        /// <summary>거리를 재는 기준(청크 좌표).</summary>
        public Vector2 Center { get; set; }

        public int Compare(Vector2Int a, Vector2Int b)
        {
            float da = (a - Center).sqrMagnitude;
            float db = (b - Center).sqrMagnitude;
            return da.CompareTo(db);
        }
    }
}
