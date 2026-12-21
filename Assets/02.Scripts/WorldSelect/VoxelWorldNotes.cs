using System.Collections.Generic;

namespace CUBE.WorldSelect
{
    /// <summary>복셀 검증 도구가 읽는 짧은 진단 메모(면 전환 시간 등). 개발 중 측정용이며 게임 규칙과 무관하다.</summary>
    public static class VoxelWorldNotes
    {
        private static readonly List<string> Items = new();

        /// <summary>메모를 더한다(최대 200개, 넘으면 앞에서 버린다).</summary>
        public static void Add(string note)
        {
            if (Items.Count >= 200)
            {
                Items.RemoveAt(0);
            }

            Items.Add($"{UnityEngine.Time.time:F1}s {note}");
        }

        /// <summary>쌓인 메모를 줄 단위 문자열로 돌려주고 비운다.</summary>
        public static string Drain()
        {
            string text = string.Join("\n", Items);
            Items.Clear();
            return text;
        }
    }
}
