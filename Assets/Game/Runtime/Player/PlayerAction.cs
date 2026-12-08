namespace CUBE.Player
{
    /// <summary>플레이어 동작. 순서는 스프라이트 시트의 열 묶음 순서와 같다.</summary>
    public enum PlayerAction
    {
        Idle = 0,
        Walk = 1,
        Attack = 2,
        DashStart = 3,
        Cloud = 4,
        DashEnd = 5,
    }
}
