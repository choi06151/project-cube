using CUBE.Combat;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 플레이어가 던진 주무기·쏜 촉·파편 하나의 화면 표시. 던진 무기는 원화 그대로 날아가고, 쏜 것과 파편은 무기 색의 촉으로 보인다.
    /// 회수형 무기는 플레이어와 얇은 줄로 잇는다.
    /// </summary>
    public sealed class PlayerProjectileView
    {
        // PROVISIONAL(확정 아님)
        private const float FlightHeight = 0.55f;
        private const float WaveLift = 0.04f;
        private const float DepthLift = 0.8f;
        private const float SpinDegreesPerSecond = 600f;
        private const float ShadowAlpha = 0.28f;

        private readonly GameObject _root;
        private readonly SpriteRenderer _body;
        private readonly SpriteRenderer _shadow;
        private readonly SpriteRenderer _tether;
        private readonly FlightLook _look;
        private float _spin;

        public PlayerProjectileView(PlayerProjectile projectile, Transform parent)
        {
            Projectile = projectile;
            _look = LookOf(projectile);
            _root = new GameObject($"Thrown_{projectile.Weapon.Id}");
            _root.transform.SetParent(parent, false);
            _body = Child("Body");
            _shadow = Child("Shadow");
            _shadow.sprite = PixelShapes.Ball(8);
            _shadow.color = new Color(0f, 0f, 0f, ShadowAlpha);
            _shadow.sortingOrder = GroundSorting.GroundLayer;
            _shadow.enabled = _look != FlightLook.Wave;
            if (_look == FlightLook.Bolt)
            {
                _body.sprite = projectile.IsShard ? PixelShapes.Bolt(8, 4) : PixelShapes.Bolt(13, 3);
                _body.color = WeaponVisualCatalog.ColorOf(projectile.Weapon);
            }
            else if (_look == FlightLook.Wave)
            {
                _body.sprite = PixelShapes.Fan(0.8f, 55f);
                _body.color = WeaponVisualCatalog.ColorOf(projectile.Weapon);
                _body.sortingOrder = GroundSorting.GroundLayer + 4;
            }

            if (projectile.Weapon.ConsumeKind == WeaponConsumeKind.Returnable && !projectile.IsShard)
            {
                _tether = Child("Tether");
                _tether.sprite = PixelShapes.Dot();
                _tether.color = Color.Lerp(WeaponVisualCatalog.ColorOf(projectile.Weapon), Color.white, 0.35f);
            }
        }

        private enum FlightLook
        {
            /// <summary>무기 원화가 빙글빙글 돈다.</summary>
            Spinning,

            /// <summary>무기 끝이 날아가는 쪽을 본다.</summary>
            Pointing,

            /// <summary>원화를 기울이지 않는다(썰매·그물·등대).</summary>
            Upright,

            /// <summary>작은 촉(쏜 것과 파편).</summary>
            Bolt,

            /// <summary>땅을 따라가는 충격.</summary>
            Wave,
        }

        public PlayerProjectile Projectile { get; }

        /// <param name="groundY">투척물 아래 땅 높이.</param>
        public void Sync(Vector3 ownerPosition, float groundY, Camera camera, float deltaTime)
        {
            var ground = new Vector3(Projectile.Position.X, groundY, Projectile.Position.Z);
            var direction = new Vector3(Projectile.Direction.X, 0f, Projectile.Direction.Z);
            Quaternion view = camera.transform.rotation;
            if (_look == FlightLook.Wave)
            {
                _body.transform.SetPositionAndRotation(
                    ground - (direction * 0.6f) + (Vector3.up * WaveLift), Quaternion.LookRotation(Vector3.down, direction));
                return;
            }

            float heading = Mathf.Atan2(Vector3.Dot(direction, view * Vector3.up), Vector3.Dot(direction, view * Vector3.right)) * Mathf.Rad2Deg;
            bool leftward = Mathf.Abs(Mathf.DeltaAngle(heading, 0f)) > 90f;
            switch (_look)
            {
                case FlightLook.Spinning:
                    _spin += (leftward ? 1f : -1f) * SpinDegreesPerSecond * deltaTime;
                    _body.sprite = RotatedWeaponSprites.Get(Projectile.Weapon, _spin, leftward);
                    break;
                case FlightLook.Pointing:
                    _body.sprite = RotatedWeaponSprites.Get(Projectile.Weapon, heading, leftward);
                    break;
                case FlightLook.Upright:
                    _body.sprite = RotatedWeaponSprites.Get(Projectile.Weapon, leftward ? 180f : 0f, leftward);
                    break;
            }

            // 구운 그림은 이미 방향이 들어 있어 화면과 나란히 세우고, 촉은 직접 돌린다.
            Quaternion rotation = _look == FlightLook.Bolt ? view * Quaternion.Euler(0f, 0f, heading) : view;
            Vector3 air = ground + (Vector3.up * FlightHeight) + (view * (Vector3.back * DepthLift));
            _body.transform.SetPositionAndRotation(air, rotation);
            _body.sortingOrder = GroundSorting.Order(ground, camera);
            _shadow.transform.SetPositionAndRotation(ground + (Vector3.up * 0.015f), Quaternion.Euler(90f, 0f, 0f));

            if (_tether != null)
            {
                Vector3 hand = ownerPosition + (Vector3.up * FlightHeight) + (view * (Vector3.back * DepthLift));
                StretchBetween(_tether, hand, air, view, 1f / WeaponVisualCatalog.PixelsPerUnit);
                _tether.sortingOrder = _body.sortingOrder - 1;
            }
        }

        public void Destroy()
        {
            if (_root != null)
            {
                Object.Destroy(_root);
            }
        }

        /// <summary>점 하나짜리 그림을 화면에서 두 자리를 잇는 선으로 늘린다.</summary>
        internal static void StretchBetween(SpriteRenderer line, Vector3 from, Vector3 to, Quaternion view, float width)
        {
            Vector3 flat = Quaternion.Inverse(view) * (to - from);
            float angle = Mathf.Atan2(flat.y, flat.x) * Mathf.Rad2Deg;
            float length = new Vector2(flat.x, flat.y).magnitude;
            line.transform.SetPositionAndRotation((from + to) * 0.5f, view * Quaternion.Euler(0f, 0f, angle));
            line.transform.localScale = new Vector3(length, width, 1f) * WeaponVisualCatalog.PixelsPerUnit;
        }

        private static FlightLook LookOf(PlayerProjectile projectile)
        {
            if (projectile.IsShard)
            {
                return projectile.Weapon.EffectKind == WeaponEffectKind.GroundWave ? FlightLook.Wave : FlightLook.Bolt;
            }

            return projectile.Weapon.EffectKind switch
            {
                WeaponEffectKind.ImpaleToWall => FlightLook.Pointing,
                WeaponEffectKind.SideSplit => FlightLook.Pointing,
                WeaponEffectKind.LowGlide => FlightLook.Upright,
                WeaponEffectKind.OpeningNet => FlightLook.Upright,
                WeaponEffectKind.LanternLure => FlightLook.Upright,
                _ => projectile.Weapon.ConsumeKind == WeaponConsumeKind.Launched ? FlightLook.Bolt : FlightLook.Spinning,
            };
        }

        private SpriteRenderer Child(string name)
        {
            var child = new GameObject(name);
            child.transform.SetParent(_root.transform, false);
            return child.AddComponent<SpriteRenderer>();
        }
    }
}
