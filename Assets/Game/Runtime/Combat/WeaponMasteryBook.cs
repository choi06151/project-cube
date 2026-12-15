using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 무기 종류별 숙련 기록(한 판). 진화·각성으로 단계가 바뀌면 그 무기의 숙련은 0·첫 단계에서 다시 시작한다.
    /// </summary>
    public sealed class WeaponMasteryBook
    {
        private readonly Dictionary<string, Entry> _byWeapon = new(StringComparer.Ordinal);

        /// <summary>처치 하나를 그 무기에 기록한다. <paramref name="points"/> 는 그 처치가 채우는 숙련 점수(기본 1).</summary>
        public void RecordKill(string weaponId, WeaponStage stage, float points = 1f)
        {
            string key = weaponId ?? string.Empty;
            if (!_byWeapon.TryGetValue(key, out Entry entry) || entry.Stage != stage)
            {
                entry = new Entry { Stage = stage };
                _byWeapon[key] = entry;
            }

            entry.Points += Math.Max(0f, points);
        }

        /// <summary>현재 단계(진화 상태)에서 쌓인 숙련 점수.</summary>
        public float PointsOf(string weaponId, WeaponStage stage)
        {
            return _byWeapon.TryGetValue(weaponId ?? string.Empty, out Entry entry) && entry.Stage == stage ? entry.Points : 0f;
        }

        /// <summary>점수를 정수로 내린 값(처치 1회 = 1점일 때의 처치 수).</summary>
        public int KillsOf(string weaponId, WeaponStage stage) => (int)PointsOf(weaponId, stage);

        /// <summary>숙련 단계(0부터).</summary>
        public int LevelOf(string weaponId, WeaponStage stage) => WeaponMastery.LevelFor(PointsOf(weaponId, stage));

        /// <summary>기록을 비운다(새 판).</summary>
        public void Clear() => _byWeapon.Clear();

        private sealed class Entry
        {
            public WeaponStage Stage;
            public float Points;
        }
    }
}
