namespace CUBE.World
{
    /// <summary>슬롯의 지형 성격. 군계와는 별개이고 슬롯과 함께 움직인다(디렉터 결정 2026-12-09).</summary>
    public enum SlotTerrainStyle
    {
        /// <summary>완만한 언덕과 평원. 어디든 걸어 다닐 수 있다.</summary>
        Gentle,

        /// <summary>절벽과 골짜기가 뚜렷한 험한 지형. 군데군데 비탈길이 있다.</summary>
        Rugged,
    }
}
