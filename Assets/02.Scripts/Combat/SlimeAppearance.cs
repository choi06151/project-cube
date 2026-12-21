using System.Collections.Generic;
using CUBE.Combat;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 시험용 복셀 슬라임: 연두색 큐브, 등(뒤쪽 윗면)의 짧은 잔디, 앞면의 눈.
    /// 예고는 "앞으로 숙인 웅크림 + 치켜뜬 눈 + 노란 깜빡임", 착지 뒤 빈틈은 "납작하게 퍼짐 + 감은 눈 + 옅은 색"으로 구분한다.
    /// </summary>
    public sealed class SlimeAppearance : EnemyAppearance
    {
        // PROVISIONAL(확정 아님): 크기·색·자세 값은 시험용이다.
        private const float BodyHeight = 0.8f;
        private const int DeathWidth = 14;
        private const int DeathHeight = 11;

        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Material _bodyMaterial;
        [SerializeField] private Material _grassMaterial;
        [SerializeField] private Material _grassDarkMaterial;
        [SerializeField] private Material _eyeMaterial;
        [SerializeField] private Material _glintMaterial;

        private readonly List<Renderer> _tinted = new();
        private readonly List<Color> _tintedColors = new();
        private readonly Transform[] _eyes = new Transform[2];
        private readonly PixelDisintegration _death = new();
        private MaterialPropertyBlock _block;
        private Transform _pose;

        public override void ResetPose()
        {
            if (_pose == null)
            {
                Build();
            }

            _death.Clear();
            _pose.gameObject.SetActive(true);
        }

        public override void Render(EnemyBrain brain, float deltaTime)
        {
            var facing = new Vector3(brain.Facing.X, 0f, brain.Facing.Z);
            if (facing.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(facing);
            }

            Vector3 scale = Vector3.one;
            float pitch = 0f;
            float shake = 0f;
            float eyeOpen = 1f;
            float eyeSlant = 0f;
            Color tint = Color.white;
            float tintAmount = 0f;

            switch (brain.Phase)
            {
                case EnemyPhase.Wander:
                case EnemyPhase.Approach:
                    float air = Mathf.Clamp01(brain.Height / 0.28f);
                    scale = new Vector3(1f - 0.07f * air, 1f + 0.12f * air, 1f - 0.07f * air);
                    break;

                case EnemyPhase.Telegraph:
                    float windUp = Mathf.SmoothStep(0f, 1f, brain.PhaseTime / (brain.Stats.TelegraphSeconds * 0.4f));
                    scale = Vector3.Lerp(Vector3.one, new Vector3(1.15f, 0.58f, 1.05f), windUp);
                    pitch = 14f * windUp;
                    shake = Mathf.Sin(brain.PhaseTime * 70f) * 0.035f * windUp;
                    eyeOpen = 0.6f;
                    eyeSlant = 22f;
                    tint = new Color(1f, 0.82f, 0.18f);
                    tintAmount = windUp * (0.65f + 0.15f * Mathf.Sin(brain.PhaseTime * 22f));
                    break;

                case EnemyPhase.Attack:
                    scale = new Vector3(0.85f, 0.9f, 1.3f);
                    pitch = Mathf.Lerp(-22f, 22f, brain.PhaseTime / brain.AttackSeconds);
                    eyeSlant = 22f;
                    break;

                case EnemyPhase.Recover:
                    // 앞 60% 는 퍼진 채 출렁이고, 나머지 시간에 원래 모양으로 돌아온다.
                    float progress = brain.PhaseTime / Mathf.Max(0.01f, brain.Stats.RecoverSeconds);
                    float back = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.6f, 1f, progress));
                    float wobble = Mathf.Sin(progress * 28f) * 0.06f * (1f - progress);
                    scale = Vector3.Lerp(new Vector3(1.6f + wobble, 0.34f - wobble * 0.5f, 1.5f + wobble), Vector3.one, back);
                    eyeOpen = progress < 0.75f ? 0.2f : 1f;
                    tint = new Color(0.26f, 0.5f, 0.42f);
                    tintAmount = 0.45f * (1f - back);
                    break;

                case EnemyPhase.Dead:
                    // 몸은 숨기고 공통 소멸 효과(PixelDisintegration)가 도트 조각으로 대신 보여 준다.
                    _pose.gameObject.SetActive(false);
                    RenderDeath(brain);
                    return;
            }

            if (_death.Active)
            {
                _death.Clear();
            }

            // 피격 스쿼시(공통 HitReaction)를 자세 위에 곱한다. 몸 기준점이 발밑이라 그대로 곱하면 된다.
            scale = Vector3.Scale(scale, new Vector3(brain.Reaction.ScaleXZ, brain.Reaction.ScaleY, brain.Reaction.ScaleXZ));

            if (brain.HitFlashRemaining > 0f)
            {
                tint = Color.white;
                tintAmount = 1f;
            }

            // 숙였을 때 앞 모서리가 바닥에 파묻히지 않게 그만큼 들어 올린다.
            float lift = Mathf.Abs(Mathf.Sin(pitch * Mathf.Deg2Rad)) * 0.5f * scale.z;
            _pose.localPosition = new Vector3(shake, brain.Height + brain.Reaction.Lift + lift, 0f);
            _pose.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            _pose.localScale = scale;

            for (int i = 0; i < _eyes.Length; i++)
            {
                float side = i == 0 ? -1f : 1f;
                _eyes[i].localScale = new Vector3(1f, eyeOpen, 1f);
                _eyes[i].localRotation = Quaternion.Euler(0f, 0f, side * eyeSlant);
            }

            ApplyTint(tint, Mathf.Clamp01(tintAmount));
        }

        private void RenderDeath(EnemyBrain brain)
        {
            Camera camera = Camera.main;
            if (!_death.Active)
            {
                Quaternion view = camera.transform.rotation;
                Vector3 ground = transform.position;
                Color[] pixels = DeathBitmap();
                _death.Begin(
                    transform, pixels, DeathWidth, DeathHeight, 1, DeathWidth, new Vector2(DeathWidth * 0.5f, 0f),
                    ground + Vector3.up * brain.Height, view, Vector3.zero, ground.y, GetInstanceID());
            }

            _death.Render(brain.PhaseTime, camera);
        }

        // 등 잔디·눈·입이 있는 앞모습을 14×11 도트로 옮긴 것(조각의 색 원본).
        private Color[] DeathBitmap()
        {
            Color body = _bodyMaterial.GetColor(BaseColor);
            Color grass = _grassMaterial.GetColor(BaseColor);
            Color grassDark = _grassDarkMaterial.GetColor(BaseColor);
            Color white = _glintMaterial.GetColor(BaseColor);
            Color pupil = _eyeMaterial.GetColor(BaseColor);
            var pixels = new Color[DeathWidth * DeathHeight];
            for (int y = 0; y < DeathHeight; y++)
            {
                for (int x = 0; x < DeathWidth; x++)
                {
                    Color color = body;
                    if (y == DeathHeight - 1)
                    {
                        color = (x + y) % 2 == 0 ? grass : grassDark;
                    }
                    else if (y == DeathHeight - 2 && x % 3 == 0)
                    {
                        color = grass;
                    }
                    else if (y >= 6 && y <= 8 && (x == 3 || x == 4 || x == 9 || x == 10))
                    {
                        color = y == 8 ? white : (x == 4 || x == 9 ? pupil : white);
                    }
                    else if (y == 4 && (x == 6 || x == 7))
                    {
                        color = pupil;
                    }

                    pixels[y * DeathWidth + x] = color;
                }
            }

            return pixels;
        }

        private void ApplyTint(Color tint, float amount)
        {
            for (int i = 0; i < _tinted.Count; i++)
            {
                _block.SetColor(BaseColor, Color.Lerp(_tintedColors[i], tint, amount));
                _tinted[i].SetPropertyBlock(_block);
            }
        }

        private void Build()
        {
            _block = new MaterialPropertyBlock();
            _pose = new GameObject("Pose").transform;
            _pose.SetParent(transform, false);

            Tinted(Cube(_pose, "Core", new Vector3(0f, BodyHeight * 0.5f, 0f), new Vector3(1f, BodyHeight, 1f), _bodyMaterial));

            // 등 잔디: 윗면 뒤쪽 절반과 뒷면 위쪽에만 두어 앞뒤가 보이게 한다.
            Tinted(Cube(_pose, "Turf", new Vector3(0f, BodyHeight, -0.21f), new Vector3(1.02f, 0.08f, 0.6f), _grassMaterial));
            Tinted(Cube(_pose, "TurfBack", new Vector3(0f, BodyHeight - 0.09f, -0.5f), new Vector3(1.02f, 0.18f, 0.04f), _grassMaterial));
            for (int row = 0; row < 3; row++)
            {
                for (int column = 0; column < 5; column++)
                {
                    float height = 0.09f + 0.05f * ((row * 3 + column * 2) % 3);
                    var position = new Vector3(
                        -0.4f + column * 0.2f + (row % 2) * 0.05f, BodyHeight + 0.03f + height * 0.5f, -0.43f + row * 0.18f);
                    Material blade = (row + column) % 2 == 0 ? _grassDarkMaterial : _grassMaterial;
                    Tinted(Cube(_pose, "Blade", position, new Vector3(0.08f, height, 0.08f), blade));
                }
            }

            // 눈알은 윗면 앞 모서리에서 앞·위로 튀어나와, 옆이나 뒤에서 내려다봐도 앞쪽을 알 수 있다.
            for (int i = 0; i < _eyes.Length; i++)
            {
                float x = i == 0 ? -0.23f : 0.23f;
                _eyes[i] = new GameObject("Eye").transform;
                _eyes[i].SetParent(_pose, false);
                _eyes[i].localPosition = new Vector3(x, 0.76f, 0.47f);
                Cube(_eyes[i], "White", Vector3.zero, new Vector3(0.28f, 0.32f, 0.2f), _glintMaterial);
                Cube(_eyes[i], "Pupil", new Vector3(0f, 0.01f, 0.06f), new Vector3(0.16f, 0.23f, 0.18f), _eyeMaterial);
                Cube(_eyes[i], "Glint", new Vector3(-0.03f, 0.06f, 0.155f), new Vector3(0.05f, 0.06f, 0.02f), _glintMaterial);
            }

            Cube(_pose, "Mouth", new Vector3(0f, 0.32f, 0.5f), new Vector3(0.2f, 0.07f, 0.03f), _eyeMaterial);
        }

        private void Tinted(Renderer renderer)
        {
            _tinted.Add(renderer);
            _tintedColors.Add(renderer.sharedMaterial.GetColor(BaseColor));
        }

        private static Renderer Cube(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            Destroy(cube.GetComponent<Collider>());
            cube.transform.SetParent(parent, false);
            cube.transform.localPosition = position;
            cube.transform.localScale = scale;
            var renderer = cube.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            return renderer;
        }
    }
}
