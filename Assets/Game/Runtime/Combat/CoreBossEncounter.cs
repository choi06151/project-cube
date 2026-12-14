using System;
using System.Collections.Generic;
using CUBE.World;

namespace CUBE.Combat
{
    public enum CoreBossPhase
    {
        Intro = 0,
        Telegraph = 1,
        Active = 2,
        HeartExposed = 3,
        Defeated = 4,
    }

    /// <summary>
    /// 최종 코어 보스 '여섯잎 심장'(docs/design/최종-코어보스-도감.md).
    /// 입구 상호작용 시점의 코어 인접 6면([+X, -X, +Z, -Z, +Y, -Y]) 군계를 읽어 패턴을 합성한다.
    /// 1순환: 6면을 하나씩 단독 공격 → 회수마다 심장 노출 반격 창.
    /// 2순환+: 반대 면 3쌍(X: +X→-X, Z: +Z→-Z, Y: +Y→-Y) 응답 연속 공격 → 둘째 회수 시 긴 심장 노출 반격 창.
    /// </summary>
    public sealed class CoreBossEncounter
    {
        // PROVISIONAL(확정 아님): 코어 보스 체력·전장 크기·단계 시간.
        public const float ArenaHalfExtent = 8.0f;
        public const float HeartRadius = 1.45f;
        private const int MaxHealth = 36;
        private const float IntroSeconds = 1.5f;
        private const float TelegraphSeconds = 1.15f;
        private const float ActiveSeconds = 0.55f;
        private const float SoloExposeSeconds = 2.0f;
        private const float PairExposeSeconds = 3.0f;

        private readonly BiomeKind[] _sixBiomes;
        private readonly List<BossHazardShape> _hazards = new();
        private readonly HashSet<int> _hitTargets = new();
        private readonly int _seed;

        private int _stepIndex;
        private bool _inResponseStep;

        public CoreBossEncounter(BiomeKind[] sixAdjacentBiomes, int seed)
            : this(sixAdjacentBiomes, seed, CombatStatScale.Identity)
        {
        }

        /// <summary>혼합도 난이도 배율을 적용한 코어 보스. 최대 체력에만 곱한다(플레이어 피해는 호출하는 쪽이 같은 배율로 정한다).</summary>
        public CoreBossEncounter(BiomeKind[] sixAdjacentBiomes, int seed, CombatStatScale scale)
        {
            Scale = scale;
            if (sixAdjacentBiomes == null || sixAdjacentBiomes.Length != 6)
            {
                throw new ArgumentException("Core boss requires exactly 6 adjacent face biomes.", nameof(sixAdjacentBiomes));
            }

            _sixBiomes = new BiomeKind[6];
            Array.Copy(sixAdjacentBiomes, _sixBiomes, 6);
            _seed = seed;
            Health = new Health(scale.Health(MaxHealth));
        }

        public Health Health { get; }

        /// <summary>혼합도 난이도 배율.</summary>
        public CombatStatScale Scale { get; }

        public CoreBossPhase Phase { get; private set; } = CoreBossPhase.Intro;

        public float PhaseTime { get; private set; }

        /// <summary>0 = 첫 단독 순환, 1 이상 = 맞은편 쌍 응답 순환.</summary>
        public int CycleIndex { get; private set; }

        /// <summary>현재 공격·예고 중인 껍질 판 인덱스(0..5: +X,-X,+Z,-Z,+Y,-Y).</summary>
        public int ActiveFaceIndex { get; private set; }

        /// <summary>맞은편 쌍 선공 중 미리 문양을 예고하는 응답 판 인덱스(없으면 -1).</summary>
        public int PreviewFaceIndex { get; private set; } = -1;

        public bool IsHeartVulnerable => Phase == CoreBossPhase.HeartExposed && !Health.IsDead;

        public bool IsDefeated => Phase == CoreBossPhase.Defeated;

        public float HitFlashRemaining { get; private set; }

        public BiomeKind[] SixBiomes => _sixBiomes;

        public IReadOnlyList<BossHazardShape> ActiveHazards => _hazards;

        public void Tick(float deltaTime, CombatVector playerPosition)
        {
            if (deltaTime <= 0f)
            {
                return;
            }

            HitFlashRemaining = Math.Max(0f, HitFlashRemaining - deltaTime);
            if (Phase == CoreBossPhase.Defeated)
            {
                return;
            }

            PhaseTime += deltaTime;
            switch (Phase)
            {
                case CoreBossPhase.Intro:
                    if (PhaseTime >= IntroSeconds)
                    {
                        BeginFaceAttack(0, -1, playerPosition);
                    }

                    break;

                case CoreBossPhase.Telegraph:
                    if (PhaseTime >= TelegraphSeconds)
                    {
                        Phase = CoreBossPhase.Active;
                        PhaseTime = 0f;
                        _hitTargets.Clear();
                    }

                    break;

                case CoreBossPhase.Active:
                    if (PhaseTime >= ActiveSeconds)
                    {
                        _hazards.Clear();
                        if (CycleIndex == 0)
                        {
                            // 단독 순환: 매 판 종료 후 심장 노출
                            Phase = CoreBossPhase.HeartExposed;
                            PhaseTime = 0f;
                        }
                        else if (!_inResponseStep)
                        {
                            // 쌍 순환 선공 종료 → 즉시 맞은편 음의 면 응답 예고
                            _inResponseStep = true;
                            int responseFace = ActiveFaceIndex + 1;
                            BeginFaceAttack(responseFace, -1, playerPosition);
                        }
                        else
                        {
                            // 쌍 순환 응답 종료 → 양쪽 껍질 열리며 긴 심장 노출
                            _inResponseStep = false;
                            Phase = CoreBossPhase.HeartExposed;
                            PhaseTime = 0f;
                        }
                    }

                    break;

                case CoreBossPhase.HeartExposed:
                    float exposeDuration = CycleIndex == 0 ? SoloExposeSeconds : PairExposeSeconds;
                    if (PhaseTime >= exposeDuration)
                    {
                        AdvanceToNextAttack(playerPosition);
                    }

                    break;
            }
        }

        public bool TryHitPlayer(int playerId, CombatVector playerPosition, float playerRadius)
        {
            if (Phase != CoreBossPhase.Active || _hitTargets.Contains(playerId))
            {
                return false;
            }

            for (int i = 0; i < _hazards.Count; i++)
            {
                if (_hazards[i].Contains(playerPosition, playerRadius))
                {
                    _hitTargets.Add(playerId);
                    return true;
                }
            }

            return false;
        }

        /// <summary>심장이 노출된 동안에만 유효 피해를 입힌다.</summary>
        public bool TryDamageHeart(int amount)
        {
            if (!IsHeartVulnerable || !Health.TryDamage(amount))
            {
                return false;
            }

            HitFlashRemaining = 0.18f;
            if (Health.IsDead)
            {
                Phase = CoreBossPhase.Defeated;
                PhaseTime = 0f;
                PreviewFaceIndex = -1;
                _hazards.Clear();
            }

            return true;
        }

        private void AdvanceToNextAttack(CombatVector playerPosition)
        {
            if (CycleIndex == 0)
            {
                _stepIndex++;
                if (_stepIndex >= 6)
                {
                    CycleIndex = 1;
                    _stepIndex = 0;
                    _inResponseStep = false;
                    BeginFaceAttack(0, 1, playerPosition);
                }
                else
                {
                    BeginFaceAttack(_stepIndex, -1, playerPosition);
                }
            }
            else
            {
                _stepIndex = (_stepIndex + 1) % 3;
                int leadFace = _stepIndex * 2;
                _inResponseStep = false;
                BeginFaceAttack(leadFace, leadFace + 1, playerPosition);
            }
        }

        private void BeginFaceAttack(int faceIndex, int previewIndex, CombatVector playerPosition)
        {
            ActiveFaceIndex = faceIndex;
            PreviewFaceIndex = previewIndex;
            Phase = CoreBossPhase.Telegraph;
            PhaseTime = 0f;
            _hazards.Clear();

            BiomeKind biome = _sixBiomes[faceIndex];
            // 0:+X, 1:-X, 2:+Z, 3:-Z, 4:+Y, 5:-Y
            CombatVector axisDir = faceIndex switch
            {
                0 => new CombatVector(-1f, 0f),
                1 => new CombatVector(1f, 0f),
                2 => new CombatVector(0f, -1f),
                3 => new CombatVector(0f, 1f),
                4 => new CombatVector(1f, 1f).Normalized,
                _ => new CombatVector(-1f, 1f).Normalized,
            };
            var perp = new CombatVector(-axisDir.Z, axisDir.X);

            switch (biome)
            {
                case BiomeKind.Grass:
                    // 초원 · 이삭 빗살: 나란한 띠(가운데 안전 틈을 두고 양쪽 2띠, 걷기로 회피 가능)
                    _hazards.Add(BossHazardShape.Band(perp * -3.6f, axisDir, ArenaHalfExtent, 1.35f));
                    _hazards.Add(BossHazardShape.Band(perp * 3.6f, axisDir, ArenaHalfExtent, 1.35f));
                    break;

                case BiomeKind.Forest:
                    // 숲 · 매듭 뿌리: 플레이어를 지나가는 좁은 직선 2줄
                    _hazards.Add(BossHazardShape.Band(playerPosition, axisDir, ArenaHalfExtent, 0.85f));
                    _hazards.Add(BossHazardShape.Band(new CombatVector(0f, 0f), perp, ArenaHalfExtent, 0.75f));
                    break;

                case BiomeKind.Snow:
                    // 설원 · 숨구멍: 3개 원 예고 중 1개만 실제 폭발(나머지 2개는 가짜 예고)
                    int activeIdx = Math.Abs(_seed + faceIndex + CycleIndex) % 3;
                    CombatVector[] centers =
                    {
                        playerPosition,
                        new CombatVector(-4.2f, 3.4f),
                        new CombatVector(4.2f, -3.4f),
                    };
                    for (int i = 0; i < 3; i++)
                    {
                        _hazards.Add(BossHazardShape.Circle(centers[i], 2.5f, isFakePreview: i != activeIdx));
                    }

                    break;

                case BiomeKind.Ice:
                    // 빙판 · 썰매날: 긴 직선 한 줄
                    _hazards.Add(BossHazardShape.Band(playerPosition, axisDir, ArenaHalfExtent, 1.05f));
                    break;

                case BiomeKind.Volcano:
                    // 화산 · 두 갈래 홈: 평행한 두 홈(사이 마른 둑이 안전)
                    _hazards.Add(BossHazardShape.Band(perp * -2.6f, axisDir, ArenaHalfExtent, 1.25f));
                    _hazards.Add(BossHazardShape.Band(perp * 2.6f, axisDir, ArenaHalfExtent, 1.25f));
                    break;

                case BiomeKind.Lake:
                    // 호수 · 조개 아가미: 갈라진 부채꼴(가운데 마른 통로)
                    _hazards.Add(BossHazardShape.Cone(default, (axisDir + (perp * 0.65f)).Normalized, ArenaHalfExtent, 26f));
                    _hazards.Add(BossHazardShape.Cone(default, (axisDir - (perp * 0.65f)).Normalized, ArenaHalfExtent, 26f));
                    break;

                case BiomeKind.Desert:
                    // 사막 · 접힌 차양: 한쪽 반원
                    _hazards.Add(BossHazardShape.Cone(default, axisDir, ArenaHalfExtent, 82f));
                    break;

                case BiomeKind.Crystal:
                    // 수정 지대 · 쌍종: 이웃한 두 띠
                    _hazards.Add(BossHazardShape.Band(perp * -1.8f, axisDir, ArenaHalfExtent, 1.15f));
                    _hazards.Add(BossHazardShape.Band(perp * 1.8f, axisDir, ArenaHalfExtent, 1.15f));
                    break;

                case BiomeKind.Mushroom:
                    // 버섯 숲 · 겹갓: 고리 모양 포자(중앙과 바깥이 모두 안전)
                    _hazards.Add(BossHazardShape.Ring(default, 2.6f, 5.4f));
                    break;
            }
        }
    }
}
