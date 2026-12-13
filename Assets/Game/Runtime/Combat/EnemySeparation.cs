using System;

namespace CUBE.Combat
{
    /// <summary>겹친 적들을 서로 밀어내는 계산. 떼가 한 점에 포개지지 않게 한다.</summary>
    public static class EnemySeparation
    {
        private const float Epsilon = 0.0001f;

        /// <summary>
        /// 앞에서 <paramref name="count"/> 개의 원이 겹친 만큼 벌어지도록 각자 움직일 변위를 <paramref name="pushes"/> 에 쓴다.
        /// 큰 몸은 덜 밀린다(넓이 비례).
        /// </summary>
        public static void Resolve(CombatVector[] positions, float[] radii, int count, CombatVector[] pushes)
        {
            for (int i = 0; i < count; i++)
            {
                pushes[i] = default;
            }

            for (int i = 0; i < count; i++)
            {
                for (int j = i + 1; j < count; j++)
                {
                    CombatVector apart = positions[j] - positions[i];
                    float distance = apart.Length;
                    float overlap = radii[i] + radii[j] - distance;
                    if (overlap <= 0f)
                    {
                        continue;
                    }

                    // 정확히 겹치면 방향이 없으므로 순번으로 정한 방향으로 가른다(실행마다 같다).
                    CombatVector direction = distance > Epsilon
                        ? apart * (1f / distance)
                        : new CombatVector((float)Math.Cos(i * 2.4f + j), (float)Math.Sin(i * 2.4f + j));
                    float massI = radii[i] * radii[i];
                    float massJ = radii[j] * radii[j];
                    float total = massI + massJ;
                    float shareI = total > 0f ? massJ / total : 0.5f;
                    pushes[i] -= direction * (overlap * shareI);
                    pushes[j] += direction * (overlap * (1f - shareI));
                }
            }
        }
    }
}
