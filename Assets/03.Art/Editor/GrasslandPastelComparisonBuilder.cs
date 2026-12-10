using System.IO;
using UnityEditor;
using UnityEngine;

namespace CUBE.Art.Editor
{
    /// <summary>
    /// 비교용 초원 한 구간 시안을 위해 KUBIKOS 원본 텍스처에서 파스텔 픽셀 복사본과 URP/Lit 머티리얼을 생성한다.
    /// KUBIKOS 원본 에셋은 수정하지 않는다. PROVISIONAL(확정 아님): 대표 스타일 채택 전 비교 후보.
    /// </summary>
    public static class GrasslandPastelComparisonBuilder
    {
        private const string KubikosPlanesRoot = "Assets/Assets/KUBIKOS - World/Textures/Planes/";
        private const string OutputRoot = "Assets/03.Art/Generated/GrasslandPastelComparison";
        private const int PixelSize = 32;

        // PROVISIONAL(확정 아님): 초원 파스텔 팔레트 램프(어두움 -> 밝음 4단).
        private static readonly Color[] GrassRamp =
        {
            new(0.61f, 0.77f, 0.47f),
            new(0.69f, 0.84f, 0.53f),
            new(0.76f, 0.88f, 0.59f),
            new(0.83f, 0.92f, 0.66f),
        };

        // 노출된 흙: 따뜻한 황토 계열. 풀 윗면과 명암 차이가 분명히 나도록 어둡고 따뜻하게 둔다.
        private static readonly Color[] DirtRamp =
        {
            new(0.50f, 0.37f, 0.26f),
            new(0.61f, 0.47f, 0.34f),
            new(0.70f, 0.56f, 0.40f),
            new(0.77f, 0.64f, 0.47f),
        };

        // 깊은 절벽 돌: 부드러운 웜그레이.
        private static readonly Color[] StoneRamp =
        {
            new(0.52f, 0.51f, 0.55f),
            new(0.62f, 0.61f, 0.65f),
            new(0.70f, 0.69f, 0.73f),
            new(0.78f, 0.77f, 0.80f),
        };

        [MenuItem("CUBE/Art/Build Grassland Pastel Comparison Assets")]
        public static void Build()
        {
            Directory.CreateDirectory(OutputRoot);

            Texture2D grassTex = BuildPixelPastelTexture(
                $"{KubikosPlanesRoot}Grass.png",
                $"{OutputRoot}/Grassland_Pastel_Grass.png",
                GrassRamp);
            Texture2D dirtTex = BuildPixelPastelTexture(
                $"{KubikosPlanesRoot}Soil_D.png",
                $"{OutputRoot}/Grassland_Pastel_Dirt.png",
                DirtRamp);
            Texture2D stoneTex = BuildPixelPastelTexture(
                $"{KubikosPlanesRoot}Rocks_D.png",
                $"{OutputRoot}/Grassland_Pastel_Stone.png",
                StoneRamp);

            BuildMaterial($"{OutputRoot}/Grassland_Pastel_Grass.mat", grassTex, Color.white);
            BuildMaterial($"{OutputRoot}/Grassland_Pastel_Dirt.mat", dirtTex, Color.white);
            BuildMaterial($"{OutputRoot}/Grassland_Pastel_Stone.mat", stoneTex, Color.white);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static Texture2D BuildPixelPastelTexture(string sourceAssetPath, string outputAssetPath, Color[] ramp)
        {
            var source = AssetDatabase.LoadAssetAtPath<Texture2D>(sourceAssetPath);
            if (source == null)
            {
                Debug.LogError($"GrasslandPastelComparisonBuilder: 원본 텍스처가 없다: {sourceAssetPath}");
                return null;
            }

            // GPU 블릿으로 읽을 수 있는 사본을 만들고 PixelSize x PixelSize 영역 평균으로 다운샘플한다(원본 불변).
            var rt = RenderTexture.GetTemporary(PixelSize, PixelSize, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            rt.filterMode = FilterMode.Bilinear;
            Graphics.Blit(source, rt);

            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = rt;
            var texture = new Texture2D(PixelSize, PixelSize, TextureFormat.RGBA32, false);
            texture.ReadPixels(new Rect(0, 0, PixelSize, PixelSize), 0, 0);
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(rt);

            Color[] pixels = texture.GetPixels();
            float minLum = 1f;
            float maxLum = 0f;
            var lums = new float[pixels.Length];
            for (int i = 0; i < pixels.Length; i++)
            {
                float lum = (pixels[i].r * 0.299f) + (pixels[i].g * 0.587f) + (pixels[i].b * 0.114f);
                lums[i] = lum;
                if (lum < minLum) minLum = lum;
                if (lum > maxLum) maxLum = lum;
            }

            float span = Mathf.Max(0.001f, maxLum - minLum);
            int bands = ramp.Length;
            for (int i = 0; i < pixels.Length; i++)
            {
                float t = Mathf.Clamp01((lums[i] - minLum) / span);
                // 4단 픽셀 색 얼룩이 플레이 거리에서 또렷이 읽히도록 부드러운 양자화를 적용한다.
                int band = Mathf.Clamp(Mathf.FloorToInt(t * bands), 0, bands - 1);
                pixels[i] = ramp[band];
            }

            texture.SetPixels(pixels);
            texture.Apply();
            File.WriteAllBytes(outputAssetPath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);

            AssetDatabase.ImportAsset(outputAssetPath, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(outputAssetPath) as TextureImporter;
            if (importer != null)
            {
                importer.filterMode = FilterMode.Point;
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.sRGBTexture = true;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(outputAssetPath);
        }

        private static Material BuildMaterial(string assetPath, Texture2D baseMap, Color tint)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            var mat = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, assetPath);
            }
            else
            {
                mat.shader = shader;
            }

            mat.SetTexture("_BaseMap", baseMap);
            mat.SetColor("_BaseColor", tint);
            mat.SetFloat("_Smoothness", 0f);
            mat.SetFloat("_Metallic", 0f);
            mat.SetFloat("_SpecularHighlights", 0f);
            mat.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            mat.SetFloat("_Cull", 0f);
            EditorUtility.SetDirty(mat);
            AssetDatabase.SaveAssetIfDirty(mat);
            return mat;
        }
    }
}
