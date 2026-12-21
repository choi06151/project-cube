using CUBE.Player;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 대시 연출: 질주 중 지나간 자리에 옅어지는 잔상을 남기고, 출발과 제동 때 바닥 먼지를 낸다. 판정에는 관여하지 않는다.
    /// 아래 수치는 모두 PROVISIONAL(확정 아님) 시험값이다.
    /// </summary>
    public sealed class PlayerDashTrail
    {
        private const int GhostCount = 6;
        private const float GhostSpacing = 0.035f;
        private const float GhostLife = 0.2f;
        private const int DustFrames = 6;
        private const float DustFrameSeconds = 0.05f;
        private const float DustPixelsPerUnit = 24f;
        private const float AlphaSteps = 4f;

        private static readonly Color GhostTint = new(0.55f, 0.62f, 1f, 0.6f);

        private readonly SpriteRenderer[] _ghosts = new SpriteRenderer[GhostCount];
        private readonly float[] _ghostAge = new float[GhostCount];
        private readonly SpriteRenderer[] _dust = new SpriteRenderer[2]; // 0 = 출발, 1 = 제동
        private readonly float[] _dustAge = { float.MaxValue, float.MaxValue };
        private readonly Sprite[] _dustSprites = new Sprite[DustFrames];
        private PlayerAction _previous = PlayerAction.Idle;
        private float _sinceGhost;
        private int _next;

        public PlayerDashTrail(Transform parent, Texture2D dustStrip)
        {
            int width = dustStrip.width / DustFrames;
            for (int i = 0; i < DustFrames; i++)
            {
                var rect = new Rect(i * width, 0, width, dustStrip.height);
                _dustSprites[i] = Sprite.Create(dustStrip, rect, new Vector2(0.5f, 0.2f), DustPixelsPerUnit, 0, SpriteMeshType.FullRect);
            }

            for (int i = 0; i < GhostCount; i++)
            {
                _ghosts[i] = Create(parent, "DashGhost");
                _ghostAge[i] = float.MaxValue;
            }

            for (int i = 0; i < _dust.Length; i++)
            {
                _dust[i] = Create(parent, "DashDust");
            }
        }

        /// <summary>플레이어 그림을 배치한 뒤 매 프레임 부른다.</summary>
        public void Tick(SpriteRenderer hero, PlayerAction action, Vector3 feet, Vector3 up, Camera camera, float deltaTime)
        {
            if (action != _previous)
            {
                if (action == PlayerAction.DashStart)
                {
                    Puff(0, feet + (up * 0.05f), camera, hero.sortingOrder);
                }
                else if (action == PlayerAction.DashEnd)
                {
                    Puff(1, feet + (up * 0.05f), camera, hero.sortingOrder);
                }

                _previous = action;
                _sinceGhost = GhostSpacing; // 질주 첫 프레임부터 남긴다
            }

            _sinceGhost += deltaTime;
            if (action == PlayerAction.Cloud && _sinceGhost >= GhostSpacing)
            {
                _sinceGhost = 0f;
                SpriteRenderer ghost = _ghosts[_next];
                ghost.sprite = hero.sprite;
                ghost.transform.SetPositionAndRotation(hero.transform.position, hero.transform.rotation);
                ghost.transform.localScale = hero.transform.localScale;
                ghost.sortingOrder = hero.sortingOrder - 1;
                _ghostAge[_next] = 0f;
                _next = (_next + 1) % GhostCount;
            }

            for (int i = 0; i < GhostCount; i++)
            {
                _ghostAge[i] += deltaTime;
                float left = 1f - (_ghostAge[i] / GhostLife);
                _ghosts[i].enabled = left > 0f && hero.enabled;
                if (left > 0f)
                {
                    Color color = GhostTint;
                    color.a *= Mathf.Ceil(left * AlphaSteps) / AlphaSteps; // 도트 느낌이 남게 단계로 옅어진다
                    _ghosts[i].color = color;
                }
            }

            for (int i = 0; i < _dust.Length; i++)
            {
                _dustAge[i] += deltaTime;
                int frame = (int)Mathf.Min(_dustAge[i] / DustFrameSeconds, DustFrames);
                _dust[i].enabled = frame < DustFrames;
                if (frame < DustFrames)
                {
                    _dust[i].sprite = _dustSprites[frame];
                }
            }
        }

        public void Dispose()
        {
            foreach (SpriteRenderer renderer in _ghosts)
            {
                if (renderer != null)
                {
                    Object.Destroy(renderer.transform.parent.gameObject);
                }
            }

            foreach (SpriteRenderer renderer in _dust)
            {
                if (renderer != null)
                {
                    Object.Destroy(renderer.transform.parent.gameObject);
                }
            }

            foreach (Sprite sprite in _dustSprites)
            {
                Object.Destroy(sprite);
            }
        }

        // 이름 "Bb": 조명 보정(MeadowV3Rig.ScanSprites)이 색을 덮어쓰지 않는다. tag 는 계층에서 알아보기 위한 부모 이름이다.
        private static SpriteRenderer Create(Transform parent, string tag)
        {
            var holder = new GameObject(tag);
            holder.transform.SetParent(parent, false);
            var go = new GameObject("Bb");
            go.transform.SetParent(holder.transform, false);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.enabled = false;
            return renderer;
        }

        private void Puff(int slot, Vector3 position, Camera camera, int sortingOrder)
        {
            _dustAge[slot] = 0f;
            _dust[slot].transform.SetPositionAndRotation(position, camera.transform.rotation);
            _dust[slot].sortingOrder = sortingOrder + 1;
        }
    }
}
