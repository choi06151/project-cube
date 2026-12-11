using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Loot;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 월드 바닥 주무기 픽업(시드 배치 + 무기 교체 드롭)을 관리한다.
    /// </summary>
    internal sealed class WorldPickupField
    {
        private const float SpawnDistance = 32f;
        private const float DespawnDistance = 44f;

        private readonly List<PickupEntry> _entries = new();
        private readonly HashSet<string> _takenIds = new();
        private SlotExplorer _explorer;
        private Transform _parent;
        private Sprite _branchFallback;
        private int _dynamicId;

        public sealed class PickupEntry
        {
            public string Id;
            public Weapon Weapon;
            public int Durability = -1;
            public Vector3 Ground;

            /// <summary>놓인 자리 땅의 바깥 방향. 큐브 윗면이 아니면 세계 위쪽과 다르다.</summary>
            public Vector3 Up = Vector3.up;
            public WeaponPickup Actor;
            public bool AlwaysVisible;
        }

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
                AddStarter("starter-branch", WeaponCatalog.ById("W002"), starterOrigin, new Vector3(-1f, 0f, -1f).normalized * 2.0f);
                AddStarter("starter-rock", WeaponCatalog.ById("W001"), starterOrigin, new Vector3(1f, 0f, -1f).normalized * 2.2f);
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

                if (explorer.TryLocate(spot.SourceCell, out int u, out int feet, out int v, out bool onTop) && onTop)
                {
                    Weapon weapon = WeaponCatalog.ById(spot.WeaponId);
                    if (weapon != null)
                    {
                        _entries.Add(new PickupEntry
                        {
                            Id = spot.Id,
                            Weapon = weapon,
                            Ground = explorer.GroundPoint(u, feet, v),
                            Up = explorer.GroundNormalAt(u, v),
                        });
                    }
                }
            }
        }

        public void DropWeapon(Weapon weapon, int durability, Vector3 position)
        {
            if (weapon == null || weapon == Weapon.BareHands || _parent == null)
            {
                return;
            }

            var entry = new PickupEntry
            {
                Id = $"drop-{++_dynamicId}",
                Weapon = weapon,
                Durability = durability,
                Ground = position,
                Up = StandingUp,
                AlwaysVisible = true,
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
            _explorer = null;
            Reachable = null;
        }

        // offset 은 윗면 기준이다. 다른 면에서는 그 면의 땅을 따라 눕혀 같은 거리에 놓는다.
        private void AddStarter(string id, Weapon weapon, Vector3 origin, Vector3 offset)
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
            });
        }

        private void Spawn(PickupEntry entry)
        {
            var actor = new GameObject($"Weapon_{entry.Weapon.Id}_{entry.Id}").AddComponent<WeaponPickup>();
            actor.transform.SetParent(_parent, false);
            actor.transform.SetPositionAndRotation(entry.Ground, Quaternion.FromToRotation(Vector3.up, entry.Up));
            actor.Configure(entry.Weapon, _branchFallback, entry.Durability);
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
