using System;

namespace CUBE.CombatView
{
    /// <summary>
    /// 무기 하나의 동작 값. 생성기(<c>weapon.py</c>)가 motion.json 의 'motion' 으로 내보낸다.
    /// JsonUtility 가 필드 이름을 그대로 읽으므로 생성기의 키와 같게 둔다. 거리는 모두 아트 도트 단위다.
    /// </summary>
    [Serializable]
    public sealed class WeaponMotionData
    {
        public string name;
        public string summary;
        public string help;
        /// <summary>효과음 클립 앞이름.</summary>
        public string sound;
        public int chargeFrames;
        public int returnFrames;
        public float dashPixels;
        /// <summary>대기 몸의 손 자리(EightWay 순서).</summary>
        public Point[] restHands;
        public Step[] combo;
        public Step special;

        /// <summary>발밑 기준 도트 좌표(위가 +).</summary>
        [Serializable]
        public struct Point
        {
            public int x;
            public int y;
        }

        /// <summary>한 동작의 판정 목록.</summary>
        [Serializable]
        public sealed class Step
        {
            public Hit[] hits;
        }

        /// <summary>한 번의 판정: 프레임, 시작 자리에서 바라보는 쪽으로 잰 구간·반폭, 피해 배율.</summary>
        [Serializable]
        public struct Hit
        {
            public int frame;
            public float start;
            public float end;
            public float half;
            public float damage;
        }
    }
}
