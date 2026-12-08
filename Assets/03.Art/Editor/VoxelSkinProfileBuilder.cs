using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace CUBE.Art.Editor
{
    /// <summary>KUBIKOS URP 프리팹 이름 목록으로 <see cref="VoxelSkinProfile"/> 에셋을 만든다.</summary>
    public static class VoxelSkinProfileBuilder
    {
        private const string PrefabRoot = "Assets/Assets/KUBIKOS - World/URP Support/Prefabs URP/";
        private const string GeneratedRoot = "Assets/03.Art/Generated";
        private const string AssetPath = "Assets/03.Art/Resources/VoxelSkinProfile.asset";

        /// <summary>프로필을 만들거나 갱신한다. PROVISIONAL(확정 아님): 프리팹 선택은 시험값이다.</summary>
        [MenuItem("CUBE/Art/Rebuild Skin Profile")]
        public static void Rebuild()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(AssetPath));
            var profile = AssetDatabase.LoadAssetAtPath<VoxelSkinProfile>(AssetPath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VoxelSkinProfile>();
                AssetDatabase.CreateAsset(profile, AssetPath);
            }

            var serialized = new SerializedObject(profile);
            Fill(serialized, "_grass", "CubesAtlas/Cube_Grass");
            Fill(serialized, "_soil", "CubesAtlas/Cube_Ground");
            Fill(serialized, "_deepSoil", "CubesAtlas/Cube_Soil");
            Fill(serialized, "_rock", "CubesAtlas/Cube_Concrete");
            Fill(serialized, "_snow", "CubesAtlas/Cube_Snow");
            Fill(serialized, "_trees", "TreesAndPlants/Tree_1", "TreesAndPlants/Tree_2", "TreesAndPlants/Tree_3", "TreesAndPlants/Tree_4");
            Fill(serialized, "_flowers", "TreesAndPlants/Flower1", "TreesAndPlants/Flower2", "TreesAndPlants/Flower3", "TreesAndPlants/Flower4");
            Fill(serialized, "_tufts", "TreesAndPlants/Grass", "TreesAndPlants/Grass2", "TreesAndPlants/Grass3");
            Fill(serialized, "_stones", "Rocks/Brown/Rock_1 (2)", "Rocks/Brown/Rock_2 (2)", "Rocks/Brown/Rock_3 (2)");
            BuildSoftMaterials(serialized);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssetIfDirty(profile);
        }

        // PROVISIONAL(확정 아님): 결을 뭉개고 밝게 올려 단색에 가깝게 만든다. KUBIKOS 원본은 바꾸지 않고 복사본을 만든다.
        private static void BuildSoftMaterials(SerializedObject target)
        {
            var originals = new List<Material>();
            foreach (string field in new[] { "_grass", "_soil", "_deepSoil", "_rock", "_snow", "_trees", "_flowers", "_tufts", "_stones" })
            {
                SerializedProperty array = target.FindProperty(field);
                for (int i = 0; i < array.arraySize; i++)
                {
                    var prefab = array.GetArrayElementAtIndex(i).objectReferenceValue as GameObject;
                    if (prefab == null)
                    {
                        continue;
                    }

                    foreach (Renderer part in prefab.GetComponentsInChildren<Renderer>())
                    {
                        if (!originals.Contains(part.sharedMaterial))
                        {
                            originals.Add(part.sharedMaterial);
                        }
                    }
                }
            }

            Directory.CreateDirectory(GeneratedRoot);
            SerializedProperty from = target.FindProperty("_originalMaterials");
            SerializedProperty to = target.FindProperty("_softMaterials");
            from.arraySize = originals.Count;
            to.arraySize = originals.Count;
            for (int i = 0; i < originals.Count; i++)
            {
                from.GetArrayElementAtIndex(i).objectReferenceValue = originals[i];
                to.GetArrayElementAtIndex(i).objectReferenceValue = SoftCopy(originals[i]);
            }
        }

        private static Material SoftCopy(Material original)
        {
            string path = $"{GeneratedRoot}/{original.name}_Soft.mat";
            var copy = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (copy == null)
            {
                copy = new Material(original);
                AssetDatabase.CreateAsset(copy, path);
            }
            else
            {
                copy.CopyPropertiesFromMaterial(original);
            }

            copy.SetTexture("_BaseMap", SoftTexture(original.GetTexture("_BaseMap")));
            copy.SetTexture("_BumpMap", null);
            copy.DisableKeyword("_NORMALMAP");
            copy.SetFloat("_Smoothness", 0f);
            copy.SetFloat("_Metallic", 0f);
            copy.SetFloat("_SpecularHighlights", 0f);
            copy.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            EditorUtility.SetDirty(copy);
            AssetDatabase.SaveAssetIfDirty(copy);
            return copy;
        }

        private static Texture2D SoftTexture(Texture source)
        {
            if (source == null)
            {
                return null;
            }

            string path = $"{GeneratedRoot}/{source.name}_Soft.png";
            const int Size = 512;
            var small = RenderTexture.GetTemporary(Size / 2, Size / 2, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var full = RenderTexture.GetTemporary(Size, Size, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Graphics.Blit(source, full);
            Graphics.Blit(full, small);
            Graphics.Blit(small, full);

            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = full;
            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            texture.ReadPixels(new Rect(0, 0, Size, Size), 0, 0);
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(small);
            RenderTexture.ReleaseTemporary(full);

            Color[] pixels = texture.GetPixels();
            for (int i = 0; i < pixels.Length; i++)
            {
                Color c = pixels[i];
                float gray = c.grayscale;
                pixels[i] = new Color(Lift(c.r, gray), Lift(c.g, gray), Lift(c.b, gray), c.a);
            }

            texture.SetPixels(pixels);
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        // 채도를 조금 낮추고 어두운 쪽을 끌어올린다.
        private static float Lift(float channel, float gray)
        {
            return 0.22f + 0.78f * Mathf.Lerp(channel, gray, 0.1f);
        }

        private static void Fill(SerializedObject target, string field, params string[] names)
        {
            SerializedProperty array = target.FindProperty(field);
            array.arraySize = names.Length;
            for (int i = 0; i < names.Length; i++)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabRoot}{names[i]}.prefab");
                if (prefab == null)
                {
                    Debug.LogError($"VoxelSkinProfileBuilder: 프리팹이 없다: {names[i]}");
                }

                array.GetArrayElementAtIndex(i).objectReferenceValue = prefab;
            }
        }
    }
}
