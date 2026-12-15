namespace CUBE.WorldSelect
{
    /// <summary>미니맵·화면 가장자리에 표시하는 시설 종류.</summary>
    public enum MapMarkerKind
    {
        /// <summary>군계 시그니처 건물.</summary>
        Signature,

        /// <summary>무기 강화 시설(대장장이 집).</summary>
        Smithy,

        /// <summary>꺼진 모닥불.</summary>
        Campfire,

        /// <summary>켜진 모닥불.</summary>
        CampfireLit,

        /// <summary>중간보스 제단.</summary>
        Altar,

        /// <summary>동굴 입구(개미굴·자연 동굴). 디렉터 요청 2026-12-15: 돌아다녀도 동굴이 안 보여서 표시를 둔다.</summary>
        Cave,
    }
}
