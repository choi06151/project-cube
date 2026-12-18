using CUBE.World;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 3차원 복셀 지형 PoC 의 켜짐 상태와 시험 영역(큐브 칸 직육면체). 시험용이라 정적 한 곳에 둔다.
    /// 끄면(<see cref="Enabled"/> = false) 각 <see cref="DetailWorld"/> 가 기존 열 단위 지형을 그대로 다시 보인다.
    /// 값을 바꾸면 <see cref="Version"/> 이 올라가 월드가 스스로 다시 만든다. 게임 규칙·충돌에는 영향이 없다(화면 전용).
    /// </summary>
    public static class VoxelPocSettings
    {
        /// <summary>PoC 를 쓰는가.</summary>
        public static bool Enabled { get; private set; }

        /// <summary>새 방식으로 그리는 영역. <see cref="Enabled"/> 일 때만 의미가 있다.</summary>
        public static VoxelRegion Region { get; private set; }

        /// <summary>굴 안에서 머리 위를 실제 면으로 잘라 단면(Cut Cap)을 만드는가.</summary>
        public static bool CutEnabled { get; private set; } = true;

        /// <summary>true 면 영역 전체를 한 번에 만들지 않고 <see cref="Focus"/> 둘레 <see cref="RadiusCells"/> 안의 구획만 만들고 유지한다(전체 월드 적용).</summary>
        public static bool Streaming { get; private set; }

        /// <summary>스트리밍 초점(플레이어, 큐브 칸 좌표). 값이 바뀌어도 <see cref="Version"/> 은 오르지 않는다.</summary>
        public static UnityEngine.Vector3 Focus { get; private set; }

        /// <summary>초점이 한 번이라도 정해졌는가.</summary>
        public static bool HasFocus { get; private set; }

        /// <summary>스트리밍 반경(칸). PROVISIONAL(확정 아님): 기존 구획 스트림 반경에서 환산한 값.</summary>
        public static float RadiusCells { get; private set; } = 48f;

        /// <summary>스트리밍 초점과 반경을 갱신한다.</summary>
        public static void SetFocus(UnityEngine.Vector3 cell, float radiusCells)
        {
            Focus = cell;
            RadiusCells = radiusCells;
            HasFocus = true;
        }

        /// <summary>표면 세분화(지표층 2x2x2 하위칸)를 쓰는가. 끄면 큰 칸 계단(전후 비교용). 기본 true.</summary>
        public static bool SkinEnabled { get; private set; } = true;

        /// <summary>표면 세분화를 켜거나 끈다. 구획이 다시 만들어진다.</summary>
        public static void SetSkin(bool enabled)
        {
            if (SkinEnabled != enabled)
            {
                SkinEnabled = enabled;
                Version++;
            }
        }

        /// <summary>설정이 바뀔 때마다 오르는 번호.</summary>
        public static int Version { get; private set; }

        /// <summary>
        /// 새 메시를 기존 화면 좌표(걷는 면의 배치)에 맞추는 이동량(면 루트 로컬). 기존 열 배치는 면 평면이 실제 고체 반지름보다
        /// 약 25칸 안쪽이라(2026-12-18 측정), 걸어 다니는 시험(굴)에서는 서 있는 열에서 맞춰 둔다. 모서리 시험은 0(실제 위치)이다.
        /// PROVISIONAL(확정 아님): 시험용 발판이며 전체 적용 때는 충돌·플레이어도 칸 좌표로 옮겨야 한다.
        /// </summary>
        public static UnityEngine.Vector3 Align { get; private set; }

        /// <summary>PoC 를 켜고 영역을 정한다.</summary>
        public static void Enable(VoxelRegion region, bool cutEnabled = true, UnityEngine.Vector3 align = default, bool streaming = false)
        {
            Enabled = true;
            Streaming = streaming;
            HasFocus = false;
            Region = region;
            CutEnabled = cutEnabled;
            Align = align;
            Version++;
        }

        /// <summary>PoC 를 끈다(기존 방식으로 복귀).</summary>
        public static void Disable()
        {
            Enabled = false;
            Streaming = false;
            HasFocus = false;
            Version++;
        }
    }
}
