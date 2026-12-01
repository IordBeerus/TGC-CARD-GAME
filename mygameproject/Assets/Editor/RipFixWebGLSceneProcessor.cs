// RipFix: adjusts scenes while they are built for WebGL. The editor and the scene files are not changed.
// A* Pathfinding (AstarPathfindingProject.dll in this rip) was compiled for desktop, so it calculates paths on
// background threads. Browser builds have no threads, so path requests were never answered and customers stood
// at their spawn points forever. For WebGL builds, A* is switched to calculate paths on the main thread.
using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RipFixWebGLSceneProcessor : IProcessSceneWithReport
{
    public int callbackOrder => 0;

    public void OnProcessScene(Scene scene, BuildReport report)
    {
        if (report == null) return;                                   // entering Play mode in the editor: leave as is
        if (report.summary.platform != BuildTarget.WebGL) return;

        Type astar = Type.GetType("AstarPath, AstarPathfindingProject");
        if (astar == null) return;
        FieldInfo threadCount = astar.GetField("threadCount", BindingFlags.Public | BindingFlags.Instance);
        if (threadCount == null)
        {
            Debug.LogWarning("[RipFix] AstarPath.threadCount not found; A* thread setting left unchanged");
            return;
        }
        foreach (GameObject root in scene.GetRootGameObjects())
            foreach (Component c in root.GetComponentsInChildren(astar, true))
            {
                object before = threadCount.GetValue(c);
                threadCount.SetValue(c, Enum.ToObject(threadCount.FieldType, 0));   // ThreadCount.None
                Debug.Log($"[RipFix] WebGL build, scene {scene.name}: A* threadCount {before} -> {threadCount.GetValue(c)} on '{c.name}'");
            }
    }
}
