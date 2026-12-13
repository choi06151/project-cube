namespace CUBE.Combat
{
    /// <summary>한 번의 공격에서 나간 탄들이 같이 쥐는 표식. 그중 하나가 대상을 다치게 하면 나머지는 닿아도 사라지기만 한다.</summary>
    public sealed class VolleyToken
    {
        public bool Spent { get; set; }
    }
}
