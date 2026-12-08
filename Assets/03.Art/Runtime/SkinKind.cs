namespace CUBE.Art
{
    /// <summary>복셀 한 칸에 입힐 외관 종류. 기능 쪽 지형 데이터는 이 값으로 변환해 <see cref="VoxelSkinProfile"/>를 쓴다.</summary>
    public enum SkinKind
    {
        Keep,
        Grass,
        Soil,
        DeepSoil,
        Rock,
        Snow,
        Trunk,
        Leaf,
    }
}
