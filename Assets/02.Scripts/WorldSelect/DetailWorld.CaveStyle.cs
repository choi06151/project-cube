using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 굴 속 바닥·벽 색(디렉터 요청 2026-12-19): 일반 굴은 그 자리 군계의 암질로, 던전 방은 방 유형(개미굴·폐광·유적·공동묘지·뿌리 동굴)의 인공 외관으로 칠한다.
    /// PROVISIONAL(확정 아님): 모든 색·무늬는 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        // 세트 = 군계 9 + 던전 테마 6. 세트마다 바닥 3단 + 벽 3단.
        private const int CaveTintSets = BiomeMap.BiomeCount + 6;
        private const int CaveTintColorCount = CaveTintSets * 6;

        private static readonly Color[] CaveFloorTone =
        {
            new(0.50f, 0.46f, 0.36f), // 초원: 흙내 나는 굴
            new(0.40f, 0.32f, 0.22f), // 숲: 뿌리 갈색
            new(0.66f, 0.70f, 0.80f), // 설원: 서리 낀 돌
            new(0.66f, 0.82f, 0.95f), // 빙판: 옅은 푸른 얼음(2026-12-20 디렉터: 남색까지 가면 얼음 느낌이 아님)
            new(0.30f, 0.20f, 0.18f), // 화산: 그을린 현무암
            new(0.40f, 0.52f, 0.52f), // 호수: 젖은 청회색
            new(0.80f, 0.62f, 0.40f), // 사막: 사암
            new(0.52f, 0.44f, 0.68f), // 수정: 자수정빛
            new(0.34f, 0.46f, 0.46f), // 버섯: 청록 균사
            new(0.58f, 0.42f, 0.28f), // 개미굴: 다진 진흙
            new(0.46f, 0.40f, 0.34f), // 폐광: 부서진 자갈
            new(0.76f, 0.72f, 0.62f), // 기록의 유적: 다듬은 석판
            new(0.40f, 0.42f, 0.48f), // 공동묘지: 차가운 판석
            new(0.32f, 0.30f, 0.46f), // 코어 전실: 남보라 석재
            new(0.44f, 0.36f, 0.26f), // 뿌리 동굴: 뿌리 얽힌 흙
        };

        private static readonly Color[] CaveWallTone =
        {
            new(0.34f, 0.36f, 0.30f),
            new(0.26f, 0.24f, 0.18f),
            new(0.46f, 0.50f, 0.62f),
            new(0.40f, 0.60f, 0.84f),
            new(0.17f, 0.11f, 0.11f),
            new(0.26f, 0.36f, 0.40f),
            new(0.62f, 0.42f, 0.28f),
            new(0.34f, 0.28f, 0.50f),
            new(0.30f, 0.24f, 0.38f),
            new(0.42f, 0.29f, 0.20f),
            new(0.28f, 0.25f, 0.24f),
            new(0.56f, 0.53f, 0.48f),
            new(0.22f, 0.24f, 0.30f),
            new(0.20f, 0.18f, 0.32f),
            new(0.30f, 0.24f, 0.18f),
        };

        // 단 0 = 기본, 1 = 어둡게, 2 = 밝게(기존 3단 팔레트와 같은 순서).
        private static readonly float[] CaveShade = { 1f, 0.92f, 1.08f };

        private int _caveRoomHint;

        private static Color CaveTintValue(int index)
        {
            int set = index / 6;
            bool wall = (index % 6) >= 3;
            Color tone = (wall ? CaveWallTone : CaveFloorTone)[set];
            float k = CaveShade[index % 3];
            return new Color(Mathf.Clamp01(tone.r * k), Mathf.Clamp01(tone.g * k), Mathf.Clamp01(tone.b * k));
        }

        private static int CaveTintColor(int set, bool wall, int shade)
        {
            return PC(PropColor.CaveTint) + (set * 6) + (wall ? 3 : 0) + shade;
        }

        // 굴 공기 칸 air 둘레의 바닥/벽 색. 방이면 방 테마, 아니면 군계 색조. 던전 방은 바닥을 바둑판, 벽을 가로 줄눈으로 나눠 인공 구조로 읽히게 한다.
        private int CaveSurfaceColor(Int3 solid, Int3 air, bool top)
        {
            Int3 source = _surface.SourceCellOfWorld(air);
            TerrainField terrain = _surface.Terrain;
            // 거친 질감: 칸마다 명암 단계를 불규칙하게 흩뿌려 매끈한 면을 깬다(디렉터 2026-12-19 "거친 텍스쳐").
            int shade = Hash(solid, 79) % 3;
            if (terrain.CaveKindAt(source) == CaveKind.Room && TryFindCaveRoom(terrain, source, out DungeonTheme theme))
            {
                shade = Hash(solid, 83) % 5 == 0 ? Hash(solid, 89) % 3 : top ? ((solid.X + solid.Z) & 1) * 2 : (solid.Y & 1) == 0 ? 0 : 1;
                return CaveTintColor(BiomeMap.BiomeCount + (int)theme, !top, shade);
            }

            BiomeKind biome = SlotBiomeAt(source);
            return CaveTintColor((int)biome, !top, shade);
        }

        private bool TryFindCaveRoom(TerrainField terrain, Int3 cell, out DungeonTheme theme)
        {
            var rooms = terrain.CaveRooms;
            int count = rooms.Count;
            for (int n = 0; n < count; n++)
            {
                // 직전에 맞은 방부터 찾는다: 이어지는 면은 같은 방에 몰려 있다.
                int i = (_caveRoomHint + n) % count;
                CaveRoom room = rooms[i];
                if (cell.X >= room.Min.X && cell.X <= room.Max.X
                    && cell.Y >= room.Min.Y && cell.Y <= room.Max.Y
                    && cell.Z >= room.Min.Z && cell.Z <= room.Max.Z)
                {
                    _caveRoomHint = i;
                    theme = CaveRoomThemePlan.ThemeForRoom(terrain.Seed, i, room);
                    return true;
                }
            }

            theme = DungeonTheme.RootCave;
            return false;
        }
    }
}
