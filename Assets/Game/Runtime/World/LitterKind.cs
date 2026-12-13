namespace CUBE.World
{
    /// <summary>블록 한 칸 위에 깔리는 작은 바닥 장식의 모양. 색은 군계가 정한다(화면 쪽).</summary>
    public enum LitterKind
    {
        /// <summary>없음.</summary>
        None = 0,

        /// <summary>작은 돌 한두 개.</summary>
        Pebble,

        /// <summary>가는 풀·잔가지가 선 것.</summary>
        Sprig,

        /// <summary>바닥에 붙은 납작한 조각(뼈·잎·껍질·재).</summary>
        Flake,

        /// <summary>바닥에 붙은 어두운 갈라진 금.</summary>
        Crack,

        /// <summary>아주 작은 점 서너 개(포자·결정 가루·불티 흔적).</summary>
        Specks,
    }
}
