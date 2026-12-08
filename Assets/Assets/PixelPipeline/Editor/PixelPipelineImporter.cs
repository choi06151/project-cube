using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace PixelPipeline.Editor
{
    /// <summary>
    /// Imports pixelcore parallax layers (layers.json + PNGs) and pixelfx sprite sheets (Aseprite-style json + png)
    /// as pixel-perfect Unity assets. Menu: PixelPipeline/...  Also callable from code (ImportParallax / ImportSheet).
    /// </summary>
    public static class PixelPipelineImporter
    {
        public const string Root = "Assets/PixelPipeline/Generated";
        public const float DefaultPpu = 30f; // 480x270 art px -> 16x9 world units

        // ---- JSON shapes -------------------------------------------------------------------------------------
        [Serializable] class LayerEntry { public string file; public int width; public int height; public float parallax; public float depth; }
        // layers.json has a dictionary of layers; JsonUtility cannot read dictionaries, so it is parsed by hand below.

        [Serializable] class FrameRect { public int x, y, w, h; }
        [Serializable] class Frame { public string filename; public FrameRect frame; public int duration; }
        [Serializable] class FxMeta { public float fps; public bool loop; public int[] pivot; public int[] frameSize; public string id; }
        [Serializable] class SheetMeta { public string image; public FxMeta pixelfx; }
        [Serializable] class Sheet { public Frame[] frames; public SheetMeta meta; }

        // ---- menu ------------------------------------------------------------------------------------------------
        [MenuItem("PixelPipeline/Import Parallax Layers...")]
        static void MenuParallax()
        {
            var dir = EditorUtility.OpenFolderPanel("Folder with layers.json (pixelcore export)", "", "");
            if (!string.IsNullOrEmpty(dir)) ImportParallax(dir, Path.GetFileName(Path.GetDirectoryName(dir + "/")) + "_" + Path.GetFileName(dir));
        }

        [MenuItem("PixelPipeline/Import Pixelfx Sheet...")]
        static void MenuSheet()
        {
            var json = EditorUtility.OpenFilePanel("pixelfx sheet json", "", "json");
            if (!string.IsNullOrEmpty(json)) ImportSheet(json);
        }

        // ---- parallax --------------------------------------------------------------------------------------------
        /// <summary>Copies the layer PNGs into Assets, imports them pixel-perfect and builds the scene hierarchy.</summary>
        public static GameObject ImportParallax(string sourceDir, string name, float ppu = DefaultPpu, bool setupCamera = true, bool asPrefab = false)
        {
            var jsonPath = Path.Combine(sourceDir, "layers.json");
            if (!File.Exists(jsonPath)) throw new FileNotFoundException("layers.json not found in " + sourceDir);
            var layers = ParseLayers(File.ReadAllText(jsonPath), out int frameW, out int frameH);

            var destDir = Root + "/Parallax/" + name;
            Directory.CreateDirectory(destDir);
            foreach (var l in layers) File.Copy(Path.Combine(sourceDir, l.file), destDir + "/" + l.file, true);
            AssetDatabase.Refresh();

            var rootGo = new GameObject("ParallaxBackground_" + name);
            Undo.RegisterCreatedObjectUndo(rootGo, "Import parallax layers");
            var bg = rootGo.AddComponent<ParallaxBackground>();
            bg.pixelsPerUnit = ppu; bg.frameWidthPx = frameW;

            var list = new List<ParallaxBackground.Layer>();
            for (int i = 0; i < layers.Count; i++)
            {
                var l = layers[i];
                var path = destDir + "/" + l.file;
                ConfigureSprite(path, ppu, new Vector2(0.5f, 0.5f));
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                var go = new GameObject(Path.GetFileNameWithoutExtension(l.file));
                go.transform.SetParent(rootGo.transform, false);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = sprite; sr.sortingOrder = i - layers.Count; // sky first (back), fore last (front)
                list.Add(new ParallaxBackground.Layer { transform = go.transform, parallax = l.parallax, widthPx = l.width });
            }
            bg.layers = list.ToArray();

            if (asPrefab)
            {
                var prefabPath = destDir + "/" + name + ".prefab";
                var prefab = PrefabUtility.SaveAsPrefabAsset(rootGo, prefabPath);
                UnityEngine.Object.DestroyImmediate(rootGo);
                AssetDatabase.SaveAssets();
                Debug.Log("[PixelPipeline] parallax prefab: " + prefabPath);
                return prefab;
            }

            if (setupCamera)
            {
                var cam = Camera.main;
                if (cam != null)
                {
                    cam.orthographic = true;
                    cam.orthographicSize = frameH * 0.5f / ppu;
                    var p = cam.transform.position; cam.transform.position = new Vector3(bg.origin.x, bg.origin.y, p.z);
                    bg.targetCamera = cam;
                }
            }
            Selection.activeGameObject = rootGo;
            return rootGo;
        }

        /// <summary>layers.json is { frame:[w,h], sceneWidth, layers:{ name:{file,width,height,parallax,depth} } } in draw order.</summary>
        static List<LayerEntry> ParseLayers(string json, out int frameW, out int frameH)
        {
            var root = MiniJson.Parse(json) as Dictionary<string, object>;
            var fr = (List<object>)root["frame"]; frameW = Convert.ToInt32(fr[0]); frameH = Convert.ToInt32(fr[1]);
            var ls = (Dictionary<string, object>)root["layers"];
            var res = new List<LayerEntry>();
            foreach (var kv in ls)
            {
                var d = (Dictionary<string, object>)kv.Value;
                res.Add(new LayerEntry
                {
                    file = (string)d["file"], width = Convert.ToInt32(d["width"]), height = Convert.ToInt32(d["height"]),
                    parallax = Convert.ToSingle(d["parallax"]), depth = Convert.ToSingle(d["depth"]),
                });
            }
            res.Sort((a, b) => b.depth.CompareTo(a.depth)); // farthest (depth 1 = sky) first
            return res;
        }

        // ---- pixelfx sheet ---------------------------------------------------------------------------------------
        /// <summary>Imports a pixelfx sprite sheet (png + Aseprite-style json), slices it and creates an animated GameObject.</summary>
        public static GameObject ImportSheet(string jsonPath, float ppu = DefaultPpu, bool asPrefab = false, string nameOverride = null)
        {
            var sheet = JsonUtility.FromJson<Sheet>(File.ReadAllText(jsonPath));
            var pngSrc = Path.Combine(Path.GetDirectoryName(jsonPath), sheet.meta.image);
            var id = !string.IsNullOrEmpty(nameOverride) ? nameOverride : sheet.meta.pixelfx != null && !string.IsNullOrEmpty(sheet.meta.pixelfx.id) ? sheet.meta.pixelfx.id.Replace('/', '_') : Path.GetFileNameWithoutExtension(jsonPath);
            var destDir = Root + "/Fx/" + id; Directory.CreateDirectory(destDir);
            var pngDest = destDir + "/" + id + ".png";
            File.Copy(pngSrc, pngDest, true);
            AssetDatabase.Refresh();

            int texH = sheet.meta == null ? 0 : 0;
            var fs = sheet.meta.pixelfx != null && sheet.meta.pixelfx.frameSize != null ? sheet.meta.pixelfx.frameSize : new[] { sheet.frames[0].frame.w, sheet.frames[0].frame.h };
            var pv = sheet.meta.pixelfx != null && sheet.meta.pixelfx.pivot != null ? sheet.meta.pixelfx.pivot : new[] { fs[0] / 2, fs[1] / 2 };
            var pivot = new Vector2((float)pv[0] / fs[0], 1f - (float)pv[1] / fs[1]); // pixelfx pivot is measured from the top-left

            var imp = (TextureImporter)AssetImporter.GetAtPath(pngDest);
            imp.textureType = TextureImporterType.Sprite; imp.spriteImportMode = SpriteImportMode.Multiple;
            imp.spritePixelsPerUnit = ppu; ApplyPixelSettings(imp);
            // texture height is needed to flip y (Unity's origin is bottom-left)
            var tex = new Texture2D(2, 2); tex.LoadImage(File.ReadAllBytes(pngDest)); texH = tex.height; UnityEngine.Object.DestroyImmediate(tex);
            var metas = new List<SpriteMetaData>();
            for (int i = 0; i < sheet.frames.Length; i++)
            {
                var f = sheet.frames[i].frame;
                metas.Add(new SpriteMetaData { name = id + "_" + i, rect = new Rect(f.x, texH - f.y - f.h, f.w, f.h), alignment = (int)SpriteAlignment.Custom, pivot = pivot });
            }
#pragma warning disable CS0618
            imp.spritesheet = metas.ToArray();
#pragma warning restore CS0618
            imp.SaveAndReimport();

            var sprites = new List<Sprite>();
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(pngDest)) if (o is Sprite s) sprites.Add(s);
            sprites.Sort((a, b) => ExtractIndex(a.name).CompareTo(ExtractIndex(b.name)));

            var go = new GameObject("Fx_" + id);
            Undo.RegisterCreatedObjectUndo(go, "Import pixelfx sheet");
            var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = sprites[0];
            var anim = go.AddComponent<PixelSpriteAnimator>();
            anim.frames = sprites.ToArray();
            anim.fps = sheet.meta.pixelfx != null && sheet.meta.pixelfx.fps > 0 ? sheet.meta.pixelfx.fps : 30f;
            anim.loop = sheet.meta.pixelfx == null || sheet.meta.pixelfx.loop;
            if (asPrefab)
            {
                var prefabPath = destDir + "/" + id + ".prefab";
                var prefab = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
                UnityEngine.Object.DestroyImmediate(go);
                AssetDatabase.SaveAssets();
                Debug.Log("[PixelPipeline] fx prefab: " + prefabPath);
                return prefab;
            }
            Selection.activeGameObject = go;
            return go;
        }

        static int ExtractIndex(string n) { int u = n.LastIndexOf('_'); return u >= 0 && int.TryParse(n.Substring(u + 1), out var i) ? i : 0; }

        // ---- shared ----------------------------------------------------------------------------------------------
        static void ConfigureSprite(string path, float ppu, Vector2 pivot)
        {
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.textureType = TextureImporterType.Sprite; imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = ppu; ApplyPixelSettings(imp);
            var st = new TextureImporterSettings(); imp.ReadTextureSettings(st);
            st.spriteAlignment = (int)SpriteAlignment.Custom; st.spritePivot = pivot; st.spriteMeshType = SpriteMeshType.FullRect;
            imp.SetTextureSettings(st);
            imp.SaveAndReimport();
        }

        static void ApplyPixelSettings(TextureImporter imp)
        {
            imp.filterMode = FilterMode.Point; imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false; imp.alphaIsTransparency = true; imp.wrapMode = TextureWrapMode.Clamp;
            imp.npotScale = TextureImporterNPOTScale.None; imp.maxTextureSize = 8192;
        }
    }

    /// <summary>Tiny JSON reader (objects, arrays, strings, numbers, bool, null) for layers.json's dictionary layout.</summary>
    static class MiniJson
    {
        public static object Parse(string s) { int i = 0; var v = Value(s, ref i); return v; }
        static void Ws(string s, ref int i) { while (i < s.Length && char.IsWhiteSpace(s[i])) i++; }
        static object Value(string s, ref int i)
        {
            Ws(s, ref i);
            char c = s[i];
            if (c == '{')
            {
                var d = new Dictionary<string, object>(); i++; Ws(s, ref i);
                if (s[i] == '}') { i++; return d; }
                for (;;) { Ws(s, ref i); var k = Str(s, ref i); Ws(s, ref i); i++; d[k] = Value(s, ref i); Ws(s, ref i); if (s[i++] == '}') return d; }
            }
            if (c == '[')
            {
                var l = new List<object>(); i++; Ws(s, ref i);
                if (s[i] == ']') { i++; return l; }
                for (;;) { l.Add(Value(s, ref i)); Ws(s, ref i); if (s[i++] == ']') return l; }
            }
            if (c == '"') return Str(s, ref i);
            int st = i; while (i < s.Length && ",]} \n\r\t".IndexOf(s[i]) < 0) i++;
            var t = s.Substring(st, i - st);
            if (t == "true") return true; if (t == "false") return false; if (t == "null") return null;
            return double.Parse(t, System.Globalization.CultureInfo.InvariantCulture);
        }
        static string Str(string s, ref int i)
        {
            i++; var sb = new System.Text.StringBuilder();
            while (s[i] != '"') { if (s[i] == '\\') { i++; sb.Append(s[i] == 'n' ? '\n' : s[i]); } else sb.Append(s[i]); i++; }
            i++; return sb.ToString();
        }
    }
}
