// RipFix: finds things the rip left missing or broken.
// Menu: Tools > RipFix > Audit Missing Assets   -> writes RipFixBackup/missing_assets_report.txt
// Checks: shaders that are still ripped placeholders, materials with no/placeholder shader,
// missing scripts and broken object references in prefabs and the game's scenes.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class RipFixAudit
{
    [MenuItem("Tools/RipFix/Audit Missing Assets")]
    static void Run()
    {
        var sb = new StringBuilder();
        string root = Path.GetDirectoryName(Application.dataPath);

        // 1. placeholder shaders
        var placeholderShaders = new HashSet<string>();
        foreach (var f in Directory.GetFiles(Application.dataPath, "*.shader", SearchOption.AllDirectories))
            if (File.ReadAllText(f).Contains("DummyShaderTextExporter"))
                placeholderShaders.Add("Assets" + f.Substring(Application.dataPath.Length).Replace('\\', '/'));
        sb.AppendLine("== Shaders still ripped placeholders (draw plain white / nothing): " + placeholderShaders.Count);
        foreach (var s in placeholderShaders.OrderBy(x => x)) sb.AppendLine("  " + s);

        // 2. materials using missing or placeholder shaders
        var badMats = new List<string>();
        foreach (var guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets" }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) continue;
            if (m.shader == null || m.shader.name == "Hidden/InternalErrorShader") badMats.Add(path + "  (shader missing)");
            else if (placeholderShaders.Contains(AssetDatabase.GetAssetPath(m.shader))) badMats.Add(path + "  (placeholder: " + m.shader.name + ")");
        }
        sb.AppendLine().AppendLine("== Materials with a missing or placeholder shader: " + badMats.Count);
        foreach (var s in badMats.OrderBy(x => x)) sb.AppendLine("  " + s);

        // 3. prefabs
        var prefabIssues = new List<string>();
        int i = 0;
        var prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" });
        foreach (var guid in prefabGuids)
        {
            if (++i % 50 == 0) EditorUtility.DisplayProgressBar("RipFix audit", "Prefabs", (float)i / prefabGuids.Length);
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (go != null) CheckObjects(go.GetComponentsInChildren<Transform>(true).Select(t => t.gameObject), path, prefabIssues);
        }
        EditorUtility.ClearProgressBar();
        sb.AppendLine().AppendLine("== Prefab problems: " + prefabIssues.Count);
        foreach (var s in prefabIssues) sb.AppendLine("  " + s);

        // 4. scenes in the build
        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            var active = SceneManager.GetActiveScene().path;
            foreach (var bs in EditorBuildSettings.scenes.Where(s => s.enabled))
            {
                EditorUtility.DisplayProgressBar("RipFix audit", bs.path, 0.9f);
                var scene = SceneManager.GetSceneByPath(bs.path);
                bool opened = !scene.isLoaded;
                if (opened) scene = EditorSceneManager.OpenScene(bs.path, OpenSceneMode.Additive);
                var issues = new List<string>();
                CheckObjects(scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject), bs.path, issues);
                sb.AppendLine().AppendLine("== Scene " + bs.path + " problems: " + issues.Count);
                foreach (var s in issues) sb.AppendLine("  " + s);
                if (opened && bs.path != active) EditorSceneManager.CloseScene(scene, true);
            }
            EditorUtility.ClearProgressBar();
        }

        string outPath = Path.Combine(root, "RipFixBackup", "missing_assets_report.txt");
        Directory.CreateDirectory(Path.GetDirectoryName(outPath));
        File.WriteAllText(outPath, sb.ToString());
        Debug.Log("[RipFix] Audit written to " + outPath);
        EditorUtility.RevealInFinder(outPath);
    }

    static void CheckObjects(IEnumerable<GameObject> objects, string where, List<string> issues)
    {
        foreach (var g in objects)
        {
            var comps = g.GetComponents<Component>();
            int missingScripts = comps.Count(c => c == null);
            if (missingScripts > 0) issues.Add(where + " : " + PathOf(g.transform) + " has " + missingScripts + " missing script(s)");
            foreach (var c in comps)
            {
                if (c == null || c is Transform) continue;
                var so = new SerializedObject(c);
                var it = so.GetIterator();
                while (it.Next(true))
                {
                    if (it.propertyType != SerializedPropertyType.ObjectReference) continue;
                    // reference stored but the object it points to isn't in the project
                    if (it.objectReferenceValue == null && it.objectReferenceInstanceIDValue != 0)
                        issues.Add(where + " : " + PathOf(g.transform) + " / " + c.GetType().Name + "." + it.propertyPath + " points to a missing asset");
                }
                if (c is Renderer r)
                    for (int k = 0; k < r.sharedMaterials.Length; k++)
                        if (r.sharedMaterials[k] == null && !(r is ParticleSystemRenderer))
                            issues.Add(where + " : " + PathOf(g.transform) + " / " + r.GetType().Name + " material slot " + k + " is empty");
                if (c is MeshFilter mf && mf.sharedMesh == null)
                    issues.Add(where + " : " + PathOf(g.transform) + " / MeshFilter has no mesh");
                if (c is SkinnedMeshRenderer smr && smr.sharedMesh == null)
                    issues.Add(where + " : " + PathOf(g.transform) + " / SkinnedMeshRenderer has no mesh");
                if (c is AudioSource a && a.clip == null && a.playOnAwake)
                    issues.Add(where + " : " + PathOf(g.transform) + " / AudioSource set to play but has no sound");
            }
        }
    }

    static string PathOf(Transform t) => t.parent == null ? t.name : PathOf(t.parent) + "/" + t.name;
}
