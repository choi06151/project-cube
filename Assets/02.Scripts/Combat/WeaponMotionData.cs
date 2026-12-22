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
        /// <summary>무기 그림이 군계 색과 입체 조명을 받는다.</summary>
        public bool lit;
        /// <summary>공격하면서 이 배율로 걷는다(원거리). 0이면 근접 콤보처럼 천천히 미끄러진다.</summary>
        public float walkScale;
        /// <summary>특수기를 쓰면서 이 배율로 걷는다. 0이면 선다.</summary>
        public float specialWalkScale;
        /// <summary>번진 전류의 그림 번호에 1을 더한 값(<see cref="Hit.chain"/>).</summary>
        public int chainArt;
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
            public Shot[] shots;
            /// <summary>마지막 판정에서 깔아 둔 것(<see cref="Shot.mine"/>)을 모두 터뜨린다.</summary>
            public bool detonate;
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
            /// <summary>맞은 적을 몸 앞으로 끌어오는 최대 거리. 0이면 밀어낸다.</summary>
            public float pull;
            /// <summary>맞은 적에게서 이 거리 안의 다른 적 하나로 번지는 전류.</summary>
            public float chain;
            public string status;
            public float statusSeconds;
        }

        /// <summary>쏘거나 깔아 두는 것 하나. 거리는 도트, 각도는 겨눈 쪽 기준(양수는 화면 반시계).</summary>
        [Serializable]
        public struct Shot
        {
            public int frame;
            /// <summary>그림(<c>shotArts</c>) 번호.</summary>
            public int art;
            public float angle;
            public float forward;
            public float side;
            public float height;
            public float speed;
            public float range;
            public float life;
            public float radius;
            public float damage;
            public int pierce;
            public int bounces;
            public float curve;
            public float homing;
            public bool returns;
            /// <summary>이 시간 뒤부터 맞힌다.</summary>
            public float delay;
            /// <summary>이 간격마다 다시 맞힌다. 0이면 한 번만.</summary>
            public float pulse;
            /// <summary>적을 가운데로 끌어당기는 빠르기(도트/초).</summary>
            public float pull;
            /// <summary>끝날 때 터지는 반지름. 0이면 터지지 않는다.</summary>
            public float burst;
            public float burstDamage;
            /// <summary>터진 자리 그림 번호에 1을 더한 값. 0이면 없다.</summary>
            public int burstArt;
            /// <summary>이 거리 안 적의 발밑에 놓는다(가까운 순서로 <see cref="seekIndex"/> 번째). 없으면 앞에 놓는다.</summary>
            public float seek;
            public int seekIndex;
            /// <summary>특수기가 터뜨릴 때까지 기다린다.</summary>
            public bool mine;
            /// <summary><see cref="pulse"/> 마다 유도탄을 하나 쏜다: 그림 번호에 1을 더한 값.</summary>
            public int emit;
            public string status;
            public float statusSeconds;
        }
    }
}
