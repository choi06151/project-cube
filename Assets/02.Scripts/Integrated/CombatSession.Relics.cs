using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Relics;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// <see cref="CombatSession"/> 과 유물(<see cref="RelicArts"/>)의 이음매. 적중·특수기·처치를 알려 주고, 유물이 시키는 피해와 그림을 맡는다.
    /// 공격 모양을 바꾸는 유물은 <see cref="RelicShotRules"/> 로 동작 무기가 직접 읽는다. 수치는 PROVISIONAL(확정 아님).
    /// </summary>
    internal sealed partial class CombatSession : IRelicField
    {
        // 보스 판정(TryStrikeMelee)은 앞으로 이만큼 나간 자리를 이 비율의 반지름으로 본다(ComboWeaponMotion.Shots 와 같다).
        private const float OtherReach = 0.7f;
        private const float OtherRadius = 0.6f;
        // 떨어지는 그림이 출발하는 높이(도트).
        private const float MeteorDrop = 300f;
        private const float MoonDrop = 380f;
        private const float MoonLift = 40f;
        private const float MoonHaste = 1.5f;
        private const float WaveHeight = 20f;
        private const float ShadowFadeSeconds = 1.5f;
        private static readonly Color ShadowTint = new(0.6f, 0.4f, 1f, 1f);
        private static readonly Color ShadowOutline = new Color32(0xb4, 0x5c, 0xf0, 0xff);
        private static readonly Vector2 MeteorSlope = new(0.5f, 0.866f);

        private readonly RelicArts _relics;
        private readonly Dictionary<int, FallenLook> _fallen = new();
        private readonly List<int> _forgotten = new();
        private readonly Dictionary<int, SpriteRenderer> _enemyBodies = new();
        private RelicFxView _relicView;

        private struct FallenLook
        {
            public Sprite Sprite;
            public float Scale;
        }

        /// <summary>시험용 유물 판이 열려 있는가.</summary>
        public bool RelicPanelOpen { get; set; }

        /// <summary>그 자리의 클릭을 유물 판이 가져가는가.</summary>
        public bool RelicPanelCovers(Vector2 mouse) => RelicPanelOpen && RelicTestHud.Covers(mouse);

        IReadOnlyList<WeaponTarget> IRelicField.Targets => ((IWeaponField)this).Targets;

        int IRelicField.AttackDamage => MotionDamage(1f);

        void IRelicField.StrikeByRelic(string relicId, WeaponTarget target, int damage, CombatVector from) =>
            ((IItemField)this).StrikeByItem(relicId, target, damage, from);

        void IRelicField.StrikeOthersByRelic(CombatVector at, float radius, int damage)
        {
            if (_surroundings == null || Player == null)
            {
                return;
            }

            float range = radius / OtherRadius;
            CombatVector origin = at - (_bodyForward * (range * OtherReach));
            _surroundings.TryStrikeMelee(new Vector3(origin.X, Player.Position.y, origin.Z), origin, _bodyForward, range, damage);
        }

        void IRelicField.Impact(RelicEffectKind kind, CombatVector at)
        {
            HitFeelKind feel = kind switch
            {
                RelicEffectKind.MoonBurst => HitFeelKind.Hurt,
                RelicEffectKind.MeteorBurst => HitFeelKind.Scratch,
                _ => HitFeelKind.Kill,
            };
            _feel.Trigger(feel, at - Flat(Player.Position));
        }

        RelicShotRules IWeaponMotionHost.Relics => RelicShotRules.From(Items);

        void IWeaponMotionHost.SpecialUsed() => _relics.SpecialUsed();

        void IWeaponMotionHost.ShowWave(CombatVector at, CombatVector direction, float age, float size)
        {
            if (_relicView != null)
            {
                _relicView.Show("Wave", OnGround(at), age, World(direction), new Vector2(0f, WaveHeight), size, standing: true);
            }
        }

        // 쓰러지는 순간의 그림을 남겨 두면 그림자가 그 모습으로 일어난다.
        private void RaiseShadow(BiomeEnemyField.SpawnEntry entry)
        {
            if (entry?.Actor == null)
            {
                return;
            }

            if (Items.Contains(RelicCatalog.ShadowLegion))
            {
                SpriteRenderer body = BodyOf(entry);
                if (body != null)
                {
                    _fallen[entry.CombatId] = new FallenLook { Sprite = body.sprite, Scale = Mathf.Abs(body.transform.lossyScale.y) };
                }
            }

            _enemyBodies.Remove(entry.CombatId);

            _relics.Killed(entry.CombatId, entry.Actor.Brain.Position);
        }

        // 적마다 한 번만 찾아 둔다. 칼자국을 몸 가운데에 그리는 데도 쓴다.
        private SpriteRenderer BodyOf(BiomeEnemyField.SpawnEntry entry)
        {
            if (_enemyBodies.TryGetValue(entry.CombatId, out SpriteRenderer known) && known != null)
            {
                return known;
            }

            foreach (SpriteRenderer layer in entry.Actor.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (layer.name == "Body")
                {
                    _enemyBodies[entry.CombatId] = layer;
                    return layer;
                }
            }

            return null;
        }

        // 효과를 그린다. 무기의 검기가 같은 화면 칸을 이어 쓰므로 끝맺음(End)은 무기를 그린 뒤에 한다.
        private void PresentRelics(Camera camera)
        {
            if (_relicView == null)
            {
                _relicView = Player.Body.transform.parent.gameObject.AddComponent<RelicFxView>();
            }

            if (!_relicView.Begin(Player.Body, camera))
            {
                return;
            }

            foreach (RelicEffect effect in _relics.Effects)
            {
                ShowRelic(effect, camera);
            }

            if (Items.Contains(RelicCatalog.ThousandCuts))
            {
                foreach (BiomeEnemyField.SpawnEntry entry in Enemies.Entries)
                {
                    int cuts = IsAlive(entry) ? _relics.CutsOn(entry.CombatId) : 0;
                    SpriteRenderer body = cuts > 0 ? BodyOf(entry) : null;
                    if (body != null && body.enabled)
                    {
                        _relicView.Show("CutMarks", body.bounds.center, 0f, frame: Mathf.Min(cuts, 9) - 1);
                    }
                }
            }

            ForgetFallen();
        }

        private void ShowRelic(RelicEffect effect, Camera camera)
        {
            Vector3 ground = OnGround(effect.Position);
            float fallen = Mathf.Clamp01(effect.Age / effect.Life);
            switch (effect.Kind)
            {
                case RelicEffectKind.Meteor:
                    _relicView.Show("Meteor", ground, effect.Age, offset: MeteorSlope * (MeteorDrop * (1f - fallen)), scale: effect.Scale);
                    break;
                case RelicEffectKind.Moon:
                    // 점점 빨라지며 떨어진다. 달의 아래쪽이 땅에 닿도록 띄운다.
                    float height = (MoonDrop * (1f - Mathf.Pow(fallen, MoonHaste))) + (MoonLift * effect.Scale);
                    _relicView.Show("MoonMark", ground, effect.Age, scale: effect.Scale);
                    _relicView.Show("Moon", ground, effect.Age, offset: new Vector2(0f, height), scale: effect.Scale);
                    break;
                case RelicEffectKind.Soldier:
                    // 달라붙으면 부들부들 떤다.
                    float shake = effect.Clinging ? Mathf.Sign(Mathf.Sin(effect.Age * 70f)) * 1.5f : 0f;
                    _relicView.Show("Soldier", ground, effect.Age, World(effect.Direction), new Vector2(shake, 0f), flips: true, standing: true);
                    break;
                case RelicEffectKind.Shadow:
                    ShowShadow(effect, ground, camera);
                    break;
                default:
                    _relicView.Show(effect.Kind.ToString(), ground, effect.Age, scale: effect.Scale);
                    break;
            }
        }

        // 사라지기 직전에는 깜빡인다.
        private void ShowShadow(RelicEffect shadow, Vector3 ground, Camera camera)
        {
            bool visible = shadow.Life - shadow.Age > ShadowFadeSeconds || Mathf.Repeat(shadow.Age * 8f, 1f) < 0.6f;
            if (visible && _fallen.TryGetValue(shadow.SourceId, out FallenLook look))
            {
                float hop = Mathf.Abs(Mathf.Sin(shadow.Age * 9f)) * 0.06f;
                bool flip = Vector3.Dot(World(shadow.Direction), camera.transform.right) < 0f;
                _relicView.ShowShadow(look.Sprite, ground + (Vector3.up * hop), flip, look.Scale, ShadowTint, ShadowOutline);
            }
        }

        private void ForgetFallen()
        {
            if (_fallen.Count == 0)
            {
                return;
            }

            _forgotten.Clear();
            foreach (int id in _fallen.Keys)
            {
                bool standing = false;
                foreach (RelicEffect effect in _relics.Effects)
                {
                    standing |= effect.Kind == RelicEffectKind.Shadow && effect.SourceId == id;
                }

                if (!standing)
                {
                    _forgotten.Add(id);
                }
            }

            foreach (int id in _forgotten)
            {
                _fallen.Remove(id);
            }
        }

        private Vector3 OnGround(CombatVector at) => new(at.X, GroundAt(at), at.Z);

        private static Vector3 World(CombatVector direction) => new(direction.X, 0f, direction.Z);
    }
}
