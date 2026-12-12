using System;
using System.Collections.Generic;

namespace CUBE.Loot
{
    /// <summary>
    /// 전체 9군계 누적 아이템 카탈로그: 9군계 × 20종(180종) + 공용 100종 = 280종.
    /// 기준: docs/design/누적-아이템-도감.md, docs/design/공용-누적-아이템-도감.md.
    /// </summary>
    public static class ThreeBiomeCatalogData
    {
        private static readonly (string Id, string Name, ItemPool Pool, string BiomeId)[] Entries =
        {
            // 초원 20종
            ("001", "고무 심장", ItemPool.Biome, "grass"),
            ("003", "산양의 마디뼈", ItemPool.Biome, "grass"),
            ("013", "제비꼬리 매듭", ItemPool.Biome, "grass"),
            ("020", "종이 풍차", ItemPool.Biome, "grass"),
            ("021", "화살고슴 밤송이", ItemPool.Biome, "grass"),
            ("026", "역추 시계", ItemPool.Biome, "grass"),
            ("035", "황금 누에", ItemPool.Biome, "grass"),
            ("041", "양치기 호각", ItemPool.Biome, "grass"),
            ("055", "풍향계 깃", ItemPool.Biome, "grass"),
            ("056", "허리 굽은 초", ItemPool.Biome, "grass"),
            ("076", "바람개비 방패", ItemPool.Biome, "grass"),
            ("099", "회전목마 말굽", ItemPool.Biome, "grass"),
            ("101", "민들레 풍선", ItemPool.Biome, "grass"),
            ("102", "메뚜기 용수철", ItemPool.Biome, "grass"),
            ("103", "들쥐 창고열쇠", ItemPool.Biome, "grass"),
            ("104", "도깨비풀 고리", ItemPool.Biome, "grass"),
            ("105", "종달새 목청", ItemPool.Biome, "grass"),
            ("106", "건초 베개", ItemPool.Biome, "grass"),
            ("107", "이리 송곳니", ItemPool.Biome, "grass"),
            ("108", "해시계 씨앗", ItemPool.Biome, "grass"),

            // 숲 20종
            ("002", "깨진 어금니", ItemPool.Biome, "forest"),
            ("014", "쌍둥이 동전", ItemPool.Biome, "forest"),
            ("015", "재봉새 부리", ItemPool.Biome, "forest"),
            ("018", "벌집 주사위", ItemPool.Biome, "forest"),
            ("022", "소라 확성기", ItemPool.Biome, "forest"),
            ("025", "잠긴 턱관절", ItemPool.Biome, "forest"),
            ("040", "바느질 게", ItemPool.Biome, "forest"),
            ("042", "검은 연씨", ItemPool.Biome, "forest"),
            ("053", "뿌리 발도장", ItemPool.Biome, "forest"),
            ("058", "뒤꿈치 분필", ItemPool.Biome, "forest"),
            ("081", "속 빈 횃대", ItemPool.Biome, "forest"),
            ("084", "새벽 송곳", ItemPool.Biome, "forest"),
            ("109", "솔방울 경첩", ItemPool.Biome, "forest"),
            ("110", "옹이 엿보기창", ItemPool.Biome, "forest"),
            ("111", "수액 장갑", ItemPool.Biome, "forest"),
            ("112", "도토리 뇌관", ItemPool.Biome, "forest"),
            ("113", "올빼미 가면", ItemPool.Biome, "forest"),
            ("114", "넝쿨 멜빵", ItemPool.Biome, "forest"),
            ("115", "목이버섯 귓불", ItemPool.Biome, "forest"),
            ("116", "산딸기 물감", ItemPool.Biome, "forest"),

            // 설원 20종
            ("005", "메아리돌", ItemPool.Biome, "snow"),
            ("034", "피뢰침 수염", ItemPool.Biome, "snow"),
            ("037", "겨울 개암", ItemPool.Biome, "snow"),
            ("044", "향유 심지", ItemPool.Biome, "snow"),
            ("046", "뒤집힌 우산씨", ItemPool.Biome, "snow"),
            ("054", "산울림 주머니", ItemPool.Biome, "snow"),
            ("060", "두더지 안경", ItemPool.Biome, "snow"),
            ("083", "은박 책갈피", ItemPool.Biome, "snow"),
            ("096", "자개 알람", ItemPool.Biome, "snow"),
            ("117", "눈토끼 덧신", ItemPool.Biome, "snow"),
            ("118", "눈처마 종", ItemPool.Biome, "snow"),
            ("119", "눈뭉치 틀", ItemPool.Biome, "snow"),
            ("120", "순록 코단추", ItemPool.Biome, "snow"),
            ("121", "설피 북판", ItemPool.Biome, "snow"),
            ("122", "솜눈 깃펜", ItemPool.Biome, "snow"),
            ("123", "난롯재 주머니", ItemPool.Biome, "snow"),
            ("124", "눈사람 당근", ItemPool.Biome, "snow"),
            ("125", "산양 털실", ItemPool.Biome, "snow"),
            ("126", "설탕 서리별", ItemPool.Biome, "snow"),
            ("127", "눈더미 지퍼", ItemPool.Biome, "snow"),

            // 빙판 20종
            ("008", "등불나방 고치", ItemPool.Biome, "ice"),
            ("011", "유리딱정벌레", ItemPool.Biome, "ice"),
            ("028", "오목거울 비늘", ItemPool.Biome, "ice"),
            ("032", "울보 양파", ItemPool.Biome, "ice"),
            ("036", "깨진 찻잔", ItemPool.Biome, "ice"),
            ("059", "빈 광차표", ItemPool.Biome, "ice"),
            ("074", "서리 레이스", ItemPool.Biome, "ice"),
            ("089", "줄타기 추", ItemPool.Biome, "ice"),
            ("095", "찢어진 연표", ItemPool.Biome, "ice"),
            ("128", "빙판 송곳", ItemPool.Biome, "ice"),
            ("129", "얼음 팽이", ItemPool.Biome, "ice"),
            ("130", "금간 렌즈", ItemPool.Biome, "ice"),
            ("131", "고드름 술", ItemPool.Biome, "ice"),
            ("132", "빙하 청진기", ItemPool.Biome, "ice"),
            ("133", "물범 밀랍", ItemPool.Biome, "ice"),
            ("134", "빙어 갈고리", ItemPool.Biome, "ice"),
            ("135", "유빙 접시", ItemPool.Biome, "ice"),
            ("136", "얼음 속 기포", ItemPool.Biome, "ice"),
            ("137", "썰매 종아리", ItemPool.Biome, "ice"),
            ("138", "성에 도장", ItemPool.Biome, "ice"),

            // 화산 20종
            ("004", "종지기 귀걸이", ItemPool.Biome, "volcano"),
            ("010", "광부의 성냥갑", ItemPool.Biome, "volcano"),
            ("024", "석공의 쐐기", ItemPool.Biome, "volcano"),
            ("031", "도공의 골무", ItemPool.Biome, "volcano"),
            ("039", "검댕 단추", ItemPool.Biome, "volcano"),
            ("045", "딱지 훈장", ItemPool.Biome, "volcano"),
            ("048", "접힌 사다리", ItemPool.Biome, "volcano"),
            ("080", "깜박이 등심", ItemPool.Biome, "volcano"),
            ("090", "뒤집개 발톱", ItemPool.Biome, "volcano"),
            ("094", "동굴 북채", ItemPool.Biome, "volcano"),
            ("100", "코어 호두", ItemPool.Biome, "volcano"),
            ("139", "부석 부표", ItemPool.Biome, "volcano"),
            ("140", "재두루미 발", ItemPool.Biome, "volcano"),
            ("141", "흑요석 거울", ItemPool.Biome, "volcano"),
            ("142", "화구 주전자", ItemPool.Biome, "volcano"),
            ("143", "숯 나침반", ItemPool.Biome, "volcano"),
            ("144", "재받이 꽃받침", ItemPool.Biome, "volcano"),
            ("145", "용재 마개", ItemPool.Biome, "volcano"),
            ("146", "불씨 대장장이", ItemPool.Biome, "volcano"),
            ("147", "화구 풍경", ItemPool.Biome, "volcano"),

            // 호수 20종
            ("009", "절벽 달팽이", ItemPool.Biome, "lake"),
            ("019", "잉크 오징석", ItemPool.Biome, "lake"),
            ("023", "줄자 혀", ItemPool.Biome, "lake"),
            ("033", "소금 달걀", ItemPool.Biome, "lake"),
            ("038", "허물 우비", ItemPool.Biome, "lake"),
            ("049", "연어 꼬리지느러미", ItemPool.Biome, "lake"),
            ("063", "수면 위 바늘", ItemPool.Biome, "lake"),
            ("067", "이슬 숟가락", ItemPool.Biome, "lake"),
            ("068", "물레방아 핀", ItemPool.Biome, "lake"),
            ("071", "갈대 빨대", ItemPool.Biome, "lake"),
            ("072", "물총새 깃촉", ItemPool.Biome, "lake"),
            ("097", "마중물 병", ItemPool.Biome, "lake"),
            ("148", "물수제비 엄지", ItemPool.Biome, "lake"),
            ("149", "연잎 접선", ItemPool.Biome, "lake"),
            ("150", "물거미 양말", ItemPool.Biome, "lake"),
            ("151", "수초 매듭", ItemPool.Biome, "lake"),
            ("152", "찌불 구슬", ItemPool.Biome, "lake"),
            ("153", "조개 경첩", ItemPool.Biome, "lake"),
            ("154", "갈매기 식권", ItemPool.Biome, "lake"),
            ("155", "개구리 부레", ItemPool.Biome, "lake"),

            // 사막 20종
            ("016", "모래시계 눈", ItemPool.Biome, "desert"),
            ("017", "비뚤어진 편자", ItemPool.Biome, "desert"),
            ("027", "연자방아 눈금", ItemPool.Biome, "desert"),
            ("043", "식은 국자", ItemPool.Biome, "desert"),
            ("050", "눈금 조약돌", ItemPool.Biome, "desert"),
            ("064", "고양이 유리눈", ItemPool.Biome, "desert"),
            ("077", "모래 유리병", ItemPool.Biome, "desert"),
            ("078", "지붕 도마뱀", ItemPool.Biome, "desert"),
            ("079", "달팽이 기압계", ItemPool.Biome, "desert"),
            ("086", "문지방 도장", ItemPool.Biome, "desert"),
            ("091", "모시 잠자리", ItemPool.Biome, "desert"),
            ("156", "유리 낙타눈", ItemPool.Biome, "desert"),
            ("157", "전갈 굽쇠", ItemPool.Biome, "desert"),
            ("158", "사구 모래빗", ItemPool.Biome, "desert"),
            ("159", "해골 물통", ItemPool.Biome, "desert"),
            ("160", "신기루 안경", ItemPool.Biome, "desert"),
            ("161", "모래폭풍 손수건", ItemPool.Biome, "desert"),
            ("162", "낙타 무릎방석", ItemPool.Biome, "desert"),
            ("163", "사암 피리", ItemPool.Biome, "desert"),
            ("164", "선인장 단추", ItemPool.Biome, "desert"),

            // 수정 지대 20종
            ("006", "번개 이끼", ItemPool.Biome, "crystal"),
            ("029", "장난감 병정 북", ItemPool.Biome, "crystal"),
            ("030", "소매 속 자석", ItemPool.Biome, "crystal"),
            ("047", "딱따구리 못", ItemPool.Biome, "crystal"),
            ("051", "굽은 등대뼈", ItemPool.Biome, "crystal"),
            ("052", "빨랫줄 도르래", ItemPool.Biome, "crystal"),
            ("057", "길쌈 거미", ItemPool.Biome, "crystal"),
            ("061", "개미의 실링", ItemPool.Biome, "crystal"),
            ("065", "우렁이 귓바퀴", ItemPool.Biome, "crystal"),
            ("070", "호박석 퓨즈", ItemPool.Biome, "crystal"),
            ("073", "접지 집게", ItemPool.Biome, "crystal"),
            ("087", "양면 우표", ItemPool.Biome, "crystal"),
            ("165", "수정 음차", ItemPool.Biome, "crystal"),
            ("166", "프리즘 손톱", ItemPool.Biome, "crystal"),
            ("167", "석영 이빨", ItemPool.Biome, "crystal"),
            ("168", "공명 추", ItemPool.Biome, "crystal"),
            ("169", "자수정 꿰미", ItemPool.Biome, "crystal"),
            ("170", "결정 골무", ItemPool.Biome, "crystal"),
            ("171", "방해석 편광판", ItemPool.Biome, "crystal"),
            ("172", "정동석 자물쇠", ItemPool.Biome, "crystal"),

            // 버섯 숲 20종
            ("007", "반딧불 호박", ItemPool.Biome, "mushroom"),
            ("012", "심지 먹는 꽃", ItemPool.Biome, "mushroom"),
            ("062", "종이 우물", ItemPool.Biome, "mushroom"),
            ("066", "안개 붓", ItemPool.Biome, "mushroom"),
            ("069", "먹구름 젤리", ItemPool.Biome, "mushroom"),
            ("075", "햇볕 주판", ItemPool.Biome, "mushroom"),
            ("082", "목수의 그림자", ItemPool.Biome, "mushroom"),
            ("085", "쥐꼬리 심지", ItemPool.Biome, "mushroom"),
            ("088", "갈림쇠 지팡이", ItemPool.Biome, "mushroom"),
            ("092", "주머니 닻", ItemPool.Biome, "mushroom"),
            ("093", "찰흙 발자국", ItemPool.Biome, "mushroom"),
            ("098", "들숨 풀무", ItemPool.Biome, "mushroom"),
            ("173", "포자 우편낭", ItemPool.Biome, "mushroom"),
            ("174", "망태버섯 그물", ItemPool.Biome, "mushroom"),
            ("175", "밤빛 균사", ItemPool.Biome, "mushroom"),
            ("176", "말불버섯 방석", ItemPool.Biome, "mushroom"),
            ("177", "균사 북실", ItemPool.Biome, "mushroom"),
            ("178", "우산버섯 쪽배", ItemPool.Biome, "mushroom"),
            ("179", "푸른곰팡이 붕대", ItemPool.Biome, "mushroom"),
            ("180", "버섯등 심장", ItemPool.Biome, "mushroom"),

            // 공용 100종 (G001~G100)
            ("G001", "관통 영수증", ItemPool.Common, null),
            ("G002", "외팔 저울", ItemPool.Common, null),
            ("G003", "휘어진 우표칼", ItemPool.Common, null),
            ("G004", "까치 꼬챙이", ItemPool.Common, null),
            ("G005", "두 겹 렌즈뚜껑", ItemPool.Common, null),
            ("G006", "연필깎이 깃", ItemPool.Common, null),
            ("G007", "빗금 표찰", ItemPool.Common, null),
            ("G008", "손가락 투석대", ItemPool.Common, null),
            ("G009", "재단사의 추선", ItemPool.Common, null),
            ("G010", "귓속 조개탄", ItemPool.Common, null),
            ("G011", "잇대기 자", ItemPool.Common, null),
            ("G012", "박자 놓친 북채", ItemPool.Common, null),
            ("G013", "양면 빗", ItemPool.Common, null),
            ("G014", "거슬린 가시", ItemPool.Common, null),
            ("G015", "대장장이 앞치마끈", ItemPool.Common, null),
            ("G016", "이 빠진 지퍼", ItemPool.Common, null),
            ("G017", "박수 장갑", ItemPool.Common, null),
            ("G018", "포개진 접시", ItemPool.Common, null),
            ("G019", "되감기 태엽", ItemPool.Common, null),
            ("G020", "빈 칼집", ItemPool.Common, null),
            ("G021", "묶음표 끈", ItemPool.Common, null),
            ("G022", "기울어진 모래추", ItemPool.Common, null),
            ("G023", "배꼽 팽이", ItemPool.Common, null),
            ("G024", "못 박힌 장부", ItemPool.Common, null),
            ("G025", "조율사의 집게", ItemPool.Common, null),
            ("G026", "실밥 사슬", ItemPool.Common, null),
            ("G027", "용수철 문턱", ItemPool.Common, null),
            ("G028", "삐걱이 경첩", ItemPool.Common, null),
            ("G029", "꼬마 모루", ItemPool.Common, null),
            ("G030", "풀린 벨트", ItemPool.Common, null),
            ("G031", "장거리 만보기", ItemPool.Common, null),
            ("G032", "반전 양말", ItemPool.Common, null),
            ("G033", "재봉사의 초크선", ItemPool.Common, null),
            ("G034", "낙하산 바늘", ItemPool.Common, null),
            ("G035", "구슬 뒤꿈치", ItemPool.Common, null),
            ("G036", "창틀 손잡이", ItemPool.Common, null),
            ("G037", "짝발 구두끈", ItemPool.Common, null),
            ("G038", "건너뛰는 영사기", ItemPool.Common, null),
            ("G039", "계단 접시저울", ItemPool.Common, null),
            ("G040", "다시마 줄넘기", ItemPool.Common, null),
            ("G041", "봉합 집게핀", ItemPool.Common, null),
            ("G042", "삼킨 단추", ItemPool.Common, null),
            ("G043", "빚진 동전", ItemPool.Common, null),
            ("G044", "절반 붕대", ItemPool.Common, null),
            ("G045", "밀랍 무릎", ItemPool.Common, null),
            ("G046", "손난로 주머니", ItemPool.Common, null),
            ("G047", "방울 포장지", ItemPool.Common, null),
            ("G048", "안감 방패", ItemPool.Common, null),
            ("G049", "흔들림 방지못", ItemPool.Common, null),
            ("G050", "구겨진 처방전", ItemPool.Common, null),
            ("G051", "개기름 초롱", ItemPool.Common, null),
            ("G052", "빛가림 셔터", ItemPool.Common, null),
            ("G053", "외눈 반사경", ItemPool.Common, null),
            ("G054", "바닥 탐침", ItemPool.Common, null),
            ("G055", "등 뒤의 귀", ItemPool.Common, null),
            ("G056", "옆줄 손전등", ItemPool.Common, null),
            ("G057", "주머니 측량대", ItemPool.Common, null),
            ("G058", "빛 먹는 잉크", ItemPool.Common, null),
            ("G059", "칼금 지도", ItemPool.Common, null),
            ("G060", "외줄 나침반", ItemPool.Common, null),
            ("G061", "단추 달린 허수아비", ItemPool.Common, null),
            ("G062", "바꿔치기 명찰", ItemPool.Common, null),
            ("G063", "손등 도장", ItemPool.Common, null),
            ("G064", "종이 배우", ItemPool.Common, null),
            ("G065", "가짜 발굽", ItemPool.Common, null),
            ("G066", "거꾸로 쓴 모자", ItemPool.Common, null),
            ("G067", "방울 달린 지도핀", ItemPool.Common, null),
            ("G068", "닫힌 눈 자수", ItemPool.Common, null),
            ("G069", "양철 확성관", ItemPool.Common, null),
            ("G070", "바람 빠진 인형", ItemPool.Common, null),
            ("G071", "환승표", ItemPool.Common, null),
            ("G072", "접이식 귀환등", ItemPool.Common, null),
            ("G073", "발품 장부", ItemPool.Common, null),
            ("G074", "면도기 수평추", ItemPool.Common, null),
            ("G075", "문패 탁본", ItemPool.Common, null),
            ("G076", "빗장 성냥", ItemPool.Common, null),
            ("G077", "귀퉁이 봉투", ItemPool.Common, null),
            ("G078", "교차로 구두솔", ItemPool.Common, null),
            ("G079", "주사위 모서리캡", ItemPool.Common, null),
            ("G080", "여섯 귀 수첩", ItemPool.Common, null),
            ("G081", "마찰 발전기", ItemPool.Common, null),
            ("G082", "양은 물방울", ItemPool.Common, null),
            ("G083", "안전핀 튕김쇠", ItemPool.Common, null),
            ("G084", "뒤축 징", ItemPool.Common, null),
            ("G085", "반쪽 벽돌", ItemPool.Common, null),
            ("G086", "항아리 거름망", ItemPool.Common, null),
            ("G087", "번갯불 사진판", ItemPool.Common, null),
            ("G088", "따옴표 파편함", ItemPool.Common, null),
            ("G089", "부러진 도약판", ItemPool.Common, null),
            ("G090", "물먹은 풀칠솔", ItemPool.Common, null),
            ("G091", "공구집 덧주머니", ItemPool.Common, null),
            ("G092", "한입 사과심", ItemPool.Common, null),
            ("G093", "박물관 꼬리표", ItemPool.Common, null),
            ("G094", "동전 반환구", ItemPool.Common, null),
            ("G095", "맨손 약속반지", ItemPool.Common, null),
            ("G096", "반투명 홀스터", ItemPool.Common, null),
            ("G097", "교대 깃발", ItemPool.Common, null),
            ("G098", "포장용 노끈", ItemPool.Common, null),
            ("G099", "수리공의 자명종", ItemPool.Common, null),
            ("G100", "마지막 장의 압화", ItemPool.Common, null),
        };

        private static ItemCatalog _catalog;
        private static Dictionary<string, string> _names;

        /// <summary>9군계 180종 + 공용 100종 = 280종 카탈로그.</summary>
        public static ItemCatalog Catalog => _catalog ??= Build();

        /// <summary>표시용 한글 이름. 목록에 없으면 ID를 돌려준다.</summary>
        public static string NameOf(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return string.Empty;
            }

            if (_names == null)
            {
                _names = new Dictionary<string, string>(Entries.Length, StringComparer.Ordinal);
                for (int i = 0; i < Entries.Length; i++)
                {
                    _names[Entries[i].Id] = Entries[i].Name;
                }
            }

            return _names.TryGetValue(id, out string name) ? name : id;
        }

        /// <summary>누적 아이템 HUD·획득 알림용 한 줄 설명(docs/design/누적-아이템-도감.md).</summary>
        public static string DescriptionOf(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return string.Empty;
            }

            return id switch
            {
                "001" => "투척물이 벽에서 1회 튕겨 날아감",
                "002" => "투척 충돌 시 바깥으로 파편 3발 방사",
                "003" => "근접 적중 시 적을 공격 방향으로 추가 밀어냄",
                "020" => "바람 폭풍에서 투척물이 바람을 타고 휨",
                "021" => "피격 시 공격자 방향으로 가시 파편 반격",
                "025" => "비틀거리는 적을 근접 타격 시 발을 고정",
                "035" => "무피격 보행 누적 시 피해 1회 흡수 보호막 생성",
                "040" => "피격 직후 같은 적을 근접 반격하면 체력 1 회복",
                "076" => "바람 폭풍 중 멈춰 서면 보호막 1겹 충전",
                "106" => "강한 착지 시 낙하 피해 1 경감",
                "G001" => "투척물이 첫 적을 관통해 두 번째 적까지 타격",
                "G019" => "공격 속도 +15% 상승",
                "G031" => "무피격 연속 보행 시 이동 속도 최대 +25% 상승",
                "G098" => "모든 공격 피해 +1 증가",
                "004" => "밀려난 적이 벽에 부딪히면 비틀거림",
                "005" => "강한 착지 충격이 번져 주변 적이 비틀거림",
                "006" => "투척물이 튕긴 자리에서 불꽃이 튀어 가까운 적에게 피해 1",
                "013" => "빗나간 투척물이 던진 자리로 되돌아오며 적 하나를 침",
                "014" => "두 적에게 차례로 투척을 맞히면 사이에 선 적도 피해 1",
                "016" => "멈춰 서서 던지면 맞은 자리에 느려지는 모래밭이 생김",
                "017" => "튕긴 투척물이 가까운 적 쪽으로 꺾임",
                "022" => "근접을 헛치면 파문이 나아가 앞의 적을 밀어냄",
                "026" => "정면에서 맞으면 공격자를 뒤로 밀어냄",
                "027" => "같은 적을 세 번 연속 근접으로 맞히면 비틀거림",
                "028" => "근접으로 쳐낸 적 탄이 날아온 쪽으로 되돌아감",
                "032" => "맞은 자리에 눈물 웅덩이가 생겨 들어온 적을 적심",
                "033" => "젖은 적을 근접으로 치면 발이 묶임",
                "034" => "젖은 채 맞으면 가까운 적에게 전기 피해 1",
                "036" => "보호막이 깨지면 공격이 온 쪽으로 조각 3발",
                "037" => "서리 낀 보호막이 깨지면 주변 적이 느려짐",
                "038" => "젖은 채 맞으면 허물 미끼를 남겨 적의 주의를 돌림",
                "041" => "처치한 자리에 휘파람 미끼가 남아 적을 부름",
                "042" => "처치한 자리에 진흙 씨앗이 남아 밟은 적이 느려짐",
                "043" => "적 없는 곳에서 쉬어 두면 다음 피격 뒤 체력 1 회복",
                "045" => "체력이 낮을 때 처치하면 보호막 1겹",
                "067" => "빗속에서 이슬을 모아 비가 그친 뒤 첫 투척이 적을 적심",
                "069" => "강한 착지 자리에 비구름이 남아 들어온 적을 적심",
                "072" => "젖은 적을 투척으로 맞히면 뒤쪽 적도 젖음",
                "090" => "고정된 적을 근접으로 치면 등 뒤로 넘김",
                "098" => "강한 착지 뒤 첫 투척이 맞은 적을 착지점 쪽으로 끌어당김",
                "112" => "적이 미끼를 공격하면 도토리가 터져 적을 밀어냄",
                "116" => "회복하면 발밑에 향이 남아 적의 주의를 끎",
                "G006" => "근접 적중 뒤 첫 투척이 맞은 적 발밑에서 파편 3발",
                "G007" => "서로 다른 두 적을 연속 투척으로 맞히면 두 번째가 느려짐",
                "G011" => "같은 방향으로 이어 휘두르면 두 번째 공격이 더 멀리 닿음",
                "G012" => "적중 뒤 한 박자 쉬고 다시 치면 비틀거림",
                "G013" => "방향을 번갈아 휘두르면 두 번째 공격이 등 뒤 적도 긁음",
                "G014" => "공격을 헛친 적을 근접으로 치면 발이 묶임",
                "G016" => "두 적을 한 번에 치면 사이로 파편 1발",
                "G017" => "무기를 놓고 처음 맨손으로 치면 파문이 뒤쪽 적을 밀어냄",
                "G018" => "근접 처치 뒤 첫 휘두르기가 넓어짐",
                "G021" => "근접으로 친 적이 다시 다가오면 발이 묶임",
                "G023" => "둘러싸였을 때 첫 근접 적중이 적을 옆으로 밀어냄",
                "G025" => "비틀거리는 적의 옆 적을 치면 비틀거림이 옮겨 감",
                "G030" => "나를 때린 적은 쫓아오는 동안 느려짐",
                "G041" => "맞은 뒤 움직이지 않고 버티면 받은 피해 일부를 회복",
                "G042" => "낮은 체력에서 회복하면 다음에 때린 적의 발이 묶임",
                "G043" => "쓰러질 공격을 체력 1로 한 번 버팀. 다음 첫 회복은 절반",
                "G044" => "체력이 처음 절반 아래로 내려가면 보호막 1겹",
                "G046" => "체력이 낮을 때 무기를 바꾸면 체력 1 회복",
                "G048" => "등 뒤에서 맞으면 다음 뒤쪽 공격을 막는 보호막 1겹",
                "G061" => "근접 처치 자리에서 물러나면 허수아비 미끼가 일어남",
                "G081" => "맨손으로 같은 적을 세 번 치면 옆 적에게 전기 피해 1",
                "G094" => "무기의 마지막 공격으로 처치하면 체력 1 회복 구슬",
                "G095" => "무기를 놓고 맨손으로 처치하면 보호막 1겹",
                "G097" => "다른 무기로 같은 적을 연속으로 치면 비틀거림",
                _ => FallbackDescription(id),
            };
        }

        private static string FallbackDescription(string id)
        {
            for (int i = 0; i < Entries.Length; i++)
            {
                if (Entries[i].Id == id)
                {
                    string poolLabel = Entries[i].Pool == ItemPool.Common
                        ? "공용 누적 효과"
                        : $"{BiomeLabel(Entries[i].BiomeId)} 전용 누적 효과";
                    return $"{poolLabel} (한 판 동안 유지)";
                }
            }

            return "누적 아이템 (한 판 동안 유지)";
        }

        private static string BiomeLabel(string biomeId)
        {
            return biomeId switch
            {
                "forest" => "숲",
                "snow" => "설원",
                "ice" => "빙판",
                "volcano" => "화산",
                "lake" => "호수",
                "desert" => "사막",
                "crystal" => "수정 지대",
                "mushroom" => "버섯 숲",
                _ => "초원",
            };
        }

        private static ItemCatalog Build()
        {
            var list = new List<ItemDefinition>(Entries.Length);
            for (int i = 0; i < Entries.Length; i++)
            {
                list.Add(new ItemDefinition(Entries[i].Id, Entries[i].Pool, Entries[i].BiomeId));
            }

            return new ItemCatalog(list);
        }
    }
}
