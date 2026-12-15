using System;
using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 호수 면의 수면 나눔(디렉터 요청 2026-12-14): 단색 수면 하나로 읽히지 않도록 섬 여럿과 모래톱(물 한가운데 얕은 띠)이 있다.
    /// 큰 호수 하나·한 덩어리 물(<see cref="FaceLandscapeTests"/>)은 그대로 지킨다. 문턱값은 PROVISIONAL(확정 아님)이다.
    /// </summary>
    public sealed class LakeArchipelagoTests
    {
        private const int Step = 6;
        private static readonly int[] Seeds = { 12345, 1, 777 };

        private static readonly BiomeKind[] Set =
        {
            BiomeKind.Grass, BiomeKind.Forest, BiomeKind.Snow, BiomeKind.Ice, BiomeKind.Volcano, BiomeKind.Lake,
        };

        private static TerrainField Field(int seed)
        {
            return new TerrainField(seed, SlotScale.DefaultSlotCells, BiomeMap.ForSeed(seed, Set));
        }

        private static int LakeFace(TerrainField field)
        {
            for (int face = 0; face < FaceSlots.FaceCount; face++)
            {
                if (field.Biomes.FaceBiomes[face] == BiomeKind.Lake)
                {
                    return face;
                }
            }

            throw new InvalidOperationException("호수 면이 없다");
        }

        private static Int3 CellOn(TerrainField field, int face, int u, int v)
        {
            int along = (face % 2) == 0 ? 0 : field.WorldSize - 1;
            int axis = face / 2;
            return axis == 0 ? new Int3(along, u, v) : axis == 1 ? new Int3(v, along, u) : new Int3(u, v, along);
        }

        // 격자 (Step 칸마다 한 점)의 수심. 마른 땅·물가는 0.
        private static int[,] DepthGrid(TerrainField field, int face)
        {
            int size = field.WorldSize / Step;
            var depth = new int[size, size];
            for (int u = 0; u < size; u++)
            {
                for (int v = 0; v < size; v++)
                {
                    depth[u, v] = field.WaterDepthAt(CellOn(field, face, (u * Step) + (Step / 2), (v * Step) + (Step / 2)));
                }
            }

            return depth;
        }

        [Test]
        public void LakeFace_HasSeveralIslands_SurroundedByWater()
        {
            foreach (int seed in Seeds)
            {
                TerrainField field = Field(seed);
                int[,] depth = DepthGrid(field, LakeFace(field));
                int size = depth.GetLength(0);
                var seen = new bool[size, size];
                int islands = 0;
                for (int u = 0; u < size; u++)
                {
                    for (int v = 0; v < size; v++)
                    {
                        if (depth[u, v] > 0 || seen[u, v])
                        {
                            continue;
                        }

                        int cells = 0;
                        bool touchesBorder = false;
                        var stack = new Stack<(int U, int V)>();
                        stack.Push((u, v));
                        seen[u, v] = true;
                        while (stack.Count > 0)
                        {
                            (int cu, int cv) = stack.Pop();
                            cells++;
                            touchesBorder |= cu == 0 || cv == 0 || cu == size - 1 || cv == size - 1;
                            for (int d = 0; d < 4; d++)
                            {
                                int nu = cu + (d == 0 ? 1 : d == 1 ? -1 : 0);
                                int nv = cv + (d == 2 ? 1 : d == 3 ? -1 : 0);
                                if ((uint)nu < size && (uint)nv < size && depth[nu, nv] == 0 && !seen[nu, nv])
                                {
                                    seen[nu, nv] = true;
                                    stack.Push((nu, nv));
                                }
                            }
                        }

                        islands += !touchesBorder && cells >= 3 ? 1 : 0;
                    }
                }

                Assert.That(islands, Is.GreaterThanOrEqualTo(5), $"시드 {seed}: 물에 둘러싸인 섬 수(큰 섬 하나 + 작은 섬들)");
            }
        }

        [Test]
        public void LakeFace_HasSandbars_ShallowStripsFarFromAnyShore()
        {
            foreach (int seed in Seeds)
            {
                TerrainField field = Field(seed);
                int[,] depth = DepthGrid(field, LakeFace(field));
                int size = depth.GetLength(0);
                int sandbar = 0;
                const int Reach = 3;
                for (int u = Reach; u < size - Reach; u++)
                {
                    for (int v = Reach; v < size - Reach; v++)
                    {
                        if (depth[u, v] < 1 || depth[u, v] > 2)
                        {
                            continue;
                        }

                        bool farFromLand = true;
                        for (int du = -Reach; du <= Reach && farFromLand; du += Reach)
                        {
                            for (int dv = -Reach; dv <= Reach; dv += Reach)
                            {
                                farFromLand &= depth[u + du, v + dv] > 0;
                            }
                        }

                        sandbar += farFromLand ? 1 : 0;
                    }
                }

                Assert.That(sandbar, Is.GreaterThanOrEqualTo(40), $"시드 {seed}: 물가에서 먼 얕은 띠(모래톱) 칸 수");
            }
        }
    }
}
