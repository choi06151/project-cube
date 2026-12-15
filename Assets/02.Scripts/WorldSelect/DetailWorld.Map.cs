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
        private int[] _mapOrder;
        private int _mapPriorityCount;
        private bool[] _mapFilled;
        private Texture2D _mapTexture;
        private Color32[] _miniColors;
        private Texture2D _miniTexture;

        /// <summary>
        /// 미니맵용 평면색 도트 그림(디렉터 요청 2026-12-15: 보통 미니맵처럼 단순한 색 + 또렷한 도트). 높이 음영 없이 지형 종류별 한 색이고
        /// 종류가 바뀌는 경계는 한 칸 어둡게 윤곽을 준다. 최근접 보간. 아직이면 null.
        /// </summary>
        public Texture2D MiniTexture => _miniTexture;

        /// <summary>다 만든 지형 그림(가로 = u, 세로 = v, 왼쪽 아래가 원점). 아직이면 null.</summary>
        public Texture2D MapTexture => _mapTexture;

        /// <summary>
        /// 지형 그림을 budgetMs 만큼 이어 만든다. 다 만들었으면 true. 높이는 오르내림·지형물 필터를 거치지 않은 원래 높이를 쓴다
        /// (필터 높이는 면 전체의 오르내림 계산을 일으켜 첫 호출이 90초 넘게 걸렸다).
        /// </summary>
        public bool StepMapTexture(float budgetMs, int priorityColumn = -1, int priorityRow = -1)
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
                _miniColors = new Color32[total];
                _mapFilled = new bool[total];
                BuildMapOrder(priorityColumn, priorityRow);
                _mapNext = 0;
            }

            int width = _surface.Width;
            float step = width / (float)MapResolution;
            long limit = (long)(budgetMs * Stopwatch.Frequency / 1000f);
            long start = Stopwatch.GetTimestamp();
            while (_mapNext < total)
            {
                int pixel = _mapOrder[_mapNext];
                int i = pixel % MapResolution;
                int j = pixel / MapResolution;
                int u = Mathf.Min(width - 1, (int)((i + 0.5f) * step));
                int v = Mathf.Min(width - 1, (int)((j + 0.5f) * step));
                SurfaceZone zone = _surface.ZoneAt(u, v);
                _mapZones[pixel] = zone;
                _mapHeights[pixel] = _surface.UnfilteredHeightAt(u, v);
                Color baseColor = MapBaseColor(u, v, zone);
                baseColor.a = 1f;
                _mapColors[pixel] = baseColor;
                Color mini = MiniBaseColor(u, v, zone);
                mini.a = 1f;
                _miniColors[pixel] = mini;
                _mapFilled[pixel] = true;
                _mapNext++;

                // 서 있는 슬롯 칸을 다 읽으면 미니맵을 먼저 내보낸다(면 전체를 기다리지 않는다).
                if (_mapNext == _mapPriorityCount && _miniTexture == null && _mapPriorityCount < total)
                {
                    BuildMiniTexture(MapResolution);
                    return false;
                }

                if (Stopwatch.GetTimestamp() - start > limit)
                {
                    return false;
                }
            }

            FinishMapTexture();
            return true;
        }

        // 읽는 순서: 우선 슬롯(면 3x3 중 한 칸, 가장자리 1칸 여유)의 화소가 먼저, 나머지는 원래 순서.
        private void BuildMapOrder(int column, int row)
        {
            int res = MapResolution;
            int total = res * res;
            _mapOrder = new int[total];
            var inside = new bool[total];
            int count = 0;
            if (column >= 0 && row >= 0)
            {
                int x0 = Mathf.Max(0, (column * res / 3) - 1);
                int x1 = Mathf.Min(res - 1, (((column + 1) * res) / 3) + 1);
                int y0 = Mathf.Max(0, (row * res / 3) - 1);
                int y1 = Mathf.Min(res - 1, (((row + 1) * res) / 3) + 1);
                for (int y = y0; y <= y1; y++)
                {
                    for (int x = x0; x <= x1; x++)
                    {
                        int index = (y * res) + x;
                        inside[index] = true;
                        _mapOrder[count++] = index;
                    }
                }
            }

            _mapPriorityCount = count;
            for (int index = 0; index < total; index++)
            {
                if (!inside[index])
                {
                    _mapOrder[count++] = index;
                }
            }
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

            BuildMiniTexture(res);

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
            _miniColors = null;
            _mapFilled = null;
            _mapOrder = null;
        }

        private static bool IsMiniLand(SurfaceZone zone)
        {
            return zone != SurfaceZone.DeepWater && zone != SurfaceZone.ShallowWater && zone != SurfaceZone.LavaGroove && zone != SurfaceZone.Crevasse;
        }

        // 평면색 도트 그림: 이웃(오른쪽·위)과 구역이 달라지는 칸은 윤곽으로 어둡게.
        private void BuildMiniTexture(int res)
        {
            // 높이 단계: 땅 칸의 높이를 4단계로 나눠 높은 곳일수록 조금 밝게(등고선처럼 땅 모양이 읽히게). 평평한 땅은 한 색 그대로.
            // 일부만 읽은 상태에서도 부를 수 있게(우선 슬롯 먼저) 읽은 화소만 보고, 원본 색은 건드리지 않고 복사본에 만든다.
            Color32[] colors = (Color32[])_miniColors.Clone();
            float minHeight = float.MaxValue;
            float maxHeight = float.MinValue;
            for (int k = 0; k < _mapHeights.Length; k++)
            {
                if (_mapFilled[k] && IsMiniLand(_mapZones[k]))
                {
                    minHeight = Mathf.Min(minHeight, _mapHeights[k]);
                    maxHeight = Mathf.Max(maxHeight, _mapHeights[k]);
                }
            }

            float range = maxHeight - minHeight;
            if (range > 0.5f)
            {
                for (int k = 0; k < _mapHeights.Length; k++)
                {
                    if (!_mapFilled[k] || !IsMiniLand(_mapZones[k]))
                    {
                        continue;
                    }

                    int band = Mathf.Min(3, Mathf.FloorToInt((_mapHeights[k] - minHeight) / range * 4f));
                    Color c = colors[k];
                    colors[k] = Color.Lerp(c, Color.white, band * 0.07f);
                }
            }

            for (int j = 0; j < res; j++)
            {
                for (int i = 0; i < res; i++)
                {
                    int index = (j * res) + i;
                    if (!_mapFilled[index])
                    {
                        continue;
                    }

                    bool edge = (i + 1 < res && _mapFilled[index + 1] && _mapZones[index + 1] != _mapZones[index])
                        || (j + 1 < res && _mapFilled[index + res] && _mapZones[index + res] != _mapZones[index]);
                    if (edge)
                    {
                        Color c = colors[index];
                        colors[index] = new Color(c.r * 0.62f, c.g * 0.62f, c.b * 0.62f, 1f);
                    }
                }
            }

            // linear: true — IMGUI/GL 이 이 그림을 감마 변환 없이 찍어서, sRGB 로 두면 어둡게 나온다.
            var mini = new Texture2D(res, res, TextureFormat.RGBA32, false, true)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                name = "MiniMapDots",
            };
            mini.SetPixels32(colors);
            mini.Apply(false);
            if (_miniTexture != null)
            {
                Object.Destroy(_miniTexture);
            }

            _miniTexture = mini;
        }

        private void ReleaseMapTexture()
        {
            if (_mapTexture != null)
            {
                Object.Destroy(_mapTexture);
                _mapTexture = null;
            }

            if (_miniTexture != null)
            {
                Object.Destroy(_miniTexture);
                _miniTexture = null;
            }
        }

        // 미니맵 한 화소의 평면색: 지형 종류별로 한 색. 땅은 군계 색(밝은 쪽)을 조금 눌러 물·길·시설 아이콘이 위에서 돋보이게 한다. PROVISIONAL(확정 아님).
        private Color MiniBaseColor(int u, int v, SurfaceZone zone)
        {
            switch (zone)
            {
                case SurfaceZone.DeepWater: return new Color(0.20f, 0.42f, 0.72f);
                case SurfaceZone.ShallowWater: return new Color(0.42f, 0.76f, 0.90f);
                case SurfaceZone.Shore: return new Color(0.88f, 0.82f, 0.60f);
                case SurfaceZone.LavaGroove: return new Color(1.00f, 0.45f, 0.12f);
                case SurfaceZone.SmoothIce: return new Color(0.80f, 0.93f, 1.00f);
                case SurfaceZone.Crevasse: return new Color(0.16f, 0.26f, 0.42f);
                case SurfaceZone.CartPath: return new Color(0.78f, 0.64f, 0.44f);
            }

            if (_biomes == null)
            {
                return Color.gray;
            }

            Color land = WorldSelectHud.BiomeColor(SlotBiomeAt(_surface.SourceColumn(u, v)));
            return Color.Lerp(land, new Color(0.10f, 0.12f, 0.18f), 0.30f);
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
