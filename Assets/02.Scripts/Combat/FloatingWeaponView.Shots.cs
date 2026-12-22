using System.Collections.Generic;
using CUBE.Player;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>동작 무기가 쏘거나 깔아 둔 것의 그림. 자리와 나이는 부르는 쪽이 정한다.</summary>
    public sealed partial class FloatingWeaponView
    {
        private const float ShotDepth = 0.3f;
        private const float GroundShotDepth = 0.12f;
        private const float OctantDegrees = 45f;

        private readonly List<SpriteRenderer> _shotLayers = new();
        private int _shotsShown;

        /// <summary>그림 하나가 끝까지 도는 시간(초).</summary>
        public float ShotSeconds(int art) => _data.shotArts[art].frames / Mathf.Max(1f, _data.shotArts[art].fps);

        /// <summary>이번 프레임의 쏜 것 그리기를 시작한다.</summary>
        public void BeginShots() => _shotsShown = 0;

        /// <summary>쏜 것 하나를 그린다.</summary>
        /// <param name="ground">발밑 땅의 자리.</param>
        /// <param name="direction">나아가는 쪽(땅 위).</param>
        /// <param name="height">뜬 높이(도트).</param>
        /// <param name="grow">크기 배율. 놓인 자리를 중심으로 커진다.</param>
        public void ShowShot(int art, Vector3 ground, Vector3 direction, float height, float age, SpriteRenderer body, Camera camera, float grow = 1f)
        {
            ShotArt data = _data.shotArts[art];
            Quaternion view = camera.transform.rotation;
            int octant = 0;
            float turn = 0f;
            if (data.directions == EightWay.Count)
            {
                float heading = Mathf.Atan2(Vector3.Dot(direction, view * Vector3.up), Vector3.Dot(direction, view * Vector3.right)) * Mathf.Rad2Deg;
                int nearest = Mathf.RoundToInt(heading / OctantDegrees);
                turn = heading - (nearest * OctantDegrees);
                octant = ((nearest % EightWay.Count) + EightWay.Count) % EightWay.Count;
            }

            int step = (int)(age * data.fps);
            int frame = data.loop ? step % data.frames : Mathf.Min(step, data.frames - 1);
            float unit = body.transform.lossyScale.x / PixelsPerUnit;
            Vector3 at = ground + (view * (Vector3.up * (height * unit)));
            Show(NextShotLayer(data.ground), data.pieces[(octant * data.frames) + frame], at, body, camera,
                data.ground ? GroundShotDepth : ShotDepth, Vector3.zero, turn, grow, grow, Vector2.zero);
        }

        /// <summary>남은 그림 칸을 감춘다.</summary>
        public void EndShots()
        {
            for (int i = _shotsShown; i < _shotLayers.Count; i++)
            {
                _shotLayers[i].enabled = false;
            }
        }

        private SpriteRenderer NextShotLayer(bool ground)
        {
            if (_shotsShown == _shotLayers.Count)
            {
                _shotLayers.Add(CreateLayer("WeaponShot", _material));
            }

            SpriteRenderer layer = _shotLayers[_shotsShown++];
            // 바닥에 깔린 것은 궤적과 같은 순서로 먼저 그려 몸을 덮지 않는다.
            layer.sharedMaterial = ground ? _slashMaterial : _material;
            return layer;
        }
    }
}
