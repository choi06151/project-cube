// T1 r2 R1-2: H2(높이 보존)·H3(경계·소품) 측정 프로브. Unity 없이 Assets/Game/Runtime 소스를 그대로 컴파일한다(게임 코드 무변경).
// 같은 파일을 두 소스 트리로 빌드한다: PRE(T1 직전 DetailSurface: GridPosition 없음, 이전 산식 사본 사용) / POST(현재: DetailSurface.GridPosition 사용).
// 기대값은 GridPosition·WorldPosition 을 호출해 만들지 않는다: 정본 산식(법선 오프셋 = h' − HeightAt − sunk·refine, h' = h + HeightAt − reference)에서 double 로 독립 도출한다.
// 관찰값은 위치 P 와 같은 열의 기준면 점 G(ColumnPosition)·법선 n(SurfaceNormalAt)에서 dot(P−G, n) 으로 읽는다(월드 Y 차이로 대체하지 않는다).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using CUBE.World;

public static class Probe
{
    private static readonly Int3[] Faces = { new Int3(0, 1, 0), new Int3(0, -1, 0), new Int3(1, 0, 0), new Int3(-1, 0, 0), new Int3(0, 0, 1), new Int3(0, 0, -1) };
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    private static string F(double x) => x.ToString("R", Inv);
    private static string FS(float x) => ((double)x).ToString("R", Inv);

    private static SurfaceVector3 Display(DetailSurface s, float u, float h, float v, int reference)
    {
#if POST
        return s.GridPosition(u, h, v, reference);
#else
        h += s.HeightAt((int)Math.Floor(u), (int)Math.Floor(v)) - reference;   // T1 직전 DetailWorld.ToPosition 화면 분기의 산식 사본
        return s.WorldPosition(u, h, v);
#endif
    }

    private static double Dot(SurfaceVector3 a, SurfaceVector3 g, SurfaceVector3 n) => ((double)a.X - g.X) * n.X + ((double)a.Y - g.Y) * n.Y + ((double)a.Z - g.Z) * n.Z;
    private static double Dist(SurfaceVector3 a, SurfaceVector3 b) => Math.Sqrt(Math.Pow((double)a.X - b.X, 2) + Math.Pow((double)a.Y - b.Y, 2) + Math.Pow((double)a.Z - b.Z, 2));
    private static double Ulp(float x) { x = Math.Abs(x); return MathF.BitIncrement(x) - x; }
    private static double MaxUlp(SurfaceVector3 p) => Math.Max(Ulp(p.X), Math.Max(Ulp(p.Y), Ulp(p.Z)));
    private static string V3(SurfaceVector3 p) => $"[{FS(p.X)},{FS(p.Y)},{FS(p.Z)}]";

    private static DetailSurface Make(int seed, CubePlacement placement, Int3 normal, int refine)
        => new DetailSurface(new TerrainField(seed, SlotScale.DefaultSlotCells), placement, normal, refine);

    public static int Main(string[] args)
    {
        string outPath = args[0];
        var sb = new StringBuilder();
        sb.Append("{\"build\":\"" +
#if POST
            "POST"
#else
            "PRE"
#endif
            + "\",");
        int refine = SlotScale.DetailRefine;
        sb.Append($"\"refine\":{refine},");
        // ---------------- H2 ----------------
        var h2 = new List<string>(); var h2Pairs = new List<string>();
        foreach (int seed in new[] { 12345, 777, 1900592945 })
        {
            var field = new TerrainField(seed, SlotScale.DefaultSlotCells);
            var placement = CubePlacement.CreateInitial();
            foreach (Int3 normal in Faces)
            {
                DetailSurface s = new DetailSurface(field, placement, normal, refine);
                int W = s.Width, reference = W;
                // (i) 같은 열 h 와 h+1: 침하 0 인 열 하나(면 안쪽 격자 탐색)
                int cu = -1, cv = -1;
                for (int k = 0; k < 400 && cu < 0; k++) { int u = (W / 2) + (k * 7 % 200) - 100, v = (W / 2) + (k * 13 % 200) - 100; if (s.SunkDepthAt(u, v) == 0) { cu = u; cv = v; } }
                // (ii) 높이가 다른 두 열(둘 다 침하 0), 같은 h
                int au = -1, av = -1, bu = -1, bv = -1;
                for (int k = 0; k < 4000 && bu < 0; k++)
                {
                    int u = (W / 3) + (k % 120), v = (W / 3) + (k / 120);
                    if (s.SunkDepthAt(u, v) != 0) continue;
                    if (au < 0) { au = u; av = v; continue; }
                    if (Math.Abs(s.HeightAt(u, v) - s.HeightAt(au, av)) >= 2 && s.SunkDepthAt(u, v) == 0) { bu = u; bv = v; }
                }
                // (iii) 침하 열: 동굴 입구 열
                int su = -1, sv = -1; FaceFrame frame = FaceFrame.ForNormal(normal, field.WorldSize);
                foreach (Int3 entrance in field.CaveEntrances)
                {
                    Int3 fc = frame.ToFaceCell(SlotCellMapper.SourceCellToWorldCell(placement, entrance, field.SlotSize));
                    int u = (fc.X * refine) + (refine / 2), v = (fc.Z * refine) + (refine / 2);
                    if (u >= 0 && v >= 0 && u < W && v < W && s.SunkDepthAt(u, v) >= 2) { su = u; sv = v; break; }
                }
                var cols = new List<(string tag, int u, int v)>();
                if (cu >= 0) cols.Add(("same-column", cu, cv));
                if (au >= 0) cols.Add(("colA", au, av));
                if (bu >= 0) cols.Add(("colB", bu, bv));
                if (su >= 0) cols.Add(("sunk", su, sv));
                foreach (var (tag, tu, tv) in new[] { ("tilted-edge-A", 6, W / 2), ("tilted-edge-B", W - 7, W / 3), ("tilted-corner", 6, W - 7) })   // 면 모서리 근처(법선이 축에서 기울어진 곳)
                    if (s.SunkDepthAt(tu, tv) == 0) cols.Add((tag, tu, tv));
                foreach (var (tag, u0, v0) in cols)
                {
                    float uu = u0 + 0.5f, vv = v0 + 0.5f;
                    int H = s.HeightAt(u0, v0), sunk = s.SunkDepthAt(u0, v0);
                    SurfaceVector3 G = s.ColumnPosition(uu, vv), n = s.SurfaceNormalAt(uu, vv);
                    foreach (var (refLabel, rr, hs) in new[] { ("ref=W", reference, new float[] { H - 2f, H - 1f, H, H + 1f, H + 2f, 7f, 8f }), ("ref=100(정본 예시)", 100, new float[] { 98f, 101f }) })
                    foreach (float h in hs)
                    {
                        SurfaceVector3 P = Display(s, uu, h, vv, rr), Q = s.WorldPosition(uu, h, vv);
                        double exp = (double)h - rr - ((double)sunk * refine);        // 표시(공통 기준) 오프셋의 독립 도출값
                        double expPhys = (double)h - H - ((double)sunk * refine);     // 물리 오프셋의 독립 도출값
                        h2.Add($"{{\"seed\":{seed},\"face\":\"{normal.X},{normal.Y},{normal.Z}\",\"case\":\"{tag}\",\"u\":{F(uu)},\"v\":{F(vv)},\"ref\":{rr},\"refLabel\":\"{refLabel}\",\"h\":{FS(h)},\"H\":{H},\"sunk\":{sunk},\"expDisplay\":{F(exp)},\"obsDisplay\":{F(Dot(P, G, n))},\"expPhysical\":{F(expPhys)},\"obsPhysical\":{F(Dot(Q, G, n))},\"display\":{V3(P)},\"physical\":{V3(Q)},\"ulp\":{F(MaxUlp(P))}}}");
                    }
                }
            }
        }
        sb.Append("\"h2\":[" + string.Join(",", h2) + "],");
        // ---------------- H3 ----------------
        var h3 = new List<string>();
        var rot = CubePlacement.CreateInitial().RotateLayer(Axis.Y, 2, 1).RotateLayer(Axis.X, 0, -1);
        var restored = rot.RotateLayer(Axis.X, 0, 1).RotateLayer(Axis.Y, 2, -1);
        sb.Append($"\"rotation\":{{\"restoredIsInitial\":{(restored.IsSameAs(CubePlacement.CreateInitial()) ? "true" : "false")}}},");
        foreach (int seed in new[] { 12345, 1900592945 })
        foreach (var (pname, placement) in new[] { ("initial", CubePlacement.CreateInitial()), ("rotated Y2+1,X0-1", rot), ("restored", restored) })
        {
            var field = new TerrainField(seed, SlotScale.DefaultSlotCells);
            var surfaces = Faces.Select(n => new DetailSurface(field, placement, n, refine)).ToArray();
            int W = surfaces[0].Width, reference = W;
            float[] T = { 0f, 0.5f, 7.25f, W * 0.25f, W * 0.37f, W / 2f, W * 0.75f, W - 7.25f, W - 0.5f, W };
            // 6면 중앙
            for (int f = 0; f < 6; f++)
            {
                var s = surfaces[f]; float c = W / 2f; int H = s.HeightAt((int)c, (int)c);
                h3.Add($"{{\"kind\":\"center\",\"seed\":{seed},\"placement\":\"{pname}\",\"face\":{f},\"u\":{F(c)},\"v\":{F(c)},\"H\":{H},\"displayTop\":{V3(Display(s, c, H, c, reference))},\"physicalTop\":{V3(s.WorldPosition(c, H, c))},\"displayRef\":{V3(Display(s, c, reference, c, reference))}}}");
            }
            // 면 경계 표본: 면마다 4변 × T. 대응은 기준면 점(ColumnPosition)의 3D 근접으로 찾는다(두 면의 같은 이음선 위 점은 같은 3D 위치).
            var pts = new List<(int f, string edge, float u, float v, SurfaceVector3 g)>();
            for (int f = 0; f < 6; f++) foreach (float t in T)
            {
                pts.Add((f, "u0", 0f, t, surfaces[f].ColumnPosition(0f, t))); pts.Add((f, "uW", W, t, surfaces[f].ColumnPosition(W, t)));
                pts.Add((f, "v0", t, 0f, surfaces[f].ColumnPosition(t, 0f))); pts.Add((f, "vW", t, W, surfaces[f].ColumnPosition(t, W)));
            }
            var seen = new HashSet<string>();
            for (int i = 0; i < pts.Count; i++) for (int j = i + 1; j < pts.Count; j++)
            {
                if (pts[i].f == pts[j].f) continue;
                if (Dist(pts[i].g, pts[j].g) > 0.05) continue;
                var A = pts[i]; var B = pts[j]; var sa = surfaces[A.f]; var sb2 = surfaces[B.f];
                // 한 면이 같은 이음 점을 여러 번(모서리) 가질 수 있어 (면쌍, 3D 위치) 단위로 중복 제거한다.
                string key = $"{Math.Min(A.f, B.f)}-{Math.Max(A.f, B.f)}@{Math.Round(A.g.X, 2)},{Math.Round(A.g.Y, 2)},{Math.Round(A.g.Z, 2)}";
                if (!seen.Add(key)) continue;
                int HA = sa.HeightAt((int)Math.Floor(Math.Min(A.u, W - 1)), (int)Math.Floor(Math.Min(A.v, W - 1))), HB = sb2.HeightAt((int)Math.Floor(Math.Min(B.u, W - 1)), (int)Math.Floor(Math.Min(B.v, W - 1)));
                float hc = reference + 5f;
                SurfaceVector3 dA = Display(sa, A.u, hc, A.v, reference), dB = Display(sb2, B.u, hc, B.v, reference);
                SurfaceVector3 pA = sa.WorldPosition(A.u, hc, A.v), pB = sb2.WorldPosition(B.u, hc, B.v);
                SurfaceVector3 tA = Display(sa, A.u, HA, A.v, reference), tB = Display(sb2, B.u, HB, B.v, reference);
                SurfaceVector3 qA = sa.WorldPosition(A.u, HA, A.v), qB = sb2.WorldPosition(B.u, HB, B.v);
                int cnt = pts.Count(p => Dist(p.g, A.g) <= 0.05 && p.f != A.f) + 1;
                h3.Add($"{{\"kind\":\"{(cnt >= 3 ? "corner" : "edge")}\",\"seed\":{seed},\"placement\":\"{pname}\",\"faceA\":{A.f},\"faceB\":{B.f},\"edgeA\":\"{A.edge}\",\"edgeB\":\"{B.edge}\",\"uvA\":[{F(A.u)},{F(A.v)}],\"uvB\":[{F(B.u)},{F(B.v)}],\"HA\":{HA},\"HB\":{HB},\"sunkA\":{sa.SunkDepthAt((int)Math.Min(A.u, W - 1), (int)Math.Min(A.v, W - 1))},\"sunkB\":{sb2.SunkDepthAt((int)Math.Min(B.u, W - 1), (int)Math.Min(B.v, W - 1))},\"gapBaseG\":{F(Dist(A.g, B.g))},\"gapDisplayCommonH\":{F(Dist(dA, dB))},\"gapPhysicalCommonH\":{F(Dist(pA, pB))},\"gapDisplayTop\":{F(Dist(tA, tB))},\"gapPhysicalTop\":{F(Dist(qA, qB))},\"intendedStep\":{Math.Abs(HA - HB)},\"displayCommonA\":{V3(dA)},\"displayCommonB\":{V3(dB)},\"displayTopA\":{V3(tA)},\"displayTopB\":{V3(tB)}}}");
            }
            // 경계 밖 장식: 경계 밖 좌표는 경계 점으로 붙어야 한다
            for (int f = 0; f < 6; f++)
            {
                var s = surfaces[f]; float mid = W / 2f; int H0 = s.HeightAt(0, (int)mid), H1 = s.HeightAt(W - 1, (int)mid);
                var cases = new[] { ("u<0 (−0.5)", -0.5f, mid, 0f, mid, H0), ("u<0 (−2.25)", -2.25f, mid, 0f, mid, H0), ("u>W (+0.5)", W + 0.5f, mid, W, mid, H1), ("u>W (+2.25)", W + 2.25f, mid, W, mid, H1) };
                foreach (var (label, ou, ov, bu, bv, H) in cases)
                {
                    float h = H + 0.7f;
                    h3.Add($"{{\"kind\":\"outside\",\"seed\":{seed},\"placement\":\"{pname}\",\"face\":{f},\"label\":\"{label}\",\"gapOutsideToBoundaryDisplay\":{F(Dist(Display(s, ou, h, ov, reference), Display(s, bu, h, bv, reference)))},\"gapOutsideToBoundaryPhysical\":{F(Dist(s.WorldPosition(ou, h, ov), s.WorldPosition(bu, h, bv)))},\"display\":{V3(Display(s, ou, h, ov, reference))},\"boundaryDisplay\":{V3(Display(s, bu, h, bv, reference))}}}");
                }
                // 소품 밑면과 지형 사이 간격(법선 오프셋 차). 지형 윗면 h=HeightAt, 소품 밑면 h=HeightAt+e
                for (int k = 0; k < 6; k++)
                {
                    int pu = (int)(W * (0.1f + (0.15f * k))), pv = (int)(W * (0.9f - (0.13f * k)));
                    float uu = pu + 0.5f, vv = pv + 0.5f; int H = s.HeightAt(pu, pv); SurfaceVector3 G = s.ColumnPosition(uu, vv), n = s.SurfaceNormalAt(uu, vv);
                    foreach (float e in new[] { 0f, 0.12f, 0.3f, 0.7f })
                    {
                        double gd = Dot(Display(s, uu, H + e, vv, reference), G, n) - Dot(Display(s, uu, H, vv, reference), G, n);
                        double gp = Dot(s.WorldPosition(uu, H + e, vv), G, n) - Dot(s.WorldPosition(uu, H, vv), G, n);
                        h3.Add($"{{\"kind\":\"propBase\",\"seed\":{seed},\"placement\":\"{pname}\",\"face\":{f},\"u\":{F(uu)},\"v\":{F(vv)},\"H\":{H},\"sunk\":{s.SunkDepthAt(pu, pv)},\"e\":{FS(e)},\"gapDisplay\":{F(gd)},\"gapPhysical\":{F(gp)},\"expected\":{FS(e)}}}");
                    }
                }
            }
        }
        sb.Append("\"h3\":[" + string.Join(",", h3) + "]}");
        File.WriteAllText(outPath, sb.ToString(), new UTF8Encoding(false));
        Console.WriteLine($"h2={h2.Count} h3={h3.Count}");
        return 0;
    }
}
