using System.Reflection;
using CUBE.Art;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

/// <summary>무드 조명(F12) 비교 캡처용 에디터 구동 스크립트(게임 코드 아님). run.ps1 이 호출 한 줄을 붙여 script eval 로 실행한다.</summary>
public static class MoodDrive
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
        if (viewHalfHeight > 0f)
        {
            explorer.OverrideViewHalfHeight(viewHalfHeight);
        }

        return "at " + ok + " view=" + explorer.ViewHalfHeight;
    }

    // 둘레에서 가장 많은 구역 종류를 찾아 그 무게중심 열을 돌려준다(장면 고르기용).
    public static string FindZone(string zoneName, int step)
    {
        SlotExplorer e = View.ActiveExplorer;
        var zone = (SurfaceZone)System.Enum.Parse(typeof(SurfaceZone), zoneName);
        int w = e.FaceWidth;
        int bestU = -1, bestV = -1, best = 0;
        for (int u = 16; u < w - 16; u += step)
        {
            for (int v = 16; v < w - 16; v += step)
            {
                int n = 0;
                for (int du = -12; du <= 12; du += 3)
                {
                    for (int dv = -12; dv <= 12; dv += 3)
                    {
                        n += e.ZoneAtColumn(u + du, v + dv) == zone ? 1 : 0;
                    }
                }

                if (n > best)
                {
                    best = n;
                    bestU = u;
                    bestV = v;
                }
            }
        }

        return zoneName + " best=" + best + " u=" + bestU + " v=" + bestV + " w=" + w;
    }

    public static string Mood(int on)
    {
        var c = Object.FindFirstObjectByType<DioramaPreviewController>();
        if (c == null)
        {
            return "no controller";
        }

        c.SetMood(on != 0);
        c.SnapMood();
        return "mood " + c.MoodEnabled + " lights=" + Shader.GetGlobalFloat("_GtLightCount") + " gtmood=" + Shader.GetGlobalFloat("_GtMood");
    }

    public static string Crowns(int on)
    {
        var c = Object.FindFirstObjectByType<DioramaPreviewController>();
        c.SetVoxelCrowns(on != 0);
        return "crowns " + (on != 0);
    }

    public static string Shadows(int on)
    {
        var c = Object.FindFirstObjectByType<DioramaPreviewController>();
        c.SetMoodShadows(on != 0);
        string list = "";
        foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (l.name.StartsWith("MoodShadow"))
            {
                list += l.name + (l.enabled ? " on " : " off ") + l.transform.position + " r=" + l.range + "; ";
            }
        }

        return "shadows " + (on != 0) + " " + list;
    }

    public static string Ground(int on)
    {
        Object.FindFirstObjectByType<DioramaPreviewController>().SetGroundDetail(on != 0);
        return "ground " + (on != 0);
    }

    public static string Freeze(int on)
    {
        Time.timeScale = on != 0 ? 0f : 1f;
        return "timeScale " + Time.timeScale;
    }

    public static string Front(int on)
    {
        MeadowBillboardField.ForegroundFade = on != 0;
        return "front " + MeadowBillboardField.ForegroundFade;
    }

    // 플레이어 둘레에서 가장 가까운 큰 나무·대형 오브젝트(TreeFadeGroup)를 찾아 그 앞으로 옮긴다.
    public static string NearTree(int skip)
    {
        SlotExplorer e = View.ActiveExplorer;
        System.Collections.Generic.List<TreeFadeGroup> groups = null;
        foreach (MeadowBillboardField field in Object.FindObjectsByType<MeadowBillboardField>(FindObjectsSortMode.None))
        {
            var list = (System.Collections.Generic.List<TreeFadeGroup>)Get(field, "_trees");
            if (groups == null || list.Count > groups.Count)
            {
                groups = list;
            }
        }
        groups.Sort((a, b) => (a.GroundPoint - e.Focus).sqrMagnitude.CompareTo((b.GroundPoint - e.Focus).sqrMagnitude));
        int n = 0;
        foreach (TreeFadeGroup g in groups)
        {
            if (g.IsAlive && n++ == skip)
            {
                Vector3 p = g.GroundPoint;
                e.TrySetPosition(p + (e.SurfaceNormal * 0.5f) - (new Vector3(e.FaceForward.X, e.FaceForward.Y, e.FaceForward.Z) * 3f));
                return "moved near tree " + skip + " of " + groups.Count + " at " + p;
            }
        }

        return "trees=" + groups.Count;
    }

    public static string State()
    {
        SlotExplorer e = View.ActiveExplorer;
        return e == null ? "mode=" + View.Mode : "mode=" + View.Mode + " biome=" + e.StandingBiome + " zone=" + e.StandingZone + " weather=" + e.StandingWeather + " frac=" + e.FaceFraction + " view=" + e.ViewHalfHeight
            + " lights=" + Shader.GetGlobalFloat("_GtLightCount") + " gtmood=" + Shader.GetGlobalFloat("_GtMood");
    }

    public static string God()
    {
        if (GameObject.Find("MoodGod") != null)
        {
            return "god already";
        }

        var go = new GameObject("MoodGod");
        go.AddComponent<MoodGod>();
        return "god on";
    }
}

public sealed class MoodGod : MonoBehaviour
{
    private void Update()
    {
        var ctl = Object.FindFirstObjectByType<CUBE.Integrated.IntegratedCombatController>();
        object combat = ctl == null ? null : typeof(CUBE.Integrated.IntegratedCombatController).GetField("_combat", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(ctl);
        var health = combat == null ? null : (CUBE.Combat.Health)combat.GetType().GetProperty("PlayerHealth").GetValue(combat);
        if (health != null)
        {
            typeof(CUBE.Combat.Health).GetProperty("Current").SetValue(health, health.Max);
        }
    }
}

return MoodDrive.NearTree(5);
