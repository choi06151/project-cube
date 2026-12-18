namespace CUBE.Integrated
{
    /// <summary>플레이어 외형 방식 시험용 구분. PROVISIONAL(확정 아님): 채택 전까지 비교용이다.</summary>
    public enum PlayerBodyStyle
    {
        /// <summary>2D 도트 스프라이트 빌보드(시트 교체로 원래 탐험가·Ashen 후보를 모두 표시).</summary>
        Sprite = 0,

        /// <summary>블록(복셀) 조각으로 쌓은 3D 모델.</summary>
        VoxelModel = 1,

        /// <summary>각진 로우폴리 3D 모델에 뒷면 외곽선을 붙인 툰 느낌.</summary>
        LowPolyToon = 2,
    }
}
