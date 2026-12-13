using System.Reflection;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

/// <summary>배경 품질 작업(§84) 비교 캡처용 에디터 구동 스크립트(게임 코드 아님). unity command script run 으로 실행한다.</summary>
public static class BgDrive
{
    private const BindingFlags Any = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;

    private static WorldSelectView View => Object.FindFirstObjectByType<WorldSelectView>();

    private static object Get(object target, string name) => target.GetType().GetField(name, Any).GetValue(target);

    private static object Call(object target, string name, params object[] args) => target.GetType().GetMethod(name, Any).Invoke(target, args);

    public static string Seed(int seed)
    {
        View.Run.NewGame(seed);
        Call(View, "ApplyNewSeed");
        return "seed " + View.Run.Seed + " [" + string.Join(", ", View.Biomes.FaceBiomes) + "]";
    }

    public static string Enter(int face, int a, int b)
    {
        int outer = face % 2 == 0 ? 0 : 2;
        int axis = face / 2;
        Int3 cell = axis == 0 ? new Int3(outer, a, b) : axis == 1 ? new Int3(b, outer, a) : new Int3(a, b, outer);
        var rig = (CubeRig)Get(View, "_rig");
        for (int id = 0; id < CubePlacement.SlotCount; id++)
        {
            if (rig.Placement.GetPose(id).Position.Equals(cell))
            {
                Int3 n = FaceSlots.Normal(face);
                Call(View, "EnterSlot", id, new Vector3(n.X, n.Y, n.Z));
                return "enter " + id;
            }
        }

        return "slot not found";
    }

    public static string Exit()
    {
        Call(View, "ExitSlot");
        return "mode=" + View.Mode;
    }

    // 모든 월드 칸의 날씨를 하나로 덮는다(촬영 비교용). Clear, Rain, Wind, Thunder 등 WeatherKind 이름.
    public static string Weather(string kind)
    {
        SlotExplorer explorer = View.ActiveExplorer;
        WeatherMap map = explorer != null ? explorer.Weather : null;
        if (map == null)
        {
            return "no weather map";
        }

        var cells = (WeatherKind[])Get(map, "_cellWeathers");
        var value = (WeatherKind)System.Enum.Parse(typeof(WeatherKind), kind);
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i] = value;
        }

        explorer.SyncWeatherVisuals();
        return "weather " + value;
    }

    public static string At(int u, int v, float viewHalfHeight)
    {
        SlotExplorer explorer = View.ActiveExplorer;
        var surface = (DetailSurface)Get(explorer, "_surface");
        bool ok = explorer.TrySetPosition(((DetailWorld)Get(explorer, "_world")).ToCanonical(u + 0.5f, surface.HeightAt(u, v), v + 0.5f));
        explorer.OverrideViewHalfHeight(viewHalfHeight);
        return "at " + ok + " view=" + explorer.ViewHalfHeight;
    }

    // 두 번 불러 (시간 차 / 프레임 차)로 평균 프레임 시간을 낸다.
    public static string Perf()
    {
        return "frame=" + Time.frameCount + " time=" + Time.realtimeSinceStartup.ToString("0.000");
    }

    public static string State()
    {
        SlotExplorer e = View.ActiveExplorer;
        return e == null ? "mode=" + View.Mode : "mode=" + View.Mode + " zone=" + e.StandingZone + " weather=" + e.StandingWeather + " u=" + Get(e, "_u") + " v=" + Get(e, "_v") + " view=" + e.ViewHalfHeight;
    }

    // 지금 서 있는 곳 둘레 열들의 구역·높이·군계 표본.
    public static string Probe(int radius)
    {
        SlotExplorer e = View.ActiveExplorer;
        var surface = (DetailSurface)Get(e, "_surface");
        int u0 = (int)(float)Get(e, "_u");
        int v0 = (int)(float)Get(e, "_v");
        var zones = new System.Collections.Generic.Dictionary<string, int>();
        int changed = 0;
        for (int u = u0 - radius; u <= u0 + radius; u += 2)
        {
            for (int v = v0 - radius; v <= v0 + radius; v += 2)
            {
                string z = surface.ZoneAt(u, v).ToString();
                zones[z] = zones.TryGetValue(z, out int c) ? c + 1 : 1;
                changed += surface.HeightAt(u, v) != surface.UnfilteredHeightAt(u, v) ? 1 : 0;
            }
        }

        var text = new System.Text.StringBuilder("filter=" + (surface.HeightFilter != null) + " changed=" + changed + " ");
        foreach (var kv in zones)
        {
            text.Append(kv.Key).Append('=').Append(kv.Value).Append(' ');
        }

        return text.ToString();
    }

    // 주인공 둘레 반경 안의 렌더러 이름(부모/자신)과 셰이더.
    public static string Near(float radius)
    {
        Vector3 c = View.ActiveExplorer.Focus;
        var text = new System.Text.StringBuilder();
        foreach (Renderer r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            if (!r.enabled || (r.bounds.center - c).magnitude > radius || r.name.StartsWith("Chunk"))
            {
                continue;
            }

            string parent = r.transform.parent != null ? r.transform.parent.name : "-";
            text.Append(parent).Append('/').Append(r.name).Append(':').Append(r.sharedMaterial != null ? r.sharedMaterial.shader.name : "null").Append(" | ");
        }

        return text.ToString();
    }

    // 주인공 가까운 지형 청크가 쓰는 재질 중 얼룩 세기가 있는 것의 수와 예시, 접지 그림자 수.
    public static string Mats()
    {
        Vector3 c = View.ActiveExplorer.Focus;
        int with = 0;
        int total = 0;
        string sample = "";
        foreach (MeshRenderer r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
        {
            if (!r.name.StartsWith("Chunk") || (r.bounds.center - c).magnitude > 40f)
            {
                continue;
            }

            foreach (Material m in r.sharedMaterials)
            {
                if (m == null || !m.HasProperty("_MacroStrength"))
                {
                    continue;
                }

                total++;
                if (m.GetFloat("_MacroStrength") > 0f)
                {
                    with++;
                    sample = m.name + " " + m.GetColor("_MacroDark");
                }
            }
        }

        int shadows = 0;
        foreach (MeshRenderer r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
        {
            shadows += r.name == "ContactShadow" ? 1 : 0;
        }

        return "macro " + with + "/" + total + " " + sample + " contactShadows=" + shadows;
    }
}
