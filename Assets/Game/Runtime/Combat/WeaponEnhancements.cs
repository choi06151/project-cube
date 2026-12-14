using System;
using System.Collections.Generic;
using CUBE.Loot;

namespace CUBE.Combat
{
    /// <summary>
    /// 무기 강화(PRD 2026-12-14): 강화 시설에서 정해진 경험치를 쓰면 그 주무기에 무작위 고유 능력치 파츠가 하나 붙는다.
    /// 경험치가 부족하면 차감도 부여도 없다. 비용·후보·반복 강화 처리는 미정이다.
    /// </summary>
    public sealed class WeaponEnhancements
    {
        // PROVISIONAL(확정 아님): 강화 1회 비용.
        public const int Cost = 5;

        // PROVISIONAL(확정 아님): 파츠 후보. 반복 강화는 기존 파츠를 유지하고 덧붙인다. 최대 체력 파츠는 체력 갱신 경로가 정해지면 넣는다.
        private static readonly WeaponPart[] Candidates =
        {
            new("날 세움", ItemStat.AttackPower, 1f),
            new("가벼운 손잡이", ItemStat.AttackSpeed, 0.1f),
            new("발걸음 끈", ItemStat.MoveSpeed, 0.08f),
        };

        private static readonly IReadOnlyList<WeaponPart> None = Array.Empty<WeaponPart>();

        private readonly Dictionary<string, List<WeaponPart>> _byWeapon = new(StringComparer.Ordinal);

        /// <summary>그 무기에 붙은 파츠(붙인 순서).</summary>
        public IReadOnlyList<WeaponPart> PartsOf(string weaponId)
        {
            return _byWeapon.TryGetValue(weaponId ?? string.Empty, out List<WeaponPart> parts) ? parts : None;
        }

        /// <summary>경험치를 써서 강화한다. 부족하면 false 이고 아무것도 바뀌지 않는다.</summary>
        public bool TryEnhance(string weaponId, ExperiencePurse purse, Random random, out WeaponPart part)
        {
            if (purse == null)
            {
                throw new ArgumentNullException(nameof(purse));
            }

            if (random == null)
            {
                throw new ArgumentNullException(nameof(random));
            }

            part = default;
            if (!purse.TrySpend(Cost))
            {
                return false;
            }

            part = Candidates[random.Next(Candidates.Length)];
            string key = weaponId ?? string.Empty;
            if (!_byWeapon.TryGetValue(key, out List<WeaponPart> parts))
            {
                parts = new List<WeaponPart>();
                _byWeapon[key] = parts;
            }

            parts.Add(part);
            return true;
        }

        /// <summary>비운다(새 판).</summary>
        public void Clear() => _byWeapon.Clear();
    }
}
