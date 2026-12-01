// One-time fix for AssetRipper exports.
//
// Some ripped .asset/.prefab files point at objects that live *inside* a scene
// (e.g. {fileID: 305985, guid: <scene guid>, type: 2}). An asset can't reference
// scene objects, and Unity 6 loops forever importing them, spamming
// "Do not use ReadObjectThreaded on scene objects!".
//
// This script runs when the editor loads scripts, which happens before those
// assets are imported. It replaces every such reference with {fileID: 0}.
// Originals are copied to <project>/RipFixBackup/ first, and a log of every
// change is written there. It runs only once (delete
// RipFixBackup/scene-ref-fix.done to run it again).

#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class FixRippedSceneReferences
{
    static readonly string[] Extensions =
    {
        ".asset", ".prefab", ".mat", ".controller", ".overrideController", ".playable", ".anim"
    };

    const long MaxFileBytes = 120L * 1024 * 1024;

    static FixRippedSceneReferences()
    {
        try { Run(); }
        catch (Exception e) { Debug.LogError("[RipFix] Scene reference fix failed: " + e); }
    }

    static void Run()
    {
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string backupRoot = Path.Combine(projectRoot, "RipFixBackup");
        string doneMarker = Path.Combine(backupRoot, "scene-ref-fix.done");
        if (File.Exists(doneMarker)) return;

        string assetsDir = Application.dataPath;

        // 1. Collect the GUIDs of every scene in the project.
        var sceneGuids = new List<string>();
        foreach (string meta in Directory.GetFiles(assetsDir, "*.unity.meta", SearchOption.AllDirectories))
        {
            foreach (string line in File.ReadLines(meta))
            {
                if (line.StartsWith("guid: "))
                {
                    sceneGuids.Add(line.Substring(6).Trim());
                    break;
                }
            }
        }
        if (sceneGuids.Count == 0) return;

        var refPattern = new Regex(
            @"\{fileID: -?\d+, guid: (" + string.Join("|", sceneGuids) + @"), type: \d+\}",
            RegexOptions.Compiled);

        // 2. Scan assets and clear any reference into a scene.
        var log = new StringBuilder();
        log.AppendLine("Scene GUIDs: " + string.Join(", ", sceneGuids));
        int filesChanged = 0, refsCleared = 0;
        var utf8NoBom = new UTF8Encoding(false);

        foreach (string path in Directory.GetFiles(assetsDir, "*.*", SearchOption.AllDirectories))
        {
            string ext = Path.GetExtension(path);
            if (Array.IndexOf(Extensions, ext) < 0) continue;

            var info = new FileInfo(path);
            if (info.Length > MaxFileBytes) continue;

            string text;
            try { text = File.ReadAllText(path); }
            catch { continue; }

            bool mentionsScene = false;
            foreach (string g in sceneGuids)
                if (text.Contains(g)) { mentionsScene = true; break; }
            if (!mentionsScene) continue;

            int count = 0;
            string fixedText = refPattern.Replace(text, m => { count++; return "{fileID: 0}"; });
            if (count == 0) continue;

            string relative = path.Substring(projectRoot.Length + 1);
            string backupPath = Path.Combine(backupRoot, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(backupPath));
            if (!File.Exists(backupPath)) File.Copy(path, backupPath);

            File.WriteAllText(path, fixedText, utf8NoBom);
            filesChanged++;
            refsCleared += count;
            log.AppendLine(relative + " : " + count + " reference(s) cleared");
        }

        Directory.CreateDirectory(backupRoot);
        log.Insert(0, "Files changed: " + filesChanged + ", references cleared: " + refsCleared + Environment.NewLine);
        File.WriteAllText(Path.Combine(backupRoot, "scene-ref-fix-log.txt"), log.ToString());
        File.WriteAllText(doneMarker, DateTime.Now.ToString("u"));

        Debug.Log("[RipFix] Cleared " + refsCleared + " scene reference(s) in " + filesChanged +
                  " file(s). Originals backed up to RipFixBackup/.");
    }
}
#endif
