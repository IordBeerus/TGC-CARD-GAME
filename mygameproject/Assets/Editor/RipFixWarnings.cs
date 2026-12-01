// RipFix: one-shot fixes for the remaining console warnings. Runs once when RipFixBackup/warnfix_request.txt exists.
// Every file it changes is copied to RipFixBackup/WarningFixBackup first; a log goes to RipFixBackup/warnfix_log.txt.
//  - "Parent of RectTransform is being set with parent property": x.parent = y  ->  x.SetParent(y, true)  (identical behaviour)
//  - "DontDestroyOnLoad only works for root GameObjects": skip the call for non-root objects (Unity ignored it anyway)
//  - "You are trying to create a MonoBehaviour using the 'new' keyword": placeholder fields start as null instead
//    (the game only ever checks them with Unity's null test, which already treated the placeholder as null)
//  - "BoxCollider does not support negative scale": the collider moves to a child that cancels the mirroring, same shape
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class RipFixWarnings
{
    static string Root => Path.GetDirectoryName(Application.dataPath);
    static string BackupDir => Path.Combine(Root, "RipFixBackup", "WarningFixBackup");
    static readonly StringBuilder Log = new StringBuilder();

    static RipFixWarnings()
    {
        EditorApplication.delayCall += () =>
        {
            string req = Path.Combine(Root, "RipFixBackup", "warnfix_request.txt");
            if (!File.Exists(req) || EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete(req);
            Run();
        };
    }

    static void Run()
    {
        Log.Clear();
        Directory.CreateDirectory(BackupDir);
        FixColliders();
        FixScripts();
        File.WriteAllText(Path.Combine(Root, "RipFixBackup", "warnfix_log.txt"), Log.ToString());
        Debug.Log("[RipFix] Warning fixes done:\n" + Log);
        AssetDatabase.Refresh();
    }

    static void Backup(string fullPath)
    {
        string rel = fullPath.Substring(Root.Length).TrimStart('\\', '/').Replace('\\', '_').Replace('/', '_');
        string dst = Path.Combine(BackupDir, rel);
        if (!File.Exists(dst)) File.Copy(fullPath, dst);
    }

    static readonly Regex ParentAssign = new Regex(@"^(\s*)(.+?)\.parent\s*=\s*(?!=)(.+?);\s*$");
    static readonly Regex DDOL = new Regex(@"(?:UnityEngine\.)?Object\.DontDestroyOnLoad\(");
    static readonly Regex NewPlaceholder = new Regex(@"=\s*new\s+(InteractableCard3d|PlayCardSearchSelectionCardUI)\s*\(\s*\)\s*;");

    static void FixScripts()
    {
        string scripts = Path.Combine(Application.dataPath, "Scripts");
        foreach (var file in Directory.GetFiles(scripts, "*.cs", SearchOption.AllDirectories))
        {
            var lines = File.ReadAllLines(file);
            int changes = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                string l = lines[i];
                var m = ParentAssign.Match(l);
                if (m.Success && !l.Contains("==") && !l.TrimStart().StartsWith("//"))
                {
                    l = m.Groups[1].Value + m.Groups[2].Value + ".SetParent(" + m.Groups[3].Value + ", true);";
                }
                if (DDOL.IsMatch(l) && !file.EndsWith("RipFixUtil.cs"))
                    l = DDOL.Replace(l, "RipFixUtil.DontDestroyOnLoadSafe(");
                if (NewPlaceholder.IsMatch(l))
                    l = NewPlaceholder.Replace(l, "= null;");
                if (l != lines[i]) { lines[i] = l; changes++; }
            }
            if (changes > 0)
            {
                Backup(file);
                File.WriteAllLines(file, lines);
                Log.AppendLine("Edited " + file.Substring(Application.dataPath.Length) + " (" + changes + " lines)");
            }
        }
    }

    static void FixColliders()
    {
        var active = SceneManager.GetActiveScene().path;
        foreach (var s in EditorBuildSettings.scenes.Where(s => s.enabled))
        {
            var scene = SceneManager.GetSceneByPath(s.path);
            bool openedHere = !scene.isLoaded;
            if (openedHere) scene = EditorSceneManager.OpenScene(s.path, OpenSceneMode.Additive);
            var colliders = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<BoxCollider>(true))
                .Where(c => { var l = c.transform.lossyScale; return l.x < 0 || l.y < 0 || l.z < 0; }).ToList();
            if (colliders.Count > 0)
            {
                // anything in the scene that points at one of these colliders?
                var referenced = new HashSet<BoxCollider>();
                var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<MonoBehaviour>(true)).Where(m => m != null);
                foreach (var mb in all)
                {
                    var so = new SerializedObject(mb);
                    var it = so.GetIterator();
                    while (it.NextVisible(true))
                        if (it.propertyType == SerializedPropertyType.ObjectReference && it.objectReferenceValue is BoxCollider bc && colliders.Contains(bc))
                            referenced.Add(bc);
                }
                bool changed = false;
                foreach (var c in colliders)
                {
                    var go = c.gameObject;
                    bool hasScripts = go.GetComponents<MonoBehaviour>().Any(m => m != null);
                    if (referenced.Contains(c) || hasScripts || go.GetComponents<Collider>().Length > 1 || go.GetComponent<Rigidbody>() != null)
                    {
                        Log.AppendLine("Left as is (scripts/references depend on it): " + PathOf(go.transform) + " in " + s.path);
                        continue;
                    }
                    if (!changed) { Backup(System.IO.Path.Combine(Root, s.path)); changed = true; }
                    var ls = go.transform.lossyScale;
                    var sign = new Vector3(Mathf.Sign(ls.x), Mathf.Sign(ls.y), Mathf.Sign(ls.z));
                    var child = new GameObject("RipFixCollider");
                    child.layer = go.layer;
                    child.tag = go.tag;
                    child.isStatic = go.isStatic;
                    child.transform.SetParent(go.transform, false);
                    child.transform.localPosition = Vector3.zero;
                    child.transform.localRotation = Quaternion.identity;
                    child.transform.localScale = sign;   // cancels the mirror, so the child's world scale is positive
                    var nc = child.AddComponent<BoxCollider>();
                    nc.center = Vector3.Scale(c.center, sign);
                    nc.size = c.size;
                    nc.isTrigger = c.isTrigger;
                    nc.sharedMaterial = c.sharedMaterial;
                    nc.enabled = c.enabled;
                    nc.includeLayers = c.includeLayers;
                    nc.excludeLayers = c.excludeLayers;
                    nc.layerOverridePriority = c.layerOverridePriority;
                    Object.DestroyImmediate(c, true);
                    Log.AppendLine("Moved collider to positive-scale child: " + PathOf(go.transform) + " in " + s.path);
                }
                if (changed) { EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); }
            }
            if (openedHere && scene.path != active) EditorSceneManager.CloseScene(scene, true);
        }
    }

    static string PathOf(Transform t) => t.parent == null ? t.name : PathOf(t.parent) + "/" + t.name;
}
