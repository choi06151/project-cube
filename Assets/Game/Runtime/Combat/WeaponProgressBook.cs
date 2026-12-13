using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>무기 종류별 진화·각성 기록 묶음. 한 판이 끝나면 비운다.</summary>
    public sealed class WeaponProgressBook
    {
        private readonly Dictionary<string, WeaponProgress> _byWeapon = new(StringComparer.Ordinal);

        /// <summary>그 무기의 기록. 없으면 새로 만든다.</summary>
        public WeaponProgress Of(string weaponId)
        {
            if (!_byWeapon.TryGetValue(weaponId ?? string.Empty, out WeaponProgress progress))
            {
                progress = new WeaponProgress();
                _byWeapon[weaponId ?? string.Empty] = progress;
            }

            return progress;
        }

        public void Clear()
        {
            _byWeapon.Clear();
        }
    }
}
