namespace CUBE.Combat
{
    /// <summary><see cref="ItemArts"/> 가 싸움터에서 보고 시키는 것. 무기가 쓰는 <see cref="IWeaponField"/> 에 플레이어 쪽을 더했다.</summary>
    public interface IItemField : IWeaponField
    {
        Health PlayerHealth { get; }

        /// <summary>보호막이 한 겹이라도 있는가.</summary>
        bool HasShield { get; }

        /// <summary>무기의 늦은 타격이 아직 들어오는 중인가. 끝나야 헛쳤는지 알 수 있다.</summary>
        bool IsAttackPending { get; }

        /// <summary>보호막이 없으면 한 겹 준다. 실제로 생겼으면 true.</summary>
        bool GrantShield();

        /// <summary>아이템이 직접 주는 피해. 근접·투척 적중으로 치지 않아 다른 적중 아이템을 다시 부르지 않는다.</summary>
        void StrikeByItem(string itemId, WeaponTarget target, int damage, CombatVector from);

        /// <summary>그 자리의 적이 플레이어 대신 바라볼 미끼(무기·아이템 모두). 없으면 null.</summary>
        CombatVector? LureFor(CombatVector position);

        /// <summary>아이템이 실제로 발동했다.</summary>
        void Announce(string itemId, string condition, string result);
    }
}
