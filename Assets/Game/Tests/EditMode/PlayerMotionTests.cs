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
            Run(motion, Move(1f, 1f), 0.5f);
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
        public void Running_is_reported_only_while_moving_with_run_held()
        {
            var motion = new PlayerMotion();
            PlayerInput running = Move(1f, 0f);
            running.Run = true;
            Run(motion, running, 0.1f);
            Assert.IsTrue(motion.IsRunning);

            Run(motion, Move(1f, 0f), 0.1f);
            Assert.IsFalse(motion.IsRunning, "걷기");

            Run(motion, new PlayerInput { Run = true }, 0.1f);
            Assert.IsFalse(motion.IsRunning, "멈춤");
        }

        [Test]
        public void Diagonal_movement_is_kept_for_the_body_picture_until_another_action()
        {
            var motion = new PlayerMotion();
            Run(motion, Move(1f, 1f), 0.1f);
            Assert.AreEqual(1, motion.DiagonalOctant, "오른쪽 위");
            Run(motion, default, 0.1f);
            Assert.AreEqual(1, motion.DiagonalOctant, "멈춰도 유지");
            Run(motion, Move(1f, 0f), 0.1f);
            Assert.AreEqual(-1, motion.DiagonalOctant, "정방향");
            Run(motion, Move(-1f, -1f), 0.1f);
            Assert.AreEqual(5, motion.DiagonalOctant, "왼쪽 아래");
            Run(motion, new PlayerInput { Attack = true, AttackHeld = true }, 0.02f);
            Assert.AreEqual(-1, motion.DiagonalOctant, "공격은 4방향 그림");
        }

        [Test]
        public void Diagonal_dash_keeps_the_diagonal_body_picture()
        {
            var motion = new PlayerMotion();
            PlayerInput input = Move(1f, 1f);
            input.Dash = true;
            Run(motion, input, 0.02f);
            Assert.AreEqual(PlayerAction.DashStart, motion.Action);
            Assert.AreEqual(1, motion.DiagonalOctant);
        }

        [TestCase(7, 0)]
        [TestCase(1, 1)]
        [TestCase(3, 2)]
        [TestCase(5, 3)]
        [TestCase(0, -1)]
        [TestCase(6, -1)]
        [TestCase(-1, -1)]
        public void Diagonal_sheet_rows_are_south_east_north_east_north_west_south_west(int octant, int row)
        {
            Assert.AreEqual(row, PlayerSheet.DiagonalRow(octant));
        }

        [Test]
        public void Standing_attack_steps_forward_then_returns_to_idle()
        {
            var motion = new PlayerMotion();
            (float x, float y) = Run(motion, new PlayerInput { Attack = true, AimX = 1f }, 0.4f);
            Assert.AreEqual(PlayerAction.Attack, motion.Action);
            Assert.AreEqual(PlayerMotion.AttackLungeDistance, x, 0.001f);
            Assert.AreEqual(0f, y, 0.0001f);
            Run(motion, default, 0.1f);
            Assert.AreEqual(PlayerAction.Idle, motion.Action);
        }

        // 디렉터 결정(2026-12-11, A안): 공격 중에도 평소 속도의 약 40% 로 움직인다.
        [TestCase(false)]
        [TestCase(true)]
        public void Attack_keeps_moving_at_the_attack_speed(bool run)
        {
            var motion = new PlayerMotion();
            var input = new PlayerInput { MoveX = 1f, AimY = 1f, Run = run };
            Run(motion, input, 0.5f);
            input.Attack = true;
            Run(motion, input, 0.2f);
            input.Attack = false;
            motion.Tick(input, Step);
            Assert.AreEqual(PlayerAction.Attack, motion.Action);
            Assert.AreEqual(PlayerMotion.WalkSpeed * 0.4f, motion.DeltaX / Step, 0.01f);
            Assert.AreEqual(PlayerFacing.North, motion.Facing);
        }

        [Test]
        public void Attack_while_backing_away_does_not_step_forward()
        {
            var motion = new PlayerMotion();
            float furthest = 0f;
            float x = 0f;
            var input = new PlayerInput { MoveX = -1f, AimX = 1f, Attack = true };
            for (int i = 0; i < 25; i++)
            {
                motion.Tick(input, Step);
                input.Attack = false;
                x += motion.DeltaX;
                furthest = System.Math.Max(furthest, x);
            }

            Assert.AreEqual(0f, furthest, 0.0001f);
            Assert.Less(x, -0.5f);
        }

        [Test]
        public void Movement_ramps_up_and_down_within_a_tenth_of_a_second()
        {
            var motion = new PlayerMotion();
            motion.Tick(Move(1f, 0f), Step);
            Assert.Greater(motion.DeltaX, 0f);
            Assert.Less(motion.DeltaX, PlayerMotion.WalkSpeed * Step * 0.5f, "첫 프레임부터 최고 속도면 딱딱하다");
            Run(motion, Move(1f, 0f), 0.1f);
            motion.Tick(Move(1f, 0f), Step);
            Assert.AreEqual(PlayerMotion.WalkSpeed * Step, motion.DeltaX, 0.0001f);

            motion.Tick(default, Step);
            Assert.AreEqual(PlayerAction.Idle, motion.Action);
            Assert.Greater(motion.DeltaX, 0f);
            Run(motion, default, 0.1f);
            motion.Tick(default, Step);
            Assert.AreEqual(0f, motion.DeltaX, 0.0001f);
        }

        [TestCase(0.01f)]
        [TestCase(0.04f)]
        [TestCase(0.2f)]
        public void Ramp_covers_the_same_distance_at_any_frame_rate(float dt)
        {
            var motion = new PlayerMotion();
            float x = 0f;
            for (int i = 0; i < (int)(0.4f / dt + 0.5f); i++)
            {
                motion.Tick(Move(1f, 0f), dt);
                x += motion.DeltaX;
            }

            Assert.AreEqual(PlayerMotion.WalkSpeed * (0.4f - (PlayerMotion.AccelerationSeconds * 0.5f)), x, 0.001f);
        }

        [Test]
        public void Attack_pressed_late_in_a_swing_starts_the_next_one_without_a_gap()
        {
            var motion = new PlayerMotion();
            Run(motion, new PlayerInput { Attack = true }, 0.3f);
            Assert.AreEqual(1, motion.AttackCount);
            motion.Tick(new PlayerInput { Attack = true }, Step);
            for (int i = 0; i < 25; i++)
            {
                motion.Tick(default, Step);
                Assert.AreEqual(PlayerAction.Attack, motion.Action);
            }

            Assert.AreEqual(2, motion.AttackCount);
        }

        [Test]
        public void Attack_pressed_during_a_dash_comes_out_after_it()
        {
            var motion = new PlayerMotion();
            motion.Tick(new PlayerInput { Dash = true, MoveX = 1f }, Step);
            Run(motion, default, 0.2f);
            motion.Tick(new PlayerInput { Attack = true }, Step);
            Assert.AreEqual(PlayerAction.Cloud, motion.Action);
            Run(motion, default, 0.15f);
            Assert.AreEqual(PlayerAction.Attack, motion.Action);
        }

        [Test]
        public void Old_attack_presses_are_forgotten()
        {
            var motion = new PlayerMotion();
            motion.Tick(new PlayerInput { Attack = true }, Step);
            motion.Tick(new PlayerInput { Attack = true }, Step);
            Run(motion, default, 0.6f);
            Assert.AreEqual(PlayerAction.Idle, motion.Action);
            Assert.AreEqual(1, motion.AttackCount);
        }

        [Test]
        public void Movement_cancels_the_end_of_a_swing_but_not_the_strike()
        {
            var motion = new PlayerMotion();
            PlayerInput input = Move(1f, 0f);
            input.Attack = true;
            Run(motion, input, 0.28f);
            Assert.AreEqual(PlayerAction.Attack, motion.Action);
            Run(motion, Move(1f, 0f), 0.04f);
            Assert.AreEqual(PlayerAction.Walk, motion.Action);
        }

        [Test]
        public void Cancelling_a_swing_does_not_make_attacks_faster()
        {
            var moving = new PlayerMotion();
            var standing = new PlayerMotion();
            for (int i = 0; i < 300; i++)
            {
                moving.Tick(new PlayerInput { MoveX = 1f, Attack = true }, Step);
                standing.Tick(new PlayerInput { Attack = true }, Step);
            }

            Assert.AreEqual(standing.AttackCount, moving.AttackCount);

            var cancelling = new PlayerMotion();
            cancelling.Tick(new PlayerInput { MoveX = 1f, Attack = true }, Step);
            Run(cancelling, Move(1f, 0f), 0.32f);
            Assert.AreEqual(PlayerAction.Walk, cancelling.Action);
            cancelling.Tick(new PlayerInput { MoveX = 1f, Attack = true }, Step);
            Assert.AreEqual(PlayerAction.Walk, cancelling.Action, "끊은 만큼 다음 공격이 앞당겨지면 안 된다");
            Run(cancelling, Move(1f, 0f), 0.15f);
            Assert.AreEqual(2, cancelling.AttackCount);
        }

        [Test]
        public void Attack_speed_shortens_the_swing_but_keeps_the_step()
        {
            var motion = new PlayerMotion { AttackSpeed = 1.5f };
            (float x, _) = Run(motion, new PlayerInput { Attack = true, AimX = 1f }, 0.29f);
            Assert.AreEqual(PlayerAction.Attack, motion.Action);
            Assert.AreEqual(PlayerMotion.AttackLungeDistance, x, 0.001f);
            Run(motion, default, 0.02f);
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
            Run(motion, input, 0.5f);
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
        public void Dash_distance_is_the_directors_value()
        {
            Assert.AreEqual(10f, PlayerMotion.DashDistance); // 디렉터 2026-12-21: 14 는 너무 멀다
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
        public void Dash_goes_toward_the_aim_not_the_movement_keys()
        {
            var motion = new PlayerMotion();
            var input = Move(0f, 1f);
            input.Dash = true;
            input.AimX = 1f;
            // 디렉터 결정(2026-12-21): 대시는 커서 쪽을 보며 그쪽으로 간다(2026-12-09 의 이동 키 방향을 대체).
            (float x, float y) = Run(motion, input, 0.25f);
            Assert.AreEqual(PlayerFacing.East, motion.Facing);
            Assert.Greater(x, 1f);
            Assert.AreEqual(0f, y, 0.0001f);
        }

        [Test]
        public void Dash_without_aim_follows_movement_keys_then_facing()
        {
            var keys = new PlayerMotion();
            PlayerInput input = Move(0f, 1f);
            input.Dash = true;
            (_, float y) = Run(keys, input, 0.25f);
            Assert.Greater(y, 1f);

            var standing = new PlayerMotion();
            Run(standing, Move(-1f, 0f), 0.05f);
            (float x, _) = Run(standing, new PlayerInput { Dash = true }, 1f);
            Assert.AreEqual(-PlayerMotion.DashDistance, x, 0.001f);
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
