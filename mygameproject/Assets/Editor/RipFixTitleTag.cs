// RipFix: Tools > RipFix > Title: Replace Discord With Credit Tag
// Hides the Discord button on the title screen and puts a non-clickable tag in its place that reads
// "Ported by That Milkdud", styled like the game's own Feedback button in the opposite corner.
// The Title scene is backed up to RipFixBackup/TitleSceneBackup/Title.unity first; the log goes to
// RipFixBackup/title-tag-log.txt. Running it again just updates the existing tag.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class RipFixTitleTag
{
    const string ScenePath = "Assets/1_Game/Scenes/Title.unity";
    const string TagName = "PortedByTag";
    const string TagText = "Ported by That Milkdud";

    [MenuItem("Tools/RipFix/Title: Hide Feedback Button")]
    public static void HideFeedback()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        var log = new StringBuilder("Hide Feedback button " + DateTime.Now + "\n");
        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        bool wasLoaded = scene.IsValid() && scene.isLoaded;
        try
        {
            if (!wasLoaded) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject).ToList();
            GameObject feedback = all.FirstOrDefault(g => g.name == "FeedbackBtn");
            if (feedback == null) throw new Exception("FeedbackBtn not found in the Title scene");
            int nav = RemoveFromNavigation(feedback, all, log);
            feedback.SetActive(false);
            log.AppendLine($"FeedbackBtn hidden; navigation entries removed: {nav}");
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            log.AppendLine("Scene saved.");
        }
        catch (Exception e) { log.AppendLine("ERROR: " + e); Debug.LogException(e); }
        finally
        {
            if (!wasLoaded && scene.IsValid()) EditorSceneManager.CloseScene(scene, true);
            File.WriteAllText(Path.Combine(projectRoot, "RipFixBackup", "title-feedback-log.txt"), log.ToString());
            Debug.Log("[RipFix] " + log.ToString().Replace("\n", " | "));
        }
    }

    // removes every array entry (e.g. gamepad navigation rows) that points at the given button or its parts
    static int RemoveFromNavigation(GameObject button, List<GameObject> all, StringBuilder log)
    {
        var parts = new HashSet<UnityEngine.Object>(button.GetComponentsInChildren<Component>(true));
        parts.Add(button);
        int removed = 0;
        foreach (var mb in all.Where(g => g != null).SelectMany(g => g.GetComponents<MonoBehaviour>()))
        {
            if (mb == null) continue;
            var so = new SerializedObject(mb);
            var hits = new List<string>();
            var it = so.GetIterator();
            while (it.Next(true))
                if (it.propertyType == SerializedPropertyType.ObjectReference && it.objectReferenceValue != null &&
                    parts.Contains(it.objectReferenceValue) && it.propertyPath.EndsWith("]") && it.propertyPath.Contains(".Array.data["))
                    hits.Add(it.propertyPath);
            if (hits.Count == 0) continue;
            foreach (string path in hits.OrderByDescending(h => h))
            {
                int cut = path.LastIndexOf(".Array.data[", StringComparison.Ordinal);
                var arr = so.FindProperty(path.Substring(0, cut));
                int index = int.Parse(path.Substring(cut + ".Array.data[".Length).TrimEnd(']'));
                int before = arr.arraySize;
                arr.DeleteArrayElementAtIndex(index);
                if (arr.arraySize == before) arr.DeleteArrayElementAtIndex(index);
                removed++;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            log.AppendLine($"Removed {hits.Count} {button.name} entries from {mb.GetType().Name} on '{mb.gameObject.name}'");
        }
        return removed;
    }

    [MenuItem("Tools/RipFix/Title: Replace Discord With Credit Tag")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        var log = new StringBuilder("Title credit tag " + DateTime.Now + "\n");

        string backup = Path.Combine(projectRoot, "RipFixBackup", "TitleSceneBackup", "Title.unity");
        if (!File.Exists(backup))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(backup));
            File.Copy(Path.Combine(projectRoot, ScenePath), backup);
            log.AppendLine("Backed up scene to " + backup);
        }

        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        bool wasLoaded = scene.IsValid() && scene.isLoaded;
        try
        {
            if (!wasLoaded) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject).ToList();
            GameObject discord = all.FirstOrDefault(g => g.name == "DiscordBtn");
            GameObject feedback = all.FirstOrDefault(g => g.name == "FeedbackBtn");
            if (discord == null || feedback == null) throw new Exception("DiscordBtn or FeedbackBtn not found in the Title scene");

            // remove an earlier tag so this can be re-run
            foreach (var old in all.Where(g => g != null && g.name == TagName).ToList()) UnityEngine.Object.DestroyImmediate(old);

            GameObject tag = UnityEngine.Object.Instantiate(feedback, discord.transform.parent);
            tag.name = TagName;
            tag.SetActive(true);   // FeedbackBtn may itself be hidden; the tag copy must not be
            tag.transform.SetSiblingIndex(discord.transform.GetSiblingIndex() + 1);

            // same corner as the Discord button, wider so the text fits; right edge stays where Discord's was
            var src = (RectTransform)discord.transform;
            var rt = (RectTransform)tag.transform;
            rt.anchorMin = src.anchorMin; rt.anchorMax = src.anchorMax; rt.pivot = src.pivot;
            rt.localScale = src.localScale; rt.localRotation = src.localRotation;
            float rightEdge = src.anchoredPosition.x + src.sizeDelta.x * (1f - src.pivot.x) * src.localScale.x;
            float width = 780f;
            rt.sizeDelta = new Vector2(width, src.sizeDelta.y);
            rt.anchoredPosition = new Vector2(rightEdge - width * (1f - rt.pivot.x) * rt.localScale.x, src.anchoredPosition.y);

            // keep only the visuals: images and text. Buttons, hover/controller scripts and localization are removed,
            // so the tag can't be clicked and its text isn't replaced by the "Feedback" translation.
            int removed = 0;
            foreach (var mb in tag.GetComponentsInChildren<MonoBehaviour>(true).Reverse())
            {
                if (mb == null) continue;
                string ns = mb.GetType().Namespace ?? "";
                bool keep = (ns == "TMPro") || (mb is UnityEngine.UI.Graphic) || (mb is UnityEngine.UI.Mask) || (mb is UnityEngine.UI.RectMask2D);
                if (!keep) { log.AppendLine($"  removed {mb.GetType().FullName} from '{mb.gameObject.name}'"); UnityEngine.Object.DestroyImmediate(mb); removed++; }
            }
            foreach (var g in tag.GetComponentsInChildren<UnityEngine.UI.Graphic>(true)) g.raycastTarget = false;
            // the press/hover flash layer and click area are normally hidden by the button script removed above;
            // without it they would cover the tag in a plain white box
            foreach (var t in tag.GetComponentsInChildren<Transform>(true))
                if (t.name == "BtnInteraction" || t.name == "BtnRaycast")
                {
                    t.gameObject.SetActive(false);
                    log.AppendLine("Hid " + t.name);
                }
            log.AppendLine($"Removed {removed} interactive/localization components from the tag copy");

            int textsSet = 0;
            foreach (var mb in tag.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (mb == null || (mb.GetType().Namespace ?? "") != "TMPro") continue;
                var so = new SerializedObject(mb);
                var p = so.FindProperty("m_text");
                if (p == null) continue;
                p.stringValue = TagText;
                so.ApplyModifiedPropertiesWithoutUndo();
                textsSet++;
            }
            log.AppendLine("Text components set: " + textsSet);

            // take the Discord button out of gamepad navigation lists, then hide it
            var discordParts = new HashSet<UnityEngine.Object>(discord.GetComponentsInChildren<Component>(true));
            discordParts.Add(discord);
            int navRemoved = 0;
            foreach (var mb in all.Where(g => g != null).SelectMany(g => g.GetComponents<MonoBehaviour>()))
            {
                if (mb == null) continue;
                var so = new SerializedObject(mb);
                var hits = new List<string>();
                var it = so.GetIterator();
                while (it.Next(true))
                    if (it.propertyType == SerializedPropertyType.ObjectReference && it.objectReferenceValue != null &&
                        discordParts.Contains(it.objectReferenceValue) && it.propertyPath.EndsWith("]") && it.propertyPath.Contains(".Array.data["))
                        hits.Add(it.propertyPath);
                if (hits.Count == 0) continue;
                foreach (string path in hits.OrderByDescending(h => h))
                {
                    int cut = path.LastIndexOf(".Array.data[", StringComparison.Ordinal);
                    var arr = so.FindProperty(path.Substring(0, cut));
                    int index = int.Parse(path.Substring(cut + ".Array.data[".Length).TrimEnd(']'));
                    int before = arr.arraySize;
                    arr.DeleteArrayElementAtIndex(index);
                    if (arr.arraySize == before) arr.DeleteArrayElementAtIndex(index);
                    navRemoved++;
                }
                so.ApplyModifiedPropertiesWithoutUndo();
                log.AppendLine($"Removed {hits.Count} Discord entries from {mb.GetType().Name} on '{mb.gameObject.name}'");
            }
            discord.SetActive(false);
            log.AppendLine($"DiscordBtn hidden; navigation entries removed: {navRemoved}; tag at {rt.anchoredPosition} size {rt.sizeDelta}");

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            log.AppendLine("Scene saved.");
        }
        catch (Exception e) { log.AppendLine("ERROR: " + e); Debug.LogException(e); }
        finally
        {
            if (!wasLoaded && scene.IsValid()) EditorSceneManager.CloseScene(scene, true);
            string outPath = Path.Combine(projectRoot, "RipFixBackup", "title-tag-log.txt");
            File.WriteAllText(outPath, log.ToString());
            Debug.Log("[RipFix] " + log.ToString().Replace("\n", " | "));
        }
    }
}
#endif
