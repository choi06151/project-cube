using System;
using System.Collections.Generic;
using CUBE.World;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 시드가 고정된 무작위 층 회전열을 만들고 적용·되돌리는 테스트 보조.
    /// </summary>
    internal static class ScrambleHelper
    {
        internal readonly struct Move
        {
            internal Move(Axis axis, int layerIndex, int quarterTurns)
            {
                Axis = axis;
                LayerIndex = layerIndex;
                QuarterTurns = quarterTurns;
            }

            internal Axis Axis { get; }

            internal int LayerIndex { get; }

            internal int QuarterTurns { get; }
        }

        internal static List<Move> CreateMoves(int seed, int count)
        {
            var random = new Random(seed);
            var moves = new List<Move>(count);
            for (int i = 0; i < count; i++)
            {
                var axis = (Axis)random.Next(3);
                int layer = random.Next(CubePlacement.AxisLength);
                int turns = random.Next(1, 4);
                moves.Add(new Move(axis, layer, turns));
            }

            return moves;
        }

        internal static CubePlacement Apply(CubePlacement start, IReadOnlyList<Move> moves)
        {
            CubePlacement placement = start;
            for (int i = 0; i < moves.Count; i++)
            {
                placement = placement.RotateLayer(moves[i].Axis, moves[i].LayerIndex, moves[i].QuarterTurns);
            }

            return placement;
        }

        internal static CubePlacement ApplyReversed(CubePlacement start, IReadOnlyList<Move> moves)
        {
            CubePlacement placement = start;
            for (int i = moves.Count - 1; i >= 0; i--)
            {
                placement = placement.RotateLayer(moves[i].Axis, moves[i].LayerIndex, -moves[i].QuarterTurns);
            }

            return placement;
        }
    }
}
