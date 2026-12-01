// RipFix: one-shot fixes for the remaining console errors.
// Runs once after compile when RipFixBackup/consolefix_request.txt exists (edit mode only).
//  1. Turns off the Steam start-up component (Steam isn't used for the WebGL version) -> removes the steam_api64 DllNotFoundException.
//  2. Re-links CGameManager.m_TextSO (input tooltip text) if it lost its reference in the rip -> removes the InputTooltipUI error.
//  3. Makes negative-scale BoxColliders positive (e.g. Door_Obstacle) without changing their shape -> removes the BoxCollider warning.
// Every scene/prefab it changes is copied to RipFixBackup/ConsoleFixBackup first. A log is written to RipFixBackup/consolefix_log.txt.
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class RipFixConsoleErrors
{
    static string Root => Path.GetDirectoryName(Application.dataPath);
    static string BackupDir => Path.Combine(Root, "RipFixBackup", "ConsoleFixBackup");
    static readonly StringBuilder Log = new StringBuilder();

    static RipFixConsoleErrors()
    {
        EditorApplication.delayCall += () =>
        {
            string req = Path.Combine(Root, "RipFixBackup", "consolefix_request.txt");
            if (!File.Exists(req) || EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete(req);
            Run();
        };
    }

    [MenuItem("Tools/RipFix/Fix Console Errors")]
    static void Run()
    {
        Log.Clear();
        Directory.CreateDirectory(BackupDir);
        var textSO = FindTextSO();
        if (textSO != null)
        {
            const string refPath = "Assets/Resources/RipFixTextSORef.asset";
            var holder = AssetDatabase.LoadAssetAtPath<RipFixTextSORef>(refPath);
            if (holder == null) { holder = ScriptableObject.CreateInstance<RipFixTextSORef>(); AssetDatabase.CreateAsset(holder, refPath); }
            holder.textSO = textSO;
            EditorUtility.SetDirty(holder);
            AssetDatabase.SaveAssets();
            Log.AppendLine("Runtime text-data reference saved to " + refPath);
        }

        // prefabs
        foreach (var guid in AssetDatabase.FindAssets("t:Prefab"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.StartsWith("Assets/")) continue;
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (go == null) continue;
            bool needs = go.GetComponentsInChildren<MonoBehaviour>(true).Any(m => m != null && (IsSteamStarter(m) || (m is CGameManager gm && gm.m_TextSO == null && textSO != null)))
                         || go.GetComponentsInChildren<BoxCollider>(true).Any(HasNegativeScale);
            if (!needs) continue;
            Backup(path);
            var contents = PrefabUtility.LoadPrefabContents(path);
            bool changed = FixObjects(contents.GetComponentsInChildren<Transform>(true).Select(t => t.gameObject), textSO, path);
            if (changed) PrefabUtility.SaveAsPrefabAsset(contents, path);
            PrefabUtility.UnloadPrefabContents(contents);
        }

        // scenes in the build
        var active = SceneManager.GetActiveScene().path;
        foreach (var s in EditorBuildSettings.scenes.Where(s => s.enabled))
        {
            var scene = SceneManager.GetSceneByPath(s.path);
            bool openedHere = !scene.isLoaded;
            if (openedHere) scene = EditorSceneManager.OpenScene(s.path, OpenSceneMode.Additive);
            var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject).ToList();
            foreach (var g in all)
            {
                foreach (var gm in g.GetComponents<CGameManager>())
                    Log.AppendLine("CGameManager on " + g.name + " in " + s.path + " m_TextSO=" + (gm.m_TextSO ? AssetDatabase.GetAssetPath(gm.m_TextSO) : "NULL"));
                if (g.name.StartsWith("Door_Obstacle"))
                    Log.AppendLine("  " + g.name + " scale=" + g.transform.localScale + " children=" + g.transform.childCount + " comps=" +
                        string.Join(",", g.GetComponents<Component>().Select(c => c ? c.GetType().Name : "missing")));
            }
            bool needs = all.Any(g => g.GetComponents<MonoBehaviour>().Any(m => m != null && (IsSteamStarter(m) || (m is CGameManager gm && gm.m_TextSO == null && textSO != null)))
                                     || g.GetComponents<BoxCollider>().Any(HasNegativeScale));
            if (needs)
            {
                Backup(s.path);
                if (FixObjects(all, textSO, s.path))
                {
                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                }
            }
            else Log.AppendLine("No changes needed: " + s.path);
            if (openedHere && scene.path != active) EditorSceneManager.CloseScene(scene, true);
        }

        File.WriteAllText(Path.Combine(Root, "RipFixBackup", "consolefix_log.txt"), Log.ToString());
        Debug.Log("[RipFix] Console fixes done:\n" + Log);
    }

    static bool IsSteamStarter(MonoBehaviour m)
    {
        string n = m.GetType().FullName ?? "";
        return m.enabled && n.StartsWith("HeathenEngineering.SteamworksIntegration") && m.GetType().Name == "SteamworksBehaviour";
    }

    static bool HasNegativeScale(BoxCollider c)
    {
        var s = c.transform.localScale;
        return s.x < 0 || s.y < 0 || s.z < 0;
    }

    static Text_ScriptableObject FindTextSO()
    {
        var found = AssetDatabase.FindAssets("t:Text_ScriptableObject")
            .Select(AssetDatabase.GUIDToAssetPath)
            .Select(AssetDatabase.LoadAssetAtPath<Text_ScriptableObject>)
            .Where(a => a != null).ToList();
        Log.AppendLine("Text_ScriptableObject assets found: " + found.Count + (found.Count > 0 ? " (" + string.Join(", ", found.Select(AssetDatabase.GetAssetPath)) + ")" : ""));
        return found.Count == 1 ? found[0] : null;
    }

    static bool FixObjects(System.Collections.Generic.IEnumerable<GameObject> objects, Text_ScriptableObject textSO, string where)
    {
        bool changed = false;
        foreach (var g in objects)
        {
            foreach (var m in g.GetComponents<MonoBehaviour>())
            {
                if (m == null) continue;
                if (IsSteamStarter(m))
                {
                    m.enabled = false;
                    EditorUtility.SetDirty(m);
                    Log.AppendLine("Disabled Steam start-up (" + m.GetType().Name + ") on " + g.name + " in " + where);
                    changed = true;
                }
                if (m is CGameManager gm && gm.m_TextSO == null && textSO != null)
                {
                    gm.m_TextSO = textSO;
                    EditorUtility.SetDirty(gm);
                    Log.AppendLine("Linked CGameManager.m_TextSO -> " + textSO.name + " on " + g.name + " in " + where);
                    changed = true;
                }
            }
            foreach (var c in g.GetComponents<BoxCollider>())
            {
                if (!HasNegativeScale(c)) continue;
                var t = c.transform;
                var s = t.localScale;
                // A box is symmetric, so flipping the scale sign only moves its centre; mirror the centre to keep the same shape.
                // Only safe when nothing else on the object (meshes, children) depends on the mirrored scale.
                var mf = g.GetComponent<MeshFilter>();
                bool symmetricMesh = mf == null || (mf.sharedMesh != null && (mf.sharedMesh.name == "Cube" || mf.sharedMesh.name == "Quad") && mf.sharedMesh.bounds.center.sqrMagnitude < 1e-6f);
                if ((g.GetComponent<Renderer>() != null && !symmetricMesh) || t.childCount > 0 || g.GetComponents<Collider>().Length > 1)
                {
                    Log.AppendLine("Skipped negative-scale collider (has renderer/children): " + g.name + " in " + where);
                    continue;
                }
                var sign = new Vector3(Mathf.Sign(s.x), Mathf.Sign(s.y), Mathf.Sign(s.z));
                Undo.RecordObject(t, "RipFix collider");
                Undo.RecordObject(c, "RipFix collider");
                c.center = Vector3.Scale(c.center, sign);
                t.localScale = new Vector3(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z));
                EditorUtility.SetDirty(t); EditorUtility.SetDirty(c);
                Log.AppendLine("Made collider scale positive: " + g.name + " " + s + " in " + where);
                changed = true;
            }
        }
        return changed;
    }

    static void Backup(string assetPath)
    {
        string src = Path.Combine(Root, assetPath);
        string dst = Path.Combine(BackupDir, assetPath.Replace('/', '_'));
        if (!File.Exists(dst)) File.Copy(src, dst);
    }
}
