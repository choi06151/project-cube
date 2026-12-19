using System;
using System.Collections.Generic;

namespace CUBE.World
{
    /// <summary>지하 던전 공간 유형 6종(docs/design/던전-종류와-구성.md).</summary>
    public enum DungeonTheme
    {
        RootCave = 0,
        AntColony = 1,
        AbandonedMine = 2,
        ArchiveRuins = 3,
        UndergroundCemetery = 4,
        CoreAntechamber = 5,
    }

    /// <summary>지하 방 1개의 테마·식별 정보.</summary>
    public readonly struct CaveRoomThemeInfo
    {
        public CaveRoomThemeInfo(int roomIndex, CaveRoom room, DungeonTheme theme, string label)
        {
            RoomIndex = roomIndex;
            Room = room;
            Theme = theme;
            Label = label;
        }

        public int RoomIndex { get; }

        public CaveRoom Room { get; }

        public DungeonTheme Theme { get; }

        public string Label { get; }
    }

    /// <summary>
    /// <see cref="TerrainField.CaveRooms"/> 의 모든 방에 던전 유형(6종)과 개미굴 방 식별 단서를 결정 배정한다.
    /// </summary>
    public sealed class CaveRoomThemePlan
    {
        private readonly List<CaveRoomThemeInfo> _rooms;

        private CaveRoomThemePlan(List<CaveRoomThemeInfo> rooms)
        {
            _rooms = rooms;
        }

        public IReadOnlyList<CaveRoomThemeInfo> RoomInfos => _rooms;

        public static string ThemeDisplayName(DungeonTheme theme)
        {
            return theme switch
            {
                DungeonTheme.AntColony => "개미굴",
                DungeonTheme.AbandonedMine => "폐광",
                DungeonTheme.ArchiveRuins => "기록의 유적",
                DungeonTheme.UndergroundCemetery => "지하 공동묘지",
                DungeonTheme.CoreAntechamber => "코어 전실",
                _ => "뿌리 동굴",
            };
        }

        public static CaveRoomThemePlan ForTerrain(TerrainField terrain, CoreEntrancePlan corePlan)
        {
            if (terrain == null)
            {
                throw new ArgumentNullException(nameof(terrain));
            }

            var list = new List<CaveRoomThemeInfo>(terrain.CaveRooms.Count);
            for (int i = 0; i < terrain.CaveRooms.Count; i++)
            {
                CaveRoom room = terrain.CaveRooms[i];
                if (IsCoreEntranceRoom(room, corePlan))
                {
                    list.Add(new CaveRoomThemeInfo(i, room, DungeonTheme.CoreAntechamber, "코어 전실"));
                    continue;
                }

                if (room.Kind != CaveRoomKind.Dungeon)
                {
                    string sub = room.Kind switch
                    {
                        CaveRoomKind.FoodStore => "식량 창고",
                        CaveRoomKind.Nursery => "육아방",
                        CaveRoomKind.Waste => "쓰레기 방",
                        CaveRoomKind.Queen => "여왕방",
                        _ => "통로 방",
                    };
                    list.Add(new CaveRoomThemeInfo(i, room, DungeonTheme.AntColony, $"개미굴 · {sub}"));
                    continue;
                }

                DungeonTheme picked = ThemeForRoom(terrain.Seed, i, room);
                list.Add(new CaveRoomThemeInfo(i, room, picked, ThemeDisplayName(picked)));
            }

            return new CaveRoomThemePlan(list);
        }

        private static readonly DungeonTheme[] DungeonPool =
        {
            DungeonTheme.AbandonedMine,
            DungeonTheme.ArchiveRuins,
            DungeonTheme.UndergroundCemetery,
            DungeonTheme.RootCave,
        };

        /// <summary>
        /// 방 하나의 기본 테마(코어 전실 판정 제외). 개미굴 방은 <see cref="DungeonTheme.AntColony"/>,
        /// 던전 방은 시드와 방 번호로 4종 중 하나. 지형 외관이 계획 없이 같은 결과를 얻도록 공개한다.
        /// </summary>
        public static DungeonTheme ThemeForRoom(int seed, int roomIndex, CaveRoom room)
        {
            if (room.Kind != CaveRoomKind.Dungeon)
            {
                return DungeonTheme.AntColony;
            }

            return DungeonPool[Math.Abs(seed + (roomIndex * 31)) % DungeonPool.Length];
        }

        private static bool IsCoreEntranceRoom(CaveRoom room, CoreEntrancePlan corePlan)
        {
            if (corePlan == null)
            {
                return false;
            }

            for (int i = 0; i < corePlan.Spots.Count; i++)
            {
                Int3 cell = corePlan.Spots[i].SourceCell;
                if (cell.X >= room.Min.X && cell.X <= room.Max.X
                    && cell.Y >= room.Min.Y - 2 && cell.Y <= room.Max.Y + 2
                    && cell.Z >= room.Min.Z && cell.Z <= room.Max.Z)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
