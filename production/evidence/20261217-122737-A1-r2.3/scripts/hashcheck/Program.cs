// 독립 구현 교차 검증: 10-snapshot.cs 의 Mix 코드와 같은 C# 의미(unchecked, (ulong)int 부호 확장, BitConverter)로
// JS 기준 구현과 같은 합성 입력의 해시를 계산한다. Unity 불필요. 읽기 전용.
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Text; using System.Text.Json;
class P
{
    static ulong full;
    static void Mix(ulong x) { unchecked { full = (full ^ x) * 1099511628211UL; } }
    static float B2F(int b) => BitConverter.Int32BitsToSingle(b);
    static int[][] Rows(JsonElement e) => e.EnumerateArray().Select(r => r.EnumerateArray().Select(x => x.GetInt32()).ToArray()).ToArray();
    static string Hex(ulong h) => h.ToString("X16");
    static string R(double d) => d.ToString("R", System.Globalization.CultureInfo.InvariantCulture);
    static void Main(string[] a)
    {
        var fx = JsonDocument.Parse(File.ReadAllText(a[0])).RootElement;
        var sb = new StringBuilder(); var res = new Dictionary<string, object>();
        var fh = new Dictionary<string, string>();
        foreach (var m in fx.GetProperty("meshes").EnumerateObject())
        {
            full = 1469598103934665603UL;
            var pos = Rows(m.Value.GetProperty("positions")); var nrm = Rows(m.Value.GetProperty("normals"));
            var uv0 = Rows(m.Value.GetProperty("uv0")); var uv1 = Rows(m.Value.GetProperty("uv1"));
            foreach (var p in pos) foreach (var c in p) Mix((ulong)BitConverter.SingleToInt32Bits(B2F(c)));
            foreach (var p in nrm) foreach (var c in p) Mix((ulong)BitConverter.SingleToInt32Bits(B2F(c)));
            foreach (var c in m.Value.GetProperty("colors32").EnumerateArray().Select(r => r.EnumerateArray().Select(x => x.GetInt32()).ToArray())) Mix(((ulong)c[0] << 24) | ((ulong)c[1] << 16) | ((ulong)c[2] << 8) | (ulong)c[3]);
            foreach (var p in uv0) foreach (var c in p) Mix((ulong)BitConverter.SingleToInt32Bits(B2F(c)));
            foreach (var p in uv1) foreach (var c in p) Mix((ulong)BitConverter.SingleToInt32Bits(B2F(c)));
            foreach (var t in m.Value.GetProperty("triangles").EnumerateArray()) Mix((ulong)t.GetInt32());
            fh[m.Name] = Hex(full);
        }
        res["fullHash"] = fh;
        var vh = new Dictionary<string, string>();
        foreach (var m in fx.GetProperty("vhash").EnumerateObject())
        {
            double s = 0; foreach (var p in Rows(m.Value)) { float x = B2F(p[0]), y = B2F(p[1]), z = B2F(p[2]); s += (x * 1.0 + y * 3.0 + z * 7.0); }
            vh[m.Name] = R(s);
        }
        res["vhash"] = vh;
        var ml = new Dictionary<string, string>();
        foreach (var m in fx.GetProperty("meshLocal").EnumerateObject())
        {
            var verts = Rows(m.Value.GetProperty("vertices")); var idx = m.Value.GetProperty("indices").EnumerateArray().Select(x => x.GetUInt32()).ToArray();
            full = 1469598103934665603UL; Mix((ulong)verts.Length); Mix((ulong)idx.Length);
            foreach (var p in verts) foreach (var c in p) Mix((ulong)BitConverter.SingleToInt32Bits(B2F(c)));
            foreach (var i in idx) Mix((ulong)i);
            ml[m.Name] = Hex(full);
        }
        res["meshLocalHash"] = ml;
        var sm = new Dictionary<string, string>();
        foreach (var m in fx.GetProperty("subMesh").EnumerateObject())
        {
            full = 1469598103934665603UL; var arr = m.Value.EnumerateArray().ToArray(); Mix((ulong)arr.Length);
            foreach (var d in arr) { Mix((ulong)d.GetProperty("indexStart").GetInt32()); Mix((ulong)d.GetProperty("indexCount").GetInt32()); Mix((ulong)d.GetProperty("topology").GetInt32()); Mix((ulong)d.GetProperty("baseVertex").GetInt32()); }
            sm[m.Name] = Hex(full);
        }
        res["subMeshRangesHash"] = sm;
        var nums = new List<object>();
        foreach (var t in fx.GetProperty("nums").EnumerateArray())
        {
            string txt = t.GetString(); double d = JsonDocument.Parse(txt).RootElement.GetDouble(); float f = (float)d;
            nums.Add(new { text = txt, f32bits = float.IsInfinity(f) ? (int?)null : BitConverter.SingleToInt32Bits(f), inf = float.IsInfinity(f) });
        }
        res["nums"] = nums;
        Console.WriteLine(JsonSerializer.Serialize(res, new JsonSerializerOptions { WriteIndented = true }));
    }
}
