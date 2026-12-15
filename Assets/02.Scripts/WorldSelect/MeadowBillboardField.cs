using System.Collections.Generic;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 초원 시안 v3의 2D 도트 빌보드를 매 프레임 카메라 쪽으로 돌리고, 플레이어 앞을 가리는 큰 잎 층은 디더로 비워 준다.
    /// 평평하게 눕힌 접지 그림자는 돌리지 않는다. PROVISIONAL(확정 아님): 페이드 반경·최소 농도는 시험값.
    /// </summary>
    public sealed class MeadowBillboardField : MonoBehaviour
    {
        private const float FadeRadius = 0.16f;
        private const float MinimumAlpha = 0.28f;

        // 바람: 돌풍 앞면이 GustPeriod 초마다 한 번 들판을 GustSpeed 로 쓸고 지나간다. 앞면이 닿은 풀은 짧게 흔들리다 잦아든다.
        // PROVISIONAL(확정 아님): 주기·속도·각도·감쇠는 시험값이다.
        private const float GustPeriod = 7.5f;
        private const float GustSpeed = 7f;
        private const float GustLength = 1.6f;
        private const float GustDamping = 2.6f;
        private const float GustWobble = 10f;
        private const float GustMaxDegrees = 9f;
        private static readonly Vector2 GustDirection = new(0.8f, 0.6f);
        // 돌풍 사이에도 풀이 천천히 숨 쉬듯 흔들린다(들판을 건너가는 잔물결). PROVISIONAL(확정 아님).
        private const float IdleDegrees = 1.6f;
        private const float IdleSpeed = 1.3f;
        private const float IdleWaveLength = 0.55f;

        // 탐험 화면에 붙기 전(Focus 가 없을 때)의 기본 상태: 플레이어가 없으니 아무것도 비우지 않는다. 쓰는 곳이 없어 값이 바뀌지 않는다.
        private static readonly BillboardFocus Idle = new();

        private readonly List<Entry> _entries = new();
        private readonly List<TreeFadeGroup> _trees = new();

        /// <summary>플레이어·날씨 상태. 탐험 화면이 넣는다(<see cref="SlotExplorer.BillboardFocus"/>).</summary>
        public BillboardFocus Focus { get; set; }

        private BillboardFocus State => Focus ?? Idle;

        // 플레이어 발보다 이만큼(화면 높이 비율) 더 아래에 밑동이 있어야 카메라 쪽으로 본다. 바로 옆 나무까지 비우지 않게 둔다. PROVISIONAL(확정 아님).
        private const float ForegroundMargin = 0.05f;

        // 카메라 쪽 나무를 비우는 범위: 밑동이 캐릭터 발에서 이 거리(월드) 안이어야 한다. PROVISIONAL(확정 아님).
        private const float NearHeroDistance = 5.5f;

        /// <summary>나무 한 그루를 등록한다. 플레이어를 가리면 통째로 반투명해진다.</summary>
        public void RegisterTree(TreeFadeGroup tree)
        {
            _trees.Add(tree);
        }

        /// <summary>빌보드 하나를 등록한다.</summary>
        /// <param name="facing">true 면 카메라를 향해 돌린다(눕힌 그림자는 false).</param>
        /// <param name="fades">true 면 플레이어 앞을 가릴 때 디더로 비운다(수관 층).</param>
        /// <param name="tint">스프라이트 색 보정(알파는 무시한다).</param>
        public void Register(SpriteRenderer sprite, bool facing, bool fades, Color tint)
        {
            sprite.color = tint;
            // 땅에 발을 둔(피벗이 아래쪽) 풀·꽃·덤불만 흔든다. 수관 잎(피벗 가운데)과 그림자는 흔들지 않는다.
            bool sways = facing && !fades && sprite.sprite != null && sprite.sprite.pivot.y <= sprite.sprite.rect.height * 0.15f;
            Vector3 at = sprite.transform.position;
            float jitter = Mathf.Repeat((at.x * 12.9898f) + (at.z * 78.233f), 1f);
            _entries.Add(new Entry { Sprite = sprite, Facing = facing, Fades = fades, Alpha = 1f, Tint = tint, Sways = sways, Gain = 0.65f + (0.35f * jitter), Lag = jitter * 0.18f });
        }

        private void LateUpdate()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            Quaternion rotation = camera.transform.rotation;
            BillboardFocus state = State;
            TickTrees(camera, state);
            bool hasTarget = state.FadeTarget.HasValue;
            Vector3 targetViewport = hasTarget ? camera.WorldToViewportPoint(state.FadeTarget.Value) : Vector3.zero;
            bool wind = state.WindEnabled;
            float gustScale = state.GustScale;
            float aspect = (float)Screen.width / Mathf.Max(1, Screen.height);
            for (int i = _entries.Count - 1; i >= 0; i--)
            {
                Entry entry = _entries[i];
                if (entry.Sprite == null)
                {
                    _entries.RemoveAt(i);
                    continue;
                }

                // 화면 밖(지난 프레임에 어느 카메라에도 그려지지 않은) 빌보드는 돌리거나 비울 필요가 없다. 수천 개라 매 프레임 비용의 대부분이다.
                // 화면에 들어오는 첫 프레임만 이전 각도로 그려진다(카메라 각도는 거의 바뀌지 않는다).
                if (!entry.Sprite.isVisible)
                {
                    continue;
                }

                if (entry.Facing)
                {
                    entry.Sprite.transform.rotation = entry.Sways && wind
                        ? rotation * Quaternion.Euler(0f, 0f, GustDegrees(entry.Sprite.transform.position, Time.time - entry.Lag, gustScale) * entry.Gain)
                        : rotation;
                }

                if (!entry.Fades)
                {
                    continue;
                }

                float alpha = 1f;
                if (hasTarget)
                {
                    Vector3 viewport = camera.WorldToViewportPoint(entry.Sprite.transform.position);
                    // 카메라에 더 가까운(= 플레이어를 가릴 수 있는) 층만, 화면에서 플레이어와 가까울수록 비운다.
                    if (viewport.z > 0f && viewport.z < targetViewport.z + 1.5f)
                    {
                        float dx = (viewport.x - targetViewport.x) * aspect;
                        float dy = viewport.y - targetViewport.y;
                        float distance = Mathf.Sqrt((dx * dx) + (dy * dy));
                        alpha = Mathf.Lerp(MinimumAlpha, 1f, Mathf.Clamp01((distance - (FadeRadius * 0.5f)) / FadeRadius));
                    }
                }

                if (!Mathf.Approximately(alpha, entry.Alpha))
                {
                    entry.Alpha = alpha;
                    entry.Sprite.color = new Color(entry.Tint.r, entry.Tint.g, entry.Tint.b, alpha);
                }
            }
        }

        // 그 자리의 돌풍 기울기(도). 앞면이 지나간 뒤 GustLength 초 동안 감쇠 진동하고, 그 밖에는 0 이다. 돌풍마다 세기가 조금씩 다르다.
        private static float GustDegrees(Vector3 position, float time, float gustScale)
        {
            float along = (position.x * GustDirection.x) + (position.z * GustDirection.y);
            float sinceFront = time - (along / GustSpeed);
            float local = Mathf.Repeat(sinceFront, GustPeriod);
            if (local > GustLength)
            {
                return IdleDegrees * Mathf.Sin((time * IdleSpeed) - (along * IdleWaveLength));
            }

            float gust = Mathf.Floor(sinceFront / GustPeriod);
            float strength = 0.6f + (0.4f * Mathf.Repeat(gust * 0.618f, 1f));
            float idle = IdleDegrees * Mathf.Sin((time * IdleSpeed) - (along * IdleWaveLength));
            return idle + (GustMaxDegrees * gustScale * strength * Mathf.Exp(-local * GustDamping) * Mathf.Sin(local * GustWobble));
        }

        private void TickTrees(Camera camera, BillboardFocus state)
        {
            if (_trees.Count == 0)
            {
                return;
            }

            // 가슴 점은 실제 스프라이트 위치라 점프 높이가 들어 있다. 발(FadeTarget)은 지면 기준이므로 가슴도 같은 기준으로 내려 맞춘다.
            Vector3? chest = state.HeroChest.HasValue ? state.HeroChest.Value - state.AirLift : state.FadeTarget;
            Vector3 toCamera = Vector3.back;
            if (chest.HasValue)
            {
                toCamera = camera.orthographic
                    ? -camera.transform.forward
                    : (camera.transform.position - chest.Value).normalized;
            }

            float pad = Mathf.Max(0.1f, state.HeroHeight) * 0.3f;
            Vector3? feet = state.FadeTarget ?? chest;

            // 몸통 한 점만 보면 머리나 발만 가리는 나무를 놓친다. 발목·몸통·머리 세 점에서 카메라로 선을 그어 본다.
            Vector3 low = Vector3.zero;
            Vector3 head = Vector3.zero;
            if (chest.HasValue)
            {
                Vector3 rise = feet.HasValue ? chest.Value - feet.Value : Vector3.zero;
                low = chest.Value - (rise * 0.7f);
                head = chest.Value + (rise * 0.8f);
            }

            // 나무의 가림 구는 지형과 같은 내부 좌표다(확대 공간이 돌아가 있을 수 있다). 캐릭터 점을 그 좌표로 옮겨 잰다.
            Vector3 localChest = chest.HasValue ? transform.InverseTransformPoint(chest.Value) : Vector3.zero;
            Vector3 localHead = transform.InverseTransformPoint(head);
            Vector3 localLow = transform.InverseTransformPoint(low);
            Vector3 localToCamera = transform.InverseTransformDirection(toCamera);
            float heroScreenY = feet.HasValue ? camera.WorldToViewportPoint(feet.Value).y : 0f;
            bool foregroundOn = state.ForegroundFade && feet.HasValue;
            for (int i = _trees.Count - 1; i >= 0; i--)
            {
                TreeFadeGroup tree = _trees[i];
                if (!tree.IsAlive)
                {
                    _trees.RemoveAt(i);
                    continue;
                }

                bool foreground = false;
                if (foregroundOn)
                {
                    Vector3 groundWorld = transform.TransformPoint(tree.GroundPoint);
                    Vector3 base3 = camera.WorldToViewportPoint(groundWorld);
                    // 밑동이 화면 아래로 벗어난 나무도 수관은 화면에 걸리므로 아래쪽은 넉넉히 본다.
                    foreground = base3.z > 0f && base3.y < heroScreenY - ForegroundMargin && base3.y > -0.8f && base3.x > -0.3f && base3.x < 1.3f
                        && NearHero(groundWorld, feet.Value);
                }

                bool occluding = chest.HasValue
                    && (tree.Occludes(localChest, localToCamera, pad) || tree.Occludes(localHead, localToCamera, pad) || tree.Occludes(localLow, localToCamera, pad));
                tree.Tick(Time.deltaTime, occluding, foreground);
            }
        }

        // 나무 밑동이 캐릭터 발에서 NearHeroDistance(월드) 안인가.
        // 먼 카메라 쪽 나무까지 비우면 여러 그루가 겹쳐 화면이 뿌옇게 된다(디렉터 결정 2026-12-13: 캐릭터 가까운 나무만).
        // 화면 거리로 재면 수관이 큰 나무는 멀어도 걸려서 월드 거리로 잰다.
        private static bool NearHero(Vector3 groundPoint, Vector3 feet)
        {
            return (groundPoint - feet).sqrMagnitude < NearHeroDistance * NearHeroDistance;
        }

        private sealed class Entry
        {
            public SpriteRenderer Sprite;
            public bool Facing;
            public bool Fades;
            public float Alpha;
            public Color Tint;
            public bool Sways;
            public float Gain;
            public float Lag;
        }
    }
}
