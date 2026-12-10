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
        private Transform _parent;
        private Sprite _branchFallback;
        private int _dynamicId;

        public sealed class PickupEntry
        {
            public string Id;
            public Weapon Weapon;
            public int Durability = -1;
            public Vector3 Ground;
            public WeaponPickup Actor;
            public bool AlwaysVisible;
        }

        public PickupEntry Reachable { get; private set; }

        public void ResetRun()
        {
            ClearFace();
            _takenIds.Clear();
            _dynamicId = 0;
        }

        public void EnterFace(SlotExplorer explorer, Transform parent, IReadOnlyList<WeaponSpawnSpot> plan, Sprite branchFallback, Vector3 starterOrigin, bool placeStarters)
        {
            ClearFace();
            _parent = parent;
            _branchFallback = branchFallback;

            if (placeStarters)
            {
                Vector3 branchSpot = starterOrigin + (new Vector3(-1f, 0f, -1f).normalized * 2.0f);
                Vector3 rockSpot = starterOrigin + (new Vector3(1f, 0f, -1f).normalized * 2.2f);
                AddStarter("starter-branch", WeaponCatalog.ById("W002"), explorer != null ? explorer.SnapToGround(branchSpot) : branchSpot);
                AddStarter("starter-rock", WeaponCatalog.ById("W001"), explorer != null ? explorer.SnapToGround(rockSpot) : rockSpot);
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
            for (int i = 0; i < _entries.Count; i++)
            {
                PickupEntry entry = _entries[i];
                Vector3 flat = entry.Ground - playerPosition;
                flat.y = 0f;
                float dist = flat.magnitude;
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
                    && Mathf.Abs(entry.Ground.y - playerPosition.y) <= 1.5f;
                entry.Actor.SetHighlighted(false);
                if (inReach && dist < nearest)
                {
                    nearest = dist;
                    Reachable = entry;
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
            Reachable = null;
        }

        private void AddStarter(string id, Weapon weapon, Vector3 position)
        {
            if (_takenIds.Contains(id) || weapon == null)
            {
                return;
            }

            _entries.Add(new PickupEntry
            {
                Id = id,
                Weapon = weapon,
                Ground = position,
                AlwaysVisible = true,
            });
        }

        private void Spawn(PickupEntry entry)
        {
            var actor = new GameObject($"Weapon_{entry.Weapon.Id}_{entry.Id}").AddComponent<WeaponPickup>();
            actor.transform.SetParent(_parent, false);
            actor.transform.position = entry.Ground;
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
