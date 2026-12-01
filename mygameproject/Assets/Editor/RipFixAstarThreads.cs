// RipFix: Tools > RipFix > Pathfinding On Main Thread
// A* Pathfinding in this rip calculates customer paths on a background thread. Browser (WebGL) builds have no
// threads, so path requests were never answered and customers stood still at their spawn points.
// This sets every AstarPath component in the shop scene to "Thread Count: None" (paths are calculated on the
// main thread in small time slices). That works in the editor, on PC and in the browser.
// The old value is written to RipFixBackup/astar-threads-fix.txt; set it back on the AstarPath component to revert.
#if UNITY_EDITOR
using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class RipFixAstarThreads
{
    const string ScenePath = "Assets/1_Game/Scenes/StartOptimized.unity";

    [MenuItem("Tools/RipFix/Pathfinding On Main Thread")]
    public static void Run()
    {
        Type astar = Type.GetType("AstarPath, AstarPathfindingProject");
        if (astar == null) { Debug.LogError("[RipFix] AstarPath type not found"); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var log = new StringBuilder("A* thread fix " + DateTime.Now + "\n");
        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        bool wasLoaded = scene.IsValid() && scene.isLoaded;
        try
        {
            EditorUtility.DisplayProgressBar("RipFix", "Opening the shop scene (large, takes a while)...", 0.3f);
            if (!wasLoaded) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            int changed = 0, found = 0;
            foreach (GameObject root in scene.GetRootGameObjects())
                foreach (Component c in root.GetComponentsInChildren(astar, true))
                {
                    found++;
                    var so = new SerializedObject(c);
                    SerializedProperty p = so.FindProperty("threadCount");
                    if (p == null) { log.AppendLine("threadCount property missing on " + c.name); continue; }
                    string before = p.propertyType == SerializedPropertyType.Enum && p.enumValueIndex >= 0 && p.enumValueIndex < p.enumNames.Length
                        ? p.enumNames[p.enumValueIndex] : p.intValue.ToString();
                    log.AppendLine($"{GetPath(c.transform)}: threadCount was {before} (int {p.intValue})");
                    if (p.intValue != 0)
                    {
                        p.intValue = 0;                       // ThreadCount.None
                        so.ApplyModifiedPropertiesWithoutUndo();
                        changed++;
                    }
                }
            log.AppendLine($"AstarPath components found: {found}, changed to None: {changed}");
            if (changed > 0)
            {
                EditorUtility.DisplayProgressBar("RipFix", "Saving the shop scene...", 0.7f);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                log.AppendLine("Scene saved.");
            }
        }
        catch (Exception e) { log.AppendLine("ERROR: " + e); Debug.LogException(e); }
        finally
        {
            if (!wasLoaded && scene.IsValid()) EditorSceneManager.CloseScene(scene, true);
            EditorUtility.ClearProgressBar();
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string outPath = Path.Combine(projectRoot, "RipFixBackup", "astar-threads-fix.txt");
            Directory.CreateDirectory(Path.GetDirectoryName(outPath));
            File.WriteAllText(outPath, log.ToString());
            Debug.Log("[RipFix] " + log.ToString().Replace("\n", " | "));
        }
    }

    static string GetPath(Transform t)
    {
        string s = t.name;
        while (t.parent != null) { t = t.parent; s = t.name + "/" + s; }
        return s;
    }
}
#endif
