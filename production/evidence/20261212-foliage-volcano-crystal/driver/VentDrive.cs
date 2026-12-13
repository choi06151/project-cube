using System.Reflection;
using System.Text;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

/// <summary>화산·수정 식생 시안 화면 증거를 만들 때 쓴 에디터 구동 스크립트(게임 코드 아님). unity command script run 으로 실행한다.</summary>
public static class VentDrive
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

    // 지금 자리에서 가장 가까운 그 지형 자리(CoverPlace) 옆의 설 수 있는 곳으로 옮긴다. skip 은 건너뛸 최소 거리(블록).
    public static string Near(string place, float viewHalfHeight, int skip)
    {
        SlotExplorer explorer = View.ActiveExplorer;
        var surface = (DetailSurface)Get(explorer, "_surface");
        var wanted = (CoverPlace)System.Enum.Parse(typeof(CoverPlace), place);
        int u0 = (int)(float)Get(explorer, "_u");
        int v0 = (int)(float)Get(explorer, "_v");
        for (int r = skip; r < 400; r += 4)
        {
            for (int i = 0; i < 48; i++)
            {
                double angle = i * System.Math.PI / 24;
                int u = u0 + (int)(r * System.Math.Cos(angle));
                int v = v0 + (int)(r * System.Math.Sin(angle));
                if (u < 8 || v < 8 || u > surface.Width - 8 || v > surface.Width - 8 || surface.CoverPlaceAt(u, v) != wanted)
                {
                    continue;
                }

                if (GroundEffects.Evaluate(surface.ZoneAt(u, v), WeatherKind.Clear).Blocked)
                {
                    continue;
                }

                Vector3 position = ((DetailWorld)Get(explorer, "_world")).ToCanonical(u + 0.5f, surface.HeightAt(u, v), v + 0.5f);
                if (explorer.TrySetPosition(position))
                {
                    explorer.OverrideViewHalfHeight(viewHalfHeight);
                    return "at " + place + " u=" + u + " v=" + v;
                }
            }
        }

        return "no " + place;
    }

    // 좌표를 그대로 되짚는다(전·후를 같은 자리에서 찍으려고).
    public static string At(int u, int v, float viewHalfHeight)
    {
        SlotExplorer explorer = View.ActiveExplorer;
        var surface = (DetailSurface)Get(explorer, "_surface");
        bool ok = explorer.TrySetPosition(((DetailWorld)Get(explorer, "_world")).ToCanonical(u + 0.5f, surface.HeightAt(u, v), v + 0.5f));
        explorer.OverrideViewHalfHeight(viewHalfHeight);
        return "value at " + ok;
    }

    // 프레임·시간 값. 두 번 불러 차이를 나눈다. 정점 수는 지금 떠 있는 지형 구획의 합이다.
    public static string Perf()
    {
        long vertices = 0;
        int chunks = 0;
        foreach (MeshFilter filter in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
        {
            if (filter.sharedMesh != null && filter.name.StartsWith("Chunk"))
            {
                vertices += filter.sharedMesh.vertexCount;
                chunks++;
            }
        }

        return "value frame=" + Time.frameCount + " time=" + Time.realtimeSinceStartup.ToString("0.000") + " chunks=" + chunks + " vertices=" + vertices;
    }

    // 구획 하나를 메시로 만드는 데 드는 시간(ms). 지형 캐시가 데워진 두 번째 실행부터가 실제 값이다.
    public static string BuildCost(int count)
    {
        SlotExplorer explorer = View.ActiveExplorer;
        object world = Get(explorer, "_world");
        var chunks = (System.Collections.IDictionary)Get(world, "_chunks");
        var keys = new System.Collections.Generic.List<Vector2Int>();
        foreach (object key in chunks.Keys)
        {
            keys.Add((Vector2Int)key);
        }

        MethodInfo build = world.GetType().GetMethod("BuildChunk", Any);
        string text = "value";
        for (int pass = 0; pass < 3; pass++)
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            int done = 0;
            foreach (Vector2Int key in keys)
            {
                if (done++ >= count)
                {
                    break;
                }

                build.Invoke(world, new object[] { key, chunks[key] });
            }

            text += " " + (watch.Elapsed.TotalMilliseconds / System.Math.Min(count, keys.Count)).ToString("0.00") + "ms";
        }

        return text + " chunks=" + keys.Count;
    }

    // 가까운 나무 둘레 네 방향 중 하나에 세운다(나무 뒤에서 주인공이 보이는지 확인용).
    public static string BesideTree(int side, float viewHalfHeight)
    {
        SlotExplorer explorer = View.ActiveExplorer;
        var world = (DetailWorld)Get(explorer, "_world");
        for (int u = 1400; u < 1600; u += 2)
        {
            for (int v = 540; v < 700; v += 2)
            {
                if (world.IsTrunk(u, v))
                {
                    int du = side == 0 ? 8 : side == 1 ? -6 : 0;
                    int dv = side == 2 ? 8 : side == 3 ? -6 : 0;
                    return "value tree u=" + u + " v=" + v + " " + At(u + du, v + dv, viewHalfHeight);
                }
            }
        }

        return "value no tree";
    }

    private static Vector3 Position(DetailWorld world, float u, float h, float v) => (Vector3)Call(world, "ToPosition", u, h, v);

    // 지금 자리에서 가까운 나무를 찾아, 카메라 반대쪽 바로 뒤에 세운다. skip 은 건너뛸 최소 거리(블록).
    public static string Behind(int skip, int back, float viewHalfHeight)
    {
        SlotExplorer explorer = View.ActiveExplorer;
        var world = (DetailWorld)Get(explorer, "_world");
        var surface = (DetailSurface)Get(explorer, "_surface");
        int u0 = (int)(float)Get(explorer, "_u");
        int v0 = (int)(float)Get(explorer, "_v");
        for (int r = skip; r < 500; r += 2)
        {
            for (int i = 0; i < 96; i++)
            {
                double angle = i * System.Math.PI / 48;
                int u = u0 + (int)(r * System.Math.Cos(angle));
                int v = v0 + (int)(r * System.Math.Sin(angle));
                if (u < 20 || v < 20 || u > surface.Width - 20 || v > surface.Width - 20 || !world.IsTrunk(u, v))
                {
                    continue;
                }

                Vector3 origin = Position(world, u, 0f, v);
                Vector3 away = Vector3.ProjectOnPlane(Camera.main.transform.forward, Position(world, u, 1f, v) - origin).normalized;
                Vector3 alongU = (Position(world, u + 1f, 0f, v) - origin).normalized;
                Vector3 alongV = (Position(world, u, 0f, v + 1f) - origin).normalized;
                int u1 = u + Mathf.RoundToInt(Vector3.Dot(away, alongU) * back);
                int v1 = v + Mathf.RoundToInt(Vector3.Dot(away, alongV) * back);
                if (System.Math.Abs(surface.HeightAt(u1, v1) - surface.HeightAt(u, v)) > 1 || world.IsTrunk(u1, v1))
                {
                    continue;
                }

                string at = At(u1, v1, viewHalfHeight);
                if (at.EndsWith("True"))
                {
                    return "value behind tree u=" + u + " v=" + v + " stand " + u1 + "," + v1;
                }
            }
        }

        return "value no tree";
    }

    // 등록된 나무 수와 지금 반투명한 나무 수, 가장 낮은 농도.
    public static string Fading()
    {
        int trees = 0;
        int fading = 0;
        float lowest = 1f;
        foreach (MeadowBillboardField field in Object.FindObjectsByType<MeadowBillboardField>(FindObjectsSortMode.None))
        {
            foreach (TreeFadeGroup tree in (System.Collections.Generic.List<TreeFadeGroup>)Get(field, "_trees"))
            {
                trees++;
                fading += tree.Alpha < 0.999f ? 1 : 0;
                lowest = Mathf.Min(lowest, tree.Alpha);
            }
        }

        return "value trees=" + trees + " fading=" + fading + " lowest=" + lowest.ToString("0.00");
    }

    // 지금 자리에서 가까운 그 구역(SurfaceZone) 바로 밖의 설 수 있는 곳으로 옮긴다. 구역이 폭 gap 만큼 떨어져 있다.
    public static string NearZone(string zone, float viewHalfHeight, int skip, int gap)
    {
        SlotExplorer explorer = View.ActiveExplorer;
        var surface = (DetailSurface)Get(explorer, "_surface");
        var wanted = (SurfaceZone)System.Enum.Parse(typeof(SurfaceZone), zone);
        int u0 = (int)(float)Get(explorer, "_u");
        int v0 = (int)(float)Get(explorer, "_v");
        for (int r = skip; r < 900; r += 4)
        {
            for (int i = 0; i < 64; i++)
            {
                double angle = i * System.Math.PI / 32;
                int u = u0 + (int)(r * System.Math.Cos(angle));
                int v = v0 + (int)(r * System.Math.Sin(angle));
                if (u < 40 || v < 40 || u > surface.Width - 40 || v > surface.Width - 40 || surface.ZoneAt(u, v) == wanted || surface.ZoneAt(u + gap, v + gap) != wanted)
                {
                    continue;
                }

                string at = At(u, v, viewHalfHeight);
                if (at.EndsWith("True"))
                {
                    return "value at u=" + u + " v=" + v;
                }
            }
        }

        return "value no " + zone;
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
