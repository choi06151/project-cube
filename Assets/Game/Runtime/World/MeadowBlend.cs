namespace CUBE.World
{
    /// <summary>한 지점의 초원 장소 비중(각 0~1). 바닥색은 이 값을 이어서 섞고, 식생은 <see cref="Place"/> 로 고른다.</summary>
    public readonly struct MeadowBlend
    {
        public MeadowBlend(float shade, float foot, float open)
        {
            Shade = shade;
            Foot = foot;
            Open = open;
        }

        /// <summary>나무 밑동 그늘 비중.</summary>
        public float Shade { get; }

        /// <summary>턱 아래 비중.</summary>
        public float Foot { get; }

        /// <summary>빈터 한가운데일수록 1, 나무·턱에 가까울수록 0.</summary>
        public float Open { get; }

        /// <summary>가장 강한 장소. 나무 그늘과 턱 아래가 겹치면 그늘이 이긴다(흙 위에 긴 풀이 나지 않게).</summary>
        public MeadowPlace Place => Shade >= 0.5f ? MeadowPlace.TreeShade
            : Foot >= 0.5f ? MeadowPlace.LedgeFoot
            : MeadowPlace.Clearing;
    }
}
