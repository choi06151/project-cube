using System;
using System.Collections.Generic;
using CUBE.World;

namespace CUBE.Combat
{
    /// <summary>
    /// 3군계 선택 중간보스(볏단지기 허수왕·세 줄 재봉거미·흰숨 엄니고래) 공통 전투 상태기.
    /// 도감 기준: 제단에서 상호작용(Summon)해야 시작, 예고 → 발동(1회 타격) → 회수(반격 창) 순환.
    /// </summary>
    public sealed class MinibossBrain
    {
        // PROVISIONAL(확정 아님): 중간보스 체력·단계 시간.
        private const float TelegraphSeconds = 1.15f;
        private const float ActiveSeconds = 0.45f;
        private const float RecoverSeconds = 1.45f;

        private readonly List<BossHazardShape> _hazards = new();
        private readonly HashSet<int> _hitTargets = new();
        private int _patternCursor;

        public MinibossBrain(MinibossKind kind, CombatVector origin)
            : this(kind, origin, CombatStatScale.Identity)
        {
        }

        /// <summary>혼합도 난이도 배율을 적용한 중간보스. 최대 체력에만 곱한다(플레이어 피해는 호출하는 쪽이 같은 배율로 정한다).</summary>
        public MinibossBrain(MinibossKind kind, CombatVector origin, CombatStatScale scale)
        {
            Scale = scale;
            Kind = kind;
            Origin = origin;
            Position = origin;
            Health = new Health(scale.Health(kind == MinibossKind.FrostWhale ? 20 : 18));
        }

        public MinibossKind Kind { get; }

        public CombatVector Origin { get; }

        public CombatVector Position { get; private set; }

        public Health Health { get; }

        /// <summary>혼합도 난이도 배율.</summary>
        public CombatStatScale Scale { get; }

        public MinibossPhase Phase { get; private set; } = MinibossPhase.Dormant;

        public float PhaseTime { get; private set; }

        public float HitFlashRemaining { get; private set; }

        public IReadOnlyList<BossHazardShape> ActiveHazards => _hazards;

        public string DisplayName => Kind switch
        {
            MinibossKind.LoomSpider => "세 줄 재봉거미",
            MinibossKind.FrostWhale => "흰숨 엄니고래",
            MinibossKind.IcebreakerCroc => "쇄빙선 악어",
            MinibossKind.TripodCauldron => "세 발 주물솥",
            MinibossKind.NetOctopus => "그물할미 문어",
            MinibossKind.AwningCamel => "차양등 낙타",
            MinibossKind.OffbeatBellkeeper => "엇박 종지기",
            MinibossKind.CapDancer => "접갓 무희",
            _ => "볏단지기 허수왕",
        };

        public string ResourceSlug => Kind switch
        {
            MinibossKind.LoomSpider => "loom_spider",
            MinibossKind.FrostWhale => "frost_whale",
            MinibossKind.IcebreakerCroc => "icebreaker_croc",
            MinibossKind.TripodCauldron => "tripod_cauldron",
            MinibossKind.NetOctopus => "net_octopus",
            MinibossKind.AwningCamel => "awning_camel",
            MinibossKind.OffbeatBellkeeper => "offbeat_bellkeeper",
            MinibossKind.CapDancer => "cap_dancer",
            _ => "scarecrow_king",
        };

        public BiomeKind Biome => (BiomeKind)(int)Kind;

        public void Summon()
        {
            if (Phase != MinibossPhase.Dormant)
            {
                return;
            }

            StartTelegraph(Position + new CombatVector(0f, -2.5f));
        }

        public void Tick(float deltaTime, CombatVector target)
        {
            if (deltaTime <= 0f)
            {
                return;
            }

            HitFlashRemaining = Math.Max(0f, HitFlashRemaining - deltaTime);
            if (Phase == MinibossPhase.Dormant || Phase == MinibossPhase.Defeated)
            {
                return;
            }

            PhaseTime += deltaTime;
            switch (Phase)
            {
                case MinibossPhase.Telegraph:
                    if (PhaseTime >= TelegraphSeconds)
                    {
                        Phase = MinibossPhase.Active;
                        PhaseTime = 0f;
                        _hitTargets.Clear();
                    }

                    break;

                case MinibossPhase.Active:
                    if (PhaseTime >= ActiveSeconds)
                    {
                        Phase = MinibossPhase.Recover;
                        PhaseTime = 0f;
                        _hazards.Clear();
                    }

                    break;

                case MinibossPhase.Recover:
                    if (PhaseTime >= RecoverSeconds)
                    {
                        StartTelegraph(target);
                    }

                    break;
            }
        }

        public bool TryHit(int targetId, CombatVector targetPosition, float targetRadius)
        {
            if (Phase != MinibossPhase.Active || _hitTargets.Contains(targetId))
            {
                return false;
            }

            for (int i = 0; i < _hazards.Count; i++)
            {
                if (_hazards[i].Contains(targetPosition, targetRadius))
                {
                    _hitTargets.Add(targetId);
                    return true;
                }
            }

            return false;
        }

        public bool TakeDamage(int amount)
        {
            if (Phase == MinibossPhase.Dormant || Phase == MinibossPhase.Defeated)
            {
                return false;
            }

            if (!Health.TryDamage(amount))
            {
                return false;
            }

            HitFlashRemaining = 0.16f;
            if (Health.IsDead)
            {
                Phase = MinibossPhase.Defeated;
                PhaseTime = 0f;
                _hazards.Clear();
            }

            return true;
        }

        private void StartTelegraph(CombatVector target)
        {
            Phase = MinibossPhase.Telegraph;
            PhaseTime = 0f;
            _hazards.Clear();

            CombatVector toTarget = target - Position;
            float dist = toTarget.Length;
            CombatVector dir = dist > 0.01f ? toTarget.Normalized : new CombatVector(0f, -1f);
            int pattern = _patternCursor++ % 3;

            switch (Kind)
            {
                case MinibossKind.ScarecrowKing:
                    // 도리깨 후리기(링) / 멍석 내리치기(직선) / 왕겨 키질(부채꼴)
                    if (pattern == 0 || (dist >= 2.2f && dist <= 4.6f && pattern == 0))
                    {
                        _hazards.Add(BossHazardShape.Ring(Position, 2.0f, 4.4f));
                    }
                    else if (pattern == 1)
                    {
                        _hazards.Add(BossHazardShape.Band(Position + (dir * 3.0f), dir, 3.0f, 1.0f));
                    }
                    else
                    {
                        _hazards.Add(BossHazardShape.Cone(Position, dir, 3.4f, 55f));
                    }

                    break;

                case MinibossKind.LoomSpider:
                    // 가로실 당김(직선) / 북 왕복(넓은 직선) / 천장 박음질(타겟 원)
                    if (pattern == 0)
                    {
                        _hazards.Add(BossHazardShape.Band(target, new CombatVector(-dir.Z, dir.X), 5.0f, 0.7f));
                    }
                    else if (pattern == 1)
                    {
                        _hazards.Add(BossHazardShape.Band(Position + (dir * 2.8f), dir, 3.2f, 1.1f));
                    }
                    else
                    {
                        _hazards.Add(BossHazardShape.Circle(target, 1.9f));
                    }

                    break;

                case MinibossKind.FrostWhale:
                    // 눈등성이 돌진(넓은 직선) / 숨구멍 분출(원 2개 중 1개) / 엄니 휩쓸기(부채꼴)
                    if (pattern == 0)
                    {
                        _hazards.Add(BossHazardShape.Band(Position + (dir * 3.2f), dir, 3.4f, 1.3f));
                    }
                    else if (pattern == 1)
                    {
                        _hazards.Add(BossHazardShape.Circle(target, 2.2f));
                        _hazards.Add(BossHazardShape.Circle(Position + (dir * 4.5f), 2.0f, isFakePreview: true));
                    }
                    else
                    {
                        _hazards.Add(BossHazardShape.Cone(Position, dir, 3.8f, 65f));
                    }

                    break;

                case MinibossKind.IcebreakerCroc:
                    // 쇄빙 활주(긴 직선) / 방향타 쓸기(뒤 반원) / 판 뒤집기(원)
                    if (pattern == 0)
                    {
                        _hazards.Add(BossHazardShape.Band(Position + (dir * 3.8f), dir, 4.0f, 1.1f));
                    }
                    else if (pattern == 1)
                    {
                        _hazards.Add(BossHazardShape.Cone(Position, dir * -1f, 3.5f, 85f));
                    }
                    else
                    {
                        _hazards.Add(BossHazardShape.Circle(target, 2.2f));
                    }

                    break;

                case MinibossKind.TripodCauldron:
                    // 홈 따라 붓기(평행 2홈) / 세 발 담금질(원 2개) / 뚜껑 튀기기(원)
                    if (pattern == 0)
                    {
                        var side = new CombatVector(-dir.Z, dir.X);
                        _hazards.Add(BossHazardShape.Band(Position + (side * 1.8f), dir, 4.2f, 0.8f));
                        _hazards.Add(BossHazardShape.Band(Position - (side * 1.8f), dir, 4.2f, 0.8f));
                    }
                    else if (pattern == 1)
                    {
                        _hazards.Add(BossHazardShape.Circle(target, 1.6f));
                        _hazards.Add(BossHazardShape.Circle(Position + (dir * 2.2f), 1.6f));
                    }
                    else
                    {
                        _hazards.Add(BossHazardShape.Circle(target, 2.5f));
                    }

                    break;

                case MinibossKind.NetOctopus:
                    // 말뚝 빨랫줄(가로 띠) / 통발 뒤집기(원) / 여울 들이켜기(부채꼴)
                    if (pattern == 0)
                    {
                        _hazards.Add(BossHazardShape.Band(target, new CombatVector(-dir.Z, dir.X), 4.6f, 0.9f));
                    }
                    else if (pattern == 1)
                    {
                        _hazards.Add(BossHazardShape.Circle(target, 2.0f));
                    }
                    else
                    {
                        _hazards.Add(BossHazardShape.Cone(Position, dir, 4.0f, 55f));
                    }

                    break;

                case MinibossKind.AwningCamel:
                    // 차양 부채질(반원) / 낙인 발굽(원 2개) / 짐끈 휘돌리기(링)
                    if (pattern == 0)
                    {
                        _hazards.Add(BossHazardShape.Cone(Position, dir, 4.0f, 80f));
                    }
                    else if (pattern == 1)
                    {
                        _hazards.Add(BossHazardShape.Circle(target, 1.8f));
                        _hazards.Add(BossHazardShape.Circle(Position + (dir * 3.0f), 1.8f));
                    }
                    else
                    {
                        _hazards.Add(BossHazardShape.Ring(Position, 2.2f, 4.5f));
                    }

                    break;

                case MinibossKind.OffbeatBellkeeper:
                    // 첫 박과 쉼표(엇박 2띠) / 벽종 응답(직선) / 빈 종 덮기(원)
                    if (pattern == 0)
                    {
                        var side = new CombatVector(-dir.Z, dir.X);
                        _hazards.Add(BossHazardShape.Band(Position + (side * 2.0f), dir, 4.5f, 1.0f));
                    }
                    else if (pattern == 1)
                    {
                        _hazards.Add(BossHazardShape.Band(target, dir, 4.8f, 0.85f));
                    }
                    else
                    {
                        _hazards.Add(BossHazardShape.Circle(target, 2.3f));
                    }

                    break;

                case MinibossKind.CapDancer:
                    // 낮은 갓돌림(반원) / 포자 행렬(좁은 직선) / 뒤집힌 우산(고리)
                    if (pattern == 0)
                    {
                        _hazards.Add(BossHazardShape.Cone(Position, dir, 3.6f, 85f));
                    }
                    else if (pattern == 1)
                    {
                        _hazards.Add(BossHazardShape.Band(Position + (dir * 3.0f), dir, 3.8f, 1.0f));
                    }
                    else
                    {
                        _hazards.Add(BossHazardShape.Ring(Position, 1.8f, 4.2f));
                    }

                    break;
            }
        }
    }
}
