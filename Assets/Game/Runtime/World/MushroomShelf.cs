namespace CUBE.World
{
    /// <summary>
    /// 버섯 숲의 낮은 선반버섯 갓은 밟고 오를 수 있는 발판이다: 갓 윗면(<see cref="SurfaceZone.CapShelf"/>)으로는 일반 지면보다
    /// 한 블록 더 높은 단차를 오른다. PROVISIONAL(확정 아님).
    /// </summary>
    public static class MushroomShelf
    {
        /// <summary>도착 열의 구역에 따라 기본 오르기 높이에 더해 주는 블록 수.</summary>
        public static int ExtraClimb(SurfaceZone zone)
        {
            return zone == SurfaceZone.CapShelf ? 1 : 0;
        }
    }
}
