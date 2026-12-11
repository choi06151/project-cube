using System;
using System.Collections.Generic;

namespace CUBE.World
{
    /// <summary>
    /// 한 판의 군계 배정과 섞인 시작 배치. 완성 상태(여섯 면이 군계 하나씩)에서 시드로 정한 층 회전을 적용해 시작 배치를 만든다.
    /// 같은 시드·후보에서는 항상 같은 결과가 나온다. 회전은 플레이어가 실제로 할 수 있는 층 회전만 쓰므로 역순으로 되돌리면 복원된다.
    /// </summary>
    public sealed class RunLayout
    {
        // PROVISIONAL(확정 아님): 기본 섞기 횟수와, 섞인 면이 없을 때 더 돌리는 최대 횟수.
        private const int BaseScrambleMoves = 12;
        private const int MaxExtraMoves = 64;

        private static readonly int[] TurnChoices = { 1, -1, 2 };

        private readonly LayerMove[] _moves;

        private RunLayout(int seed, BiomeMap biomes, CubePlacement start, LayerMove[] moves)
        {
            Seed = seed;
            Biomes = biomes;
            Start = start;
            _moves = moves;
        }

        /// <summary>월드 시드.</summary>
        public int Seed { get; }

        /// <summary>군계 배정(슬롯 고유).</summary>
        public BiomeMap Biomes { get; }

        /// <summary>섞인 시작 배치.</summary>
        public CubePlacement Start { get; }

        /// <summary>완성 상태에서 시작 배치까지 적용한 층 회전(순서대로).</summary>
        public IReadOnlyList<LayerMove> ScrambleMoves => _moves;

        /// <summary>구현된 모든 군계를 후보로 한 판을 만든다.</summary>
        public static RunLayout ForSeed(int seed)
        {
            return ForSeed(seed, BiomeMap.DefaultCandidates);
        }

        /// <summary>후보가 6종 미만이면 <see cref="InsufficientBiomeCandidatesException"/>.</summary>
        public static RunLayout ForSeed(int seed, IReadOnlyList<BiomeKind> candidates)
        {
            BiomeMap biomes = BiomeMap.ForSeed(seed, candidates);

            uint state = (uint)seed ^ 0x2545F491u;
            if (state == 0u)
            {
                state = 0x9E3779B9u;
            }

            var moves = new List<LayerMove>(BaseScrambleMoves + 4);
            CubePlacement placement = CubePlacement.CreateInitial();
            for (int step = 0; step < BaseScrambleMoves + MaxExtraMoves; step++)
            {
                if (step >= BaseScrambleMoves && HasMixedFace(biomes, placement))
                {
                    break;
                }

                LayerMove move = NextMove(ref state, moves.Count > 0 ? moves[moves.Count - 1] : (LayerMove?)null);
                moves.Add(move);
                placement = placement.Apply(move);
            }

            if (!HasMixedFace(biomes, placement))
            {
                throw new InvalidOperationException($"시드 {seed}: 섞은 뒤에도 군계가 섞인 면이 없다.");
            }

            return new RunLayout(seed, biomes, placement, moves.ToArray());
        }

        /// <summary>
        /// 군계 배정은 같고 섞지 않은 완성 상태(여섯 면이 각각 한 군계)로 시작하는 판. 시험·시연용 옵션이라 확정 규칙(섞인 시작)을 바꾸지 않는다.
        /// </summary>
        public static RunLayout CompletedForSeed(int seed)
        {
            return new RunLayout(seed, BiomeMap.ForSeed(seed), CubePlacement.CreateInitial(), new LayerMove[0]);
        }

        /// <summary>시작 배치에서 완성 상태로 되돌리는 회전 순서(섞은 순서의 역순·역방향).</summary>
        public IReadOnlyList<LayerMove> SolveMoves()
        {
            var solve = new LayerMove[_moves.Length];
            for (int i = 0; i < _moves.Length; i++)
            {
                solve[i] = _moves[_moves.Length - 1 - i].Inverse();
            }

            return solve;
        }

        /// <summary>바깥 여섯 면 중 군계가 둘 이상 섞인 면이 있는가.</summary>
        public static bool HasMixedFace(BiomeMap biomes, CubePlacement placement)
        {
            for (int face = 0; face < FaceSlots.FaceCount; face++)
            {
                BiomeKind[] onFace = biomes.BiomesOnWorldFace(placement, face);
                for (int i = 1; i < onFace.Length; i++)
                {
                    if (onFace[i] != onFace[0])
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // 같은 층을 연달아 돌리면 합쳐지거나 취소되므로 직전과 같은 축·층은 피한다.
        private static LayerMove NextMove(ref uint state, LayerMove? previous)
        {
            while (true)
            {
                state = NextUint(state);
                var axis = (Axis)(int)(state % 3u);
                state = NextUint(state);
                int layer = (int)(state % (uint)CubePlacement.AxisLength);
                state = NextUint(state);
                int turns = TurnChoices[(int)(state % (uint)TurnChoices.Length)];
                if (previous.HasValue && previous.Value.Axis == axis && previous.Value.Layer == layer)
                {
                    continue;
                }

                return new LayerMove(axis, layer, turns);
            }
        }

        private static uint NextUint(uint x)
        {
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            return x;
        }
    }
}
