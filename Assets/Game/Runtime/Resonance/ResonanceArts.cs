using System;
using System.Collections.Generic;
using CUBE.Combat;
using CUBE.World;

namespace CUBE.Resonance
{
    /// <summary>
    /// 삼면 코어 공명의 전투 규칙(성장-탐험-전면개편안 §3.1). 공격·적중·대시·처치를 듣고 군계마다 다른 것을 싸움터에 내놓는다.
    /// 공명이 준 피해는 다시 <see cref="Hit"/> 로 들어오지 않아 스스로를 부르지 않는다. 수치는 PROVISIONAL(확정 아님).
    /// </summary>
    public sealed partial class ResonanceArts
    {
        private const float BurstSeconds = 0.6f;
        private const float AwakenSeconds = 0.8f;

        private readonly IResonanceField _field;
        private readonly TriCore _core;
        private readonly Random _random;
        private readonly List<ResonanceEffect> _effects = new();
        private readonly List<ResonanceEffect> _incoming = new();
        private readonly List<WeaponTarget> _targets = new();

        private CoreResonance _resonance;
        private CombatVector _owner;
        private CombatVector _forward = new(1f, 0f);
        private bool _onFire;

        public ResonanceArts(IResonanceField field, TriCore core, int seed = 1)
        {
            _field = field;
            _core = core;
            _random = new Random(seed);
            _resonance = CoreResonance.Of(core);
        }

        /// <summary>지금 끼운 파츠가 이루는 공명.</summary>
        public CoreResonance Current => CoreResonance.Of(_core);

        /// <summary>싸움터에 나와 있는 것 전부.</summary>
        public IReadOnlyList<ResonanceEffect> Effects => _effects;

        /// <summary>공격과 탄이 빨라지는 배율(질풍의 화신).</summary>
        public float Tempo => _resonance.Is(BiomeKind.Grass) ? 1f + (_wind * (Pure ? PureTempo : PartialTempo)) : 1f;

        /// <summary>내 공격력에 곱하는 배율(불길 위의 화산의 심장).</summary>
        public float DamageScale => Pure && _resonance.Is(BiomeKind.Volcano) && _onFire ? FirePower : 1f;

        /// <summary>적이 나를 찾지 못하는가(숲의 포식자).</summary>
        public bool IsHidden => _hidden > 0f;

        /// <summary>포자 고치 안이라 움직이지도 다치지도 않는가(대균류).</summary>
        public bool IsCocooned => _cocoon > 0f;

        private bool Pure => _resonance.Kind == ResonanceKind.Pure;

        /// <summary>그 적이 내 공격에 받는 피해 배율(태양 파라오).</summary>
        public float DamageTaken(int targetId) => Pure && _exposed.Has(targetId) ? ExposedDamage : 1f;

        /// <summary>그 적에게 사냥 표식이 있는가.</summary>
        public bool IsMarked(int targetId) => _marks.Has(targetId);

        /// <summary>올가미·덩굴이 적을 붙잡았다.</summary>
        public void Mark(int targetId)
        {
            if (_resonance.Is(BiomeKind.Forest))
            {
                _marks.Set(targetId, MarkSeconds);
            }
        }

        /// <summary>유사 소용돌이가 적을 빨아들였다.</summary>
        public void Expose(int targetId)
        {
            if (Pure && _resonance.Is(BiomeKind.Desert))
            {
                _exposed.Set(targetId, ExposedSeconds);
            }
        }

        /// <summary>공격 동작 하나를 시작했다(빗나가도 부른다).</summary>
        public void Attacked(CombatVector forward)
        {
            if (forward.Length > 0.01f)
            {
                _forward = forward.Normalized;
            }

            if (_resonance.Is(BiomeKind.Ice))
            {
                ShatterClones();
            }
            else if (Pure && _resonance.Is(BiomeKind.Lake))
            {
                SendRipple();
            }
        }

        /// <summary>내 공격이 적에게 맞았다.</summary>
        /// <param name="wasFrozen">맞기 직전에 얼어 있었는가.</param>
        public void Hit(WeaponTarget target, bool wasFrozen)
        {
            if (_resonance.Kind == ResonanceKind.Chaos)
            {
                Afflict(target);
                return;
            }

            switch (_resonance.Biome)
            {
                case BiomeKind.Forest:
                    CallWolf(target);
                    break;
                case BiomeKind.Snow when Pure && wasFrozen:
                    SpreadFrost(target);
                    break;
                case BiomeKind.Crystal:
                    PinStars(target.Brain.Position);
                    break;
            }
        }

        /// <summary>내 공격이 목록 밖의 대상(보스)에 맞았다.</summary>
        public void OtherHit(CombatVector at)
        {
            if (_resonance.Is(BiomeKind.Crystal))
            {
                PinStars(at);
            }
        }

        /// <summary>대시를 시작했다.</summary>
        public void Dashed(CombatVector from)
        {
            if (Pure && _resonance.Is(BiomeKind.Grass))
            {
                LeaveWhirlwind(from);
            }
            else if (_resonance.Is(BiomeKind.Ice))
            {
                LeaveClone(from);
            }
        }

        /// <summary>적이 쓰러졌다(공명이 쓰러뜨린 것 포함).</summary>
        public void Killed(int targetId)
        {
            Forget(targetId);
            if (Pure && _resonance.Is(BiomeKind.Forest))
            {
                _hidden = HideSeconds;
            }
        }

        /// <summary>쓰러질 피해를 받았다. 고치가 대신 막으면 true 이고, 한 판에 한 번뿐이다.</summary>
        public bool TryCocoon()
        {
            CoreResonance current = Current;
            if (_revived || current.Kind != ResonanceKind.Pure || !current.Is(BiomeKind.Mushroom))
            {
                return false;
            }

            _revived = true;
            _cocoon = CocoonSeconds;
            _incoming.Add(new ResonanceEffect(ResonanceEffectKind.Cocoon, _owner, CocoonSeconds));
            return true;
        }

        /// <summary>한 프레임 진행한다.</summary>
        /// <param name="forward">플레이어가 겨눈 쪽.</param>
        /// <param name="moving">걷거나 달리는 중인가.</param>
        /// <param name="onFire">용암처럼 불타는 땅을 밟고 있는가.</param>
        public void Tick(float deltaTime, CombatVector owner, CombatVector forward, bool moving = false, bool onFire = false)
        {
            _owner = owner;
            if (forward.Length > 0.01f)
            {
                _forward = forward.Normalized;
            }

            CoreResonance current = Current;
            if (!current.Equals(_resonance))
            {
                Clear();
                _resonance = current;
                if (current.Kind != ResonanceKind.None)
                {
                    _incoming.Add(new ResonanceEffect(ResonanceEffectKind.Awaken, owner, AwakenSeconds));
                }
            }

            TickTimers(deltaTime);
            TickBiome(deltaTime, moving);
            foreach (ResonanceEffect effect in _effects)
            {
                effect.Age += deltaTime;
                Advance(effect, deltaTime);
            }

            _effects.RemoveAll(effect => effect.Done);
            _effects.AddRange(_incoming);
            _incoming.Clear();
            _onFire = onFire || StandsInFire();
        }

        /// <summary>나와 있는 것과 쌓인 것을 모두 지운다. 고치를 썼는지는 남는다.</summary>
        public void Clear()
        {
            _effects.Clear();
            _incoming.Clear();
            _marks.Clear();
            _exposed.Clear();
            _chill.Clear();
            _thawed.Clear();
            _gusts.Clear();
            _overloaded.Clear();
            _wind = 0f;
            _hidden = 0f;
            _wolfRest = 0f;
            _cloneRest = 0f;
            _bombs = 0f;
            _rippleRest = 0f;
            _beam = 0f;
            _steps = 0f;
            _cocoon = 0f;
            _turn = 0;
            _onFire = false;
        }

        /// <summary>새 판을 시작한다.</summary>
        public void ResetRun()
        {
            Clear();
            _revived = false;
            _resonance = Current;
        }

        private void TickBiome(float deltaTime, bool moving)
        {
            switch (_resonance.Biome)
            {
                case BiomeKind.Grass:
                    GatherWind(deltaTime, moving);
                    break;
                case BiomeKind.Snow:
                    Chill(deltaTime);
                    break;
                case BiomeKind.Volcano:
                    DropBombs(deltaTime);
                    break;
                case BiomeKind.Lake:
                    Rain();
                    break;
                case BiomeKind.Desert:
                    Keep(ResonanceEffectKind.SandGuard, Pure ? PureGuards : 1);
                    break;
                case BiomeKind.Crystal:
                    BurnBeams(deltaTime);
                    break;
                case BiomeKind.Mushroom:
                    SpreadMycelium(deltaTime, moving);
                    break;
            }
        }

        private void Advance(ResonanceEffect effect, float deltaTime)
        {
            switch (effect.Kind)
            {
                case ResonanceEffectKind.Awaken:
                case ResonanceEffectKind.Gale:
                case ResonanceEffectKind.FrostAura:
                case ResonanceEffectKind.RainCloud:
                    effect.Position = _owner;
                    break;
                case ResonanceEffectKind.Whirlwind:
                    Spin(effect, deltaTime);
                    break;
                case ResonanceEffectKind.Wolf:
                    Leap(effect);
                    break;
                case ResonanceEffectKind.FrostBurst when effect.Damage > 0:
                    BurstFrost(effect);
                    break;
                case ResonanceEffectKind.Overload when effect.Damage > 0:
                    BurstOverload(effect);
                    break;
                case ResonanceEffectKind.LavaBomb when effect.Age >= effect.Life:
                    Land(effect);
                    break;
                case ResonanceEffectKind.Ripple:
                    Widen(effect);
                    break;
                case ResonanceEffectKind.SandGuard:
                    Guard(effect, deltaTime);
                    break;
                case ResonanceEffectKind.Mycelium:
                    Poison(effect, deltaTime);
                    break;
                case ResonanceEffectKind.Cocoon when effect.Age >= effect.Life:
                    Hatch(effect);
                    break;
            }

            effect.Done |= effect.Age >= effect.Life;
        }

        // 공명이 이어지는 동안 늘 있어야 하는 것의 수를 맞춘다.
        private void Keep(ResonanceEffectKind kind, int count, float radius = 0f)
        {
            for (int found = Count(kind); found < count; found++)
            {
                _incoming.Add(new ResonanceEffect(kind, _owner, float.PositiveInfinity) { Index = found, Radius = radius });
            }
        }

        private int Count(ResonanceEffectKind kind)
        {
            int count = 0;
            foreach (ResonanceEffect effect in _effects)
            {
                count += effect.Kind == kind && !effect.Done ? 1 : 0;
            }

            return count;
        }

        // 하나가 더 들어올 자리를 만든다. 넘치면 가장 오래된 것부터 사라진다.
        private void MakeRoom(ResonanceEffectKind kind, int limit)
        {
            for (int excess = Count(kind) - limit + 1; excess > 0; excess--)
            {
                _effects.Remove(_effects.Find(effect => effect.Kind == kind && !effect.Done));
            }
        }

        private void Show(ResonanceEffectKind kind, CombatVector at, CombatVector direction = default, float radius = 0f) =>
            _incoming.Add(new ResonanceEffect(kind, at, BurstSeconds) { Direction = direction, Radius = radius });

        // 둘레의 적을 한 번씩 친다. 목록이 도는 중에 다시 채워질 수 있어 옮겨 담고 돈다.
        private void StrikeAround(CombatVector at, float radius, int damage, Action<WeaponTarget> also = null, int except = -1)
        {
            Refresh();
            foreach (WeaponTarget target in _targets)
            {
                if (target.Id == except || !Reaches(target, at, radius))
                {
                    continue;
                }

                _field.StrikeByResonance(target, damage, at);
                if (!target.Brain.Health.IsDead)
                {
                    also?.Invoke(target);
                }
            }

            _field.StrikeOthersByResonance(at, radius, damage);
        }

        private static bool Reaches(WeaponTarget target, CombatVector at, float radius) =>
            !target.Brain.Health.IsDead && (target.Brain.Position - at).Length <= radius + target.Radius;

        private WeaponTarget? Nearest(CombatVector from, float range)
        {
            WeaponTarget? nearest = null;
            foreach (WeaponTarget target in _field.Targets)
            {
                float distance = (target.Brain.Position - from).Length;
                if (distance <= range)
                {
                    range = distance;
                    nearest = target;
                }
            }

            return nearest;
        }

        private void Refresh()
        {
            _targets.Clear();
            _targets.AddRange(_field.Targets);
        }

        private int Scaled(float scale) => Math.Max(1, (int)Math.Round(_field.AttackDamage * scale));

        private float Between(float low, float high) => low + ((high - low) * (float)_random.NextDouble());
    }
}
