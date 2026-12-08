// ART REFERENCE ONLY (not game runtime): builds the "Pastel Voxel Diorama" HD-2D reference scene from the KUBIKOS
// URP prefabs + a 2D pixel fox sprite. Menu: CUBE/Build HD2D Art Ref. Safe to delete; nothing in the game depends on it.
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public static class HD2DArtRefBuilder
{
    const string K = "Assets/KUBIKOS - World/URP Support/Prefabs URP/";
    const string Out = "Assets/ArtRef/";
    static readonly Dictionary<string, Vector3> centerOff = new Dictionary<string, Vector3>();
    static float U = 1f;

    static GameObject Load(string rel) => AssetDatabase.LoadAssetAtPath<GameObject>(K + rel);

    static Bounds B(GameObject g)
    {
        var rs = g.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return new Bounds(g.transform.position, Vector3.zero);
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b;
    }

    static GameObject Cube(string rel, Transform parent, int x, int y, int z)
    {
        var g = (GameObject)PrefabUtility.InstantiatePrefab(Load(rel), parent);
        if (!centerOff.TryGetValue(rel, out var off)) { g.transform.position = Vector3.zero; off = B(g).center; centerOff[rel] = off; }
        g.transform.position = new Vector3(x * U, y * U + U * 0.5f, z * U) - off;
        return g;
    }

    // a prop stands with its bounds-bottom on `surfaceY`, centred on (cx, cz)
    static GameObject Prop(string rel, Transform parent, float cx, float surfaceY, float cz, float yaw = 0, float scale = 1)
    {
        var p = Load(rel); if (p == null) { Debug.LogWarning("[HD2D] missing prop " + rel); return null; }
        var g = (GameObject)PrefabUtility.InstantiatePrefab(p, parent);
        g.transform.rotation = Quaternion.Euler(0, yaw, 0); g.transform.localScale *= scale;
        var b = B(g); g.transform.position += new Vector3(cx - b.center.x, surfaceY - b.min.y, cz - b.center.z);
        return g;
    }

    static Sprite MakeSprite(string path, float ppu, SpriteAlignment al)
    {
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType = TextureImporterType.Sprite; ti.spritePixelsPerUnit = ppu; ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed; ti.mipmapEnabled = false; ti.alphaIsTransparency = true;
        var s = new TextureImporterSettings(); ti.ReadTextureSettings(s);
        s.spriteAlignment = (int)al; s.spriteMeshType = SpriteMeshType.FullRect; ti.SetTextureSettings(s);
        ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    [MenuItem("CUBE/Build HD2D Art Ref")]
    public static void Build()
    {
        Directory.CreateDirectory(Out + "Fox"); AssetDatabase.Refresh();

        // --- sprites ---------------------------------------------------------------------------------------------
        var foxSprite = MakeSprite(Out + "Fox/fox.png", 32, SpriteAlignment.BottomCenter);
        var bt = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++)
        {
            float d = Vector2.Distance(new Vector2(x + .5f, y + .5f), new Vector2(32, 32)) / 30f;
            bt.SetPixel(x, y, new Color(0, 0, 0, d < 1 ? Mathf.Clamp01(1.2f - d * 1.2f) : 0));
        }
        File.WriteAllBytes(Out + "Fox/blob.png", bt.EncodeToPNG()); Object.DestroyImmediate(bt);
        var blobSprite = MakeSprite(Out + "Fox/blob.png", 64, SpriteAlignment.Center);
        var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default");
        var spriteMat = new Material(shader) { name = "HD2D_Sprite" };
        AssetDatabase.DeleteAsset(Out + "HD2D_Sprite.mat"); AssetDatabase.CreateAsset(spriteMat, Out + "HD2D_Sprite.mat");

        // --- a Forward renderer next to the 2D one (the project's pipeline asset only lists the 2D renderer) --------------
        var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/UniversalRP.asset");
        var rdPath = "Assets/Settings/Renderer3D_HD2D.asset";
        var rd = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rdPath);
        if (rd == null) { rd = ScriptableObject.CreateInstance<UniversalRendererData>(); AssetDatabase.CreateAsset(rd, rdPath); }
        var so = new SerializedObject(urp); var list = so.FindProperty("m_RendererDataList"); int rIndex = -1;
        for (int i = 0; i < list.arraySize; i++) if (list.GetArrayElementAtIndex(i).objectReferenceValue == rd) rIndex = i;
        if (rIndex < 0) { list.arraySize++; list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = rd; so.ApplyModifiedProperties(); rIndex = list.arraySize - 1; }
        AssetDatabase.SaveAssets();

        // --- scene -----------------------------------------------------------------------------------------------
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        SceneManager.SetActiveScene(scene);
        for (int i = SceneManager.sceneCount - 1; i >= 0; i--) { var s = SceneManager.GetSceneAt(i); if (s != scene) EditorSceneManager.CloseScene(s, true); }

        var root = new GameObject("Diorama").transform;
        var probe = (GameObject)PrefabUtility.InstantiatePrefab(Load("Cubes/Cube_Soil.prefab"));
        U = Mathf.Max(B(probe).size.x, 0.01f);
        Debug.Log("[HD2D] cube unit = " + U + " size=" + B(probe).size); Object.DestroyImmediate(probe);

        int NX = 11, NZ = 7;
        int[] hx = { 4, 4, 4, 4, 4, 4, 3, 3, 2, 1, 1 };
        System.Func<int, int, int> H = (x, z) => { int h = hx[x]; if (z >= 5 && x >= 1 && x <= 3) h += 1; return h; };
        System.Func<int, int, int, bool> Cave = (x, y, z) => x >= 2 && x <= 4 && z <= 2 && y >= 1 && y <= 2;
        var rnd = new System.Random(11);
        string[] top = { "Cubes/Cube_SoilWGrass_1.prefab", "Cubes/Cube_SoilWGrass_2.prefab", "Cubes/Cube_SoilWGrass_3.prefab", "Cubes/Cube_SoilWGrass_1.prefab" };
        for (int x = 0; x < NX; x++) for (int z = 0; z < NZ; z++)
        {
            int h = H(x, z);
            for (int y = 0; y < h; y++)
            {
                if (Cave(x, y, z)) continue;
                string rel = y == h - 1 ? top[rnd.Next(top.Length)] : (y == 0 ? "Cubes/Cube_Stone1.prefab" : "Cubes/Cube_Soil.prefab");
                Cube(rel, root, x, y, z);
            }
        }

        System.Func<int, int, float> Top = (x, z) => H(x, z) * U;
        Prop("TreesAndPlants/Tree_1.prefab", root, 1 * U, Top(1, 5), 5 * U, 20);
        Prop("TreesAndPlants/Tree_3.prefab", root, 3 * U, Top(3, 6), 6 * U, 110, 0.9f);
        Prop("TreesAndPlants/Tree_2.prefab", root, 9 * U, Top(9, 5), 5 * U, 60, 0.8f);
        int[][] fl = { new[] { 0, 2 }, new[] { 1, 1 }, new[] { 4, 3 }, new[] { 5, 4 }, new[] { 3, 4 }, new[] { 6, 1 }, new[] { 7, 2 }, new[] { 8, 1 }, new[] { 9, 3 }, new[] { 10, 2 }, new[] { 7, 5 } };
        foreach (var c in fl)
            Prop(((c[0] + c[1]) % 2 == 0 ? "TreesAndPlants/Flower1Group.prefab" : "TreesAndPlants/Flower2Group1.prefab"), root, (c[0] + 0.1f) * U, Top(c[0], c[1]), (c[1] - 0.1f) * U, c[0] * 37);
        Prop("TreesAndPlants/MushroomRedGroup1.prefab", root, 1.2f * U, Top(1, 0), 0.2f * U, 0, 0.8f);
        Prop("Rocks/Green/Rock_5.prefab", root, 6.1f * U, Top(6, 0), 0.0f * U, 40, 0.8f);
        Prop("Rocks/Green/RockSmallGroupGreen3.prefab", root, 8.0f * U, Top(8, 3), 3 * U, 0);
        Prop("Crystals/Crystal1_Orange.prefab", root, 3 * U, 1 * U, 1 * U, 25, 1.0f);
        Prop("Crystals/Crystal2_Pink.prefab", root, 2.5f * U, 1 * U, 0.6f * U, 70, 0.7f);
        Prop("Crystals/Crystal3_Blue.prefab", root, 4 * U, 1 * U, 1.8f * U, 10, 0.6f);
        // voxel clouds (the KUBIKOS cloud shader renders black here): white lit cubes in a puff
        var cloudMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "HD2D_Cloud" };
        cloudMat.SetColor("_BaseColor", new Color(1f, 0.98f, 0.98f)); cloudMat.SetFloat("_Smoothness", 0f);
        AssetDatabase.DeleteAsset(Out + "HD2D_Cloud.mat"); AssetDatabase.CreateAsset(cloudMat, Out + "HD2D_Cloud.mat");
        System.Action<float, float, float, int> Cloud = (cx, cy, cz, seed) =>
        {
            var cr = new System.Random(seed); var cg = new GameObject("VoxelCloud").transform; cg.parent = root;
            int len = 4 + cr.Next(3);
            for (int i2 = 0; i2 < len; i2++)
            {
                int w = 1 + cr.Next(2);
                for (int j = 0; j < w; j++)
                {
                    var q = GameObject.CreatePrimitive(PrimitiveType.Cube); Object.DestroyImmediate(q.GetComponent<Collider>());
                    q.GetComponent<Renderer>().sharedMaterial = cloudMat; q.transform.parent = cg;
                    float h = (i2 == 0 || i2 == len - 1) ? 0.7f : 1f + (cr.Next(2) * 0.4f);
                    q.transform.localScale = new Vector3(1f, h, 1f) * U; q.transform.position = new Vector3(cx + i2 * U, cy + h * U * 0.5f, cz + j * U);
                }
            }
        };
        Cloud(-3.5f * U, 6.0f * U, 2.5f * U, 1); Cloud(12.5f * U, 7.2f * U, 4f * U, 2); Cloud(-1f * U, 8.4f * U, 9f * U, 3); Cloud(9f * U, 3.2f * U, 10f * U, 4);

        // --- the fox: a 2D pixel sprite on the ridge shoulder, facing right ----------------------------------------------
        var fox = new GameObject("Fox_Sprite"); var sr = fox.AddComponent<SpriteRenderer>(); sr.sprite = foxSprite; sr.sharedMaterial = spriteMat;
        float fx = 5.0f * U, fz = 2.0f * U, fy = Top(5, 2);
        float foxScale = U * 1.45f;
        // lift by the sprite's pivot so the FEET (not the centre) stand on the grass, whatever alignment the importer kept
        float pivotUp = foxSprite.pivot.y / foxSprite.pixelsPerUnit * foxScale;
        fox.transform.position = new Vector3(fx, fy + pivotUp, fz); fox.transform.localScale = Vector3.one * foxScale;
        Debug.Log("[HD2D] fox pivot px " + foxSprite.pivot + " lift " + pivotUp);
        var blob = new GameObject("Fox_Shadow"); var bs = blob.AddComponent<SpriteRenderer>(); bs.sprite = blobSprite; bs.sharedMaterial = spriteMat; bs.color = new Color(0.25f, 0.2f, 0.35f, 0.45f);
        blob.transform.position = new Vector3(fx, fy + 0.02f * U, fz); blob.transform.rotation = Quaternion.Euler(90, 0, 0); blob.transform.localScale = new Vector3(0.95f, 0.5f, 1) * U;

        // --- light, air ------------------------------------------------------------------------------------------
        var sun = new GameObject("Sun"); var l = sun.AddComponent<Light>(); l.type = LightType.Directional; l.color = new Color(1f, 0.93f, 0.8f); l.intensity = 1.25f;
        l.shadows = LightShadows.Soft; l.shadowStrength = 0.7f; sun.transform.rotation = Quaternion.Euler(52, 28, 0);
        var cl = new GameObject("CaveGlow"); var cll = cl.AddComponent<Light>(); cll.type = LightType.Point; cll.color = new Color(1f, 0.7f, 0.4f); cll.intensity = 4f; cll.range = 4.5f * U; cll.shadows = LightShadows.None;
        cl.transform.position = new Vector3(3 * U, 1.9f * U, 1.3f * U);
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.78f, 0.86f, 1f); RenderSettings.ambientEquatorColor = new Color(1f, 0.9f, 0.9f); RenderSettings.ambientGroundColor = new Color(0.85f, 0.72f, 0.7f);
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = new Color(0.74f, 0.88f, 0.98f);
        RenderSettings.fogStartDistance = 45 * U; RenderSettings.fogEndDistance = 140 * U;
        Shader skyShader = null;   // procedural skybox came out olive under this pipeline; a flat pastel clear colour is used instead
        if (skyShader != null)
        {
            var sky = new Material(skyShader) { name = "HD2D_Sky" };
            sky.SetColor("_SkyTint", new Color(0.45f, 0.68f, 1f)); sky.SetColor("_GroundColor", new Color(0.80f, 0.86f, 0.95f));
            sky.SetFloat("_SunDisk", 0f); sky.SetFloat("_AtmosphereThickness", 1.0f); sky.SetFloat("_Exposure", 0.85f);
            AssetDatabase.DeleteAsset(Out + "HD2D_Sky.mat"); AssetDatabase.CreateAsset(sky, Out + "HD2D_Sky.mat"); RenderSettings.skybox = sky;
        }

        // --- camera: low-FOV perspective, tilted down, slightly yawed -----------------------------------------------------
        var target = new Vector3(5.8f * U, 2.4f * U, 2.4f * U);
        var cam = new GameObject("Main Camera").AddComponent<Camera>(); cam.tag = "MainCamera"; cam.fieldOfView = 24; cam.nearClipPlane = 0.3f; cam.farClipPlane = 300;
        cam.clearFlags = skyShader != null ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.74f, 0.88f, 0.98f);
        var fwd = Quaternion.Euler(24, 14, 0) * Vector3.forward; cam.transform.position = target - fwd * 27 * U; cam.transform.rotation = Quaternion.LookRotation(fwd);
        var cd = cam.GetUniversalAdditionalCameraData(); cd.SetRenderer(rIndex); cd.renderPostProcessing = true;
        cd.requiresDepthOption = CameraOverrideOption.On; cd.requiresColorOption = CameraOverrideOption.On;   // the KUBIKOS cloud / water shaders read depth + opaque colour
        fox.transform.rotation = Quaternion.Euler(0, cam.transform.eulerAngles.y, 0);

        // --- post: soft bloom, a little lift, depth of field --------------------------------------------------------------
        var prof = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.DeleteAsset(Out + "HD2D_Volume.asset"); AssetDatabase.CreateAsset(prof, Out + "HD2D_Volume.asset");
        var bloom = prof.Add<Bloom>(true); bloom.threshold.Override(0.85f); bloom.intensity.Override(0.4f); bloom.scatter.Override(0.7f); bloom.tint.Override(new Color(1f, 0.9f, 0.8f));
        var ca = prof.Add<ColorAdjustments>(true); ca.postExposure.Override(0.1f); ca.contrast.Override(6f); ca.saturation.Override(10f); ca.colorFilter.Override(new Color(1f, 0.97f, 0.94f));
        var vg = prof.Add<Vignette>(true); vg.intensity.Override(0.22f); vg.smoothness.Override(0.6f);
        var tm = prof.Add<Tonemapping>(true); tm.mode.Override(TonemappingMode.Neutral);
        var dof = prof.Add<DepthOfField>(true); dof.mode.Override(DepthOfFieldMode.Bokeh); dof.focusDistance.Override((target - cam.transform.position).magnitude); dof.focalLength.Override(70f); dof.aperture.Override(4.5f);
        foreach (var c in prof.components) AssetDatabase.AddObjectToAsset(c, prof);
        EditorUtility.SetDirty(prof); AssetDatabase.SaveAssets();
        var vol = new GameObject("Post").AddComponent<Volume>(); vol.isGlobal = true; vol.sharedProfile = prof;

        EditorSceneManager.SaveScene(scene, Out + "ArtRef_HD2D.unity");
        Debug.Log("[HD2D] built. renderer index " + rIndex + ", camera at " + cam.transform.position);
    }
}
