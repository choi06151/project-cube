using CUBE.Loot;

namespace CUBE.CombatView
{
    /// <summary>3군계 160종 누적 아이템 카탈로그(<see cref="ThreeBiomeCatalogData"/>)를 화면 쪽에서 조회한다.</summary>
    public static class TestLootData
    {
        public const string BiomeId = "grass";

        public static ItemCatalog Catalog => ThreeBiomeCatalogData.Catalog;

        public static string NameOf(string id)
        {
            return ThreeBiomeCatalogData.NameOf(id);
        }
    }
}
