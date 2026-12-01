// RipFix: Tools > RipFix > Play WebGL Build In Browser
// Starts PlayInBrowser.bat (next to the project folder), which serves WebGLBuild on http://localhost:8080 only
// and opens the game in your browser. Close the server window to stop it.
#if UNITY_EDITOR
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class RipFixPlayInBrowser
{
    [MenuItem("Tools/RipFix/Play WebGL Build In Browser")]
    static void Play()
    {
        string root = Directory.GetParent(Directory.GetParent(Application.dataPath).FullName).FullName;
        string bat = Path.Combine(root, "PlayInBrowser.bat");
        if (!File.Exists(Path.Combine(root, "WebGLBuild", "index.html")))
        {
            EditorUtility.DisplayDialog("RipFix", "No WebGL build yet. Run Tools > RipFix > Build WebGL first.", "OK");
            return;
        }
        if (!File.Exists(bat))
        {
            EditorUtility.DisplayDialog("RipFix", "PlayInBrowser.bat is missing from " + root, "OK");
            return;
        }
        Process.Start(new ProcessStartInfo("cmd.exe", "/c \"\"" + bat + "\"\"")
        {
            WorkingDirectory = root,
            UseShellExecute = true,
        });
        UnityEngine.Debug.Log("[RipFix] Serving the WebGL build at http://localhost:8080/");
    }
}
#endif
