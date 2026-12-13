using System.Reflection;
using CUBE.Art;
using CUBE.Combat;
using CUBE.Integrated;
using CUBE.WorldSelect;
using UnityEngine;

/// <summary>배경 품질 C·D단계(§84) 비교 캡처용 에디터 구동 스크립트(게임 코드 아님). unity command script run 으로 실행한다.</summary>
public static class CdDrive
{
    // post / fog / grade: 1 = 켬, 0 = 끔.
    public static string Look(int post, int fog, int grade)
    {
        var c = Object.FindFirstObjectByType<DioramaPreviewController>();
        if (c == null)
        {
            return "no controller";
        }

        c.SetPostBypass(post == 0);
        c.SetFogEnabled(fog != 0);
        c.SetGradeEnabled(grade != 0);
        return "look post=" + post + " fog=" + fog + " grade=" + grade;
    }

    private const BindingFlags Any = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;

    private static object F(object o, string name) => o.GetType().GetField(name, Any).GetValue(o);

    private static IntegratedCombatController Ctl => Object.FindFirstObjectByType<IntegratedCombatController>();

    private static SlotExplorer Explorer => Object.FindFirstObjectByType<WorldSelectView>().ActiveExplorer;

    // 지금 면의 동굴 방 수와 각 방 위치.
    public static string Caves()
    {
        var nodes = (System.Collections.IList)F(F(Ctl, "_caveExploration"), "_nodes");
        var sb = new System.Text.StringBuilder("caves " + nodes.Count);
        foreach (object n in nodes)
        {
            sb.Append(" [" + F(n, "U") + "," + F(n, "V") + " feet " + F(n, "Feet") + "]");
        }

        return sb.ToString();
    }

    // i 번째 동굴 방 바닥으로 옮긴다(발 높이를 먼저 방 높이로 맞춰 지면으로 튕기지 않게 한다).
    public static string Cave(int index, float view)
    {
        var nodes = (System.Collections.IList)F(F(Ctl, "_caveExploration"), "_nodes");
        if (index >= nodes.Count)
        {
            return "no cave " + index;
        }

        object n = nodes[index];
        SlotExplorer e = Explorer;
        int feet = (int)F(n, "Feet");
        bool ok = false;
        for (int d = 0; d < 8 && !ok; d++)
        {
            typeof(SlotExplorer).GetField("_feet", Any).SetValue(e, feet + d);
            ok = e.TrySetPosition((Vector3)F(n, "Ground")) && System.Math.Abs((int)typeof(SlotExplorer).GetField("_feet", Any).GetValue(e) - feet) < 12;
        }

        e.OverrideViewHalfHeight(view);
        return "cave " + index + " ok=" + ok + " feet=" + typeof(SlotExplorer).GetField("_feet", Any).GetValue(e);
    }

    // 이 면 중간보스 제단 앞으로 옮기고 소환한다(summon 1).
    public static string Miniboss(int summon, float view)
    {
        var nodes = (System.Collections.IList)F(F(Ctl, "_miniboss"), "_nodes");
        if (nodes.Count == 0)
        {
            return "no altar";
        }

        object n = nodes[0];
        bool ok = Explorer.TrySetPosition((Vector3)F(n, "Ground") + new Vector3(1.2f, 0f, 1.2f));
        Explorer.OverrideViewHalfHeight(view);
        string summoned = "";
        if (summon != 0)
        {
            summoned = " summon(next tick)";
        }

        return "altar " + F(n, "Kind") + " ok=" + ok + summoned;
    }

    public static string Summon()
    {
        object mb = F(Ctl, "_miniboss");
        return "summon " + mb.GetType().GetMethod("TrySummonReachable").Invoke(mb, null);
    }

    public static string Core()
    {
        typeof(IntegratedCombatController).GetMethod("StartCoreBossBattle", Any).Invoke(Ctl, null);
        return "core started";
    }

    // 플레이어 둘레 반경 안 빌보드(잎·풀)의 발 기준 높이 분포.
    public static string Canopy(float radius)
    {
        SlotExplorer e = Explorer;
        Vector3 feet = e.Focus;
        Vector3 up = e.SurfaceNormal;
        var heights = new System.Collections.Generic.List<float>();
        foreach (SpriteRenderer r in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
        {
            if (r.name != "Bb")
            {
                continue;
            }

            Vector3 d = r.bounds.center - feet;
            if (Vector3.ProjectOnPlane(d, up).magnitude < radius)
            {
                heights.Add(Vector3.Dot(r.bounds.max - feet, up));
            }
        }

        heights.Sort();
        if (heights.Count == 0)
        {
            return "none";
        }

        return "n=" + heights.Count + " p50=" + heights[heights.Count / 2].ToString("0.0") + " p90=" + heights[heights.Count * 9 / 10].ToString("0.0") + " max=" + heights[heights.Count - 1].ToString("0.0");
    }

    // 촬영 중 적에게 쓰러지지 않도록 플레이어 체력을 가득 채운다(촬영 전용).
    public static string Heal()
    {
        var ctl = Object.FindFirstObjectByType<IntegratedCombatController>();
        object combat = ctl == null ? null : typeof(IntegratedCombatController).GetField("_combat", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(ctl);
        Health health = combat == null ? null : (Health)combat.GetType().GetProperty("PlayerHealth").GetValue(combat);
        if (health == null)
        {
            return "no health";
        }

        typeof(Health).GetProperty("Current").SetValue(health, health.Max);
        return "hp " + health.Current + "/" + health.Max;
    }

    // 촬영하는 동안 매 프레임 체력을 채우는 숨은 오브젝트를 붙인다(촬영 전용).
    public static string God()
    {
        if (GameObject.Find("CdGod") != null)
        {
            return "god already";
        }

        var go = new GameObject("CdGod");
        go.AddComponent<CdGod>();
        return "god on";
    }
}

public sealed class CdGod : MonoBehaviour
{
    private void Update()
    {
        CdDrive.Heal();
    }
}
