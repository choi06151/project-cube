// 원본 셰이더와 분리 후 셰이더를 같은 프레임에 같은 값으로 그려 화소를 대조한다. 편집 모드, 임시 오브젝트만 쓴다.
var oldShader = UnityEngine.Resources.Load<UnityEngine.Shader>("Graytail/TempOldDiorama");
var newShader = UnityEngine.Resources.Load<UnityEngine.Shader>("Graytail/VoxelDioramaGraytail");
var grounds = new[] { "_GtForestGround", "_GtSnowGround", "_GtDesertGround", "_GtVolcanoGround", "_GtCrystalGround", "_GtMushroomGround", "_GtGrassGround" };
var saved = System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(grounds, g => UnityEngine.Shader.GetGlobalFloat(g)));
var root = new UnityEngine.GameObject("pixeldiff") { hideFlags = UnityEngine.HideFlags.HideAndDontSave };
var rt = new UnityEngine.RenderTexture(512, 512, 24);
var tex = new UnityEngine.Texture2D(512, 512, UnityEngine.TextureFormat.RGBA32, false);
var sb = new System.Text.StringBuilder();
try
{
    var cube = UnityEngine.GameObject.CreatePrimitive(UnityEngine.PrimitiveType.Cube);
    cube.transform.SetParent(root.transform);
    cube.transform.position = new UnityEngine.Vector3(5000f, 0f, 5000f);
    cube.transform.localScale = new UnityEngine.Vector3(40f, 6f, 40f);
    var renderer = cube.GetComponent<UnityEngine.MeshRenderer>();
    var cam = new UnityEngine.GameObject("cam").AddComponent<UnityEngine.Camera>();
    cam.transform.SetParent(root.transform);
    cam.transform.rotation = UnityEngine.Quaternion.Euler(40f, 30f, 0f);
    cam.transform.position = cube.transform.position - cam.transform.forward * 100f;
    cam.orthographic = true; cam.orthographicSize = 20f; cam.clearFlags = UnityEngine.CameraClearFlags.SolidColor;
    cam.backgroundColor = UnityEngine.Color.magenta; cam.targetTexture = rt; cam.enabled = false;

    UnityEngine.Color32[] Shot(UnityEngine.Shader shader, bool plain)
    {
        var mat = new UnityEngine.Material(shader);
        mat.SetFloat("_MacroStrength", 0.5f);
        mat.SetFloat("_VoxelStep", 0.5f);
        mat.SetFloat("_PlainProp", plain ? 1f : 0f);
        var cmd = new UnityEngine.Rendering.CommandBuffer();
        cmd.SetRenderTarget(rt);
        cmd.ClearRenderTarget(true, true, UnityEngine.Color.magenta);
        cmd.SetViewProjectionMatrices(cam.worldToCameraMatrix, cam.projectionMatrix);
        cmd.SetGlobalVector("_WorldSpaceCameraPos", cam.transform.position);
        cmd.SetGlobalVector("_MainLightPosition", new UnityEngine.Vector4(0.4f, 0.8f, -0.45f, 0f));
        cmd.SetGlobalVector("_MainLightColor", UnityEngine.Color.white);
        cmd.DrawMesh(cube.GetComponent<UnityEngine.MeshFilter>().sharedMesh, cube.transform.localToWorldMatrix, mat, 0, 0);
        UnityEngine.Graphics.ExecuteCommandBuffer(cmd);
        cmd.Release();
        UnityEngine.RenderTexture.active = rt;
        tex.ReadPixels(new UnityEngine.Rect(0, 0, 512, 512), 0, 0);
        UnityEngine.RenderTexture.active = null;
        var pixels = tex.GetPixels32();
        UnityEngine.Object.DestroyImmediate(mat);
        return pixels;
    }

    // 주 스레드에서 컴파일 완료를 기다리면 끝나지 않는다. 비동기 컴파일을 꺼서 그리기 전에 끝나게 한다.
    UnityEditor.ShaderUtil.allowAsyncCompilation = false;

    UnityEngine.Color32[] baseline = null;
    var cases = new System.Collections.Generic.List<(string, int, int)> { ("none", -1, -1) };
    for (int i = 0; i < grounds.Length; i++) cases.Add((grounds[i], i, -1));
    cases.Add(("desert+snow", 2, 1)); cases.Add(("volcano+crystal", 3, 4)); cases.Add(("forest+mushroom", 0, 5));
    foreach (var (name, a, b) in cases)
    {
        for (int plainIndex = 0; plainIndex < 2; plainIndex++)
        {
            for (int i = 0; i < grounds.Length; i++) UnityEngine.Shader.SetGlobalFloat(grounds[i], i == a || i == b ? (b >= 0 ? 0.5f : 1f) : 0f);
            var before = Shot(oldShader, plainIndex == 1);
            var after = Shot(newShader, plainIndex == 1);
            int differ = 0, max = 0, drawn = 0, effect = 0;
            for (int p = 0; p < before.Length; p++)
            {
                int d = System.Math.Max(System.Math.Abs(before[p].r - after[p].r), System.Math.Max(System.Math.Abs(before[p].g - after[p].g), System.Math.Abs(before[p].b - after[p].b)));
                if (d > 0) differ++;
                if (d > max) max = d;
                if (!(before[p].r > 250 && before[p].g < 5 && before[p].b > 250)) drawn++;
                if (name == "none" && plainIndex == 0) continue;
                if (baseline != null && plainIndex == 0 && !before[p].Equals(baseline[p])) effect++;
            }
            if (name == "none" && plainIndex == 0) baseline = before;
            sb.AppendLine($"{name} plain={plainIndex} drawn={drawn} changedByEffect={effect} oldVsNewPixels={differ} maxDelta={max}");
        }
    }
}
finally
{
    UnityEditor.ShaderUtil.allowAsyncCompilation = true;
    for (int i = 0; i < grounds.Length; i++) UnityEngine.Shader.SetGlobalFloat(grounds[i], saved[i]);
    rt.Release();
    UnityEngine.Object.DestroyImmediate(rt);
    UnityEngine.Object.DestroyImmediate(tex);
    UnityEngine.Object.DestroyImmediate(root);
}
System.IO.File.WriteAllText("C:/Users/choi0/AppData/Local/Temp/claude/ec42e044209f4e7d/8b8a14d4-3ecc-432b-a019-1538b1798536/scratchpad/pixel-out.txt", sb.ToString());
return sb.ToString();
