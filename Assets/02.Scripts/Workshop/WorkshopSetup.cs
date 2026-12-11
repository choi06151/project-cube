using System.Collections.Generic;

namespace CUBE.Workshop
{
    /// <summary>재시작이 되돌아가는 시작 조건. 만든 뒤에는 바뀌지 않는다.</summary>
    internal sealed class WorkshopSetup
    {
        private WorkshopSetup(string weaponId, List<string> floorWeapons, List<string> items, List<WorkshopEnemyGroup> enemies)
        {
            WeaponId = weaponId;
            FloorWeapons = floorWeapons;
            Items = items;
            Enemies = enemies;
        }

        public string WeaponId { get; }

        public IReadOnlyList<string> FloorWeapons { get; }

        public IReadOnlyList<string> Items { get; }

        public IReadOnlyList<WorkshopEnemyGroup> Enemies { get; }

        /// <summary>넘겨받은 목록을 복사해 둔다. 이후 원본이 바뀌어도 시작 조건은 그대로다.</summary>
        public static WorkshopSetup From(
            string weaponId,
            IEnumerable<string> floorWeapons,
            IEnumerable<string> items,
            IEnumerable<WorkshopEnemyGroup> enemies)
        {
            return new WorkshopSetup(
                weaponId,
                new List<string>(floorWeapons),
                new List<string>(items),
                new List<WorkshopEnemyGroup>(enemies));
        }
    }
}
