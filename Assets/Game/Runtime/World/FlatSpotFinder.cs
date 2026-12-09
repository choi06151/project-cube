using System;

namespace CUBE.World
{
    /// <summary>
    /// 싸울 자리 찾기: 시작점에서 가장 가까운, 높이가 똑같은 정사각형 평지의 가운데를 찾는다.
    /// </summary>
    public static class FlatSpotFinder
    {
        /// <param name="heightAt">열 (u, v) 의 지면 높이.</param>
        /// <param name="width">면 한 변의 블록 수. 정사각형은 이 안에 완전히 들어와야 한다.</param>
        /// <param name="startU">찾기 시작할 열.</param>
        /// <param name="startV">찾기 시작할 열.</param>
        /// <param name="size">평지 한 변의 블록 수.</param>
        /// <param name="maxDistance">시작점에서 가운데까지 찾아볼 최대 거리(블록).</param>
        /// <param name="centerU">찾은 평지의 가운데 열.</param>
        /// <param name="centerV">찾은 평지의 가운데 열.</param>
        public static bool TryFind(
            Func<int, int, int> heightAt, int width, int startU, int startV, int size, int maxDistance, out int centerU, out int centerV)
        {
            centerU = 0;
            centerV = 0;
            if (heightAt == null || size < 1 || size > width)
            {
                return false;
            }

            // 정사각형의 왼쪽 위 모서리(baseU, baseV)를 후보로 두고, 가운데가 시작점에 가장 가까운 것을 고른다.
            int half = size / 2;
            long best = long.MaxValue;
            bool found = false;
            int minU = Math.Max(0, startU - maxDistance - half);
            int maxU = Math.Min(width - size, startU + maxDistance - half);
            int minV = Math.Max(0, startV - maxDistance - half);
            int maxV = Math.Min(width - size, startV + maxDistance - half);
            for (int baseU = minU; baseU <= maxU; baseU++)
            {
                for (int baseV = minV; baseV <= maxV; baseV++)
                {
                    long du = baseU + half - startU;
                    long dv = baseV + half - startV;
                    long distance = (du * du) + (dv * dv);
                    if (distance >= best || distance > (long)maxDistance * maxDistance || !IsFlat(heightAt, baseU, baseV, size))
                    {
                        continue;
                    }

                    best = distance;
                    centerU = baseU + half;
                    centerV = baseV + half;
                    found = true;
                }
            }

            return found;
        }

        private static bool IsFlat(Func<int, int, int> heightAt, int baseU, int baseV, int size)
        {
            int height = heightAt(baseU, baseV);
            for (int u = 0; u < size; u++)
            {
                for (int v = 0; v < size; v++)
                {
                    if (heightAt(baseU + u, baseV + v) != height)
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
