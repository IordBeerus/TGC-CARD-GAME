// RipFix: one-click WebGL build (the project stays on the WebGL platform).
// Menu: Tools > RipFix > Build WebGL
// Builds the scenes listed in Build Settings to <TGC CARD GAME>/WebGLBuild/ and
// writes the result to <project>/RipFixBackup/build_result.txt.
#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class RipFixBuildWindows
{
    [MenuItem("Tools/RipFix/Build WebGL")]
    static void Build()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
        {
            if (!EditorUtility.DisplayDialog("RipFix",
                "The project isn't on the WebGL platform right now. Switch it to WebGL (re-imports assets) and build?",
                "Switch and build", "Cancel"))
                return;
        }

        // browser-friendly settings: files the loader can unpack itself (works with any web server), and enough memory
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.memoryGrowthMode = WebGLMemoryGrowthMode.Geometric;
        PlayerSettings.WebGL.maximumMemorySize = 4096;
        PlayerSettings.WebGL.dataCaching = true;
        // the rip had exception support off, so the first thrown/caught C# exception halted the whole game in the browser
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.FullWithStacktrace;
        // custom page: full window, dark background, no Unity logo/footer, own fullscreen button (Assets/WebGLTemplates/RipFix)
        PlayerSettings.WebGL.template = Directory.Exists(Path.Combine(Application.dataPath, "WebGLTemplates", "RipFix"))
            ? "PROJECT:RipFix" : "APPLICATION:Default";
        // the rip left every memory size at 0, and emcc refuses INITIAL_MEMORY=0
        var memLog = new StringBuilder();
        SetWebGLSetting("initialMemorySize", 256, memLog);
        SetWebGLSetting("geometricMemoryGrowthStep", 0.2f, memLog);
        SetWebGLSetting("memoryGeometricGrowthCap", 96, memLog);
        SetWebGLSetting("linearMemoryGrowthStep", 16, memLog);
        memLog.AppendLine(SetCodeOptimization("RuntimeSpeed"));
        EnsureInitialMemory(memLog);

        PrepareWebGLAssets();

        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string outDir = Path.Combine(Directory.GetParent(projectRoot).FullName, "WebGLBuild");
        Directory.CreateDirectory(outDir);

        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outDir,
            target = BuildTarget.WebGL,
            targetGroup = BuildTargetGroup.WebGL,
            options = BuildOptions.None,
        };

        var sb = new StringBuilder();
        sb.AppendLine("Started: " + DateTime.Now);
        sb.AppendLine("Scenes: " + string.Join(", ", scenes));
        sb.Append(memLog);
        sb.AppendLine("WebGL exceptionSupport = " + PlayerSettings.WebGL.exceptionSupport);
        sb.AppendLine("WebGL template = " + PlayerSettings.WebGL.template);
        sb.AppendLine(DescribePlugin("Assets/Plugins/Unity.Collections.dll"));
        sb.AppendLine(DescribePlugin("Assets/Plugins/WebGLOnly/Unity.Collections.dll"));
        WriteResult(projectRoot, sb.ToString() + "Building...\n");

        BuildReport report = BuildPipeline.BuildPlayer(options);
        var summary = report.summary;
        sb.AppendLine("Finished: " + DateTime.Now);
        sb.AppendLine($"Result: {summary.result}");
        sb.AppendLine($"Errors: {summary.totalErrors}  Warnings: {summary.totalWarnings}");
        sb.AppendLine($"Output: {summary.outputPath}  Size: {summary.totalSize / (1024 * 1024)} MB  Time: {summary.totalTime}");
        foreach (var step in report.steps)
            foreach (var msg in step.messages)
                if (msg.type == LogType.Error || msg.type == LogType.Exception)
                    sb.AppendLine($"[{step.name}] {msg.type}: {msg.content}");
        WriteResult(projectRoot, sb.ToString());
        Debug.Log("[RipFix] WebGL build " + summary.result + " -> " + summary.outputPath);
    }

    // Browser builds must fit in memory: give every texture a compressed WebGL version (max 1024px, 2048px for UI sprites)
    // and every sound a compressed WebGL version. Only the WebGL copies change; the originals and other platforms are untouched.
    [MenuItem("Tools/RipFix/Prepare Assets For WebGL")]
    static void PrepareWebGLAssets()
    {
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string done = Path.Combine(projectRoot, "RipFixBackup", "webgl-assets.done");
        if (File.Exists(done)) return;
        int changed = 0;
        try
        {
            AssetDatabase.StartAssetEditing();
            var texGuids = AssetDatabase.FindAssets("t:Texture", new[] { "Assets" });
            for (int i = 0; i < texGuids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(texGuids[i]);
                if (i % 100 == 0 && EditorUtility.DisplayCancelableProgressBar("RipFix: WebGL textures", path, (float)i / texGuids.Length)) break;
                if (path.Contains("/Editor/")) continue;
                if (!(AssetImporter.GetAtPath(path) is TextureImporter ti)) continue;
                var ps = ti.GetPlatformTextureSettings("WebGL");
                int cap = ti.textureType == TextureImporterType.Sprite ? 2048 : 1024;
                int max = Math.Min(ti.maxTextureSize, cap);
                if (ps.overridden && ps.maxTextureSize <= max && ps.format == TextureImporterFormat.Automatic && ps.textureCompression != TextureImporterCompression.Uncompressed) continue;
                ps.overridden = true;
                ps.maxTextureSize = max;
                ps.format = TextureImporterFormat.Automatic;
                ps.textureCompression = TextureImporterCompression.Compressed;
                ps.crunchedCompression = false;
                ti.SetPlatformTextureSettings(ps);
                ti.SaveAndReimport();
                changed++;
            }
            var audioGuids = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets" });
            foreach (var g in audioGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(g);
                if (!(AssetImporter.GetAtPath(path) is AudioImporter ai)) continue;
                var s = ai.GetOverrideSampleSettings("WebGL");
                if (ai.ContainsSampleSettingsOverride("WebGL") && s.compressionFormat == AudioCompressionFormat.AAC) continue;
                s.compressionFormat = AudioCompressionFormat.AAC;
                s.quality = 0.5f;
                s.loadType = AudioClipLoadType.CompressedInMemory;
                ai.SetOverrideSampleSettings("WebGL", s);
                ai.SaveAndReimport();
                changed++;
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
            EditorUtility.ClearProgressBar();
        }
        Directory.CreateDirectory(Path.GetDirectoryName(done));
        File.WriteAllText(done, "WebGL overrides set on " + changed + " assets at " + DateTime.Now);
        Debug.Log("[RipFix] WebGL asset overrides set on " + changed + " assets");
    }

    // set through reflection so a renamed property can never stop the editor scripts from compiling
    static void SetWebGLSetting(string name, object value, StringBuilder log)
    {
        try
        {
            var p = typeof(PlayerSettings.WebGL).GetProperty(name, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            if (p == null) { log.AppendLine("WebGL setting not found: " + name); return; }
            p.SetValue(null, Convert.ChangeType(value, p.PropertyType));
            log.AppendLine($"WebGL {name} = {p.GetValue(null)}");
        }
        catch (Exception e) { log.AppendLine($"WebGL {name} not set: {e.Message}"); }
    }

    // belt and braces: if the property route missed, write the serialized field directly
    static void EnsureInitialMemory(StringBuilder log)
    {
        var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
        if (assets == null || assets.Length == 0) { log.AppendLine("ProjectSettings.asset not loadable"); return; }
        var so = new SerializedObject(assets[0]);
        var prop = so.FindProperty("webGLInitialMemorySize");
        if (prop == null) { log.AppendLine("webGLInitialMemorySize field not found"); return; }
        if (prop.intValue < 32)
        {
            prop.intValue = 256;
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }
        log.AppendLine("webGLInitialMemorySize (serialized) = " + prop.intValue);
    }

    static string SetCodeOptimization(string value)
    {
        try
        {
            Type t = null;
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                if ((t = asm.GetType("UnityEditor.WebGL.UserBuildSettings")) != null) break;
            var p = t?.GetProperty("codeOptimization", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            if (p == null) return "WebGL code optimization setting not found (left as is)";
            p.SetValue(null, Enum.Parse(p.PropertyType, value));
            return "WebGL code optimization = " + p.GetValue(null);
        }
        catch (Exception e) { return "WebGL code optimization not set: " + e.Message; }
    }

    static string DescribePlugin(string path)
    {
        var pi = AssetImporter.GetAtPath(path) as PluginImporter;
        if (pi == null) return path + ": not imported";
        return $"{path}: editor={pi.GetCompatibleWithEditor()} webgl={pi.GetCompatibleWithPlatform(BuildTarget.WebGL)}";
    }

    static void WriteResult(string projectRoot, string text)
    {
        string path = Path.Combine(projectRoot, "RipFixBackup", "build_result.txt");
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllText(path, text);
    }
}
#endif
