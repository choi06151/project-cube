using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class CaveRoomThemeLookupTests
    {
        [Test]
        public void ThemeForRoom_MatchesPlanForNonCoreRooms()
        {
            TerrainField terrain = new TerrainField(12345, 40);
            CaveRoomThemePlan plan = CaveRoomThemePlan.ForTerrain(terrain, null);

            Assert.Greater(plan.RoomInfos.Count, 0);
            for (int i = 0; i < plan.RoomInfos.Count; i++)
            {
                CaveRoomThemeInfo info = plan.RoomInfos[i];
                Assert.AreEqual(info.Theme, CaveRoomThemePlan.ThemeForRoom(terrain.Seed, i, info.Room), $"방 {i}");
            }
        }

        [Test]
        public void ThemeForRoom_AntRoomsAreColonyAndDungeonRoomsAreNot()
        {
            TerrainField terrain = new TerrainField(12345, 40);
            for (int i = 0; i < terrain.CaveRooms.Count; i++)
            {
                CaveRoom room = terrain.CaveRooms[i];
                DungeonTheme theme = CaveRoomThemePlan.ThemeForRoom(terrain.Seed, i, room);
                Assert.AreEqual(room.Kind != CaveRoomKind.Dungeon, theme == DungeonTheme.AntColony, $"방 {i}");
            }
        }
    }
}
