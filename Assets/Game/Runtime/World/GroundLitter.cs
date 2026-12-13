using System;

namespace CUBE.World
{
    /// <summary>
    /// 블록 한 칸 단위로 깔리는 작은 바닥 장식(조약돌·마른 풀·조각·금·점무늬). 넓은 단색 바닥에 눈이 쉬어 갈 곳을 만든다.
    /// 충돌·기믹과 무관한 그림 전용이며, 큰 소품(<see cref="DetailScatter"/>)보다 촘촘하고 무리 지어 깔린다.
    /// 규칙: ① 물·용암 홈·물틈에는 없고, 버섯 갓 윗면에는 포자 점·이끼 조각만 ② 군계마다 정한 종류만 ③ 옆으로 맞붙지 않는다(체커 칸에만) ④ 큰 노이즈 무리 안에서 더 많다.
    /// </summary>
    public sealed class GroundLitter
    {
        // PROVISIONAL(확정 아님): 무리 크기(블록), 무리 문턱, 무리 안·밖 확률(체커 칸 기준, 1/1000).
        private const float PatchCell = 22f;
        private const float PatchCut = 0.56f;
        private const int InPatchPermille = 170;
        private const int OutPatchPermille = 26;

        // 군계(BiomeKind 순서)별 종류와 비중.
        private static readonly LitterKind[][] Kinds =
        {
            new[] { LitterKind.Sprig, LitterKind.Pebble, LitterKind.Specks },                   // 초원: 풀싹, 돌, 들꽃 점
            new[] { LitterKind.Flake, LitterKind.Sprig, LitterKind.Pebble },                    // 숲: 낙엽, 잔가지, 돌
            new[] { LitterKind.Pebble, LitterKind.Flake, LitterKind.Sprig },                    // 설원: 눈덩이, 얼음 조각, 마른 풀
            new[] { LitterKind.Flake, LitterKind.Crack, LitterKind.Specks },                    // 빙판: 서리 조각, 잔금, 반짝 가루
            new[] { LitterKind.Pebble, LitterKind.Flake, LitterKind.Crack, LitterKind.Specks }, // 화산: 현무암 돌, 재, 갈라짐, 불티 흔적
            new[] { LitterKind.Pebble, LitterKind.Sprig, LitterKind.Flake },                    // 호수: 자갈, 풀싹, 조개
            new[] { LitterKind.Pebble, LitterKind.Crack, LitterKind.Sprig, LitterKind.Flake },  // 사막: 돌, 마른 틈, 마른 풀, 뼈 조각
            new[] { LitterKind.Specks, LitterKind.Pebble, LitterKind.Flake },                   // 수정: 결정 가루, 운모 자갈, 결정 조각
            new[] { LitterKind.Specks, LitterKind.Flake, LitterKind.Sprig },                    // 버섯: 포자 점, 이끼, 균사 가닥
        };

        private static readonly int[][] Weights =
        {
            new[] { 50, 30, 20 },
            new[] { 50, 30, 20 },
            new[] { 45, 35, 20 },
            new[] { 45, 30, 25 },
            new[] { 35, 30, 20, 15 },
            new[] { 50, 30, 20 },
            new[] { 35, 25, 25, 15 },
            new[] { 45, 35, 20 },
            new[] { 45, 35, 20 },
        };

        private readonly uint _seed;

        /// <param name="seed">면마다 다른 배치가 나오도록 면 정보를 섞은 시드.</param>
        public GroundLitter(int seed)
        {
            _seed = unchecked((uint)seed * 0x85EBCA77u) ^ 0x2C1B3C6Du;
        }

        /// <summary>그 군계에 <paramref name="kind"/> 장식이 나올 수 있는가.</summary>
        public static bool Allows(BiomeKind biome, LitterKind kind)
        {
            int index = (int)biome;
            return index >= 0 && index < Kinds.Length && Array.IndexOf(Kinds[index], kind) >= 0;
        }

        /// <summary>열 (u, v) 바닥의 작은 장식. 없으면 <see cref="LitterKind.None"/>.</summary>
        public LitterKind LitterAt(int u, int v, BiomeKind biome, SurfaceZone zone)
        {
            int index = (int)biome;
            if (index < 0 || index >= Kinds.Length || !ZoneOpen(zone) || ((u + v) & 1) != 0)
            {
                return LitterKind.None;
            }

            int permille = PatchNoise(u, v) >= PatchCut ? InPatchPermille : OutPatchPermille;
            if ((int)(Hash(u, v, 0x1234567u) % 1000u) >= permille)
            {
                return LitterKind.None;
            }

            if (zone == SurfaceZone.CapShelf)
            {
                // 버섯 갓 윗면: 포자 점과 이끼 조각만(서 있는 풀·돌은 갓에 어울리지 않는다).
                return (Hash(u, v, 0x7654321u) % 100u) < 60u ? LitterKind.Specks : LitterKind.Flake;
            }

            int[] weights = Weights[index];
            int total = 0;
            for (int i = 0; i < weights.Length; i++)
            {
                total += weights[i];
            }

            int roll = (int)(Hash(u, v, 0x7654321u) % (uint)total);
            for (int i = 0; i < weights.Length; i++)
            {
                roll -= weights[i];
                if (roll < 0)
                {
                    return Kinds[index][i];
                }
            }

            return Kinds[index][weights.Length - 1];
        }

        private static bool ZoneOpen(SurfaceZone zone)
        {
            switch (zone)
            {
                case SurfaceZone.ShallowWater:
                case SurfaceZone.DeepWater:
                case SurfaceZone.LavaGroove:
                case SurfaceZone.Crevasse:
                    return false;
                default:
                    return true;
            }
        }

        private float PatchNoise(int u, int v)
        {
            float x = u / PatchCell;
            float y = v / PatchCell;
            int x0 = (int)Math.Floor(x);
            int y0 = (int)Math.Floor(y);
            float tx = Smooth(x - x0);
            float ty = Smooth(y - y0);
            float a = Unit(Hash(x0, y0, 0x9E37u));
            float b = Unit(Hash(x0 + 1, y0, 0x9E37u));
            float c = Unit(Hash(x0, y0 + 1, 0x9E37u));
            float d = Unit(Hash(x0 + 1, y0 + 1, 0x9E37u));
            float near = a + ((b - a) * tx);
            float far = c + ((d - c) * tx);
            return near + ((far - near) * ty);
        }

        private uint Hash(int x, int y, uint salt)
        {
            unchecked
            {
                uint h = _seed ^ salt;
                h ^= (uint)x * 0x27D4EB2Du;
                h = (h ^ (h >> 15)) * 0x85EBCA6Bu;
                h ^= (uint)y * 0x165667B1u;
                h = (h ^ (h >> 13)) * 0xC2B2AE35u;
                return h ^ (h >> 16);
            }
        }

        private static float Unit(uint h)
        {
            return (h & 0xFFFFFF) / 16777215f;
        }

        private static float Smooth(float t)
        {
            return t * t * (3f - (2f * t));
        }
    }
}
