using System;

namespace CUBE.World
{
    /// <summary>
    /// 초원의 빈터·나무 그늘·턱 아래를 가르는 순수 계산. 시드나 좌표를 외우지 않고 나무 줄기와 보이는 지면의 높이 차만 읽으므로
    /// 어느 시드의 초원에서도 같은 원리로 나뉜다. 거리 단위는 상세 블록(0.5 월드). PROVISIONAL(확정 아님): 모든 거리는 시험값이다.
    /// </summary>
    public static class MeadowPlaces
    {
        /// <summary>이 값 이상 떨어지면 나무·턱의 영향이 없다고 본다.</summary>
        public const float Far = 1000f;

        // 나무 그늘: 줄기 중심에서 이 거리까지 완전한 흙, 그 뒤로 서서히 잔디.
        private const float ShadeFull = 4.5f;
        private const float ShadeEnd = 10f;

        // 턱 아래: 벽에서 이 거리까지 완전한 풀밭, 그 뒤로 서서히 빈터.
        private const float FootFull = 3f;
        private const float FootEnd = 7f;

        // 나무·턱 영향이 끝난 뒤 이만큼 더 나가면 빈터 한가운데다.
        private const float OpenRamp = 8f;

        // 턱 찾기: LedgeStep 칸 간격으로 LedgeSteps 번 훑어 MinRise 블록 이상 솟은 곳을 벽으로 본다.
        private const int LedgeStep = 2;
        private const int LedgeSteps = 3;
        private const float MinRise = 1.5f;

        // 벽 반대쪽이 이만큼 안에서 평평해야 "턱 아래 평지"다(계속 내려가는 비탈을 거른다).
        private const int FlatReach = 4;
        private const float FlatTolerance = 0.5f;

        private const float Diagonal = 1.41421356f;

        /// <summary>턱을 찾느라 읽는 가장 먼 이웃 칸 수.</summary>
        public const int Reach = LedgeStep * LedgeSteps;

        /// <summary>
        /// 열 (u, v) 가 낮은 쪽 평지일 때 가장 가까운 턱 벽까지의 거리(블록). 턱 위·비탈 중간·먼 평지면 <see cref="Far"/>.
        /// </summary>
        /// <param name="elevation">보이는 지면 높이(블록). <see cref="DetailSurface.GroundElevationAt"/>.</param>
        public static float LedgeDistance(Func<int, int, float> elevation, int u, int v)
        {
            if (elevation == null)
            {
                throw new ArgumentNullException(nameof(elevation));
            }

            float here = elevation(u, v);
            float best = Far;
            for (int du = -1; du <= 1; du++)
            {
                for (int dv = -1; dv <= 1; dv++)
                {
                    if (du == 0 && dv == 0)
                    {
                        continue;
                    }

                    float unit = du != 0 && dv != 0 ? Diagonal : 1f;
                    for (int step = 1; step <= LedgeSteps; step++)
                    {
                        int reach = step * LedgeStep;
                        if (reach * unit >= best)
                        {
                            break;
                        }

                        if (elevation(u + (du * reach), v + (dv * reach)) - here < MinRise)
                        {
                            continue;
                        }

                        if (Math.Abs(elevation(u - (du * FlatReach), v - (dv * FlatReach)) - here) <= FlatTolerance)
                        {
                            best = reach * unit;
                        }

                        break;
                    }
                }
            }

            return best;
        }

        /// <summary>나무 줄기 중심과 턱 벽까지의 거리로 장소 비중을 정한다.</summary>
        public static MeadowBlend Blend(float trunkDistance, float ledgeDistance)
        {
            float shade = 1f - SmoothStep(ShadeFull, ShadeEnd, trunkDistance);
            float foot = 1f - SmoothStep(FootFull, FootEnd, ledgeDistance);
            float open = Math.Min(
                SmoothStep(ShadeEnd, ShadeEnd + OpenRamp, trunkDistance),
                SmoothStep(FootFull, FootEnd + OpenRamp, ledgeDistance));
            return new MeadowBlend(shade, foot, open);
        }

        private static float SmoothStep(float from, float to, float value)
        {
            float t = Math.Min(1f, Math.Max(0f, (value - from) / (to - from)));
            return t * t * (3f - (2f * t));
        }
    }
}
