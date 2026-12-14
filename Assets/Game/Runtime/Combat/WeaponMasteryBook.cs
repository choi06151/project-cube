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

        /// <summary>처치 하나를 그 무기에 기록한다.</summary>
        public void RecordKill(string weaponId, WeaponStage stage)
        {
            string key = weaponId ?? string.Empty;
            if (!_byWeapon.TryGetValue(key, out Entry entry) || entry.Stage != stage)
            {
                entry = new Entry { Stage = stage };
                _byWeapon[key] = entry;
            }

            entry.Kills++;
        }

        /// <summary>현재 단계(진화 상태)에서 쌓인 처치 수.</summary>
        public int KillsOf(string weaponId, WeaponStage stage)
        {
            return _byWeapon.TryGetValue(weaponId ?? string.Empty, out Entry entry) && entry.Stage == stage ? entry.Kills : 0;
        }

        /// <summary>숙련 단계(0부터).</summary>
        public int LevelOf(string weaponId, WeaponStage stage) => WeaponMastery.LevelFor(KillsOf(weaponId, stage));

        /// <summary>기록을 비운다(새 판).</summary>
        public void Clear() => _byWeapon.Clear();

        private sealed class Entry
        {
            public WeaponStage Stage;
            public int Kills;
        }
    }
}
