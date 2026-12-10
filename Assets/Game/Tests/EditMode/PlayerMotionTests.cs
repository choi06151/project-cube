using CUBE.Player;
using NUnit.Framework;

namespace CUBE.Tests
{
    public class PlayerMotionTests
    {
        private const float Step = 0.01f;

        private static PlayerInput Move(float x, float y) => new() { MoveX = x, MoveY = y };

        private static (float x, float y) Run(PlayerMotion motion, PlayerInput input, float seconds)
        {
            float x = 0f;
            float y = 0f;
            int steps = (int)(seconds / Step + 0.5f);
            for (int i = 0; i < steps; i++)
            {
                motion.Tick(input, Step);
                x += motion.DeltaX;
                y += motion.DeltaY;
                input.Attack = false;
                input.Dash = false;
            }

            return (x, y);
        }

        [Test]
        public void Starts_idle_facing_south()
        {
            var motion = new PlayerMotion();
            Assert.AreEqual(PlayerAction.Idle, motion.Action);
            Assert.AreEqual(PlayerFacing.South, motion.Facing);
        }

        [TestCase(0f, 1f, PlayerFacing.North)]
        [TestCase(0f, -1f, PlayerFacing.South)]
        [TestCase(1f, 0f, PlayerFacing.East)]
        [TestCase(-1f, 0f, PlayerFacing.West)]
        public void Movement_walks_and_faces_input(float x, float y, PlayerFacing facing)
        {
            var motion = new PlayerMotion();
            Run(motion, Move(x, y), 0.1f);
            Assert.AreEqual(PlayerAction.Walk, motion.Action);
            Assert.AreEqual(facing, motion.Facing);
        }

        [Test]
        public void Diagonal_walk_is_not_faster_than_straight()
        {
            var motion = new PlayerMotion();
            (float x, float y) = Run(motion, Move(1f, 1f), 1f);
            Assert.AreEqual(PlayerMotion.WalkSpeed, (float)System.Math.Sqrt(x * x + y * y), 0.01f);
        }

        [Test]
        public void Diagonal_keeps_the_facing_that_is_part_of_it()
        {
            var motion = new PlayerMotion();
            Run(motion, Move(0f, 1f), 0.05f);
            Run(motion, Move(1f, 1f), 0.05f);
            Assert.AreEqual(PlayerFacing.North, motion.Facing);
        }

        [Test]
        public void Walk_frames_loop()
        {
            var motion = new PlayerMotion();
            Run(motion, Move(1f, 0f), 0.76f);
            Assert.AreEqual(0, motion.Frame);
        }

        [Test]
        public void Attack_locks_movement_then_returns_to_idle()
        {
            var motion = new PlayerMotion();
            var input = Move(1f, 0f);
            input.Attack = true;
            (float x, _) = Run(motion, input, 0.4f);
            Assert.AreEqual(PlayerAction.Attack, motion.Action);
            Assert.AreEqual(0f, x, 0.0001f);
            Run(motion, default, 0.1f);
            Assert.AreEqual(PlayerAction.Idle, motion.Action);
        }

        [Test]
        public void Attack_faces_the_aim_direction()
        {
            var motion = new PlayerMotion();
            motion.Tick(new PlayerInput { Attack = true, AimX = -1f, AimY = 0.2f }, Step);
            Assert.AreEqual(PlayerFacing.West, motion.Facing);
        }

        [Test]
        public void Dash_goes_through_all_phases_in_order()
        {
            var motion = new PlayerMotion();
            motion.Tick(new PlayerInput { Dash = true }, Step);
            Assert.AreEqual(PlayerAction.DashStart, motion.Action);
            Run(motion, default, 0.12f);
            Assert.AreEqual(PlayerAction.Cloud, motion.Action);
            Run(motion, default, 0.2f);
            Assert.AreEqual(PlayerAction.DashEnd, motion.Action);
            Run(motion, default, 0.2f);
            Assert.AreEqual(PlayerAction.Idle, motion.Action);
        }

        [Test]
        public void Walk_is_about_twice_the_old_speed_and_run_is_faster_still()
        {
            Assert.GreaterOrEqual(PlayerMotion.WalkSpeed, 9f);
            Assert.Greater(PlayerMotion.RunSpeed, PlayerMotion.WalkSpeed * 1.3f);
            var motion = new PlayerMotion();
            var input = Move(1f, 0f);
            input.Run = true;
            (float x, _) = Run(motion, input, 1f);
            Assert.AreEqual(PlayerMotion.RunSpeed, x, 0.01f);
        }

        [Test]
        public void Run_without_movement_does_not_move()
        {
            var motion = new PlayerMotion();
            (float x, float y) = Run(motion, new PlayerInput { Run = true }, 0.5f);
            Assert.AreEqual(0f, x, 0.0001f);
            Assert.AreEqual(0f, y, 0.0001f);
            Assert.AreEqual(PlayerAction.Idle, motion.Action);
        }

        [Test]
        public void Dash_front_loads_its_distance()
        {
            var motion = new PlayerMotion();
            motion.Tick(new PlayerInput { Dash = true, MoveX = 1f }, Step);
            Run(motion, new PlayerInput { MoveX = 0f }, 0.1f);
            Assert.AreEqual(PlayerAction.Cloud, motion.Action);
            float x = 0f;
            for (int i = 0; i < 10; i++)
            {
                motion.Tick(default, Step);
                x += motion.DeltaX;
            }

            Assert.Greater(x, PlayerMotion.DashDistance * 0.6f);
        }

        // 카메라가 시계 방향으로 돌면(위에서 볼 때) 월드에 고정된 몸 방향은 화면에서 반시계로 돈다: 동쪽 → 북쪽.
        [TestCase(90f, PlayerFacing.North)]
        [TestCase(-90f, PlayerFacing.South)]
        [TestCase(180f, PlayerFacing.West)]
        [TestCase(20f, PlayerFacing.East)]
        public void Camera_rotation_turns_the_body_so_it_still_faces_the_same_world_direction(float degrees, PlayerFacing expected)
        {
            var motion = new PlayerMotion();
            Run(motion, Move(1f, 0f), 0.05f);
            Run(motion, default, 0.05f);
            motion.RotateView(degrees);
            Assert.AreEqual(expected, motion.Facing);
        }

        [Test]
        public void Small_camera_steps_add_up_instead_of_being_lost()
        {
            var motion = new PlayerMotion();
            Run(motion, Move(1f, 0f), 0.05f);
            for (int i = 0; i < 10; i++)
            {
                motion.RotateView(9f);
            }

            Assert.AreEqual(PlayerFacing.North, motion.Facing);
            for (int i = 0; i < 10; i++)
            {
                motion.RotateView(-9f);
            }

            Assert.AreEqual(PlayerFacing.East, motion.Facing);
        }

        [Test]
        public void Dash_goes_farther_and_jump_is_bolder_than_the_first_version()
        {
            Assert.GreaterOrEqual(PlayerMotion.DashDistance, 12f);
            Assert.GreaterOrEqual(PlayerMotion.JumpHeight, 2f);
        }

        [Test]
        public void Dash_recovery_can_be_cancelled_by_movement_or_attack()
        {
            var moving = new PlayerMotion();
            moving.Tick(new PlayerInput { Dash = true, MoveX = 1f }, Step);
            Run(moving, default, 0.36f);
            Assert.AreEqual(PlayerAction.DashEnd, moving.Action);
            moving.Tick(Move(0f, 1f), Step);
            Assert.AreEqual(PlayerAction.Walk, moving.Action);

            var attacking = new PlayerMotion();
            attacking.Tick(new PlayerInput { Dash = true, MoveX = 1f }, Step);
            Run(attacking, default, 0.36f);
            Assert.AreEqual(PlayerAction.DashEnd, attacking.Action);
            attacking.Tick(new PlayerInput { Attack = true }, Step);
            Assert.AreEqual(PlayerAction.Attack, attacking.Action);
        }

        [TestCase(0.01f)]
        [TestCase(0.037f)]
        [TestCase(1f)]
        public void Dash_travels_exactly_its_distance_at_any_frame_rate(float dt)
        {
            var motion = new PlayerMotion();
            var input = new PlayerInput { Dash = true, MoveX = 1f };
            float x = 0f;
            for (float t = 0f; t < 2f; t += dt)
            {
                motion.Tick(input, dt);
                x += motion.DeltaX;
                input.Dash = false;
                input.MoveX = 0f;
            }

            Assert.AreEqual(PlayerMotion.DashDistance, x, 0.001f);
        }

        [Test]
        public void Dash_follows_the_movement_keys_not_the_aim()
        {
            var motion = new PlayerMotion();
            var input = Move(0f, 1f);
            input.Dash = true;
            input.AimX = 1f;
            // 대시 진행 중(0.25초, Cloud 구간)에는 조준(AimX)이 아닌 이동 키 방향(North)으로 이동·바라본다.
            // 대시 종료 후 걷기로 전환되면 2026-12-10 규칙에 따라 마우스 조준(AimX) 방향을 바라본다.
            (float x, float y) = Run(motion, input, 0.25f);
            Assert.AreEqual(PlayerFacing.North, motion.Facing);
            Assert.AreEqual(0f, x, 0.0001f);
            Assert.Greater(y, 1f);
        }

        [Test]
        public void Dash_without_movement_keys_goes_where_the_player_faces_not_the_aim()
        {
            var motion = new PlayerMotion();
            Run(motion, Move(-1f, 0f), 0.05f);
            (float x, float y) = Run(motion, new PlayerInput { Dash = true, AimX = 1f }, 1f);
            Assert.AreEqual(-PlayerMotion.DashDistance, x, 0.001f);
            Assert.AreEqual(0f, y, 0.0001f);
        }

        [Test]
        public void Dash_cancels_attack_but_attack_cannot_cancel_dash()
        {
            var motion = new PlayerMotion();
            motion.Tick(new PlayerInput { Attack = true }, Step);
            motion.Tick(new PlayerInput { Dash = true }, Step);
            Assert.AreEqual(PlayerAction.DashStart, motion.Action);
            motion.Tick(new PlayerInput { Attack = true }, Step);
            Assert.AreEqual(PlayerAction.DashStart, motion.Action);
        }

        [Test]
        public void Dash_has_a_cooldown()
        {
            var motion = new PlayerMotion();
            motion.Tick(new PlayerInput { Dash = true }, Step);
            Run(motion, default, 0.5f);
            motion.Tick(new PlayerInput { Dash = true }, Step);
            Assert.AreEqual(PlayerAction.Idle, motion.Action);
            Run(motion, default, PlayerMotion.DashCooldown);
            motion.Tick(new PlayerInput { Dash = true }, Step);
            Assert.AreEqual(PlayerAction.DashStart, motion.Action);
        }

        [TestCase(PlayerAction.Idle, 0, 0)]
        [TestCase(PlayerAction.Walk, 0, 4)]
        [TestCase(PlayerAction.Attack, 0, 12)]
        [TestCase(PlayerAction.DashStart, 0, 18)]
        [TestCase(PlayerAction.Cloud, 0, 23)]
        [TestCase(PlayerAction.DashEnd, 5, 34)]
        public void Sheet_column_matches_the_exported_sheet(PlayerAction action, int frame, int column)
        {
            Assert.AreEqual(column, PlayerSheet.Column(action, frame));
        }
    }
}
