using CUBE.World;

namespace CUBE.Resonance
{
    /// <summary>공명의 이름과 효과 문구. 순수·혼돈은 성장-탐험-전면개편안 §3.1, 부분 공명은 그 약한 버전이다(디렉터 결정 2026-12-22). 문구 속 수치는 PROVISIONAL(확정 아님).</summary>
    public static class ResonanceCatalog
    {
        // BiomeKind 순서: 초원·숲·설원·빙판·화산·호수·사막·수정·버섯.
        private static readonly (string Name, string Pure, string Partial)[] Biomes =
        {
            ("질풍의 화신", "달릴수록 공격과 탄이 빨라진다(최대 +50%) · 대시한 자리에 회오리", "달릴수록 공격과 탄이 빨라진다(최대 +20%)"),
            ("숲의 포식자", "올가미·덩굴에 걸린 적에게 표식 · 표식 적을 치면 유령 늑대가 함께 문다 · 처치하면 2.5초 은신", "표식 적을 치면 3초마다 유령 늑대가 문다"),
            ("설산의 군주", "주변 적이 느려지다 얼어붙는다 · 언 적을 치면 파편이 둘레를 얼린다", "가까운 적이 느려진다"),
            ("거울 기사", "대시한 자리에 얼음 분신 · 분신이 내 공격을 한 번 따라 한다", "5초마다 대시한 자리에 얼음 분신 하나"),
            ("화산의 심장", "전투 중 화산탄이 떨어져 불길을 남긴다 · 불길 위에서 공격력 1.5배", "전투 중 4초마다 화산탄 하나"),
            ("해일의 주인", "비구름이 따라다니며 적을 적신다 · 공격마다 물파동", "작은 비구름이 가까운 적을 적신다"),
            ("태양 파라오", "모래 병사 2기가 호위한다 · 소용돌이에 빨려든 적은 피해 1.5배", "모래 병사 1기가 호위한다"),
            ("성좌의 프리즘", "공격한 자리와 맞은 자리가 광선으로 이어져 닿은 적을 지진다", "마지막 공격 자리와 맞은 자리가 광선 하나로 이어진다"),
            ("대균류", "쓰러지면 포자 고치로 한 번 되살아난다 · 걸음마다 독 균사", "걸음마다 옅은 독 균사"),
        };

        /// <summary>공명 이름. 공명이 없으면 null.</summary>
        public static string NameOf(CoreResonance resonance) => resonance.Kind switch
        {
            ResonanceKind.Pure => Biomes[(int)resonance.Biome].Name,
            ResonanceKind.Partial => $"옅은 {Biomes[(int)resonance.Biome].Name}",
            ResonanceKind.Chaos => "혼돈 공명",
            _ => null,
        };

        /// <summary>효과 문구. 공명이 없으면 이루는 방법을 알려 준다.</summary>
        public static string EffectOf(CoreResonance resonance) => resonance.Kind switch
        {
            ResonanceKind.Pure => Biomes[(int)resonance.Biome].Pure,
            ResonanceKind.Partial => Biomes[(int)resonance.Biome].Partial,
            ResonanceKind.Chaos => "공격마다 세 군계의 상태가 번갈아 걸린다 · 한 적에게 두 종류가 겹치면 원소 과부하 폭발",
            _ => "같은 군계 파츠를 둘 이상 끼우거나, 서로 다른 셋을 끼우면 공명한다.",
        };
    }
}
