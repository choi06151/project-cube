using System;
using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Inventory;
using CUBE.Loot;
using CUBE.Player;
using CUBE.World;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 플레이어 전투 한 판: 무기 장착·공격·투척, 누적 아이템 효과, 적 진행·타격, 피격, 줍기·상자.
    /// 탐험(<see cref="IntegratedCombatController"/>)과 전투 작업장(<see cref="CUBE.Workshop.CombatWorkshop"/>)이 같은 이 코드를 쓴다.
    /// 지형·날씨·보스처럼 장소에 딸린 것은 호출하는 쪽이 <see cref="ICombatSurroundings"/> 와 매개변수로 넘긴다.
    /// HUD 는 <c>CombatSession.Hud.cs</c>, 이벤트 기록은 <c>CombatSession.Log.cs</c> 에 있다.
    /// </summary>
    internal sealed partial class CombatSession
    {
        // PROVISIONAL(확정 아님): 기본 체력·전투 판정 프레임·반지름.
        private const int PlayerMaxHealth = PlayerStats.DefaultMaxHealth;
        private const int DeflectLastFrame = 3;
        private const float PlayerRadius = 0.35f;
        private const int PlayerId = 1;
        private const float PlayerFlashSeconds = 0.25f;
        private const float WindCurveStrength = 2.5f;

        /// <summary>공격 동작에서 실제로 타격이 일어나는 프레임.</summary>
        public const int StrikeFrame = 2;

        private readonly Transform _host;
        private readonly CombatSpriteSet _sprites;
        private readonly ICombatSurroundings _surroundings;
        private readonly MeleeStrike _strike = new();
        private readonly List<ProjectileView> _enemyShots = new();
        private readonly List<ProjectileView> _knockedShots = new();
        private readonly List<PlayerProjectileView> _playerShots = new();

        private float _playerFlash;
        private bool _wasSwinging;
        private Vector3 _worldAimDirection = Vector3.forward;

        public CombatSession(Transform host, CombatSpriteSet sprites, ICombatSurroundings surroundings = null)
        {
            _host = host;
            _sprites = sprites;
            _surroundings = surroundings;
            Effects = new ItemEffectEngine(Items);
            Enemies.ConfigureTextures(sprites.Shadow, sprites.ArrowHead, sprites.ArrowShaft, sprites.Seed);
        }

        public CollectedItems Items { get; } = new();

        public ItemEffectEngine Effects { get; }

        public WeaponSlot Weapon { get; } = new();

        public BiomeEnemyField Enemies { get; } = new();

        public WorldPickupField Pickups { get; } = new();

        public ChestField Chests { get; } = new();

        /// <summary>플레이어 체력. 첫 <see cref="ResetRun"/> 전에는 null 이다.</summary>
        public Health PlayerHealth { get; private set; }

        public DetailPlayer Player { get; private set; }

        public PlayerWeaponView WeaponView { get; private set; }

        /// <summary>날아가는 중인 플레이어 투척물·적 발사체 수.</summary>
        public int ShotCount => _playerShots.Count + _enemyShots.Count + _knockedShots.Count;

        /// <summary>새 판: 아이템·장비·체력·적·바닥 무기·상자·발사체·타이머를 모두 처음으로 돌린다.</summary>
        public void ResetRun()
        {
            ClearShots();
            Items.Clear();
            Effects.ResetRun();
            Enemies.ResetRun();
            Pickups.ResetRun();
            Chests.Clear();
            Weapon.Clear();
            PlayerHealth = new Health(PlayerMaxHealth);
            _strike.Update(false, 0, StrikeFrame);
            _wasSwinging = false;
            _playerFlash = 0f;
            ResetMessages();
            if (WeaponView != null)
            {
                WeaponView.Clear();
            }
        }

        /// <summary>플레이어 개체를 만들어 <paramref name="position"/> 에 세운다.</summary>
        public void CreatePlayer(Vector3 position, Texture2D sheet)
        {
            Player = new DetailPlayer(_host, sheet);
            Player.Reset(position);
            WeaponView = Player.Body.transform.parent.gameObject.AddComponent<PlayerWeaponView>();
            WeaponView.Configure(_sprites.BranchSwing, _sprites.SwingArc, sheet);
        }

        /// <summary>플레이어와 바닥에 놓인 것을 화면에서 치운다(아이템·장비·체력은 남는다).</summary>
        public void Leave()
        {
            ClearShots();
            Enemies.ClearFace();
            Pickups.ClearFace();
            Chests.Clear();
            _revealChest = null;
            if (Player != null)
            {
                Player.Dispose();
                Player = null;
            }

            WeaponView = null;
        }

        public void ClearShots()
        {
            ClearEnemyShots();
            for (int i = 0; i < _playerShots.Count; i++)
            {
                _playerShots[i].Destroy();
            }

            _playerShots.Clear();
        }

        /// <summary>적이 쏜 것(튕겨 낸 것 포함)만 지운다.</summary>
        public void ClearEnemyShots()
        {
            DestroyAll(_enemyShots);
            DestroyAll(_knockedShots);
        }

        // ── 한 프레임 ──

        /// <summary>안내 문구·피격 표시 시간을 줄인다.</summary>
        public void TickTimers(float deltaTime)
        {
            TickMessages(deltaTime);
            _playerFlash = Mathf.Max(0f, _playerFlash - deltaTime);
        }

        /// <summary>마우스 조준과, 이동으로 충전되는 아이템 효과를 반영한다.</summary>
        public void ApplyInput(PlayerInput input, Vector3 worldAimDirection, bool isWindStorm, float deltaTime)
        {
            if (worldAimDirection.sqrMagnitude > 0.0001f)
            {
                _worldAimDirection = worldAimDirection;
                Player.SetAimDirection(_worldAimDirection);
            }

            bool isMoving = Mathf.Abs(input.MoveX) > 0.01f || Mathf.Abs(input.MoveY) > 0.01f;
            int shieldBefore = Effects.ShieldLayers;
            float speedBefore = Effects.CurrentStats.MoveSpeed;
            Effects.TickMovement(deltaTime, isMoving, isWindStorm);
            float speed = Effects.CurrentStats.MoveSpeed;
            Player.MoveSpeedMultiplier = speed;
            LogMovementItems(isMoving, shieldBefore, speedBefore, speed);
        }

        /// <summary>플레이어 공격 동작을 보고 근접 타격이나 투척을 일으킨다.</summary>
        public void TickPlayerAttack(Camera camera, bool isWindStorm)
        {
            PlayerMotion motion = Player.Motion;
            bool swinging = !PlayerHealth.IsDead && motion.Action == PlayerAction.Attack;
            if (swinging && !_wasSwinging)
            {
                Weapon.BeginSwing();
            }

            _wasSwinging = swinging;
            if (!_strike.Update(swinging, motion.Frame, StrikeFrame))
            {
                return;
            }

            Vector3 position = Player.Position;
            CombatVector facing = AimOrFacingDirection(motion.Facing, camera);
            Weapon current = Weapon.Current;
            if (current.AttackKind == WeaponAttackKind.Throw)
            {
                Throw(position, facing, isWindStorm);
                return;
            }

            ResolveMelee(current, position, facing);
        }

        /// <summary>던진 무기를 진행하고 맞은 대상에 피해·효과를 준다.</summary>
        /// <param name="windDirection">바람 방향. 바람이 없으면 0.</param>
        public void TickPlayerShots(float deltaTime, Vector3 windDirection)
        {
            Vector3 owner = Player.Position;
            CombatVector ownerFlat = Flat(owner);
            CombatVector wind = Effects.UsesWindCurve() ? Flat(windDirection) * WindCurveStrength : default;
            for (int i = _playerShots.Count - 1; i >= 0; i--)
            {
                PlayerProjectileView view = _playerShots[i];
                PlayerProjectile projectile = view.Projectile;
                projectile.Tick(deltaTime, ownerFlat, wind);
                view.Sync(owner, deltaTime);
                if (projectile.Alive)
                {
                    ResolveProjectileHits(projectile, owner.y);
                }

                if (!projectile.Alive)
                {
                    FinishProjectile(projectile, owner.y);
                    view.Destroy();
                    _playerShots.RemoveAt(i);
                }
            }
        }

        /// <summary>적 발사체를 진행하고 쳐내기·엄폐·피격을 판정한다.</summary>
        public void TickEnemyShots(float deltaTime, Camera camera)
        {
            for (int i = _knockedShots.Count - 1; i >= 0; i--)
            {
                if (!_knockedShots[i].Fly(deltaTime))
                {
                    _knockedShots[i].Destroy();
                    _knockedShots.RemoveAt(i);
                }
            }

            CombatVector playerPosition = Flat(Player.Position);
            PlayerMotion motion = Player.Motion;
            bool deflecting = !PlayerHealth.IsDead && motion.Action == PlayerAction.Attack
                && motion.Frame >= StrikeFrame && motion.Frame <= DeflectLastFrame;
            CombatVector facing = AimOrFacingDirection(motion.Facing, camera);
            Weapon weapon = Weapon.Current;
            for (int i = _enemyShots.Count - 1; i >= 0; i--)
            {
                ProjectileView shot = _enemyShots[i];
                shot.Projectile.Tick(deltaTime);
                if (_surroundings != null && _surroundings.BlocksEnemyShot(shot.Projectile))
                {
                    shot.Destroy();
                    _enemyShots.RemoveAt(i);
                    continue;
                }

                if (deflecting && weapon.AttackKind == WeaponAttackKind.Melee
                    && shot.Projectile.TryDeflect(playerPosition, facing, weapon.Range, weapon.HalfAngleDegrees))
                {
                    LogDeflect(weapon);
                    WearWeapon();
                    shot.Knock(facing);
                    _knockedShots.Add(shot);
                    _enemyShots.RemoveAt(i);
                    continue;
                }

                if (!PlayerHealth.IsDead && shot.Projectile.TryHit(playerPosition, PlayerRadius))
                {
                    DamageFromAttacker(1, -1, default, "적 탄");
                }

                if (shot.Projectile.Expired)
                {
                    shot.Destroy();
                    _enemyShots.RemoveAt(i);
                }
                else
                {
                    shot.Render();
                }
            }
        }

        /// <summary>적의 움직임·공격을 진행하고 플레이어 피격을 판정한다.</summary>
        public void TickEnemies(float deltaTime, Camera camera)
        {
            CombatVector playerPosition = Flat(Player.Position);
            foreach (BiomeEnemyField.SpawnEntry entry in Enemies.Entries)
            {
                if (entry.Actor == null)
                {
                    continue;
                }

                EnemyActor enemy = entry.Actor;
                enemy.Brain.Tick(deltaTime, PlayerHealth.IsDead ? null : playerPosition);
                enemy.Brain.Confine(new CombatVector(entry.Ground.x, entry.Ground.z), BiomeEnemyField.DefaultConfineRadius);
                if (enemy.Brain.TryTakeShot(out Projectile shot))
                {
                    _enemyShots.Add(new ProjectileView(shot, enemy.ShotTexture, enemy.ShotShadowTexture, camera, entry.Ground.y));
                }

                if (!PlayerHealth.IsDead && enemy.Brain.TryHit(PlayerId, playerPosition, PlayerRadius))
                {
                    DamageFromAttacker(1, entry.CombatId, enemy.Brain.Position - playerPosition, entry.Label);
                }

                enemy.Present(deltaTime);
            }
        }

        /// <summary>플레이어 상태 표시(보호막·젖음·피격색)와 손에 쥔 무기를 그린다.</summary>
        public void PresentPlayer(Camera camera, bool isWet)
        {
            Player.SetStatusIndicators(Effects.ShieldLayers > 0, isWet);
            Player.Body.color = PlayerHealth.IsDead ? Color.gray
                : _playerFlash > 0f ? new Color(1f, 0.35f, 0.35f)
                : Player.GroundEffect.BurnPerSecond > 0f ? new Color(1f, 0.55f + (0.15f * Mathf.Sin(Time.time * 18f)), 0.4f)
                : Color.white;
            WeaponView.Render(Player.Motion, Player.Body, camera, Weapon.IsArmed && Weapon.Current.Id == "W002");
        }

        // ── 피해·회복 ──

        /// <summary>적 공격: 보호막·반격 효과를 거친 뒤 남은 피해를 준다. <paramref name="attackerId"/> 는 모르면 -1.</summary>
        public void DamageFromAttacker(int amount, int attackerId, CombatVector toAttacker, string source)
        {
            int shieldBefore = Effects.ShieldLayers;
            DamageMitigationResult mitigation = Effects.BeforePlayerDamaged(amount, attackerId, toAttacker);
            if (mitigation.AbsorbedByShield)
            {
                ShowBanner("보호막으로 피해 흡수!");
                LogShieldAbsorb(source, amount, shieldBefore);
                return;
            }

            if (mitigation.SpawnRetaliationShard && mitigation.RetaliationDirection.Length > 0.01f)
            {
                var shard = new PlayerProjectile(
                    WeaponCatalog.ById("W001"),
                    Flat(Player.Position),
                    mitigation.RetaliationDirection,
                    damage: 1,
                    isShard: true,
                    overrideRange: 3.5f,
                    overrideSpeed: 10f);
                AddPlayerShot(shard, Player.Position.y);
                LogItem("021", $"{source}에게 피격", "공격자 쪽으로 파편 1발");
            }

            DamageDirect(mitigation.FinalDamage, source);
        }

        /// <summary>효과를 거치지 않는 피해(낙하·화상·낙뢰).</summary>
        public void DamageDirect(int amount, string source)
        {
            int before = PlayerHealth.Current;
            if (!PlayerHealth.TryDamage(amount))
            {
                return;
            }

            _playerFlash = PlayerFlashSeconds;
            LogPlayerDamage(source, before);
            if (PlayerHealth.IsDead)
            {
                Player.Enabled = false;
            }
        }

        /// <summary>착지 피해에 낙하 경감 효과를 적용해 준다.</summary>
        public void ApplyFall(int rawDamage)
        {
            if (rawDamage <= 0)
            {
                return;
            }

            int damage = Effects.AdjustFallDamage(rawDamage);
            if (damage != rawDamage)
            {
                LogItem("106", "강한 착지", $"낙하 피해 {rawDamage} → {damage}");
            }

            DamageDirect(damage, "낙하");
        }

        /// <summary>체력을 가득 채우고 쓰러졌으면 일으킨다. 작업장 전용이며 본게임에는 부활이 없다.</summary>
        public void RestoreHealth()
        {
            int before = PlayerHealth.Current;
            PlayerHealth = new Health(PlayerMaxHealth);
            Player.Enabled = true;
            Log(CombatEventKind.Workshop, $"체력 회복 {before} → {PlayerHealth.Current}");
        }

        /// <summary>낙뢰처럼 장소가 적에게 주는 피해.</summary>
        public void DamageEnemiesAround(CombatVector center, float radius, int damage, string source)
        {
            foreach (BiomeEnemyField.SpawnEntry entry in Enemies.Entries)
            {
                if (!IsAlive(entry) || (entry.Actor.Brain.Position - center).Length > radius + entry.Actor.BodyRadius)
                {
                    continue;
                }

                EnemySnapshot before = Snapshot(entry);
                if (entry.Actor.Brain.TakeDamage(damage, center))
                {
                    LogHit(source, entry, before);
                    Enemies.NotifyDamaged(entry);
                }
            }
        }

        // ── 줍기·장착·상자 ──

        /// <summary>손이 닿는 바닥 무기를 줍는다. 들고 있던 무기는 발밑에 떨어진다.</summary>
        public bool TryPickUpReachable()
        {
            WorldPickupField.PickupEntry entry = Pickups.Reachable;
            if (entry == null)
            {
                return false;
            }

            Vector3 delta = entry.Ground - Player.Position;
            delta.y = 0f;
            if (!Weapon.TryPickUp(entry.Weapon, delta.magnitude, entry.Durability, out Weapon dropped, out int droppedDurability))
            {
                return false;
            }

            Pickups.MarkTaken(entry);
            if (dropped != null)
            {
                Pickups.DropWeapon(dropped, droppedDurability, Player.Position);
            }

            ShowBanner($"{entry.Weapon.DisplayName} 장착");
            LogEquipped("주워 장착", dropped);
            return true;
        }

        /// <summary>바닥을 거치지 않고 바로 든다. 들고 있던 무기는 사라진다. 작업장의 공격감 비교용이다.</summary>
        public void EquipNow(Weapon weapon)
        {
            if (weapon == null || weapon == CUBE.Combat.Weapon.BareHands)
            {
                Weapon.Clear();
            }
            else
            {
                Weapon.TryPickUp(weapon, 0f, -1, out _, out _);
            }

            LogEquipped("즉시 장착", null);
        }

        /// <summary>손이 닿는 상자를 연다.</summary>
        public bool TryOpenReachableChest()
        {
            ChestField.Entry entry = Chests.Reachable;
            if (entry == null)
            {
                return false;
            }

            ChestOpenResult result = Chests.OpenerOf(entry).Open(entry.Spot.Id, entry.Spot.BiomeId);
            if (result.Status == ChestOpenStatus.AlreadyOpened)
            {
                return false;
            }

            LogAcquired("보물상자", result);
            Reveal(entry.Actor, result.Item);
            return true;
        }

        /// <summary>상자를 화면에 놓지 않고 같은 획득 절차(<see cref="ChestOpener"/>)로 아이템을 얻는다.</summary>
        public ChestOpenResult Acquire(ChestOpener opener, string chestId, string biomeId, string source)
        {
            ChestOpenResult result = opener.Open(chestId, biomeId);
            LogAcquired(source, result);
            return result;
        }

        // ── 공격 판정 ──

        private void Throw(Vector3 position, CombatVector facing, bool isWindStorm)
        {
            if (!Weapon.TryConsumeThrow(out Weapon thrown, out int generation))
            {
                return;
            }

            var projectile = new PlayerProjectile(
                thrown,
                Flat(position),
                facing,
                thrown.Damage + Effects.CurrentStats.AttackPower,
                Effects.ExtraThrowBounces(),
                Effects.ExtraThrowPierces() + InnatePierces(thrown),
                generation);
            AddPlayerShot(projectile, position.y);
            LogThrow(thrown, isWindStorm);
        }

        private void ResolveMelee(Weapon weapon, Vector3 worldOrigin, CombatVector facing)
        {
            CombatVector origin = Flat(worldOrigin);

            // 공격력 보너스는 여기서 한 번만 더한다(HUD 의 공격력 표시와 같은 값).
            int damage = weapon.Damage + Effects.CurrentStats.AttackPower;
            bool landed = false;
            if (_surroundings == null || !_surroundings.ReplacesFieldEnemies)
            {
                foreach (BiomeEnemyField.SpawnEntry entry in Enemies.Entries)
                {
                    if (IsAlive(entry) && MeleeStrike.InArc(
                        origin, facing, weapon.Range, weapon.HalfAngleDegrees, entry.Actor.Brain.Position, entry.Actor.BodyRadius))
                    {
                        landed |= StrikeEnemy(weapon, entry, damage, origin, facing);
                    }
                }
            }

            if (_surroundings != null && _surroundings.TryStrikeMelee(worldOrigin, origin, facing, weapon, damage))
            {
                landed = true;
            }

            if (landed)
            {
                WearWeapon();
            }
        }

        private bool StrikeEnemy(Weapon weapon, BiomeEnemyField.SpawnEntry entry, int damage, CombatVector origin, CombatVector facing)
        {
            EnemyBrain brain = entry.Actor.Brain;
            EnemySnapshot before = Snapshot(entry);
            MeleeItemBonus bonus = Effects.EvaluateMeleeHit(brain.Status.IsStaggered, entry.CombatId);
            if (!brain.TakeDamage(damage, origin))
            {
                return false;
            }

            ApplyMeleeEffects(weapon, bonus, brain, origin, facing);
            LogHit(weapon.DisplayName, entry, before);
            Enemies.NotifyDamaged(entry);
            int healthBefore = PlayerHealth.Current;
            if (bonus.HealAmount > 0)
            {
                PlayerHealth.TryHeal(bonus.HealAmount);
            }

            LogMeleeItems(entry, bonus, healthBefore);
            return true;
        }

        private static void ApplyMeleeEffects(Weapon weapon, MeleeItemBonus bonus, EnemyBrain brain, CombatVector origin, CombatVector facing)
        {
            CombatVector away = (brain.Position - origin).Normalized;
            if (away.Length < 0.01f)
            {
                away = facing;
            }

            switch (weapon.EffectKind)
            {
                case WeaponEffectKind.Knockback:
                    brain.ApplyPush(away * weapon.EffectStrength);
                    break;
                case WeaponEffectKind.SidePush:
                    brain.ApplyPush(new CombatVector(-facing.Z, facing.X) * weapon.EffectStrength);
                    break;
                case WeaponEffectKind.Pull:
                    brain.ApplyPush(away * (-weapon.EffectStrength));
                    break;
                case WeaponEffectKind.Stagger:
                case WeaponEffectKind.RippleStagger:
                    brain.Status.ApplyStagger(weapon.EffectStrength);
                    break;
                case WeaponEffectKind.Root:
                    brain.Status.ApplyRoot(weapon.EffectStrength);
                    break;
                case WeaponEffectKind.RippleSlow:
                    brain.Status.ApplySlow(weapon.EffectStrength);
                    break;
            }

            if (bonus.ExtraKnockback > 0f)
            {
                brain.ApplyPush(away * bonus.ExtraKnockback);
            }

            if (bonus.RootSeconds > 0f)
            {
                brain.Status.ApplyRoot(bonus.RootSeconds);
            }
        }

        private void ResolveProjectileHits(PlayerProjectile projectile, float groundY)
        {
            if (_surroundings == null || !_surroundings.ReplacesFieldEnemies)
            {
                foreach (BiomeEnemyField.SpawnEntry entry in Enemies.Entries)
                {
                    if (!IsAlive(entry))
                    {
                        continue;
                    }

                    float distance = (entry.Actor.Brain.Position - projectile.Position).Length;
                    if (distance > entry.Actor.BodyRadius + projectile.Radius || !projectile.TryRegisterTargetHit(entry.CombatId))
                    {
                        continue;
                    }

                    StrikeEnemyWithProjectile(projectile, entry);
                    if (!projectile.Alive)
                    {
                        return;
                    }
                }
            }

            _surroundings?.StrikeProjectile(projectile, groundY);
        }

        private void StrikeEnemyWithProjectile(PlayerProjectile projectile, BiomeEnemyField.SpawnEntry entry)
        {
            EnemyBrain brain = entry.Actor.Brain;
            EnemySnapshot before = Snapshot(entry);
            if (!brain.TakeDamage(projectile.Damage, projectile.Position))
            {
                return;
            }

            switch (projectile.Weapon.EffectKind)
            {
                case WeaponEffectKind.Slow:
                    brain.Status.ApplySlow(projectile.Weapon.EffectStrength);
                    break;
                case WeaponEffectKind.WetSplash:
                    brain.Status.ApplyWet(projectile.Weapon.EffectStrength);
                    break;
                case WeaponEffectKind.Root:
                    brain.Status.ApplyRoot(projectile.Weapon.EffectStrength);
                    break;
            }

            LogHit(projectile.IsShard ? "파편" : projectile.Weapon.DisplayName, entry, before);
            LogProjectileItems(projectile, entry);
            Enemies.NotifyDamaged(entry);
        }

        private void FinishProjectile(PlayerProjectile projectile, float groundY)
        {
            if (projectile.ReturnedToOwner)
            {
                Weapon.CompleteReturn(projectile.ThrowGeneration);
            }

            if (projectile.IsShard)
            {
                return;
            }

            WeaponEffectKind kind = projectile.Weapon.EffectKind;
            if (kind == WeaponEffectKind.WetSplash)
            {
                SplashWet(projectile);
            }

            bool weaponShards = kind == WeaponEffectKind.RicochetShards || kind == WeaponEffectKind.Shards;
            if (!weaponShards && Effects.ThrowImpactShardCount() <= 0)
            {
                return;
            }

            SpawnShards(projectile.Weapon, projectile.Position, groundY);
            if (!weaponShards)
            {
                LogItem("002", $"{projectile.Weapon.DisplayName} 착탄", "파편 3발 방사");
            }
        }

        private void SplashWet(PlayerProjectile projectile)
        {
            int count = 0;
            foreach (BiomeEnemyField.SpawnEntry entry in Enemies.Entries)
            {
                if (IsAlive(entry) && (entry.Actor.Brain.Position - projectile.Position).Length <= projectile.Weapon.EffectRadius)
                {
                    entry.Actor.Brain.Status.ApplyWet(projectile.Weapon.EffectStrength);
                    count++;
                }
            }

            LogSplash(projectile.Weapon, count);
        }

        private void SpawnShards(Weapon source, CombatVector origin, float groundY)
        {
            for (int k = 0; k < 3; k++)
            {
                float radians = k * (Mathf.PI * 2f / 3f);
                var shard = new PlayerProjectile(
                    source,
                    origin,
                    new CombatVector(Mathf.Cos(radians), Mathf.Sin(radians)),
                    damage: 1,
                    isShard: true,
                    overrideRange: 2.8f,
                    overrideSpeed: 9f);
                AddPlayerShot(shard, groundY);
            }
        }

        private void AddPlayerShot(PlayerProjectile projectile, float groundY)
        {
            _playerShots.Add(new PlayerProjectileView(projectile, _host, groundY));
        }

        private void WearWeapon()
        {
            Weapon worn = Weapon.Current;
            if (Weapon.RegisterHit())
            {
                ShowBroken();
                WeaponView.Break();
                LogBroken(worn);
            }
        }

        private CombatVector AimOrFacingDirection(PlayerFacing facing, Camera camera)
        {
            CombatVector aim = Flat(_worldAimDirection);
            return aim.Length > 0.01f ? aim.Normalized : FacingDirection(facing, camera);
        }

        private static CombatVector FacingDirection(PlayerFacing facing, Camera camera)
        {
            CombatVector right = Flat(ViewBasis.Right(camera));
            CombatVector up = Flat(ViewBasis.Up(camera));
            return facing switch
            {
                PlayerFacing.East => right,
                PlayerFacing.West => right * -1f,
                PlayerFacing.North => up,
                _ => up * -1f,
            };
        }

        private static int InnatePierces(Weapon weapon) => weapon.EffectKind == WeaponEffectKind.Pierce ? 2 : 0;

        private static bool IsAlive(BiomeEnemyField.SpawnEntry entry) => entry.Actor != null && !entry.Actor.Brain.Health.IsDead;

        private static CombatVector Flat(Vector3 world) => new(world.x, world.z);

        private static void DestroyAll(List<ProjectileView> shots)
        {
            for (int i = 0; i < shots.Count; i++)
            {
                shots[i].Destroy();
            }

            shots.Clear();
        }
    }
}
