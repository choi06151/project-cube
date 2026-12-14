using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 큰 지도(M)용 지형 그림. 군계 색 위에 물·용암·눈 구역 색을 얹고, 높이로 음영(비탈은 어둡게·햇빛 쪽은 밝게)을 넣어
    /// 능선·분지·섬이 평평한 색 칸이 아니라 땅 모양으로 읽히게 한다. 게임 규칙에는 관여하지 않는 표시 전용이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        // 높이 한 칸 차이가 음영에 주는 세기와 상한. PROVISIONAL(확정 아님).
        private const float MapShadeGain = 0.07f;
        private const float MapShadeLimit = 0.38f;

        /// <summary>
        /// 면 전체를 resolution×resolution 화소로 줄여 그린 지형 그림(가로 = u, 세로 = v, 왼쪽 아래가 원점).
        /// 면 전체를 한 번 훑으므로 지도를 처음 열 때만 부른다.
        /// </summary>
        public Texture2D BuildMapTexture(int resolution)
        {
            resolution = Mathf.Clamp(resolution, 16, 512);
            int width = _surface.Width;
            float step = width / (float)resolution;
            var heights = new float[resolution * resolution];
            var zones = new SurfaceZone[resolution * resolution];
            for (int j = 0; j < resolution; j++)
            {
                for (int i = 0; i < resolution; i++)
                {
                    int u = Mathf.Min(width - 1, (int)((i + 0.5f) * step));
                    int v = Mathf.Min(width - 1, (int)((j + 0.5f) * step));
                    heights[(j * resolution) + i] = _surface.HeightAt(u, v);
                    zones[(j * resolution) + i] = _surface.ZoneAt(u, v);
                }
            }

            var pixels = new Color32[resolution * resolution];
            for (int j = 0; j < resolution; j++)
            {
                for (int i = 0; i < resolution; i++)
                {
                    int index = (j * resolution) + i;
                    int u = Mathf.Min(width - 1, (int)((i + 0.5f) * step));
                    int v = Mathf.Min(width - 1, (int)((j + 0.5f) * step));
                    Color color = MapBaseColor(u, v, zones[index]);

                    // 햇빛은 왼쪽 위(u 작은 쪽·v 큰 쪽)에서: 그쪽으로 낮아지는 비탈이 밝고 높아지는 비탈이 어둡다.
                    float lit = heights[(Mathf.Min(resolution - 1, j + 1) * resolution) + Mathf.Max(0, i - 1)];
                    float dark = heights[(Mathf.Max(0, j - 1) * resolution) + Mathf.Min(resolution - 1, i + 1)];
                    float shade = Mathf.Clamp((dark - lit) * MapShadeGain, -MapShadeLimit, MapShadeLimit);
                    bool flat = zones[index] == SurfaceZone.ShallowWater || zones[index] == SurfaceZone.DeepWater || zones[index] == SurfaceZone.LavaGroove;
                    if (!flat)
                    {
                        color = shade >= 0f ? Color.Lerp(color, Color.white, shade * 0.6f) : Color.Lerp(color, Color.black, -shade * 0.9f);
                    }

                    color.a = 1f;
                    pixels[index] = color;
                }
            }

            var texture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
            };
            texture.SetPixels32(pixels);
            texture.Apply(false);
            return texture;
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
