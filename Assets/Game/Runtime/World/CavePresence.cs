namespace CUBE.World
{
    /// <summary>
    /// 플레이어가 동굴 안(지붕 아래이거나 입구 구덩이 안)에 있는지. 예전에는 SlotExplorer._covered 하나가 아래 세 역할을 모두 맡았다.
    /// 값이 바뀌는 규칙은 같고(땅에 서 있을 때만 갱신, 공중에서는 직전 값 유지), 읽는 쪽이 역할 이름으로 구분해 읽는다.
    /// <list type="bullet">
    /// <item><see cref="InCaveSpace"/>: 관찰 — 굴 지도 만들기·단면 시작 여부.</item>
    /// <item><see cref="NeedsFullCollision"/>: 충돌 준비 — 실제 복셀 전체를 읽은 충돌 구획이 있어야 이동한다.</item>
    /// <item><see cref="SeesThrough"/>: 투시 — 셰이더 원형 비움과 반투명 띠. 단면만 있어도 켜진다. 이동 판정에는 쓰지 않는다.</item>
    /// </list>
    /// </summary>
    public sealed class CavePresence
    {
        /// <summary>발이 동굴 공간(지붕 아래 또는 구덩이 안)에 있는가.</summary>
        public bool InCaveSpace { get; private set; }

        /// <summary>굴 속 충돌(복셀 전체, 더 넓은 반경)이 필요한가. 단면 표시 여부와 무관하다.</summary>
        public bool NeedsFullCollision => InCaveSpace;

        /// <summary>굴 투시를 쓸 것인가. 동굴 안이거나 동굴 단면이 켜져 있으면 true.</summary>
        public bool SeesThrough(bool cutawayActive)
        {
            return InCaveSpace || cutawayActive;
        }

        /// <summary>
        /// 땅에 서 있을 때만 새 판정을 받는다. 점프 중에는 직전 상태를 유지한다
        /// (<c>_feet</c> 가 마지막 착지 높이라서 한 칸 높은 열을 지붕으로 오인해 굴 절개·조명이 깜박이는 것을 막는다).
        /// </summary>
        public void Refresh(bool grounded, bool inCaveSpace)
        {
            if (!grounded)
            {
                return;
            }

            InCaveSpace = inCaveSpace;
        }

        /// <summary>순간이동·진입처럼 위치가 불연속으로 바뀔 때 공중 여부와 무관하게 값을 정한다.</summary>
        public void Reset(bool inCaveSpace)
        {
            InCaveSpace = inCaveSpace;
        }
    }
}
