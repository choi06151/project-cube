using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>삼면 코어의 왼면 스킬(R). 지금은 초원 돌풍 방출 하나다.</summary>
    internal sealed partial class CombatSession
    {
        // PROVISIONAL(확정 아님): 돌풍 방출의 대기·반경·밀어내는 거리와 시간.
        private const float WindCooldownSeconds = 8f;
        private const float WindKillCutSeconds = 1.5f;
        private const float WindRadius = 4f;
        private const float WindPushDistance = 2.5f;
        private const float WindPushSeconds = 0.18f;
        private const float WindRingSeconds = 0.3f;

        private readonly CoreSkillCooldown _skillCooldown = new(WindCooldownSeconds, WindKillCutSeconds);
        private readonly List<(BiomeEnemyField.SpawnEntry Entry, EasedPush Push)> _windPushes = new();
        private SpriteRenderer _windRing;
        private float _windRingLeft;

        /// <summary>코어 스킬을 쓴다. 파츠가 없거나 대기 중이면 false.</summary>
        public bool TryUseCoreSkill()
        {
            if (Player == null || PlayerHealth.IsDead)
            {
                return false;
            }

            if (!Core.HasWindBurst)
            {
                ShowBanner("코어 왼면에 스킬 파츠가 없다");
                return false;
            }

            if (!_skillCooldown.TryUse())
            {
                ShowBanner($"돌풍 방출 {Mathf.CeilToInt(_skillCooldown.Remaining)}초 뒤");
                return false;
            }

            CombatVector center = Flat(Player.Position);
            int erased = EraseShotsAround(center);
            int pushed = PushEnemiesFrom(center);
            ShowWindRing();
            Log(CombatEventKind.Gear, $"돌풍 방출: 탄 {erased}발 삭제, 적 {pushed}마리 밀침");
            return true;
        }

        private int EraseShotsAround(CombatVector center)
        {
            int erased = 0;
            for (int i = _enemyShots.Count - 1; i >= 0; i--)
            {
                if ((_enemyShots[i].Projectile.Position - center).Length <= WindRadius)
                {
                    _enemyShots[i].Destroy();
                    _enemyShots.RemoveAt(i);
                    erased++;
                }
            }

            return erased;
        }

        // 뿌리 박힌 적은 밀리지 않는다(무리 분리와 같은 규칙). 중간보스·코어 심장은 대상이 아니다.
        private int PushEnemiesFrom(CombatVector center)
        {
            _windPushes.Clear();
            foreach (BiomeEnemyField.SpawnEntry entry in Enemies.Entries)
            {
                if (!IsAlive(entry) || entry.Spec.Move == EnemyMoveStyle.Rooted)
                {
                    continue;
                }

                CombatVector away = entry.Actor.Brain.Position - center;
                float distance = away.Length;
                if (distance > WindRadius + entry.Actor.BodyRadius)
                {
                    continue;
                }

                CombatVector direction = distance > 0.01f ? away * (1f / distance) : new CombatVector(1f, 0f);
                _windPushes.Add((entry, new EasedPush(direction * WindPushDistance, WindPushSeconds)));
            }

            return _windPushes.Count;
        }

        private void TickCoreSkill(float deltaTime)
        {
            _skillCooldown.Tick(deltaTime);
            for (int i = _windPushes.Count - 1; i >= 0; i--)
            {
                (BiomeEnemyField.SpawnEntry entry, EasedPush push) = _windPushes[i];
                if (!IsAlive(entry) || push.Done)
                {
                    _windPushes.RemoveAt(i);
                    continue;
                }

                CombatVector before = entry.Actor.Brain.Position;
                entry.Actor.Brain.ApplyPush(push.Step(deltaTime));
                StopAtWalls(entry.Actor, before);
            }

            if (_windRingLeft <= 0f || _windRing == null)
            {
                return;
            }

            _windRingLeft = Mathf.Max(0f, _windRingLeft - deltaTime);
            float progress = 1f - (_windRingLeft / WindRingSeconds);
            float size = Mathf.Lerp(0.25f, 1f, 1f - ((1f - progress) * (1f - progress)));
            _windRing.transform.localScale = new Vector3(size, size, 1f);
            Color32 colour = CoreView != null ? CoreView.Glow(2) : (Color32)Color.white;
            _windRing.color = new Color32(colour.r, colour.g, colour.b, (byte)(230f * (1f - progress)));
            _windRing.enabled = _windRingLeft > 0f;
        }

        private void ShowWindRing()
        {
            if (_windRing == null)
            {
                var ring = new GameObject("WindBurstRing");
                ring.transform.SetParent(Player.Body.transform.parent, false);
                _windRing = ring.AddComponent<SpriteRenderer>();
                _windRing.sprite = PixelShapes.Ring(WindRadius);
                _windRing.sortingOrder = GroundSorting.GroundLayer;
            }

            _windRing.transform.SetPositionAndRotation(
                Player.Position + (Player.Up * 0.05f), Quaternion.FromToRotation(Vector3.up, Player.Up) * Quaternion.Euler(90f, 0f, 0f));
            _windRingLeft = WindRingSeconds;
        }

        private void ClearCoreSkill()
        {
            _windPushes.Clear();
            _windRingLeft = 0f;
            if (_windRing != null)
            {
                _windRing.enabled = false;
            }
        }
    }
}
