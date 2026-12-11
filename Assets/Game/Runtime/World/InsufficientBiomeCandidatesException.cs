using System;

namespace CUBE.World
{
    /// <summary>군계 후보가 한 판에 필요한 종류 수보다 적을 때. 중복으로 채우거나 새 군계를 만들지 않고 부족분을 알린다.</summary>
    public sealed class InsufficientBiomeCandidatesException : InvalidOperationException
    {
        public InsufficientBiomeCandidatesException(int available, int required)
            : base($"군계 후보가 {available}종이라 {required}종을 뽑을 수 없다(부족 {required - available}종).")
        {
            Available = available;
            Required = required;
        }

        /// <summary>서로 다른 후보 수.</summary>
        public int Available { get; }

        /// <summary>필요한 종류 수.</summary>
        public int Required { get; }

        /// <summary>부족한 종류 수.</summary>
        public int Missing => Required - Available;
    }
}
