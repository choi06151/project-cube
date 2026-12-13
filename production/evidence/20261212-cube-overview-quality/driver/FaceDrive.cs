using System.Reflection;
using System.Text;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

/// <summary>면 단위 지형 화면 증거를 만들 때 쓴 에디터 구동 스크립트(게임 코드 아님). unity command script run 으로 실행한다.</summary>
public static class FaceDrive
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

    // 보이지 않는 반대쪽 세 면을 앞으로 돌린다(배치는 바꾸지 않고 뿌리만 돌린다).
    public static string Flip(bool on)
    {
        View.transform.rotation = on ? Quaternion.AngleAxis(180f, new Vector3(1f, 0f, -1f).normalized) : Quaternion.identity;
        return "flip " + on;
    }

    // 지형이 가려지지 않게 구름만 끈다(증거 촬영용).
    public static string Clouds(bool on)
    {
        ((CloudShellView)Get(View, "_clouds")).SetActive(on);
        return "clouds " + on;
    }

    public static string Explode(bool on)
    {
        ((CubeRig)Get(View, "_rig")).SetExploded(on);
        Call(View, "RefreshHighlight");
        return "exploded " + on;
    }

    public static string Rotate(string axis, int layer, int turns)
    {
        var rig = (CubeRig)Get(View, "_rig");
        rig.Apply(rig.Placement.RotateLayer((Axis)System.Enum.Parse(typeof(Axis), axis), layer, turns));
        Call(View, "RefreshHighlight");
        return "initial=" + rig.Placement.IsSameAs(CubePlacement.CreateInitial());
    }

    // 그 면의 (a, b) 슬롯으로 들어간다. a, b 는 면 축 순서(0~2).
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
                return "enter " + id + " " + State();
            }
        }

        return "slot not found";
    }

    // 지금 슬롯에서 가장 가까운 슬롯 경계선 위, 설 수 있는 곳으로 옮기고 시야를 넓힌다.
    public static string Seam(float viewHalfHeight, int along)
    {
        SlotExplorer explorer = View.ActiveExplorer;
        var surface = (DetailSurface)Get(explorer, "_surface");
        int slot = surface.Width / 3;
        int v = (int)(float)Get(explorer, "_v") + along;
        for (int shift = 0; shift < slot / 2; shift += 2)
        {
            foreach (int sign in new[] { 1, -1 })
            {
                int row = v + (shift * sign);
                Vector3 position = ((DetailWorld)Get(explorer, "_world")).ToCanonical(slot + 0.5f, surface.HeightAt(slot, row), row + 0.5f);
                GroundEffect effect = GroundEffects.Evaluate(surface.ZoneAt(slot, row), WeatherKind.Clear);
                if (!effect.Blocked && effect.BurnPerSecond <= 0f && explorer.TrySetPosition(position))
                {
                    explorer.OverrideViewHalfHeight(viewHalfHeight);
                    return "at seam u=" + slot + " v=" + row + " zone=" + surface.ZoneAt(slot, row);
                }
            }
        }

        return "no standing spot on the seam";
    }

    public static string Exit()
    {
        Call(View, "ExitSlot");
        return "mode=" + View.Mode;
    }

    public static string State()
    {
        var text = new StringBuilder();
        text.Append("mode=").Append(View.Mode);
        if (View.ActiveExplorer != null)
        {
            text.Append(" zone=").Append(View.ActiveExplorer.StandingZone).Append(" slot=").Append(View.ActiveExplorer.StandingSlotId)
                .Append(" u=").Append(Get(View.ActiveExplorer, "_u")).Append(" v=").Append(Get(View.ActiveExplorer, "_v"))
                .Append(" feet=").Append(Get(View.ActiveExplorer, "_feet")).Append(" weather=").Append(View.ActiveExplorer.StandingWeather);
        }

        return text.ToString();
    }
}
