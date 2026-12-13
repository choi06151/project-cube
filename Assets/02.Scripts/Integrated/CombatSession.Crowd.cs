using System;
using CUBE.Combat;

namespace CUBE.Integrated
{
    /// <summary>전투 본체의 무리 처리: 겹친 적을 서로 밀어내 떼가 한 점에 포개지지 않게 한다.</summary>
    internal sealed partial class CombatSession
    {
        private CombatVector[] _crowdPositions = new CombatVector[32];
        private CombatVector[] _crowdPushes = new CombatVector[32];
        private float[] _crowdRadii = new float[32];
        private BiomeEnemyField.SpawnEntry[] _crowdEntries = new BiomeEnemyField.SpawnEntry[32];

        private void SeparateEnemies()
        {
            int count = 0;
            foreach (BiomeEnemyField.SpawnEntry entry in Enemies.Entries)
            {
                if (entry.Actor == null || entry.Actor.Brain.Health.IsDead)
                {
                    continue;
                }

                if (count == _crowdEntries.Length)
                {
                    int size = count * 2;
                    Array.Resize(ref _crowdPositions, size);
                    Array.Resize(ref _crowdPushes, size);
                    Array.Resize(ref _crowdRadii, size);
                    Array.Resize(ref _crowdEntries, size);
                }

                _crowdEntries[count] = entry;
                _crowdPositions[count] = entry.Actor.Brain.Position;
                _crowdRadii[count] = entry.Actor.BodyRadius;
                count++;
            }

            EnemySeparation.Resolve(_crowdPositions, _crowdRadii, count, _crowdPushes);
            for (int i = 0; i < count; i++)
            {
                // 뿌리 박힌 적은 밀리지 않는다.
                if (_crowdEntries[i].Spec.Move != EnemyMoveStyle.Rooted && _crowdPushes[i].Length > 0.0001f)
                {
                    _crowdEntries[i].Actor.Brain.ApplyPush(_crowdPushes[i]);
                }

                _crowdEntries[i] = null;
            }
        }
    }
}
