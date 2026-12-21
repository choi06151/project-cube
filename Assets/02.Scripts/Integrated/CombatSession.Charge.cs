using CUBE.Combat;
using CUBE.Player;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// <see cref="CombatSession"/> 의 좌클릭 차징(디렉터 결정 2026-12-13): 모으는 무기는 누르는 동안 힘을 모으고 뗄 때 쏜다.
    /// 규칙은 <see cref="AttackCharge"/> 와 <see cref="WeaponArts.Charges"/> 에 있다.
    /// </summary>
    internal sealed partial class CombatSession
    {
        private static readonly Color ChargeBack = new(0f, 0f, 0f, 0.55f);
        private static readonly Color ChargeFill = new(0.55f, 0.85f, 0.45f, 1f);
        private static readonly Color ChargeFull = new(1f, 0.85f, 0.3f, 1f);

        private readonly AttackCharge _charge = new();
        private float _releasedCharge;
        private bool _streaming;

        /// <summary>모으는 무기를 들었으면 누르는 동안 공격을 미루고, 뗄 때 내보낸다.</summary>
        public PlayerInput FilterCharge(PlayerInput input, float deltaTime)
        {
            Weapon held = HeldWeapon();
            bool chargeable = !PlayerHealth.IsDead && held != null && WeaponArts.Charges(held);
            input.Attack = _charge.Update(chargeable, input.Attack, input.AttackHeld, deltaTime);
            bool streams = !PlayerHealth.IsDead && held != null && WeaponArts.Streams(held);
            if (streams && input.AttackHeld)
            {
                // 누르고 있는 동안 공격 속도대로 계속 쏜다.
                input.Attack = true;
            }
            else
            {
                _streaming = false;
            }

            if (input.Attack)
            {
                _releasedCharge = _charge.ReleasedLevel;
            }

            return input;
        }

        /// <summary>
        /// 계속 쏘는 무기를 쐈다. 떼기 전까지의 다음 발은 새로 쏜 것으로 세지 않는다.
        /// </summary>
        private void MarkStreamed(Weapon thrown)
        {
            _streaming = WeaponArts.Streams(thrown);
        }

        /// <summary>던질 때 쓸 모은 정도를 꺼낸다(한 번만).</summary>
        private float TakeCharge()
        {
            float level = _releasedCharge;
            _releasedCharge = 0f;
            return level;
        }

        private void ResetCharge()
        {
            _charge.Cancel();
            _releasedCharge = 0f;
        }

        /// <summary>모으는 동안 머리 위에 막대를 그린다. 끝까지 모이면 금빛으로 깜박인다.</summary>
        public void DrawCharge(Camera camera)
        {
            if (IlseomTrial)
            {
                GUI.Label(new Rect((Screen.width * 0.5f) - 190f, Screen.height - 28f, 420f, 22f), "X 일섬 (T 해제) · 좌클릭 3단 콤보 · 길게 눌렀다 떼면 돌진");
            }

            if (!_charge.IsCharging || Player == null || camera == null)
            {
                return;
            }

            Vector3 screen = camera.WorldToScreenPoint(Player.Position + (Vector3.up * 1.7f));
            if (screen.z <= 0f)
            {
                return;
            }

            const float Width = 44f;
            const float Height = 6f;
            var back = new Rect(screen.x - (Width * 0.5f), Screen.height - screen.y, Width, Height);
            float progress = _charge.Progress;
            bool full = progress >= 1f;
            Color previous = GUI.color;
            GUI.color = ChargeBack;
            GUI.DrawTexture(back, Texture2D.whiteTexture);
            GUI.color = full && Mathf.Repeat(Time.time * 6f, 1f) < 0.5f ? Color.white : full ? ChargeFull : ChargeFill;
            GUI.DrawTexture(new Rect(back.x + 1f, back.y + 1f, (Width - 2f) * progress, Height - 2f), Texture2D.whiteTexture);
            GUI.color = previous;
        }
    }
}
