using System;

namespace CUBE.World
{
    /// <summary>
    /// 둥근 모서리를 넘을 때 이웃 면에서 서는 발 높이를 구한다.
    /// 모서리 띠에서는 곡면 위(열 높이 = 렌더링 지면점)에 서므로, 양쪽 면이 같은 지면점을 공유해 월드 위치가 튀지 않는다.
    /// 면마다 복셀 열 높이는 크게 다르다(모서리 열은 급락) — 그 값은 위치가 아니라 "지면 위 오프셋 0"의 기준일 뿐이다.
    /// </summary>
    public static class EdgeHandoff
    {
        /// <summary>이웃 면의 도착 열에서 곡면 위에 서는 발 높이. 도착 열이 띠 밖이면 false.</summary>
        public static bool TryResolve(DetailSurface toSurface, FaceCrossing crossing, out int nextFeet)
        {
            if (toSurface == null)
            {
                throw new ArgumentNullException(nameof(toSurface));
            }

            nextFeet = 0;
            if (!toSurface.IsInEdgeBand(crossing.U, crossing.V))
            {
                return false;
            }

            nextFeet = toSurface.HeightAt((int)Math.Floor(crossing.U), (int)Math.Floor(crossing.V));
            return true;
        }
    }
}
