namespace CUBE.Combat
{
    /// <summary>주무기가 땅이나 적에게 남긴 것의 종류.</summary>
    public enum WeaponZoneKind
    {
        /// <summary>들판을 접는 가위의 고랑(선분).</summary>
        Furrow,

        /// <summary>나이테 문장궁이 적 발밑에 새긴 고리.</summary>
        GrowthRing,

        /// <summary>꽂아 둔 백야의 장송기와 눈보라.</summary>
        Blizzard,

        /// <summary>해빙선의 박힌 끝. 손까지 줄이 이어진다.</summary>
        Anchor,

        /// <summary>칼데라의 심장추가 떨어진 자리의 불빛.</summary>
        EmberPool,

        /// <summary>소리로 적을 부르는 미끼(딱따구리 촉·모래 방울).</summary>
        Decoy,

        /// <summary>등갓 투구슬이 밝히는 바닥.</summary>
        LightPool,

        /// <summary>떠 있는 거꾸로 뜨는 등대.</summary>
        Lantern,

        /// <summary>빈별의 삼각금이 박은 결정.</summary>
        Crystal,

        /// <summary>부푼 말불버섯 미끼.</summary>
        Puffball,

        /// <summary>균사 직조틀이 적에게 꿴 실.</summary>
        Thread,

        /// <summary>유령등 우산의 포자 표식.</summary>
        SporeMark,

        /// <summary>모래시계 언월도가 공중에 남긴 모래 자국.</summary>
        EchoMark,

        /// <summary>아이템: 밟은 적을 적시거나 느리게 하는 바닥(눈물·모래·비구름).</summary>
        Pool,

        /// <summary>아이템: 적이 밟으면 터지는 씨앗.</summary>
        Seed,

        /// <summary>아이템: 플레이어가 밟으면 회복하는 구슬.</summary>
        Orb,

        /// <summary>아이템: 플레이어 크기의 허수아비 미끼.</summary>
        Dummy,

        /// <summary>아이템: 첫 투척이 맞은 자리의 동전 자국.</summary>
        Coin,

        /// <summary>아이템: 적에게 묶인 끈.</summary>
        Tag,

        /// <summary>사냥꾼의 장궁이 맞힌 적에게 남긴 표식.</summary>
        HuntMark,

        /// <summary>가시 채찍이 후려친 자리에 남은 가시밭.</summary>
        Thorns,

        /// <summary>빙상검이 미끄러지며 얼린 길. 밟은 적이 느려진다.</summary>
        IceTrail,

        /// <summary>화산 무기가 남긴 용암·불길. 밟은 적에게 불이 붙는다.</summary>
        LavaPool,

        /// <summary>물줄기 검이 남긴 소용돌이. 안의 적을 가운데로 모은다.</summary>
        Whirlpool,

        /// <summary>바다를 부르는 닻이 꽂힌 자리. 손까지 사슬이 이어지고, 다음 공격이 사슬을 당긴다.</summary>
        SeaAnchor,

        /// <summary>모래 군주의 홀이 일으킨 모래 병사(아군). 가까운 적을 치고 적의 주의를 끈다.</summary>
        SandSoldier,

        /// <summary>버섯 곤봉이 남긴 포자 구름. 안의 적이 느려진다(각성하면 번지며 중독시킨다).</summary>
        SporeCloud,

        /// <summary>대균류의 낫으로 쓰러뜨린 자리에 자란 버섯. 잠시 뒤 터지며 중독을 옮긴다.</summary>
        Mushroom,

        /// <summary>죽으면 무언가 일어나는 적에게 붙은 보이지 않는 표식(역병 독침·환각 폭발·버섯 병사).</summary>
        DeathMark,

        /// <summary>표시 전용: 휘두른 부채꼴.</summary>
        Slash,

        /// <summary>표시 전용: 퍼지는 고리.</summary>
        Ripple,

        /// <summary>표시 전용: 곧은 줄기(물줄기·현·줄톱).</summary>
        Beam,
    }
}
