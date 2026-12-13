using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 화산 주무기 5종(W030~W034)의 도감 공격과 진화·각성 공격(docs/design/주무기-도감-개편.md).
    /// 다섯 모두 도감 공격을 여기서 낸다(옛 밀치기·땅 물결은 쓰지 않는다). 화상은 docs/design/효과-연계-용어집.md 를 따른다.
    /// </summary>
    public sealed partial class WeaponArts
    {
        // PROVISIONAL(확정 아님): 아래 거리·시간·세기는 모두 시험값이다.
        private const float BurnSeconds = 3f;
        private const float LavaBurnSeconds = 1.5f;
        private const int FireScale = 2;
        private const float StabGap = 0.12f;
        private const int Stabs = 3;
        private const float SparkRadius = 1.5f;
        private const float LanceHalfWidth = 0.7f;
        private const float JarBlastRadius = 2f;
        private const float LavaPoolRadius = 1.6f;
        private const float LavaPoolSeconds = 4f;
        private const int JarBombs = 6;
        private const float JarBombRange = 2.5f;
        private const float JarBombSpeed = 8f;
        private const float JarBombRadius = 1.2f;
        private const int HammerLaunchEvery = 3;
        private const float HammerLaunchDistance = 4f;
        private const float HammerWallBlastRadius = 1.8f;
        private const int HammerHeatEvery = 5;
        private const float HammerHeatDistance = 1.2f;
        private const float HammerHeatRadius = 2.5f;
        private const float FireballRange = 8f;
        private const float FireballSpeed = 12f;
        private const float FireballRadius = 0.6f;
        private const int FireballBounces = 2;
        private const float FireballBlastRadius = 1.5f;
        private const float CannonBlastRadius = 1.8f;
        private const float CannonFireRadius = 1.2f;
        private const float CannonFireSeconds = 3f;
        private const float FireTrailGap = 1f;
        private const float FireTrailRadius = 0.7f;
        private const int VolcanicBombs = 10;
        private const float VolcanicBombGap = 0.12f;
        private const float VolcanicBombRadius = 1.5f;
        private const float VolcanicBombFallback = 4f;
        private const int CrackEruptEvery = 3;
        private const float CrackDelay = 0.15f;
        private const float CrackLength = 5.5f;
        private const float CrackHalfWidth = 0.5f;
        private const float CrackSpreadDegrees = 25f;
        private const float EruptDelay = 0.35f;
        private const float EruptHalfWidth = 1f;
        private const float LavaNetDelay = 0.25f;
        private const float LavaNetStaggerSeconds = 0.6f;

        private readonly Dictionary<PlayerProjectile, float> _blasts = new();
        private readonly Dictionary<PlayerProjectile, int> _fireballs = new();
        private readonly Dictionary<PlayerProjectile, CombatVector> _fireTrails = new();

        // 화산 근접 무기. 처리했으면 true.
        private bool TrySwingVolcano(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            if (IsBookWeapon(weapon, "W030"))
            {
                StabWithPoker(weapon, stage, origin, facing, damage);
                return true;
            }

            if (IsBookWeapon(weapon, "W032"))
            {
                BeatTheAnvil(weapon, stage, origin, facing, damage);
                return true;
            }

            if (IsBookWeapon(weapon, "W034"))
            {
                SplitTheGround(weapon, stage, origin, facing, damage);
                return true;
            }

            return false;
        }

        // 달군 부지깽이: 찌른 적에게 불이 붙는다. 진화하면 세 번 찌르며 불똥이 곁의 적에게 튀고, 각성하면 화염 창이 화면을 가로지른다.
        private void StabWithPoker(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            List<WeaponTarget> stabbed = Slash(weapon, origin, facing, damage);
            stabbed.ForEach(Ignite);
            if (stage == WeaponStage.Evolved)
            {
                Spark(weapon, stabbed);
                for (int i = 1; i < Stabs; i++)
                {
                    After(i * StabGap, () => Spark(weapon, Ignited(Slash(weapon, origin, facing, damage))));
                }
            }
            else if (stage == WeaponStage.Awakened)
            {
                CombatVector end = StopAtWall(origin, origin + (facing * ScreenRadius));
                AddZone(WeaponZoneKind.Beam, weapon, origin, LanceHalfWidth, 0.4f).End = end;
                List<WeaponTarget> lanced = Reachable(Along(origin, end, LanceHalfWidth), origin);
                lanced.RemoveAll(target => Contains(stabbed, target));
                StrikeAll(weapon, lanced, damage * FireScale, origin, melee: false);
                lanced.ForEach(Ignite);
            }
        }

        // 찌른 적에게서 불똥이 튀어 곁의 적에게 불을 옮긴다.
        private void Spark(Weapon weapon, List<WeaponTarget> stabbed)
        {
            foreach (WeaponTarget target in stabbed)
            {
                AddZone(WeaponZoneKind.Ripple, weapon, target.Brain.Position, SparkRadius, 0.25f);
                Around(target.Brain.Position, SparkRadius).ForEach(Ignite);
            }
        }

        // 대장장이 큰망치: 두 번 치고 세 번째에 날린다. 날아간 적이 벽에 부딪히면 터진다.
        // 진화하면 다섯 번째마다 쌓인 열이 터지고, 각성하면 세 번째에 맞은 적이 튕겨 다니는 불덩이가 된다.
        private void BeatTheAnvil(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            List<WeaponTarget> hit = Slash(weapon, origin, facing, damage);
            if (NextSwing(weapon.Id, HammerLaunchEvery) == HammerLaunchEvery)
            {
                foreach (WeaponTarget target in hit)
                {
                    if (stage == WeaponStage.Awakened)
                    {
                        HurlFireball(weapon, target, facing, damage);
                    }
                    else if (Push(target, facing * HammerLaunchDistance))
                    {
                        Blast(weapon, target.Brain.Position, HammerWallBlastRadius, damage, burn: false);
                    }
                }
            }

            if (stage != WeaponStage.Base && NextSwing($"{weapon.Id}:heat", HammerHeatEvery) == HammerHeatEvery)
            {
                CombatVector center = StopAtWall(origin, origin + (facing * HammerHeatDistance));
                Blast(weapon, center, HammerHeatRadius, damage * FireScale, burn: true);
            }
        }

        // 맞은 적을 불덩이로 날린다: 적은 불덩이에 실려 가고, 지나는 적에게 불을 붙이며, 멈춘 자리에서 터진다.
        private void HurlFireball(Weapon weapon, WeaponTarget target, CombatVector facing, int damage)
        {
            var fireball = new PlayerProjectile(
                weapon, target.Brain.Position, facing, damage, extraBounces: FireballBounces, extraPierces: RollingPierces,
                isShard: true, overrideRange: FireballRange, overrideSpeed: FireballSpeed)
            {
                Radius = FireballRadius,
            };
            fireball.Ignore(target.Id);
            Ignite(target);
            _fireballs[fireball] = target.Id;
            _field.Launch(fireball);
        }

        // 용암 대검: 벤 자리에서 용암 균열이 앞으로 뻗고 세 번째 베기에 균열이 분화한다.
        // 진화하면 균열이 셋으로 갈라지고 매번 분화하며, 각성하면 용암 그물이 화면 전체에 퍼져 적을 태우고 띄운다.
        private void SplitTheGround(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            List<WeaponTarget> slashed = Slash(weapon, origin, facing, damage);
            bool erupt = NextSwing(weapon.Id, CrackEruptEvery) == CrackEruptEvery || stage != WeaponStage.Base;
            float[] spread = stage == WeaponStage.Base ? new[] { 0f } : new[] { 0f, CrackSpreadDegrees, -CrackSpreadDegrees };
            foreach (float degrees in spread)
            {
                CombatVector end = StopAtWall(origin, origin + (Rotate(facing, degrees) * CrackLength));
                After(CrackDelay, () =>
                {
                    AddZone(WeaponZoneKind.Beam, weapon, origin, CrackHalfWidth, 0.5f).End = end;
                    List<WeaponTarget> cracked = Reachable(Along(origin, end, CrackHalfWidth), origin);
                    cracked.RemoveAll(target => Contains(slashed, target));
                    StrikeAll(weapon, cracked, 1, origin, melee: false);
                    cracked.ForEach(Ignite);
                });
                if (erupt)
                {
                    After(EruptDelay, () =>
                    {
                        AddZone(WeaponZoneKind.Beam, weapon, origin, EruptHalfWidth, 0.5f).End = end;
                        List<WeaponTarget> erupted = Reachable(Along(origin, end, EruptHalfWidth), origin);
                        StrikeAll(weapon, erupted, damage * FireScale, origin, melee: false);
                        erupted.ForEach(Ignite);
                    });
                }
            }

            if (stage != WeaponStage.Awakened)
            {
                return;
            }

            After(LavaNetDelay, () =>
            {
                AddZone(WeaponZoneKind.Ripple, weapon, origin, ScreenRadius, 0.6f);
                foreach (WeaponTarget target in Around(origin, ScreenRadius))
                {
                    AddZone(WeaponZoneKind.Beam, weapon, origin, 0.15f, 0.5f).End = target.Brain.Position;
                    target.Brain.Status.ApplyStagger(LavaNetStaggerSeconds);
                    Ignite(target);
                    _field.Strike(weapon, target, damage, target.Brain.Position, melee: false);
                }
            });
        }

        // 던진 순간: 진화한 화룡포는 지나는 길에 불을 남기고, 각성하면 화산탄이 화면 곳곳에 쏟아진다.
        private void ThrownVolcano(PlayerProjectile shot, WeaponStage stage, CombatVector owner)
        {
            if (!IsBookWeapon(shot.Weapon, "W033") || stage == WeaponStage.Base)
            {
                return;
            }

            _fireTrails[shot] = owner;
            if (stage == WeaponStage.Awakened)
            {
                RainVolcanicBombs(shot.Weapon, owner, shot.Direction, shot.Damage);
            }
        }

        // 화산탄은 둘레의 적을 가까운 순으로 노리고, 적이 모자라면 둘레에 고루 떨어진다.
        private void RainVolcanicBombs(Weapon weapon, CombatVector owner, CombatVector facing, int damage)
        {
            List<WeaponTarget> prey = Around(owner, ScreenRadius);
            SortByDistance(prey, owner);
            for (int i = 0; i < VolcanicBombs; i++)
            {
                CombatVector spot = prey.Count > 0
                    ? prey[i % prey.Count].Brain.Position
                    : owner + (Rotate(facing, i * (360f / VolcanicBombs)) * VolcanicBombFallback);
                int targetId = prey.Count > 0 ? prey[i % prey.Count].Id : -1;
                After((i + 1) * VolcanicBombGap, () =>
                {
                    // 노린 적이 그사이 움직였으면 따라간다(떨어지는 탄을 보고 피하는 것은 아직 없다).
                    CombatVector at = TryFind(targetId, out WeaponTarget aimed) ? aimed.Brain.Position : spot;
                    Blast(weapon, at, VolcanicBombRadius, damage, burn: true);
                });
            }
        }

        // 날아가는 동안: 불덩이에 실린 적이 따라가고, 진화한 화룡포는 지나온 길에 불을 남긴다.
        private void TrackVolcano(PlayerProjectile shot)
        {
            if (_fireballs.TryGetValue(shot, out int carriedId) && TryFind(carriedId, out WeaponTarget carried))
            {
                Push(carried, shot.Position - carried.Brain.Position);
            }

            if (!_fireTrails.TryGetValue(shot, out CombatVector last) || (shot.Position - last).Length < FireTrailGap)
            {
                return;
            }

            AddZone(WeaponZoneKind.LavaPool, shot.Weapon, shot.Position, FireTrailRadius, LavaPoolSeconds);
            _fireTrails[shot] = shot.Position;
        }

        // 맞힌 순간(파편 포함): 불덩이는 지나는 적에게 불을 붙인다.
        private void VolcanoShotHit(PlayerProjectile shot, WeaponTarget target)
        {
            if (_fireballs.ContainsKey(shot))
            {
                Ignite(target);
            }
        }

        // 멈춘 자리: 화약 단지와 화룡포가 터진다. 진화한 단지는 용암 웅덩이를 남기고, 각성한 단지는 폭탄 여섯으로 갈라진다.
        private void EndedVolcano(PlayerProjectile shot)
        {
            Weapon weapon = shot.Weapon;
            _fireTrails.Remove(shot);
            if (_blasts.TryGetValue(shot, out float bombRadius))
            {
                _blasts.Remove(shot);
                Blast(weapon, shot.Position, bombRadius, shot.Damage, burn: true);
                return;
            }

            if (_fireballs.Remove(shot))
            {
                Blast(weapon, shot.Position, FireballBlastRadius, shot.Damage, burn: true);
                return;
            }

            if (shot.IsShard)
            {
                return;
            }

            if (IsBookWeapon(weapon, "W033"))
            {
                Blast(weapon, shot.Position, CannonBlastRadius, shot.Damage, burn: true);
                AddZone(WeaponZoneKind.LavaPool, weapon, shot.Position, CannonFireRadius, CannonFireSeconds);
                return;
            }

            if (!IsBookWeapon(weapon, "W031"))
            {
                return;
            }

            List<WeaponTarget> caught = Blast(weapon, shot.Position, JarBlastRadius, shot.Damage, burn: shot.Stage != WeaponStage.Base);
            if (shot.Stage == WeaponStage.Evolved)
            {
                AddZone(WeaponZoneKind.LavaPool, weapon, shot.Position, LavaPoolRadius, LavaPoolSeconds);
            }
            else if (shot.Stage == WeaponStage.Awakened)
            {
                for (int i = 0; i < JarBombs; i++)
                {
                    var bomb = new PlayerProjectile(
                        weapon, shot.Position, Rotate(shot.Direction, i * (360f / JarBombs)), shot.Damage,
                        isShard: true, overrideRange: JarBombRange, overrideSpeed: JarBombSpeed);
                    caught.ForEach(target => bomb.Ignore(target.Id));
                    _blasts[bomb] = JarBombRadius;
                    _field.Launch(bomb);
                }
            }
        }

        // 한 점에서 터진다. 맞은 적을 돌려준다.
        private List<WeaponTarget> Blast(Weapon weapon, CombatVector at, float radius, int damage, bool burn)
        {
            AddZone(WeaponZoneKind.Ripple, weapon, at, radius, 0.4f);
            List<WeaponTarget> caught = Reachable(Around(at, radius), at);
            StrikeAll(weapon, caught, damage, at, melee: false);
            if (burn)
            {
                caught.ForEach(Ignite);
            }

            return caught;
        }

        private static void Ignite(WeaponTarget target) => target.Brain.Status.ApplyBurn(BurnSeconds);

        private static List<WeaponTarget> Ignited(List<WeaponTarget> targets)
        {
            targets.ForEach(Ignite);
            return targets;
        }
    }
}
