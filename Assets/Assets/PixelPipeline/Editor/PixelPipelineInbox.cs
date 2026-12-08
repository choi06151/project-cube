using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace PixelPipeline.Editor
{
    /// <summary>
    /// Watches &lt;project&gt;/PixelPipelineInbox (outside Assets, so Unity does not import the raw files) and turns what the
    /// external pipeline drops there into prefabs under Assets/PixelPipeline/Generated, with no menu click:
    ///   Inbox/Parallax/&lt;name&gt;/{layers.json, *.png, .ready}   ->  Generated/Parallax/&lt;name&gt;/&lt;name&gt;.prefab
    ///   Inbox/Fx/&lt;name&gt;/{*.json, *.png, .ready}               ->  Generated/Fx/&lt;id&gt;/&lt;id&gt;.prefab
    /// The pipeline writes ".ready" last, so a half-copied folder is never read.
    /// </summary>
    [InitializeOnLoad]
    public static class PixelPipelineInbox
    {
        static double next;
        static readonly string InboxRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "PixelPipelineInbox"));

        static PixelPipelineInbox() { EditorApplication.update += Poll; }

        static void Poll()
        {
            if (EditorApplication.timeSinceStartup < next) return;
            next = EditorApplication.timeSinceStartup + 1.0;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating || !Directory.Exists(InboxRoot)) return;
            try
            {
                ProcessKind("Parallax", dir =>
                {
                    var name = Path.GetFileName(dir);
                    PixelPipelineImporter.ImportParallax(dir, name, PixelPipelineImporter.DefaultPpu, false, true);
                });
                ProcessKind("Fx", dir =>
                {
                    foreach (var j in Directory.GetFiles(dir, "*.json")) PixelPipelineImporter.ImportSheet(j, PixelPipelineImporter.DefaultPpu, true, Path.GetFileName(dir));  // folder name = the pick (e.g. fire_torch_ice), so variants of one effect never overwrite each other
                });
            }
            catch (Exception e) { Debug.LogError("[PixelPipeline] inbox import failed: " + e); }
        }

        static void ProcessKind(string kind, Action<string> import)
        {
            var root = Path.Combine(InboxRoot, kind);
            if (!Directory.Exists(root)) return;
            foreach (var dir in Directory.GetDirectories(root))
            {
                var ready = Path.Combine(dir, ".ready");
                if (!File.Exists(ready)) continue;
                File.Delete(ready);                 // consume first: a failing import must not loop forever
                import(dir);
                Directory.Delete(dir, true);
                Debug.Log($"[PixelPipeline] imported {kind}/{Path.GetFileName(dir)} from the inbox");
            }
        }
    }
}
