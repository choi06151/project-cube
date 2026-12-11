using System;

namespace CUBE.World
{
    /// <summary>숲 통나무·굵은 뿌리 엄폐물의 직선 투사체 차단 판정(지면 평면, 선분 대 회전 직사각형).</summary>
    public static class ProjectileCover
    {
        /// <summary>선분 (from → to) 가 통나무 직사각형과 겹치는가(끝점이 안에 있어도 겹친 것).</summary>
        public static bool Blocks(float fromX, float fromZ, float toX, float toZ, CoverLog log)
        {
            double cos = Math.Cos(-log.AngleRadians);
            double sin = Math.Sin(-log.AngleRadians);
            double ax = fromX - log.CenterX;
            double az = fromZ - log.CenterZ;
            double bx = toX - log.CenterX;
            double bz = toZ - log.CenterZ;
            double lax = (ax * cos) - (az * sin);
            double laz = (ax * sin) + (az * cos);
            double lbx = (bx * cos) - (bz * sin);
            double lbz = (bx * sin) + (bz * cos);

            // 통나무 로컬 좌표(길이 방향 x)에서 슬랩 교차.
            double t0 = 0.0;
            double t1 = 1.0;
            return Clip(lax, lbx - lax, log.HalfLength, ref t0, ref t1) && Clip(laz, lbz - laz, log.HalfThickness, ref t0, ref t1);
        }

        private static bool Clip(double start, double delta, double half, ref double t0, ref double t1)
        {
            if (Math.Abs(delta) < 1e-9)
            {
                return Math.Abs(start) <= half;
            }

            double near = (-half - start) / delta;
            double far = (half - start) / delta;
            if (near > far)
            {
                (near, far) = (far, near);
            }

            t0 = Math.Max(t0, near);
            t1 = Math.Min(t1, far);
            return t0 <= t1;
        }
    }
}
