using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Resonance;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// <see cref="CombatSession"/> 과 삼면 코어 공명(<see cref="ResonanceArts"/>)의 이음매. 공격·적중·대시·처치를 알려 주고, 공명이 시키는 피해와 그림을 맡는다.
    /// 규칙과 수치는 <see cref="ResonanceArts"/> 에 있고 여기 상수는 그림 자리다. PROVISIONAL(확정 아님).
    /// </summary>
    internal sealed partial class CombatSession : IResonanceField
    {
        // 도트 단위.
        private const float BombDrop = 260f;
        private const float CloudHeight = 104f;
        private const float StarHeight = 20f;
        private const float WolfHop = 26f;
        private const float MarkLift = 10f;
        // 이보다 넓으면 큰 그림을 쓴다(월드).
        private const float WideRing = 2.5f;
        private const float VanishSeconds = 1f;
        private static readonly Color CloneTint = new(0.55f, 0.85f, 1f, 1f);
        private static readonly Color CloneOutline = new Color32(0xdd, 0xfa, 0xff, 0xff);
        private static readonly Color HiddenTint = new(0.45f, 0.85f, 0.65f, 0.5f);
        private static readonly Vector2 BombSlope = new(0.28f, 0.96f);

        private readonly ResonanceArts _resonance;
        private readonly Dictionary<ResonanceEffect, CloneLook> _clones = new();
        private readonly List<ResonanceEffect> _goneClones = new();
        private RelicFxView _resonanceView;
        private CoreResonance _knownResonance;

        private struct CloneLook
        {
            public Sprite Sprite;
            public bool Flip;
        }

        /// <summary>지금 끼운 파츠가 이루는 공명.</summary>
        public CoreResonance Resonance => _resonance.Current;

        IReadOnlyList<WeaponTarget> IResonanceField.Targets => ((IWeaponField)this).Targets;

        int IResonanceField.AttackDamage => MotionDamage(1f);

        void IResonanceField.StrikeByResonance(WeaponTarget target, int damage, CombatVector from) =>
            StrikeQuietly(ResonanceCatalog.NameOf(Resonance) ?? "공명", target, damage, from);

        void IResonanceField.StrikeOthersByResonance(CombatVector at, float radius, int damage) =>
            ((Relics.IRelicField)this).StrikeOthersByRelic(at, radius, damage);

        void IResonanceField.Impact(ResonanceEffectKind kind, CombatVector at)
        {
            HitFeelKind feel = kind switch
            {
                ResonanceEffectKind.SporeBurst => HitFeelKind.Hurt,
                ResonanceEffectKind.LavaBurst => HitFeelKind.Scratch,
                _ => HitFeelKind.Kill,
            };
            _feel.Trigger(feel, at - Flat(Player.Position));
        }

        float IWeaponMotionHost.Tempo => _resonance.Tempo;

        void IWeaponMotionHost.AttackStarted(CombatVector forward) => _resonance.Attacked(forward);

        // 공명이 새로 이루어졌으면 알림에 덧붙일 말. 그대로면 빈 문자열.
        private string ResonanceNews()
        {
            CoreResonance current = Resonance;
            if (current.Equals(_knownResonance))
            {
                return string.Empty;
            }

            _knownResonance = current;
            string name = ResonanceCatalog.NameOf(current);
            if (name == null)
            {
                return string.Empty;
            }

            Log(CombatEventKind.Gear, $"공명: {name} ({ResonanceCatalog.EffectOf(current)})");
            return $" · 공명! {name}";
        }

        // 쓰러질 피해면 고치가 막고 체력을 절반으로 되돌린다.
        private bool SavedByCocoon(int amount, string source)
        {
            if (amount < PlayerHealth.Current || PlayerHealth.IsDead || !_resonance.TryCocoon())
            {
                return false;
            }

            int half = Mathf.Max(1, PlayerHealth.Max / 2);
            int before = PlayerHealth.Current;
            if (before > half)
            {
                PlayerHealth.TryDamage(before - half);
            }
            else
            {
                PlayerHealth.TryHeal(half - before);
            }

            ShowBanner("대균류: 포자 고치로 되살아난다!");
            Log(CombatEventKind.Gear, $"{source}에 쓰러질 뻔함 → 포자 고치, 체력 {PlayerHealth.Current}");
            return true;
        }

        private void PresentResonance(Camera camera)
        {
            if (_resonanceView == null)
            {
                _resonanceView = Player.Body.transform.parent.gameObject.AddComponent<RelicFxView>();
                _resonanceView.Folder = "Resonance";
            }

            if (!_resonanceView.Begin(Player.Body, camera))
            {
                return;
            }

            ResonanceEffect star = null;
            foreach (ResonanceEffect effect in _resonance.Effects)
            {
                if (effect.Kind == ResonanceEffectKind.StarNode)
                {
                    if (star != null)
                    {
                        _resonanceView.ShowBeam("Beam", OnGround(star.Position), OnGround(effect.Position), StarHeight, Time.time);
                    }

                    star = effect;
                }
            }

            foreach (ResonanceEffect effect in _resonance.Effects)
            {
                if (!Vanishes(effect))
                {
                    ShowResonance(effect, camera);
                }
            }

            foreach (BiomeEnemyField.SpawnEntry entry in Enemies.Entries)
            {
                SpriteRenderer body = IsAlive(entry) && _resonance.IsMarked(entry.CombatId) ? BodyOf(entry) : null;
                if (body != null && body.enabled)
                {
                    Vector3 head = body.bounds.center + (camera.transform.up * body.bounds.extents.y);
                    _resonanceView.Show("HuntMark", head, Time.time, offset: new Vector2(0f, MarkLift), above: true);
                }
            }

            _resonanceView.End();
            ForgetClones();
        }

        // 머무는 것은 사라지기 직전에 깜빡인다.
        private static bool Vanishes(ResonanceEffect effect)
        {
            bool stays = effect.Kind is ResonanceEffectKind.FirePatch or ResonanceEffectKind.Mycelium or ResonanceEffectKind.IceClone
                or ResonanceEffectKind.Whirlwind or ResonanceEffectKind.StarNode;
            return stays && effect.Life - effect.Age < VanishSeconds && Mathf.Repeat(effect.Age * 10f, 1f) > 0.6f;
        }

        private void ShowResonance(ResonanceEffect effect, Camera camera)
        {
            Vector3 ground = OnGround(effect.Position);
            Vector3 facing = World(effect.Direction);
            float along = Mathf.Clamp01(effect.Age / effect.Life);
            switch (effect.Kind)
            {
                case ResonanceEffectKind.Wolf:
                    float hop = Mathf.Sin(along * Mathf.PI) * WolfHop;
                    _resonanceView.Show("Wolf", ground, effect.Age, facing, new Vector2(0f, hop), flips: true, standing: true, above: true);
                    break;
                case ResonanceEffectKind.SandGuard:
                    _resonanceView.Show("SandGuard", ground, effect.Age, facing, flips: true, standing: true);
                    break;
                case ResonanceEffectKind.Whirlwind:
                case ResonanceEffectKind.Cocoon:
                    _resonanceView.Show(effect.Kind.ToString(), ground, effect.Age, standing: true);
                    break;
                case ResonanceEffectKind.LavaBomb:
                    _resonanceView.Show("LavaBomb", ground, effect.Age, offset: BombSlope * (BombDrop * (1f - along)), above: true);
                    break;
                case ResonanceEffectKind.FrostAura:
                    _resonanceView.Show(effect.Radius > WideRing ? "FrostAura" : "FrostAuraSmall", ground, effect.Age);
                    break;
                case ResonanceEffectKind.RainCloud:
                    _resonanceView.Show(effect.Radius > WideRing ? "Rain" : "RainSmall", ground, effect.Age);
                    _resonanceView.Show("RainCloud", ground, effect.Age, offset: new Vector2(0f, CloudHeight + (Mathf.Sin(Time.time * 2f) * 3f)));
                    break;
                case ResonanceEffectKind.IceClone:
                    ShowClone(effect, ground);
                    break;
                case ResonanceEffectKind.Mycelium:
                    // 다 번진 뒤에는 마지막 그림으로 남는다.
                    _resonanceView.Show("Mycelium", ground, effect.Age, frame: Mathf.Min(3, (int)(effect.Age * 10f)));
                    break;
                case ResonanceEffectKind.Awaken:
                case ResonanceEffectKind.Gale:
                case ResonanceEffectKind.Ripple:
                case ResonanceEffectKind.FirePatch:
                    _resonanceView.Show(effect.Kind.ToString(), ground, effect.Age);
                    break;
                default:
                    // 터지고 물고 베는 것은 큰 적의 몸에 묻히지 않는다.
                    _resonanceView.Show(effect.Kind.ToString(), ground, effect.Age, above: true);
                    break;
            }
        }

        // 대시하던 순간의 모습 그대로 얼어붙는다.
        private void ShowClone(ResonanceEffect clone, Vector3 ground)
        {
            if (!_clones.TryGetValue(clone, out CloneLook look))
            {
                look = new CloneLook { Sprite = Player.Body.sprite, Flip = Player.Body.flipX };
                _clones.Add(clone, look);
            }

            Vector3 lift = Player.Body.transform.position - Player.Position;
            _resonanceView.ShowShadow(look.Sprite, ground + lift, look.Flip, Player.Body.transform.lossyScale.y, CloneTint, CloneOutline);
        }

        private void ForgetClones()
        {
            if (_clones.Count == 0)
            {
                return;
            }

            _goneClones.Clear();
            _goneClones.AddRange(_clones.Keys);
            foreach (ResonanceEffect effect in _resonance.Effects)
            {
                _goneClones.Remove(effect);
            }

            foreach (ResonanceEffect clone in _goneClones)
            {
                _clones.Remove(clone);
            }
        }
    }
}
