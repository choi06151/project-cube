using CUBE.Shared;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 단색 상자(지형 소품·기믹·건물 큐브)를 바닥과 같은 시안 셰이더의 "소품 모드"로 그리는 재질을 만든다.
    /// 같은 해·구름 그림자·색온도를 받고, 바닥 텍스처와 같은 도트 크기의 회색 잔무늬를 월드 좌표로 깐다.
    /// PROVISIONAL(확정 아님): 잔무늬 세기·분포·모서리선 세기는 시험값이다.
    /// </summary>
    public static class PropSurfaceMaterial
    {
        /// <summary>기본 큐브(면마다 uv 0~1)의 모서리선 세기. PROVISIONAL(확정 아님).</summary>
        public const float PrimitiveEdgeLine = 0.16f;

        /// <summary>결정의 기본 광택 세기(디렉터 요청 2026-12-12 "결정 광택은 살려줘"). 값은 PROVISIONAL(확정 아님).</summary>
        public const float CrystalGloss = 0.75f;

        // 소품 면의 햇빛·그늘 색. 바닥용 그늘색(0.44~0.58)은 소품을 URP Lit 때보다 35% 어둡고 칙칙하게 만들어, 그늘을 밝히고 햇빛의 노란 기를 뺀다. PROVISIONAL(확정 아님).
        private static readonly Color SunTint = new(1.10f, 1.06f, 1.0f, 1f);
        private static readonly Color ShadeTint = new(0.70f, 0.72f, 0.82f, 1f);

        private static readonly int GrainId = Shader.PropertyToID("_GtPropGrain");
        private static readonly int TileId = Shader.PropertyToID("_GtPropTile");

        private const string ShaderPath = "Graytail/VoxelDioramaGraytail";
        private const int SaltGrain = 0x51ED;

        // 잔무늬 텍스처는 1 을 넘지 못해 평균이 약 0.9 다. 바탕색을 그만큼 올려 원래 밝기를 지킨다.
        private const float GrainLift = 1.1f;

        private static Shader _shader;
        private static Texture2D _grain;
        private static int _texels = 64;
        private static float _tileWorldSize = 4f;
        private static bool _globalsSet;
        private static float _voxelStep = 0.5f;
        private static float _baseHeight = 191f;

        /// <summary>바닥 시안에 맞춰 잔무늬 밀도와 높이 기준을 정한다. 탐험 화면이 시안 재질을 만들 때 부른다.</summary>
        public static void Configure(Shader shader, int texels, float tileWorldSize, float voxelStep, float baseHeight)
        {
            _shader = shader != null ? shader : _shader;
            texels = Mathf.Clamp(texels, 16, 512);
            if (_grain != null && _grain.width != texels)
            {
                // 잔무늬는 전역 텍스처로만 쓰여 재질이 직접 들고 있지 않다. 새로 만든 뒤 전역을 바꾸므로 지워도 된다.
                Object.Destroy(_grain);
                _grain = null;
            }

            _texels = texels;
            _tileWorldSize = Mathf.Max(0.25f, tileWorldSize);
            _voxelStep = voxelStep;
            _baseHeight = baseHeight;
            SetGlobals();
        }

        /// <summary>색 하나짜리 소품 재질. 셰이더가 없으면 URP Lit 단색으로 되돌아간다.</summary>
        public static Material Create(Color color, float edgeLine)
        {
            return Create(color, edgeLine, 0f);
        }

        /// <summary>광택이 있는 소품 재질(결정). gloss 0 이면 무광.</summary>
        public static Material Create(Color color, float edgeLine, float gloss)
        {
            Shader shader = ResolveShader();
            if (shader == null)
            {
                var lit = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                lit.SetColor(ShaderIds.BaseColor, color);
                lit.SetFloat(ShaderIds.Smoothness, Mathf.Lerp(0.2f, 0.9f, gloss));
                return lit;
            }

            var material = new Material(shader);
            Apply(material, color, edgeLine);
            material.SetFloat("_Gloss", gloss);
            return material;
        }

        /// <summary>이미 시안 셰이더를 쓰는 재질을 소품 모드로 맞춘다.</summary>
        public static void Apply(Material material, Color color, float edgeLine)
        {
            if (!_globalsSet)
            {
                SetGlobals();
            }

            material.SetColor(ShaderIds.BaseColor, new Color(color.r * GrainLift, color.g * GrainLift, color.b * GrainLift, color.a));
            material.SetColor("_HighlightTint", SunTint);
            material.SetColor("_ShadowTint", ShadeTint);
            material.SetFloat("_VoxelStep", _voxelStep);
            material.SetFloat("_BaseHeight", _baseHeight);
            material.SetFloat("_PlainProp", 1f);
            material.SetFloat("_EdgeLine", edgeLine);
            material.SetFloat("_PatchStrength", 0f);
            material.SetFloat("_LipStrength", 0f);
        }

        private static void SetGlobals()
        {
            Shader.SetGlobalTexture(GrainId, GrainTexture());
            Shader.SetGlobalFloat(TileId, _tileWorldSize);
            _globalsSet = true;
        }

        private static Shader ResolveShader()
        {
            if (_shader == null)
            {
                _shader = Resources.Load<Shader>(ShaderPath);
            }

            return _shader;
        }

        // 바닥 텍스처와 같은 칸 수의 회색 잔무늬: 칸마다 조금씩 다른 밝기, 드문 어두운 점·밝은 점, 8칸 단위의 옅은 얼룩.
        private static Texture2D GrainTexture()
        {
            if (_grain != null)
            {
                return _grain;
            }

            int size = _texels;
            _grain = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "PropGrain",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Repeat,
                hideFlags = HideFlags.DontSave,
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float fine = Hash01(x, y, SaltGrain);
                    float blotch = Hash01(x / 8, y / 8, SaltGrain + 1);
                    float value = 0.95f + (fine * 0.06f) + ((blotch - 0.5f) * 0.05f);
                    float speck = Hash01(x, y, SaltGrain + 2);
                    value = speck < 0.05f ? 0.84f : speck > 0.96f ? 1.08f : value;
                    byte level = (byte)Mathf.Clamp(Mathf.RoundToInt(value / GrainLift * 255f), 0, 255);
                    pixels[(y * size) + x] = new Color32(level, level, level, 255);
                }
            }

            _grain.SetPixels32(pixels);
            _grain.Apply(false, true);
            return _grain;
        }

        private static float Hash01(int x, int y, int salt)
        {
            unchecked
            {
                int h = (x * 374761393) + (y * 668265263) + (salt * 1442695041);
                h = (h ^ (h >> 13)) * 1274126177;
                return ((h ^ (h >> 16)) & 0xFFFF) / 65535f;
            }
        }
    }
}
