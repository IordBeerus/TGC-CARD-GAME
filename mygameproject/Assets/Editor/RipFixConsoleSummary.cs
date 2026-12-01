// RipFix: collect each distinct Console warning/error once (with a count) so they can be reviewed
// without wading through repeats. Writes <project>/RipFixBackup/console_summary.txt every few seconds.
// Menu: Tools > RipFix > Clear Console Summary   (starts a fresh count)
#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class RipFixConsoleSummary
{
    class Entry { public LogType type; public string message; public string stack; public int count; }

    static readonly Dictionary<string, Entry> s_Entries = new Dictionary<string, Entry>();
    static readonly object s_Lock = new object();
    static double s_NextWrite;
    static bool s_Dirty;

    static RipFixConsoleSummary()
    {
        Application.logMessageReceivedThreaded += OnLog;
        EditorApplication.update += Tick;
    }

    static void OnLog(string message, string stack, LogType type)
    {
        if (type == LogType.Log) return;
        string firstLine = message.Split('\n')[0];
        string key = type + "|" + firstLine;
        lock (s_Lock)
        {
            if (!s_Entries.TryGetValue(key, out var e))
            {
                if (s_Entries.Count > 2000) return;
                s_Entries[key] = e = new Entry { type = type, message = message, stack = stack };
            }
            e.count++;
            s_Dirty = true;
        }
    }

    static void Tick()
    {
        if (!s_Dirty || EditorApplication.timeSinceStartup < s_NextWrite) return;
        s_NextWrite = EditorApplication.timeSinceStartup + 5;
        Write();
    }

    static void Write()
    {
        var sb = new StringBuilder();
        lock (s_Lock)
        {
            s_Dirty = false;
            foreach (var e in s_Entries.Values.OrderByDescending(x => x.type == LogType.Exception || x.type == LogType.Error).ThenByDescending(x => x.count))
            {
                sb.AppendLine($"=== [{e.type}] x{e.count}");
                sb.AppendLine(e.message.Length > 1500 ? e.message.Substring(0, 1500) : e.message);
                if (!string.IsNullOrEmpty(e.stack))
                    sb.AppendLine(string.Join("\n", e.stack.Split('\n').Take(8)));
                sb.AppendLine();
            }
        }
        string path = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "RipFixBackup", "console_summary.txt");
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllText(path, sb.ToString());
    }

    [MenuItem("Tools/RipFix/Clear Console Summary")]
    static void Clear()
    {
        lock (s_Lock) { s_Entries.Clear(); s_Dirty = true; }
        Write();
    }
}
#endif
