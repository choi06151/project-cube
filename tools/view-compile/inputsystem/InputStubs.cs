// Unity Input System 의 컴파일 확인용 최소 스텁(실행되지 않는다). 뷰 코드가 쓰는 멤버만 둔다.
using UnityEngine;

namespace UnityEngine.InputSystem
{
    public class ButtonControl
    {
        public bool wasPressedThisFrame => false;
        public bool wasReleasedThisFrame => false;
        public bool isPressed => false;
    }

    public class Vector2Control
    {
        public Vector2 ReadValue() => default;
    }

    public class Keyboard
    {
        public static Keyboard current => null;
        public ButtonControl this[Key key] => null;
        public ButtonControl xKey, yKey, zKey, qKey, eKey, rKey, nKey, wKey, aKey, sKey, dKey, tabKey, spaceKey, escapeKey, enterKey, vKey;
        public ButtonControl digit1Key, digit2Key, digit3Key;
        public ButtonControl bKey, cKey, gKey, hKey, iKey, jKey, kKey, lKey, mKey, oKey, pKey, tKey, uKey;
        public ButtonControl fKey, f1Key, f2Key, f3Key, f4Key, f5Key, f6Key, f7Key, f8Key, f9Key, f10Key, f11Key, f12Key;
        public ButtonControl upArrowKey, downArrowKey, leftArrowKey, rightArrowKey, leftShiftKey, leftCtrlKey, shiftKey;
    }

    public enum Key
    {
        None,
    }

    public class Mouse
    {
        public static Mouse current => null;
        public Vector2Control position;
        public Vector2Control scroll;
        public Vector2Control delta;
        public ButtonControl leftButton, rightButton, middleButton;
    }
}
