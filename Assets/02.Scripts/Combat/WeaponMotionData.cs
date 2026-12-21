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
        /// <summary>효과음을 트는 빠르기. 낮을수록 묵직하다. 0이면 1.</summary>
        public float pitch;
        /// <summary>맞은 적이 찌그러지고 뜨는 세기. 0이면 1.</summary>
        public float heft;
        /// <summary>벤 적 자리에 타격 효과(<see cref="SheetFxView"/>)를 낸다.</summary>
        public bool hitSpark;
        public int chargeFrames;
        /// <summary>특수기가 나가기까지 누르는 시간(초). 0이면 방식의 기본값.</summary>
        public float holdSeconds;
        public int returnFrames;
        public float dashPixels;
        /// <summary>대기 때 몸 가운데에서 무기까지의 좌우 거리. 0이면 삼면 코어와 같게 둔다.</summary>
        public float restPixels;
        /// <summary>무기 그림에 테두리 빛이 이미 구워져 있어 코어 색 테두리를 덧씌우지 않는다.</summary>
        public bool ownGlow;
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
