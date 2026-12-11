using CUBE.Combat;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 날아가는 발사체 하나의 화면 표시. 판정은 <see cref="Projectile"/> 의 지면 좌표이고 바닥 그림자가 그 위치를 알려 준다.
    /// 쏜 적이 아니라 <see cref="CombatArena"/> 가 갖고 있어 적이 죽어도 남는다.
    /// </summary>
    public sealed class ProjectileView
    {
        // PROVISIONAL(확정 아님)
        private const float PixelsPerUnit = 28f;
        private const float FlightHeight = 0.55f;
        private const float DepthLift = 0.8f;
        private const float ShadowScale = 0.35f;
        private const float KnockSeconds = 0.35f;
        private const float KnockSpeed = 6f;
        private const float KnockRise = 1.2f;

        private readonly GameObject _root;
        private readonly SpriteRenderer _body;
        private readonly SpriteRenderer _shadow;
        private readonly Camera _camera;
        private readonly float _groundY;
        private Vector3 _knockStart;
        private Vector3 _knockDirection;
        private float _knockTime;

        /// <param name="groundY">발사체가 날아가는 지면의 높이. 평평한 시험 바닥은 0, 지형 위 싸움터는 그 평지의 높이다.</param>
        public ProjectileView(Projectile projectile, Texture2D texture, Texture2D shadowTexture, Camera camera, float groundY = 0f)
        {
            _groundY = groundY;
            Projectile = projectile;
            _camera = camera;
            _root = new GameObject("Seed");
            _body = Child("Body", texture);
            _shadow = Child("Shadow", shadowTexture);
            _shadow.sortingOrder = GroundSorting.GroundLayer;
            _shadow.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            _shadow.transform.localScale = Vector3.one * ShadowScale;
            Render();
        }

        public Projectile Projectile { get; }

        public void Render()
        {
            Place(new Vector3(Projectile.Position.X, _groundY, Projectile.Position.Z), FlightHeight);
        }

        private void Place(Vector3 ground, float height)
        {
            Quaternion view = _camera.transform.rotation;
            _body.transform.SetPositionAndRotation(
                ground + Vector3.up * height + view * (Vector3.back * DepthLift), view);
            _body.sortingOrder = GroundSorting.Order(ground, _camera);
            _shadow.transform.position = ground + Vector3.up * 0.015f;
        }

        /// <summary>쳐내진 발사체는 판정 없이 휘두른 방향으로 튕겨 나가며 사라진다.</summary>
        public void Knock(CombatVector direction)
        {
            _knockStart = new Vector3(Projectile.Position.X, _groundY, Projectile.Position.Z);
            _knockDirection = new Vector3(direction.X, 0f, direction.Z);
            _knockTime = 0f;
            _body.color = Color.white;
        }

        /// <summary>튕겨 나가는 모습을 진행한다. 다 사라졌으면 false.</summary>
        public bool Fly(float deltaTime)
        {
            _knockTime += deltaTime;
            float progress = _knockTime / KnockSeconds;
            if (progress >= 1f)
            {
                return false;
            }

            Vector3 ground = _knockStart + _knockDirection * (KnockSpeed * _knockTime);
            Place(ground, FlightHeight + KnockRise * progress);
            _body.transform.Rotate(0f, 0f, 900f * _knockTime, Space.Self);
            _body.color = new Color(1f, 1f, 1f, 1f - progress);
            _shadow.color = _body.color;
            return true;
        }

        public void Destroy()
        {
            // 장면이 닫히는 중이면 이미 함께 지워졌다.
            if (_root == null)
            {
                return;
            }

            Object.Destroy(_body.sprite);
            Object.Destroy(_shadow.sprite);
            Object.Destroy(_root);
        }

        private SpriteRenderer Child(string name, Texture2D texture)
        {
            var child = new GameObject(name);
            child.transform.SetParent(_root.transform, false);
            var renderer = child.AddComponent<SpriteRenderer>();
            var rect = new Rect(0f, 0f, texture.width, texture.height);
            renderer.sprite = Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f), PixelsPerUnit, 0, SpriteMeshType.FullRect);
            return renderer;
        }
    }
}
