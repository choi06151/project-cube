namespace CUBE.Loot
{
    /// <summary>누적·장착 아이템의 5등급(PRD). 표시 색은 화면 쪽 팔레트가 정한다.</summary>
    public enum ItemGrade
    {
        /// <summary>일반(회백색).</summary>
        Common,

        /// <summary>고급(파란색).</summary>
        Rare,

        /// <summary>영웅(보라색).</summary>
        Epic,

        /// <summary>전설(빨간색).</summary>
        Legendary,

        /// <summary>신화(노란색), 극희귀.</summary>
        Mythic,
    }
}
