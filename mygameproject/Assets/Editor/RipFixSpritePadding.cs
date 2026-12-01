// RipFix: restore sprite padding lost by the rip.
//
// The ripped Sprite assets (Assets/Sprite/*.asset) were exported with their rect trimmed to the
// visible pixels, losing the transparent margins the original sprites had. UI images that use
// them therefore draw bigger than in the original game (e.g. phone app tiles overlap).
//
// For every Sprite asset that is the only sprite on its texture and is smaller than that texture,
// this tool:
//   1. sets the texture's own sprite settings to full-size (border and pivot converted so 9-slicing
//      and pivots still line up), and
//   2. re-points every reference in scenes, prefabs, materials, animations and data assets from the
//      trimmed Sprite asset to the texture's full-size sprite.
// Every file it changes is backed up to <project>/RipFixBackup first, and a log is written there.
//
// Menu: Tools > RipFix > Restore Sprite Padding   (run in Edit mode, not Play mode)
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class RipFixSpritePadding
{
    const int SpriteMainFileId = 21300000;

    [MenuItem("Tools/RipFix/Restore Sprite Padding")]
    static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("RipFix", "Stop Play mode first, then run this again.", "OK");
            return;
        }

        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string backupRoot = Path.Combine(projectRoot, "RipFixBackup");
        var log = new StringBuilder();

        // ---- 1. Find trimmed Sprite assets ----
        var spriteGuids = AssetDatabase.FindAssets("t:Sprite", new[] { "Assets/Sprite" });
        var byTexture = new Dictionary<string, List<(string guid, Sprite sprite)>>();
        foreach (string g in spriteGuids)
        {
            string p = AssetDatabase.GUIDToAssetPath(g);
            if (!p.EndsWith(".asset")) continue;
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(p);
            if (s == null || s.texture == null) continue;
            string texPath = AssetDatabase.GetAssetPath(s.texture);
            if (string.IsNullOrEmpty(texPath)) continue;
            string texGuid = AssetDatabase.AssetPathToGUID(texPath);
            if (!byTexture.TryGetValue(texGuid, out var list)) byTexture[texGuid] = list = new List<(string, Sprite)>();
            list.Add((g, s));
        }

        var remap = new Dictionary<string, string>(); // sprite asset guid -> texture guid
        int texturesChanged = 0;
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var kv in byTexture)
            {
                if (kv.Value.Count != 1) continue; // sprite sheets / atlases: leave alone
                var (spriteGuid, s) = kv.Value[0];
                var tex = s.texture;
                string texPath = AssetDatabase.GUIDToAssetPath(kv.Key);
                if (Path.GetFileName(texPath).StartsWith("sactx")) continue;
                var importer = AssetImporter.GetAtPath(texPath) as TextureImporter;
                if (importer == null || importer.textureType != TextureImporterType.Sprite) continue;
                if (importer.spriteImportMode != SpriteImportMode.Single) continue;

                Rect r = s.rect;
                float W = tex.width, H = tex.height;
                bool full = Mathf.Abs(r.x) < 0.5f && Mathf.Abs(r.y) < 0.5f &&
                            Mathf.Abs(r.width - W) < 0.5f && Mathf.Abs(r.height - H) < 0.5f;
                if (full) continue;
                if (r.xMax > W + 0.5f || r.yMax > H + 0.5f) continue; // doesn't fit: not a trimmed single sprite

                // Convert border and pivot from the trimmed rect to the full texture.
                Vector4 b = s.border; // L, B, R, T
                var fullBorder = new Vector4(
                    Mathf.Round(b.x + r.x),
                    Mathf.Round(b.y + r.y),
                    Mathf.Round(b.z + (W - r.xMax)),
                    Mathf.Round(b.w + (H - r.yMax)));
                if (b == Vector4.zero) fullBorder = Vector4.zero;
                Vector2 pivotPx = s.pivot + r.position;
                var fullPivot = new Vector2(pivotPx.x / W, pivotPx.y / H);

                // Back up the .meta before changing it.
                Backup(projectRoot, backupRoot, texPath + ".meta");

                importer.spriteBorder = fullBorder;
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = fullPivot;
                settings.spritePixelsPerUnit = s.pixelsPerUnit;
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();

                remap[spriteGuid] = kv.Key;
                texturesChanged++;
                log.AppendLine($"{AssetDatabase.GUIDToAssetPath(spriteGuid)} -> {texPath}  rect {r} in {W}x{H}, border {b} -> {fullBorder}, pivot -> {fullPivot}");
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
        }

        // ---- 2. Re-point references ----
        string[] exts = { ".unity", ".prefab", ".asset", ".mat", ".anim", ".controller", ".overrideController", ".playable", ".spriteatlas" };
        int filesChanged = 0, refsChanged = 0;
        if (remap.Count > 0)
        {
            var files = Directory.GetFiles(Application.dataPath, "*.*", SearchOption.AllDirectories)
                .Where(f => exts.Contains(Path.GetExtension(f)))
                .Where(f => !f.Replace('\\', '/').Contains("/Assets/Sprite/"))
                .ToArray();
            int i = 0;
            foreach (string f in files)
            {
                i++;
                if (i % 200 == 0 && EditorUtility.DisplayCancelableProgressBar("RipFix", "Updating sprite references... " + Path.GetFileName(f), (float)i / files.Length))
                    break;
                string text;
                try { text = File.ReadAllText(f); } catch { continue; }
                if (!text.Contains("type: 2}")) continue;

                int count = 0;
                var sb = new StringBuilder(text.Length);
                int pos = 0;
                const string key = "{fileID: 21300000, guid: ";
                while (true)
                {
                    int idx = text.IndexOf(key, pos, StringComparison.Ordinal);
                    if (idx < 0) { sb.Append(text, pos, text.Length - pos); break; }
                    int gStart = idx + key.Length;
                    int gEnd = text.IndexOf(',', gStart);
                    int close = text.IndexOf('}', gStart);
                    if (gEnd < 0 || close < 0) { sb.Append(text, pos, text.Length - pos); break; }
                    string guid = text.Substring(gStart, gEnd - gStart);
                    string tail = text.Substring(gEnd, close - gEnd + 1); // ", type: 2}"
                    sb.Append(text, pos, idx - pos);
                    if (remap.TryGetValue(guid, out string texGuid) && tail.Replace(" ", "") == ",type:2}")
                    {
                        sb.Append("{fileID: 21300000, guid: ").Append(texGuid).Append(", type: 3}");
                        count++;
                    }
                    else
                    {
                        sb.Append(text, idx, close - idx + 1);
                    }
                    pos = close + 1;
                }

                if (count > 0)
                {
                    string rel = f.Substring(projectRoot.Length + 1);
                    Backup(projectRoot, backupRoot, rel);
                    File.WriteAllText(f, sb.ToString(), new UTF8Encoding(false));
                    filesChanged++;
                    refsChanged += count;
                    log.AppendLine($"  {rel}: {count} reference(s)");
                }
            }
            EditorUtility.ClearProgressBar();
        }

        Directory.CreateDirectory(backupRoot);
        log.Insert(0, $"Sprites restored: {texturesChanged}, files updated: {filesChanged}, references updated: {refsChanged}{Environment.NewLine}");
        File.WriteAllText(Path.Combine(backupRoot, "sprite-padding-fix-log.txt"), log.ToString());
        AssetDatabase.Refresh();
        Debug.Log($"[RipFix] Restored padding on {texturesChanged} sprite(s); updated {refsChanged} reference(s) in {filesChanged} file(s). Log: RipFixBackup/sprite-padding-fix-log.txt");
    }

    static void Backup(string projectRoot, string backupRoot, string relativeOrAbsolute)
    {
        string abs = Path.IsPathRooted(relativeOrAbsolute) ? relativeOrAbsolute : Path.Combine(projectRoot, relativeOrAbsolute);
        if (!File.Exists(abs)) return;
        string rel = abs.Substring(projectRoot.Length + 1);
        string dest = Path.Combine(backupRoot, rel);
        Directory.CreateDirectory(Path.GetDirectoryName(dest));
        if (!File.Exists(dest)) File.Copy(abs, dest);
    }
}
#endif
