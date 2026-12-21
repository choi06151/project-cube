namespace CUBE.Combat
{
    /// <summary>
    /// 콤보 한 타를 어디서부터 무엇으로 끊을 수 있는가. 프레임 번호만 받는 계산이다.
    /// 다음 타·특수기와 걷기는 복귀 프레임부터, 그 앞에서도 타격이 끝나면 점프(바로)와 걷기(한 프레임 뒤)로 끊는다.
    /// </summary>
    public static class SwingRules
    {
        /// <summary>아직 휘두르는 중인가. 끝의 <paramref name="returnFrames"/> 장은 검이 돌아오는 구간이다.</summary>
        public static bool IsSwinging(int frame, int frameCount, int returnFrames) => frame < frameCount - returnFrames;

        /// <summary>마지막 타격 다음 프레임부터 점프로 끊을 수 있다.</summary>
        public static bool CanJumpCut(int frame, int lastHitFrame) => frame > lastHitFrame;

        /// <summary>걷기는 타격이 한 프레임 더 보인 뒤에 끊는다.</summary>
        public static bool CanWalkCut(int frame, int lastHitFrame) => frame > lastHitFrame + 1;
    }
}
