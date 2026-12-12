namespace CUBE.Combat
{
    /// <summary>화면 반응(멈춤·흔들림)을 고르는 순간의 종류.</summary>
    public enum HitFeelKind
    {
        /// <summary>화상·낙하처럼 공격이 아닌 피해를 받았다.</summary>
        Scratch,

        /// <summary>던진 무기가 맞았다.</summary>
        Shot,

        /// <summary>근접 공격이 맞았다.</summary>
        Melee,

        /// <summary>적을 쓰러뜨렸다.</summary>
        Kill,

        /// <summary>플레이어가 공격에 맞았다.</summary>
        Hurt,

        /// <summary>플레이어가 쓰러졌다.</summary>
        Death,
    }
}
