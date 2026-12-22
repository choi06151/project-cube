using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Loot;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 월드 바닥 주무기 픽업(시드 배치 + 무기 교체 드롭)을 관리한다.
    /// </summary>
    internal sealed class WorldPickupField
    {
        // 윗면(기동) 파츠는 눕혀 놓은 판이라 땅에 붙어 보이기 쉬워 더 높이 띄운다. PROVISIONAL(확정 아님).
        private const float FlatPlateLift = 0.22f;
        private const float SpawnDistance = 32f;
        private const float DespawnDistance = 44f;

        private readonly List<PickupEntry> _entries = new();

        // 놓일 자리의 지면 높이는 처음 읽을 때 둘레 타일을 통째로 계산해(타일마다 50~250ms) 면 전체를 한꺼번에 읽으면 십 초 가까이 멈춘다.
        // 그래서 진입 때는 열만 구해 두고, 플레이어가 가까이 오면 한 번에 하나씩 높이를 읽어 확정한다.
        private readonly List<PendingSpot> _pending = new();

        private sealed class PendingSpot
        {
            public WeaponSpawnSpot Spot;
            public int U;
            public int V;
            public Vector3 Column;
        }
        private readonly HashSet<string> _takenIds = new();
        private SlotExplorer _explorer;
        private Transform _parent;
        private Sprite _branchFallback;
        private int _dynamicId;

        public sealed class PickupEntry
        {
            public string Id;
            public Weapon Weapon;
            public Vector3 Ground;

            /// <summary>놓인 자리 땅의 바깥 방향. 큐브 윗면이 아니면 세계 위쪽과 다르다.</summary>
            public Vector3 Up = Vector3.up;
            public WeaponPickup Actor;
            public bool AlwaysVisible;

            /// <summary>여행자의 직검. 무기 목록에 없으므로 <see cref="Weapon"/> 은 맨손으로 둔다.</summary>
            public bool IsSword;

            /// <summary>삼면 코어 파츠면 그 군계. 무기 픽업은 null.</summary>
            public BiomeKind? CorePart;

            /// <summary><see cref="CorePart"/> 를 끼울 면.</summary>
            public TriCoreFace CoreFace;
        }

        /// <summary>바닥에 놓인 직검의 그림을 가져온다. 플레이어가 생긴 뒤에만 읽을 수 있어 함수로 받는다.</summary>
        public System.Func<Sprite> SwordIcon { get; set; }

        public PickupEntry Reachable { get; private set; }

        /// <summary><see cref="Reachable"/> 까지 땅을 따라 잰 거리.</summary>
        public float ReachableDistance { get; private set; }

        // 지금 딛고 있는 땅의 바깥 방향. 평지(작업장)에서는 세계 위쪽이다.
        private Vector3 StandingUp => _explorer != null ? _explorer.SurfaceNormal : Vector3.up;

        public void ResetRun()
        {
            ClearFace();
            _takenIds.Clear();
            _dynamicId = 0;
        }

        public void EnterFace(SlotExplorer explorer, Transform parent, IReadOnlyList<WeaponSpawnSpot> plan, Sprite branchFallback, Vector3 starterOrigin, bool placeStarters)
        {
            ClearFace();
            _explorer = explorer;
            _parent = parent;
            _branchFallback = branchFallback;

            if (placeStarters)
            {
                // 시작 지점에는 여행자의 직검 하나만 둔다(디렉터 요청 2026-12-21, 나뭇가지·돌 대체).
                AddStarter("starter-sword", Weapon.BareHands, starterOrigin, new Vector3(0f, 0f, -2f), true);
                // PROVISIONAL(확정 아님): 시험용 초원 파츠 둘(바람 도약·돌풍 방출)을 직검 양옆에 둔다.
                AddStarter("starter-core-grass", Weapon.BareHands, starterOrigin, new Vector3(2.5f, 0f, -1f), false, BiomeKind.Grass);
                AddStarter("starter-core-grass-skill", Weapon.BareHands, starterOrigin, new Vector3(-2.5f, 0f, -1f), false, BiomeKind.Grass, TriCoreFace.Skill);
                // PROVISIONAL(확정 아님): 시험용 숲 파츠 셋(덩굴 갈고리·올가미 덫·야행의 눈)을 앞줄에 둔다. 효과는 아직 없고 외형만 본다.
                AddStarter("starter-core-forest", Weapon.BareHands, starterOrigin, new Vector3(-2f, 0f, -3.5f), false, BiomeKind.Forest);
                AddStarter("starter-core-forest-skill", Weapon.BareHands, starterOrigin, new Vector3(0f, 0f, -4f), false, BiomeKind.Forest, TriCoreFace.Skill);
                AddStarter("starter-core-forest-fate", Weapon.BareHands, starterOrigin, new Vector3(2f, 0f, -3.5f), false, BiomeKind.Forest, TriCoreFace.Fate);
            }

            if (explorer == null || plan == null)
            {
                return;
            }

            for (int i = 0; i < plan.Count; i++)
            {
                WeaponSpawnSpot spot = plan[i];
                if (_takenIds.Contains(spot.Id))
                {
                    continue;
                }

                if (explorer.TryLocateColumn(spot.SourceCell, out int u, out int v))
                {
                    _pending.Add(new PendingSpot { Spot = spot, U = u, V = v, Column = explorer.ColumnPoint(u, v) });
                }
            }
        }

        // 가까워진 자리 하나의 높이를 읽어 지면 위에 놓인 것만 픽업으로 확정한다(프레임당 하나).
        private void ResolvePending(Vector3 playerPosition)
        {
            if (_explorer == null || _pending.Count == 0)
            {
                return;
            }

            Vector3 up = StandingUp;
            for (int i = 0; i < _pending.Count; i++)
            {
                PendingSpot pending = _pending[i];
                if (Vector3.ProjectOnPlane(pending.Column - playerPosition, up).magnitude > SpawnDistance)
                {
                    continue;
                }

                _pending.RemoveAt(i);
                WeaponSpawnSpot spot = pending.Spot;
                if (_explorer.TryLocate(spot.SourceCell, out int u, out int feet, out int v, out bool onTop) && onTop)
                {
                    Weapon weapon = WeaponCatalog.ById(spot.WeaponId);
                    if (weapon != null)
                    {
                        _entries.Add(new PickupEntry
                        {
                            Id = spot.Id,
                            Weapon = weapon,
                            Ground = _explorer.GroundPoint(u, feet, v),
                            Up = _explorer.GroundNormalAt(u, v),
                        });
                    }
                }

                return;
            }
        }

        public void DropWeapon(Weapon weapon, Vector3 position)
        {
            if (weapon == null || weapon == Weapon.BareHands || _parent == null)
            {
                return;
            }

            var entry = new PickupEntry
            {
                Id = $"drop-{++_dynamicId}",
                Weapon = weapon,
                Ground = position,
                Up = StandingUp,
                AlwaysVisible = true,
            };
            Spawn(entry);
            _entries.Add(entry);
        }

        /// <summary>교체되어 빠진 코어 파츠.</summary>
        public void DropCorePart(TriCoreFace face, BiomeKind part, Vector3 position)
        {
            if (_parent == null)
            {
                return;
            }

            var entry = new PickupEntry
            {
                Id = $"drop-{++_dynamicId}",
                Weapon = Weapon.BareHands,
                Ground = position,
                Up = StandingUp,
                AlwaysVisible = true,
                CorePart = part,
                CoreFace = face,
            };
            Spawn(entry);
            _entries.Add(entry);
        }

        /// <summary>다른 무기를 주워 내려놓은 직검.</summary>
        public void DropSword(Vector3 position)
        {
            if (_parent == null)
            {
                return;
            }

            var entry = new PickupEntry
            {
                Id = $"drop-{++_dynamicId}",
                Weapon = Weapon.BareHands,
                Ground = position,
                Up = StandingUp,
                AlwaysVisible = true,
                IsSword = true,
            };
            Spawn(entry);
            _entries.Add(entry);
        }

        public void MarkTaken(PickupEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            _takenIds.Add(entry.Id);
            if (entry.Actor != null)
            {
                entry.Actor.Take();
                Object.Destroy(entry.Actor.gameObject);
                entry.Actor = null;
            }

            _entries.Remove(entry);
            if (Reachable == entry)
            {
                Reachable = null;
            }
        }

        public void Tick(Vector3 playerPosition, bool playerDead)
        {
            ResolvePending(playerPosition);
            Reachable = null;
            float nearest = float.MaxValue;
            Vector3 up = StandingUp;
            for (int i = 0; i < _entries.Count; i++)
            {
                PickupEntry entry = _entries[i];
                Vector3 offset = entry.Ground - playerPosition;
                float dist = Vector3.ProjectOnPlane(offset, up).magnitude;
                if (entry.Actor == null)
                {
                    if (entry.AlwaysVisible || dist <= SpawnDistance)
                    {
                        Spawn(entry);
                    }
                }
                else if (!entry.AlwaysVisible && dist > DespawnDistance)
                {
                    Despawn(entry);
                }

                if (entry.Actor == null)
                {
                    continue;
                }

                bool inReach = !playerDead && entry.Actor.Available && dist <= WeaponSlot.PickUpDistance
                    && Mathf.Abs(Vector3.Dot(offset, up)) <= 1.5f;
                entry.Actor.SetHighlighted(false);
                if (inReach && dist < nearest)
                {
                    nearest = dist;
                    Reachable = entry;
                    ReachableDistance = dist;
                }
            }

            if (Reachable != null && Reachable.Actor != null)
            {
                Reachable.Actor.SetHighlighted(true);
            }
        }

        public void ClearFace()
        {
            foreach (PickupEntry entry in _entries)
            {
                Despawn(entry);
            }

            _entries.Clear();
            _pending.Clear();
            _explorer = null;
            Reachable = null;
        }

        // offset 은 윗면 기준이다. 다른 면에서는 그 면의 땅을 따라 눕혀 같은 거리에 놓는다.
        private void AddStarter(string id, Weapon weapon, Vector3 origin, Vector3 offset, bool isSword, BiomeKind? corePart = null, TriCoreFace coreFace = TriCoreFace.Mobility)
        {
            if (_takenIds.Contains(id) || weapon == null)
            {
                return;
            }

            Vector3 up = StandingUp;
            Vector3 position = origin + (Quaternion.FromToRotation(Vector3.up, up) * offset);
            if (_explorer != null && _explorer.TryColumnNear(position, out int u, out int v)
                && _explorer.TrySurfaceGroundPoint(u, v, out Vector3 ground))
            {
                position = ground;
                up = _explorer.GroundNormalAt(u, v);
            }

            _entries.Add(new PickupEntry
            {
                Id = id,
                Weapon = weapon,
                Ground = position,
                Up = up,
                AlwaysVisible = true,
                IsSword = isSword,
                CorePart = corePart,
                CoreFace = coreFace,
            });
        }

        private void Spawn(PickupEntry entry)
        {
            var actor = new GameObject($"Weapon_{entry.Weapon.Id}_{entry.Id}").AddComponent<WeaponPickup>();
            actor.transform.SetParent(_parent, false);
            actor.transform.SetPositionAndRotation(entry.Ground, Quaternion.FromToRotation(Vector3.up, entry.Up));
            if (entry.CorePart is { } part)
            {
                var ramp = (CoreRamp)(int)part;
                actor.ConfigureFloatingPart(CorePlateArt.Frames(ramp, (int)entry.CoreFace), CorePlateArt.Glow(ramp), entry.CoreFace == TriCoreFace.Mobility ? FlatPlateLift : 0f); // 문양판이 높이 뜬다(디렉터 요청 2026-12-21)
            }
            else if (entry.IsSword)
            {
                actor.ConfigureIcon(SwordIcon?.Invoke());
            }
            else
            {
                actor.Configure(entry.Weapon, _branchFallback);
            }

            actor.Place();
            entry.Actor = actor;
        }

        private static void Despawn(PickupEntry entry)
        {
            if (entry.Actor != null)
            {
                Object.Destroy(entry.Actor.gameObject);
                entry.Actor = null;
            }
        }
    }
}
