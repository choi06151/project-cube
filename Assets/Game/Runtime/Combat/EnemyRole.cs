namespace CUBE.Combat
{
    /// <summary>일반 적의 역할. 역할이 같으면 대응법이 같다(docs/design/적-도감-개편.md "역할").</summary>
    public enum EnemyRole
    {
        /// <summary>떼: 약하고 빠르며 여럿이 몰려온다.</summary>
        Swarm,

        /// <summary>돌격: 예고 뒤 직선으로 달려들고 빗나가면 빈틈이 크다.</summary>
        Charger,

        /// <summary>사수: 멀리서 쏘고 붙으면 약하다.</summary>
        Shooter,

        /// <summary>중장: 크고 단단하다.</summary>
        Heavy,
    }
}
