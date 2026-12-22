namespace CUBE.Resonance
{
    /// <summary>삼면 코어 공명의 갈래(성장-탐험-전면개편안 §3.1).</summary>
    public enum ResonanceKind
    {
        None,

        /// <summary>두 면이 같은 군계.</summary>
        Partial,

        /// <summary>세 면이 같은 군계.</summary>
        Pure,

        /// <summary>세 면이 모두 다른 군계.</summary>
        Chaos,
    }
}
