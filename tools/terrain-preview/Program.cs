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
        bool useBiomes = false;
        bool topDown = false;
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
                case "--biomes": useBiomes = true; break;
                case "--top": topDown = true; break;
                case "--rotate": rotate = args[++i]; break;
                default:
                    Console.Error.WriteLine($"알 수 없는 옵션: {args[i]}");
                    return 2;
            }
        }

        BiomeMap biomes = useBiomes ? BiomeMap.ForSeed(seed) : null;
        var field = new TerrainField(seed, slot, biomes);
        CubePlacement placement = CubePlacement.CreateInitial();
        foreach (string move in rotate.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] part = move.Split(',');
            placement = placement.RotateLayer(Enum.Parse<Axis>(part[0]), int.Parse(part[1]), int.Parse(part[2]));
        }

        if (topDown)
        {
            return RenderTopDown(field, biomes, placement, seed, output);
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

    // 윗면(+Y) 탑다운 지형·군계·수면·숲 식생 미리보기(396칸 슬롯 3×3 전체를 594×594로 축소 표시).
    private static int RenderTopDown(TerrainField field, BiomeMap biomes, CubePlacement placement, int seed, string output)
    {
        int size = field.WorldSize;
        int step = Math.Max(1, size / 594);
        int img = size / step;
        var pixels = new byte[img * img * 3];
        var scatter = new DetailScatter(seed);

        for (int pz = 0; pz < img; pz++)
        {
            int z = pz * step;
            for (int px = 0; px < img; px++)
            {
                int x = px * step;
                var worldCell = new Int3(x, size - 1, z);
                Int3 source = SlotCellMapper.WorldCellToSourceCell(placement, worldCell, field.SlotSize);
                int elev = field.ElevationAt(source);
                int elevX = x + step < size ? field.ElevationAt(SlotCellMapper.WorldCellToSourceCell(placement, new Int3(x + step, size - 1, z), field.SlotSize)) : elev;
                int elevZ = z + step < size ? field.ElevationAt(SlotCellMapper.WorldCellToSourceCell(placement, new Int3(x, size - 1, z + step), field.SlotSize)) : elev;
                double shade = Math.Max(0.65, Math.Min(1.25, 0.96 + ((elev - elevX) * 0.08) + ((elev - elevZ) * 0.06) + (elev * 0.012)));

                int sx = Math.Min(source.X / field.SlotSize, 2);
                int sy = Math.Min(source.Y / field.SlotSize, 2);
                int sz = Math.Min(source.Z / field.SlotSize, 2);
                BiomeKind biome = biomes != null ? biomes.OfSlot(CubePlacement.IdOf(new Int3(sx, sy, sz))) : BiomeKind.Grass;

                (double R, double G, double B) col;
                int water = field.WaterDepthAt(source);
                if (water > 0)
                {
                    col = water <= 2 ? (0.42, 0.80, 0.84) : (0.20, 0.48, 0.66);
                    shade = 1.0;
                }
                else if (field.IsShoreAt(source))
                {
                    col = (0.80, 0.76, 0.60);
                }
                else
                {
                    col = biome switch
                    {
                        BiomeKind.Forest => (0.28, 0.56, 0.34),
                        BiomeKind.Snow => (0.88, 0.92, 0.98),
                        BiomeKind.Ice => (0.56, 0.85, 0.96),
                        BiomeKind.Volcano => (0.38, 0.25, 0.24),
                        BiomeKind.Lake => (0.44, 0.68, 0.52),
                        BiomeKind.Desert => (0.90, 0.74, 0.50),
                        BiomeKind.Crystal => (0.68, 0.54, 0.92),
                        BiomeKind.Mushroom => (0.66, 0.44, 0.66),
                        _ => (0.56, 0.80, 0.46),
                    };

                    // 숲 나무 군락·공터 가시화(원본 좌표 격자 6칸마다 나무 점 표시).
                    if (biome == BiomeKind.Forest && (x % 6) < step && (z % 6) < step && scatter.TreeAt(source, biome) != TreeKind.None)
                    {
                        col = (0.14, 0.34, 0.18);
                        shade = 1.0;
                    }
                }

                // 슬롯 경계선 희미하게 표시
                bool onSeam = (x > 0 && x % field.SlotSize < step) || (z > 0 && z % field.SlotSize < step);
                if (onSeam)
                {
                    col = (col.R * 0.75 + 0.25, col.G * 0.75 + 0.25, col.B * 0.75 + 0.25);
                }

                int idx = ((pz * img) + px) * 3;
                pixels[idx] = (byte)Math.Min(255, Math.Max(0, col.R * shade * 255));
                pixels[idx + 1] = (byte)Math.Min(255, Math.Max(0, col.G * shade * 255));
                pixels[idx + 2] = (byte)Math.Min(255, Math.Max(0, col.B * shade * 255));
            }
        }

        string directory = Path.GetDirectoryName(Path.GetFullPath(output));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllBytes(output, EncodePng(pixels, img, img));
        Console.WriteLine($"topdown seed={seed} slot={field.SlotSize} -> {Path.GetFullPath(output)} ({img}x{img})");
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
