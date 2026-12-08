using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using CUBE.World;

// Unity 없이 TerrainField 를 아이소메트릭 PNG 로 그리는 확인 도구(게임 런타임과 무관, 개발용).
// 사용: dotnet run -c Release -- --seed 12345 --slot 16 --out out.png [--cut] [--scale 8] [--rotate Y,2,1;X,0,-1]
// 카메라는 게임과 같은 방향(윗면, -X 면, -Z 면이 보인다). --cut 은 앞쪽 사분면을 도려내 동굴 단면을 보여 준다.
internal static class Program
{
    private static int Main(string[] args)
    {
        int seed = 12345;
        int slot = 16;
        int scale = 8;
        bool cut = false;
        string output = "terrain-preview.png";
        string rotate = string.Empty;
        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--seed": seed = int.Parse(args[++i]); break;
                case "--slot": slot = int.Parse(args[++i]); break;
                case "--scale": scale = int.Parse(args[++i]); break;
                case "--out": output = args[++i]; break;
                case "--cut": cut = true; break;
                case "--rotate": rotate = args[++i]; break;
                default:
                    Console.Error.WriteLine($"알 수 없는 옵션: {args[i]}");
                    return 2;
            }
        }

        var field = new TerrainField(seed, slot);
        CubePlacement placement = CubePlacement.CreateInitial();
        foreach (string move in rotate.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] part = move.Split(',');
            placement = placement.RotateLayer(Enum.Parse<Axis>(part[0]), int.Parse(part[1]), int.Parse(part[2]));
        }

        int size = field.WorldSize;
        int half = size / 2;
        bool Solid(int x, int y, int z)
        {
            if (cut && x < half && z < half)
            {
                return false;
            }

            return x >= 0 && y >= 0 && z >= 0 && x < size && y < size && z < size && field.IsSolidInWorld(placement, new Int3(x, y, z));
        }

        int margin = 10;
        int width = (2 * size * scale) + (2 * margin);
        int height = (2 * size * scale) + (2 * margin);
        var pixels = new byte[width * height * 3];
        for (int i = 0; i < pixels.Length; i += 3)
        {
            pixels[i] = 187;
            pixels[i + 1] = 224;
            pixels[i + 2] = 250;
        }

        (double X, double Y) Project(double x, double y, double z)
        {
            return ((x - z) * scale + (size * scale) + margin, (-(x + z) * 0.5 * scale) - (y * scale) + (2 * size * scale) + margin);
        }

        // 먼 칸부터 그린다(화가 알고리즘): x, z 는 큰 쪽부터, y 는 아래부터.
        for (int x = size - 1; x >= 0; x--)
        {
            for (int z = size - 1; z >= 0; z--)
            {
                for (int y = 0; y < size; y++)
                {
                    if (!Solid(x, y, z))
                    {
                        continue;
                    }

                    // 지면 아래 몇 칸인가로 색을 나눈다(CubeTerrainRenderer 와 같은 기준).
                    var cell = new Int3(x, y, z);
                    int source = field.DepthOf(SourceCellOf(placement, cell, slot)) - field.ReliefAt(SourceCellOf(placement, cell, slot));
                    (double R, double G, double B) baseColor = source <= 0 ? (0.66, 0.84, 0.52)
                        : source <= 3 ? (0.80, 0.66, 0.52)
                        : source <= 6 ? (0.75, 0.73, 0.82)
                        : (0.62, 0.60, 0.74);

                    if (!Solid(x, y + 1, z))
                    {
                        Fill(pixels, width, height, baseColor, 1.0, Project(x, y + 1, z), Project(x + 1, y + 1, z), Project(x + 1, y + 1, z + 1), Project(x, y + 1, z + 1));
                    }

                    if (!Solid(x - 1, y, z))
                    {
                        Fill(pixels, width, height, baseColor, 0.78, Project(x, y, z), Project(x, y, z + 1), Project(x, y + 1, z + 1), Project(x, y + 1, z));
                    }

                    if (!Solid(x, y, z - 1))
                    {
                        Fill(pixels, width, height, baseColor, 0.62, Project(x, y, z), Project(x + 1, y, z), Project(x + 1, y + 1, z), Project(x, y + 1, z));
                    }
                }
            }
        }

        string directory = Path.GetDirectoryName(Path.GetFullPath(output));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllBytes(output, EncodePng(pixels, width, height));
        Console.WriteLine($"seed={seed} slot={slot} cut={cut} rotate=[{rotate}] -> {Path.GetFullPath(output)} ({width}x{height})");
        return 0;
    }

    // 현재 배치의 월드 칸을 원본 칸으로 바꾼다(깊이·기복은 원본 좌표 기준이다).
    private static Int3 SourceCellOf(CubePlacement placement, Int3 worldCell, int slot)
    {
        return SlotCellMapper.WorldCellToSourceCell(placement, worldCell, slot);
    }

    private static void Fill(byte[] pixels, int width, int height, (double R, double G, double B) color, double shade, (double X, double Y) a, (double X, double Y) b, (double X, double Y) c, (double X, double Y) d)
    {
        var points = new[] { a, b, c, d };
        double minX = Math.Min(Math.Min(a.X, b.X), Math.Min(c.X, d.X));
        double maxX = Math.Max(Math.Max(a.X, b.X), Math.Max(c.X, d.X));
        double minY = Math.Min(Math.Min(a.Y, b.Y), Math.Min(c.Y, d.Y));
        double maxY = Math.Max(Math.Max(a.Y, b.Y), Math.Max(c.Y, d.Y));
        byte r = (byte)Math.Min(255, color.R * shade * 255);
        byte g = (byte)Math.Min(255, color.G * shade * 255);
        byte bl = (byte)Math.Min(255, color.B * shade * 255);
        for (int py = (int)Math.Floor(minY); py <= (int)Math.Ceiling(maxY); py++)
        {
            for (int px = (int)Math.Floor(minX); px <= (int)Math.Ceiling(maxX); px++)
            {
                if ((uint)px >= width || (uint)py >= height || !Inside(points, px + 0.5, py + 0.5))
                {
                    continue;
                }

                int index = ((py * width) + px) * 3;
                pixels[index] = r;
                pixels[index + 1] = g;
                pixels[index + 2] = bl;
            }
        }
    }

    // 볼록 사각형 안쪽 판정(모든 변에서 같은 쪽).
    private static bool Inside((double X, double Y)[] polygon, double x, double y)
    {
        bool positive = false;
        bool negative = false;
        for (int i = 0; i < polygon.Length; i++)
        {
            (double X, double Y) p = polygon[i];
            (double X, double Y) q = polygon[(i + 1) % polygon.Length];
            double cross = ((q.X - p.X) * (y - p.Y)) - ((q.Y - p.Y) * (x - p.X));
            positive |= cross > 0;
            negative |= cross < 0;
            if (positive && negative)
            {
                return false;
            }
        }

        return true;
    }

    private static byte[] EncodePng(byte[] rgb, int width, int height)
    {
        var raw = new byte[(width * 3 + 1) * height];
        for (int y = 0; y < height; y++)
        {
            Buffer.BlockCopy(rgb, y * width * 3, raw, (y * (width * 3 + 1)) + 1, width * 3);
        }

        using var output = new MemoryStream();
        output.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        var header = new List<byte>();
        header.AddRange(BigEndian(width));
        header.AddRange(BigEndian(height));
        header.AddRange(new byte[] { 8, 2, 0, 0, 0 });
        WriteChunk(output, "IHDR", header.ToArray());

        using var compressed = new MemoryStream();
        using (var zlib = new ZLibStream(compressed, CompressionLevel.Optimal, true))
        {
            zlib.Write(raw, 0, raw.Length);
        }

        WriteChunk(output, "IDAT", compressed.ToArray());
        WriteChunk(output, "IEND", Array.Empty<byte>());
        return output.ToArray();
    }

    private static byte[] BigEndian(int value)
    {
        return new[] { (byte)(value >> 24), (byte)(value >> 16), (byte)(value >> 8), (byte)value };
    }

    private static void WriteChunk(Stream stream, string type, byte[] data)
    {
        stream.Write(BigEndian(data.Length));
        var body = new byte[4 + data.Length];
        for (int i = 0; i < 4; i++)
        {
            body[i] = (byte)type[i];
        }

        Buffer.BlockCopy(data, 0, body, 4, data.Length);
        stream.Write(body);
        stream.Write(BigEndian(unchecked((int)Crc32(body))));
    }

    private static uint Crc32(byte[] data)
    {
        uint crc = 0xFFFFFFFFu;
        foreach (byte value in data)
        {
            crc ^= value;
            for (int bit = 0; bit < 8; bit++)
            {
                crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320u : crc >> 1;
            }
        }

        return ~crc;
    }
}
