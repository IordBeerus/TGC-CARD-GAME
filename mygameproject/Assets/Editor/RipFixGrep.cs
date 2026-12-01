// RipFix: one-shot code search used while fixing console warnings. Runs once when RipFixBackup/grep_request.txt exists.
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class RipFixGrep
{
    static RipFixGrep()
    {
        EditorApplication.delayCall += () =>
        {
            string root = Path.GetDirectoryName(Application.dataPath);
            string req = Path.Combine(root, "RipFixBackup", "grep_request.txt");
            if (!File.Exists(req)) return;
            var patterns = File.ReadAllLines(req).Where(l => l.Trim().Length > 0).ToArray();
            File.Delete(req);
            var sb = new StringBuilder();
            foreach (var file in Directory.GetFiles(Path.Combine(Application.dataPath, "Scripts"), "*.cs", SearchOption.AllDirectories))
            {
                var lines = File.ReadAllLines(file);
                for (int i = 0; i < lines.Length; i++)
                    foreach (var p in patterns)
                        if (Regex.IsMatch(lines[i], p))
                        {
                            sb.AppendLine(file.Substring(Application.dataPath.Length) + ":" + (i + 1) + ": " + lines[i].Trim());
                            break;
                        }
            }
            File.WriteAllText(Path.Combine(root, "RipFixBackup", "grep_result.txt"), sb.ToString());
            Debug.Log("[RipFix] grep done");
        };
    }
}
