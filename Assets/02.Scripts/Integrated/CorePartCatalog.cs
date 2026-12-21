using CUBE.Combat;
using CUBE.World;

namespace CUBE.Integrated
{
    /// <summary>
    /// 삼면 코어 파츠 27종(9군계 x 기동·스킬·운명)의 이름과 효과 문구. 출처는 성장-탐험-전면개편안 §3.1.
    /// 27종 모두 효과가 구현돼 있다(일부는 문구와 다르게 줄였고 문구에 적혀 있다).
    /// </summary>
    internal static class CorePartCatalog
    {
        // 군계(BiomeKind 순서) x 면(기동·스킬·운명). 효과 문구는 개편안 표를 줄인 것이다.
        private static readonly (string Name, string Effect)[][] Parts =
        {
            new[] { ("바람 도약", "공중에서 한 번 더 점프 · 낙하 피해 없음"), ("돌풍 방출", "R: 주변 적 탄 삭제 · 적 밀침"), ("네잎 클로버", "상자를 열 때 30% 확률로 아이템 하나 더(등급 체계가 없어 무료 리롤로 대신)") },
            new[] { ("덩굴 갈고리", "대시 때 조준 방향의 가까운 적에게 덩굴을 걸어 끌려가고 0.5초 고정 (벽·절벽 당기기는 미구현)"), ("올가미 덫", "R: 전방 고정 · 표식 부여"), ("야행의 눈", "배후 타격 +2 피해 (밤 은신은 미구현)") },
            new[] { ("설피 도약", "눈길 감속 무시 · 높이 떨어져 착지하면 눈 충격파(둔화·1 피해)"), ("눈보라 장막", "R: 주변 둔화 후 동결"), ("서리 심장", "동결 적 타격 시 얼음 파편 4발 폭발 · 동결 해제") },
            new[] { ("거울 스케이트", "빙판·물 위에서 이동 +30%"), ("거울 방패", "R: 정면 탄 반사 · 3배 강화"), ("결정 프리즘", "던진 무기 도탄 +1") },
            new[] { ("용암 발걸음", "용암 위에서도 타지 않음 · 대시 경로의 적에게 피해와 화상"), ("분화 강타", "R: 주변 지면 용암 기둥"), ("불씨 화로", "타는 적을 칠 때마다 화상 겹 증가(최대 3) · 불탄 적 처치 시 폭발") },
            new[] { ("물결 유영", "물 위에서 이동 +30% · 대시 중 무적 · 주변 적을 적심"), ("급류 소환", "R: 전방 해일로 적 적심 · 밀침"), ("심해 진주", "젖은 적 +1 피해 · 회복량 1.5배") },
            new[] { ("모래 잠행", "대시 중 무적"), ("유사 소용돌이", "R: 주변 적을 한 점으로 흡입"), ("황금 천칭", "경험치 10당 공격력 +1(최대 3) · 처치 경험치 +25% (코어 조각이 없어 경험치로 대신)") },
            new[] { ("공명 점멸", "대시 때 앞으로 3.5칸 더 순간이동하고 0.2초 무적 (턱 돌파는 미구현)"), ("수정 말뚝", "R: 광선·번개 굴절 기둥 설치"), ("분광 핵", "투사체가 적이나 수정 말뚝을 맞히면 두 갈래로 분열") },
            new[] { ("포자 우산", "공중에서 점프 키를 누르면 활강 · 활강 중 주변 적에게 중독"), ("환각 포자탄", "R: 적끼리 싸움 유도 · 중독"), ("균사 뿌리", "중독 중첩 2배 · 중독 적 처치 시 보호막") },
        };

        /// <summary>파츠 이름(예: 바람 도약).</summary>
        public static string NameOf(BiomeKind biome, TriCoreFace face) => Parts[(int)biome][(int)face].Name;

        /// <summary>효과가 실제로 동작하는가. 아니면 문구만 있다.</summary>
        public static bool IsImplemented(BiomeKind biome, TriCoreFace face) =>
            true;

        /// <summary>효과 문구. 미구현이면 끝에 안내를 붙인다.</summary>
        public static string EffectOf(BiomeKind biome, TriCoreFace face)
        {
            string text = Parts[(int)biome][(int)face].Effect;
            return IsImplemented(biome, face) ? text : $"{text}\n(효과 미구현 · 외형만)";
        }
    }
}
