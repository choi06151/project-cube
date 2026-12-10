using System;

namespace CUBE.World
{
    /// <summary>
    /// 방 종류별 생김새 표. 반지름은 칸 단위(방 바닥은 평평한 타원, 긴 반지름은 통로 방향). 높이는 바닥에서 천장까지 빈 칸 수.
    /// </summary>
    public sealed class CaveRoomSpec
    {
        // PROVISIONAL(확정 아님): 시험용 임시값이다.
        private static readonly CaveRoomSpec[] Table =
        {
            new CaveRoomSpec(CaveRoomKind.Dungeon, "던전 방", 5, 8, 5, 8, 6),
            new CaveRoomSpec(CaveRoomKind.FoodStore, "식량 창고", 6, 8, 5, 6, 6),
            new CaveRoomSpec(CaveRoomKind.Nursery, "육아방", 5, 7, 4, 6, 6),
            new CaveRoomSpec(CaveRoomKind.Queen, "여왕방", 8, 10, 6, 7, 7),
            new CaveRoomSpec(CaveRoomKind.Waste, "쓰레기 방", 5, 6, 4, 5, 6),
        };

        private CaveRoomSpec(CaveRoomKind kind, string label, int longMin, int longMax, int shortMin, int shortMax, int height)
        {
            Kind = kind;
            Label = label;
            LongRadiusMin = longMin;
            LongRadiusMax = longMax;
            ShortRadiusMin = shortMin;
            ShortRadiusMax = shortMax;
            Height = height;
        }

        /// <summary>표에 있는 가장 큰 방 높이.</summary>
        public static int MaxHeight
        {
            get
            {
                int max = 0;
                foreach (CaveRoomSpec spec in Table)
                {
                    max = Math.Max(max, spec.Height);
                }

                return max;
            }
        }

        public CaveRoomKind Kind { get; }

        public string Label { get; }

        public int LongRadiusMin { get; }

        public int LongRadiusMax { get; }

        public int ShortRadiusMin { get; }

        public int ShortRadiusMax { get; }

        public int Height { get; }

        /// <summary>종류의 표 행. 표에 없으면 예외(새 종류를 표에 빠뜨린 것).</summary>
        public static CaveRoomSpec For(CaveRoomKind kind)
        {
            foreach (CaveRoomSpec spec in Table)
            {
                if (spec.Kind == kind)
                {
                    return spec;
                }
            }

            throw new ArgumentOutOfRangeException(nameof(kind), kind, "CaveRoomSpec 표에 없는 방 종류");
        }
    }
}
