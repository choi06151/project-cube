using System;
using CUBE.Combat;
using CUBE.World;

namespace CUBE.Resonance
{
    /// <summary>끼운 파츠 셋이 이루는 공명. 두 면만 채워도 같은 군계면 부분 공명으로 센다(디렉터 결정 2026-12-22).</summary>
    public readonly struct CoreResonance : IEquatable<CoreResonance>
    {
        private CoreResonance(ResonanceKind kind, BiomeKind? biome)
        {
            Kind = kind;
            Biome = biome;
        }

        public ResonanceKind Kind { get; }

        /// <summary>순수·부분 공명의 군계. 혼돈이거나 공명이 없으면 null.</summary>
        public BiomeKind? Biome { get; }

        /// <summary>지금 끼운 파츠로 공명을 정한다.</summary>
        public static CoreResonance Of(TriCore core)
        {
            BiomeKind? a = core[TriCoreFace.Mobility];
            BiomeKind? b = core[TriCoreFace.Skill];
            BiomeKind? c = core[TriCoreFace.Fate];
            if (a != null && a == b && b == c)
            {
                return new CoreResonance(ResonanceKind.Pure, a);
            }

            BiomeKind? pair = a != null && (a == b || a == c) ? a : b != null && b == c ? b : null;
            if (pair != null)
            {
                return new CoreResonance(ResonanceKind.Partial, pair);
            }

            return a != null && b != null && c != null ? new CoreResonance(ResonanceKind.Chaos, null) : default;
        }

        /// <summary>그 군계의 순수나 부분 공명인가.</summary>
        public bool Is(BiomeKind biome) => Biome == biome;

        public bool Equals(CoreResonance other) => Kind == other.Kind && Biome == other.Biome;

        public override bool Equals(object obj) => obj is CoreResonance other && Equals(other);

        public override int GetHashCode() => ((int)Kind * 16) + (Biome is { } biome ? (int)biome + 1 : 0);
    }
}
