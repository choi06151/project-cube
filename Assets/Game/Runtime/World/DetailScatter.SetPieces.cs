namespace CUBE.World
{
    /// <summary>
    /// 군계 전용 중간 크기 구조물 배치(순수 계산). 어느 자리에 무슨 구조물이 서는지만 정하고 모양은 뷰가 만든다.
    /// 원본 칸 좌표의 해시만 읽어 슬롯을 돌려도 함께 움직인다. PROVISIONAL(확정 아님): 모든 값은 시험값이다.
    /// </summary>
    public sealed partial class DetailScatter
    {
        private const int SaltSetPiece = 141;
        private const int SaltSetPieceKind = 142;

        // 구조물 자리 후보 하나가 구조물이 될 확률(1/1000). 자리 후보는 뷰가 넓은 격자(한 칸 36열)마다 하나씩 준다.
        private const int SetPiecePermille = 300;

        /// <summary>
        /// 구조물 자리 후보(원본 칸) 하나에 서는 그 군계 전용 구조물. 초원·숲과 소품이 서지 않는 구역에서는 <see cref="BiomeSetPiece.None"/> 이다.
        /// </summary>
        public BiomeSetPiece SetPieceAt(Int3 source, BiomeKind biome, SurfaceZone zone)
        {
            BiomeSetPiece[] kinds = BiomeSetPieces.KindsOf(biome);
            // 구조물은 평평하고 마른 바닥에만 선다(서리 둘레·사암 바닥·여울 제외).
            bool closed = zone == SurfaceZone.FrostRim || zone == SurfaceZone.Sandstone || zone == SurfaceZone.ShallowWater;
            if (kinds.Length == 0 || closed || !PropZoneOpen(biome, zone))
            {
                return BiomeSetPiece.None;
            }

            if (Hash(source.X, source.Y, source.Z, SaltSetPiece) % 1000 >= SetPiecePermille)
            {
                return BiomeSetPiece.None;
            }

            return kinds[Hash(source.X, source.Y, source.Z, SaltSetPieceKind) % kinds.Length];
        }
    }
}
