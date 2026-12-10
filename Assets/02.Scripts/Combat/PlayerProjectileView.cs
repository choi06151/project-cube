using CUBE.Combat;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 플레이어가 던진 주무기·파편 투사체의 큐브 비주얼.
    /// 감긴 줄돌(W007)은 플레이어와 돌 사이를 얇은 줄 큐브로 연결한다.
    /// </summary>
    public sealed class PlayerProjectileView
    {
        private readonly GameObject _root;
        private readonly GameObject _tether;
        private readonly Material _material;
        private readonly Material _tetherMaterial;
        private readonly float _groundY;

        public PlayerProjectileView(PlayerProjectile projectile, Transform parent, float groundY)
        {
            Projectile = projectile;
            _groundY = groundY;

            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            _material = new Material(shader);
            Color color = WeaponVisualCatalog.ColorOf(projectile.Weapon);
            _material.SetColor("_BaseColor", color);
            _material.color = color;

            _root = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _root.name = $"Thrown_{projectile.Weapon.Id}";
            Object.Destroy(_root.GetComponent<Collider>());
            _root.transform.SetParent(parent, false);
            float size = projectile.IsShard ? 0.18f : 0.34f;
            _root.transform.localScale = new Vector3(size, size, size);
            _root.GetComponent<Renderer>().sharedMaterial = _material;

            if (projectile.Weapon.ConsumeKind == WeaponConsumeKind.Returnable && !projectile.IsShard)
            {
                _tetherMaterial = new Material(shader);
                _tetherMaterial.SetColor("_BaseColor", new Color(0.85f, 0.82f, 0.72f, 1f));
                _tether = GameObject.CreatePrimitive(PrimitiveType.Cube);
                _tether.name = "SlingTether";
                Object.Destroy(_tether.GetComponent<Collider>());
                _tether.transform.SetParent(parent, false);
                _tether.GetComponent<Renderer>().sharedMaterial = _tetherMaterial;
            }
        }

        public PlayerProjectile Projectile { get; }

        public void Sync(Vector3 ownerPosition, float deltaTime)
        {
            Vector3 world = new(Projectile.Position.X, _groundY + 0.45f, Projectile.Position.Z);
            _root.transform.position = world;
            _root.transform.Rotate(0f, 360f * deltaTime, 180f * deltaTime, Space.Self);

            if (_tether != null)
            {
                Vector3 start = new(ownerPosition.x, _groundY + 0.45f, ownerPosition.z);
                Vector3 diff = world - start;
                float len = diff.magnitude;
                _tether.transform.position = (start + world) * 0.5f;
                if (len > 0.01f)
                {
                    _tether.transform.rotation = Quaternion.LookRotation(diff / len, Vector3.up);
                }

                _tether.transform.localScale = new Vector3(0.05f, 0.05f, len);
            }
        }

        public void Destroy()
        {
            if (_root != null)
            {
                Object.Destroy(_root);
            }

            if (_tether != null)
            {
                Object.Destroy(_tether);
            }

            if (_material != null)
            {
                Object.Destroy(_material);
            }

            if (_tetherMaterial != null)
            {
                Object.Destroy(_tetherMaterial);
            }
        }
    }
}
