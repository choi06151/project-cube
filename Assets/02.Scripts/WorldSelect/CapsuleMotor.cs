using CUBE.Player;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 킨매틱 3D 캡슐 이동. 위쪽 축(<see cref="Up"/>)이 서 있는 면의 법선을 따라가므로 큐브 옆면·아랫면·둥근 모서리에서도 캡슐이 눕지 않고 선다
    /// (Unity 의 CharacterController 는 월드 +Y 고정이라 쓰지 않는다). 충돌은 상세 지면 충돌 구획(<see cref="DetailWorld.CollisionMask"/>)만 본다.
    /// 수직 계산(중력·점프·코요테·버퍼)은 엔진 무관 <see cref="AirbornePhysics"/> 가 하고, 여기서는 캡슐 스윕으로 막힘·바닥·천장을 알려 준다.
    /// <para>
    /// 비볼록 MeshCollider 는 <c>Physics.ComputePenetration</c> 을 지원하지 않아, 겹침 복구는 <c>CheckCapsule</c> + 위쪽으로 들어 올리기로 대신한다.
    /// 위치는 "발 위치"(캡슐 맨 아래 점)이며 물리 월드 좌표(정규 좌표)다.
    /// </para>
    /// </summary>
    public sealed class CapsuleMotor
    {
        // PROVISIONAL(확정 아님): 캡슐 반지름·키·여유·바닥 판정 수치는 모두 시험값이다(월드 단위, 칸 하나 = 1).
        /// <summary>캡슐 반지름.</summary>
        public const float Radius = 0.35f;

        /// <summary>캡슐 키(발 ~ 정수리). 지하 통로 높이 2.0 에 들어간다.</summary>
        public const float Height = 1.8f;

        /// <summary>표면에서 떨어져 멈추는 여유 거리.</summary>
        public const float Skin = 0.03f;

        // 바닥으로 보는 최소 법선 기울기(Up 과의 내적). 0.5 = 60도까지의 경사는 걸어서 오른다.
        private const float WalkableNormal = 0.5f;
        // 발끝이 턱 모서리에 걸친 정도(법선이 많이 누운 접촉)도 딛고 선 것으로 본다.
        private const float StandableNormal = 0.2f;
        private const int SlideIterations = 4;

        /// <summary>자동으로 오르는 턱의 최대 높이. 기본은 한 블록(<see cref="AirbornePhysics.StepUpHeight"/>)이고, 칸 계단(복셀 PoC)은 한 칸이라 키운다.</summary>
        public float StepUpHeight { get; set; } = AirbornePhysics.StepUpHeight;

        private readonly AirbornePhysics _air = new();
        private Vector3 _lastGood;

        /// <summary>발 위치(물리 월드 좌표).</summary>
        public Vector3 Position { get; private set; }

        /// <summary>서 있는 면의 바깥 단위 법선(캡슐의 위쪽).</summary>
        public Vector3 Up { get; set; } = Vector3.up;

        /// <summary>수직 계산 상태(중력·점프).</summary>
        public AirbornePhysics Air => _air;

        /// <summary>땅을 딛고 있는가.</summary>
        public bool Grounded => _air.Grounded;

        /// <summary>이번 <see cref="StepVertical"/> 에서 천장에 머리를 부딪쳤는가.</summary>
        public bool HitCeiling { get; private set; }

        /// <summary>마지막으로 읽은 발밑 면의 법선(바닥이 없으면 Up).</summary>
        public Vector3 GroundNormal { get; private set; } = Vector3.up;

        private float _stepRise;

        /// <summary>
        /// 마지막으로 꺼낸 뒤 걸어서 자동으로 오른 높이(음수 = 낮은 단차를 내려선 높이, 월드 단위)를 꺼내고 비운다.
        /// 화면 높이가 단차에서 튀지 않고 부드럽게 따라가게 하는 데 쓴다.
        /// </summary>
        public float TakeStepRise()
        {
            float rise = _stepRise;
            _stepRise = 0f;
            return rise;
        }

        /// <summary>위치와 위쪽 축을 정하고 상태를 비운다. 겹치면 위로 들어 올려 빈 자리를 찾는다.</summary>
        public void Teleport(Vector3 position, Vector3 up)
        {
            Up = up.normalized;
            Position = position;
            if (Overlaps(Position))
            {
                for (int i = 1; i <= 40; i++)
                {
                    Vector3 candidate = position + (Up * (0.1f * i));
                    if (!Overlaps(candidate))
                    {
                        Position = candidate;
                        break;
                    }
                }
            }

            _lastGood = Position;
            _air.Reset(Vector3.Dot(Position, Up));
            _stepRise = 0f;
        }

        /// <summary>
        /// 면과 나란한 이동량만큼 옮긴다. 벽에는 미끄러지고(대각선 비비기), 낮은 단차는 자동으로 오른다. 반환값은 실제로 움직인 벡터.
        /// 공중에서도 쓴다(단차 오르기는 땅에 있을 때만).
        /// </summary>
        public Vector3 MoveHorizontal(Vector3 delta)
        {
            Vector3 start = Position;
            Vector3 remaining = Vector3.ProjectOnPlane(delta, Up);
            Vector3 wanted = remaining;
            for (int i = 0; i < SlideIterations; i++)
            {
                float distance = remaining.magnitude;
                if (distance < 0.00001f)
                {
                    break;
                }

                Vector3 direction = remaining / distance;
                if (!Cast(Position, direction, distance + Skin, out RaycastHit hit))
                {
                    Position += remaining;
                    break;
                }

                float travel = Mathf.Max(0f, hit.distance - Skin);
                Position += direction * travel;
                float left = distance - travel;
                float upDot = Vector3.Dot(hit.normal, Up);
                if (upDot >= WalkableNormal)
                {
                    // 완만한 경사는 비탈을 따라 오른다.
                    remaining = Vector3.ProjectOnPlane(direction * left, hit.normal);
                }
                else
                {
                    if (_air.Grounded && TryStepUp(direction, left))
                    {
                        break;
                    }

                    // 벽: 면 방향 법선만 남겨 위로 타고 오르지 않게 미끄러진다.
                    Vector3 wall = Vector3.ProjectOnPlane(hit.normal, Up);
                    if (wall.sqrMagnitude < 0.0001f)
                    {
                        break;
                    }

                    wall.Normalize();
                    float into = Vector3.Dot(direction * left, wall);
                    remaining = (direction * left) - (wall * Mathf.Min(0f, into));
                    remaining = Vector3.ProjectOnPlane(remaining, Up);
                }

                if (Vector3.Dot(remaining, wanted) <= 0f)
                {
                    break;
                }
            }

            Recover();
            return Position - start;
        }

        /// <summary>
        /// 중력·점프를 한 프레임 진행한다: 바닥 판정 → <see cref="AirbornePhysics"/> → 위·아래 스윕. 땅에서는 낮은 내리막에 붙어 간다.
        /// </summary>
        /// <returns>이번 프레임에 착지했다면 true(낙하 높이는 <see cref="AirbornePhysics.LastLandingDrop"/>).</returns>
        public bool StepVertical(float deltaTime, bool jumpPressed)
        {
            HitCeiling = false;
            float heightBefore = Vector3.Dot(Position, Up);
            bool rising = _air.VerticalSpeed > 0.0001f;
            RaycastHit ground = default;
            bool onGround = !rising && ProbeGround(StepUpHeight, out ground);

            float displacement = _air.Tick(deltaTime, onGround, jumpPressed, false, heightBefore);
            if (_air.Grounded)
            {
                if (onGround && ground.distance > Skin * 1.5f)
                {
                    // 낮은 단차·내리막: 바닥에 붙여 내려선다.
                    Position -= Up * (ground.distance - Skin);
                    _stepRise -= ground.distance - Skin;
                }

                GroundNormal = ground.collider != null ? ground.normal : Up;
                Recover();
                return _air.JustLanded;
            }

            if (displacement > 0f)
            {
                if (Cast(Position, Up, displacement + Skin, out RaycastHit ceiling))
                {
                    Position += Up * Mathf.Max(0f, ceiling.distance - Skin);
                    HitCeiling = true;
                    _air.Tick(0f, false, false, true, Vector3.Dot(Position, Up));
                }
                else
                {
                    Position += Up * displacement;
                }
            }
            else if (displacement < 0f)
            {
                float fall = -displacement;
                if (Cast(Position, -Up, fall + Skin, out RaycastHit floor))
                {
                    Position -= Up * Mathf.Max(0f, floor.distance - Skin);
                }
                else
                {
                    Position -= Up * fall;
                }
            }

            Recover();
            return false;
        }

        /// <summary>발 아래로 쏜 첫 바닥까지의 거리와 점. 없으면 false.</summary>
        public bool TryGroundBelow(float maxDistance, out float distance, out Vector3 point)
        {
            Vector3 origin = Position + (Up * (Radius + 0.2f));
            if (Physics.Raycast(origin, -Up, out RaycastHit hit, maxDistance + Radius + 0.2f, DetailWorld.CollisionMask, QueryTriggerInteraction.Ignore))
            {
                distance = Mathf.Max(0f, hit.distance - (Radius + 0.2f));
                point = hit.point;
                return true;
            }

            distance = 0f;
            point = Position;
            return false;
        }

        private bool ProbeGround(float snapDistance, out RaycastHit hit)
        {
            if (Cast(Position, -Up, snapDistance + (Skin * 2f), out hit)
                && Vector3.Dot(hit.normal, Up) >= StandableNormal)
            {
                return true;
            }

            return false;
        }

        // 턱 오르기: 위로 단차 높이만큼 들어 올리고 → 앞으로 나아가 → 아래로 내려 딛는다. 어느 단계든 막히거나 딛을 곳이 없으면 취소한다.
        private bool TryStepUp(Vector3 direction, float distance)
        {
            float step = StepUpHeight;
            Vector3 origin = Position;
            if (Cast(origin, Up, step + Skin, out RaycastHit above))
            {
                step = Mathf.Max(0f, above.distance - Skin);
            }

            if (step < 0.05f)
            {
                return false;
            }

            Vector3 raised = origin + (Up * step);
            // 이번 프레임에 가려던 거리만큼만 나아간다. 반지름만큼 더 보내면 단차가 이어지는 언덕·계단에서 오를 때마다 순간이동해 속도가 붙는다.
            // 둥근 발바닥이 턱 모서리에 걸친 채 내려앉아도 되도록 아래 바닥 판정은 StandableNormal 로 완화한다.
            float forward = distance;
            if (Cast(raised, direction, forward + Skin, out RaycastHit ahead))
            {
                forward = Mathf.Max(0f, ahead.distance - Skin);
            }

            if (forward < Mathf.Min(distance, 0.02f))
            {
                return false;
            }

            Vector3 over = raised + (direction * forward);
            if (!Cast(over, -Up, step + (Skin * 2f), out RaycastHit below)
                || Vector3.Dot(below.normal, Up) < StandableNormal)
            {
                return false;
            }

            Vector3 landed = over - (Up * Mathf.Max(0f, below.distance - Skin));
            float rise = Vector3.Dot(landed - origin, Up);
            if (rise > StepUpHeight + 0.01f || Overlaps(landed))
            {
                return false;
            }

            Position = landed;
            _stepRise += rise;
            return true;
        }

        // 위쪽 축 기준 캡슐: 발 위치 위로 반지름만큼 올린 아랫구슬 ~ 키에서 반지름 뺀 윗구슬.
        private bool Cast(Vector3 origin, Vector3 direction, float distance, out RaycastHit hit)
        {
            Vector3 bottom = origin + (Up * Radius);
            Vector3 top = origin + (Up * (Height - Radius));
            return Physics.CapsuleCast(bottom, top, Radius - 0.01f, direction, out hit, distance, DetailWorld.CollisionMask, QueryTriggerInteraction.Ignore);
        }

        private bool Overlaps(Vector3 origin)
        {
            Vector3 bottom = origin + (Up * Radius);
            Vector3 top = origin + (Up * (Height - Radius));
            return Physics.CheckCapsule(bottom, top, Radius - 0.02f, DetailWorld.CollisionMask, QueryTriggerInteraction.Ignore);
        }

        // 위쪽 축이 바뀌며 캡슐이 기울어 지형에 박힌 경우: 위로 조금씩 들어 올려 빠져나온다. 못 빠져나오면 직전의 안전한 자리로 돌아간다.
        private void Recover()
        {
            if (!Overlaps(Position))
            {
                _lastGood = Position;
                return;
            }

            for (int i = 1; i <= 10; i++)
            {
                Vector3 candidate = Position + (Up * (0.05f * i));
                if (!Overlaps(candidate))
                {
                    Position = candidate;
                    _lastGood = Position;
                    return;
                }
            }

            Position = _lastGood;
        }
    }
}
