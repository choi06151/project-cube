using CUBE.Combat;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 부유 검이 구운 자리에서 얼마나 벗어나 그려질지 정한다: 대기 때 뒤따라오며 떠다니기,
    /// 휘두른 뒤 흘러 돌아오기, 장착할 때 날아오기. 그리기는 <see cref="FloatingWeaponView"/> 가 한다.
    /// </summary>
    internal sealed class WeaponFloat
    {
        // PROVISIONAL(확정 아님): 대기 검의 부유. 삼면 코어(PlayerCoreView)와 같은 빠르기·지연을 쓰고 위상만 어긋나게 한다.
        private const float BobPixels = 2.2f;
        private const float BobSpeed = 2.2f;
        private const float DriftPixels = 1.4f;
        private const float DriftSpeed = 1.3f;
        private const float FloatPhase = 2f;
        // 따라오는 스프링: 감쇠비가 1보다 작아 멈추거나 돌아올 때 살짝 지나쳤다가 붙는다.
        // 걸을 때 뒤처지는 시간(2·감쇠비/각속도 ≈ 0.12초)은 삼면 코어와 비슷하게 둔다.
        private const float SpringSpeed = 9f;
        private const float SpringDamping = 0.55f;
        // 휘두른 뒤에는 검이 있던 자리에서 흘러 돌아온다. 처음에는 느슨하고 출렁임 없이, 이 시간에 걸쳐 평소 스프링이 된다.
        private const float GlideSeconds = 0.55f;
        private const float GlideSpeed = 6f;
        private const float GlideDamping = 0.95f;
        // 장착할 때 날아와 자리 잡는 시간과 출발 자리(바깥쪽·위, 도트), 지나치는 정도.
        private const float ArriveSeconds = 0.3f;
        private const float ArriveSidePixels = 28f;
        private const float ArriveUpPixels = 40f;
        private const float ArriveOvershoot = 1.7f;
        // 공격을 시작할 때 뒤처진 만큼을 당겨 오는 시간.
        private const float SettleSeconds = 0.08f;
        private const float SnapDistance = 6f;

        private Vector3 _position;
        private Vector3 _velocity;
        private Vector3 _lastBody;
        private Vector3 _drift;
        private bool _floating;
        private bool _swung;
        private float _glideTime = GlideSeconds;
        private float _arriveTime = ArriveSeconds;
        // 마지막으로 그린 검 가운데(몸 발밑에서의 월드 거리)와 각도.
        private Vector3 _shownCentre;
        private float _shownAngle;
        // 대기로 돌아올 때 남아 있던 각도. 흘러 돌아오는 동안 풀린다.
        private float _turnLeft;

        /// <summary>장착 중 떠 있는 높이(월드). 그림자는 바닥에 남긴다.</summary>
        public Vector3 Lift { get; private set; }

        /// <summary>대기 그림에 더 돌려 줄 각도(도).</summary>
        public float IdleTurn => _turnLeft * WeaponFollowMath.TurnLeft(_glideTime / GlideSeconds);

        /// <summary>다음 대기 프레임부터 날아와 자리를 잡는다.</summary>
        public void Arrive() => _arriveTime = 0f;

        /// <summary>검을 감췄다. 다음에는 구운 자리에서 새로 시작한다.</summary>
        public void Reset()
        {
            _floating = false;
            _swung = false;
            _drift = Vector3.zero;
            Lift = Vector3.zero;
        }

        /// <summary>이번에 그린 검의 자리와 각도. 휘두른 뒤 여기서 흘러 돌아온다.</summary>
        public void Shown(Vector3 centre, float angle)
        {
            _shownCentre = centre;
            _shownAngle = angle;
        }

        /// <summary>구운 자리에서 벗어나 그릴 거리(월드).</summary>
        /// <param name="idleIndex">대기 클립의 프레임 번호. 동작 중이거나 검이 없으면 -1.</param>
        /// <param name="centre">구운 검 가운데(발밑 기준 도트).</param>
        /// <param name="rest">대기 때 몸 가운데에서의 좌우 거리(도트). 어느 쪽인지는 구운 자리를 따른다.</param>
        /// <param name="angle">지금 그림의 검 각도.</param>
        /// <param name="unit">도트 하나의 월드 길이.</param>
        public Vector3 Drift(int idleIndex, Vector2 centre, float rest, float angle, SpriteRenderer body, Camera camera, float unit)
        {
            if (idleIndex < 0)
            {
                _floating = false;
                _swung = true;
                Lift = Vector3.zero;
                _drift *= Mathf.Exp(-Time.deltaTime / SettleSeconds);
                return _drift;
            }

            Quaternion view = camera.transform.rotation;
            Vector3 feet = body.transform.position;
            Vector3 origin = feet + (view * ((Vector3)centre * unit));
            var side = new Vector2(Mathf.Sign(centre.x) * rest, centre.y);
            Vector3 target = feet + (view * ((Vector3)side * unit));
            if (!_floating || (target - _position).sqrMagnitude > SnapDistance * SnapDistance)
            {
                // 휘두른 뒤라면 구운 대기 자리가 아니라 방금 검이 있던 자리에서 출발한다.
                _position = _swung ? feet + _shownCentre : origin + _drift;
                _velocity = Vector3.zero;
                _glideTime = _swung ? 0f : GlideSeconds;
                _turnLeft = _swung ? Mathf.DeltaAngle(angle, _shownAngle) : 0f;
                _swung = false;
                _floating = true;
                _lastBody = feet;
            }

            if (Time.deltaTime > 0f)
            {
                _position += (feet - _lastBody) * PlayerCoreView.CarryRatio;
                _lastBody = feet;
                Follow(target, Mathf.Min(Time.deltaTime, 0.1f));
            }

            // 구운 그림에 든 계단식 오르내림(내보내기 스크립트의 I())을 지우고 코어처럼 연속으로 흔든다.
            int baked = idleIndex % 8 is 2 or 6 ? 1 : idleIndex % 8 is 3 or 4 or 5 ? 2 : 0;
            float time = Time.time + FloatPhase;
            var sway = new Vector3(Mathf.Sin(time * DriftSpeed) * DriftPixels, (Mathf.Sin(time * BobSpeed) * BobPixels) - (baked * 2), 0f);
            _drift = (_position - origin) + (view * (sway * unit));
            Lift = Vector3.zero;
            if (_arriveTime < ArriveSeconds)
            {
                _arriveTime += Time.deltaTime;
                float left = WeaponFollowMath.ArriveLeft(_arriveTime / ArriveSeconds, ArriveOvershoot);
                Lift = view * (Vector3.up * (ArriveUpPixels * unit * left));
                _drift += Lift + (view * (Vector3.right * (Mathf.Sign(side.x) * ArriveSidePixels * unit * left)));
            }

            return _drift;
        }

        private void Follow(Vector3 target, float deltaTime)
        {
            _glideTime = Mathf.Min(GlideSeconds, _glideTime + deltaTime);
            float blend = _glideTime / GlideSeconds;
            float speed = Mathf.Lerp(GlideSpeed, SpringSpeed, blend);
            float damping = Mathf.Lerp(GlideDamping, SpringDamping, blend);
            WeaponFollowMath.Spring(ref _position.x, ref _velocity.x, target.x, speed, damping, deltaTime);
            WeaponFollowMath.Spring(ref _position.y, ref _velocity.y, target.y, speed, damping, deltaTime);
            WeaponFollowMath.Spring(ref _position.z, ref _velocity.z, target.z, speed, damping, deltaTime);
        }
    }
}
