using System;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>주인의 지난 모습을 어둡게 다시 그리는 그림자(쌍둥이 그림자). PROVISIONAL(확정 아님).</summary>
    public sealed partial class FloatingWeaponView
    {
        private const float EchoDepth = 0.05f;

        private SpriteRenderer[] _echo;

        /// <summary>지난 모습 하나를 그린다.</summary>
        /// <param name="figure">그때의 몸 그림.</param>
        /// <param name="feet">그림자가 설 자리(발밑).</param>
        public void RenderEcho(Frame frame, Sprite figure, Vector3 feet, SpriteRenderer body, Camera camera, Color colour)
        {
            _echo ??= new[]
            {
                CreateLayer("EchoBody", _material),
                CreateLayer("EchoWeapon", _material),
                CreateLayer("EchoBack", _slashMaterial),
                CreateLayer("EchoFront", _slashMaterial),
            };

            SpriteRenderer shape = _echo[0];
            shape.enabled = figure != null;
            shape.sprite = figure;
            shape.sortingOrder = body.sortingOrder - 1;
            shape.transform.SetPositionAndRotation(feet, body.transform.rotation);
            shape.transform.localScale = Vector3.one * (body.transform.lossyScale.x / transform.lossyScale.x);
            float weaponDepth = frame.behind ? BehindWeaponDepth : EchoDepth;
            Show(_echo[1], frame.weapon, feet, body, camera, weaponDepth, Vector3.zero, 0f, Grow, WeaponSpread, GrowCentre);
            Show(_echo[2], frame.back, feet, body, camera, BackDepth, Vector3.zero, 0f, Grow, Grow, GrowCentre);
            Show(_echo[3], frame.front, feet, body, camera, EchoDepth, Vector3.zero, 0f, Grow, Grow, GrowCentre);
            foreach (SpriteRenderer layer in _echo)
            {
                layer.color = colour;
            }
        }

        /// <summary>그림자를 감춘다.</summary>
        public void HideEcho()
        {
            foreach (SpriteRenderer layer in _echo ?? Array.Empty<SpriteRenderer>())
            {
                layer.enabled = false;
            }
        }
    }
}
