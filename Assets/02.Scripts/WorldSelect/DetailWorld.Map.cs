using System.Diagnostics;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 큰 지도(M)·미니맵용 지형 그림. 군계 색 위에 물·용암·눈 구역 색을 얹고, 높이로 음영(비탈은 어둡게·햇빛 쪽은 밝게)을 넣어
    /// 능선·분지·섬이 평평한 색 칸이 아니라 땅 모양으로 읽히게 한다. 게임 규칙에는 관여하지 않는 표시 전용이다.
    /// 구역·군계를 처음 읽는 칸은 비싸서(면 전체 약 20초, 2026-12-14 측정) 한 번에 만들지 않고 프레임마다 시간 예산만큼 나눠 만든다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        // 높이 한 칸 차이가 음영에 주는 세기와 상한. PROVISIONAL(확정 아님).
        private const float MapShadeGain = 0.07f;
        private const float MapShadeLimit = 0.38f;

        /// <summary>지형 그림 한 변 화소 수. PROVISIONAL(확정 아님).</summary>
        public const int MapResolution = 128;

        private Color32[] _mapColors;
        private float[] _mapHeights;
        private SurfaceZone[] _mapZones;
        private int _mapNext;
        private Texture2D _mapTexture;

        /// <summary>다 만든 지형 그림(가로 = u, 세로 = v, 왼쪽 아래가 원점). 아직이면 null.</summary>
        public Texture2D MapTexture => _mapTexture;

        /// <summary>
        /// 지형 그림을 budgetMs 만큼 이어 만든다. 다 만들었으면 true. 높이는 오르내림·지형물 필터를 거치지 않은 원래 높이를 쓴다
        /// (필터 높이는 면 전체의 오르내림 계산을 일으켜 첫 호출이 90초 넘게 걸렸다).
        /// </summary>
        public bool StepMapTexture(float budgetMs)
        {
            if (_mapTexture != null)
            {
                return true;
            }

            int total = MapResolution * MapResolution;
            if (_mapColors == null)
            {
                _mapColors = new Color32[total];
                _mapHeights = new float[total];
                _mapZones = new SurfaceZone[total];
                _mapNext = 0;
            }

            int width = _surface.Width;
            float step = width / (float)MapResolution;
            long limit = (long)(budgetMs * Stopwatch.Frequency / 1000f);
            long start = Stopwatch.GetTimestamp();
            while (_mapNext < total)
            {
                int i = _mapNext % MapResolution;
                int j = _mapNext / MapResolution;
                int u = Mathf.Min(width - 1, (int)((i + 0.5f) * step));
                int v = Mathf.Min(width - 1, (int)((j + 0.5f) * step));
                SurfaceZone zone = _surface.ZoneAt(u, v);
                _mapZones[_mapNext] = zone;
                _mapHeights[_mapNext] = _surface.UnfilteredHeightAt(u, v);
                Color baseColor = MapBaseColor(u, v, zone);
                baseColor.a = 1f;
                _mapColors[_mapNext] = baseColor;
                _mapNext++;
                if (Stopwatch.GetTimestamp() - start > limit)
                {
                    return false;
                }
            }

            FinishMapTexture();
            return true;
        }

        // 높이 음영을 얹어 텍스처로 만든다(화소당 비교 몇 번이라 싸다).
        private void FinishMapTexture()
        {
            int res = MapResolution;
            for (int j = 0; j < res; j++)
            {
                for (int i = 0; i < res; i++)
                {
                    int index = (j * res) + i;
                    SurfaceZone zone = _mapZones[index];
                    if (zone == SurfaceZone.ShallowWater || zone == SurfaceZone.DeepWater || zone == SurfaceZone.LavaGroove)
                    {
                        continue;
                    }

                    // 햇빛은 왼쪽 위(u 작은 쪽·v 큰 쪽)에서: 그쪽으로 낮아지는 비탈이 밝고 높아지는 비탈이 어둡다.
                    float lit = _mapHeights[(Mathf.Min(res - 1, j + 1) * res) + Mathf.Max(0, i - 1)];
                    float dark = _mapHeights[(Mathf.Max(0, j - 1) * res) + Mathf.Min(res - 1, i + 1)];
                    float shade = Mathf.Clamp((dark - lit) * MapShadeGain, -MapShadeLimit, MapShadeLimit);
                    Color color = _mapColors[index];
                    color = shade >= 0f ? Color.Lerp(color, Color.white, shade * 0.6f) : Color.Lerp(color, Color.black, -shade * 0.9f);
                    color.a = 1f;
                    _mapColors[index] = color;
                }
            }

            var texture = new Texture2D(res, res, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
            };
            texture.SetPixels32(_mapColors);
            texture.Apply(false);
            _mapTexture = texture;
            _mapColors = null;
            _mapHeights = null;
            _mapZones = null;
        }

        private void ReleaseMapTexture()
        {
            if (_mapTexture != null)
            {
                Object.Destroy(_mapTexture);
                _mapTexture = null;
            }
        }

        // 지도 한 화소의 바탕색: 구역(물·용암·눈·얼음) 우선, 없으면 군계 색.
        private Color MapBaseColor(int u, int v, SurfaceZone zone)
        {
            switch (zone)
            {
                case SurfaceZone.DeepWater: return new Color(0.16f, 0.36f, 0.56f);
                case SurfaceZone.ShallowWater: return new Color(0.40f, 0.74f, 0.80f);
                case SurfaceZone.Shore: return new Color(0.78f, 0.74f, 0.58f);
                case SurfaceZone.LavaGroove: return new Color(0.98f, 0.42f, 0.10f);
                case SurfaceZone.SmoothIce: return new Color(0.74f, 0.90f, 0.98f);
                case SurfaceZone.Crevasse: return new Color(0.12f, 0.22f, 0.34f);
                case SurfaceZone.CartPath: return new Color(0.62f, 0.52f, 0.38f);
            }

            if (_biomes == null)
            {
                return Color.gray;
            }

            return BiomePalette.MinimapColor(SlotBiomeAt(_surface.SourceColumn(u, v)), 0);
        }
    }
}
