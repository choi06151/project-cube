using System;
using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Inventory;
using CUBE.Loot;
using CUBE.Player;
using CUBE.Relics;
using CUBE.World;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 플레이어 전투 한 판: 무기 장착·공격·투척, 누적 아이템 효과, 적 진행·타격, 피격, 줍기·상자.
    /// 탐험(<see cref="IntegratedCombatController"/>)과 전투 작업장(<see cref="CUBE.Workshop.CombatWorkshop"/>)이 같은 이 코드를 쓴다.
    /// 지형·날씨·보스처럼 장소에 딸린 것은 호출하는 쪽이 <see cref="ICombatSurroundings"/> 와 매개변수로 넘긴다.
    /// 무기 고유 공격의 이음매는 <c>CombatSession.Arts.cs</c>, HUD 는 <c>CombatSession.Hud.cs</c>, 이벤트 기록은 <c>CombatSession.Log.cs</c> 에 있다.
    /// </summary>
    internal sealed partial class CombatSession
    {
        // PROVISIONAL(확정 아님): 기본 체력·전투 판정 프레임·반지름.
        private const int PlayerMaxHealth = PlayerStats.DefaultMaxHealth;
        private const int DeflectLastFrame = 3;
        private const float PlayerRadius = 0.35f;
        private const float WallContact = 0.001f;
        private const int PlayerId = 1;
        private const float PlayerFlashSeconds = 0.25f;

        // 맞은 순간 이만큼은 하얗게, 나머지는 붉게 보인다.
        private const float PlayerWhiteSeconds = 0.07f;
        private static readonly Color PlayerHurtTint = new(1f, 0.12f, 0.1f, 0.25f);
        private const float WindCurveStrength = 2.5f;

        /// <summary>공격 동작에서 실제로 타격이 일어나는 프레임.</summary>
        public const int StrikeFrame = 2;

        private readonly Transform _host;
        private readonly CombatSpriteSet _sprites;
        private readonly ICombatSurroundings _surroundings;
        private readonly MeleeStrike _strike = new();
        private readonly HitFeel _feel = new();
        private readonly List<ProjectileView> _enemyShots = new();
        private readonly List<ProjectileView> _knockedShots = new();
        private readonly List<PlayerProjectileView> _playerShots = new();

        private static readonly int HeroFlashId = Shader.PropertyToID("_CubeHeroFlash");

        private float _playerFlash;
        private Vector3 _worldAimDirection = Vector3.forward;
        private CombatVector _bodyForward = new(0f, -1f);

        public CombatSession(Transform host, CombatSpriteSet sprites, ICombatSurroundings surroundings = null)
        {
            _host = host;
            _sprites = sprites;
            _surroundings = surroundings;
            Effects = new ItemEffectEngine(Items);
            _arts = new WeaponArts(this);
            _zoneView = new WeaponZoneView(host, GroundAt);
            _reactions = new ItemArts(this, Items);
            _reactionView = new WeaponZoneView(host, GroundAt);
            _relics = new RelicArts(this, Items, Environment.TickCount);
            _resonance = new CUBE.Resonance.ResonanceArts(this, Core, Environment.TickCount);
            Enemies.ConfigureTextures(sprites.Shadow, sprites.ArrowHead, sprites.ArrowShaft, sprites.Seed);
            Enemies.Defeated += OnEnemyDefeated;

            // 무기 그림이 이 판의 진화·각성 단계를 따른다(세션은 한 장면에 하나).
            WeaponVisualCatalog.StageLookup = id => WeaponEvolution.StageOf(id, Items, Progress.Of(id));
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

        public PlayerCoreView CoreView { get; private set; }

        /// <summary>삼면 코어에 끼운 파츠. 새 판은 비어 있고, 큐브 화면에 다녀와도 남는다.</summary>
        public TriCore Core { get; } = new();

        /// <summary>날아가는 중인 플레이어 투척물·적 발사체 수.</summary>
        public int ShotCount => _playerShots.Count + _enemyShots.Count + _knockedShots.Count;

        /// <summary>새 판: 아이템·장비·체력·적·바닥 무기·상자·발사체·타이머를 모두 처음으로 돌린다.</summary>
        public void ResetRun()
        {
            ResetCharge();
            ClearShots();
            Items.Clear();
            ResetProgress();
            ResetGrowth(System.Environment.TickCount);
            Effects.ResetRun();
            _reactions.ResetRun();
            Enemies.ResetRun();
            Pickups.ResetRun();
            Chests.Clear();
            Weapon.Clear();
            Core.Clear();
            _resonance.ResetRun();
            _knownResonance = default;
            _skillCooldown.Reset();
            ShowCoreParts();
            SetTravelerSword(false);
            PlayerHealth = new Health(PlayerMaxHealth);
            _strike.Update(false, 0, StrikeFrame);
            _playerFlash = 0f;
            _feel.Clear();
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
            WeaponView.Configure(_sprites.SwingArc, sheet);
            CoreView = Player.Body.transform.parent.gameObject.AddComponent<PlayerCoreView>();
            ShowCoreParts();
            Pickups.SwordIcon = TravelerSwordIcon;
            if (_travelerKept)
            {
                SetTravelerSword(true);
            }
        }

        private void ShowCoreParts()
        {
            if (CoreView != null)
            {
                CoreView.SetFaces(Ramp(TriCoreFace.Mobility), Ramp(TriCoreFace.Skill), Ramp(TriCoreFace.Fate));
            }

            if (Player != null)
            {
                Player.AirJumps = Core.AirJumps;
            }
        }

        // CoreRamp 의 군계 순서는 BiomeKind 와 같다.
        private CoreRamp Ramp(TriCoreFace face) => Core[face] is { } biome ? (CoreRamp)(int)biome : CoreRamp.Empty;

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

            _zoneView.Clear();
            _reactionView.Clear();
            ForgetMotions();
            WeaponView = null;
            CoreView = null;
            _relicView = null;
            _resonanceView = null;
            _clones.Clear();
            _skillRing = null;
            ClearCoreFate();
            ClearCoreMobility();
        }

        /// <summary>날아가는 것과, 무기가 땅·적에게 남긴 것을 모두 지운다.</summary>
        public void ClearShots()
        {
            _arts.Clear();
            _reactions.Clear();
            _relics.Clear();
            _resonance.Clear();
            _hits.Clear();
            ClearEnemyShots();
            ClearCoreSkill();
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
            TickCoreSkill(deltaTime);
            _playerFlash = Mathf.Max(0f, _playerFlash - deltaTime);
        }

        /// <summary>때리거나 맞은 순간에는 전투 시간을 잠깐 멈춘다. 이번 프레임 전투에 흘려보낼 시간을 돌려준다.</summary>
        public float AdvanceFeel(float deltaTime) => _feel.Advance(deltaTime);

        /// <summary>카메라 자리를 정한 뒤에 불러 흔들림을 더한다. 카메라는 매 프레임 새로 놓이므로 되돌릴 필요가 없다.</summary>
        public void ShakeCamera(Camera camera)
        {
            ActiveMotion?.ApplyCamera(camera);
            if (_feel.Shake == 0f || Player == null)
            {
                return;
            }

            Transform view = camera.transform;
            var world = new Vector3(_feel.ShakeDirection.X, 0f, _feel.ShakeDirection.Z);
            var screen = new Vector2(Vector3.Dot(world, view.right), Vector3.Dot(world, view.up));
            screen = screen.sqrMagnitude > 0.0001f ? screen.normalized : Vector2.right;
            float distance = Vector3.Dot(Player.Position - view.position, view.forward);
            float halfHeight = camera.orthographic
                ? camera.orthographicSize
                : distance * Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            view.position += ((view.right * screen.x) + (view.up * screen.y)) * (_feel.Shake * halfHeight);
        }

        /// <summary>플레이어가 젖었는지와 비를 맞고 있는지를 알린다. 젖음이 조건인 아이템과 물방울 표시가 쓴다.</summary>
        public void SetWeather(bool isWet, bool isRaining)
        {
            _isWet = isWet;
            _isRaining = isRaining;
        }

        /// <summary>마우스 조준과, 이동으로 충전되는 아이템 효과를 반영한다.</summary>
        public void ApplyInput(PlayerInput input, Vector3 worldAimDirection, bool isWindStorm, float deltaTime)
        {
            if (worldAimDirection.sqrMagnitude > 0.0001f)
            {
                _worldAimDirection = worldAimDirection;
            }

            bool isMoving = Mathf.Abs(input.MoveX) > 0.01f || Mathf.Abs(input.MoveY) > 0.01f;
            _isMoving = isMoving;
            int shieldBefore = Effects.ShieldLayers;
            float speedBefore = Effects.CurrentStats.MoveSpeed;
            Effects.TickMovement(deltaTime, isMoving, isWindStorm);
            float speed = Effects.CurrentStats.MoveSpeed;
            Player.MoveSpeedMultiplier = speed + GrowthBonus(Weapon.Current, ItemStat.MoveSpeed);
            Player.Motion.AttackSpeed = (Effects.CurrentStats.AttackSpeed + GrowthBonus(Weapon.Current, ItemStat.AttackSpeed)) * _resonance.Tempo;
            LogMovementItems(isMoving, shieldBefore, speedBefore, speed);
            TickCoreMobility(input, deltaTime);
        }

        /// <summary>플레이어 공격 동작을 보고 근접 타격이나 투척을 일으킨다.</summary>
        public void TickPlayerAttack(Camera camera, bool isWindStorm)
        {
            TickUmbrella();
            PlayerMotion motion = Player.Motion;
            bool swinging = !PlayerHealth.IsDead && motion.Action == PlayerAction.Attack;
            if (!_strike.Update(swinging, motion.Frame, StrikeFrame))
            {
                return;
            }

            Vector3 position = Player.Position;
            CombatVector facing = AimOrFacingDirection(motion.Facing, camera);
            Weapon current = Weapon.Current;

            // 공격력 보너스는 여기서 한 번만 더한다(HUD 의 공격력 표시와 같은 값).
            int damage = Mathf.RoundToInt((StagedDamage(current) + Effects.CurrentStats.AttackPower + FateAttackBonus()) * _resonance.DamageScale);
            _resonance.Attacked(facing);
            if (current.AttackKind == WeaponAttackKind.Melee && WeaponArts.Glides(current) && Player.IsAirborne)
            {
                // 우산버섯 창: 공중에서 공격하면 갓을 접고 내리꽂는다. 땅에 닿을 때 터진다(TickUmbrella).
                StartPlunge(current, damage);
            }
            else if (current.AttackKind == WeaponAttackKind.Melee)
            {
                SwingMelee(current, Flat(position), facing, damage);
            }
            else if (_arts.TryRecall(current, Flat(position), damage))
            {
                // 꽂아 둔 회수형 무기(바다를 부르는 닻)는 거두면 손으로 돌아온다. 회수형이 아니면 아무 일도 없다.
                Weapon.CompleteReturn(Weapon.ThrowGeneration);
            }
            else
            {
                Throw(position, facing, isWindStorm);
            }

            FlushHits();
        }

        /// <summary>던진 무기를 진행하고 맞은 대상에 피해·효과를 준다.</summary>
        /// <param name="windDirection">바람 방향. 바람이 없으면 0.</param>
        public void TickPlayerShots(float deltaTime, Vector3 windDirection, Camera camera)
        {
            Vector3 owner = Player.Position;
            CombatVector ownerFlat = Flat(owner);
            CombatVector wind = Effects.UsesWindCurve() ? Flat(windDirection) * WindCurveStrength : default;
            for (int i = _playerShots.Count - 1; i >= 0; i--)
            {
                PlayerProjectileView view = _playerShots[i];
                PlayerProjectile projectile = view.Projectile;
                CombatVector from = projectile.Position;
                int bounces = projectile.BouncesUsed;
                projectile.Tick(deltaTime, ownerFlat, wind);
                _arts.TrackShot(projectile, from, ownerFlat);
                if (projectile.BouncesUsed > bounces && !projectile.IsShard)
                {
                    LogBounce(projectile);
                    _reactions.ShotBounced(projectile);
                }

                view.Sync(owner, GroundAt(projectile.Position), camera, deltaTime);
                if (projectile.Alive)
                {
                    ResolveProjectileHits(projectile, owner.y);
                    SplitThroughStakes(projectile);
                }

                if (!projectile.Alive)
                {
                    FinishProjectile(projectile);
                    view.Destroy();
                    _playerShots.RemoveAt(i);
                }
            }

            _arts.Tick(deltaTime, ownerFlat);
            _reactions.Sense(deltaTime, ownerFlat, _isMoving, _isWet, _isRaining);
            _reactions.Tick(deltaTime, ownerFlat);
            _relics.Tick(deltaTime, ownerFlat, Flat(_worldAimDirection));
            bool moving = _isMoving || Player.Motion.Action >= PlayerAction.DashStart;
            _resonance.Tick(deltaTime, ownerFlat, Flat(_worldAimDirection), moving, Player.GroundEffect.BurnPerSecond > 0f);
            FlushHits();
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
            Weapon weapon = Weapon.Current;
            bool deflecting = !PlayerHealth.IsDead && !_arts.IsPlanted(weapon) && motion.Action == PlayerAction.Attack
                && motion.Frame >= StrikeFrame && motion.Frame <= DeflectLastFrame;
            CombatVector facing = AimOrFacingDirection(motion.Facing, camera);
            float guard = PlayerHealth.IsDead || HeldWeapon() != weapon ? 0f : WeaponArts.MirrorGuardRadius(weapon, StageOfWeapon(weapon));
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

                // 거울 성채(각성 거울 방패): 휘두르지 않아도 몸 둘레의 탄을 모두 되돌린다.
                if (guard > 0f && (shot.Projectile.Position - playerPosition).Length <= guard)
                {
                    LogDeflect(weapon);
                    _enemyShots.RemoveAt(i);
                    ReflectShot(shot, weapon, shot.Projectile.Direction * -1f);
                    continue;
                }

                if (deflecting && weapon.AttackKind == WeaponAttackKind.Melee
                    && shot.Projectile.TryDeflect(playerPosition, facing, weapon.Range, weapon.HalfAngleDegrees))
                {
                    LogDeflect(weapon);
                    _enemyShots.RemoveAt(i);
                    if (WeaponArts.Reflects(weapon, StageOfWeapon(weapon)))
                    {
                        ReflectShot(shot, weapon, facing);
                        continue;
                    }

                    if (_reactions.TryReflect())
                    {
                        ReflectShot(shot, weapon, shot.Projectile.Direction * -1f);
                        continue;
                    }

                    shot.Knock(facing);
                    _knockedShots.Add(shot);
                    continue;
                }

                if (!PlayerHealth.IsDead && shot.Projectile.TryHit(playerPosition, PlayerRadius))
                {
                    DamageFromAttacker(1, -1, default, "적 탄", shot.Projectile.Direction);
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

        // 환각에 빠진 적이 노릴 가장 가까운 다른 적. 매 프레임 할당하지 않도록 목록을 다시 쓴다.
        private CombatVector? InfightTargetFor(BiomeEnemyField.SpawnEntry self)
        {
            _infightBuffer.Clear();
            foreach (BiomeEnemyField.SpawnEntry other in Enemies.Entries)
            {
                if (IsAlive(other))
                {
                    _infightBuffer.Add((other.CombatId, other.Actor.Brain.Position));
                }
            }

            return EnemyInfighting.TargetFor(self.CombatId, self.Actor.Brain.Position, _infightBuffer, InfightRange);
        }

        // 환각에 빠진 적의 공격은 플레이어 대신 닿은 다른 적을 친다. 그 처치는 플레이어 몫이다.
        private void StrikeFellowEnemies(BiomeEnemyField.SpawnEntry attacker)
        {
            EnemyBrain brain = attacker.Actor.Brain;
            foreach (BiomeEnemyField.SpawnEntry other in Enemies.Entries)
            {
                if (other == attacker || !IsAlive(other)
                    || !brain.TryHit(other.CombatId, other.Actor.Brain.Position, other.Actor.BodyRadius))
                {
                    continue;
                }

                other.Actor.Brain.TakeDamage(brain.Stats.Damage, brain.Position);
                Enemies.NotifyDamaged(other);
            }
        }

        /// <summary>적의 움직임·공격을 진행하고 플레이어 피격을 판정한다.</summary>
        public void TickEnemies(float deltaTime, Camera camera)
        {
            SeparateEnemies();
            CombatVector playerPosition = Flat(Player.Position);
            foreach (BiomeEnemyField.SpawnEntry entry in Enemies.Entries)
            {
                if (entry.Actor == null)
                {
                    continue;
                }

                EnemyActor enemy = entry.Actor;
                if (entry.Fleeing)
                {
                    // 모닥불 점화: 공격하지 않고 구역 밖, 화면 밖까지 곧장 뛴다.
                    enemy.Brain.RunToward(new CombatVector(entry.FleeTarget.x, entry.FleeTarget.z), FleeSpeed, deltaTime);
                    enemy.Present(deltaTime);
                    continue;
                }

                // 미끼가 들리는 적은 플레이어 대신 그쪽으로 몰려가 헛치게 된다.
                bool dreaming = enemy.Brain.Status.IsHallucinating;
                CombatVector? target = dreaming ? InfightTargetFor(entry)
                    : PlayerHealth.IsDead ? null : LureFor(enemy.Brain.Position) ?? (_resonance.IsHidden ? null : playerPosition);
                CombatVector before = enemy.Brain.Position;
                int healthBefore = enemy.Brain.Health.Current;
                enemy.Brain.Tick(deltaTime, target);
                if (enemy.Brain.Health.Current < healthBefore)
                {
                    // 화상처럼 무기 타격 없이 줄어든 체력도 체력 막대와 처치 목록에 알린다.
                    Enemies.NotifyDamaged(entry);
                }
                enemy.Brain.Confine(new CombatVector(entry.Ground.x, entry.Ground.z), BiomeEnemyField.DefaultConfineRadius);
                StopAtWalls(enemy, before);
                while (enemy.Brain.TryTakeShot(out Projectile shot))
                {
                    _enemyShots.Add(new ProjectileView(shot, enemy.ShotTexture, enemy.ShotShadowTexture, camera, entry.Ground.y));
                }

                // 벽 검사는 지형을 여러 번 읽으므로 방금 공격이 지나간 적만 한다.
                if (dreaming)
                {
                    StrikeFellowEnemies(entry);
                    enemy.Present(deltaTime);
                    continue;
                }

                bool walledOff = enemy.Brain.IsStriking && _arts.IsWalledOff(enemy.Brain.Position, playerPosition);
                if (!PlayerHealth.IsDead && !walledOff && enemy.Brain.TryHit(PlayerId, playerPosition, PlayerRadius))
                {
                    CombatVector toAttacker = enemy.Brain.Position - playerPosition;
                    DamageFromAttacker(enemy.Brain.Stats.Damage, entry.CombatId, toAttacker, entry.Label, toAttacker * -1f);
                }

                enemy.Present(deltaTime);
            }
        }

        private void StopAtWalls(EnemyActor enemy, CombatVector before)
        {
            if (_surroundings == null || enemy.Brain.Health.IsDead)
            {
                return;
            }

            CombatVector wanted = enemy.Brain.Position;
            CombatVector reached = _surroundings.StopAtWalls(before, wanted, enemy.BodyRadius);
            if ((reached - wanted).Length > WallContact)
            {
                enemy.Brain.StopAtWall(reached);
            }
        }

        /// <summary>플레이어 상태 표시(보호막·젖음·피격색)와 손에 쥔 무기를 그린다.</summary>
        public void PresentPlayer(Camera camera)
        {
            Player.SetStatusIndicators(Effects.ShieldLayers > 0 || _reactions.HasBackShield, _isWet);
            Color flash = PlayerHealth.IsDead || _playerFlash <= 0f ? Color.clear
                : _playerFlash > PlayerFlashSeconds - PlayerWhiteSeconds ? HitFlashMaterial.White
                : PlayerHurtTint;
            Player.Body.color = PlayerHealth.IsDead ? Color.gray
                : _resonance.IsHidden ? HiddenTint
                : Player.GroundEffect.BurnPerSecond > 0f ? new Color(1f, 0.55f + (0.15f * Mathf.Sin(Time.time * 18f)), 0.4f)
                : Color.white;

            // 색 곱하기로는 하얗게 못 만들고 붉은색도 어두워져서 물들일 색을 따로 넘긴다. 전역 값은 재질과 달리 자동 변환되지 않아 선형으로 바꿔 준다.
            Shader.SetGlobalVector(HeroFlashId, flash.linear);
            _bodyForward = FacingDirection(Player.Motion.Facing, camera).Normalized;
            SyncMotion();
            WeaponView.SetFlash(flash);
            WeaponView.Render(Player.Motion, Player.Body, camera, HoldsMotionWeapon ? null : HeldWeapon());
            ActiveMotion?.ReactCore();

            CoreView.Render(Player.Motion, Player.Body, camera, Player.Position, Player.Up);
            PresentResonance(camera);
            PresentRelics(camera);
            ActiveMotion?.Present(camera);
            _relicView.End();

            _zoneView.Render(_arts.Zones, camera);
            _reactionView.Render(_reactions.Zones, camera);
        }

        // ── 피해·회복 ──

        /// <summary>적 공격: 보호막·반격 효과를 거친 뒤 남은 피해를 준다. <paramref name="attackerId"/> 는 모르면 -1.</summary>
        /// <param name="push">맞아서 밀려날 방향. 모르면 생략하며, 그때는 움찔하기만 한다.</param>
        public void DamageFromAttacker(int amount, int attackerId, CombatVector toAttacker, string source, CombatVector push = default)
        {
            if (Player != null && (IsGhosting() || _resonance.IsCocooned))
            {
                return;
            }

            // 등 뒤는 몸이 보는 쪽의 반대다(평소에는 마우스가 아니라 이동 방향을 본다).
            CombatVector facing = _bodyForward;
            if (_reactions.TryAbsorbFromBehind(push, facing))
            {
                ShowBanner("등 쪽 보호막으로 피해 흡수!");
                _reactions.ShieldBroken(push, facing);
                return;
            }

            int shieldBefore = Effects.ShieldLayers;
            DamageMitigationResult mitigation = Effects.BeforePlayerDamaged(amount, attackerId, toAttacker);
            if (mitigation.AbsorbedByShield)
            {
                ShowBanner("보호막으로 피해 흡수!");
                LogShieldAbsorb(source, amount, shieldBefore);
                _reactions.ShieldBroken(push, facing);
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
                AddPlayerShot(shard);
                LogItem("021", $"{source}에게 피격", "공격자 쪽으로 파편 1발");
            }

            int healthBefore = PlayerHealth.Current;
            int damage = _reactions.LastStand(mitigation.FinalDamage);
            if (damage < mitigation.FinalDamage)
            {
                ShowBanner("빚진 동전으로 버텼다!");
            }

            DamageDirect(damage, source);
            if (PlayerHealth.Current < healthBefore)
            {
                _feel.Trigger(PlayerHealth.IsDead ? HitFeelKind.Death : HitFeelKind.Hurt, push);
                Player.Flinch(push);
                _reactions.Hurt(attackerId, push, facing, healthBefore - PlayerHealth.Current);
            }
        }

        /// <summary>효과를 거치지 않는 피해(낙하·화상·낙뢰).</summary>
        public void DamageDirect(int amount, string source)
        {
            if (_resonance.IsCocooned || (amount > 0 && SavedByCocoon(amount, source)))
            {
                return;
            }

            int before = PlayerHealth.Current;
            if (!PlayerHealth.TryDamage(amount))
            {
                return;
            }

            _playerFlash = PlayerFlashSeconds;
            _feel.Trigger(HitFeelKind.Scratch, default);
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

            if (Core.PreventsFallDamage)
            {
                Log(CombatEventKind.Gear, $"바람 도약: 낙하 피해 {rawDamage} → 0");
                _reactions.Landed(Flat(Player.Position));
                return;
            }

            int damage = Effects.AdjustFallDamage(rawDamage);
            if (damage != rawDamage)
            {
                LogItem("106", "강한 착지", $"낙하 피해 {rawDamage} → {damage}");
            }

            DamageDirect(damage, "낙하");
            if (!PlayerHealth.IsDead)
            {
                _reactions.Landed(Flat(Player.Position));
            }
        }

        /// <summary>체력을 가득 채우고 쓰러졌으면 일으킨다. 작업장 전용이며 본게임에는 부활이 없다.</summary>
        public void RestoreHealth()
        {
            int before = PlayerHealth.Current;
            PlayerHealth = new Health(PlayerMaxHealth - _maxHealthLoss);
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
                    LogHit(source, entry, before, entry.Actor.Brain.Health.Current);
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

            if (entry.CorePart is { } part)
            {
                return EquipCorePart(entry, part);
            }

            if (entry.IsSword)
            {
                return PickUpSword(entry);
            }

            if (TryMergeSameWeapon(entry.Weapon))
            {
                Pickups.MarkTaken(entry);
                Log(CombatEventKind.Gear, $"{entry.Weapon.DisplayName} 합침 (희생 {CurrentProgress.CountOf(WeaponDeed.Sacrifice)})");
                return true;
            }

            if (!Weapon.TryPickUp(entry.Weapon, Pickups.ReachableDistance, out Weapon dropped))
            {
                return false;
            }

            Pickups.MarkTaken(entry);
            if (_holdsTravelerSword)
            {
                SetTravelerSword(false);
                Pickups.DropSword(Player.Position);
            }

            if (_heldTestKey != null)
            {
                SetTestWeapon(null);
            }

            if (dropped != null)
            {
                _arts.Cancel(dropped);
                Pickups.DropWeapon(dropped, Player.Position);
            }

            ShowBanner($"{entry.Weapon.DisplayName} 장착");
            LogEquipped("주워 장착", dropped);
            _reactions.Equipped(Weapon.Current);
            return true;
        }

        // 파츠가 정한 면만 바꾼다. 빠진 파츠는 발밑에 떨어진다.
        private bool EquipCorePart(WorldPickupField.PickupEntry entry, BiomeKind part)
        {
            BiomeKind? previous = Core.Equip(entry.CoreFace, part);
            Pickups.MarkTaken(entry);
            if (previous is { } dropped)
            {
                Pickups.DropCorePart(entry.CoreFace, dropped, Player.Position);
            }

            ShowCoreParts();
            string label = CorePartLabel(part, entry.CoreFace);
            ShowBanner($"{label} 장착{ResonanceNews()}");
            Log(CombatEventKind.Gear, $"{label} 장착");
            return true;
        }

        private static string CorePartEffect(BiomeKind part, TriCoreFace face) => CorePartCatalog.EffectOf(part, face);

        // PROVISIONAL(확정 아님): 문구. 이름과 효과 문구는 CorePartCatalog(개편안 §3.1).
        private static string CorePartLabel(BiomeKind part, TriCoreFace face)
        {
            string faceName = face switch
            {
                TriCoreFace.Mobility => "윗면·기동",
                TriCoreFace.Skill => "왼면·스킬",
                _ => "오른면·운명",
            };
            return $"{CorePartCatalog.NameOf(part, face)} 파츠({faceName})";
        }

        /// <summary>바닥을 거치지 않고 바로 든다. 들고 있던 무기는 사라진다. 작업장의 공격감 비교용이다.</summary>
        public void EquipNow(Weapon weapon)
        {
            _arts.Cancel(Weapon.Current);
            if (weapon == null || weapon == CUBE.Combat.Weapon.BareHands)
            {
                Weapon.Clear();
            }
            else
            {
                Weapon.TryPickUp(weapon, 0f, out _);
            }

            LogEquipped("즉시 장착", null);
            _reactions.Equipped(Weapon.Current);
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
            CloverBonus(Chests.OpenerOf(entry), entry.Spot.Id, entry.Spot.BiomeId, result);
            RecordChestOpened();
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
            // 진화한 무기는 손에 남거나(돌) 돌아온다(물 단지·양철 원반).
            Weapon held = Weapon.Current;
            WeaponStage stage = StageOfWeapon(held);
            bool keep = WeaponArts.KeepsAfterThrow(held, stage) || (WeaponArts.Streams(held) && _streaming);
            if (!Weapon.TryConsumeThrow(out Weapon thrown, out int generation, keep, WeaponArts.ReturnsHome(held, stage)))
            {
                return;
            }

            MarkStreamed(thrown);

            float charge = TakeCharge();
            var projectile = new PlayerProjectile(
                thrown,
                Flat(position),
                facing,
                WeaponArts.ChargedDamage(thrown, Mathf.RoundToInt((StagedDamage(thrown) + Effects.CurrentStats.AttackPower + FateAttackBonus()) * _resonance.DamageScale), charge),
                Effects.ExtraThrowBounces() + WeaponArts.StageBounces(thrown, stage) + FateBounceBonus(),
                Effects.ExtraThrowPierces() + WeaponArts.InnatePierces(thrown) + WeaponArts.ChargedPierces(thrown, charge)
                    + WeaponArts.StagePierces(thrown, stage),
                generation);
            AddPlayerShot(projectile);
            _arts.Thrown(projectile, stage, Flat(position), charge);
            _reactions.Thrown(projectile);
            LogThrow(thrown, isWindStorm);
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

                    var target = new WeaponTarget(entry.CombatId, entry.Actor.Brain, entry.Actor.BodyRadius);
                    var stateBefore = new TargetState(target.Brain);
                    _arts.ShotHit(projectile, target);
                    _reactions.ShotHit(projectile, target, stateBefore);
                    if (!projectile.IsShard)
                    {
                        _feel.Trigger(IsAlive(entry) ? HitFeelKind.Shot : HitFeelKind.Kill, projectile.Direction);
                    }

                    LogProjectileItems(projectile, entry);
                    SplitShot(projectile);
                    if (!projectile.Alive)
                    {
                        return;
                    }
                }
            }

            _surroundings?.StrikeProjectile(projectile, groundY);
        }

        private void FinishProjectile(PlayerProjectile projectile)
        {
            if (projectile.ReturnedToOwner)
            {
                Weapon.CompleteReturn(projectile.ThrowGeneration);
            }

            _arts.ShotEnded(projectile);
            _reactions.ShotEnded(projectile);
            if (!projectile.IsShard && Effects.ThrowImpactShardCount() > 0)
            {
                SpawnItemShards(projectile.Weapon, projectile.Position);
                LogItem("002", $"{projectile.Weapon.DisplayName} 착탄", "파편 3발 방사");
            }
        }

        private void SpawnItemShards(Weapon source, CombatVector origin)
        {
            for (int k = 0; k < 3; k++)
            {
                float radians = k * (Mathf.PI * 2f / 3f);
                AddPlayerShot(new PlayerProjectile(
                    source,
                    origin,
                    new CombatVector(Mathf.Cos(radians), Mathf.Sin(radians)),
                    damage: 1,
                    isShard: true,
                    overrideRange: 2.8f,
                    overrideSpeed: 9f));
            }
        }

        private void AddPlayerShot(PlayerProjectile projectile)
        {
            _playerShots.Add(new PlayerProjectileView(projectile, _host));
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
