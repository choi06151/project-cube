using CUBE.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using PlayerInput = CUBE.Player.PlayerInput;

namespace CUBE.Integrated
{
    /// <summary>키보드·마우스를 플레이어 입력으로 바꾼다(WASD 이동, 마우스 조준, 좌클릭 공격, 우클릭 대시, 스페이스 점프).</summary>
    internal static class CombatInput
    {
        /// <summary>작업장 패널이 쓴다: 이 화면 좌표(입력 시스템 기준)가 패널 위면 클릭을 공격·대시로 쓰지 않는다.</summary>
        public static System.Func<Vector2, bool> PointerCaptured;

        /// <summary>작업장 검색칸에 글자를 넣는 중이면 이동·상호작용 키를 막는다.</summary>
        public static System.Func<bool> KeyboardCaptured;

        /// <summary>이번 프레임 입력. 조준은 발밑 평면에 떨어진 마우스 위치다.</summary>
        public static PlayerInput Read(
            Keyboard keyboard,
            Mouse mouse,
            Vector3 playerPosition,
            Vector3 surfaceNormal,
            Camera camera,
            out Vector3 worldAimDirection,
            bool aimAtScreenCenter = false)
        {
            worldAimDirection = Vector3.zero;
            if (KeyboardCaptured != null && KeyboardCaptured())
            {
                keyboard = null;
            }

            var input = new PlayerInput();
            if (keyboard != null)
            {
                input.MoveX = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
                input.MoveY = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
                input.Run = keyboard.shiftKey.isPressed;
                input.Jump = keyboard.spaceKey.wasPressedThisFrame;
                input.JumpHeld = keyboard.spaceKey.isPressed;
            }

            if (mouse == null || camera == null)
            {
                return input;
            }

            input.Attack = mouse.leftButton.wasPressedThisFrame;
            input.AttackHeld = mouse.leftButton.isPressed;
            input.Dash = mouse.rightButton.wasPressedThisFrame;
            if (PointerCaptured != null && PointerCaptured(mouse.position.ReadValue()))
            {
                input.Attack = false;
                input.AttackHeld = false;
                input.Dash = false;
            }

            // 공격 여부와 관계없이 매 프레임 마우스 월드 좌표를 계산해 플레이어가 항상 마우스 쪽을 바라보게 한다.
            // 마우스 시점 시험에서는 커서가 잠겨 있으므로 조준점은 화면 한가운데(십자선)다.
            Vector2 aimPoint = aimAtScreenCenter ? new Vector2(Screen.width * 0.5f, Screen.height * 0.5f) : mouse.position.ReadValue();
            Ray ray = camera.ScreenPointToRay(aimPoint);
            Vector3 normal = surfaceNormal.sqrMagnitude > 0.001f ? surfaceNormal.normalized : Vector3.up;
            var ground = new Plane(normal, playerPosition);
            if (ground.Raycast(ray, out float distance))
            {
                Vector3 toCursor = ray.GetPoint(distance) - playerPosition;
                Vector3 flat = Vector3.ProjectOnPlane(toCursor, normal);
                if (flat.sqrMagnitude > 0.0001f)
                {
                    worldAimDirection = flat.normalized;
                    input.AimX = Vector3.Dot(flat, ViewBasis.Right(camera));
                    input.AimY = Vector3.Dot(flat, ViewBasis.Up(camera));
                }
            }

            return input;
        }
    }
}
