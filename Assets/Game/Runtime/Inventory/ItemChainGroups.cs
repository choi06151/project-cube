using System.Collections.Generic;

namespace CUBE.Inventory
{
    /// <summary>
    /// 좌측 누적 줄에서 효과가 이어지는 아이템을 한 칸에 겹쳐 묶는다(<see cref="ItemChainTerms.Feeds"/>).
    /// 각 아이템은 자기를 발동시켜 주는 아이템 중 가장 먼저 먹은 것 아래에 붙는다. 칸 순서는 묶음 맨 앞 아이템을 먹은 순서다.
    /// </summary>
    public static class ItemChainGroups
    {
        /// <summary>
        /// 칸마다 <paramref name="ids"/> 의 번호 목록을 돌려준다. 첫 번호가 칸의 바탕 아이템이고, 뒤로 갈수록 이어지는 아이템이다.
        /// 모든 번호는 정확히 한 칸에 한 번 들어간다.
        /// </summary>
        public static List<int[]> Build(IReadOnlyList<string> ids)
        {
            int count = ids.Count;
            var parent = new int[count];
            for (int i = 0; i < count; i++)
            {
                parent[i] = -1;
            }

            for (int child = 0; child < count; child++)
            {
                for (int candidate = 0; candidate < count; candidate++)
                {
                    if (ItemChainTerms.Feeds(ids[candidate], ids[child]) && !IsAncestorOrSelf(parent, child, candidate))
                    {
                        parent[child] = candidate;
                        break;
                    }
                }
            }

            var groups = new List<int[]>();
            var members = new List<int>();
            for (int root = 0; root < count; root++)
            {
                if (parent[root] != -1)
                {
                    continue;
                }

                members.Clear();
                AddWithChildren(parent, root, members);
                groups.Add(members.ToArray());
            }

            return groups;
        }

        // candidate 를 child 의 부모로 삼으면 고리가 생기는가: candidate 가 child 자신이거나 child 의 자손이면 생긴다.
        private static bool IsAncestorOrSelf(int[] parent, int child, int candidate)
        {
            for (int node = candidate; node != -1; node = parent[node])
            {
                if (node == child)
                {
                    return true;
                }
            }

            return false;
        }

        private static void AddWithChildren(int[] parent, int node, List<int> members)
        {
            members.Add(node);
            for (int i = 0; i < parent.Length; i++)
            {
                if (parent[i] == node)
                {
                    AddWithChildren(parent, i, members);
                }
            }
        }
    }
}
