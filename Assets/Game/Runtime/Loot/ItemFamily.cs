namespace CUBE.Loot
{
    /// <summary>
    /// 누적 아이템의 태그 세트 계열 10종(docs/design/누적-아이템-개편안.md 2절). 아이템의 첫 계열이 스탯 한 줄을 정한다.
    /// </summary>
    public enum ItemFamily
    {
        /// <summary>탄도: 투척·도탄·파편·반사.</summary>
        Ballistic,

        /// <summary>타격: 근접·비틀거림·처치.</summary>
        Strike,

        /// <summary>충격: 밀려남·벽 충돌·파문·강한 착지.</summary>
        Impact,

        /// <summary>포박: 끌림·고정·둔화·동결.</summary>
        Bind,

        /// <summary>뇌우: 젖음·방전.</summary>
        Storm,

        /// <summary>등불: 조명·소등·화상.</summary>
        Lantern,

        /// <summary>사냥: 표식·미끼·은폐·중독·아군.</summary>
        Hunt,

        /// <summary>수호: 보호막·막 파괴·피격·회복.</summary>
        Guard,

        /// <summary>활강: 낙하·발판·보행.</summary>
        Glide,

        /// <summary>순례: 면 횡단·경계 통과·탐지.</summary>
        Pilgrim,
    }
}
