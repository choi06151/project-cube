namespace CUBE.World
{
    /// <summary>
    /// 슬롯(노출 면)의 안정도. PRD "월드 안정도 시스템"(2026-12-11 확정).
    /// 값이 클수록 안정적이다.
    /// </summary>
    public enum WorldStability
    {
        /// <summary>정렬 조건을 충족하지 않는다.</summary>
        Unstable = 0,

        /// <summary>현재 슬롯이 동일 군계 세 칸의 직선에 속한다.</summary>
        PartiallyStable = 1,

        /// <summary>현재 슬롯이 완성된 면에 속한다.</summary>
        Stable = 2,

        /// <summary>여섯 면이 모두 완성되어 있다.</summary>
        Perfect = 3,
    }
}
