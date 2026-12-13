using System;
using CUBE.Combat;
using UnityEngine;

namespace CUBE.Workshop
{
    /// <summary>적 한 무리: 종류, 수량, 스폰 지점 번호.</summary>
    [Serializable]
    public sealed class WorkshopEnemyGroup
    {
        /// <summary>한 무리의 최대 수.</summary>
        public const int MaxCount = 12;

        [CatalogId(CatalogKind.Enemy)]
        [SerializeField] private string _slug = "field_mouse";

        [Range(1, MaxCount)]
        [SerializeField] private int _count = 1;

        [Tooltip("Enemy Spawns 목록의 번호(0부터).")]
        [Min(0)]
        [SerializeField] private int _spawnPoint;

        [Tooltip("이 무리에 덧씌울 변이. None 이면 보통 적이다.")]
        [SerializeField] private EnemyMutation _mutation;

        public WorkshopEnemyGroup()
        {
        }

        public WorkshopEnemyGroup(string slug, int count, int spawnPoint, EnemyMutation mutation = EnemyMutation.None)
        {
            _slug = slug;
            _count = Mathf.Clamp(count, 1, MaxCount);
            _spawnPoint = Mathf.Max(0, spawnPoint);
            _mutation = mutation;
        }

        /// <summary>적 종류(<c>EnemyKind.Slug</c>).</summary>
        public string Slug => _slug;

        public int Count => _count;

        public int SpawnPoint => _spawnPoint;

        public EnemyMutation Mutation => _mutation;
    }
}
